using Engine.Animation.Assets;

namespace Engine.Animation.Runtime;

/// <summary>Independent transport and two-pose local TRS blending; never moves a gameplay entity.</summary>
public sealed class ClipPlayback
{
    private readonly AnimatedModelData _model;
    private readonly LocalPose[] _targetPose;
    private readonly LocalPose[] _sourcePose;
    private readonly LocalPose[] _blendedPose;
    private AnimationClip? _clip;
    private AnimationClip? _sourceClip;
    private double _time, _sourceTime, _fadeElapsed;
    private float _fadeDuration;
    private bool _loop, _sourceLoop;
    private float _sourceSpeed;
    public AnimationPose Pose { get; }
    public string? CurrentClipId => _clip?.Id;
    public double CurrentTime => _time;
    public double NormalizedTime => _clip is { DurationSeconds: > 0 } ? _time / _clip.DurationSeconds : 0;
    public long CyclesCrossedThisTick { get; private set; }
    public bool IsPlaying { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsCompleted { get; private set; }
    public bool IsBlending => _fadeDuration > 0;
    public float BlendWeight => IsBlending ? (float)System.Math.Clamp(_fadeElapsed / _fadeDuration, 0, 1) : 1;
    public float Speed { get; private set; } = 1;
    public string? LastError { get; private set; }

    public ClipPlayback(AnimatedModelData model)
    {
        _model = model; Pose = new(model);
        _targetPose = new LocalPose[model.Nodes.Length]; _sourcePose = new LocalPose[_targetPose.Length]; _blendedPose = new LocalPose[_targetPose.Length];
    }

    public bool Play(string clipId, bool loop, float speed)
    {
        var clip = FindClip(clipId);
        if (clip is null) return Fail($"Unknown or ambiguous animation clip '{clipId}'.");
        if (!float.IsFinite(speed) || speed < 0) return Fail("Animation speed must be finite and nonnegative.");
        _clip = clip; _time = 0; _loop = loop; Speed = speed;
        _sourceClip = null; _fadeDuration = 0; _fadeElapsed = 0;
        IsPlaying = true; IsPaused = false; IsCompleted = !loop && clip.DurationSeconds == 0; LastError = null;
        CyclesCrossedThisTick = 0;
        Evaluate();
        return true;
    }

    public bool CrossFade(string clipId, float durationSeconds, bool loop)
    {
        var clip = FindClip(clipId);
        if (clip is null) return Fail($"Unknown or ambiguous animation clip '{clipId}'.");
        if (!float.IsFinite(durationSeconds) || durationSeconds < 0) return Fail("Animation fade duration must be finite and nonnegative.");
        if (durationSeconds == 0) return Play(clip.Id, loop, Speed);
        // An interrupted blend starts from what is displayed, not either original clip.
        _sourceClip = IsPlaying && !IsBlending ? _clip : null;
        _sourceTime = _time; _sourceLoop = _loop; _sourceSpeed = Speed;
        Pose.LocalPoses.Span.CopyTo(_sourcePose);
        _clip = clip; _time = 0; _loop = loop; _fadeDuration = durationSeconds; _fadeElapsed = 0;
        IsPlaying = true; IsCompleted = false; LastError = null;
        CyclesCrossedThisTick = 0;
        Evaluate();
        return true;
    }

    public bool SetSpeed(float speed)
    {
        if (!float.IsFinite(speed) || speed < 0) return Fail("Animation speed must be finite and nonnegative.");
        Speed = speed; LastError = null; return true;
    }

    public void Seek(double seconds)
    {
        if (_clip is null || !double.IsFinite(seconds)) return;
        _time = System.Math.Max(0, seconds);
        if (_loop && _clip.DurationSeconds > 0) _time %= _clip.DurationSeconds;
        else _time = System.Math.Min(_time, _clip.DurationSeconds);
        _sourceClip = null; _fadeDuration = 0; _fadeElapsed = 0;
        IsCompleted = !_loop && _time >= _clip.DurationSeconds;
        CyclesCrossedThisTick = 0;
        Evaluate();
    }

    public void Pause() { if (IsPlaying) IsPaused = true; }
    public void Resume() => IsPaused = false;

    public void Stop()
    {
        IsPlaying = false; IsPaused = false; IsCompleted = false;
        _time = 0; _sourceClip = null; _fadeDuration = 0; _fadeElapsed = 0;
        CyclesCrossedThisTick = 0; LastError = null;
        Pose.Reset();
    }

    public void Tick(double deltaSeconds)
    {
        CyclesCrossedThisTick = 0;
        if (!IsPlaying || IsPaused || _clip is null || !double.IsFinite(deltaSeconds) || deltaSeconds < 0 || Speed == 0) return;
        var advance = deltaSeconds * Speed;
        if (!double.IsFinite(advance) || !double.IsFinite(_time + advance)) return;
        _time = Advance(_clip, _time, advance, _loop, out var cycles);
        CyclesCrossedThisTick = cycles;
        IsCompleted = !_loop && _time >= _clip.DurationSeconds;
        if (IsBlending)
        {
            _fadeElapsed = System.Math.Min(_fadeDuration, _fadeElapsed + advance);
            if (_sourceClip is { } source && double.IsFinite(deltaSeconds * _sourceSpeed))
                _sourceTime = Advance(source, _sourceTime, deltaSeconds * _sourceSpeed, _sourceLoop, out _);
        }
        Evaluate();
        if (IsBlending && _fadeElapsed >= _fadeDuration) { _fadeDuration = 0; _sourceClip = null; }
    }

    private void Evaluate()
    {
        if (_clip is null) return;
        AnimationSampler.Sample(_model, _clip.Id, _time, _targetPose);
        if (!IsBlending) { Pose.Update(_targetPose); return; }
        if (_sourceClip is { } source) AnimationSampler.Sample(_model, source.Id, _sourceTime, _sourcePose);
        AnimationSampler.Blend(_sourcePose, _targetPose, BlendWeight, _blendedPose);
        Pose.Update(_blendedPose);
    }

    private AnimationClip? FindClip(string idOrName)
    {
        var exact = _model.Clips.FirstOrDefault(c => c.Id == idOrName);
        if (exact is not null) return exact;
        var named = _model.Clips.Where(c => c.Name == idOrName).Take(2).ToArray();
        return named.Length == 1 ? named[0] : null;
    }

    private bool Fail(string error) { LastError = error; return false; }

    private static double Advance(AnimationClip clip, double time, double advance, bool loop, out long cycles)
    {
        cycles = 0;
        if (clip.DurationSeconds <= 0) return 0;
        var next = time + advance;
        if (!double.IsFinite(next)) return time;
        if (!loop) return System.Math.Min(next, clip.DurationSeconds);
        var crossed = System.Math.Floor(next / clip.DurationSeconds);
        cycles = crossed >= long.MaxValue ? long.MaxValue : (long)crossed;
        return next % clip.DurationSeconds;
    }
}
