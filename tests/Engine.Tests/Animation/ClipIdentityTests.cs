using System.Numerics;
using Engine.Animation.Assets;
using Shouldly;

namespace Engine.Tests.Animation;

public class ClipIdentityTests
{
    [Fact]
    public void AnonymousClip_ReorderPreservesId_EditInvalidatesId()
    {
        var a = new AnimationChannel(1, [new(0, Vector3.Zero), new(1, Vector3.UnitX)]);
        var b = new AnimationChannel(2, [new(0, Vector3.Zero)]);
        var id = ClipIdentity.Create("", false, [a, b]);
        ClipIdentity.Create("", false, [b, a]).ShouldBe(id);
        ClipIdentity.Create("", false, [new(1, [new(0, Vector3.Zero), new(1, Vector3.UnitY)]), b]).ShouldNotBe(id);
    }

    [Fact]
    public void UniqueNamedClipKeepsIdentityWhenKeysChange()
    {
        ClipIdentity.Create("custom clip", true, []).ShouldBe("custom clip");
    }
}
