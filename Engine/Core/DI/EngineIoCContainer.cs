using Audio;
using DryIoc;
using ECS;
using Engine.Audio;
using Engine.Core.Window;
using Engine.Input;
using Engine.Platform.OpenAL;
using Engine.Platform.OpenAL.Effects;
using Engine.Platform.OpenGL;
using Engine.Platform.SilkNet;
using Silk.NET.OpenAL;
using Engine.Physics;
using Engine.Project;
using Engine.Renderer;
using Engine.Renderer.Buffers;
using Engine.Renderer.Buffers.FrameBuffer;
using Engine.Renderer.Shaders;
using Engine.Renderer.Textures;
using Engine.Renderer.Buffers.VertexArray;
using Engine.Renderer.Meshes;
using Engine.Renderer.Models;
using Engine.Renderer.Pipeline;
using Engine.Scene;
using Engine.Scene.Serializer;
using Engine.Scene.Systems;
using Engine.Scripting;
using Input;
using Scripting;
using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace Engine.Core.DI;

public static class EngineIoCContainer
{
    public static void RegisterCore(Container container)
    {
        container.Register<IRendererApiConfig>(Reuse.Singleton,
            made: Made.Of(() => new RendererApiConfig(ApiType.SilkNet))
        );
        container.Register<IRendererAPI, OpenGLRendererApi>(Reuse.Singleton);
        container.Register<IGraphicsContext, SilkNetGraphicsContext>(Reuse.Singleton);

        container.Register<IScriptEngine, ScriptEngine>(Reuse.Singleton);
        GameAssemblyContainerRegistration.RegisterGameSystemsResolver(container);
        container.Register<IProjectContext, ProjectContext>(Reuse.Singleton);
        container.RegisterInitializer<IProjectContext>((ctx, _) => PathBuilder.UseProjectContext(ctx));
        container.Register<KeyboardInputState>(Reuse.Singleton);
        container.RegisterMapping<IKeyboardInput, KeyboardInputState>();
        container.Register<MouseInputState>(Reuse.Singleton);
        container.RegisterMapping<IMouseInput, MouseInputState>();
        container.Register<PointerSurface>(Reuse.Singleton);
        container.RegisterMapping<IPointerSurface, PointerSurface>();
        container.Register<DebugSettings>(Reuse.Singleton);

        RegisterFactories(container);
        
        container.Register<AssimpModelImporter>(Reuse.Singleton);

        container.Register<IGraphics2D, Graphics2D>(Reuse.Singleton);
        container.Register<IGraphics3D, Graphics3D>(Reuse.Singleton);
        container.Register<IGraphics3DFactory, Graphics3DFactory>(Reuse.Singleton);
        container.Register<FxaaPass>(Reuse.Singleton);
        container.Register<TonemapPass>(Reuse.Singleton);
        container.RegisterDelegate<AL>(_ => AL.GetApi(true), Reuse.Singleton);
        container.RegisterDelegate<ALContext>(_ => ALContext.GetApi(true), Reuse.Singleton);
        container.Register<IAudio, OpenALAudioEngine>(Reuse.Singleton);
        container.Register<IAudioEffectFactory, OpenALAudioEffectFactory>(Reuse.Singleton);
        container.Register<AudioPlaybackService>(Reuse.Singleton);
        container.RegisterMapping<IAudioPlayback, AudioPlaybackService>();

        container.Register<SceneFactory>(Reuse.Singleton);
        container.Register<IPhysicsBackendConfig>(Reuse.Singleton,
            made: Made.Of(() => new PhysicsBackendConfig(PhysicsBackendType.Box2D)));
        container.Register<IPhysicsWorldFactory, PhysicsWorldFactory>(Reuse.Singleton);
        container.Register<ISceneSystemsFactory, SceneSystemsFactory>(Reuse.Singleton);

        container.Register<ISceneContext, SceneContext>(Reuse.Singleton);

        container.RegisterDelegate<ECS.Context>(
            r => r.Resolve<ISceneContext>().ActiveScene?.Context
                 ?? throw new InvalidOperationException("Cannot resolve ECS.Context without an active scene."));

        container.RegisterDelegate<IPhysicsContacts>(r =>
            r.Resolve<ISceneContext>().ActiveScene?.PhysicsContacts
            ?? NullPhysicsContacts.Instance);

        container.RegisterDelegate<IPhysicsQueries>(r =>
            r.Resolve<ISceneContext>().ActiveScene?.PhysicsQueries
            ?? NullPhysicsQueries.Instance);

        container.RegisterDelegate<IEntityHierarchy>(r =>
            r.Resolve<ISceneContext>().ActiveScene
            ?? (IEntityHierarchy)NullEntityHierarchy.Instance);

        container.RegisterDelegate<ICameraQueries>(r =>
            r.Resolve<ISceneContext>().ActiveScene?.CameraQueries
            ?? NullCameraQueries.Instance);

        container.Register<SerializerOptions>(Reuse.Singleton);
        container.Register<ComponentSerializerRegistry>(Reuse.Singleton);
        container.RegisterMapping<IComponentSerializerRegistry, ComponentSerializerRegistry>();
        container.Register<IPrefabSerializer, PrefabSerializer>(Reuse.Singleton);
        container.Register<ISceneSerializer, SceneSerializer>(Reuse.Singleton);
    }

