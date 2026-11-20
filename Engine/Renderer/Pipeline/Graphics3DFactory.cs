using Engine.Renderer.Buffers.FrameBuffer;
using Engine.Renderer.Meshes;
using Engine.Renderer.Shaders;

namespace Engine.Renderer.Pipeline;

internal sealed class Graphics3DFactory(IRendererAPI api,IShaderFactory shaders,IMeshFactory meshes,IFrameBufferFactory framebuffers) : IGraphics3DFactory
{
    public IGraphics3D Create()
    {
        var graphics=new Graphics3D(api,shaders,meshes,framebuffers);
        try { graphics.Init(); return graphics; }
        catch { graphics.Dispose(); throw; }
    }
}
