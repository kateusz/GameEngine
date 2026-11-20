using Engine.Renderer.Meshes;

using Engine.Animation.Assets;

namespace Engine.Renderer.Models;

public sealed class Model : IDisposable
{
    private bool _disposed;
    private static long _nextGeneration;

    public Model(string path, IReadOnlyList<Mesh> submeshes, ModelSceneNode? sceneGraph = null, AnimatedModelData? animationData = null)
    {
        Path = path;
        Submeshes = submeshes;
        SceneGraph = sceneGraph;
        AnimationData = animationData;
        Generation = Interlocked.Increment(ref _nextGeneration);
    }

    public string Path { get; }
    public IReadOnlyList<Mesh> Submeshes { get; }
    public ModelSceneNode? SceneGraph { get; }
    public AnimatedModelData? AnimationData { get; }
    public long Generation { get; }

    public void Dispose()
    {
        if (_disposed)
            return;

        foreach (var submesh in Submeshes)
            submesh.Dispose();

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
