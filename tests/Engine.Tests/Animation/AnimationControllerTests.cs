using System.Numerics;
using Engine.Animation.Assets;
using Engine.Animation.Controllers;
using Engine.Animation.Runtime;
using Shouldly;

namespace Engine.Tests.Animation;

public class AnimationControllerTests
{
    internal static readonly Guid A = Guid.Parse("00000000-0000-0000-0000-000000000001");
    internal static readonly Guid B = Guid.Parse("00000000-0000-0000-0000-000000000002");
    internal static readonly Guid C = Guid.Parse("00000000-0000-0000-0000-000000000003");
    internal static readonly Guid Speed = Guid.Parse("00000000-0000-0000-0000-000000000011");
    internal static readonly Guid Ground = Guid.Parse("00000000-0000-0000-0000-000000000012");
    internal static readonly Guid Count = Guid.Parse("00000000-0000-0000-0000-000000000013");
    internal static readonly Guid Fire = Guid.Parse("00000000-0000-0000-0000-000000000014");
    internal static readonly Guid Other = Guid.Parse("00000000-0000-0000-0000-000000000015");
    internal static AnimatedModelData Model() => new([new("root", -1, Matrix4x4.Identity)], [], [],
        [new("a", "clip a", 1, [new(0, [new(0, Vector3.Zero), new(1, Vector3.UnitX)])]),
         new("b", "clip b", 1, [new(0, [new(0, new Vector3(10,0,0))])]),
         new("c", "clip c", 1, [new(0, [new(0, new Vector3(-10,0,0))])])]);
    internal static AnimationControllerDefinition Graph() => new()
    {
        ModelPath = "assets/models/example.glb", EntryStateId = A,
        Parameters = [new(Speed, "velocity-any", AnimationParameterType.Float), new(Ground, "ground-any", AnimationParameterType.Bool),
            new(Count, "count-any", AnimationParameterType.Int), new(Fire, "fire-any", AnimationParameterType.Trigger), new(Other, "other-any", AnimationParameterType.Trigger)],
        States = [new(A, "rest-custom", "a"), new(B, "travel-custom", "b"), new(C, "action-custom", "c")]
    };
    private static AnimationTransitionDefinition Edge(Guid from, Guid to, List<AnimationCondition>? conditions = null,
        float duration = 0, bool wait = false, int priority = 0, int order = 0) => new(Guid.NewGuid(), from, to, conditions ?? [], duration, wait, priority, order);

    [Fact]
    public void ArbitraryNamesAndParameterTypesWork()
    {
        var graph = Graph() with { Transitions = [Edge(A, B, [new(Speed, AnimationComparison.Greater, .1), new(Ground, AnimationComparison.IsSet), new(Count, AnimationComparison.Equal, 3)])] };
        var evaluator = new AnimationControllerEvaluator(graph, Model()); var player = new ClipPlayback(Model());
        evaluator.SetFloat("velocity-any", .5f).ShouldBeTrue(); evaluator.SetBool("ground-any", true).ShouldBeTrue(); evaluator.SetInt("count-any", 3).ShouldBeTrue();
        evaluator.Tick(0, player); evaluator.CurrentStateId.ShouldBe(B);
        evaluator.SetBool("velocity-any", true).ShouldBeFalse();
    }

    [Fact]
    public void OnlyWinningTransitionConsumesTriggers()
    {
        var graph = Graph() with { Transitions = [Edge(A,B,[new(Fire,AnimationComparison.IsSet)],priority:2), Edge(A,C,[new(Other,AnimationComparison.IsSet)],priority:1),
            Edge(B,C,[new(Other,AnimationComparison.IsSet)]), Edge(C,A,[new(Fire,AnimationComparison.IsSet)])] };
        var evaluator = new AnimationControllerEvaluator(graph, Model()); var player = new ClipPlayback(Model());
        evaluator.SetTrigger("fire-any"); evaluator.SetTrigger("other-any");
        evaluator.Tick(0, player); evaluator.CurrentStateId.ShouldBe(B);
        evaluator.Tick(0, player); evaluator.CurrentStateId.ShouldBe(C);
        evaluator.Tick(0, player); evaluator.CurrentStateId.ShouldBe(C);
    }

