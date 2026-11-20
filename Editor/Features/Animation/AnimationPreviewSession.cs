using System.Numerics;
using ECS;
using Engine.Animation.Controllers;
using Engine.Animation.Runtime;
using Engine.Renderer.Models;
using SceneComponents;
using SceneComponents.Animation;
using SceneComponents.Lighting;
using SceneComponents.Rendering;

namespace Editor.Features.Animation;

internal sealed class AnimationPreviewSession : IDisposable
{
    public Context Context { get; }=new();
    public SceneAnimatorStore Store { get; private set; }=null!;
    public Model? Model { get; private set; }
    public AnimatorInstance? Animator { get; private set; }
    private AnimatorComponent? _component;
    public bool IsClosed { get; private set; }
    public bool IsClipMode { get; private set; }
    public double CurrentTime => Animator?.Playback.CurrentTime ?? 0;
    public Guid? CurrentState => IsClipMode ? null : Animator?.Controller?.CurrentStateId;
    public Guid? ActiveTransition => IsClipMode ? null : Animator?.Controller?.ActiveTransitionId;
    public float BlendWeight => Animator?.Playback.BlendWeight ?? 0;
    public string? Error => _component?.LastError;
    public void Open(Model model,AnimationControllerDefinition? controller)
    {
        Store?.Clear(); Context.Clear(); Model=model; IsClosed=false;
        Store=new(Context,p=>p==controller?.ModelPath ? model.Path : p,_=>controller);
        _component=new() { Autoplay=false,ControllerPath=controller is null?null:"preview.animcontroller",StartClipId=model.AnimationData?.Clips.FirstOrDefault()?.Id };
        var entity=new Entity(1,"Podgląd"); entity.AddComponent(new TransformComponent()); entity.AddComponent(_component);
        entity.AddComponent(new ModelRendererComponent { ModelPath=model.Path }); Context.Register(entity);
        var light=new Entity(2,"Światło"); light.AddComponent(new AmbientLightComponent { Color=Vector4.One,Strength=.8f }); Context.Register(light);
        Animator=Store.GetOrCreate(entity,model); IsClipMode=controller is null;
    }
    public void Tick(TimeSpan dt) { if(!IsClosed)Animator?.Tick(dt.TotalSeconds); }
    private void Flush() => Tick(TimeSpan.Zero);
    public void Play() { if(IsClosed)return; if(_component?.Status==AnimatorStatus.Paused)_component.Resume(); else _component?.Play(); Flush(); }
    public void Pause() { _component?.Pause(); Flush(); }
    public void Stop() { _component?.Stop(); Flush(); }
    public void PlayClip(string id) { IsClipMode=true; _component?.PlayClip(id); Flush(); }
    public void UseController() { IsClipMode=false; _component?.UseController(); _component?.Play(); Flush(); }
    public void SeekClip(double seconds) { if(!IsClipMode)return; _component?.Seek(seconds); Flush(); }
    public void SetFloat(string name,float value) => _component?.SetFloat(name,value);
    public void SetInt(string name,int value) => _component?.SetInt(name,value);
    public void SetBool(string name,bool value) => _component?.SetBool(name,value);
    public void SetTrigger(string name) => _component?.SetTrigger(name);
    public void Dispose() { if(IsClosed)return; Store?.Clear(); Context.Clear(); Animator=null; _component=null; Model=null; IsClosed=true; }
}
