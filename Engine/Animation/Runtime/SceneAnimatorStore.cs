using ECS;
using Engine.Animation.Controllers;
using Engine.Project;
using Engine.Renderer.Models;
using SceneComponents.Animation;
using SceneComponents.Rendering;

namespace Engine.Animation.Runtime;

public sealed class SceneAnimatorStore : IAnimationPoseSource
{
    private sealed record Entry(Entity Entity, AnimatorComponent Component, Model Model, string? ControllerPath,
        string? StartClip, bool Autoplay, bool Loop, AnimatorInstance Instance)
    {
        public AnimationPoseSnapshot? Snapshot { get; set; }
    }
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
            entry.Instance.Detach(ReferenceEquals(entry.Component,component)); _instances.Remove(entity.Id);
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

    private sealed record FailureKey(Entity Entity,AnimatorComponent Component,long Generation,string? Controller,string? Clip,bool Autoplay,bool Loop,string? Resolved,long Modified,long Length,ModelRendererComponent? Renderer,int? MeshIndex,bool SuppressDraw);
    private readonly Dictionary<int,FailureKey> _failures=[];
    public bool TryGetOrCreate(Entity entity, Model model, out AnimatorInstance instance)
    {
        instance=null!;
        var c=entity.GetComponent<AnimatorComponent>();
        if(_context.Contains(entity.Id) && ReferenceEquals(_context.GetById(entity.Id),entity)
            && _instances.TryGetValue(entity.Id,out var active) && ReferenceEquals(active.Entity,entity) && ReferenceEquals(active.Component,c)
            && active.Model.Generation==model.Generation && active.ControllerPath==c.ControllerPath
            && active.StartClip==c.StartClipId && active.Autoplay==c.Autoplay && active.Loop==c.Loop
            && (!entity.TryGetComponent<ModelRendererComponent>(out var activeRenderer) || (activeRenderer.MeshIndex is null && !activeRenderer.SuppressDraw)))
        { instance=active.Instance; return true; }
        string? resolved=null; long modified=0,length=0;
        try
        {
            if(!string.IsNullOrWhiteSpace(c.ControllerPath))
            {
                resolved=_resolve(c.ControllerPath); var info=new FileInfo(resolved);
                if(info.Exists) { modified=info.LastWriteTimeUtc.Ticks; length=info.Length; }
            }
        }
        catch(Exception e) when(e is ArgumentException or IOException or UnauthorizedAccessException or InvalidOperationException)
        { c.Status=AnimatorStatus.Error; c.LastError=e.Message; return false; }
        entity.TryGetComponent<ModelRendererComponent>(out var renderer);
        var key=new FailureKey(entity,c,model.Generation,c.ControllerPath,c.StartClipId,c.Autoplay,c.Loop,resolved,modified,length,renderer,renderer?.MeshIndex,renderer?.SuppressDraw??false);
        if(_failures.TryGetValue(entity.Id,out var previous) && previous==key)return false;
        try { instance=GetOrCreate(entity,model); _failures.Remove(entity.Id); return true; }
        catch(Exception e) when(e is ArgumentException or IOException or UnauthorizedAccessException or InvalidOperationException)
        { _failures[entity.Id]=key; c.Status=AnimatorStatus.Error; c.LastError=e.Message; return false; }
    }

    public bool TryGet(int entityId, out AnimatorInstance instance)
    {
        if (_instances.TryGetValue(entityId, out var entry)) { instance = entry.Instance; return true; }
        instance = null!; return false;
    }

    public bool TryGetPose(Context context, int entityId, out AnimationPoseSnapshot? pose)
    {
        pose=null;
        if (!ReferenceEquals(context,_context) || !_instances.TryGetValue(entityId,out var entry)
            || !context.Contains(entityId) || !ReferenceEquals(context.GetById(entityId),entry.Entity)
            || !entry.Entity.TryGetComponent<AnimatorComponent>(out var component) || !ReferenceEquals(component,entry.Component)) return false;
        var evaluated=entry.Instance.Playback.Pose;
        if (entry.Snapshot is null || entry.Snapshot.Revision!=evaluated.Revision)
            entry.Snapshot=new(entry.Model,evaluated);
        pose=entry.Snapshot; return true;
    }

    public void RemoveMissing(Context context)
    {
        foreach(var (id,failure) in _failures.ToArray())
            if(!context.Contains(id) || !ReferenceEquals(context.GetById(id),failure.Entity)
                || !failure.Entity.TryGetComponent<AnimatorComponent>(out var c) || !ReferenceEquals(c,failure.Component))_failures.Remove(id);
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
        _instances.Clear(); _failures.Clear();
    }

    private static ArgumentException Error(AnimatorComponent component, string message)
    {
        component.Status = AnimatorStatus.Error; component.LastError = message; return new(message);
    }
}
