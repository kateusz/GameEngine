using System.Numerics;
using ImGuiNET;

namespace Editor.Features.Animation;

internal sealed class AnimationGraphCanvas
{
    internal static readonly Vector2 NodeSize=new(172,66);
    public Vector2 Pan { get; set; }=new(32,40);
    public float Zoom { get; private set; }=1;
    private Guid? _drag;
    private Vector2 _dragPosition;
    private Vector2 _mouseOffset;
    private Guid? _connect;
    public void ZoomAt(Vector2 cursor,float factor)
    {
        var point=AnimationGraphGeometry.ScreenToWorld(cursor,Pan,Zoom);
        Zoom=System.Math.Clamp(Zoom*factor,.35f,2f); Pan=cursor-point*Zoom;
    }
    public void BeginDrag(Guid id,Vector2 position) { _drag=id; _dragPosition=position; }
    public void UpdateDrag(Vector2 position) { if(_drag is not null)_dragPosition=position; }
    public AnimationGraphEdit? EndDrag()
    {
        if(_drag is not { } id)return null;
        _drag=null; return AnimationGraphEdit.MoveNode(id,_dragPosition);
    }
    public void Reset() { _drag=null; _connect=null; Pan=new(32,40); Zoom=1; }

    internal static Vector2[] EdgeCurve(Engine.Animation.Controllers.AnimationControllerDefinition definition,
        Guid edgeId,Vector2 start,Vector2 end,float zoom=1)
    {
        var edge=definition.Transitions.Single(e=>e.Id==edgeId);
        var siblings=definition.Transitions.Where(e=>e.SourceStateId==edge.SourceStateId && e.TargetStateId==edge.TargetStateId).ToArray();
        var lane=(Array.FindIndex(siblings,e=>e.Id==edgeId)-(siblings.Length-1)*.5f)*48*zoom;
        return AnimationGraphGeometry.Curve(start,end,lane:lane);
    }
    internal static Guid? HitTransition(IEnumerable<(Guid Id,Vector2[] Curve)> edges,Vector2 point,float tolerance=7)
        => edges.Where(e=>AnimationGraphGeometry.HitTestEdge(point,e.Curve,tolerance)).Select(e=>(Guid?)e.Id).LastOrDefault();

