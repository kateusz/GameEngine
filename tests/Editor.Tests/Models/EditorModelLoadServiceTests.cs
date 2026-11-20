using Editor.Features.Models;
using Engine.Renderer.Models;
using Engine.Renderer.Textures;
using NSubstitute;
using Shouldly;

namespace Editor.Tests.Models;

public class EditorModelLoadServiceTests
{
    [Fact]
    public void RequestReloadBypassesCacheAndWaitsForFrameSwap()
    {
        var directory=Path.Combine(Path.GetTempPath(),"animation-reload-"+Guid.NewGuid()); Directory.CreateDirectory(directory);
        try
        {
            var path=Path.Combine(directory,"model.glb"); File.Copy(Path.Combine(AppContext.BaseDirectory,"TestAssets","Animation","two-bones.glb"),path);
            var models=Substitute.For<IModelFactory>(); var service=new EditorModelLoadService(models,Substitute.For<ITextureFactory>());
            var old=new Model(path,[]); var replacement=new Model(path,[]); models.IsCached(path).Returns(true); models.Create(path).Returns(old);
            models.Reload(path,Arg.Any<byte[]>()).Returns(replacement);
            var called=false; Model? ready=null; service.RequestReload(path,m=>{ready=m;called=true;});
            var deadline=DateTime.UtcNow.AddSeconds(5);
            while(!models.ReceivedCalls().Any(c=>c.GetMethodInfo().Name==nameof(IModelFactory.Reload)) && DateTime.UtcNow<deadline) { service.Pump(); Thread.Sleep(5); }
            models.Received().Reload(path,Arg.Any<byte[]>()); called.ShouldBeFalse();
            models.Create(path).Returns(replacement); service.Pump(); called.ShouldBeTrue(); ready.ShouldBeSameAs(replacement);
        }
        finally { Directory.Delete(directory,true); }
    }
    [Fact]
    public void Request_WhenModelAlreadyCached_CompletesWithoutDiskWork()
    {
        var models = Substitute.For<IModelFactory>();
        var textures = Substitute.For<ITextureFactory>();
        var service = new EditorModelLoadService(models, textures);
        var meter = new EditorLoadWorkMeter();
        meter.Expect(1);

        // Path does not exist: reading it would fail, so completing proves the cache hit.
        var path = Path.Combine(Path.GetTempPath(), "missing-" + Guid.NewGuid() + ".glb");
        models.IsCached(path).Returns(true);
        var model = (Model)System.Runtime.CompilerServices.RuntimeHelpers
            .GetUninitializedObject(typeof(Model));
        models.Create(path).Returns(model);

        Model? ready = null;
        service.Request(path, m => ready = m, meter);

        ready.ShouldBeSameAs(model);
        service.IsBusy.ShouldBeFalse();
        meter.Done.ShouldBe(1);
        textures.DidNotReceiveWithAnyArgs().Decode(default!, default);
    }
}
