using System.Numerics;
using Engine.Animation.Runtime;
using Engine.Renderer;
using Engine.Renderer.Buffers;
using Engine.Renderer.Buffers.FrameBuffer;
using Engine.Renderer.Buffers.VertexArray;
using Engine.Renderer.Models;
using Engine.Renderer.Pipeline;
using Engine.Renderer.Textures;
using Engine.Scene;

namespace Editor.Features.Animation;

public sealed class AnimationPreviewRenderer(IGraphics3DFactory graphicsFactory,IGraphics2D graphics2D,
    IRendererAPI api,ITextureFactory textures,IModelFactory models,IVertexArrayFactory arrays,
    IVertexBufferFactory vertices,IIndexBufferFactory indices,IFrameBufferFactory framebuffers) : IDisposable
{
    private IGraphics3D? _graphics;
    private SceneRenderPipeline? _pipeline;
    private IFrameBuffer? _target;
    private AnimationPreviewSession? _session;
    public float Yaw { get; set; }=.35f;
    public float Pitch { get; set; }=.15f;
    public float DistanceScale { get; set; }=1;
    internal uint Render(AnimationPreviewSession session,uint width,uint height)
    {
        if(session.IsClosed || session.Model is null)return 0;
        var targetState=api.CaptureTargetState(); var renderState=api.CaptureState();
        IFrameBuffer? boundTarget=null;
        try
        {
            if(!ReferenceEquals(session,_session))
            {
                Release(); _session=session; _graphics=graphicsFactory.Create();
                _pipeline=new(graphics2D,_graphics,textures,models,arrays,vertices,indices,framebuffers,session.Store);
            }
            width=System.Math.Clamp(width,64,2048); height=System.Math.Clamp(height,64,2048);
            _target ??=framebuffers.Create(new(width,height) { AttachmentsSpec=new([
                new(FrameBufferTextureFormat.RGBA8),new(FrameBufferTextureFormat.RED_INTEGER),new(FrameBufferTextureFormat.Depth)]) });
            var spec=_target.GetSpecification(); if(spec.Width!=width || spec.Height!=height)_target.Resize(width,height);
            session.Store.TryGetPose(session.Context,1,out var pose);
            var center=pose is null ? Vector3.Zero : (pose.Bounds.Min+pose.Bounds.Max)*.5f;
            var radius=pose is null ? 1 : MathF.Max(.1f,(pose.Bounds.Max-pose.Bounds.Min).Length()*.5f);
            var direction=new Vector3(MathF.Sin(Yaw)*MathF.Cos(Pitch),MathF.Sin(Pitch),MathF.Cos(Yaw)*MathF.Cos(Pitch));
            var distance=radius*3*DistanceScale;
            var eye=center+direction*distance;
            var vp=Matrix4x4.CreateLookAt(eye,center,Vector3.UnitY)*Matrix4x4.CreatePerspectiveFieldOfView(.8f,(float)width/height,MathF.Max(.001f,radius*.01f),radius*100);
            _target.Bind(); boundTarget=_target; api.SetViewport(0,0,width,height); api.SetDepthWrite(true); api.SetBlend(false);
            api.SetClearColor(new(.08f,.09f,.11f,1)); api.Clear(); _target.ClearAttachment(1,-1);
            _pipeline!.RenderScene(session.Context,new(vp,eye,PointShadows:false,DirectionalShadows:false,ViewportHeight:height));
            return _target.GetColorAttachmentRendererId();
        }
        finally
        {
            try { boundTarget?.Unbind(); }
            finally { api.RestoreTargetState(targetState); api.RestoreState(renderState); }
        }
    }
    public void Release()
    {
        _pipeline?.Dispose(); _pipeline=null; _target?.Dispose(); _target=null;
        _graphics?.Dispose(); _graphics=null; _session=null;
    }
    public void Dispose() => Release();
}
