using System.Collections.Immutable;

namespace Engine.Animation.Assets;

public sealed class AnimationClip
{
    public string Id { get; }
    public string Name { get; }
    public double DurationSeconds { get; }
    public ImmutableArray<AnimationChannel> Channels { get; }

    public AnimationClip(string id, string name, double durationSeconds, IEnumerable<AnimationChannel> channels)
    {
        if (string.IsNullOrWhiteSpace(id) || !double.IsFinite(durationSeconds) || durationSeconds < 0)
            throw new ArgumentException("A clip needs an ID and a finite nonnegative duration.");
        Id = id; Name = name; DurationSeconds = durationSeconds;
        Channels = channels.OrderBy(c => c.NodeIndex).ToImmutableArray();
        if (Channels.Select(c => c.NodeIndex).Distinct().Count() != Channels.Length)
            throw new ArgumentException("A clip must have at most one channel per node.");
        if (Channels.Any(c => c.Translations.Any(k => k.Time > durationSeconds + 1e-6)
                              || c.Rotations.Any(k => k.Time > durationSeconds + 1e-6)
                              || c.Scales.Any(k => k.Time > durationSeconds + 1e-6)))
            throw new ArgumentException("Clip duration must contain every key.");
    }
}
