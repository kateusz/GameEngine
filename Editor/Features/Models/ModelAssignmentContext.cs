using ECS;
using Engine.Scene;
using SceneComponents.Rendering;

namespace Editor.Features.Models;

/// <summary>The selection and component identities owned by one asset-picker gesture.</summary>
internal sealed class ModelAssignmentContext(IScene? scene,IEnumerable<Entity> targets)
{
    public IScene? Scene { get; }=scene;
    public (Entity Entity,ModelRendererComponent Renderer)[] Targets { get; }=targets.Distinct()
        .Select(e=>(e,e.GetComponent<ModelRendererComponent>())).ToArray();
    public bool IsCurrent(IScene? current) => ReferenceEquals(current,Scene) && Targets.All(t=>
        (Scene is null || (Scene.Context.Contains(t.Entity.Id) && ReferenceEquals(Scene.Context.GetById(t.Entity.Id),t.Entity)))
        && t.Entity.TryGetComponent<ModelRendererComponent>(out var renderer) && ReferenceEquals(renderer,t.Renderer));
}
