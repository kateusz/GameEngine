using System.Collections.Immutable;
using System.Numerics;

namespace Engine.Animation.Assets;

public readonly record struct VectorKey(double Time, Vector3 Value);
public readonly record struct RotationKey(double Time, Quaternion Value);

public sealed class AnimationChannel
{
    public int NodeIndex { get; }
    public ImmutableArray<VectorKey> Translations { get; }
    public ImmutableArray<RotationKey> Rotations { get; }
    public ImmutableArray<VectorKey> Scales { get; }

    public AnimationChannel(int nodeIndex, IEnumerable<VectorKey>? translations = null,
        IEnumerable<RotationKey>? rotations = null, IEnumerable<VectorKey>? scales = null)
    {
        NodeIndex = nodeIndex;
        Translations = (translations ?? []).OrderBy(k => k.Time).ToImmutableArray();
        Rotations = (rotations ?? []).OrderBy(k => k.Time).ToImmutableArray();
        Scales = (scales ?? []).OrderBy(k => k.Time).ToImmutableArray();
        if (Translations.Concat(Scales).Any(k => !double.IsFinite(k.Time) || k.Time < 0 || !Finite(k.Value))
            || Rotations.Any(k => !double.IsFinite(k.Time) || k.Time < 0 || !float.IsFinite(k.Value.LengthSquared()) || k.Value.LengthSquared() < 1e-12f))
            throw new ArgumentException("Animation keys must have finite nonnegative times and finite values.");
    }

    internal static bool Finite(Vector3 value) => float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);
}
