using System.Numerics;
using Editor.Panels;
using Engine.Animation.Assets;
using Engine.Animation.Controllers;
using ImGuiNET;

namespace Editor.Features.Animation;

public sealed class AnimationGraphPanel : IEditorPanel
{
    internal AnimationControllerDocument? Document { get; private set; }
    internal AnimationGraphCanvas Canvas { get; }=new();
    internal AnimatedModelData? ModelData { get; private set; }
    private readonly AnimationGraphInspector _inspector=new();
    private string? _error;
    public string? ErrorMessage => _error;
    internal void ShowError(string? error) { _error=error; IsVisible=true; }
    public bool IsVisible { get; set; }
    public bool IsFocused { get; private set; }
    public Guid? SelectedStateId { get; private set; }
    public Guid? SelectedTransitionId { get; private set; }
    internal Action? DrawPreview { get; set; }
    internal Action? CloseRequested { get; set; }
    internal Action? ReloadRequested { get; set; }
    internal Guid? ActivePreviewState { get; set; }
    internal Guid? ActivePreviewTransition { get; set; }
    public bool IsReadOnly { get; set; }
    internal void CloseDocument() { Document=null; ModelData=null; IsVisible=false; ClearSelection(); }
    internal void Open(AnimationControllerDocument document)
    {
        Document=document; ModelData=null; IsVisible=true; ClearSelection(); Canvas.Reset(); _error=null;
    }
    internal void SetModelData(AnimatedModelData? data) { ModelData=data; if(Document is { } d)d.ValidationModel=data; }
    internal void SelectState(Guid id) { SelectedStateId=id; SelectedTransitionId=null; }
    internal void SelectTransition(Guid id) { SelectedTransitionId=id; SelectedStateId=null; }
    internal void ClearSelection() { SelectedStateId=null; SelectedTransitionId=null; }
    internal void DropClip(string clipId,string name,Vector2 position)
    {
        if(Document is not { } d)return;
        var id=Guid.NewGuid(); d.Apply(AnimationGraphEdit.AddState(new(id,string.IsNullOrWhiteSpace(name)?"Nowy stan":name,clipId),AnimationGraphGeometry.ScreenToWorld(position,Canvas.Pan,Canvas.Zoom)));
        SelectState(id);
    }
    internal void Connect(Guid from,Guid to)
    {
        if(Document is not { } d || !d.Definition.States.Any(s => s.Id==from) || !d.Definition.States.Any(s => s.Id==to))return;
        var edge=new AnimationTransitionDefinition(Guid.NewGuid(),from,to,[],Order:d.Definition.Transitions.Count==0?0:d.Definition.Transitions.Max(t=>t.Order)+1);
        d.Apply(AnimationGraphEdit.SetTransition(edge)); SelectTransition(edge.Id);
    }
    internal void DeleteSelection()
    {
        if(Document is not { } d)return;
        if(SelectedStateId is { } state)d.Apply(AnimationGraphEdit.RemoveState(state));
        else if(SelectedTransitionId is { } edge)d.Apply(AnimationGraphEdit.RemoveTransition(edge));
        ClearSelection();
    }
    internal bool Save()
    {
        if(Document is null)return false;
        var result=Document.TrySave(out _error); return result;
    }
    public void Draw()
    {
        IsFocused=false; if(!IsVisible)return;
        ImGui.SetNextWindowSize(new(1100,730),ImGuiCond.FirstUseEver);
        var visible=IsVisible;
        var expanded=ImGui.Begin((Document?.IsDirty==true?"* ":"")+"Graf animacji###AnimationGraph",ref visible,ImGuiWindowFlags.NoCollapse);
        if(!visible && CloseRequested is { } close)close(); else IsVisible=visible;
        if(expanded)
        {
            IsFocused=ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows);
            if(Document is not { } document)
            {
                if(_error is not null)ImGui.TextColored(new(1,.4f,.35f,1),_error);
                ImGui.TextWrapped("Otwórz kontroler animacji z przeglądarki zasobów albo utwórz nowy kontroler dla modelu.");
            }
            else
            {
                ImGui.BeginDisabled(IsReadOnly); Toolbar(document);
                var available=ImGui.GetContentRegionAvail(); var topHeight=MathF.Max(180,available.Y*.62f);
                if(ImGui.BeginTable("graph-columns",3,ImGuiTableFlags.Resizable|ImGuiTableFlags.BordersInnerV))
                {
                    ImGui.TableSetupColumn("Klipy i parametry",ImGuiTableColumnFlags.WidthFixed,210);
                    ImGui.TableSetupColumn("Graf",ImGuiTableColumnFlags.WidthStretch);
                    ImGui.TableSetupColumn("Ustawienia",ImGuiTableColumnFlags.WidthFixed,270);
                    ImGui.TableNextRow(); ImGui.TableSetColumnIndex(0); ImGui.BeginChild("library",new(0,topHeight)); DrawLibrary(); ImGui.EndChild();
                    ImGui.TableSetColumnIndex(1); ImGui.BeginChild("canvas",new(0,topHeight),ImGuiChildFlags.None,ImGuiWindowFlags.NoScrollbar|ImGuiWindowFlags.NoScrollWithMouse); Canvas.Draw(this); ImGui.EndChild();
                    ImGui.TableSetColumnIndex(2); ImGui.BeginChild("inspector",new(0,topHeight)); _inspector.Draw(this); ImGui.EndChild();
                    ImGui.EndTable();
                }
                ImGui.EndDisabled();
                if(IsReadOnly)ImGui.TextDisabled("Edycja definicji jest wyłączona podczas gry.");
                ImGui.SeparatorText("Podgląd modelu");
                if(DrawPreview is { } preview)preview(); else ImGui.TextDisabled("Wybierz model z animacjami, aby uruchomić podgląd.");
                if(IsFocused && !IsReadOnly && !ImGui.GetIO().WantTextInput)
                {
                    if(ImGui.GetIO().KeyCtrl && ImGui.IsKeyPressed(ImGuiKey.Z)) { if(ImGui.GetIO().KeyShift)document.Redo(); else document.Undo(); }
                    if(ImGui.GetIO().KeyCtrl && ImGui.IsKeyPressed(ImGuiKey.Y))document.Redo();
                    if(ImGui.GetIO().KeyCtrl && ImGui.IsKeyPressed(ImGuiKey.S))Save();
                    if(ImGui.IsKeyPressed(ImGuiKey.Delete))DeleteSelection();
                }
            }
        }
        ImGui.End();
    }
    private void Toolbar(AnimationControllerDocument document)
    {
        if(ImGui.Button("Zapisz"))Save(); ImGui.SameLine();
        if(ImGui.Button("Cofnij"))document.Undo(); ImGui.SameLine();
        if(ImGui.Button("Ponów"))document.Redo(); ImGui.SameLine();
        if(ImGui.Button("Dodaj stan"))DropClip("","Nowy stan",new(200,120));
        ImGui.SameLine(); if(ImGui.Button("Reimportuj model"))ReloadRequested?.Invoke();
        ImGui.SameLine(); ImGui.TextDisabled(System.IO.Path.GetFileName(document.Path));
        var path=document.Definition.ModelPath;
        ImGui.SetNextItemWidth(-1);
        if(ImGui.InputText("##model-path",ref path,2048,ImGuiInputTextFlags.EnterReturnsTrue))document.Apply(AnimationGraphEdit.SetModel(path));
        if(_error is not null)ImGui.TextColored(new(1,.4f,.35f,1),_error);
        var errors=document.ValidationErrors;
        if(errors.Count>0 && ImGui.CollapsingHeader($"Błędy kontrolera ({errors.Count})"))foreach(var error in errors)ImGui.TextWrapped(error);
    }
    private unsafe void DrawLibrary()
    {
        var document=Document!;
        ImGui.SeparatorText("Klipy modelu");
        ImGui.BeginChild("clip-list",new(0,MathF.Max(90,ImGui.GetContentRegionAvail().Y*.35f)));
        if(ModelData is { } model)
            for(var i=0;i<model.Clips.Length;i++)
            {
                var clip=model.Clips[i]; ImGui.PushID(i);
                if(ImGui.Selectable($"{clip.Name}  ({clip.DurationSeconds:F2}s)",false,ImGuiSelectableFlags.AllowDoubleClick) && ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left))DropClip(clip.Id,clip.Name,new(200,120));
                if(ImGui.BeginDragDropSource()) { var index=i; ImGui.SetDragDropPayload("ANIMATION_CLIP",(IntPtr)(&index),(uint)sizeof(int)); ImGui.Text(clip.Name); ImGui.EndDragDropSource(); }
                ImGui.PopID();
            }
        else ImGui.TextWrapped("Model nie jest jeszcze wczytany.");
        ImGui.EndChild();
        ImGui.SeparatorText("Parametry");
        foreach(var parameter in document.Definition.Parameters.ToArray())
        {
            ImGui.PushID(parameter.Id.ToString());
            var name=parameter.Name; ImGui.SetNextItemWidth(-28);
            if(ImGui.InputText("##name",ref name,128,ImGuiInputTextFlags.EnterReturnsTrue))document.Apply(AnimationGraphEdit.SetParameter(parameter with { Name=name }));
            ImGui.SameLine(); if(ImGui.SmallButton("X"))document.Apply(AnimationGraphEdit.RemoveParameter(parameter.Id));
            var type=(int)parameter.Type; if(ImGui.Combo("Typ",ref type,"Float\0Int\0Bool\0Trigger\0"))document.Apply(AnimationGraphEdit.SetParameter(parameter with { Type=(AnimationParameterType)type }));
            if(parameter.Type==AnimationParameterType.Float) { var value=parameter.FloatDefault; if(ImGui.InputFloat("Domyślnie",ref value))document.Apply(AnimationGraphEdit.SetParameter(parameter with { FloatDefault=value })); }
            if(parameter.Type==AnimationParameterType.Int) { var value=parameter.IntDefault; if(ImGui.InputInt("Domyślnie",ref value))document.Apply(AnimationGraphEdit.SetParameter(parameter with { IntDefault=value })); }
            if(parameter.Type==AnimationParameterType.Bool) { var value=parameter.BoolDefault; if(ImGui.Checkbox("Domyślnie",ref value))document.Apply(AnimationGraphEdit.SetParameter(parameter with { BoolDefault=value })); }
            ImGui.Separator(); ImGui.PopID();
        }
        if(ImGui.Button("+ Parametr"))
        {
            var name="parametr"; var i=1; while(document.Definition.Parameters.Any(p=>p.Name==name))name="parametr"+i++;
            document.Apply(AnimationGraphEdit.SetParameter(new(Guid.NewGuid(),name,AnimationParameterType.Float)));
        }
    }
}
