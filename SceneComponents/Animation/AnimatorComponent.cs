using System.Text.Json.Serialization;
using ECS;

namespace SceneComponents.Animation;

/// <summary>Serializable settings and a runtime-only command queue usable by game scripts.</summary>
public sealed class AnimatorComponent : IComponent
{
    public string? ControllerPath { get; set; }
    public string? StartClipId { get; set; }
    public bool Autoplay { get; set; } = true;
    public bool Loop { get; set; } = true;
    public float PlaybackSpeed { get; set; } = 1;
    [JsonIgnore] public AnimatorStatus Status { get; internal set; }
    [JsonIgnore] public string? LastError { get; internal set; }
    [JsonIgnore] public string? CurrentClipId { get; internal set; }
    [JsonIgnore] public Guid? CurrentStateId { get; internal set; }
    [JsonIgnore] public double CurrentTimeSeconds { get; internal set; }
    [JsonIgnore] public Guid? ActiveTransitionId { get; internal set; }
    [JsonIgnore] public float BlendWeight { get; internal set; }
    internal List<AnimatorCommand> PendingCommands { get; } = [];

    public void SetFloat(string name, float value) => Parameter(AnimatorCommandKind.SetFloat, name, value);
    public void SetInt(string name, int value) => Parameter(AnimatorCommandKind.SetInt, name, value);
    public void SetBool(string name, bool value) => Parameter(AnimatorCommandKind.SetBool, name, value ? 1 : 0);
    public void SetTrigger(string name) => Parameter(AnimatorCommandKind.SetTrigger, name, 1);
    public void ResetTrigger(string name) => Parameter(AnimatorCommandKind.ResetTrigger, name, 0);
    public void Play() => Enqueue(new(AnimatorCommandKind.Play));
    public void Pause() => Enqueue(new(AnimatorCommandKind.Pause));
    public void Resume() => Enqueue(new(AnimatorCommandKind.Resume));
    public void Stop() => Enqueue(new(AnimatorCommandKind.Stop));
    public void Seek(double seconds) => Enqueue(new(AnimatorCommandKind.Seek, Value: seconds));
    public void PlayClip(string clipId, bool loop = true) => Enqueue(new(AnimatorCommandKind.PlayClip, clipId, Flag: loop));
    public void CrossFadeClip(string clipId, float durationSeconds) => Enqueue(new(AnimatorCommandKind.CrossFadeClip, clipId, durationSeconds));
    public void TransitionToState(string stateName,float durationSeconds=.2f) => Enqueue(new(AnimatorCommandKind.TransitionToState,stateName,durationSeconds));
    public void UseController(bool reset = true) => Enqueue(new(AnimatorCommandKind.UseController, Flag: reset));

    private void Parameter(AnimatorCommandKind kind, string name, double value)
    {
        if (string.IsNullOrWhiteSpace(name) || !double.IsFinite(value)) { LastError = "Animation parameter name and value must be valid."; return; }
        for (var i = PendingCommands.Count - 1; i >= 0; --i)
        {
            var previous = PendingCommands[i];
            if (previous.Kind > AnimatorCommandKind.ResetTrigger) break;
            var triggerPair = kind is AnimatorCommandKind.SetTrigger or AnimatorCommandKind.ResetTrigger
                && previous.Kind is AnimatorCommandKind.SetTrigger or AnimatorCommandKind.ResetTrigger;
            if (previous.Name == name && (previous.Kind == kind || triggerPair)) { PendingCommands.RemoveAt(i); break; }
        }
        Enqueue(new(kind, name, value));
    }

    private void Enqueue(AnimatorCommand command)
    {
        if (PendingCommands.Count >= 256) { LastError = "Animation command queue is full while the model is unavailable."; return; }
        PendingCommands.Add(command);
    }

    internal void ResetRuntime()
    {
        PendingCommands.Clear(); Status = AnimatorStatus.Stopped; LastError = null; CurrentClipId = null;
        CurrentStateId = null; CurrentTimeSeconds = 0; ActiveTransitionId = null; BlendWeight = 0;
    }

    public IComponent Clone() => new AnimatorComponent
    {
        ControllerPath = ControllerPath, StartClipId = StartClipId, Autoplay = Autoplay, Loop = Loop, PlaybackSpeed = PlaybackSpeed
    };
}
