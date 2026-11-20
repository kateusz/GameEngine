using ECS;
using Engine.Animation.Controllers;
using Engine.Project;
using Engine.Renderer.Models;
using SceneComponents.Animation;
using SceneComponents.Rendering;

namespace Engine.Animation.Runtime;

public sealed class SceneAnimatorStore
{
    private sealed record Entry(Entity Entity, AnimatorComponent Component, Model Model, string? ControllerPath,
        string? StartClip, bool Autoplay, bool Loop, AnimatorInstance Instance);
    private readonly Context _context;
    private readonly Func<string, string> _resolve;
    private readonly Func<string, AnimationControllerDefinition?> _load;
    private readonly Dictionary<int, Entry> _instances = [];

    public SceneAnimatorStore(Context context, Func<string,string>? resolvePath = null,
        Func<string,AnimationControllerDefinition?>? loadController = null)
    {
        _context = context; _resolve = resolvePath ?? PathBuilder.Resolve;
        _load = loadController ?? (path => AnimationControllerSerializer.TryLoad(path, out var result, out var error)
            ? result : throw new ArgumentException(error));
    }

    internal string Resolve(string path) => _resolve(path);

    public AnimatorInstance GetOrCreate(Entity entity, Model model)
    {
        if (!_context.Contains(entity.Id) || !ReferenceEquals(_context.GetById(entity.Id), entity)) throw new ArgumentException("Animation entity is no longer in this scene.");
        var component = entity.GetComponent<AnimatorComponent>();
        if (entity.TryGetComponent<ModelRendererComponent>(out var renderer) && (renderer.MeshIndex is not null || renderer.SuppressDraw))
            throw Error(component, "A legacy unpacked model requires explicit reimport as an animated model.");
        if (_instances.TryGetValue(entity.Id, out var entry))
        {
            if (ReferenceEquals(entry.Entity, entity) && ReferenceEquals(entry.Component, component)
                && entry.Model.Generation == model.Generation && entry.ControllerPath == component.ControllerPath
                && entry.StartClip == component.StartClipId && entry.Autoplay == component.Autoplay && entry.Loop == component.Loop) return entry.Instance;
            entry.Instance.Detach(); _instances.Remove(entity.Id);
        }
        try
        {
            AnimationControllerDefinition? definition = null;
            if (!string.IsNullOrWhiteSpace(component.ControllerPath))
            {
                definition = _load(_resolve(component.ControllerPath)) ?? throw new ArgumentException("Animation controller could not be loaded.");
                var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                if (!string.Equals(Path.GetFullPath(_resolve(definition.ModelPath)), Path.GetFullPath(model.Path), comparison))
                    throw new ArgumentException("Animation controller and Model Renderer must reference the same model asset.");
            }
            var instance = new AnimatorInstance(component, model, definition);
            _instances[entity.Id] = new(entity, component, model, component.ControllerPath, component.StartClipId, component.Autoplay, component.Loop, instance);
            return instance;
        }
        catch (Exception e) when (e is ArgumentException or IOException or InvalidOperationException or UnauthorizedAccessException)
        {
            throw Error(component, e.Message);
        }
    }

    public bool TryGet(int entityId, out AnimatorInstance instance)
    {
        if (_instances.TryGetValue(entityId, out var entry)) { instance = entry.Instance; return true; }
        instance = null!; return false;
    }

    public void RemoveMissing(Context context)
    {
        foreach (var (id, entry) in _instances.ToArray())
            if (!context.Contains(id) || !ReferenceEquals(context.GetById(id), entry.Entity)
                || !entry.Entity.TryGetComponent<AnimatorComponent>(out var component) || !ReferenceEquals(component, entry.Component)
                || !entry.Entity.TryGetComponent<ModelRendererComponent>(out var renderer) || renderer.MeshIndex is not null || renderer.SuppressDraw)
            {
                entry.Instance.Detach(); _instances.Remove(id);
            }
    }

    public void Clear()
    {
        foreach (var entry in _instances.Values) entry.Instance.Detach();
        _instances.Clear();
    }

    private static ArgumentException Error(AnimatorComponent component, string message)
    {
        component.Status = AnimatorStatus.Error; component.LastError = message; return new(message);
    }
}
