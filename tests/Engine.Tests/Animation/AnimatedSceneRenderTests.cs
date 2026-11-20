using System.Numerics;
using ECS;
using Engine.Animation.Runtime;
using Engine.Renderer;
using Engine.Renderer.Models;
using Engine.Renderer.Pipeline;
using Engine.Renderer.Textures;
using Engine.Renderer.Buffers;
using Engine.Renderer.Buffers.VertexArray;
using Engine.Renderer.Meshes;
using Engine.Scene;
using NSubstitute;
using SceneComponents;
using SceneComponents.Animation;
using SceneComponents.Rendering;
using Shouldly;

namespace Engine.Tests.Animation;

public class AnimatedSceneRenderTests
{
    private static (Context Context, Entity Entity, Model Model, IModelFactory Models) Character()
    {
        using var importer = new AssimpModelImporter();
        var path = Path.Combine(AppContext.BaseDirectory,"TestAssets","Animation","two-bones.glb");
        var source = importer.ImportSource(path)!;
        var arrays=Substitute.For<IVertexArrayFactory>(); arrays.Create().Returns(_ => Substitute.For<IVertexArray>());
        var indices=Substitute.For<IIndexBufferFactory>(); indices.Create(Arg.Any<uint[]>(),Arg.Any<int>()).Returns(Substitute.For<IIndexBuffer>());
        var meshes=source.Submeshes.Select(m =>
        {
            var mesh=new Mesh { SkinInfluences=m.SkinInfluences,Vertices=[..m.Vertices],Indices=[..m.Indices] };
            mesh.Initialize(arrays,new Buffers(),indices); return mesh;
        }).ToArray();
        var model = new Model(path,meshes,animationData:AnimatedBounds.Prepare(source,source.AnimationData!));
        var models=Substitute.For<IModelFactory>(); models.Create(Arg.Any<string>()).Returns(model);
        var context=new Context(); var entity=new Entity(1,"character");
        entity.AddComponent(new TransformComponent()); entity.AddComponent(new ModelRendererComponent { ModelPath=path });
        context.Register(entity); return (context,entity,model,models);
    }

    [Fact]
    public void SkinWithoutAnimatorDrawsBindPose()
    {
        var (context,_,model,models)=Character();
        var builder=new SceneRenderDataBuilder(Substitute.For<ITextureFactory>(),models);
        var frame=builder.Build(context,new SceneView(Matrix4x4.Identity));
        frame.Surfaces.Count(s => s.SkinIndex is not null).ShouldBe(model.AnimationData!.Skins.Length);
        frame.Surfaces.First(s => s.SkinIndex is not null).Pose!.ModelGeneration.ShouldBe(model.Generation);
    }

    [Fact]
    public void LegacyMeshIndexKeepsStaticGeometry()
    {
        var (context,entity,_,models)=Character(); entity.GetComponent<ModelRendererComponent>().MeshIndex=0;
        var frame=new SceneRenderDataBuilder(Substitute.For<ITextureFactory>(),models).Build(context,new SceneView(Matrix4x4.Identity));
        frame.Surfaces.Single().Pose.ShouldBeNull(); frame.Surfaces.Single().MeshToModel.ShouldBe(Matrix4x4.Identity);
    }

    [Fact]
    public void MixedModelDrawsRigidAccessoryAtItsNode()
    {
        var (context,_,model,models)=Character();
        var frame=new SceneRenderDataBuilder(Substitute.For<ITextureFactory>(),models).Build(context,new SceneView(Matrix4x4.Identity));
        var instance=model.AnimationData!.MeshInstances.First(i => i.SkinIndex is null);
        var surface=frame.Surfaces.Single(s => ReferenceEquals(s.Mesh,model.Submeshes[instance.MeshIndex]));
        surface.MeshToModel.Translation.Z.ShouldBe(1f);
    }

