using System.Text.Json;
using System.Text.Json.Nodes;
using ECS;
using Engine.Scene.Serializer;
using Engine.Animation.Runtime;
using Engine.Renderer.Models;
using SceneComponents.Animation;
using Shouldly;

namespace Engine.Tests.Animation;

public class AnimatorComponentTests
{
    internal static Model Model() => new(Path.GetFullPath("assets/models/example.glb"), [], animationData: AnimationControllerTests.Model());

    [Fact]
    public void NamedStateCommandBeforeLoadRetainsGraphAndOutgoingTransitions()
    {
        var component=new AnimatorComponent(); var graph=AnimationControllerTests.Graph();
        graph.Transitions.Add(new(Guid.NewGuid(),AnimationControllerTests.B,AnimationControllerTests.C,
            [new(AnimationControllerTests.Fire,Engine.Animation.Controllers.AnimationComparison.IsSet)],0));
        component.TransitionToState("travel-custom",0);
        var runtime=new AnimatorInstance(component,Model(),graph); runtime.Tick(0);
        component.CurrentStateId.ShouldBe(AnimationControllerTests.B);
        component.TransitionToState("missing",0); runtime.Tick(0);
        component.CurrentStateId.ShouldBe(AnimationControllerTests.B); component.LastError.ShouldNotBeNullOrEmpty();
        component.SetTrigger("fire-any"); runtime.Tick(0); component.CurrentStateId.ShouldBe(AnimationControllerTests.C);
    }

    [Fact]
    public void TwoInstancesOfSharedModelKeepSeparateTimes()
    {
        var model = Model();
        var a = new AnimatorComponent { StartClipId = "a" }; var b = new AnimatorComponent { StartClipId = "a" };
        var first = new AnimatorInstance(a, model); var second = new AnimatorInstance(b, model);
        first.Tick(.5); second.Tick(0);
        a.CurrentTimeSeconds.ShouldBe(.5, 1e-6); b.CurrentTimeSeconds.ShouldBe(0);
    }

    [Fact]
    public void CommandsBeforeAssetReadyAreAppliedOnce()
    {
        var component = new AnimatorComponent(); component.SetFloat("velocity-any", 1);
        var graph = AnimationControllerTests.Graph();
        graph.Transitions.Add(new(Guid.NewGuid(),AnimationControllerTests.A,AnimationControllerTests.B,
            [new(AnimationControllerTests.Speed,Engine.Animation.Controllers.AnimationComparison.Greater,.1)],0));
        var runtime = new AnimatorInstance(component, Model(), graph); runtime.Tick(0); runtime.Tick(0);
        component.CurrentStateId.ShouldBe(AnimationControllerTests.B);
        component.PendingCommands.Count.ShouldBe(0);
    }

    [Fact]
    public void CloneCopiesOnlySettings()
    {
        var original = new AnimatorComponent { StartClipId="a", Autoplay=false, PlaybackSpeed=.5f };
        original.PlayClip("b");
        var clone = (AnimatorComponent)original.Clone();
        clone.StartClipId.ShouldBe("a"); clone.PlaybackSpeed.ShouldBe(.5f);
        clone.Status.ShouldBe(AnimatorStatus.Stopped); clone.PendingCommands.ShouldBeEmpty();
    }

    [Fact]
    public void SceneAndPrefabSaveOnlyConfiguration()
    {
        var component = new AnimatorComponent { StartClipId="a" };
        var runtime = new AnimatorInstance(component, Model()); runtime.Tick(.4);
        var json = JsonSerializer.Serialize(component);
        json.ShouldContain("StartClipId"); json.ShouldNotContain("CurrentTimeSeconds"); json.ShouldNotContain("PendingCommands"); json.ShouldNotContain("Status");
        JsonSerializer.Deserialize<AnimatorComponent>(json)!.CurrentTimeSeconds.ShouldBe(0);
        var registry = new ComponentSerializerRegistry(); var options = new SerializerOptions().Options;
        var entity = new Entity(1,"actor"); entity.AddComponent(component);
        var array = new JsonArray(); registry.SerializeEntity(entity,array,options);
        var restored = new Entity(2,"restored"); registry.DeserializeComponent(restored,array[0]!.AsObject(),options,strict:true);
        restored.GetComponent<AnimatorComponent>().StartClipId.ShouldBe("a");
        restored.GetComponent<AnimatorComponent>().CurrentTimeSeconds.ShouldBe(0);
    }

