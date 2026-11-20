using System.Collections.Immutable;
using System.Numerics;

namespace Engine.Animation.Assets;

public readonly record struct AnimationBounds(Vector3 Min, Vector3 Max);

public sealed class SkinBinding
{
    public const int MaxJoints = 256;
    public int MeshIndex { get; }
    public int NodeIndex { get; }
    public ImmutableArray<int> JointNodeIndices { get; }
    public ImmutableArray<Matrix4x4> InverseBinds { get; }
    public ImmutableArray<AnimationBounds?> JointBounds { get; }
    public AnimationBounds? RigidBounds { get; }

    public SkinBinding(int meshIndex, int nodeIndex, IEnumerable<int> jointNodeIndices, IEnumerable<Matrix4x4> inverseBinds,
        IEnumerable<AnimationBounds?>? jointBounds = null, AnimationBounds? rigidBounds = null)
    {
        MeshIndex = meshIndex; NodeIndex = nodeIndex;
        JointNodeIndices = jointNodeIndices.ToImmutableArray();
        InverseBinds = inverseBinds.ToImmutableArray();
        JointBounds = (jointBounds ?? []).ToImmutableArray(); RigidBounds = rigidBounds;
        if (JointNodeIndices.Length is 0 or > MaxJoints || InverseBinds.Length != JointNodeIndices.Length
            || InverseBinds.Any(m => !Matrix4x4.Invert(m, out _) || !AnimationMatrix.IsFinite(m)))
            throw new ArgumentException("A skin needs 1–256 joints with finite invertible inverse bind matrices.");
        if (!JointBounds.IsEmpty && JointBounds.Length != JointNodeIndices.Length
            || JointBounds.Append(RigidBounds).Any(b => b is { } v && (!AnimationChannel.Finite(v.Min) || !AnimationChannel.Finite(v.Max) || v.Min.X > v.Max.X || v.Min.Y > v.Max.Y || v.Min.Z > v.Max.Z)))
            throw new ArgumentException("Invalid skin bounds.");
    }
}

internal static class AnimationMatrix
{
    public static bool IsFinite(Matrix4x4 m) =>
        float.IsFinite(m.M11) && float.IsFinite(m.M12) && float.IsFinite(m.M13) && float.IsFinite(m.M14)
        && float.IsFinite(m.M21) && float.IsFinite(m.M22) && float.IsFinite(m.M23) && float.IsFinite(m.M24)
        && float.IsFinite(m.M31) && float.IsFinite(m.M32) && float.IsFinite(m.M33) && float.IsFinite(m.M34)
        && float.IsFinite(m.M41) && float.IsFinite(m.M42) && float.IsFinite(m.M43) && float.IsFinite(m.M44);
}
