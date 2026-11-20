using System.Numerics;

namespace Engine.Animation.Assets;

public readonly record struct VertexInfluence(uint JointIndex, float Weight);

/// <summary>Zero weights deliberately mean rigid mesh-space geometry, not joint zero.</summary>
public readonly record struct JointInfluence(uint Joint0, uint Joint1, uint Joint2, uint Joint3, Vector4 Weights)
{
    public static JointInfluence Reduce(ReadOnlySpan<VertexInfluence> input)
    {
        var totals = new Dictionary<uint, double>();
        foreach (var influence in input)
        {
            if (!float.IsFinite(influence.Weight) || influence.Weight < 0)
                throw new ArgumentException("Joint weights must be finite and nonnegative.");
            if (influence.Weight > 0)
                totals[influence.JointIndex] = totals.GetValueOrDefault(influence.JointIndex) + influence.Weight;
        }
        var selected = totals.OrderByDescending(x => x.Value).ThenBy(x => x.Key).Take(4).ToArray();
        var sum = selected.Sum(x => x.Value);
        if (sum <= 0 || !double.IsFinite(sum)) return default;
        Span<uint> indices = stackalloc uint[4];
        Span<float> weights = stackalloc float[4];
        indices.Clear(); weights.Clear();
        for (var i = 0; i < selected.Length; ++i)
        {
            indices[i] = selected[i].Key;
            weights[i] = (float)(selected[i].Value / sum);
        }
        return new(indices[0], indices[1], indices[2], indices[3], new(weights[0], weights[1], weights[2], weights[3]));
    }
}
