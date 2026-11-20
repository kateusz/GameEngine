using System.Numerics;
using Engine.Animation.Assets;
using Shouldly;

namespace Engine.Tests.Animation;

public class JointInfluenceTests
{
    [Theory]
    [InlineData(-1f)] [InlineData(float.NaN)] [InlineData(float.PositiveInfinity)]
    public void InvalidRawWeightFails(float weight) => Should.Throw<ArgumentException>(()=>JointInfluence.Reduce([new(0,weight)]));

    [Fact]
    public void Reduce_KeepsLargestFourAndNormalizes()
    {
        var value = JointInfluence.Reduce([new(4, .02f), new(1, .3f), new(3, .08f), new(0, .4f), new(2, .2f)]);
        new[] { value.Joint0, value.Joint1, value.Joint2, value.Joint3 }.ShouldBe([0u, 1u, 2u, 3u]);
        (value.Weights.X + value.Weights.Y + value.Weights.Z + value.Weights.W).ShouldBe(1f, 1e-6f);
        value.Weights.X.ShouldBe(.4f / .98f, 1e-6f);
    }

    [Fact]
    public void Reduce_NoValidWeight_IsRigid()
    {
        JointInfluence.Reduce([new(1, 0), new(2, 0), new(3, 0)]).Weights.ShouldBe(Vector4.Zero);
    }

    [Fact]
    public void Reduce_DuplicateJointDoesNotWasteSlots()
    {
        var value = JointInfluence.Reduce([new(2, .25f), new(2, .25f), new(1, .5f)]);
        value.Joint0.ShouldBe(1u);
        value.Joint1.ShouldBe(2u);
        value.Weights.ShouldBe(new Vector4(.5f, .5f, 0, 0));
    }
}
