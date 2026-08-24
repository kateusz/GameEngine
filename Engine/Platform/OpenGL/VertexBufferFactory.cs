using Engine.Platform.OpenGL.Buffers;
using Engine.Renderer.Buffers;

namespace Engine.Platform.OpenGL;

internal sealed class VertexBufferFactory : IVertexBufferFactory
{
    public IVertexBuffer Create(uint size) => new OpenGLVertexBuffer(size);
}
