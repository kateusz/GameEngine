using ECS;
using ECS.Systems;
using Engine.Renderer.Pipeline;
using Engine.Renderer.Textures;

namespace Engine.Scene.Systems;

internal sealed class SceneRenderSystem(
    IGraphics2D graphics2D,
    ITextureFactory textureFactory,
    IContext context) : ISystem
{
    public int Priority => 150;

    public void OnUpdate(TimeSpan deltaTime)
    {
        if (!CameraQueries.TryGetPrimaryView(context, out var view))
            return;

        SceneRenderPipeline.RenderScene(context, graphics2D, textureFactory, view);
    }
}
