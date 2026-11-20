using Engine.Animation.Import;
using Shouldly;

namespace Engine.Tests.Animation;

public class AnimationSourcePolicyTests
{
    [Theory]
    [InlineData("STEP")]
    [InlineData("CUBICSPLINE")]
    public void UnsupportedInterpolationReportsSampler(string interpolation)
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".gltf");
        try
        {
            File.WriteAllText(path, "{\"animations\":[{\"samplers\":[{\"interpolation\":\"" + interpolation + "\"}]}]}");
            AnimationSourcePolicy.Validate(path).ShouldContain(e => e.Contains(interpolation) && e.Contains("sampler"));
        }
        finally { File.Delete(path); }
    }
}
