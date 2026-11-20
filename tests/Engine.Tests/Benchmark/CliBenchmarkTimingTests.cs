using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Benchmark;
using Benchmark.Cli;
using Engine.Renderer.Pipeline;
using NSubstitute;
using Shouldly;

namespace Engine.Tests.Benchmark;

public class CliBenchmarkTimingTests
{
    [Fact]
    public void CappedFrames_ReportTheWholeIntervalIncludingPresentationAndWaiting()
    {
        WithLayer(warmup: 0, iterations: 1, (layer, output) =>
        {
            for (var frame = 0; frame <= 60; frame++)
                Update(layer, frame / 60.0);

            using var result = JsonDocument.Parse(File.ReadAllText(output));
            var root = result.RootElement;
            root.GetProperty("frameTimeSource").GetString().ShouldBe("update-interval");
            root.GetProperty("frameCount").GetInt32().ShouldBe(60);
            root.GetProperty("avgFps").GetSingle().ShouldBe(60f, 0.01f);
            root.GetProperty("medianFrameTimeMs").GetSingle().ShouldBe(1000f / 60, 0.01f);
            var actualFps = 60f / root.GetProperty("measuredWallSeconds").GetSingle();
            root.GetProperty("avgFps").GetSingle().ShouldBe(actualFps, 0.01f);
        });
    }

    [Fact]
    public void CombinedFps_UsesAllCompletedFramesAndWallTime_InsteadOfMedianIterationFps()
    {
        WithLayer(warmup: 0, iterations: 2, (layer, output) =>
        {
            for (var frame = 0; frame <= 10; frame++)
                Update(layer, frame / 10.0);
            for (var frame = 1; frame <= 4; frame++)
                Update(layer, 1 + frame * 0.25);

            using var result = JsonDocument.Parse(File.ReadAllText(output));
            var root = result.RootElement;
            root.GetProperty("frameCount").GetInt32().ShouldBe(14);
            root.GetProperty("measuredWallSeconds").GetSingle().ShouldBe(2f, 0.001f);
            root.GetProperty("avgFps").GetSingle().ShouldBe(7f, 0.001f);
            root.GetProperty("avgFrameTimeMs").GetSingle().ShouldBe(2000f / 14, 0.001f);
            root.GetProperty("iterationAvgFps")[0].GetSingle().ShouldBe(10f, 0.001f);
            root.GetProperty("iterationAvgFps")[1].GetSingle().ShouldBe(4f, 0.001f);
        });
    }

    [Fact]
    public void WarmupAndIterations_HaveNoMissingOrDuplicatedFrameIntervals()
    {
        WithLayer(warmup: 1, iterations: 2, (layer, output) =>
        {
            // Two 500 ms intervals of warmup, then two one-second measured iterations.
            for (var frame = 0; frame <= 6; frame++)
                Update(layer, frame * 0.5);

            using var result = JsonDocument.Parse(File.ReadAllText(output));
            var root = result.RootElement;
            root.GetProperty("frameCount").GetInt32().ShouldBe(4);
            root.GetProperty("measuredWallSeconds").GetSingle().ShouldBe(2f, 0.001f);
            root.GetProperty("avgFps").GetSingle().ShouldBe(2f, 0.001f);
            root.GetProperty("medianFrameTimeMs").GetSingle().ShouldBe(500f, 0.001f);
        });
    }

    private static void Update(CliBenchmarkLayer layer, double seconds)
    {
        // Simulation delta is clamped/different; presentation timing must use the clock instead.
        layer.OnUpdate(TimeSpan.FromSeconds(0.001), (long)System.Math.Round(seconds * Stopwatch.Frequency));
    }

    private static void WithLayer(float warmup, int iterations, Action<CliBenchmarkLayer, string> verify)
    {
        var directory = Path.Combine(Path.GetTempPath(), "benchmark-timing-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var output = Path.Combine(directory, "result.json");
            var options = new PerfRunOptions("3D", "InstancedMesh", 1, 32, 32, warmup, 1, iterations,
                1, 60, output, 120, null, null);
            var graphics = Substitute.For<IGraphics3D>();
            graphics.GetStats().Returns(new Engine.Renderer.Statistics());
            var layer = new CliBenchmarkLayer(options, Substitute.For<IGraphics2D>(), graphics, null!);
            Set("_run", new EmptyRun());
            Set("_runCreatePending", false);
            Set("_warmingUp", warmup > 0);
            Set("_measuring", warmup <= 0);
            verify(layer, output);

            void Set(string name, object value) => typeof(CliBenchmarkLayer)
                .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(layer, value);
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    private sealed class EmptyRun : BenchmarkRun
    {
        public override string ResultName => "timing";
        public override float DurationSeconds => 10;
        public override void Tick(TimeSpan delta) { }
        public override void Contribute(BenchmarkResult result) { }
        public override void Dispose() { }
    }
}
