using Editor.Features.Animation;
using Engine.Renderer.Models;
using Shouldly;

namespace Editor.Tests.Animation;

public class AnimationAssetSessionTests
{
    [Fact]
    public void ProjectCloseDoesNotRelabelOldMetadataAsNewModelBinding()
    {
        var callbacks=new List<Action<Model?>>(); var panel=new AnimationGraphPanel();
        using var session=new AnimationAssetSession(panel,(_,ready)=>callbacks.Add(ready),p=>p);
        var doc=new AnimationControllerDocument(AnimationControllerDocumentTests.Graph(),"unused.animcontroller");
        session.OpenDocument(doc); callbacks[0](AnimationPreviewSessionTests.Model());
        doc.Apply(AnimationGraphEdit.SetModel("assets/other.glb")); session.ProjectClosing();
        doc.TrySave(out _).ShouldBeFalse(); session.Document.ShouldBeSameAs(doc);
    }

    [Fact]
    public void RemovingSkeletonOnExternalReloadRetiresPreviewAndCanRecover()
    {
        var panel=new AnimationGraphPanel(); var current=AnimationPreviewSessionTests.Model();
        using var session=new AnimationAssetSession(panel,(_,ready)=>ready(current),p=>p,_=>current);
        session.OpenDocument(new(AnimationControllerDocumentTests.Graph(),"current.animcontroller"));
        current=new Model(current.Path,[]); session.Tick(TimeSpan.Zero,false);
        session.Preview.ShouldBeNull(); panel.ModelData.ShouldBeNull();
        current=AnimationPreviewSessionTests.Model(); session.Tick(TimeSpan.Zero,false); session.Preview!.Model.ShouldBeSameAs(current);
    }

    [Fact]
    public void ClosedProjectDoesNotExecutePendingActionOrResolveNewProject()
    {
        var loads=0; var panel=new AnimationGraphPanel();
        using var session=new AnimationAssetSession(panel,(_,_)=>loads++,p=>p);
        var doc=new AnimationControllerDocument(AnimationControllerDocumentTests.Graph(),"old.animcontroller",true);
        session.OpenDocument(doc); session.RequestClose(); session.ProjectClosing();
        session.HasUnsavedPrompt.ShouldBeFalse(); panel.IsVisible=true;
        session.Tick(TimeSpan.Zero,false); loads.ShouldBe(1); session.Document.ShouldBeSameAs(doc);
    }

    [Fact]
    public void PreviewTracksModelReplacedByAnotherCaller()
    {
        var panel=new AnimationGraphPanel(); var current=AnimationPreviewSessionTests.Model();
        using var session=new AnimationAssetSession(panel,(_,ready)=>ready(current),p=>p, _=>current);
        session.OpenDocument(new(AnimationControllerDocumentTests.Graph(),"current.animcontroller"));
        current=AnimationPreviewSessionTests.Model(); session.Tick(TimeSpan.Zero,false);
        session.Preview!.Model.ShouldBeSameAs(current); panel.ModelData.ShouldBeSameAs(current.AnimationData);
    }

    [Fact]
    public void InvalidControllerOpenShowsErrorWithoutReplacingCurrentDocument()
    {
        var panel=new AnimationGraphPanel(); using var session=new AnimationAssetSession(panel,(_,_)=>{},p=>p);
        var document=new AnimationControllerDocument(AnimationControllerDocumentTests.Graph(),"current.animcontroller"); session.OpenDocument(document);
        session.Open(System.IO.Path.Combine(System.IO.Path.GetTempPath(),Guid.NewGuid()+".animcontroller"));
        session.Document.ShouldBeSameAs(document); panel.IsVisible.ShouldBeTrue(); panel.ErrorMessage.ShouldNotBeNullOrEmpty();
    }
    [Fact]
    public void ClosingSessionIgnoresOldLoadCallback()
    {
        Action<Model?>? callback=null; var panel=new AnimationGraphPanel();
        using var session=new AnimationAssetSession(panel,(_,ready)=>callback=ready,p=>p);
        session.OpenDocument(new(AnimationControllerDocumentTests.Graph(),"first.animcontroller")); session.RequestClose();
        callback!(AnimationPreviewSessionTests.Model()); session.Preview.ShouldBeNull(); session.Document.ShouldBeNull();
    }
    [Fact]
    public void ProjectSwitchCancelsOldPreview()
    {
        Action<Model?>? callback=null; using var session=new AnimationAssetSession(new(),(_,ready)=>callback=ready,p=>p);
        session.OpenDocument(new(AnimationControllerDocumentTests.Graph(),"first.animcontroller")); var generation=session.SessionGeneration;
        session.ProjectClosing(); callback!(AnimationPreviewSessionTests.Model());
        session.SessionGeneration.ShouldBeGreaterThan(generation); session.Preview.ShouldBeNull();
    }
    [Fact]
    public void SaveDiscardCancelKeepExpectedDocument()
    {
        using var session=new AnimationAssetSession(new(),(_,_)=>{},p=>p);
        var document=new AnimationControllerDocument(AnimationControllerDocumentTests.Graph(),"unused.animcontroller"); session.OpenDocument(document);
        document.Apply(AnimationGraphEdit.RemoveState(document.Definition.EntryStateId));
        session.RequestClose().ShouldBeFalse(); session.ResolveUnsaved(UnsavedAnimationChoice.Cancel).ShouldBeTrue();
        session.Document.ShouldBeSameAs(document);
        session.RequestClose(); session.ResolveUnsaved(UnsavedAnimationChoice.Save).ShouldBeFalse(); session.Document.ShouldBeSameAs(document);
        session.ResolveUnsaved(UnsavedAnimationChoice.Discard).ShouldBeTrue(); session.Document.ShouldBeNull();
    }
}
