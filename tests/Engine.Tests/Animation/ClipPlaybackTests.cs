using System.Numerics;
using Engine.Animation.Assets;
using Engine.Animation.Runtime;
using Shouldly;

namespace Engine.Tests.Animation;

public class ClipPlaybackTests
{
    [Fact]
    public void ZeroClipSpeedStillFinishesCrossFade()
    {
        var player=Player(); player.Play("move",true,1); player.Tick(.2);
        player.CrossFade("move",.25f,true); player.SetSpeed(0); player.Tick(.3);
        player.CurrentTime.ShouldBe(0); player.IsBlending.ShouldBeFalse();
    }
    private static ClipPlayback Player()
    {
        var model = new AnimatedModelData([new("root", -1, Matrix4x4.Identity)], [], [],
            [new("move", "move", 1, [new(0, [new(0, Vector3.Zero), new(1, Vector3.UnitX)])]),
             new("high", "high", 1, [new(0, [new(0, new Vector3(10,0,0)), new(1, new Vector3(10,0,0))])]),
             new("low", "low", 1, [new(0, [new(0, new Vector3(-10,0,0)), new(1, new Vector3(-10,0,0))])])]);
        return new(model);
    }

    [Fact]
    public void Loop_2Point25SecondsOfOneSecondClipIsPoint25()
    {
        var player = Player(); player.Play("move", true, 1); player.Tick(2.25);
        player.NormalizedTime.ShouldBe(.25, 1e-6); player.CyclesCrossedThisTick.ShouldBe(2);
        player.Pose.LocalPoses.Span[0].Translation.X.ShouldBe(.25f, 1e-6f);
    }

    [Fact]
    public void OneShotHoldsEndPose()
    {
        var player = Player(); player.Play("move", false, 1); player.Tick(5);
        player.IsCompleted.ShouldBeTrue(); player.Pose.LocalPoses.Span[0].Translation.ShouldBe(Vector3.UnitX);
        player.Tick(10); player.NormalizedTime.ShouldBe(1);
    }

    [Fact]
    public void PauseFreezesBlendAndResumeContinues()
    {
        var player = Player(); player.Play("move", true, 1); player.CrossFade("high", 1, true); player.Tick(.25);
        var revision = player.Pose.Revision; var time = player.CurrentTime;
        player.Pause(); player.Tick(2); player.Pose.Revision.ShouldBe(revision); player.CurrentTime.ShouldBe(time);
        player.Resume(); player.Tick(.25); player.BlendWeight.ShouldBe(.5f, 1e-6f);
    }

    [Fact]
    public void StopRestoresBind()
    {
        var player = Player(); player.Play("high", true, 1); player.Stop();
        player.Pose.LocalPoses.Span[0].Translation.ShouldBe(Vector3.Zero); player.IsPlaying.ShouldBeFalse();
    }

    [Fact]
    public void TempoZeroDoesNotAdvance()
    {
        var player = Player(); player.Play("move", true, 0); player.Tick(10); player.CurrentTime.ShouldBe(0);
    }

    [Fact]
    public void NegativeTempoReportsError()
    {
        var player = Player(); player.Play("move", true, -1).ShouldBeFalse(); player.LastError.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public void InterruptedFadeStartsAtDisplayedPose()
    {
        var player = Player(); player.Play("move", true, 1); player.CrossFade("high", 1, true); player.Tick(.3);
        var shown = player.Pose.LocalPoses.Span[0];
        player.CrossFade("low", 1, true); player.Tick(0);
        player.Pose.LocalPoses.Span[0].Translation.ShouldBe(shown.Translation);
        player.Tick(.5); player.Pose.LocalPoses.Span[0].Translation.X.ShouldBe((shown.Translation.X - 10) / 2, 1e-5f);
    }

    [Fact]
    public void ZeroDurationFadeIsImmediate()
    {
        var player = Player(); player.Play("move", true, 1); player.CrossFade("high", 0, true);
        player.Pose.LocalPoses.Span[0].Translation.X.ShouldBe(10); player.IsBlending.ShouldBeFalse();
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(-1.0)]
    public void InvalidDeltaDoesNotPoisonClock(double delta)
    {
        var player = Player(); player.Play("move", true, 1); player.Tick(delta); player.CurrentTime.ShouldBe(0);
    }
}
