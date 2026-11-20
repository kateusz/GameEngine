using System.Numerics;
using Editor.Features.Animation;
using Engine.Animation.Assets;
using Engine.Renderer;
using Engine.Renderer.Buffers;
using Engine.Renderer.Buffers.FrameBuffer;
using Engine.Renderer.Buffers.VertexArray;
using Engine.Renderer.Meshes;
using Engine.Renderer.Models;
using Engine.Renderer.Pipeline;
using Engine.Renderer.Textures;
using NSubstitute;
using Shouldly;

namespace Editor.Tests.Animation;

public class AnimationPreviewRendererTests
{
    [Fact]
    public void ConsecutivePreviewFramesUnbindTheirFramebuffer()
    {
        var model=new Model(Path.GetFullPath("preview.glb"),[],animationData:new AnimatedModelData([new("root",-1,Matrix4x4.Identity)],[],[],[]));
        using var session=new AnimationPreviewSession(); session.Open(model,null);
        var models=Substitute.For<IModelFactory>(); models.Create(Arg.Any<string>()).Returns(model);
        var framebuffers=Substitute.For<IFrameBufferFactory>(); var target=Substitute.For<IFrameBuffer>();
        target.GetSpecification().Returns(new FrameBufferSpecification(64,64)); framebuffers.Create(Arg.Any<FrameBufferSpecification>()).Returns(target);
        var bound=false; target.When(t=>t.Bind()).Do(_=> { if(bound)throw new InvalidOperationException("Already bound"); bound=true; });
        target.When(t=>t.Unbind()).Do(_=> { bound.ShouldBeTrue(); bound=false; });
        var graphics=Substitute.For<IGraphics3DFactory>(); graphics.Create().Returns(new PreviewGraphics());
        using var renderer=new AnimationPreviewRenderer(graphics,Substitute.For<IGraphics2D>(),Substitute.For<IRendererAPI>(),
            Substitute.For<ITextureFactory>(),models,Substitute.For<IVertexArrayFactory>(),Substitute.For<IVertexBufferFactory>(),Substitute.For<IIndexBufferFactory>(),framebuffers);
        renderer.Render(session,64,64); bound.ShouldBeFalse(); renderer.Render(session,64,64); target.Received(2).Unbind();
    }

    private sealed class PreviewGraphics : IGraphics3D
    {
        public ShadowQuality ShadowQuality => new();
        public void BeginScene(in SceneView view) { }
        public void EndScene() { }
        public void DrawCube(Matrix4x4 transform,Vector4 color,int entityId=-1,Texture2D? texture=null,float tilingFactor=1,float metallic=0,float roughness=.5f,float ao=1,Vector3 emissive=default) { }
        public void DrawMesh(Matrix4x4 transform,Mesh mesh,Vector4 tint,int entityId=-1,float metallic=0,float roughness=.5f,float ao=1,Vector3 emissive=default) { }
        public void DrawMeshInstances(Mesh mesh,ReadOnlySpan<MeshDrawInstance> instances,int level=0) { }
        public void SetAmbientLight(Vector3 color,float strength) { }
        public void SetDirectionalLight(Vector3 direction,Vector3 color) { }
        public void SetPointLights(ReadOnlySpan<PointLightData> lights) { }
        public void BeginShadowPass(Matrix4x4 vp) { }
        public void BeginShadowCascade(Matrix4x4 vp,int cascade) { }
        public void EndShadowPass() { }
        public void SetDirectionalShadow(Matrix4x4 vp,bool enabled) { }
        public void SetFarDirectionalShadow(Matrix4x4 vp) { }
        public void SetShadowQuality(ShadowQuality quality) { }
        public bool BeginPointShadowFace(int index,int id,int face,Matrix4x4 vp,Vector3 position,float range) => false;
        public bool UseCachedPointShadow(int index,int id) => false;
        public void EndPointShadowFace() { }
        public void SetSkybox(string? path) { }
        public void DrawSkybox(Matrix4x4 vp) { }
        public void ResetStats() { }
        public Statistics GetStats() => new();
        public void Init() { }
        public void SetClearColor(Vector4 color) { }
        public void Clear() { }
        public void Dispose() { }
    }
}
