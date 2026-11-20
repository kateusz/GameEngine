using System.Numerics;

namespace Engine.Animation.Controllers;

public enum AnimationParameterType { Float, Int, Bool, Trigger }
public enum AnimationComparison { Greater, GreaterOrEqual, Less, LessOrEqual, Equal, NotEqual, IsSet, IsNotSet }
public sealed record AnimationParameterDefinition(Guid Id, string Name, AnimationParameterType Type,
    float FloatDefault = 0, int IntDefault = 0, bool BoolDefault = false);
public sealed record AnimationStateDefinition(Guid Id, string Name, string ClipId, bool Loop = true, float Speed = 1);
public sealed record AnimationCondition(Guid ParameterId, AnimationComparison Comparison, double Value = 0);
public sealed record AnimationTransitionDefinition(Guid Id, Guid SourceStateId, Guid TargetStateId,
    List<AnimationCondition> Conditions, float DurationSeconds = .2f, bool WaitForEnd = false, int Priority = 0, int Order = 0);

/// <summary>Serializable document. Runtime compiles its own snapshot; editor layout never drives playback.</summary>
public sealed record AnimationControllerDefinition
{
    public int Version { get; init; } = 1;
    public string ModelPath { get; init; } = "";
    public Guid EntryStateId { get; init; }
    public List<AnimationParameterDefinition> Parameters { get; init; } = [];
    public List<AnimationStateDefinition> States { get; init; } = [];
    public List<AnimationTransitionDefinition> Transitions { get; init; } = [];
    public Dictionary<Guid, Vector2> EditorLayout { get; init; } = [];
}
