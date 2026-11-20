using Engine.Animation.Controllers;
using Engine.Animation.Assets;
using Shouldly;

namespace Engine.Tests.Animation;

public class AnimationControllerSerializerTests
{
    [Fact]
    public void ClipRenameRequiresExplicitRebinding()
    {
        var original = AnimationControllerTests.Model();
        var changed = new AnimatedModelData(original.Nodes, original.MeshInstances, original.Skins,
            original.Clips.Select(c => new AnimationClip(c.Id == "a" ? "renamed" : c.Id, c.Name, c.DurationSeconds, c.Channels)));
        AnimationControllerValidator.Validate(AnimationControllerTests.Graph(), changed).ShouldContain(e => e.Contains("missing clip 'a'"));
    }

    [Fact]
    public void AtomicSaveFailureLeavesPreviousFile()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".animcontroller");
        try
        {
            AnimationControllerSerializer.TrySave(path, AnimationControllerTests.Graph(), out _).ShouldBeTrue();
            var previous = File.ReadAllBytes(path);
            AnimationControllerSerializer.TrySave(path, AnimationControllerTests.Graph() with { EntryStateId = Guid.Empty }, out _).ShouldBeFalse();
            File.ReadAllBytes(path).ShouldBe(previous);
            AnimationControllerSerializer.TryLoad(path, out var read, out _).ShouldBeTrue();
            read!.States[0].Name.ShouldBe("rest-custom");
        }
        finally { File.Delete(path); }
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{\"States\":null}")]
    [InlineData("{\"Version\":999}")]
    public void InvalidOrTruncatedJsonDoesNotRun(string json)
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".animcontroller");
        try
        {
            File.WriteAllText(path,json);
            AnimationControllerSerializer.TryLoad(path,out var model,out var error).ShouldBeFalse();
            model.ShouldBeNull(); error.ShouldNotBeNullOrEmpty();
        }
        finally { File.Delete(path); }
    }
}
