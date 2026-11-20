using System.Numerics;
using System.Text.Json;
using Editor.Features.Models;
using Engine.Animation.Controllers;
using Engine.Project;
using Engine.Renderer.Models;
using ImGuiNET;

namespace Editor.Features.Animation;

internal enum UnsavedAnimationChoice { Save, Discard, Cancel }

public sealed class AnimationAssetSession : IDisposable
{
    private readonly AnimationGraphPanel _panel;
    private readonly Action<string,Action<Model?>> _load;
    private readonly Func<string,string> _resolve;
    private readonly EditorModelLoadService? _loader;
    private readonly AnimationPreviewRenderer? _renderer;
    private Action? _pending;
    private string? _modelPath;
    private string? _runtimeSignature;
    private long? _observedGeneration;
    private string? _error;
    private bool _disposed, _suspended;
    private readonly Func<string,Model?>? _currentModel;
    internal AnimationControllerDocument? Document => _panel.Document;
    internal AnimationPreviewSession? Preview { get; private set; }
    public long SessionGeneration { get; private set; }
    public bool HasUnsavedPrompt => _pending is not null;

    public AnimationAssetSession(AnimationGraphPanel panel,EditorModelLoadService loader,AnimationPreviewRenderer renderer,IModelFactory models)
        : this(panel,(path,callback)=>loader.Request(path,callback),PathBuilder.Resolve,path=>models.IsCached(path)?models.Create(path):null)
    {
        _loader=loader; _renderer=renderer;
        _load=(path,callback)=>
        {
            var generation=SessionGeneration;
            loader.Request(path,callback,isCurrent:()=>generation==SessionGeneration && !_disposed);
        };
    }
    internal AnimationAssetSession(AnimationGraphPanel panel,Action<string,Action<Model?>> load,Func<string,string> resolve,Func<string,Model?>? currentModel=null)
    {
        _panel=panel; _load=load; _resolve=resolve; _currentModel=currentModel; panel.DrawPreview=DrawPreview;
        panel.CloseRequested=()=>RequestClose(); panel.ReloadRequested=Reload;
    }
    public void Open(string path)
    {
        if(_disposed)return;
        Switch(() =>
        {
            if(!AnimationControllerSerializer.TryLoad(path,out var definition,out _error)) { _panel.ShowError(_error); return; }
            OpenNow(new(definition!,path));
        });
    }
    internal void OpenDocument(AnimationControllerDocument document) => Switch(()=>OpenNow(document));
    public void CreateForModel(string relativeModelPath,string controllerPath)
    {
        Switch(()=>
        {
            var generation=++SessionGeneration;
            _load(_resolve(relativeModelPath),model=>
            {
                if(generation!=SessionGeneration || _disposed)return;
                if(model?.AnimationData is null) { _error="Model nie zawiera animacji."; return; }
                var id=Guid.NewGuid(); var clip=model.AnimationData.Clips.FirstOrDefault();
                var definition=new AnimationControllerDefinition { ModelPath=relativeModelPath,EntryStateId=clip is null?Guid.Empty:id,
                    States=clip is null?[]:[new(id,"Start",clip.Id)],EditorLayout=clip is null?[]:new() { [id]=new(50,80) } };
                OpenNow(new(definition,controllerPath,isNew:true));
            });
        });
    }
    private void OpenNow(AnimationControllerDocument document)
    {
        ReleasePreview(); _suspended=false; _panel.Open(document); LoadModel(false);
    }
    private bool Switch(Action action)
    {
        if(Document?.IsDirty==true) { _pending=action; return false; }
        action(); return true;
    }
    public bool RequestClose() => Switch(() => { ReleasePreview(); _panel.CloseDocument(); });
    internal bool ResolveUnsaved(UnsavedAnimationChoice choice)
    {
        if(choice==UnsavedAnimationChoice.Cancel) { _pending=null; return true; }
        if(choice==UnsavedAnimationChoice.Save && Document is { } document && !document.TrySave(out _error))return false;
        var action=_pending; _pending=null; action?.Invoke(); return true;
    }
    public void ProjectClosing()
    {
        // Preserve an unsaved document for Save/Discard/Cancel on the next asset open, but retire its GPU session now.
        _pending=null;
        ReleasePreview(clearMetadata:false); _suspended=true; _panel.IsVisible=false;
        _error="Projekt dokumentu został zamknięty. Zapis dotyczy oryginalnego pliku; otwarcie innego zasobu wymaga decyzji o zmianach.";
        if(Document?.IsDirty!=true)_panel.CloseDocument();
    }
    private void ReleasePreview(bool clearMetadata=true)
    {
        SessionGeneration++; Preview?.Dispose(); Preview=null; _renderer?.Release();
        _modelPath=null; _runtimeSignature=null; _observedGeneration=null; if(clearMetadata)_panel.SetModelData(null);
    }
    public void Reload() => LoadModel(true);
    private void LoadModel(bool reload)
    {
        if(_suspended || Document is not { } document)return;
        var modelPath=document.Definition.ModelPath;
        ReleasePreview(); _modelPath=modelPath;
        if(string.IsNullOrWhiteSpace(modelPath))return;
        var generation=SessionGeneration;
        try
        {
            var resolved=_resolve(modelPath);
            void Ready(Model? model)
            {
                if(_disposed || generation!=SessionGeneration || !ReferenceEquals(Document,document))return;
                if(model?.AnimationData is null) { _error="Model nie zawiera obsługiwanych animacji szkieletowych."; return; }
                _error=null; _panel.SetModelData(model.AnimationData); BuildPreview(model);
            }
            if(reload && _loader is not null)_loader.RequestReload(resolved,Ready,()=>generation==SessionGeneration && !_disposed);
            else _load(resolved,Ready);
        }
        catch(Exception e) when(e is ArgumentException or IOException or InvalidOperationException) { _error=e.Message; }
    }
    private static string Signature(AnimationControllerDefinition definition) => JsonSerializer.Serialize(definition with { EditorLayout=[] });
    private void BuildPreview(Model model)
    {
        Preview?.Dispose(); Preview=null; _renderer?.Release(); _observedGeneration=model.Generation;
        if(model.AnimationData is null)
        { _error="Model nie zawiera animacji szkieletowych. Wybierz inny model lub reimportuj zasób."; return; }
        _error=null; Preview=new();
        var definition=Document!.Definition;
        var valid=AnimationControllerValidator.Validate(definition,model.AnimationData).Count==0;
        Preview.Open(model,valid ? definition : null);
        _runtimeSignature=Signature(definition);
        _panel.ActivePreviewState=null; _panel.ActivePreviewTransition=null;
    }
    public void Tick(TimeSpan dt,bool isPlay)
    {
        _panel.IsReadOnly=isPlay;
        if(_disposed || !_panel.IsVisible || _suspended)return;
        if(_observedGeneration is { } observed && _modelPath is { } path && _currentModel?.Invoke(_resolve(path)) is { } current
            && current.Generation!=observed)
        { _panel.SetModelData(current.AnimationData); BuildPreview(current); }
        if(Document is { } document && _modelPath!=document.Definition.ModelPath)LoadModel(false);
        if(Preview?.Model is { } model && Document is { } d && _runtimeSignature!=Signature(d.Definition))BuildPreview(model);
        Preview?.Tick(dt);
        _panel.ActivePreviewState=Preview?.CurrentState; _panel.ActivePreviewTransition=Preview?.ActiveTransition;
    }
    public void DrawDialogs()
    {
        if(_pending is not null)ImGui.OpenPopup("Niezapisany kontroler animacji");
        if(ImGui.BeginPopupModal("Niezapisany kontroler animacji",ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.TextWrapped("Zapisać zmiany kontrolera przed zamknięciem lub otwarciem innego zasobu?");
            if(ImGui.Button("Zapisz") && ResolveUnsaved(UnsavedAnimationChoice.Save))ImGui.CloseCurrentPopup(); ImGui.SameLine();
            if(ImGui.Button("Odrzuć")) { ResolveUnsaved(UnsavedAnimationChoice.Discard); ImGui.CloseCurrentPopup(); } ImGui.SameLine();
            if(ImGui.Button("Anuluj")) { ResolveUnsaved(UnsavedAnimationChoice.Cancel); ImGui.CloseCurrentPopup(); }
            if(_error is not null)ImGui.TextWrapped(_error);
            ImGui.EndPopup();
        }
    }
    private void DrawPreview()
    {
        if(_error is not null)ImGui.TextWrapped(_error);
        if(Preview is not { } preview || Document is not { } document) { ImGui.TextDisabled("Wczytywanie modelu lub brak modelu."); return; }
        if(ImGui.SmallButton("Odtwórz"))preview.Play(); ImGui.SameLine();
        if(ImGui.SmallButton("Pauza"))preview.Pause(); ImGui.SameLine();
        if(ImGui.SmallButton("Stop"))preview.Stop(); ImGui.SameLine();
        ImGui.BeginDisabled(document.ValidationErrors.Count>0);
        if(ImGui.SmallButton("Kontroler"))preview.UseController(); ImGui.EndDisabled(); ImGui.SameLine();
        if(ImGui.SmallButton("Reset parametrów")) { document.PreviewValues.Clear(); preview.Stop(); }
        var current=preview.Animator?.Playback.CurrentClipId;
        ImGui.SetNextItemWidth(200);
        if(ImGui.BeginCombo("Klip",current ?? "Wybierz"))
        {
            foreach(var clip in preview.Model!.AnimationData!.Clips)if(ImGui.Selectable(clip.Name,current==clip.Id))preview.PlayClip(clip.Id);
            ImGui.EndCombo();
        }
        if(preview.IsClipMode && preview.Model!.AnimationData!.Clips.FirstOrDefault(c=>c.Id==current) is { } selected)
        {
            var seconds=(float)preview.CurrentTime; ImGui.SameLine(); ImGui.SetNextItemWidth(240);
            if(ImGui.SliderFloat("Czas",ref seconds,0,(float)selected.DurationSeconds,"%.2f s")) { preview.Pause(); preview.SeekClip(seconds); }
        }
        if(preview.Error is { } error)ImGui.TextWrapped(error);
        if(ImGui.BeginTable("preview-columns",2,ImGuiTableFlags.Resizable))
        {
            ImGui.TableSetupColumn("Model",ImGuiTableColumnFlags.WidthStretch); ImGui.TableSetupColumn("Test",ImGuiTableColumnFlags.WidthFixed,250);
            ImGui.TableNextRow(); ImGui.TableSetColumnIndex(0);
            var size=Vector2.Max(new(100,80),ImGui.GetContentRegionAvail());
            if(_renderer is not null)
            {
                var texture=_renderer.Render(preview,(uint)size.X,(uint)size.Y);
                if(texture!=0)ImGui.Image((IntPtr)texture,size,new(0,1),new(1,0));
                if(ImGui.IsItemHovered())
                {
                    if(ImGui.IsMouseDragging(ImGuiMouseButton.Right)) { _renderer.Yaw+=ImGui.GetIO().MouseDelta.X*.01f; _renderer.Pitch=System.Math.Clamp(_renderer.Pitch+ImGui.GetIO().MouseDelta.Y*.01f,-1.3f,1.3f); }
                    _renderer.DistanceScale=System.Math.Clamp(_renderer.DistanceScale*MathF.Pow(.9f,ImGui.GetIO().MouseWheel),.3f,5);
                }
            }
            ImGui.TableSetColumnIndex(1); ImGui.BeginChild("test-parameters",new(0,size.Y));
            ImGui.TextWrapped($"Stan: {document.Definition.States.FirstOrDefault(s=>s.Id==preview.CurrentState)?.Name ?? "klip"}");
            ImGui.Text($"Mieszanie: {preview.BlendWeight:P0}");
            foreach(var p in document.Definition.Parameters)
            {
                ImGui.PushID(p.Id.ToString());
                var value=document.PreviewValues.GetValueOrDefault(p.Id,p.Type switch { AnimationParameterType.Float=>p.FloatDefault,AnimationParameterType.Int=>p.IntDefault,AnimationParameterType.Bool=>p.BoolDefault?1:0,_=>0 });
                if(!preview.IsClipMode && preview.Animator?.Controller is { } evaluator && evaluator.TryGetParameter(p.Id,out var actual))value=actual;
                if(p.Type==AnimationParameterType.Float) { var v=(float)value; if(ImGui.InputFloat(p.Name,ref v)) { document.PreviewValues[p.Id]=v; preview.SetFloat(p.Name,v); } }
                if(p.Type==AnimationParameterType.Int) { var v=(int)value; if(ImGui.InputInt(p.Name,ref v)) { document.PreviewValues[p.Id]=v; preview.SetInt(p.Name,v); } }
                if(p.Type==AnimationParameterType.Bool) { var v=value!=0; if(ImGui.Checkbox(p.Name,ref v)) { document.PreviewValues[p.Id]=v?1:0; preview.SetBool(p.Name,v); } }
                if(p.Type==AnimationParameterType.Trigger && ImGui.Button(p.Name))preview.SetTrigger(p.Name);
                ImGui.PopID();
            }
            ImGui.EndChild(); ImGui.EndTable();
        }
    }
    public void Dispose() { if(_disposed)return; _disposed=true; ReleasePreview(); _panel.DrawPreview=null; _pending=null; }
}