    [Fact]
    public void SecondRenderDoesNotAdvanceTimeAndSnapshotRemainsImmutable()
    {
        var (context,entity,model,models)=Character();
        entity.AddComponent(new AnimatorComponent { StartClipId=model.AnimationData!.Clips[0].Id });
        var store=new SceneAnimatorStore(context); var animator=store.GetOrCreate(entity,model); animator.Tick(.25);
        store.TryGetPose(context,1,out var before).ShouldBeTrue(); var matrices=before!.Globals.ToArray();
        var graphics=new Engine.Tests.Scene.SceneRenderPipelineShadowTests.RecordingGraphics3D();
        using var pipeline=new SceneRenderPipeline(Substitute.For<IGraphics2D>(),graphics,Substitute.For<ITextureFactory>(),models,animationPoseSource:store);
        var view=new SceneView(Matrix4x4.CreateScale(.2f)); pipeline.RenderScene(context,view); pipeline.RenderScene(context,view);
        animator.Playback.CurrentTime.ShouldBe(.25); animator.Tick(.25);
        before.Globals.ToArray().ShouldBe(matrices);
        store.TryGetPose(context,1,out var after).ShouldBeTrue(); after!.Revision.ShouldBeGreaterThan(before.Revision);
    }

    [Fact]
    public void AnimatedSurfaceNeverEntersMergeOrStaticInstanceBatch()
    {
        var (context,entity,model,models)=Character();
        var second=new Entity(2,"other"); second.AddComponent(new TransformComponent());
        second.AddComponent(new ModelRendererComponent { ModelPath=model.Path }); context.Register(second);
        var graphics=new Engine.Tests.Scene.SceneRenderPipelineShadowTests.RecordingGraphics3D();
        var draws=graphics.SkinnedDraws;
        using var pipeline=new SceneRenderPipeline(Substitute.For<IGraphics2D>(),graphics,Substitute.For<ITextureFactory>(),models);
        pipeline.RenderScene(context,new SceneView(Matrix4x4.CreateScale(.2f)));
        draws.Count.ShouldBe(2); draws.Select(d => d.EntityId).ShouldBe([entity.Id,second.Id]);
        graphics.GetStats().MergedGroups.ShouldBe(0);
    }

    [Fact]
    public void MovingJointWithSameAabbInvalidatesPointShadow()
    {
        var cache=new PointShadowCache(); var pose=new PointShadowCache.CasterPose(Matrix4x4.Identity,Aabb.UnitCube,true,1,1);
        cache.Replace([(1,pose)],[(2,new(Vector3.Zero,5))]);
        cache.NeedsRedraw(2,Vector3.Zero,5,[(1,pose with { PoseRevision=2 })]).ShouldBeTrue();
        cache.NeedsRedraw(2,Vector3.Zero,5,[(1,pose with { ModelGeneration=2 })]).ShouldBeTrue();
    }

    [Fact]
    public void PausedPoseDoesNotInvalidatePointShadow()
    {
        var cache=new PointShadowCache(); var pose=new PointShadowCache.CasterPose(Matrix4x4.Identity,Aabb.UnitCube,true,1,1);
        cache.Replace([(1,pose)],[(2,new(Vector3.Zero,5))]);
        cache.NeedsRedraw(2,Vector3.Zero,5,[(1,pose)]).ShouldBeFalse();
    }

    [Fact]
    public void FrustumIncludesExtendedLimb()
    {
        var (context,entity,model,models)=Character(); entity.AddComponent(new AnimatorComponent { StartClipId=model.AnimationData!.Clips[0].Id });
        var store=new SceneAnimatorStore(context); var animator=store.GetOrCreate(entity,model); animator.Tick(.75);
        var frame=new SceneRenderDataBuilder(Substitute.For<ITextureFactory>(),models,store).Build(context,new SceneView(Matrix4x4.Identity));
        var bounds=frame.Objects.Single().WorldBounds!.Value;
        bounds.Max.X.ShouldBeGreaterThan(3f);
    }

    private sealed class Buffers : IVertexBufferFactory
    {
        public IVertexBuffer Create(uint size) => Substitute.For<IVertexBuffer>();
        public IVertexBuffer Create(List<Mesh.Vertex> vertices) => Substitute.For<IVertexBuffer>();
        public IVertexBuffer Create(ReadOnlySpan<SkinVertex> vertices) => Substitute.For<IVertexBuffer>();
    }
}