    [Fact]
    public void PauseAndResumePreserveGraphAndBlend()
    {
        var component = new AnimatorComponent { StartClipId="a" };
        var runtime = new AnimatorInstance(component, Model());
        component.CrossFadeClip("b",1); runtime.Tick(.25);
        var revision = runtime.Playback.Pose.Revision;
        component.Pause(); runtime.Tick(1); runtime.Playback.Pose.Revision.ShouldBe(revision); component.Status.ShouldBe(AnimatorStatus.Paused);
        component.Resume(); runtime.Tick(.25); runtime.Playback.BlendWeight.ShouldBe(.5f,1e-6f);
    }

    [Fact]
    public void StopAndUseControllerHaveDistinctResets()
    {
        var component = new AnimatorComponent(); var runtime = new AnimatorInstance(component,Model(),AnimationControllerTests.Graph());
        component.SetFloat("velocity-any",1); runtime.Tick(0);
        component.PlayClip("b"); runtime.Tick(.3); component.CurrentStateId.ShouldBeNull();
        component.UseController(); runtime.Tick(0); component.CurrentStateId.ShouldBe(AnimationControllerTests.A);
        runtime.Controller!.TryGetParameter(AnimationControllerTests.Speed,out var speed).ShouldBeTrue(); speed.ShouldBe(0);
        component.Stop(); component.SetFloat("velocity-any",.7f); component.Play(); runtime.Tick(0);
        runtime.Controller.TryGetParameter(AnimationControllerTests.Speed,out speed).ShouldBeTrue(); speed.ShouldBe((double).7f);
    }

    [Fact]
    public void UniqueNameResolvesButDuplicateNameRequiresId()
    {
        var component = new AnimatorComponent(); var runtime = new AnimatorInstance(component,Model());
        component.PlayClip("clip b"); runtime.Tick(0); component.CurrentClipId.ShouldBe("b");
        component.PlayClip("unknown"); runtime.Tick(0); component.LastError.ShouldNotBeNullOrEmpty(); component.CurrentClipId.ShouldBe("b");
        var data=AnimationControllerTests.Model();
        var duplicateData=new Engine.Animation.Assets.AnimatedModelData(data.Nodes,[],[],
            [new("id-1","duplicate",1,[]),new("id-2","duplicate",1,[])]);
        var duplicate=new AnimatorComponent(); var duplicateRuntime=new AnimatorInstance(duplicate,new Model("model.glb",[],animationData:duplicateData));
        duplicate.PlayClip("duplicate"); duplicateRuntime.Tick(0); duplicate.LastError.ShouldNotBeNullOrEmpty();
        duplicate.PlayClip("id-1"); duplicateRuntime.Tick(0); duplicate.CurrentClipId.ShouldBe("id-1");
    }

    [Fact]
    public void PauseBeforeFirstTickDoesNotGetLost()
    {
        var component = new AnimatorComponent(); component.Pause();
        var runtime = new AnimatorInstance(component,Model(),AnimationControllerTests.Graph()); runtime.Tick(1);
        component.Status.ShouldBe(AnimatorStatus.Paused); component.CurrentTimeSeconds.ShouldBe(0);
    }

    [Fact]
    public void ParameterWritesCoalesceWhileWaitingWithoutCrossingStop()
    {
        var component = new AnimatorComponent();
        for (var i=0;i<1000;i++) component.SetFloat("velocity-any",i);
        component.PendingCommands.Count.ShouldBe(1);
        component.Stop(); component.SetFloat("velocity-any",.5f);
        component.PendingCommands.Count.ShouldBe(3);
    }
}
