using Audio;
using Engine.Core.Window;
using Engine.Events.Input;
using Engine.Events.Window;
using Engine.Input;
using Engine.Renderer;
using Engine.Renderer.Meshes;
using Engine.Renderer.Models;
using Engine.Renderer.Pipeline;
using Engine.Renderer.Shaders;
using Engine.Renderer.Textures;
using Engine.Scene;
using Input;
using Serilog;

namespace Engine.Core;

public abstract class Application : IApplication
{
    private static readonly ILogger Logger = Log.ForContext<Application>();

    private readonly IGameWindow _gameWindow;
    private readonly IRendererAPI _rendererApi;
    private readonly IGraphics2D _graphics2D;
    private readonly IGraphics3D _graphics3D;
    private readonly ITextureFactory _textureFactory;
    private readonly IShaderFactory _shaderFactory;
    private readonly IMeshFactory _meshFactory;
    private readonly IModelFactory _modelFactory;
    private readonly ISceneContext _sceneContext;
    private readonly IFrameCompositor? _frameCompositor;
    private readonly IAudio _audio;
    private readonly KeyboardInputState? _keyboardState;
    private readonly MouseInputState? _mouseState;
    private IInputSystem? _inputSystem;
    private readonly List<ILayer> _layersStack = [];

    private const double MaxDeltaTime = 0.25; // 250ms = 4 FPS minimum

    protected Application(
        IGameWindow gameWindow,
        IRendererAPI rendererApi,
        IGraphics2D graphics2D,
        IAudio audio,
        IGraphics3D graphics3D,
        ITextureFactory textureFactory,
        IShaderFactory shaderFactory,
        IMeshFactory meshFactory,
        IModelFactory modelFactory,
        ISceneContext sceneContext,
        IFrameCompositor? frameCompositor = null,
        ILayer? inputOverlay = null,
        IKeyboardInput? keyboardInput = null,
        IMouseInput? mouseInput = null)
    {
        _gameWindow = gameWindow;
        _rendererApi = rendererApi;
        _graphics2D = graphics2D;
        _audio = audio;
        _graphics3D = graphics3D;
        _textureFactory = textureFactory;
        _shaderFactory = shaderFactory;
        _meshFactory = meshFactory;
        _modelFactory = modelFactory;
        _sceneContext = sceneContext;
        _frameCompositor = frameCompositor;
        _keyboardState = keyboardInput as KeyboardInputState;
        _mouseState = mouseInput as MouseInputState;

        _gameWindow.OnWindowEvent += HandleWindowEvent;
        _gameWindow.OnInputEvent += HandleInputEvent;
        _gameWindow.OnClose += HandleGameWindowClose;
        _gameWindow.OnUpdate += HandleUpdate;
        _gameWindow.OnWindowLoad += HandleGameWindowOnLoad;

        if (inputOverlay != null)
            PushOverlay(inputOverlay);
    }

    /// <summary>
    /// Initializes core engine subsystems and attaches all registered layers.
    /// </summary>
    /// <remarks>
    /// INITIALIZATION OWNERSHIP: Application is responsible for initializing all core
    /// graphics and audio subsystems (RendererAPI, Graphics2D, AudioEngine).
    /// Layers should NOT call Init() on these subsystems - they are guaranteed to be
    /// initialized before layer.OnAttach() is called. This prevents double initialization
    /// and ensures consistent resource management across all application types
    /// (Editor, Runtime, Sandbox).
    /// </remarks>
    private void HandleGameWindowOnLoad(IInputSystem inputSystem)
    {
        _rendererApi.Init();
        _graphics2D.Init();
        _graphics3D.Init();
        _audio.Initialize();

        _inputSystem = inputSystem;

        foreach (var layer in _layersStack.ToArray())
            layer.OnAttach();
    }

    public void Run()
    {
        _gameWindow.Run();
    }

    public void PushLayer(ILayer layer)
    {
        _layersStack.Insert(0, layer);
    }

    public void PushOverlay(ILayer overlay)
    {
        _layersStack.Add(overlay);
    }

    public void PopOverlay(ILayer overlay)
    {
        if (_layersStack.Remove(overlay))
            SafeDetachLayer(overlay);
    }

    public void PopLayer(ILayer layer)
    {
        if (_layersStack.Remove(layer))
            SafeDetachLayer(layer);
    }

    private static void SafeDetachLayer(ILayer layer)
    {
        try
        {
            layer.OnDetach();
        }
        catch (Exception ex)
        {
            Logger.Error(ex, $"Error detaching layer {layer.GetType().Name}");
        }
    }

    private void HandleUpdate(double platformDeltaTime)
    {
        var deltaTime = System.Math.Clamp(platformDeltaTime, 0.0, MaxDeltaTime);

        if (System.Math.Abs(deltaTime - platformDeltaTime) > double.Epsilon && platformDeltaTime > MaxDeltaTime)
        {
            Logger.Warning("Frame spike detected: {DeltaMs:F2}ms, clamping to {MaxDeltaMs}ms",
                platformDeltaTime * 1000, MaxDeltaTime * 1000);
        }

        var elapsed = TimeSpan.FromSeconds(deltaTime);
        _modelFactory.BeginFrame();
        try
        {
            _inputSystem?.Update(elapsed);
            for (var index = _layersStack.Count - 1; index >= 0; index--)
                _layersStack[index].OnUpdate(elapsed);
            _sceneContext.FlushPendingLoad();
            _audio.Update(elapsed);
            _frameCompositor?.BeginFrame(elapsed);
            try
            {
                for (var index = _layersStack.Count - 1; index >= 0; index--)
                    _layersStack[index].Draw();
            }
            finally { _frameCompositor?.EndFrame(); }
        }
        finally
        {
            _modelFactory.EndFrame();
            _keyboardState?.EndFrame();
            _mouseState?.EndFrame();
        }
    }

    private void HandleWindowEvent(WindowEvent @event)
    {
        for (var index = _layersStack.Count - 1; index >= 0; index--)
        {
            _layersStack[index].HandleWindowEvent(@event);
            if (@event.IsHandled)
                break;
        }
    }

    private void HandleInputEvent(InputEvent windowEvent)
    {
        _keyboardState?.Apply(windowEvent);
        _mouseState?.Apply(windowEvent);

        for (var index = _layersStack.Count - 1; index >= 0; index--)
        {
            _layersStack[index].HandleInputEvent(windowEvent);
            if (windowEvent.IsHandled)
                break;
        }
    }

    private void HandleGameWindowClose(WindowCloseEvent @event)
    {
        for (var index = _layersStack.Count - 1; index >= 0; index--)
            SafeDetachLayer(_layersStack[index]);

        _layersStack.Clear();
        // Retire scene render systems before any shared GPU assets or the context.
        _sceneContext.ActiveScene?.Dispose();
        _graphics2D?.Dispose();
        _graphics3D?.Dispose();
        _modelFactory.Dispose();
        _meshFactory.Dispose();
        _shaderFactory.Dispose();
        _textureFactory.Dispose();
        _audio.Dispose();
        _inputSystem?.Dispose();
    }
}
