using ECS;
using ECS.Systems;
using Engine.Animation.Runtime;
using Engine.Renderer.Models;
using SceneComponents.Animation;
using SceneComponents.Rendering;

namespace Engine.Scene.Systems;

internal sealed class AnimationSystem(Context context, IModelFactory models, SceneAnimatorStore store) : ISystem
{
    public int Priority => 120;
    public void OnInit() => store.Clear();
    public void OnShutdown()
    {
        store.Clear();
        foreach (var (_, component) in context.View<AnimatorComponent>()) component.ResetRuntime();
    }
    public void OnUpdate(TimeSpan deltaTime)
    {
        store.RemoveMissing(context);
        foreach (var (entity, component, renderer) in context.View<AnimatorComponent, ModelRendererComponent>())
        {
            try
            {
                if (string.IsNullOrWhiteSpace(renderer.ModelPath)) throw new ArgumentException("Animator requires a model asset.");
                var model = models.Create(store.Resolve(renderer.ModelPath)) ?? throw new ArgumentException("Animator model is unavailable.");
                if(store.TryGetOrCreate(entity,model,out var instance))instance.Tick(deltaTime.TotalSeconds);
            }
            catch (Exception e) when (e is ArgumentException or IOException or InvalidOperationException or UnauthorizedAccessException)
            {
                component.Status = AnimatorStatus.Error; component.LastError = e.Message;
            }
        }
    }
}
