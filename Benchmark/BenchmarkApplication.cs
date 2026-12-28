using Audio;
using Engine.Core;
using Engine.Core.Window;
using Engine.Renderer;
using Engine.Renderer.Pipeline;
using Engine.Renderer.Shaders;
using Engine.Renderer.Textures;
using Ui.ImGui;

namespace Benchmark;

public class BenchmarkApplication(
    IGameWindow gameWindow,
    IRendererAPI rendererApi,
    IGraphics2D graphics2D,
    IAudio audio,
    ITextureFactory textureFactory,
    IShaderFactory shaderFactory,
    IImGuiLayer imGuiLayer)
    : Application(gameWindow, rendererApi, graphics2D, audio, textureFactory, shaderFactory, imGuiLayer, imGuiLayer);
