using System.Numerics;
using Engine.Animation.Assets;
using Engine.Animation.Runtime;
using Shouldly;

namespace Engine.Tests.Animation;

public class SkinPaletteBuilderTests
{
    [Fact]
    public void BindPose_NonIdentityRootAndTwoSkins_RecreatesBothMeshes()
    {
        var model = AnimationTestModels.TwoSkins();
        var palettes = new Matrix4x4[2];
        SkinPaletteBuilder.Build(model, AnimationTestModels.BindGlobals(model), palettes);
        Vector3.Transform(Vector3.UnitX, palettes[0]).ShouldBe(new Vector3(13, 0, 0));
        Vector3.Transform(Vector3.UnitX, palettes[1]).ShouldBe(new Vector3(9, 0, 0));
    }

    [Fact]
    public void Joint257IsRejected()
    {
        Should.Throw<ArgumentException>(() => new SkinBinding(0, 0, new int[257], Enumerable.Repeat(Matrix4x4.Identity, 257).ToArray()));
    }

    [Fact]
    public void CyclicOrForwardParentIsRejected()
    {
        Should.Throw<ArgumentException>(() => new AnimatedModelData([new("bad", 0, Matrix4x4.Identity)], [], [], []));
    }
}
