using System.Collections.Immutable;
using System.Numerics;
using Engine.Animation.Assets;
using Engine.Renderer.Models;

namespace Engine.Animation.Runtime;

/// <summary>Copied render data for one evaluated pose; owns no scene or component references.</summary>
public sealed class AnimationPoseSnapshot
{
    private readonly Matrix4x4[] _globals;
    private readonly ImmutableArray<ReadOnlyMemory<Matrix4x4>> _palettes;
    public long ModelGeneration { get; }
    public long Revision { get; }
    public ReadOnlyMemory<Matrix4x4> Globals => _globals;
    public AnimationBounds Bounds { get; }
    public ReadOnlyMemory<Matrix4x4> GetPalette(int skinIndex) => _palettes[skinIndex];

    internal AnimationPoseSnapshot(Model model, AnimationPose pose)
    {
        ModelGeneration=model.Generation; Revision=pose.Revision;
        _globals=pose.Globals.ToArray();
        _palettes=model.AnimationData!.Skins.Select((_,i) => (ReadOnlyMemory<Matrix4x4>)pose.GetPalette(i).ToArray()).ToImmutableArray();
        var box=AnimatedBounds.Compute(model.AnimationData,pose); Bounds=new(box.Min,box.Max);
    }
}
