using System.Numerics;
using Engine.Animation.Assets;
using Engine.Animation.Runtime;
using Shouldly;

namespace Engine.Tests.Animation;

public class AnimationSamplerTests
{
    [Fact]
    public void UnsupportedShearIsRejectedBeforePoseOrCook()
    {
        var shear=Matrix4x4.Identity; shear.M12=.5f;
        Should.Throw<ArgumentException>(()=>new AnimatedModelData([new("shear",-1,shear)],[],[],[]));
    }
    [Fact]
    public void ZeroScaleRigidNodeHasFiniteBindPose()
    {
        var model=new Engine.Animation.Assets.AnimatedModelData([new("root",-1,Matrix4x4.Identity),new("hidden",0,Matrix4x4.CreateScale(0))],[],[],[]);
        var pose=new AnimationPose(model); pose.Globals.Span[1].M11.ShouldBe(0);
    }
    [Fact]
    public void LinearTranslationHalfSecondIsHalfway()
    {
        var data = AnimationTestModels.TwoSkins();
        var locals = new LocalPose[data.Nodes.Length];
        AnimationSampler.Sample(data, "move", .5, locals).ShouldBeTrue();
        locals[2].Translation.ShouldBe(new Vector3(.5f, 1, 0));
    }

    [Fact]
    public void MissingScaleUsesBindScale()
    {
        var data = AnimationTestModels.TwoSkins();
        var locals = new LocalPose[data.Nodes.Length];
        AnimationSampler.Sample(data, "move", .5, locals);
        locals[2].Scale.ShouldBe(Vector3.One);
        locals[0].Translation.ShouldBe(new Vector3(10, 0, 0));
    }

    [Fact]
    public void ShortestArcQuaternionIsNormalized()
    {
        var q = Quaternion.CreateFromAxisAngle(Vector3.UnitY, .2f);
        var data = new AnimatedModelData([new("root", -1, Matrix4x4.Identity)], [], [],
            [new("spin", "spin", 1, [new(0, rotations: [new(0, q), new(1, -q)])])]);
        var locals = new LocalPose[1];
        AnimationSampler.Sample(data, "spin", .5, locals);
        locals[0].Rotation.Length().ShouldBe(1f, 1e-5f);
        MathF.Abs(Quaternion.Dot(locals[0].Rotation, q)).ShouldBe(1f, 1e-5f);
    }

    [Fact]
    public void ZeroLengthClipIsStatic()
    {
        var data = new AnimatedModelData([new("root", -1, Matrix4x4.Identity)], [], [],
            [new("pose", "pose", 0, [new(0, [new(0, Vector3.UnitX)])])]);
        var locals = new LocalPose[1];
        AnimationSampler.Sample(data, "pose", 123, locals).ShouldBeTrue();
        locals[0].Translation.ShouldBe(Vector3.UnitX);
    }

    [Fact]
    public void IntermediateParentAffectsJoint()
    {
        var data = AnimationTestModels.TwoSkins();
        var pose = new AnimationPose(data);
        var locals = new LocalPose[data.Nodes.Length];
        AnimationSampler.Sample(data, "move", .5, locals);
        pose.Update(locals);
        Vector3.Transform(Vector3.UnitX, pose.GetPalette(0).Span[0]).ShouldBe(new Vector3(13.5f, 0, 0));
        var revision = pose.Revision;
        pose.Update(locals);
        pose.Revision.ShouldBe(revision);
    }

    [Fact]
    public void BlendBuildsHierarchyAfterLocalInterpolation()
    {
        var data = AnimationTestModels.TwoSkins();
        var a = new LocalPose[data.Nodes.Length]; var b = new LocalPose[a.Length]; var blended = new LocalPose[a.Length];
        AnimationSampler.Sample(data, "move", 0, a);
        AnimationSampler.Sample(data, "move", 1, b);
        AnimationSampler.Blend(a, b, .25f, blended);
        var pose = new AnimationPose(data); pose.Update(blended);
        pose.Globals.Span[2].M41.ShouldBe(10.25f, 1e-5f);
        pose.Globals.Span[2].M42.ShouldBe(3f);
    }
}
