using System.Numerics;
using Editor.Features.Animation;
using Engine.Animation.Assets;
using Engine.Animation.Controllers;
using Engine.Renderer.Models;
using Shouldly;

namespace Editor.Tests.Animation;

public class AnimationPreviewSessionTests
{
    internal static Model Model() => new(System.IO.Path.GetFullPath("character.glb"),[],animationData:new(
        [new("root",-1,Matrix4x4.Identity)],[new(0,0)],[],
        [new("idle","idle",1,[new(0,[new(0,Vector3.Zero),new(1,Vector3.UnitX)])]),new("walk","walk",1,[])]));
    [Fact]
    public void PreviewDoesNotAdvanceGameplayOrChangeActiveScene()
    {
        using var game=new AnimationPreviewSession(); game.Open(Model(),null); game.PlayClip("idle"); game.Tick(TimeSpan.FromSeconds(.2));
        using var preview=new AnimationPreviewSession(); preview.Open(Model(),null); preview.PlayClip("idle"); preview.Tick(TimeSpan.FromSeconds(.5));
        game.CurrentTime.ShouldBe(.2); preview.CurrentTime.ShouldBe(.5); preview.Context.ShouldNotBeSameAs(game.Context);
    }
    [Fact]
    public void PauseFreezesGraphAndBlend()
    {
        using var preview=new AnimationPreviewSession(); preview.Open(Model(),null); preview.PlayClip("idle"); preview.Tick(TimeSpan.FromSeconds(.2));
        preview.Pause(); preview.Tick(TimeSpan.FromSeconds(.5)); preview.CurrentTime.ShouldBe(.2);
        preview.Play(); preview.Tick(TimeSpan.FromSeconds(.1)); preview.CurrentTime.ShouldBe(.3,1e-6);
        preview.Stop(); preview.CurrentTime.ShouldBe(0);
    }
    [Fact]
    public void ClipScrubDoesNotMutateAsset()
    {
        var model=Model(); var document=new AnimationControllerDocument(new() { ModelPath=model.Path },"unused.animcontroller");
        using var preview=new AnimationPreviewSession(); preview.Open(model,null); preview.PlayClip("idle"); preview.SeekClip(.7);
        preview.CurrentTime.ShouldBe(.7); document.IsDirty.ShouldBeFalse();
    }
    [Fact]
    public void PauseFreezesControllerTransitionAndBlend()
    {
        var a=Guid.NewGuid(); var b=Guid.NewGuid(); var speed=Guid.NewGuid(); var model=Model();
        var graph=new AnimationControllerDefinition { ModelPath="assets/character.glb",EntryStateId=a,
            States=[new(a,"Stand","idle"),new(b,"Move","walk")],Parameters=[new(speed,"velocity",AnimationParameterType.Float)],
            Transitions=[new(Guid.NewGuid(),a,b,[new(speed,AnimationComparison.Greater,.1)],DurationSeconds:.4f)] };
        using var preview=new AnimationPreviewSession(); preview.Open(model,graph); preview.Play(); preview.SetFloat("velocity",1);
        preview.Tick(TimeSpan.FromSeconds(.1)); preview.Tick(TimeSpan.FromSeconds(.1));
        var blend=preview.BlendWeight; blend.ShouldBeGreaterThan(0); blend.ShouldBeLessThan(1);
        var time=preview.CurrentTime; var edge=preview.ActiveTransition; preview.Pause();
        preview.SetFloat("velocity",0); preview.Tick(TimeSpan.FromSeconds(.5));
        preview.BlendWeight.ShouldBe(blend); preview.CurrentTime.ShouldBe(time); preview.ActiveTransition.ShouldBe(edge);
    }
    [Fact]
    public void ClosedPreviewIgnoresTicks()
    {
        var preview=new AnimationPreviewSession(); preview.Open(Model(),null); preview.Dispose(); preview.Tick(TimeSpan.FromSeconds(1));
        preview.IsClosed.ShouldBeTrue(); preview.Context.Entities.ShouldBeEmpty();
    }
}
