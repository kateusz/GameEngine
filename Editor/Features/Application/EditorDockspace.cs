using System.Numerics;
using Editor.AssetPicker;
using Editor.Commands;
using Editor.Features.Project;
using Editor.Features.Scene;
using Editor.Features.Settings;
using Editor.Features.Viewport;
using Editor.Publisher;
using Editor.UI.Drawers;
using Engine.Scene;
using ImGuiNET;
using Serilog;

namespace Editor.Features.Application;

public class EditorDockspace(
    EditorMenuBar menuBar,
    EditorPanels panels,
    BottomPanelHost bottomPanel,
    IEditorViewport editorViewport,
    ViewportComponents viewport,
    EditorSettingsUI editorSettingsUI,
    ProjectSettingsUI projectSettingsUI,
    NewProjectPopup newProjectPopup,
    SceneSettingsPopup sceneSettingsPopup,
    UnsavedSceneGuard unsavedSceneGuard,
    PublishSettingsUI publishSettingsUI,
    CommandPalette commandPalette,
    AssetBrowserDialog assetBrowserDialog,
    RecentProjectsPanel recentProjectsPanel,
    ISceneManager sceneManager,
    IEditorPreferences editorPreferences,
    ISceneContext sceneContext,
    EditorSceneLoadService sceneLoadService,
    global::Editor.Features.Animation.AnimationAssetSession animationAssets)
{
    private static readonly ILogger Logger = Log.ForContext<EditorDockspace>();
    private const int MinAutosaveIntervalSeconds = 5;

    private TimeSpan _timeSinceAutosave;
    private float _sceneLoadingSpinnerRotation;

    public void Draw(TimeSpan deltaTime)
    {
        TickAutosave(deltaTime);
        animationAssets.Tick(deltaTime,sceneContext.State==SceneState.Play);

        var dockspaceOpen = true;
        const ImGuiWindowFlags windowFlags = ImGuiWindowFlags.MenuBar | ImGuiWindowFlags.NoDocking
            | ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoCollapse
            | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove
            | ImGuiWindowFlags.NoBringToFrontOnFocus | ImGuiWindowFlags.NoNavFocus;

        var viewPort = ImGui.GetMainViewport();
        ImGui.SetNextWindowPos(viewPort.Pos);
        ImGui.SetNextWindowSize(viewPort.Size);
        ImGui.SetNextWindowViewport(viewPort.ID);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);

        ImGui.Begin("Editor", ref dockspaceOpen, windowFlags);
        ImGui.PopStyleVar(3);
        {
            // Fixed id — must match DockSpace ID in imgui.ini (GetID changes when window name changes).
            const uint dockspaceId = 0x3BC79352;
            ImGui.DockSpace(dockspaceId, new Vector2(0.0f, 0.0f), ImGuiDockNodeFlags.None);

            menuBar.Render();
            panels.Draw(editorViewport.HoveredEntity, editorViewport.Camera, deltaTime);

            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(0, 0));
            editorViewport.LayoutAndRender(deltaTime);
            ImGui.PopStyleVar();

            viewport.SceneToolbar.Render();
            ImGui.End();
        }

        bottomPanel.Draw();

        editorSettingsUI.Render();
        projectSettingsUI.Render();
        newProjectPopup.Render();
        sceneSettingsPopup.Render();
        unsavedSceneGuard.Render();
        publishSettingsUI.Render();
        commandPalette.Render();
        assetBrowserDialog.Render();
        animationAssets.DrawDialogs();

        // Pump before overlay so Open/warmup/progress are current for this frame's bar.
        sceneLoadService.Pump();

        if (sceneLoadService.IsLoading && !recentProjectsPanel.IsLoading)
            LoadingOverlayDrawer.DrawFullscreen(
                sceneLoadService.LoadingStatusText,
                ref _sceneLoadingSpinnerRotation,
                sceneLoadService.LoadProgress);

        sceneLoadService.Render();
    }

    private void TickAutosave(TimeSpan deltaTime)
    {
        var intervalSeconds = editorPreferences.AutosaveIntervalSeconds;
        if (intervalSeconds <= 0
            || sceneLoadService.IsLoading
            || sceneContext.State != SceneState.Edit
            || sceneContext.ActiveScene is null
            || string.IsNullOrEmpty(sceneManager.GetCurrentScenePath()))
            return;

        _timeSinceAutosave += deltaTime;
        var interval = TimeSpan.FromSeconds(intervalSeconds < MinAutosaveIntervalSeconds
            ? MinAutosaveIntervalSeconds
            : intervalSeconds);
        if (_timeSinceAutosave < interval)
            return;

        _timeSinceAutosave = TimeSpan.Zero;
        try
        {
            sceneManager.Save(compileScripts: false);
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "Scene autosave failed");
        }
    }
}
