using Engine.Animation.Assets;

namespace Engine.Animation.Controllers;

public static class AnimationControllerValidator
{
    public static IReadOnlyList<string> Validate(AnimationControllerDefinition definition, AnimatedModelData? model = null)
    {
        var errors = new List<string>();
        if (definition.Version != 1) errors.Add($"Unsupported animation controller version {definition.Version}.");
        if (string.IsNullOrWhiteSpace(definition.ModelPath) || Path.IsPathRooted(definition.ModelPath)
            || !new[] { ".glb", ".gltf", ".fbx" }.Contains(Path.GetExtension(definition.ModelPath), StringComparer.OrdinalIgnoreCase))
            errors.Add("Controller ModelPath must be a project-relative GLB, glTF or FBX path.");
        if (definition.Parameters is null || definition.States is null || definition.Transitions is null || definition.EditorLayout is null
            || definition.Parameters.Any(p => p is null) || definition.States.Any(s => s is null)
            || definition.Transitions.Any(t => t is null || t.Conditions is null || t.Conditions.Any(c => c is null)))
        {
            errors.Add("Controller collections and entries must not be null."); return errors;
        }
        if (definition.States.Count is 0 or > 4096 || definition.Parameters.Count > 4096 || definition.Transitions.Count > 65536)
            errors.Add("Controller state, parameter or transition count exceeds its supported range.");
        Unique(definition.States.Select(s => (s.Id, s.Name)), "state");
        Unique(definition.Parameters.Select(p => (p.Id, p.Name)), "parameter");
        var states = definition.States.Select(s => s.Id).ToHashSet();
        if (definition.EntryStateId == Guid.Empty || !states.Contains(definition.EntryStateId)) errors.Add("Controller needs a valid entry state.");
        var parameters = definition.Parameters.GroupBy(p => p.Id).ToDictionary(g => g.Key, g => g.First());
        foreach (var parameter in definition.Parameters)
            if (!Enum.IsDefined(parameter.Type) || !float.IsFinite(parameter.FloatDefault)) errors.Add($"Invalid parameter '{parameter.Name}'.");
        foreach (var state in definition.States)
        {
            if (!float.IsFinite(state.Speed) || state.Speed < 0) errors.Add($"State '{state.Name}' speed must be finite and nonnegative.");
            if (string.IsNullOrWhiteSpace(state.ClipId) || model is not null && !model.Clips.Any(c => c.Id == state.ClipId))
                errors.Add($"State '{state.Name}' references missing clip '{state.ClipId}'.");
        }
        var edgeIds = new HashSet<Guid>();
        foreach (var edge in definition.Transitions)
        {
            if (edge.Id == Guid.Empty || !edgeIds.Add(edge.Id)) errors.Add("Transition IDs must be nonempty and unique.");
            if (!states.Contains(edge.SourceStateId) || !states.Contains(edge.TargetStateId)) errors.Add($"Transition '{edge.Id}' references a missing state.");
            if (!float.IsFinite(edge.DurationSeconds) || edge.DurationSeconds < 0) errors.Add($"Transition '{edge.Id}' duration must be finite and nonnegative.");
            foreach (var condition in edge.Conditions)
            {
                if (!parameters.TryGetValue(condition.ParameterId, out var parameter))
                {
                    errors.Add($"Transition '{edge.Id}' references a missing parameter."); continue;
                }
                if (!Enum.IsDefined(condition.Comparison) || !double.IsFinite(condition.Value)) errors.Add($"Transition '{edge.Id}' has an invalid condition.");
                var booleanOp = condition.Comparison is AnimationComparison.IsSet or AnimationComparison.IsNotSet;
                if (parameter.Type is AnimationParameterType.Float or AnimationParameterType.Int && booleanOp
                    || parameter.Type == AnimationParameterType.Trigger && condition.Comparison != AnimationComparison.IsSet
                    || parameter.Type == AnimationParameterType.Bool && !booleanOp && condition.Comparison is not (AnimationComparison.Equal or AnimationComparison.NotEqual))
                    errors.Add($"Transition '{edge.Id}' condition is incompatible with parameter '{parameter.Name}'.");
                if (parameter.Type == AnimationParameterType.Float && !float.IsFinite((float)condition.Value)
                    || parameter.Type == AnimationParameterType.Int && (condition.Value < int.MinValue || condition.Value > int.MaxValue || condition.Value != System.Math.Truncate(condition.Value))
                    || parameter.Type == AnimationParameterType.Bool && !booleanOp && condition.Value is not (0 or 1))
                    errors.Add($"Transition '{edge.Id}' threshold is invalid for parameter '{parameter.Name}'.");
            }
        }
        if (definition.EditorLayout.Values.Any(p => !float.IsFinite(p.X) || !float.IsFinite(p.Y))) errors.Add("Graph coordinates must be finite.");
        return errors;

        void Unique(IEnumerable<(Guid Id, string Name)> items, string kind)
        {
            var ids = new HashSet<Guid>(); var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var (id, name) in items)
                if (id == Guid.Empty || !ids.Add(id) || string.IsNullOrWhiteSpace(name) || !names.Add(name)) errors.Add($"Controller {kind} IDs and names must be nonempty and unique.");
        }
    }
}
