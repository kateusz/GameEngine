using System.Numerics;
using Engine.Animation.Controllers;

namespace Editor.Features.Animation;

/// <summary>Runs against a private draft; a failed edit cannot partially change the document.</summary>
internal sealed record AnimationGraphEdit(string Name, Func<AnimationControllerDefinition,AnimationControllerDefinition> Update)
{
    public static AnimationGraphEdit AddState(AnimationStateDefinition state,Vector2 position) => new("Dodaj stan",d =>
    { d.States.Add(state); d.EditorLayout[state.Id]=position; return d; });
    public static AnimationGraphEdit SetState(AnimationStateDefinition state) => new("Zmień stan",d =>
    { var i=d.States.FindIndex(s => s.Id==state.Id); if(i>=0)d.States[i]=state; return d; });
    public static AnimationGraphEdit RemoveState(Guid id) => new("Usuń stan",d =>
    {
        d.States.RemoveAll(s => s.Id==id); d.Transitions.RemoveAll(t => t.SourceStateId==id || t.TargetStateId==id);
        d.EditorLayout.Remove(id); return d.EntryStateId==id ? d with { EntryStateId=Guid.Empty } : d;
    });
    public static AnimationGraphEdit SetEntry(Guid id) => new("Ustaw stan wejściowy",d => d with { EntryStateId=id });
    public static AnimationGraphEdit SetModel(string path) => new("Zmień model",d => d with { ModelPath=path });
    public static AnimationGraphEdit MoveNode(Guid id,Vector2 position) => new("Przesuń stan",d =>
    { d.EditorLayout[id]=position; return d; });
    public static AnimationGraphEdit SetParameter(AnimationParameterDefinition parameter) => new("Zmień parametr",d =>
    { var i=d.Parameters.FindIndex(p => p.Id==parameter.Id); if(i<0)d.Parameters.Add(parameter); else d.Parameters[i]=parameter; return d; });
    public static AnimationGraphEdit RemoveParameter(Guid id) => new("Usuń parametr",d =>
    { d.Parameters.RemoveAll(p => p.Id==id); return d; });
    public static AnimationGraphEdit SetTransition(AnimationTransitionDefinition transition) => new("Zmień przejście",d =>
    { var i=d.Transitions.FindIndex(t => t.Id==transition.Id); if(i<0)d.Transitions.Add(transition); else d.Transitions[i]=transition; return d; });
    public static AnimationGraphEdit RemoveTransition(Guid id) => new("Usuń przejście",d =>
    { d.Transitions.RemoveAll(t => t.Id==id); return d; });
}
