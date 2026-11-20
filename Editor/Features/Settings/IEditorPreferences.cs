using System.Numerics;

namespace Editor.Features.Settings;

/// <summary>
/// Interface for managing editor preferences including recent projects list and editor settings.
/// Persists data to disk.
/// </summary>
public interface IEditorPreferences : IDisposable
{
    /// <summary>
    /// Gets or sets the list of recent projects.
    /// </summary>
    List<RecentProject> RecentProjects { get; init; }

    /// <summary>
    /// Gets or sets whether to show collider bounds in the viewport.
    /// </summary>
    bool ShowColliderBounds { get; set; }

    /// <summary>
    /// Gets or sets whether to show FPS counter.
    /// </summary>
    bool ShowFPS { get; set; }

    /// <summary>Synchronizes editor presentation with the display refresh rate.</summary>
    bool VSync { get; set; }

    /// <summary>
    /// Gets or sets whether the viewport runs FXAA.
    /// </summary>
    bool Fxaa { get; set; }

    /// <summary>
    /// Gets or sets whether the viewport runs bloom.
    /// </summary>
    bool Bloom { get; set; }

    /// <summary>
    /// Gets or sets the scene MSAA sample count; 0 disables multisampling.
    /// </summary>
    int MsaaSamples { get; set; }

    int SunShadowResolution { get; set; }
    int PointShadowResolution { get; set; }
    float ShadowDistance { get; set; }
    int ShadowPcf { get; set; }
    bool PointShadowPcf { get; set; }
    int ShadowCascades { get; set; }

    /// <summary>
    /// Scene autosave interval in seconds. 0 disables autosave.
    /// </summary>
    int AutosaveIntervalSeconds { get; set; }

    /// <summary>
    /// When enabled, selecting an entity in the viewport reveals and scrolls to it in Scene Hierarchy.
    /// </summary>
    bool FollowViewportSelectionInHierarchy { get; set; }

    /// <summary>
    /// Adds a project to the recent projects list, moving it to the front if already present.
    /// Automatically saves preferences after update.
    /// </summary>
    /// <param name="path">Absolute path to the project directory.</param>
    /// <param name="name">Display name of the project.</param>
    void AddRecentProject(string path, string name);

    /// <summary>
    /// Removes a project from the recent projects list (e.g., if deleted or invalid).
    /// Automatically saves preferences after update.
    /// </summary>
    /// <param name="path">Absolute path to the project directory.</param>
    void RemoveRecentProject(string path);

    /// <summary>
    /// Gets a recent projects list.
    /// </summary>
    /// <returns>A read-only copy of the recent projects list.</returns>
    IReadOnlyList<RecentProject> GetRecentProjects();

    /// <summary>
    /// Clears all recent projects from the list.
    /// Automatically saves preferences after update.
    /// </summary>
    void ClearRecentProjects();

    /// <summary>
    /// Saves preferences to disk in JSON format asynchronously.
    /// Debounces rapid save calls to avoid excessive I/O.
    /// </summary>
    void Save();
}
