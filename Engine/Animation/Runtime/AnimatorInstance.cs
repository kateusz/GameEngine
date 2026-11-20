using Engine.Animation.Controllers;
using Engine.Renderer.Models;
using SceneComponents.Animation;

namespace Engine.Animation.Runtime;

/// <summary>Owns one entity's transport, graph parameters and pose. Models remain shared.</summary>
public sealed class AnimatorInstance
{
    private readonly AnimatorComponent _component;
    private bool _controllerMode, _running, _paused;
    public ClipPlayback Playback { get; }
    public AnimationControllerEvaluator? Controller { get; }
    public long ModelGeneration { get; }

    public AnimatorInstance(AnimatorComponent component, Model model, AnimationControllerDefinition? controller = null)
    {
        _component = component; ModelGeneration = model.Generation;
        Playback = new(model.AnimationData ?? throw new ArgumentException("Model does not contain skeletal animation data."));
        if (controller is not null) { Controller = new(controller, model.AnimationData); _controllerMode = true; }
        if (component.Autoplay)
        {
            if (_controllerMode) _running = true;
            else if (!string.IsNullOrWhiteSpace(component.StartClipId)) _running = Playback.Play(component.StartClipId, component.Loop, 1);
        }
        component.LastError = Playback.LastError;
        Publish();
    }

    public void Tick(double dt)
    {
        foreach (var command in _component.PendingCommands) Apply(command);
        _component.PendingCommands.Clear();
        var speed = _component.PlaybackSpeed;
        if (!float.IsFinite(speed) || speed < 0) _component.LastError = "PlaybackSpeed must be finite and nonnegative.";
        else if (_running && !_paused && double.IsFinite(dt) && dt >= 0 && double.IsFinite(dt * speed))
        {
            if (_controllerMode) Controller!.Tick(dt * speed, Playback);
            else Playback.Tick(dt * speed);
        }
        Publish();
    }

    internal void Detach(bool preserveCommands=false)
    {
        var commands=preserveCommands ? _component.PendingCommands.ToArray() : [];
        _component.ResetRuntime(); _component.PendingCommands.AddRange(commands);
    }

    private void Apply(AnimatorCommand c)
    {
        bool success;
        switch (c.Kind)
        {
            case AnimatorCommandKind.SetFloat: success = Controller?.SetFloat(c.Name!, (float)c.Value) ?? false; break;
            case AnimatorCommandKind.SetInt: success = Controller?.SetInt(c.Name!, (int)c.Value) ?? false; break;
            case AnimatorCommandKind.SetBool: success = Controller?.SetBool(c.Name!, c.Value != 0) ?? false; break;
            case AnimatorCommandKind.SetTrigger: success = Controller?.SetTrigger(c.Name!) ?? false; break;
            case AnimatorCommandKind.ResetTrigger: success = Controller?.ResetTrigger(c.Name!) ?? false; break;
            case AnimatorCommandKind.Play:
                if (_controllerMode) { Controller!.Reset(resetParameters: false); _running = true; }
                else
                {
                    var clip = Playback.CurrentClipId ?? _component.StartClipId;
                    _running = clip is not null && Playback.Play(clip, _component.Loop, 1);
                }
                _paused = false; Playback.Resume(); success = _running; break;
            case AnimatorCommandKind.Pause:
                if (_running) { _paused = true; Playback.Pause(); }
                return;
            case AnimatorCommandKind.Resume: _paused = false; Playback.Resume(); return;
            case AnimatorCommandKind.Stop:
                _running = false; _paused = false; Playback.Stop(); Controller?.Reset(); _component.LastError = null; return;
            case AnimatorCommandKind.Seek: Playback.Seek(c.Value); return;
            case AnimatorCommandKind.PlayClip:
                success = Playback.Play(c.Name!, c.Flag, 1);
                if (success) { _controllerMode = false; _running = true; _paused = false; }
                break;
            case AnimatorCommandKind.CrossFadeClip:
                success = Playback.CrossFade(c.Name!, (float)c.Value, _component.Loop);
                if (success) { Playback.SetSpeed(1); _controllerMode = false; _running = true; }
                break;
            case AnimatorCommandKind.TransitionToState:
                if(Controller is null || !Controller.TransitionToState(c.Name!, (float)c.Value,Playback))
                { _component.LastError=Controller?.LastError ?? "No animation controller is assigned."; return; }
                _controllerMode=true; _running=true; _component.LastError=null; return;
            case AnimatorCommandKind.UseController:
                if (Controller is null) { _component.LastError = "No animation controller is assigned."; return; }
                Playback.Stop(); Controller.Reset(c.Flag); _controllerMode = true; _running = true; _paused = false; success = true; break;
            default: return;
        }
        _component.LastError = success ? null : (c.Kind <= AnimatorCommandKind.ResetTrigger
            ? Controller?.LastError ?? "No animation controller is assigned." : Playback.LastError ?? "No animation clip is selected.");
    }

    private void Publish()
    {
        _component.Status = !_running ? AnimatorStatus.Stopped : _paused ? AnimatorStatus.Paused
            : Playback.IsCompleted ? AnimatorStatus.Completed : AnimatorStatus.Playing;
        _component.CurrentClipId = Playback.CurrentClipId;
        _component.CurrentTimeSeconds = Playback.CurrentTime;
        _component.CurrentStateId = _controllerMode ? Controller?.CurrentStateId : null;
        _component.ActiveTransitionId = _controllerMode ? Controller?.ActiveTransitionId : null;
        _component.BlendWeight = Playback.BlendWeight;
    }
}
