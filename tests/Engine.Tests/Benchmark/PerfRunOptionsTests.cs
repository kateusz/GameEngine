using Benchmark.Cli;
using Shouldly;

namespace Engine.Tests.Benchmark;

public class PerfRunOptionsTests
{
    [Fact]
    public void TryParse_requires_output()
    {
        var ok = PerfRunOptions.TryParse(["--perf-run", "--scene", "2D:Profiling2D"], out _, out var err);
        ok.ShouldBeFalse();
        err.ShouldContain("output");
    }

    [Fact]
    public void TryParse_accepts_scene_shorthand()
    {
        var ok = PerfRunOptions.TryParse(
        [
            "--perf-run",
            "--scene", "2D:Profiling2D",
            "--output", "out.json"
        ], out var opts, out var err);

        ok.ShouldBeTrue(err);
        opts.ShouldNotBeNull();
        opts!.Category.ShouldBe("2D");
        opts.TestId.ShouldBe("Profiling2D");
    }
}
