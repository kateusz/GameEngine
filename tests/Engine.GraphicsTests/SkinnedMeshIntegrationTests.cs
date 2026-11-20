using System.Numerics;
using System.Text.Json;
using Engine.Animation.Assets;
using Engine.Animation.Runtime;
using Engine.Core.DI;
using Engine.GraphicsTests.ImageRegression;
using Engine.Platform.OpenGL;
using Engine.Platform.SilkNet;
using Engine.Renderer;
using Engine.Renderer.Meshes;
using Engine.Renderer.Models;
using Engine.Renderer.Models.RuntimeMesh;
using Engine.Renderer.Pipeline;
using Engine.Scene;
using Engine.Scene.Cameras;
using Shouldly;
using Silk.NET.OpenGL;

namespace Engine.GraphicsTests;

[Collection("GraphicsIntegration")]
[Trait("Category","GraphicsIntegration")]
public class SkinnedMeshIntegrationTests(HeadlessGraphicsContextFixture fixture) : IClassFixture<HeadlessGraphicsContextFixture>
{
    [GraphicsFact]
    public void ImportedFixtureMovesHalfUnitAndKeepsPicking()
    {
        using var textures=new TextureFactory(new EngineHostOptions("skin-test",64,64));
        using var meshes=new MeshFactory(textures,fixture.VertexArrayFactory,fixture.VertexBufferFactory,fixture.IndexBufferFactory);
        using var graphics=new Graphics3D(fixture.RendererApi,fixture.ShaderFactory,meshes,fixture.FrameBufferFactory); graphics.Init();
        using var importer=new AssimpModelImporter();
        var path=Path.Combine(AppContext.BaseDirectory,"TestAssets","Animation","two-bones.glb"); var source=importer.ImportSource(path)!;
        var bytes=RuntimeMeshWriter.Serialize(source,new(1,new byte[32],RuntimeMeshFormat.ImporterVersion,RuntimeMeshFormat.AssimpPostProcessFlags));
        using var models=new ModelFactory(textures,new EngineHostOptions("skin-test",64,64),fixture.VertexArrayFactory,fixture.VertexBufferFactory,fixture.IndexBufferFactory);
        var model=models.Create(path,bytes)!; var data=model.AnimationData!;
        var pose=new AnimationPose(data); var locals=new LocalPose[data.Nodes.Length];
        var camera=new SceneCamera(); camera.SetOrthographic(1,-1,1); camera.SetViewportSize(64,64); var view=CameraViews.From(camera,Matrix4x4.Identity);
        using var target=fixture.FrameBufferFactory.Create(FramebufferTestSpecs.ColorAndEntityId());
        var skin=data.Skins[0]; var mesh=model.Submeshes[skin.MeshIndex];
        mesh.DoubleSided=true;
        using var emissive=textures.CreateFromRgba([255,255,255,255],1,1);
        mesh.EmissiveTexture=emissive; mesh.EmissiveFactor=new Vector3(.5f,0,0);
        using var shadowStore=new ShadowMapStore(fixture.FrameBufferFactory); graphics.BindShadowMapStore(shadowStore);
        using var previewGraphics=new Graphics3D(fixture.RendererApi,fixture.ShaderFactory,meshes,fixture.FrameBufferFactory); previewGraphics.Init();
        using var previewTarget=fixture.FrameBufferFactory.Create(FramebufferTestSpecs.ColorAndEntityId());
        var world=Matrix4x4.CreateTranslation(-2.25f,-.25f,0);
        var root=Path.Combine(AppContext.BaseDirectory,"TestResults","SkeletalAnimation"); Directory.CreateDirectory(root);
        foreach (var time in new[]{0.0,.5})
        {
            AnimationSampler.Sample(data,data.Clips.Single().Id,time,locals).ShouldBeTrue(); pose.Update(locals);
            target.Bind(); graphics.SetClearColor(new Vector4(0,0,0,1)); graphics.Clear(); target.ClearAttachment(1,-1);
            graphics.SetAmbientLight(Vector3.One,1); graphics.BeginScene(view);
            graphics.DrawSkinnedMesh(new(mesh,world,pose.Globals.Span[skin.NodeIndex],pose.GetPalette(0),Vector4.One,71));
            graphics.EndScene(); target.Unbind();
            var pixels=GlFramebufferCapture.ReadColorRgba8(target);
            File.WriteAllBytes(Path.Combine(root,time==0?"pose-bind.rgba":"pose-half-second.rgba"),pixels);
            target.ReadPixel(1,time==0?32:48,32).ShouldBe(71,Diagnostics(target));
            if (time>0) target.ReadPixel(1,32,32).ShouldBe(-1);
            var draw=new SkinnedMeshDraw(mesh,world,pose.Globals.Span[skin.NodeIndex],pose.GetPalette(0),Vector4.One,71);
            graphics.BeginShadowPass(view.ViewProjection); graphics.DrawSkinnedMesh(draw);
            graphics.DrawCube(Matrix4x4.CreateScale(.2f)*Matrix4x4.CreateTranslation(-.5f,0,0),Vector4.One);
            graphics.EndShadowPass();
            var directional=shadowStore.Directional!; var (width,height,_,_)=directional.GetSpecification();
            ReadDepth(directional,time==0?(int)width/2:(int)width*3/4,(int)height/2).ShouldBeLessThan(1f);
            ReadDepth(directional,(int)width/4,(int)height/2).ShouldBeLessThan(1f,"Static geometry following a skinned draw must use its own shader.");
            if (time>0) ReadDepth(directional,(int)width/2,(int)height/2).ShouldBe(1f,1e-5f);
            graphics.BeginPointShadowFace(0,331,0,view.ViewProjection,new Vector3(0,0,2),5).ShouldBeTrue();
            graphics.DrawSkinnedMesh(draw); graphics.EndPointShadowFace();
            shadowStore.TryGetPoint(331,out var point).ShouldBeTrue(); var (pointWidth,pointHeight,_,_)=point.GetSpecification();
            ReadDepth(point,time==0?(int)pointWidth/2:(int)pointWidth*3/4,(int)pointHeight/2).ShouldBeLessThan(1f);
            var pointTexture=point.GetDepthAttachmentRendererId();
            previewTarget.Bind(); previewGraphics.Clear(); previewGraphics.SetAmbientLight(Vector3.One,.25f);
            previewGraphics.BeginScene(new SceneView(Matrix4x4.CreateScale(.5f)));
            previewGraphics.DrawSkinnedMesh(draw with { Tint=new(.2f,.7f,.3f,1),EntityId=99 }); previewGraphics.EndScene(); previewTarget.Unbind();
            previewGraphics.ReleaseSceneResources();
            shadowStore.TryGetPoint(331,out var stillMainPoint).ShouldBeTrue(); stillMainPoint.GetDepthAttachmentRendererId().ShouldBe(pointTexture);
            target.Bind(); graphics.Clear(); target.ClearAttachment(1,-1); graphics.BeginScene(view); graphics.DrawSkinnedMesh(draw); graphics.EndScene(); target.Unbind();
            GlFramebufferCapture.ReadColorRgba8(target).ShouldBe(pixels,"Switching hosts must rebind frame, palette and material uniforms.");
        }
        File.WriteAllText(Path.Combine(root,"gpu.json"),JsonSerializer.Serialize(new
        {
            Width=64,Height=64,Vendor=SilkNetContext.GL.GetStringS(StringName.Vendor),Renderer=SilkNetContext.GL.GetStringS(StringName.Renderer),
            Version=SilkNetContext.GL.GetStringS(StringName.Version),ExpectedMovementX=.5,EntityId=71
        },new JsonSerializerOptions { WriteIndented=true }));
        fixture.RendererApi.GetError().ShouldBe(0);
        graphics.GetStats().DirectionalShadowDrawCalls.ShouldBe(4u);
        graphics.GetStats().PointShadowDrawCalls.ShouldBe(2u);
    }

