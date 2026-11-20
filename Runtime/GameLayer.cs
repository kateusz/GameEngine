using System.Numerics;
using ECS.Systems;
using Engine.Core;
using Engine.Core.Window;
using Engine.Events.Input;
using Engine.Events.Window;
using Engine.Project;
using Engine.Renderer.Pipeline;
using Engine.Scene;
using Engine.Scene.Serializer;
using Serilog;

namespace Runtime;

public class GameLayer(
    IGraphics2D graphics2D,
    IGraphics3D graphics3D,
    ISceneContext sceneContext,
    SceneFactory sceneFactory,
    ISceneSerializer sceneSerializer,
    IPointerSurface pointerSurface,
    IGameWindow gameWindow,
    GameConfiguration gameConfig,
    Func<IEnumerable<IGameSystem>> resolveGameSystems,
    FxaaPass fxaaPass,
    TonemapPass tonemapPass)
    : ILayer
{
    private static readonly ILogger Logger = Log.ForContext<GameLayer>();

    public void OnAttach()
    {
        Logger.Information("Game layer attached.");

        if (!GameConfiguration.TryResolveStartupSceneFile(
                AppContext.BaseDirectory,
                gameConfig.StartupScenePath,
                out var startupScenePath))
        {
            throw new InvalidOperationException(
                $"Startup scene not found: {gameConfig.StartupScenePath} (base directory: {AppContext.BaseDirectory})");
        }

        Logger.Information("Loading startup scene from: {Path}", startupScenePath);

        var scene = sceneFactory.Create(Path.GetFileNameWithoutExtension(startupScenePath));
        try
        {
            sceneSerializer.Deserialize(scene, startupScenePath);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to load startup scene: {startupScenePath}", ex);
        }

        sceneContext.SetScene(scene);
        RuntimeSceneStarter.Start(scene, sceneContext, resolveGameSystems());

        var size = gameWindow.ClientSize;
        scene.OnViewportResize((uint)size.X, (uint)size.Y);
        Logger.Information("Startup scene loaded successfully");
    }

    public void OnDetach()
    {
        Logger.Information("Game layer detached.");

        sceneContext.ActiveScene?.OnRuntimeStop();
        sceneContext.ActiveScene?.Dispose();
    }

    public void OnUpdate(TimeSpan timeSpan)
    {
        if (sceneContext.ActiveScene is not { } scene)
            return;

        pointerSurface.Set(Vector2.Zero, gameWindow.ClientSize);

        var size = gameWindow.ClientSize;
        var scale = gameWindow.ContentScale;
        var hdr = fxaaPass.DrawScene((uint)(size.X * scale), (uint)(size.Y * scale), () =>
        {
            graphics3D.SetSkybox(scene.Skybox);
            graphics2D.SetClearColor(scene.BackgroundColor);
            graphics2D.Clear();
            scene.OnUpdateRuntime(timeSpan);
        });
        if (hdr == null)
            return;

        // Single-sample today; resolves as soon as the scene target gains MSAA samples.
        var sceneTarget = hdr.ResolveMultisampled() ?? hdr;

        if (fxaaPass.Available)
        {
            var ldr = tonemapPass.Resolve(sceneTarget);
            if (ldr == null)
                return;

            var ldrSize = ldr.GetSpecification();
            fxaaPass.Apply(ldr.GetColorAttachmentRendererId(), ldrSize.Width, ldrSize.Height, dest: null);
        }
        else
        {
            var hdrSize = sceneTarget.GetSpecification();
            tonemapPass.Draw(sceneTarget.GetColorAttachmentRendererId(), hdrSize.Width, hdrSize.Height, dest: null);
        }
    }

    public void HandleInputEvent(InputEvent windowEvent) { }

    public void HandleWindowEvent(WindowEvent windowEvent)
    {
        if (windowEvent is WindowResizeEvent resizeEvent)
        {
            Logger.Information("GameLayer: Window resized: {Width}x{Height}", resizeEvent.Width, resizeEvent.Height);
            sceneContext.ActiveScene?.OnViewportResize((uint)resizeEvent.Width, (uint)resizeEvent.Height);
        }
    }

    public void Draw() { }
}
