using Editor.Features.Animation;
using Engine.Renderer.Models;
using Shouldly;

namespace Editor.Tests.Animation;

public class AnimationAssetSessionTests
{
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
