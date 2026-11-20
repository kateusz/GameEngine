using System.Numerics;
using Editor.Features.Animation;
using Engine.Animation.Controllers;
using Shouldly;

namespace Editor.Tests.Animation;

public class AnimationGraphInteractionTests
{
    [Fact]
    public void ParallelOrEdgesCanEachBeSelectedByCanvasHitPath()
    {
        var graph=AnimationControllerDocumentTests.Graph(); var first=graph.Transitions[0];
        var second=first with { Id=Guid.NewGuid() }; graph.Transitions.Add(second);
        var curves=new[]{first,second}.Select(e=>(e.Id,AnimationGraphCanvas.EdgeCurve(graph,e.Id,new(172,33),new(500,33)))).ToArray();
        foreach(var (id,curve) in curves)AnimationGraphCanvas.HitTransition(curves,curve[curve.Length/2]).ShouldBe(id);
    }

    [Fact]
    public void DropClipCreatesStateAtGraphCoordinates()
    {
        var document=new AnimationControllerDocument(new(),"unused.animcontroller"); var panel=new AnimationGraphPanel(); panel.Open(document);
        panel.Canvas.Pan=new(20,30); panel.Canvas.ZoomAt(new(20,30),2);
        panel.DropClip("walk","Marsz",new(220,230));
        var state=document.Definition.States.Single(); state.ClipId.ShouldBe("walk");
        document.Definition.EditorLayout[state.Id].ShouldBe(new Vector2(100,100));
    }

    [Fact]
    public void ConnectStatesCreatesTransitionAndSelectsInspector()
    {
        var graph=AnimationControllerDocumentTests.Graph(); var document=new AnimationControllerDocument(graph,"unused.animcontroller");
        var panel=new AnimationGraphPanel(); panel.Open(document);
        panel.Connect(graph.States[0].Id,graph.States[1].Id);
        document.Definition.Transitions.Count.ShouldBe(3);
        panel.SelectedTransitionId.ShouldBe(document.Definition.Transitions[^1].Id); panel.SelectedStateId.ShouldBeNull();
    }

    [Fact]
    public void NodeDragCreatesOneHistoryEntry()
    {
        var graph=AnimationControllerDocumentTests.Graph(); var document=new AnimationControllerDocument(graph,"unused.animcontroller");
        var panel=new AnimationGraphPanel(); panel.Open(document); var id=graph.EntryStateId;
        panel.Canvas.BeginDrag(id,graph.EditorLayout[id]);
        panel.Canvas.UpdateDrag(new(80,90)); panel.Canvas.UpdateDrag(new(160,180));
        document.IsDirty.ShouldBeFalse(); document.Apply(panel.Canvas.EndDrag()!);
        document.Definition.EditorLayout[id].ShouldBe(new Vector2(160,180));
        document.Undo(); document.Definition.EditorLayout[id].ShouldBe(graph.EditorLayout[id]); document.Undo().ShouldBeFalse();
    }

    [Fact]
    public void ZoomKeepsPointUnderCursor()
    {
        var canvas=new AnimationGraphCanvas { Pan=new(35,42) }; var point=new Vector2(333,222);
        var before=AnimationGraphGeometry.ScreenToWorld(point,canvas.Pan,canvas.Zoom);
        canvas.ZoomAt(point,1.2f);
        Vector2.Distance(before,AnimationGraphGeometry.ScreenToWorld(point,canvas.Pan,canvas.Zoom)).ShouldBeLessThan(1e-4f);
    }

    [Fact]
    public void DeleteSelectionPreservesUnrelatedNodes()
    {
        var graph=AnimationControllerDocumentTests.Graph(); var document=new AnimationControllerDocument(graph,"unused.animcontroller");
        var panel=new AnimationGraphPanel(); panel.Open(document); panel.SelectState(graph.States[1].Id); panel.DeleteSelection();
        document.Definition.States.Single().Id.ShouldBe(graph.EntryStateId); document.Definition.EntryStateId.ShouldBe(graph.EntryStateId);
    }
}
