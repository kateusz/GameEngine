using System.Numerics;
using ECS;
using Editor.Features.Scene;
using Engine.Renderer.Models;
using Engine.Scene;
using SceneComponents;
using SceneComponents.Rendering;

namespace Editor.Features.History.Commands;

public sealed class ReimportAnimatedModelCommand(IScene scene,Entity host,Model model,string path) : IUndoCommand
{
    private readonly int _hostId=host.Id;
    private EntitySubtreeSnapshot? _before;
    private EntitySubtreeSnapshot? _forward;
    public bool Execute()
    {
        if(model.AnimationData is null || !scene.Context.Contains(_hostId) || !ReferenceEquals(scene.Context.GetById(_hostId),host))return false;
        if(_forward is not null)
        {
            _forward.ValidateFreeIds(scene,scene.CollectSubtree(host).Select(e=>e.Id).ToHashSet());
            scene.DestroyEntity(host); _forward.Restore(scene,true); return true;
        }
        var current=scene.Context.GetById(_hostId); _before ??=EntitySubtreeSnapshot.CaptureForReimport(scene,current);
        // Preserve original component instances held by older commands. Only the forward
        // representation is edited; undo reinstates the untouched original objects.
        var replacements=current.GetAllComponents().Select(component=>component.Clone()).ToArray();
        foreach(var replacement in replacements)
        {
            current.RemoveComponent(replacement.GetType()); current.AddComponentDynamic(replacement);
        }
        // Static imports baked the selected mesh transform and pivot into their host.
        // Remove those known import transforms before the animated asset supplies them itself.
        if(current.TryGetComponent<ModelRendererComponent>(out var renderer) && current.TryGetComponent<TransformComponent>(out var transform))
        {
            var placement=Matrix4x4.CreateTranslation(-renderer.Pivot)*transform.GetTransform();
            if(!renderer.SuppressDraw && !string.IsNullOrWhiteSpace(renderer.ModelPath)
                && string.Equals(renderer.ModelPath.Replace('\\','/'),path.Replace('\\','/'),OperatingSystem.IsWindows()?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal)
                && model.SceneGraph is { } graph
                && (renderer.MeshIndex ?? graph.FirstMeshIndex) is int index
                && graph.TryGetMeshWorldTransform(index,out var imported) && Matrix4x4.Invert(imported,out var inverse))placement=inverse*placement;
            transform.Translation=Vector3.Zero; transform.Rotation=Vector3.Zero; transform.Scale=Vector3.One;
            ModelHierarchySpawner.ApplyLocalTransform(current,placement);
        }
        ModelHierarchySpawner.DestroyChildren(scene,current);
        ModelHierarchySpawner.ConfigureAnimatedHost(current,model,path);
        _forward=EntitySubtreeSnapshot.CaptureForReimport(scene,current); return true;
    }
    public void Undo()
    {
        if(_before is null || !scene.Context.Contains(_hostId))return;
        var current=scene.Context.GetById(_hostId);
        _before.ValidateFreeIds(scene,scene.CollectSubtree(current).Select(e=>e.Id).ToHashSet());
        scene.DestroyEntity(current); _before.Restore(scene,true);
    }
}
