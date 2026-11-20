using System.Diagnostics;
using Engine.Core;
using Engine.Platform.SilkNet;
using Engine.Renderer.Pipeline;
using Serilog;

namespace Benchmark.Cli;

public sealed class CliBenchmarkLayer(
    PerfRunOptions options,
    IGraphics2D graphics2D,
    IGraphics3D graphics3D,
    BenchmarkRunnerFactory runners) : ILayer
{
    private static readonly ILogger Logger = Log.ForContext<CliBenchmarkLayer>();

    private readonly Stopwatch _wall = new();
    private long? _previousFrameStart;
    private readonly BenchmarkProcessSampler _sampler = new();
    private readonly Graphics2DStatsAggregator _stats2D = new();
    private readonly PipelineStatsAggregator _stats3D = new();
    private readonly List<float> _frameTimes = new();
    private readonly List<BenchmarkResult> _iterationResults = new();
    private readonly List<float> _allFrameTimes = new();

    private BenchmarkRun? _run;
    private bool _runCreatePending = true;
    private long _phaseElapsedTicks;
    private float PhaseSeconds => (float)((double)_phaseElapsedTicks / Stopwatch.Frequency);
    private float _totalMeasuredSeconds;
    private bool _warmingUp;
    private bool _measuring;
    private bool _done;
    private int _exitCode;
    private int _measureIteration;

    public int ExitCode => _exitCode;

    public void OnAttach()
    {
        _previousFrameStart = null;
        _wall.Start();
        _sampler.Start();
        Environment.SetEnvironmentVariable("BENCHMARK_SEED", options.Seed.ToString());

        runners.Prepare(options.Category);
        var runner = runners.Create(options.Category);
        if (runner == null)
        {
            Fail(2, $"Unknown category: {options.Category}");
            return;
        }

        if (runner is Benchmark3DRunner threeD)
            threeD.SetCliScenePath(options.SceneFile);

        _runCreatePending = true;
        _warmingUp = false;
        _measuring = false;
        _phaseElapsedTicks = 0;
        _measureIteration = 0;
        Logger.Information(
            "Perf run {Category}:{Test} warmup={Warmup}s measure={Measure}s x{Iterations} (scene load deferred to first frame)",
            options.Category, options.TestId, options.WarmupSeconds, options.MeasureSeconds, options.MeasureIterations);
    }

    public void OnDetach() => runners.Dispose2D();

    public void OnUpdate(TimeSpan delta)
        => OnUpdate(delta, Stopwatch.GetTimestamp());

    internal void OnUpdate(TimeSpan delta, long frameStart)
    {
        if (_done)
            return;

        if (_runCreatePending)
        {
            if (!TryCreateBenchmarkRun())
                return;
            // Scene creation/asset warmup is not a completed render frame.
            frameStart = Stopwatch.GetTimestamp();
        }

        if (_run == null)
            return;

        if (_wall.Elapsed.TotalSeconds > options.StartupTimeoutSeconds)
        {
            Fail(3, $"Timeout ({options.StartupTimeoutSeconds}s)");
            return;
        }

        if (_previousFrameStart is { } previous)
        {
            // Update-entry to update-entry includes the previous frame's rendering, presentation
            // and limiter wait. Simulation delta may be clamped, so use the monotonic clock.
            var frameMs = (float)Stopwatch.GetElapsedTime(previous, frameStart).TotalMilliseconds;
            _phaseElapsedTicks += frameStart - previous;
            if (_warmingUp)
            {
                if (PhaseSeconds >= options.WarmupSeconds)
                {
                    _warmingUp = false;
                    _measuring = true;
                    _phaseElapsedTicks = 0;
                    _frameTimes.Clear();
                    _sampler.Clear();
                    _stats2D.Clear();
                    _stats3D.Clear();
                }
            }
            else if (_measuring)
            {
                _frameTimes.Add(frameMs);
                _sampler.SampleDuringMeasure();
                if (_run.SamplesRenderer2D)
                    _stats2D.AddSample(graphics2D.GetStats());
                else
                    _stats3D.AddSample(graphics3D.GetStats());
                if (PhaseSeconds >= options.MeasureSeconds)
                    CompleteMeasureIteration();
            }
        }

        if (_done)
            return;

        _previousFrameStart = frameStart;
        _run.Tick(delta);
    }

    public void Draw() { }

    public void HandleInputEvent(Engine.Events.Input.InputEvent windowEvent) { }

    private void CompleteMeasureIteration()
    {
        var cpu = _sampler.CpuSamples;
        var mem = _sampler.MemSamples;
        var iteration = BenchmarkResultBuilder.Build(
            _run!,
            _frameTimes,
            PhaseSeconds,
            _frameTimes.Count,
            cpu.Count > 0 ? (float)cpu.Average() : 0,
            cpu.Count > 0 ? cpu.Max() : 0,
            cpu.Count > 0 ? cpu.Min() : 0,
            mem.Count > 0 ? (long)mem.Average() : 0,
            mem.Count > 0 ? mem.Max() : 0,
            mem.Count > 0 ? mem.Min() : 0,
            _run!.SamplesRenderer2D ? _stats2D : null,
            _run.SamplesRenderer2D ? null : _stats3D);
        _iterationResults.Add(iteration);
        _allFrameTimes.AddRange(_frameTimes);
        _totalMeasuredSeconds += PhaseSeconds;
        _measureIteration++;

        if (_measureIteration < options.MeasureIterations)
        {
            _phaseElapsedTicks = 0;
            _frameTimes.Clear();
            _sampler.Clear();
            _stats2D.Clear();
            _stats3D.Clear();
            return;
        }

        FinishSuccess();
    }

    private void FinishSuccess()
    {
        if (_done)
            return;
        _done = true;

        var iterationFps = _iterationResults.ConvertAll(r => r.AverageFPS);
        var iterationFrameMs = _iterationResults.ConvertAll(r => r.AverageFrameTime);

        var last = _iterationResults[^1];
        var result = BenchmarkResultBuilder.Build(
            _run!,
            _allFrameTimes,
            _totalMeasuredSeconds,
            _allFrameTimes.Count,
            last.AverageCpuUsage,
            last.MaxCpuUsage,
            last.MinCpuUsage,
            last.AverageMemoryUsageMB,
            last.MaxMemoryUsageMB,
            last.MinMemoryUsageMB,
            null,
            null);
        _run!.Contribute(result);
        foreach (var (key, value) in last.CustomMetrics)
        {
            if (key is "Median Frame Time Ms" or "P95 Frame Time Ms")
                continue;
            result.CustomMetrics.TryAdd(key, value);
        }

        result.CustomMetrics["Measure iterations"] = options.MeasureIterations.ToString();
        for (var i = 0; i < _iterationResults.Count; i++)
        {
            var iter = _iterationResults[i];
            result.CustomMetrics[$"Iteration {i + 1} Avg FPS"] =
                iter.AverageFPS.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);
            result.CustomMetrics[$"Iteration {i + 1} Avg Frame Ms"] =
                iter.AverageFrameTime.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);
        }

        var framesCsv = Path.ChangeExtension(options.OutputPath, ".frames.csv");
        PerfMetricsWriter.WriteFrameCsv(framesCsv, _allFrameTimes);
        var ok = _allFrameTimes.Count > 0;
        PerfMetricsWriter.WriteJson(options.OutputPath, result, options, ok,
            ok ? null : "No frames in measure window",
            _run.SamplesRenderer2D ? "2d" : "3d", framesCsv,
            iterationFps, iterationFrameMs);
        _exitCode = ok ? 0 : 2;
        RequestClose();
    }

    private bool TryCreateBenchmarkRun()
    {
        _runCreatePending = false;
        var runner = runners.Create(options.Category);
        if (runner == null)
        {
            Fail(2, $"Unknown category: {options.Category}");
            return false;
        }

        if (runner is Benchmark3DRunner threeD)
            threeD.SetCliScenePath(options.SceneFile);

        var totalMeasure = options.MeasureSeconds * options.MeasureIterations;
        var settings = new BenchmarkSettings(options.Count, options.WarmupSeconds + totalMeasure);
        if (!runner.TryCreate(options.TestId, settings, out var run, out var createError) || run == null)
        {
            Fail(2, createError ?? "Failed to create benchmark run");
            return false;
        }

        _run = run;
        _warmingUp = options.WarmupSeconds > 0f;
        _measuring = options.WarmupSeconds <= 0f;
        return true;
    }

    private void Fail(int code, string message)
    {
        if (_done)
            return;
        _done = true;
        _exitCode = code;
        PerfMetricsWriter.WriteJson(options.OutputPath,
            new BenchmarkResult { TestName = $"{options.Category}:{options.TestId}" },
            options, false, message, "", null, null, null);
        Logger.Error(message);
        RequestClose();
    }

    private static void RequestClose() => SilkNetContext.Window?.Close();
}
