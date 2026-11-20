using ECS;
using Editor.ComponentEditors.Core;
using Editor.Features.History;
using Editor.Features.History.Commands;
using Editor.Features.Models;
using Editor.UI.Drawers;
using Editor.UI.Elements;
using Engine.Scene;
using Engine.Renderer.Models;
using Engine.Project;
using ImGuiNET;
using SceneComponents;
using SceneComponents.Rendering;

namespace Editor.ComponentEditors.Rendering;

public class ModelRendererComponentEditor(
    EditorModelLoadService modelLoadService,
    ModelDropTarget modelDropTarget,
    TextureDropTarget textureDropTarget,
    UIPropertyRenderer propertyRenderer,
    IEditorHistory history,
    ISceneContext sceneContext) : ComponentEditor<ModelRendererComponent>(history)
{
    private (ModelAssignmentContext Context,Model Model,string Path,Func<bool> IsCurrent)? _pendingReimport;
    private long _assignmentGeneration;
    private string? _reimportError;
    protected override string DisplayName => "Model Renderer";

    protected override void DrawContent(ModelRendererComponent component, Entity entity)
    {
        var scene=sceneContext.ActiveScene;
        var assignment=new ModelAssignmentContext(scene,MultiField.For(entity).ToArray());
        var project=PathBuilder.AssetsPath;
        long requestGeneration=_assignmentGeneration;
        bool Current() => assignment.IsCurrent(sceneContext.ActiveScene)
            && sceneContext.State==SceneState.Edit && PathBuilder.AssetsPath==project && requestGeneration==_assignmentGeneration;
        modelDropTarget.Draw("Model", (relativePath, model) =>
            {
                if(!Current())return;
                if(assignment.Scene is not null && model?.AnimationData is not null && assignment.Targets.Any(t=>t.Renderer.MeshIndex is not null
                    || t.Renderer.SuppressDraw || assignment.Scene!.GetChildren(t.Entity).Any()))
                { _pendingReimport=(assignment,model,relativePath!,Current); return; }
                history.Execute(new AssignModelsCommand(assignment!,model,relativePath));
            },modelLoadService,MultiField.UniformPath(entity,e=>e.GetComponent<ModelRendererComponent>().ModelPath),
            Current,()=>requestGeneration=++_assignmentGeneration);

        DrawMaterialFields(entity);
        DrawVisibilityZonePicker(entity);
        DrawAnimatedReimport(component,entity);
    }

    private void DrawAnimatedReimport(ModelRendererComponent component,Entity entity)
    {
        if(sceneContext.State!=SceneState.Edit)return;
        if((component.MeshIndex is not null || component.SuppressDraw) && !string.IsNullOrWhiteSpace(component.ModelPath)
            && ImGui.Button("Reimportuj jako model animowany..."))
        {
            var path=component.ModelPath; var scene=sceneContext.ActiveScene;
            if(scene is not null)
            {
                var assignment=new ModelAssignmentContext(scene,MultiField.For(entity).ToArray());
                var project=PathBuilder.AssetsPath; var generation=++_assignmentGeneration;
                bool Current() => sceneContext.State==SceneState.Edit && assignment.IsCurrent(sceneContext.ActiveScene)
                    && PathBuilder.AssetsPath==project && generation==_assignmentGeneration;
                modelLoadService.Request(PathBuilder.Resolve(path),model=>
                {
                    if(!Current())return;
                    if(model?.AnimationData is null)_reimportError="Model nie zawiera danych animacji.";
                    else _pendingReimport=(assignment,model,path,Current);
                },isCurrent:Current);
            }
        }
        if(_reimportError is not null)ImGui.TextWrapped(_reimportError);
        if(_pendingReimport is not { } pending)return;
        if(!pending.IsCurrent()) { _pendingReimport=null; return; }
        if(!pending.Context.Targets.Any(t=>ReferenceEquals(t.Entity,entity)))return;
        ImGui.OpenPopup("Zastąpić poddrzewo modelu?");
        if(ImGui.BeginPopupModal("Zastąpić poddrzewo modelu?",ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.TextWrapped("Reimport zastąpi komponent renderowania i usunie dzieci wybranego modelu, w tym ich lokalne edycje. Cofnięcie przywróci poprzednią reprezentację i identyfikatory encji.");
            if(ImGui.Button("Reimportuj"))
            {
                if(pending.IsCurrent())history.Execute(new AssignModelsCommand(pending.Context,pending.Model,pending.Path));
                _pendingReimport=null; ImGui.CloseCurrentPopup();
            }
            ImGui.SameLine(); if(ImGui.Button("Anuluj")) { _pendingReimport=null; ImGui.CloseCurrentPopup(); }
            ImGui.EndPopup();
        }
    }

    private void DrawMaterialFields(Entity entity)
    {
        propertyRenderer.DrawPropertyField("Color", entity,
            e => e.GetComponent<ModelRendererComponent>().Color,
            (e, v) => e.GetComponent<ModelRendererComponent>().Color = v,
            UIPropertyRenderer.SameVector4);

        textureDropTarget.Draw("Texture",
            relativePath => MultiField.WriteEach(entity,
                (Entity e, string? path) => { e.GetComponent<ModelRendererComponent>().TexturePath = path; },
                relativePath),
            MultiField.UniformPath(entity, e => e.GetComponent<ModelRendererComponent>().TexturePath));

        propertyRenderer.DrawPropertyField("Tiling Factor", entity,
            e => e.GetComponent<ModelRendererComponent>().TilingFactor,
            (e, v) => e.GetComponent<ModelRendererComponent>().TilingFactor = v,
            MultiField.SameFloat);

        propertyRenderer.DrawPropertyField("Metallic", entity,
            e => e.GetComponent<ModelRendererComponent>().Metallic,
            (e, v) => e.GetComponent<ModelRendererComponent>().Metallic = v,
            MultiField.SameFloat);

        propertyRenderer.DrawPropertyField("LOD Bias", entity,
            e => e.GetComponent<ModelRendererComponent>().LodBias,
            (e, v) => e.GetComponent<ModelRendererComponent>().LodBias = v,
            MultiField.SameFloat);

        propertyRenderer.DrawPropertyField("Roughness", entity,
            e => e.GetComponent<ModelRendererComponent>().Roughness,
            (e, v) => e.GetComponent<ModelRendererComponent>().Roughness = v,
            MultiField.SameFloat);

        propertyRenderer.DrawPropertyField("AO", entity,
            e => e.GetComponent<ModelRendererComponent>().Ao,
            (e, v) => e.GetComponent<ModelRendererComponent>().Ao = v,
            MultiField.SameFloat);

        propertyRenderer.DrawPropertyField("Emissive", entity,
            e => e.GetComponent<ModelRendererComponent>().Emissive,
            (e, v) => e.GetComponent<ModelRendererComponent>().Emissive = v,
            UIPropertyRenderer.SameVector3);

        propertyRenderer.DrawPropertyField("Emissive Strength", entity,
            e => e.GetComponent<ModelRendererComponent>().EmissiveStrength,
            (e, v) => e.GetComponent<ModelRendererComponent>().EmissiveStrength = v,
            MultiField.SameFloat);
    }

    private void DrawVisibilityZonePicker(Entity entity)
    {
        var scene = sceneContext.ActiveScene;
        if (scene == null)
            return;

        var currentLabel = "";
        if (MultiField.TryUniform(entity,
                e => e.GetComponent<ModelRendererComponent>().VisibilityZoneEntityId,
                EqualityComparer<int>.Default.Equals,
                out var zoneId))
        {
            currentLabel = zoneId < 0
                ? "(none)"
                : scene.Context.Contains(zoneId)
                    ? scene.Context.GetById(zoneId).Name
                    : $"Missing #{zoneId}";
        }

        UIPropertyRenderer.DrawPropertyRow("Visibility Zone", () =>
        {
            var zones = new List<(int Id, string Name)>();
            foreach (var (zoneEntity, _, _) in scene.Context.View<VisibilityZoneComponent, TransformComponent>())
                zones.Add((zoneEntity.Id, zoneEntity.Name));

            LayoutDrawer.DrawEntityIdCombo("##VisibilityZone", currentLabel,
                selectedId =>
                {
                    MultiField.WriteEach(entity,
                        (Entity e, int id) => { e.GetComponent<ModelRendererComponent>().VisibilityZoneEntityId = id; },
                        selectedId);
                }, zones);
        });
    }
}
