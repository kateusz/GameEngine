using ECS;
using Engine.Scene;
using SceneComponents;
using SceneComponents.Camera;

namespace Editor.Features.History.Commands;

/// <summary>
/// In-memory Clone-bag of a destroyed subtree.
/// </summary>
internal sealed class EntitySubtreeSnapshot
{
    private readonly IReadOnlyList<EntityBagEntry> _entries;

    private EntitySubtreeSnapshot(IReadOnlyList<EntityBagEntry> entries)
    {
        _entries = entries;
    }

    public static EntitySubtreeSnapshot Capture(IScene scene, Entity root)
    {
        var subtree = scene.CollectSubtree(root);
        var entries = new List<EntityBagEntry>(subtree.Count);

        foreach (var entity in subtree)
        {
            var components = entity.GetAllComponents()
                .Select(c => c.Clone())
                .ToList();
            entries.Add(new EntityBagEntry(entity.Id, entity.Name, components));
        }

        return new EntitySubtreeSnapshot(entries);
    }

    public static List<EntitySubtreeSnapshot> CaptureChildren(IScene scene, Entity root) =>
        scene.GetChildren(root).Select(child => Capture(scene, child)).ToList();

    /// <summary>Recreates entities with new IDs; returns remapped root id.</summary>
    public int Restore(IScene scene) => Restore(scene,false);

    internal void ValidateFreeIds(IScene scene,IReadOnlySet<int>? replacing=null)
    {
        foreach(var entry in _entries)
            if(scene.Context.Contains(entry.OldId) && replacing?.Contains(entry.OldId)!=true)
                throw new InvalidOperationException($"Cannot restore entity #{entry.OldId}: its original ID is already occupied.");
    }
    public int Restore(IScene scene,bool preserveIds)
    {
        if(preserveIds)ValidateFreeIds(scene);
        var idMap = new Dictionary<int, int>(_entries.Count);
        Entity? rootClone = null;

        foreach (var entry in _entries)
        {
            var clone = preserveIds ? new Entity(entry.OldId,entry.Name) : scene.CreateEntity(entry.Name);
            if(preserveIds)scene.AddEntity(clone);
            idMap[entry.OldId] = clone.Id;

            foreach (var component in entry.Components)
                clone.AddComponentDynamic(component.Clone());

            rootClone ??= clone;
        }

        foreach (var (_, newId) in idMap)
        {
            var clone = scene.Context.GetById(newId);
            if (!clone.TryGetComponent<ParentComponent>(out var parentComp) || parentComp.ParentId is not int oldParentId)
                continue;

            if (idMap.TryGetValue(oldParentId, out var mappedParentId))
                parentComp.ParentId = mappedParentId;
            // else keep ParentId — restored root stays under the same external parent
        }

        scene.RebuildHierarchyIndex();

        if (rootClone!.HasComponent<CameraComponent>() && rootClone.GetComponent<CameraComponent>().Primary)
            scene.SetPrimaryCamera(rootClone);

        return rootClone.Id;
    }

    private sealed record EntityBagEntry(int OldId, string Name, IReadOnlyList<IComponent> Components);
}
