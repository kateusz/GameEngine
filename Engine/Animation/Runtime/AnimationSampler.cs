using System.Collections.Immutable;
using System.Numerics;
using Engine.Animation.Assets;

namespace Engine.Animation.Runtime;

public static class AnimationSampler
{
    public static bool Sample(AnimatedModelData model, string clipId, double seconds, Span<LocalPose> result)
    {
        var clip = model.Clips.FirstOrDefault(c => c.Id == clipId);
        if (clip is null || !double.IsFinite(seconds) || result.Length != model.Nodes.Length) return false;
        Bind(model, result);
        var time = System.Math.Clamp(seconds, 0, clip.DurationSeconds);
        foreach (var channel in clip.Channels)
        {
            ref var pose = ref result[channel.NodeIndex];
            pose = new(Vector(channel.Translations, time, pose.Translation), Rotation(channel.Rotations, time, pose.Rotation), Vector(channel.Scales, time, pose.Scale));
        }
        return true;
    }

    internal static void Bind(AnimatedModelData model, Span<LocalPose> result)
    {
        if (result.Length != model.Nodes.Length) throw new ArgumentException("Pose size does not match model.");
        for (var i = 0; i < result.Length; ++i) result[i] = FromMatrix(model.Nodes[i].BindTransform);
    }

    public static void Blend(ReadOnlySpan<LocalPose> source, ReadOnlySpan<LocalPose> target, float weight, Span<LocalPose> result)
    {
        if (source.Length != target.Length || source.Length != result.Length || !float.IsFinite(weight)) throw new ArgumentException("Invalid pose blend.");
        weight = System.Math.Clamp(weight, 0, 1);
        for (var i = 0; i < result.Length; ++i)
            result[i] = new(Vector3.Lerp(source[i].Translation, target[i].Translation, weight),
                Quaternion.Normalize(Quaternion.Slerp(source[i].Rotation, target[i].Rotation, weight)), Vector3.Lerp(source[i].Scale, target[i].Scale, weight));
    }

    private static Vector3 Vector(ImmutableArray<VectorKey> keys, double time, Vector3 fallback)
    {
        if (keys.IsEmpty) return fallback;
        var index = UpperBound(keys.Length, i => keys[i].Time, time);
        if (index == 0) return keys[0].Value;
        if (index == keys.Length) return keys[^1].Value;
        var a = keys[index - 1]; var b = keys[index];
        return Vector3.Lerp(a.Value, b.Value, (float)((time - a.Time) / (b.Time - a.Time)));
    }

    private static Quaternion Rotation(ImmutableArray<RotationKey> keys, double time, Quaternion fallback)
    {
        if (keys.IsEmpty) return fallback;
        var index = UpperBound(keys.Length, i => keys[i].Time, time);
        if (index == 0) return Quaternion.Normalize(keys[0].Value);
        if (index == keys.Length) return Quaternion.Normalize(keys[^1].Value);
        var a = keys[index - 1]; var b = keys[index];
        return Quaternion.Normalize(Quaternion.Slerp(Quaternion.Normalize(a.Value), Quaternion.Normalize(b.Value), (float)((time - a.Time) / (b.Time - a.Time))));
    }

    private static int UpperBound(int count, Func<int, double> timeAt, double time)
    {
        var lo = 0; var hi = count;
        while (lo < hi) { var middle = lo + (hi - lo) / 2; if (timeAt(middle) <= time) lo = middle + 1; else hi = middle; }
        return lo;
    }

    internal static LocalPose FromMatrix(Matrix4x4 matrix)
    {
        if (!Matrix4x4.Decompose(matrix, out var scale, out var rotation, out var translation) || !Matrix4x4.Invert(matrix, out _))
            throw new ArgumentException("Animation bind transform must have an invertible TRS decomposition.");
        var pose = new LocalPose(translation, Quaternion.Normalize(rotation), scale);
        var rebuilt = pose.ToMatrix();
        if (!AnimationMatrix.IsFinite(rebuilt) || !Close(matrix, rebuilt)) throw new ArgumentException("Animation bind transform contains unsupported shear.");
        return pose;
    }

    private static bool Close(Matrix4x4 a, Matrix4x4 b)
    {
        ReadOnlySpan<float> aa = [a.M11,a.M12,a.M13,a.M14,a.M21,a.M22,a.M23,a.M24,a.M31,a.M32,a.M33,a.M34,a.M41,a.M42,a.M43,a.M44];
        ReadOnlySpan<float> bb = [b.M11,b.M12,b.M13,b.M14,b.M21,b.M22,b.M23,b.M24,b.M31,b.M32,b.M33,b.M34,b.M41,b.M42,b.M43,b.M44];
        for (var i = 0; i < aa.Length; ++i) if (MathF.Abs(aa[i] - bb[i]) > 1e-4f * MathF.Max(1, MathF.Abs(aa[i]))) return false;
        return true;
    }
}
