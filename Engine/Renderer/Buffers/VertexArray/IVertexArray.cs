namespace Engine.Renderer.Buffers.VertexArray;

public interface IVertexArray : IBindable
{
    public IList<IVertexBuffer> VertexBuffers { get; }
    public IIndexBuffer IndexBuffer { get; }
    
    void AddVertexBuffer(IVertexBuffer vertexBuffer);
    void AddVertexBuffer(IVertexBuffer vertexBuffer, uint firstAttribute);
    void SetIndexBuffer(IIndexBuffer indexBuffer);
}