    [Fact]
    public void EqualPriorityUsesPersistedOrder()
    {
        var graph = Graph() with { Transitions = [Edge(A,B,order:4), Edge(A,C,order:2)] };
        var evaluator = new AnimationControllerEvaluator(graph, Model()); evaluator.Tick(0, new(Model()));
        evaluator.CurrentStateId.ShouldBe(C);
    }

    [Fact]
    public void AndConditionsAndSeparateOrEdges()
    {
        var graph = Graph() with { Transitions = [Edge(A,B,[new(Speed,AnimationComparison.Greater,.1),new(Ground,AnimationComparison.IsSet)]), Edge(A,C,[new(Count,AnimationComparison.Equal,3)])] };
        var evaluator = new AnimationControllerEvaluator(graph, Model()); var player = new ClipPlayback(Model());
        evaluator.SetFloat("velocity-any", 1); evaluator.Tick(0, player); evaluator.CurrentStateId.ShouldBe(A);
        evaluator.SetInt("count-any", 3); evaluator.Tick(0, player); evaluator.CurrentStateId.ShouldBe(C);
    }

    [Fact]
    public void AtMostOneTransitionPerTick()
    {
        var graph = Graph() with { Transitions = [Edge(A,B), Edge(B,C)] };
        var evaluator = new AnimationControllerEvaluator(graph, Model()); evaluator.Tick(0, new(Model()));
        evaluator.CurrentStateId.ShouldBe(B);
    }

    [Fact]
    public void ControllerWaitsForBlendButExplicitPlaybackCanInterrupt()
    {
        var graph = Graph() with { Transitions = [Edge(A,B,duration:1), Edge(B,C)] };
        var evaluator = new AnimationControllerEvaluator(graph, Model()); var player = new ClipPlayback(Model());
        evaluator.Tick(0, player); evaluator.Tick(.25, player); evaluator.CurrentStateId.ShouldBe(B);
        var shown = player.Pose.LocalPoses.Span[0]; player.CrossFade("c", .2f, true);
        player.Pose.LocalPoses.Span[0].ShouldBe(shown);
        player.Tick(.2); player.CurrentClipId.ShouldBe("c");
    }

    [Fact]
    public void LargeTickCrossingLoopBoundaryMeetsExitTime()
    {
        var graph = Graph() with { Transitions = [Edge(A,B,wait:true)] };
        var evaluator = new AnimationControllerEvaluator(graph, Model()); var player = new ClipPlayback(Model());
        evaluator.Tick(0, player); evaluator.CurrentStateId.ShouldBe(A);
        evaluator.Tick(2.25, player); evaluator.CurrentStateId.ShouldBe(B);
    }

    [Fact]
    public void PausedGraphRetainsParameterChangesUntilResume()
    {
        var graph = Graph() with { Transitions = [Edge(A,B,[new(Speed,AnimationComparison.Greater,.1)])] };
        var evaluator = new AnimationControllerEvaluator(graph, Model()); var player = new ClipPlayback(Model());
        evaluator.Tick(0, player); player.Pause(); evaluator.SetFloat("velocity-any", 1);
        evaluator.Tick(1, player); evaluator.CurrentStateId.ShouldBe(A); player.CurrentTime.ShouldBe(0);
        player.Resume(); evaluator.Tick(0, player); evaluator.CurrentStateId.ShouldBe(B);
    }

    [Fact]
    public void ZeroTempoStillAllowsParameterTransition()
    {
        var graph = Graph(); graph.States[0] = graph.States[0] with { Speed = 0 };
        graph.Transitions.Add(Edge(A,B,[new(Speed,AnimationComparison.Greater,.1)]));
        var evaluator = new AnimationControllerEvaluator(graph, Model()); var player = new ClipPlayback(Model());
        evaluator.Tick(0, player); evaluator.SetFloat("velocity-any", 1); evaluator.Tick(1, player);
        evaluator.CurrentStateId.ShouldBe(B);
    }

    [Fact]
    public void UnknownClipIdIsError()
    {
        var graph = Graph(); graph.States[0] = graph.States[0] with { ClipId = "missing" };
        AnimationControllerValidator.Validate(graph, Model()).ShouldContain(e => e.Contains("missing"));
    }
}
