using ECS;
using SceneComponents.Animation;

namespace IslandDash;

/// <summary>Game-specific names and phase policy. The engine owns all clip clocks and skeletal poses.</summary>
public static class PlayerSkeletalAnimation
{
    public const string ControllerPath="assets/animations/player.animcontroller";
    public static void Attach(Context context,Entity owner,Entity visual)
    {
        visual.AddComponent(new AnimatorComponent { ControllerPath=ControllerPath,StartClipId="idle",Autoplay=true });
        visual.AddComponent(new PlayerSkeletalState());
    }
    public static void Update(Context context,Entity owner,ProceduralAnimatorComponent visualDriver)
    {
        if(!context.Contains(visualDriver.VisualEntityId) || !owner.TryGetComponent<PlayerComponent>(out var player))return;
        var visual=context.GetById(visualDriver.VisualEntityId);
        if(!visual.TryGetComponent<AnimatorComponent>(out var animator) || !visual.TryGetComponent<PlayerSkeletalState>(out var state))return;
        var phase=World.State(context)?.Phase ?? GamePhase.Title;
        if((visualDriver.PendingEvents&AnimationEvent.Respawn)!=0 || state.PreviousPhase==GamePhase.Dying && phase==GamePhase.Playing)
        {
            animator.UseController(); animator.Play();
        }
        if(phase==GamePhase.Paused && state.PreviousPhase!=GamePhase.Paused)animator.Pause();
        else if(state.PreviousPhase==GamePhase.Paused && phase!=GamePhase.Paused)animator.Resume();
        state.PreviousPhase=phase;
        var tuning=World.Get<PlayerTuningComponent>(context);
        var speed=new Vector2(player.Velocity.X,player.Velocity.Z).Length()/MathF.Max(.001f,tuning.MaxRunSpeed);
        animator.SetFloat("Speed",phase==GamePhase.Playing?speed:0);
        animator.SetBool("Grounded",phase is GamePhase.Title or GamePhase.LevelComplete || player.Grounded);
        animator.SetFloat("VerticalSpeed",player.Velocity.Y);
        animator.SetBool("Dead",phase is GamePhase.Dying or GamePhase.GameOver);
    }
}

public sealed class PlayerSkeletalState : IGameComponent
{
    public GamePhase? PreviousPhase { get; set; }
    public IComponent Clone() => new PlayerSkeletalState();
}