    public static void RegisterWindowing(Container container, EngineHostOptions hostOptions)
    {
        container.RegisterInstance(hostOptions);
        var windowOptions = WindowOptions.Default;
        windowOptions.API = new GraphicsAPI(
            ContextAPI.OpenGL,
            ContextProfile.Core,
            ContextFlags.ForwardCompatible,
            new APIVersion(4, 1));
        windowOptions.Size = new Vector2D<int>(hostOptions.WindowWidth, hostOptions.WindowHeight);
        windowOptions.Title = hostOptions.WindowTitle;
        windowOptions.WindowState = hostOptions.Fullscreen
            ? WindowState.Fullscreen
            : hostOptions.Maximized
                ? WindowState.Maximized
                : WindowState.Normal;
        windowOptions.VSync = hostOptions.VSync;
        if (hostOptions.TargetFrameRate > 0)
        {
            // FramesPerSecond only gates the Render callback, which SilkNetGameWindow never registers
            // (it renders from window.Update), so the cap has to be applied to Update as well.
            windowOptions.FramesPerSecond = hostOptions.TargetFrameRate;
            windowOptions.UpdatesPerSecond = hostOptions.TargetFrameRate;
        }

        container.Register<IWindow>(Reuse.Singleton,
            made: Made.Of(() => Silk.NET.Windowing.Window.Create(windowOptions)),
            setup: Setup.With(preventDisposal: true)
        );
        container.Register<IGameWindowFactory, GameWindowFactory>(Reuse.Singleton);
        container.Register<IGameWindow>(
            made: Made.Of(
                r => ServiceInfo.Of<IGameWindowFactory>(),
                f => f.Create()
            ),
            reuse: Reuse.Singleton
        );

        container.RegisterDelegate<IContentScaleProvider>(r => r.Resolve<IGameWindow>(), Reuse.Singleton);
        container.Register<LodViewportHeight>(Reuse.Singleton);
    }

    private static void RegisterFactories(Container container)
    {
        container.Register<ITextureFactory, TextureFactory>(Reuse.Singleton);
        container.Register<IShaderFactory, ShaderFactory>(Reuse.Singleton);
        container.Register<IMeshFactory, MeshFactory>(Reuse.Singleton);
        container.Register<IModelFactory, ModelFactory>(Reuse.Singleton);
        container.Register<IVertexBufferFactory, VertexBufferFactory>(Reuse.Singleton);
        container.Register<IIndexBufferFactory, IndexBufferFactory>(Reuse.Singleton);
        container.Register<IFrameBufferFactory, FrameBufferFactory>(Reuse.Singleton);
        container.Register<IVertexArrayFactory, VertexArrayFactory>(Reuse.Singleton);
    }
}
