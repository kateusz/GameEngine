using Engine.Animation.Controllers;

namespace Editor.Features.Animation;

internal sealed class AnimationDocumentHistory
{
    private readonly List<AnimationControllerDefinition> _undo=[];
    private readonly Stack<AnimationControllerDefinition> _redo=[];
    public void Push(AnimationControllerDefinition before)
    {
        _undo.Add(before); if(_undo.Count>100)_undo.RemoveAt(0); _redo.Clear();
    }
    public AnimationControllerDefinition? Undo(AnimationControllerDefinition current)
    {
        if(_undo.Count==0)return null;
        var previous=_undo[^1]; _undo.RemoveAt(_undo.Count-1); _redo.Push(current); return previous;
    }
    public AnimationControllerDefinition? Redo(AnimationControllerDefinition current)
    {
        if(!_redo.TryPop(out var next))return null;
        _undo.Add(current); return next;
    }
}