    [GraphicsFact]
    public void FramebufferAndViewportRestoreAfterPreviewTarget()
    {
        using var main=fixture.FrameBufferFactory.Create(FramebufferTestSpecs.ColorAndEntityId());
        using var other=fixture.FrameBufferFactory.Create(FramebufferTestSpecs.ColorAndEntityId());
        main.Bind(); fixture.RendererApi.SetViewport(3,5,32,40); var saved=fixture.RendererApi.CaptureTargetState();
        other.Bind(); fixture.RendererApi.SetViewport(0,0,64,64); fixture.RendererApi.RestoreTargetState(saved);
        fixture.RendererApi.CaptureTargetState().ShouldBe(saved); main.Unbind(); fixture.RendererApi.GetError().ShouldBe(0);
    }

    [GraphicsFact]
    public void ZeroWeightsUseRigidTransformWithoutExtraJoint()
    {
        using var textures=new TextureFactory(new EngineHostOptions("rigid-skin",64,64));
        using var meshes=new MeshFactory(textures,fixture.VertexArrayFactory,fixture.VertexBufferFactory,fixture.IndexBufferFactory);
        using var graphics=new Graphics3D(fixture.RendererApi,fixture.ShaderFactory,meshes,fixture.FrameBufferFactory); graphics.Init();
        using var mesh=new Mesh();
        foreach (var p in new[]{new Vector3(-.25f,-.25f,0),new Vector3(.25f,-.25f,0),new Vector3(0,.25f,0)}) mesh.Vertices.Add(new() { Position=p,Normal=Vector3.UnitZ,Tangent=Vector3.UnitX });
        mesh.Indices.AddRange([0u,1u,2u]); mesh.SkinInfluences=new JointInfluence[3];
        mesh.Initialize(fixture.VertexArrayFactory,fixture.VertexBufferFactory,fixture.IndexBufferFactory);
        var camera=new SceneCamera(); camera.SetOrthographic(1,-1,1); camera.SetViewportSize(64,64);
        using var target=fixture.FrameBufferFactory.Create(FramebufferTestSpecs.ColorAndEntityId()); target.Bind();
        graphics.Clear(); target.ClearAttachment(1,-1); graphics.SetAmbientLight(Vector3.One,1); graphics.BeginScene(CameraViews.From(camera,Matrix4x4.Identity));
        graphics.DrawSkinnedMesh(new(mesh,Matrix4x4.Identity,Matrix4x4.CreateTranslation(.5f,0,0),new[]{Matrix4x4.CreateTranslation(-.5f,0,0)},Vector4.One,81));
        graphics.EndScene(); target.Unbind(); target.ReadPixel(1,48,32).ShouldBe(81,Diagnostics(target)); target.ReadPixel(1,32,32).ShouldBe(-1);
        fixture.RendererApi.GetError().ShouldBe(0);
    }

    private static unsafe string Diagnostics(Engine.Renderer.Buffers.FrameBuffer.IFrameBuffer target)
    {
        var values=new int[64*64]; var gl=SilkNetContext.GL; target.Bind(); gl.ReadBuffer(GLEnum.ColorAttachment1);
        fixed (int* ptr=values) gl.ReadPixels(0,0,64,64,PixelFormat.RedInteger,PixelType.Int,ptr);
        target.Unbind();
        var hits=values.Select((v,i)=>(v,i)).Where(x=>x.v!=-1).ToArray();
        return $"hits={hits.Length}, first={string.Join(';',hits.Take(8).Select(x=>$"{x.v}@{x.i%64},{x.i/64}"))}, GL={gl.GetError()}";
    }

    private static unsafe float ReadDepth(Engine.Renderer.Buffers.FrameBuffer.IFrameBuffer target,int x,int y)
    {
        target.Bind(); float value=0;
        SilkNetContext.GL.ReadPixels(x,y,1,1,PixelFormat.DepthComponent,PixelType.Float,&value);
        target.Unbind(); return value;
    }
}
