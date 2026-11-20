using System.Numerics;
using Engine.Animation.Assets;

namespace Engine.Animation.Runtime;

public static class SkinPaletteBuilder
{
    public static void Build(AnimatedModelData model, ReadOnlySpan<Matrix4x4> globals, Span<Matrix4x4> palettes)
    {
        if (globals.Length != model.Nodes.Length || palettes.Length != model.Skins.Sum(s => s.JointNodeIndices.Length))
            throw new ArgumentException("Pose buffers do not match the model.");
        var offset = 0;
        foreach (var skin in model.Skins)
            for (var j = 0; j < skin.JointNodeIndices.Length; ++j)
                palettes[offset++] = skin.InverseBinds[j] * globals[skin.JointNodeIndices[j]];
    }
}
