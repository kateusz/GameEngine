using Engine.Renderer.Pipeline;
using Engine.Renderer.Textures;
using Engine.Scene;

namespace Benchmark;

public sealed class BenchmarkRunnerFactory(
    IGraphics2D graphics2D,
    SceneFactory sceneFactory,
    ITextureFactory textures)
{
    private Benchmark2DRunner? _twoD;

    public IBenchmarkRunner? Create(string category) => category switch
    {
        "2D" => TwoD(),
        _ => null
    };

    public void Prepare(string category)
    {
        if (category == "2D")
            TwoD().Load();
    }

    public void Dispose2D() => _twoD?.Dispose();

    private Benchmark2DRunner TwoD() => _twoD ??= new Benchmark2DRunner(graphics2D, sceneFactory, textures);
}
