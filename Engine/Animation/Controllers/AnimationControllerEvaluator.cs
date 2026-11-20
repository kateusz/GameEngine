using Engine.Animation.Assets;
using Engine.Animation.Runtime;

namespace Engine.Animation.Controllers;

public sealed class AnimationControllerEvaluator
{
    private readonly AnimationControllerDefinition _definition;
    private readonly Dictionary<Guid, AnimationStateDefinition> _states;
    private readonly Dictionary<string, AnimationParameterDefinition> _named;
    private readonly Dictionary<Guid, AnimationParameterDefinition> _parameters;
    private readonly Dictionary<Guid, double> _values = [];
    private readonly Dictionary<Guid, AnimationTransitionDefinition[]> _outgoing;
    private bool _started;
    public Guid? CurrentStateId { get; private set; }
    public Guid? ActiveTransitionId { get; private set; }
    public string? LastError { get; private set; }

    public AnimationControllerEvaluator(AnimationControllerDefinition definition, AnimatedModelData model)
    {
        var errors = AnimationControllerValidator.Validate(definition, model);
        if (errors.Count != 0) throw new ArgumentException(string.Join("\n", errors));
        _definition = AnimationControllerSerializer.Clone(definition);
        _states = _definition.States.ToDictionary(s => s.Id);
        _named = _definition.Parameters.ToDictionary(p => p.Name, StringComparer.Ordinal);
        _parameters = _definition.Parameters.ToDictionary(p => p.Id);
        _outgoing = _definition.Transitions.GroupBy(t => t.SourceStateId).ToDictionary(g => g.Key,
            g => g.OrderByDescending(t => t.Priority).ThenBy(t => t.Order).ToArray());
        Reset();
    }

    public bool SetFloat(string name, float value) => Set(name, AnimationParameterType.Float, value);
    public bool SetInt(string name, int value) => Set(name, AnimationParameterType.Int, value);
    public bool SetBool(string name, bool value) => Set(name, AnimationParameterType.Bool, value ? 1 : 0);
    public bool SetTrigger(string name) => Set(name, AnimationParameterType.Trigger, 1);
    public bool ResetTrigger(string name) => Set(name, AnimationParameterType.Trigger, 0);
    public bool TryGetParameter(Guid id, out double value) => _values.TryGetValue(id, out value);

    public void Reset(bool resetParameters = true)
    {
        _started = false; CurrentStateId = _definition.EntryStateId; ActiveTransitionId = null; LastError = null;
        if (!resetParameters) return;
        _values.Clear();
        foreach (var p in _definition.Parameters)
            _values[p.Id] = p.Type switch
            {
                AnimationParameterType.Float => p.FloatDefault,
                AnimationParameterType.Int => p.IntDefault,
                AnimationParameterType.Bool => p.BoolDefault ? 1 : 0,
                _ => 0
            };
    }

    public bool TransitionToState(string name,float duration,ClipPlayback player)
    {
        var state=_definition.States.FirstOrDefault(s=>s.Name==name);
        if(state is null || !float.IsFinite(duration) || duration<0)
        { LastError=$"Unknown state or invalid fade duration: '{name}'."; return false; }
        if(!player.CrossFade(state.ClipId,duration,state.Loop)) { LastError=player.LastError; return false; }
        player.SetSpeed(state.Speed); CurrentStateId=state.Id; ActiveTransitionId=null; _started=true; LastError=null; return true;
    }

    public void Tick(double dt, ClipPlayback player)
    {
        if (player.IsPaused || !double.IsFinite(dt) || dt < 0) return;
        if (!_started)
        {
            var state = _states[_definition.EntryStateId];
            if (!player.Play(state.ClipId, state.Loop, state.Speed)) { LastError = player.LastError; return; }
            _started = true;
        }
        player.Tick(dt);
        if (player.IsBlending) return;
        ActiveTransitionId = null;
        if (CurrentStateId is not { } current || !_outgoing.TryGetValue(current, out var transitions)) return;
        foreach (var edge in transitions)
        {
            if (edge.WaitForEnd && !player.IsCompleted && player.CyclesCrossedThisTick == 0) continue;
            if (!edge.Conditions.All(Meets)) continue;
            var target = _states[edge.TargetStateId];
            if (!player.CrossFade(target.ClipId, edge.DurationSeconds, target.Loop)) { LastError = player.LastError; return; }
            player.SetSpeed(target.Speed);
            CurrentStateId = target.Id; ActiveTransitionId = player.IsBlending ? edge.Id : null;
            foreach (var condition in edge.Conditions)
                if (_parameters[condition.ParameterId].Type == AnimationParameterType.Trigger) _values[condition.ParameterId] = 0;
            return;
        }
    }

    private bool Set(string name, AnimationParameterType type, double value)
    {
        if (name is null || !_named.TryGetValue(name, out var parameter) || parameter.Type != type || !double.IsFinite(value))
        {
            LastError = $"Unknown, incorrectly typed or invalid animation parameter '{name}'."; return false;
        }
        _values[parameter.Id] = value; LastError = null; return true;
    }

    private bool Meets(AnimationCondition condition)
    {
        var actual = _values[condition.ParameterId];
        var expected = _parameters[condition.ParameterId].Type == AnimationParameterType.Float ? (double)(float)condition.Value : condition.Value;
        return condition.Comparison switch
        {
            AnimationComparison.Greater => actual > expected,
            AnimationComparison.GreaterOrEqual => actual >= expected,
            AnimationComparison.Less => actual < expected,
            AnimationComparison.LessOrEqual => actual <= expected,
            AnimationComparison.Equal => actual == expected,
            AnimationComparison.NotEqual => actual != expected,
            AnimationComparison.IsSet => actual != 0,
            AnimationComparison.IsNotSet => actual == 0,
            _ => false
        };
    }
}
