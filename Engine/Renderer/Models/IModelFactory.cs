namespace Engine.Renderer.Models;

public interface IModelFactory : IDisposable
{
    Model? Create(string path, byte[]? runtimeMeshBytes = null);
    bool IsCached(string path);
    /// <summary>Prepares a replacement on the GL thread; it becomes cached at the next BeginFrame.</summary>
    Model? Reload(string path, byte[] runtimeMeshBytes) => null;
    void BeginFrame() { }
    void EndFrame() { }
    void Clear();
}
