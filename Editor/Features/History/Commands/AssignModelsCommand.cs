using Editor.Features.Models;
using Engine.Renderer.Models;
using SceneComponents.Rendering;

namespace Editor.Features.History.Commands;

internal sealed class AssignModelsCommand : IUndoCommand
{
    private readonly ModelAssignmentContext _context;
    private readonly IUndoCommand[] _commands;
    public AssignModelsCommand(ModelAssignmentContext context,Model? model,string? path)
    {
        _context=context;
        // A selected ancestor owns the subtree replacement; never import a detached selected child.
        var referencesOnly=context.Scene is null || (path is not null && model?.AnimationData is null && context.Targets.Length>1);
        var roots=context.Targets.Where(t=>referencesOnly || !context.Targets.Any(other=>other.Entity!=t.Entity
            && context.Scene!.CollectSubtree(other.Entity).Contains(t.Entity)));
        _commands=roots.Select(t=>referencesOnly ? (IUndoCommand)new AssignReference(t.Renderer,path)
            : path is null ? new ClearImportedModelCommand(context.Scene!,t.Entity,t.Renderer)
            : new ImportModelHierarchyCommand(context.Scene!,t.Entity,t.Renderer,model!,path)).ToArray();
    }
    public bool Execute()
    {
        if(!_context.IsCurrent(_context.Scene))return false;
        var applied=new List<IUndoCommand>();
        try
        {
            foreach(var command in _commands)
            {
                if(!command.Execute()) { foreach(var previous in applied.AsEnumerable().Reverse())previous.Undo(); return false; }
                applied.Add(command);
            }
            return applied.Count>0;
        }
        catch { foreach(var previous in applied.AsEnumerable().Reverse())previous.Undo(); throw; }
    }
    public void Undo() { foreach(var command in _commands.Reverse())command.Undo(); }

    private sealed class AssignReference(ModelRendererComponent renderer,string? path) : IUndoCommand
    {
        private readonly string? _path=renderer.ModelPath;
        private readonly int? _mesh=renderer.MeshIndex;
        private readonly bool _suppress=renderer.SuppressDraw;
        public bool Execute() { renderer.ModelPath=path; renderer.MeshIndex=null; renderer.SuppressDraw=false; return true; }
        public void Undo() { renderer.ModelPath=_path; renderer.MeshIndex=_mesh; renderer.SuppressDraw=_suppress; }
    }
}
