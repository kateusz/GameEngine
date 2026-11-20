using ECS;
using Editor.AssetPicker;
using Editor.ComponentEditors.Core;
using Editor.Features.Animation;
using Editor.Features.History;
using Editor.UI.Elements;
using Engine.Animation.Controllers;
using Engine.Project;
using Engine.Renderer.Models;
using Engine.Scene;
using ImGuiNET;
using SceneComponents.Animation;
using SceneComponents.Rendering;

namespace Editor.ComponentEditors.Animation;

public sealed class AnimatorComponentEditor(AssetPathField paths,UIPropertyRenderer properties,IEditorHistory history,
    AnimationAssetSession assets,ISceneContext sceneContext,IModelFactory models) : ComponentEditor<AnimatorComponent>(history)
{
    protected override string DisplayName => "Animator";
    protected override void DrawContent(AnimatorComponent component,Entity entity)
    {
        var playing=sceneContext.State==SceneState.Play;
        ImGui.BeginDisabled(playing);
        paths.Draw("Kontroler",AssetKind.AnimationController,component.ControllerPath,
            path=>MultiField.WriteEach(entity,(Entity e,string? p)=>e.GetComponent<AnimatorComponent>().ControllerPath=p,path));
        if(!string.IsNullOrWhiteSpace(component.ControllerPath) && ImGui.Button("Otwórz graf"))assets.Open(PathBuilder.Resolve(component.ControllerPath));
        properties.DrawPropertyField("Autoodtwarzanie",entity,e=>e.GetComponent<AnimatorComponent>().Autoplay,(e,v)=>e.GetComponent<AnimatorComponent>().Autoplay=v);
        properties.DrawPropertyField("Pętla klipu",entity,e=>e.GetComponent<AnimatorComponent>().Loop,(e,v)=>e.GetComponent<AnimatorComponent>().Loop=v);
        properties.DrawPropertyField("Tempo",entity,e=>e.GetComponent<AnimatorComponent>().PlaybackSpeed,(e,v)=>e.GetComponent<AnimatorComponent>().PlaybackSpeed=v,MultiField.SameFloat);
        var clip=component.StartClipId ?? "";
        if(ImGui.InputText("Klip startowy",ref clip,256,ImGuiInputTextFlags.EnterReturnsTrue))component.StartClipId=string.IsNullOrWhiteSpace(clip)?null:clip;
        if(entity.TryGetComponent<ModelRendererComponent>(out var renderer) && !string.IsNullOrWhiteSpace(renderer.ModelPath)
            && models.IsCached(PathBuilder.Resolve(renderer.ModelPath)) && models.Create(PathBuilder.Resolve(renderer.ModelPath)) is { } model)
        {
            if(ImGui.BeginCombo("Klipy modelu",component.StartClipId ?? "Bind pose"))
            {
                if(ImGui.Selectable("Bind pose",component.StartClipId is null))component.StartClipId=null;
                if(model.AnimationData is { } data)foreach(var item in data.Clips)if(ImGui.Selectable(item.Name,item.Id==component.StartClipId))component.StartClipId=item.Id;
                ImGui.EndCombo();
            }
            if(!playing)foreach(var error in ValidateBinding(component,renderer,model,PathBuilder.Resolve))ImGui.TextWrapped(error);
        }
        ImGui.EndDisabled();
        if(playing)
        {
            ImGui.Text($"Stan: {component.Status} | czas {component.CurrentTimeSeconds:F2}s");
            ImGui.TextWrapped($"Klip: {component.CurrentClipId ?? "bind pose"} | stan grafu: {component.CurrentStateId}");
            ImGui.Text($"Mieszanie: {component.BlendWeight:P0}");
            if(ImGui.SmallButton("Pauza"))component.Pause(); ImGui.SameLine();
            if(ImGui.SmallButton("Wznów"))component.Resume(); ImGui.SameLine();
            if(ImGui.SmallButton("Stop"))component.Stop();
        }
        if(component.LastError is { } runtimeError)ImGui.TextColored(new(1,.4f,.3f,1),runtimeError);
    }
    internal static IReadOnlyList<string> ValidateBinding(AnimatorComponent component,ModelRendererComponent renderer,Model model,Func<string,string> resolve)
    {
        if(renderer.MeshIndex is not null || renderer.SuppressDraw)return ["Stary rozpakowany model wymaga jawnego reimportu jako animowany."];
        if(model.AnimationData is null)return ["Model nie zawiera danych animacji."];
        if(string.IsNullOrWhiteSpace(component.ControllerPath))return component.StartClipId is { Length:>0 } clip && !model.AnimationData.Clips.Any(c=>c.Id==clip) ? [$"Brak klipu '{clip}'. Wybierz nowy klip startowy."] : [];
        try
        {
            if(!AnimationControllerSerializer.TryLoad(resolve(component.ControllerPath),out var definition,out var error))return [error ?? "Nie można wczytać kontrolera."];
            var comparison=OperatingSystem.IsWindows()?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal;
            if(!string.Equals(System.IO.Path.GetFullPath(resolve(definition!.ModelPath)),System.IO.Path.GetFullPath(model.Path),comparison))return ["Kontroler wskazuje inny model. Wybierz właściwy kontroler lub zmień model w grafie."];
            return AnimationControllerValidator.Validate(definition,model.AnimationData);
        }
        catch(Exception e) when(e is ArgumentException or IOException) { return [e.Message]; }
    }
}
