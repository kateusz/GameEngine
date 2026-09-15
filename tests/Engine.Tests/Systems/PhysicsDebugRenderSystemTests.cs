using System.Numerics;
using ECS;
using Engine.Core;
using Engine.Physics;
using Engine.Renderer;
using Engine.Renderer.Pipeline;
using Engine.Scene.Systems;
using NSubstitute;
using SceneComponents;
using SceneComponents.Camera;
using SceneComponents.Physics;

namespace Engine.Tests.Systems;

public class PhysicsDebugRenderSystemTests
{
    [Fact]
    public void OnUpdate_WhenShowColliderBoundsFalse_DoesNotDraw()
    {
        var debugSettings = new DebugSettings { ShowColliderBounds = false };
        var (system, graphics2D, _, _) = CreateFullSystem(debugSettings);

        system.OnUpdate(TimeSpan.Zero);

        graphics2D.DidNotReceive().BeginScene(Arg.Any<SceneView>());
        graphics2D.DidNotReceive().EndScene();
    }

    [Fact]
    public void OnUpdate_WithValidCameraAndColliderEntity_DrawsDebugVisuals()
    {
        var debugSettings = new DebugSettings { ShowColliderBounds = true };
        var (system, graphics2D, context, bodyStore) = CreateFullSystem(debugSettings);

        var entity = Entity.Create(1, "test");
        entity.AddComponent<BoxCollider2DComponent>();
        entity.AddComponent<TransformComponent>();
        context.Register(entity);

        var body = Substitute.For<IPhysicsBody2D>();
        body.Position.Returns(Vector2.Zero);
        body.Angle.Returns(0f);
        body.IsEnabled().Returns(true);
        bodyStore.Set(1, body);

        system.OnUpdate(TimeSpan.Zero);

        graphics2D.Received(1).BeginScene(Arg.Any<SceneView>());
        graphics2D.Received(1).EndScene();
        graphics2D.Received(1).DrawRect(Arg.Any<Matrix4x4>(), Arg.Any<Vector4>(), 1);
    }

    [Fact]
    public void OnUpdate_WithCircleCollider_DrawsCircleOutline()
    {
        var debugSettings = new DebugSettings { ShowColliderBounds = true };
        var (system, graphics2D, context, bodyStore) = CreateFullSystem(debugSettings);

        var entity = Entity.Create(2, "circle");
        entity.AddComponent(new CircleCollider2DComponent { Radius = 1f });
        entity.AddComponent<TransformComponent>();
        context.Register(entity);

        var body = Substitute.For<IPhysicsBody2D>();
        body.Position.Returns(Vector2.Zero);
        body.Angle.Returns(0f);
        body.IsEnabled().Returns(true);
        bodyStore.Set(2, body);

        system.OnUpdate(TimeSpan.Zero);

        graphics2D.Received().DrawLine(Arg.Any<Vector3>(), Arg.Any<Vector3>(), Arg.Any<Vector4>(), 2);
    }

    [Fact]
    public void OnUpdate_WhenShowColliderBoundsTrueAndNoCamera_DoesNotDraw()
    {
        var debugSettings = new DebugSettings { ShowColliderBounds = true };
        var (system, graphics2D, _, _) = CreateFullSystem(debugSettings, withCamera: false);

        system.OnUpdate(TimeSpan.Zero);

        graphics2D.DidNotReceive().BeginScene(Arg.Any<SceneView>());
        graphics2D.DidNotReceive().EndScene();
    }

    private static (PhysicsDebugRenderSystem, IGraphics2D, IContext, PhysicsRuntimeBodyStore) CreateFullSystem(
        DebugSettings debugSettings, bool withCamera = true)
    {
        var graphics2D = Substitute.For<IGraphics2D>();
        var context = new Context();
        var bodyStore = new PhysicsRuntimeBodyStore();

        if (withCamera)
        {
            var camera = Entity.Create(99, "camera");
            camera.AddComponent(new CameraComponent { Primary = true });
            camera.AddComponent<TransformComponent>();
            context.Register(camera);
        }

        var system = new PhysicsDebugRenderSystem(graphics2D, context, debugSettings, bodyStore);
        return (system, graphics2D, context, bodyStore);
    }
}
