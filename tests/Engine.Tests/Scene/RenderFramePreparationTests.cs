using System.Numerics;
using ECS;
using Engine.Project;
using Engine.Renderer;
using Engine.Renderer.Buffers;
using Engine.Renderer.Buffers.VertexArray;
using Engine.Renderer.Meshes;
using Engine.Renderer.Models;
using Engine.Renderer.Pipeline;
using Engine.Renderer.Textures;
using Engine.Scene;
using NSubstitute;
using SceneComponents;
using SceneComponents.Physics;
using SceneComponents.Rendering;
using Shouldly;

namespace Engine.Tests.Scene;

[Collection("StaticMeshMerging")]
public class RenderFramePreparationTests
{
    [Fact]
    public void MergeEligibility_UsesPreviousFrameAndRechecksTransformAndBody()
    {
        var (context, entity, transform) = Scene();
        var builder = new SceneRenderDataBuilder(Substitute.For<ITextureFactory>(), null);
        using var cache = new StaticMeshCache();
        var view = new SceneView(Matrix4x4.Identity, Vector3.Zero);

        cache.BeginFrame();
        builder.Build(context, view, cache).Objects.Single().MergeCandidate.ShouldBeFalse();
        cache.CommitMergeWorldHistory();
        cache.BeginFrame();
        builder.Build(context, view, cache).Objects.Single().MergeCandidate.ShouldBeTrue();

        // Rebuilding before a commit still compares with the last completed frame.
        transform.SetWorldTransform(Matrix4x4.CreateTranslation(1, 0, 0));
        builder.Build(context, view, cache).Objects.Single().MergeCandidate.ShouldBeFalse();
        cache.CommitMergeWorldHistory();
        cache.BeginFrame();
        builder.Build(context, view, cache).Objects.Single().MergeCandidate.ShouldBeTrue();
        entity.AddComponent(new RigidBody2DComponent { BodyType = RigidBodyType.Dynamic });
        builder.Build(context, view, cache).Objects.Single().MergeCandidate.ShouldBeFalse();
        builder.Release();
    }

    [Fact]
    public void Lod_IsSharedAcrossPassesButRecomputedForTheNextFrameCamera()
    {
        var (context, entity, _) = Scene();
        entity.GetComponent<ModelRendererComponent>().ModelPath = "lod.glb";
        using var mesh = new Mesh("lod");
        mesh.Vertices.Add(new Mesh.Vertex(new Vector3(-1, -1, 0), Vector3.UnitY, Vector2.Zero, Vector3.UnitX, Vector3.UnitZ));
        mesh.Vertices.Add(new Mesh.Vertex(new Vector3(1, -1, 0), Vector3.UnitY, Vector2.Zero, Vector3.UnitX, Vector3.UnitZ));
        mesh.Vertices.Add(new Mesh.Vertex(new Vector3(0, 1, 0), Vector3.UnitY, Vector2.Zero, Vector3.UnitX, Vector3.UnitZ));
        mesh.Indices.AddRange([0u, 1u, 2u]);
        mesh.LodIndices.Add([0u, 1u, 2u]);
        mesh.LodErrors.Add(0.1f);
        var va = Substitute.For<IVertexArrayFactory>();
        va.Create().Returns(Substitute.For<IVertexArray>());
        var vb = Substitute.For<IVertexBufferFactory>();
        vb.Create(Arg.Any<List<Mesh.Vertex>>()).Returns(Substitute.For<IVertexBuffer>());
        var ib = Substitute.For<IIndexBufferFactory>();
        ib.Create(Arg.Any<uint[]>(), Arg.Any<int>()).Returns(Substitute.For<IIndexBuffer>());
        mesh.Initialize(va, vb, ib);
        using var model = new Model("lod.glb", [mesh]);
        var models = Substitute.For<IModelFactory>();
        models.Create(Arg.Any<string>()).Returns(model);
        var builder = new SceneRenderDataBuilder(Substitute.For<ITextureFactory>(), models);
        using var cache = new StaticMeshCache();
        var graphics = new MeshDrawRecordingGraphics3D();
        var renderer = new MeshPassRenderer(graphics, cache, null, null, null);
        var view = new SceneView(Matrix4x4.Identity, new Vector3(0, 0, 100),
            ViewportHeight: 100, FrustumHeightAtUnit: 2);
        var data = builder.Build(context, view);
        data.Surfaces.Single().LodLevel.ShouldBe(-1);
        renderer.DrawOpaque3D(data, Matrix4x4.Identity, view);
        data.Surfaces.Single().LodLevel.ShouldBe(1);
        renderer.DrawOpaque3D(data, Matrix4x4.Identity, view);
        data.Surfaces.Single().LodLevel.ShouldBe(1);

        view = view with { ViewPosition = new Vector3(0, 0, 2) };
        data = builder.Build(context, view);
        data.Surfaces.Single().LodLevel.ShouldBe(-1);
        renderer.DrawOpaque3D(data, Matrix4x4.Identity, view);
        data.Surfaces.Single().LodLevel.ShouldBe(0);
        builder.Release();
    }

    private static (Context, Entity, TransformComponent) Scene()
    {
        PathBuilder.UseProjectContext(new ProjectContext());
        var context = new Context();
        var entity = new Entity(1, "object");
        var transform = new TransformComponent();
        entity.AddComponent(transform);
        entity.AddComponent(new ModelRendererComponent());
        context.Register(entity);
        return (context, entity, transform);
    }
}
