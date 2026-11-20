using Audio;
using Engine.Core;
using Engine.Core.Window;
using Engine.Renderer;
using Engine.Renderer.Meshes;
using Engine.Renderer.Models;
using Engine.Renderer.Pipeline;
using Engine.Renderer.Shaders;
using Engine.Renderer.Textures;
using Engine.Scene;
using NSubstitute;
using Shouldly;

namespace Engine.Tests.Animation;

public class AnimationFrameLifetimeTests
{
    private sealed class TestApplication(IGameWindow window,IModelFactory models) : Application(window,
        Substitute.For<IRendererAPI>(),Substitute.For<IGraphics2D>(),Substitute.For<IAudio>(),Substitute.For<IGraphics3D>(),
        Substitute.For<ITextureFactory>(),Substitute.For<IShaderFactory>(),Substitute.For<IMeshFactory>(),models,Substitute.For<ISceneContext>());

    [Fact]
    public void ModelFrameIncludesAllUpdateAndDrawOperations()
    {
        var order=new List<string>(); var window=Substitute.For<IGameWindow>(); var models=Substitute.For<IModelFactory>();
        models.When(m=>m.BeginFrame()).Do(_=>order.Add("begin")); models.When(m=>m.EndFrame()).Do(_=>order.Add("end"));
        var app=new TestApplication(window,models); var layer=Substitute.For<ILayer>();
        layer.When(l=>l.OnUpdate(Arg.Any<TimeSpan>())).Do(_=>order.Add("update")); layer.When(l=>l.Draw()).Do(_=>order.Add("draw")); app.PushLayer(layer);
        window.OnUpdate+=Raise.Event<Action<double>>(.1);
        order.ShouldBe(["begin","update","draw","end"]);
    }

    [Fact]
    public void FailedDrawStillRetiresFrameResources()
    {
        var window=Substitute.For<IGameWindow>(); var models=Substitute.For<IModelFactory>(); var app=new TestApplication(window,models);
        var layer=Substitute.For<ILayer>(); layer.When(l=>l.Draw()).Do(_=>throw new InvalidOperationException("draw failure")); app.PushLayer(layer);
        Should.Throw<InvalidOperationException>(()=>window.OnUpdate+=Raise.Event<Action<double>>(.1));
        models.Received(1).EndFrame();
    }
}