    public unsafe void Draw(AnimationGraphPanel panel)
    {
        var document=panel.Document!; var definition=document.Definition;
        if(panel.IsReadOnly) { _drag=null; _connect=null; }
        var origin=ImGui.GetCursorScreenPos(); var size=ImGui.GetContentRegionAvail(); size=Vector2.Max(size,new(120,100));
        var draw=ImGui.GetWindowDrawList(); var mouse=ImGui.GetIO().MousePos;
        ImGui.InvisibleButton("##graph-canvas",size,ImGuiButtonFlags.MouseButtonLeft|ImGuiButtonFlags.MouseButtonMiddle|ImGuiButtonFlags.MouseButtonRight);
        var hovered=ImGui.IsItemHovered(); var io=ImGui.GetIO();
        if(hovered && io.MouseWheel!=0)ZoomAt(mouse-origin,MathF.Pow(1.12f,io.MouseWheel));
        if(hovered && ImGui.IsMouseDragging(ImGuiMouseButton.Middle))Pan+=io.MouseDelta;
        draw.PushClipRect(origin,origin+size,true);
        draw.AddRectFilled(origin,origin+size,0xff201c19);
        var spacing=32*Zoom;
        for(var x=Pan.X%spacing;x<size.X;x+=spacing)draw.AddLine(origin+new Vector2(x,0),origin+new Vector2(x,size.Y),0x242c3338);
        for(var y=Pan.Y%spacing;y<size.Y;y+=spacing)draw.AddLine(origin+new Vector2(0,y),origin+new Vector2(size.X,y),0x242c3338);
        Vector2 Position(Guid id) => origin+AnimationGraphGeometry.WorldToScreen(_drag==id ? _dragPosition : definition.EditorLayout.GetValueOrDefault(id),Pan,Zoom);
        var clicked=hovered && ImGui.IsMouseClicked(ImGuiMouseButton.Left); var hit=false;
        var hitEdges=new List<(Guid Id,Vector2[] Curve)>();
        foreach(var edge in definition.Transitions)
        {
            if(!definition.States.Any(s => s.Id==edge.SourceStateId) || !definition.States.Any(s => s.Id==edge.TargetStateId))continue;
            var start=Position(edge.SourceStateId)+new Vector2(NodeSize.X,NodeSize.Y*.5f)*Zoom;
            var end=Position(edge.TargetStateId)+new Vector2(0,NodeSize.Y*.5f)*Zoom;
            var curve=EdgeCurve(definition,edge.Id,start,end,Zoom);
            hitEdges.Add((edge.Id,curve));
            var selected=panel.SelectedTransitionId==edge.Id; var color=panel.ActivePreviewTransition==edge.Id ? 0xff88e48au : selected ? 0xff70d9ffu : 0xff82938du;
            for(var i=1;i<curve.Length;i++)draw.AddLine(curve[i-1],curve[i],color,selected?3:2);
            var direction=Vector2.Normalize(curve[^1]-curve[^2]); var side=new Vector2(-direction.Y,direction.X);
            draw.AddTriangleFilled(end,end-direction*10*Zoom+side*5*Zoom,end-direction*10*Zoom-side*5*Zoom,color);

        }
        if(clicked && HitTransition(hitEdges,mouse) is { } hitEdge) { panel.SelectTransition(hitEdge); hit=true; }
        foreach(var state in definition.States)
        {
            var pos=Position(state.Id); var end=pos+NodeSize*Zoom; var selected=panel.SelectedStateId==state.Id;
            var entry=definition.EntryStateId==state.Id;
            draw.AddRectFilled(pos,end,selected?0xff544536u:0xff39332bu,7*Zoom);
            draw.AddRect(pos,end,panel.ActivePreviewState==state.Id?0xff88e48au:entry?0xff9dc488u:selected?0xff70d9ffu:0xff736253u,7*Zoom,ImDrawFlags.None,selected?2:1);
            draw.AddText(pos+new Vector2(12,10)*Zoom,0xfff2f0e8,(entry?"> ":"")+state.Name);
            draw.AddText(pos+new Vector2(12,35)*Zoom,0xffbbb8aa,state.ClipId.Length>23?state.ClipId[..20]+"...":state.ClipId);
            var input=pos+new Vector2(0,NodeSize.Y*.5f)*Zoom; var output=pos+new Vector2(NodeSize.X,NodeSize.Y*.5f)*Zoom;
            draw.AddCircleFilled(input,5*Zoom,0xffbdb0a0); draw.AddCircleFilled(output,5*Zoom,0xffbdb0a0);
            if(clicked && mouse.X>=pos.X && mouse.X<=end.X+8 && mouse.Y>=pos.Y && mouse.Y<=end.Y)
            {
                hit=true;
                if(Vector2.Distance(mouse,output)<12*Zoom)_connect=state.Id;
                else if(Vector2.Distance(mouse,input)<12*Zoom && _connect is { } source) { panel.Connect(source,state.Id); _connect=null; }
                else { panel.SelectState(state.Id); BeginDrag(state.Id,definition.EditorLayout.GetValueOrDefault(state.Id)); _mouseOffset=mouse-pos; }
            }
        }
        if(_connect is { } connect)
        {
            draw.AddLine(Position(connect)+new Vector2(NodeSize.X,NodeSize.Y*.5f)*Zoom,mouse,0xff70d9ff,2);
            if(hovered && ImGui.IsMouseReleased(ImGuiMouseButton.Left))
            {
                foreach(var state in definition.States)
                    if(Vector2.Distance(mouse,Position(state.Id)+new Vector2(0,NodeSize.Y*.5f)*Zoom)<16*Zoom) { panel.Connect(connect,state.Id); _connect=null; break; }
            }
            if(ImGui.IsMouseClicked(ImGuiMouseButton.Right) || ImGui.IsKeyPressed(ImGuiKey.Escape))_connect=null;
        }
        if(_drag is not null)
        {
            if(ImGui.IsMouseDown(ImGuiMouseButton.Left))UpdateDrag(AnimationGraphGeometry.ScreenToWorld(mouse-origin-_mouseOffset,Pan,Zoom));
            else if(EndDrag() is { } edit)document.Apply(edit);
        }
        if(clicked && !hit && _connect is null)panel.ClearSelection();
        if(hovered && ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left) && !hit)panel.DropClip("","Nowy stan",mouse-origin);
        if(ImGui.BeginDragDropTarget())
        {
            var payload=ImGui.AcceptDragDropPayload("ANIMATION_CLIP");
            if(payload.NativePtr!=null && payload.DataSize==sizeof(int))
            {
                var index=*(int*)payload.Data;
                if(panel.ModelData is { } model && (uint)index<model.Clips.Length)
                    panel.DropClip(model.Clips[index].Id,model.Clips[index].Name,mouse-origin);
            }
            ImGui.EndDragDropTarget();
        }
        draw.PopClipRect();
    }
}
