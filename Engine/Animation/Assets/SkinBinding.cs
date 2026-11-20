using System.Collections.Immutable;
using System.Numerics;

namespace Engine.Animation.Assets;

public sealed class SkinBinding
{
    public const int MaxJoints = 256;
    public int MeshIndex { get; }
    public int NodeIndex { get; }
    public ImmutableArray<int> JointNodeIndices { get; }
    public ImmutableArray<Matrix4x4> InverseBinds { get; }

    public SkinBinding(int meshIndex, int nodeIndex, IEnumerable<int> jointNodeIndices, IEnumerable<Matrix4x4> inverseBinds)
    {
        MeshIndex = meshIndex; NodeIndex = nodeIndex;
        JointNodeIndices = jointNodeIndices.ToImmutableArray();
        InverseBinds = inverseBinds.ToImmutableArray();
        if (JointNodeIndices.Length is 0 or > MaxJoints || InverseBinds.Length != JointNodeIndices.Length
            || InverseBinds.Any(m => !Matrix4x4.Invert(m, out _) || !AnimationMatrix.IsFinite(m)))
            throw new ArgumentException("A skin needs 1–256 joints with finite invertible inverse bind matrices.");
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
