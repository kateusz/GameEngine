using System.Numerics;
using System.Reflection;
using ECS;
using Editor.Features.Viewport;
using Engine.Renderer.Buffers.FrameBuffer;
using Engine.Scene;
using NSubstitute;
using Shouldly;

namespace Editor.Tests.Viewport;

public class EditorViewportPickingTests
{
    [Fact]
    public void LateReadback_AfterLeavingViewport_DoesNotRestoreHover()
    {
        var (viewport, source, entity) = CreateViewport();
        Pick(viewport, source, new(40, 40));
        Pick(viewport, source, new(-10, 40));
        viewport.HoveredEntity.ShouldBeNull();

        CompleteRead(source, entity.Id);
        Pick(viewport, source, new(-10, 40));

        viewport.HoveredEntity.ShouldBeNull();
        source.Received(1).BeginPixelRead(1, 40, 59);
    }

    [Fact]
    public void LateReadback_AfterClick_DoesNotReplaceTheClickedEntity()
    {
        var (viewport, source, entity) = CreateViewport();
        Pick(viewport, source, new(40, 40));
        source.ReadPixel(1, 50, 49).Returns(entity.Id);
        Pick(viewport, source, new(50, 50), clicked: true);
        viewport.HoveredEntity.ShouldBe(entity);

        CompleteRead(source, -1);
        Pick(viewport, source, new(50, 50));

        viewport.HoveredEntity.ShouldBe(entity);
    }

    [Fact]
    public void ReadyReadback_WhileMouseIsStillInside_UpdatesAndKeepsHover()
    {
        var (viewport, source, entity) = CreateViewport();
        Pick(viewport, source, new(40, 40));
        CompleteRead(source, entity.Id);
        Pick(viewport, source, new(40, 40));
        Pick(viewport, source, new(40, 40));

        viewport.HoveredEntity.ShouldBe(entity);
        source.Received(1).BeginPixelRead(1, 40, 59);
    }

    [Fact]
    public void TopEdge_IsAValidPixel_AndBottomEdgeIsOutside()
    {
        var (viewport, source, _) = CreateViewport();
        Pick(viewport, source, new(40, 0));
        source.Received(1).BeginPixelRead(1, 40, 99);
        Pick(viewport, source, new(40, 100));
        source.ReceivedWithAnyArgs(1).BeginPixelRead(default, default, default);
    }

    [Theory]
    [InlineData(-0.1f, 40f)]
    [InlineData(40f, -0.1f)]
    [InlineData(100f, 40f)]
    [InlineData(40f, 100f)]
    public void OutsideEdges_DoNotQueueARead(float x, float y)
    {
        var (viewport, source, _) = CreateViewport();
        Pick(viewport, source, new(x, y));

        source.DidNotReceiveWithAnyArgs().BeginPixelRead(default, default, default);
        viewport.HoveredEntity.ShouldBeNull();
    }

    private static void CompleteRead(IFrameBuffer source, int id)
    {
        var ready = true;
        source.TryReadPixelAsync(out Arg.Any<int>()).Returns(call =>
        {
            call[0] = id;
            var result = ready;
            ready = false;
            return result;
        });
    }

    private static void Pick(EditorViewport viewport, IFrameBuffer source, Vector2 mouse, bool clicked = false)
    {
        // Keep these tests independent of an ImGui/native window and exercise the real picker.
        viewport.PickHoveredEntity(source, mouse, clicked);
    }

    private static (EditorViewport Viewport, IFrameBuffer Source, Entity Entity) CreateViewport()
    {
        var entity = new Entity(2, "picked");
        var scene = Substitute.For<IScene>();
        scene.Entities.Returns([entity]);
        var scenes = Substitute.For<ISceneContext>();
        scenes.ActiveScene.Returns(scene);
        var constructor = typeof(EditorViewport).GetConstructors().Single();
        var viewport = (EditorViewport)constructor.Invoke(constructor.GetParameters()
            .Select(p => p.ParameterType == typeof(ISceneContext) ? scenes : (object?)null).ToArray());
        var bounds = (Vector2[])typeof(EditorViewport)
            .GetField("_viewportBounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(viewport)!;
        bounds[0] = Vector2.Zero;
        bounds[1] = new(100, 100);
        var source = Substitute.For<IFrameBuffer>();
        source.GetSpecification().Returns(new FrameBufferSpecification(100, 100));
        return (viewport, source, entity);
    }
}
