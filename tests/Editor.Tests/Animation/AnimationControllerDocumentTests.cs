using System.Numerics;
using Editor.Features.Animation;
using Engine.Animation.Controllers;
using Shouldly;

namespace Editor.Tests.Animation;

public class AnimationControllerDocumentTests
{
    internal static AnimationControllerDefinition Graph()
    {
        var a=Guid.NewGuid(); var b=Guid.NewGuid(); var p=Guid.NewGuid();
        return new() { ModelPath="assets/model.glb", EntryStateId=a,
            States=[new(a,"Stand","idle"),new(b,"Walk","walk")],
            Parameters=[new(p,"speed",AnimationParameterType.Float)],
            Transitions=[new(Guid.NewGuid(),a,b,[new(p,AnimationComparison.Greater,.1)]),new(Guid.NewGuid(),b,a,[])],
            EditorLayout=new() { [a]=new(12,34),[b]=new(256,64) } };
    }

    [Fact]
    public void SaveRequiresMetadataForCurrentBindingAndPreservesFile()
    {
        var path=System.IO.Path.GetTempFileName();
        try
        {
            System.IO.File.WriteAllText(path,"original");
            var document=new AnimationControllerDocument(Graph(),path);
            document.TrySave(out _).ShouldBeFalse();
            document.ValidationModel=AnimationPreviewSessionTests.Model().AnimationData;
            document.Apply(new AnimationGraphEdit("Model", d=>d with { ModelPath="assets/other.glb" }));
            document.TrySave(out _).ShouldBeFalse();
            System.IO.File.ReadAllText(path).ShouldBe("original");
        }
        finally { System.IO.File.Delete(path); }
    }

    [Fact]
    public void DeleteStateUndoRestoresEdgesAndEntry()
    {
        var graph=Graph(); var document=new AnimationControllerDocument(graph,"unused.animcontroller");
        document.Apply(AnimationGraphEdit.RemoveState(graph.EntryStateId)).ShouldBeTrue();
        document.Definition.EntryStateId.ShouldBe(Guid.Empty); document.Definition.Transitions.ShouldBeEmpty();
        document.TrySave(out _).ShouldBeFalse(); document.Undo().ShouldBeTrue();
        document.Definition.EntryStateId.ShouldBe(graph.EntryStateId); document.Definition.Transitions.Count.ShouldBe(2);
        document.IsDirty.ShouldBeFalse(); document.Redo().ShouldBeTrue(); document.IsDirty.ShouldBeTrue();
    }

    [Fact]
    public void RenameParameterPreservesConditionIds()
    {
        var graph=Graph(); var id=graph.Parameters[0].Id; var document=new AnimationControllerDocument(graph,"unused.animcontroller");
        document.Apply(AnimationGraphEdit.SetParameter(graph.Parameters[0] with { Name="velocity" }));
        document.Definition.Transitions[0].Conditions[0].ParameterId.ShouldBe(id);
        document.Definition.Parameters[0].Name.ShouldBe("velocity");
    }

    [Fact]
    public void DeleteParameterMarksConditionsInvalidUntilRepairOrUndo()
    {
        var graph=Graph(); var document=new AnimationControllerDocument(graph,"unused.animcontroller");
        document.Apply(AnimationGraphEdit.RemoveParameter(graph.Parameters[0].Id));
        document.ValidationErrors.ShouldNotBeEmpty(); document.Definition.Transitions[0].Conditions.Count.ShouldBe(1);
        document.Undo(); document.ValidationErrors.ShouldBeEmpty();
    }

    [Fact]
    public void PreviewValuesNeverMarkAssetDirty()
    {
        var graph=Graph(); var document=new AnimationControllerDocument(graph,"unused.animcontroller");
        document.PreviewValues[graph.Parameters[0].Id]=.75;
        document.IsDirty.ShouldBeFalse(); document.Undo().ShouldBeFalse();
    }

    [Fact]
    public void SaveAndReloadPreserveStableIdsAndNodePositions()
    {
        var path=System.IO.Path.Combine(System.IO.Path.GetTempPath(),Guid.NewGuid()+".animcontroller");
        try
        {
            var graph=Graph(); var document=new AnimationControllerDocument(graph,path) { ValidationModel=AnimationPreviewSessionTests.Model().AnimationData };
            document.Apply(AnimationGraphEdit.MoveNode(graph.EntryStateId,new(100,200)));
            document.TrySave(out var error).ShouldBeTrue(error); document.IsDirty.ShouldBeFalse();
            AnimationControllerSerializer.TryLoad(path,out var loaded,out error).ShouldBeTrue(error);
            loaded!.EntryStateId.ShouldBe(graph.EntryStateId); loaded.EditorLayout[graph.EntryStateId].ShouldBe(new Vector2(100,200));
            document.Undo(); document.IsDirty.ShouldBeTrue(); document.Redo(); document.IsDirty.ShouldBeFalse();
        }
        finally { System.IO.File.Delete(path); }
    }

    [Fact]
    public void HistoryKeepsLatestHundredEditsAndClearsRedoOnBranch()
    {
        var graph=Graph(); var document=new AnimationControllerDocument(graph,"unused.animcontroller");
        for (var i=1;i<=110;i++) document.Apply(AnimationGraphEdit.MoveNode(graph.EntryStateId,new(i,0)));
        var count=0; while(document.Undo()) count++; count.ShouldBe(100);
        document.Apply(AnimationGraphEdit.MoveNode(graph.EntryStateId,new(-1,0))); document.Redo().ShouldBeFalse();
    }

    [Fact]
    public void PanZoomRoundTripAndEdgeHitTest()
    {
        var point=new Vector2(23,-78); var pan=new Vector2(120,82);
        Vector2.Distance(AnimationGraphGeometry.ScreenToWorld(AnimationGraphGeometry.WorldToScreen(point,pan,.73f),pan,.73f),point).ShouldBeLessThan(1e-4f);
        AnimationGraphGeometry.HitTestEdge(new(5,1),[new(0,0),new(10,0)],2).ShouldBeTrue();
        AnimationGraphGeometry.HitTestEdge(new(5,8),[new(0,0),new(10,0)],2).ShouldBeFalse();
    }
}
