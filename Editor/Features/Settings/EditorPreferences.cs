using System.Numerics;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Engine.Scene.Serializer;
using Serilog;

namespace Editor.Features.Settings;

/// <summary>
/// Manages editor preferences including recent projects list and editor settings.
/// </summary>
public class EditorPreferences : IEditorPreferences
{
    private static readonly ILogger Logger = Log.ForContext<EditorPreferences>();
    public List<RecentProject> RecentProjects { get; init; } = [];
    public const int MaxRecentProjects = 10;

    // Editor Settings
    [JsonConverter(typeof(Vector4Converter))]
    public Vector4 BackgroundColor { get; set; } = new(0.91f, 0.91f, 0.91f, 1.0f);

    // Debug Settings
    public bool ShowColliderBounds { get; set; }
    public bool ShowFPS { get; set; } = true;
    public bool VSync { get; set; } = true;
    public bool Fxaa { get; set; } = true;
    public bool Bloom { get; set; } = true;

    /// <summary>Scene MSAA sample count; 0 or 1 disables multisampling.</summary>
    public int MsaaSamples { get; set; }
    public int SunShadowResolution { get; set; } = 1024;
    public int PointShadowResolution { get; set; } = 512;
    public float ShadowDistance { get; set; } = 50f;
    public int ShadowPcf { get; set; } = 1;
    public bool PointShadowPcf { get; set; }
    public int ShadowCascades { get; set; } = 1;

    // Autosave: 0 = off
    public int AutosaveIntervalSeconds { get; set; } = 0;

    public bool FollowViewportSelectionInHierarchy { get; set; } = true;

    private static readonly string PreferencesPath =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "GameEngine",
            "editor-preferences.json"
        );

    private static readonly StringComparison PathComparison =
        RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

    private readonly Lock _lock = new();
    private readonly SemaphoreSlim _saveSemaphore = new(1, 1);
    private CancellationTokenSource? _pendingSaveCts;

    public void AddRecentProject(string path, string name)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path cannot be null or whitespace", nameof(path));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or whitespace", nameof(name));

        lock (_lock)
        {
            // Normalize path to prevent duplicates
            path = Path.GetFullPath(path);

            // Remove existing entry if present
            var existing = RecentProjects.FirstOrDefault(p =>
                string.Equals(p.Path, path, PathComparison));
            if (existing != null)
                RecentProjects.Remove(existing);

            // Add to front of list
            RecentProjects.Insert(0, new RecentProject
            {
                Path = path,
                Name = name,
                LastOpened = DateTime.UtcNow
            });

            // Trim to max size
            if (RecentProjects.Count > MaxRecentProjects)
                RecentProjects.RemoveRange(MaxRecentProjects,
                                          RecentProjects.Count - MaxRecentProjects);
        }

        Save();
    }

    public void RemoveRecentProject(string path)
    {
        lock (_lock)
        {
            path = Path.GetFullPath(path);
            RecentProjects.RemoveAll(p =>
                string.Equals(p.Path, path, PathComparison));
        }
        Save();
    }

    public IReadOnlyList<RecentProject> GetRecentProjects()
    {
        lock (_lock)
        {
            return RecentProjects.ToList();
        }
    }

    public void ClearRecentProjects()
    {
        lock (_lock)
        {
            RecentProjects.Clear();
        }
        Save();
    }

    public void Save()
    {
        // Cancel any pending save and schedule a new one
        _pendingSaveCts?.Cancel();
        _pendingSaveCts?.Dispose();
        _pendingSaveCts = new CancellationTokenSource();
        _ = SaveAsync(_pendingSaveCts.Token);
    }

    private async Task SaveAsync(CancellationToken ct)
    {
        try
        {
            // Debounce rapid saves
            await Task.Delay(100, ct).ConfigureAwait(false);
            if (ct.IsCancellationRequested) return;

            await _saveSemaphore.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                string json;
                lock (_lock)
                {
                    var options = new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Converters = { new Vector4Converter() }
                    };
                    json = JsonSerializer.Serialize(this, options);
                }

                var directory = Path.GetDirectoryName(PreferencesPath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory!);

                await File.WriteAllTextAsync(PreferencesPath, json, ct).ConfigureAwait(false);
                Logger.Debug("Editor preferences saved to {Path}", PreferencesPath);
            }
            finally
            {
                _saveSemaphore.Release();
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when debouncing, no action needed
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "Failed to save editor preferences to {Path}", PreferencesPath);
        }
    }

    /// <summary>
    /// Loads preferences from disk, or returns a new instance if file doesn't exist or fails to load.
    /// </summary>
    public static EditorPreferences Load()
    {
        try
        {
            if (File.Exists(PreferencesPath))
            {
                var json = File.ReadAllText(PreferencesPath);
                var options = new JsonSerializerOptions
                {
                    Converters = { new Vector4Converter() }
                };
                var prefs = JsonSerializer.Deserialize<EditorPreferences>(json, options);

                if (prefs == null)
                {
                    Logger.Warning("Failed to deserialize preferences, using defaults");
                    return new EditorPreferences();
                }

                Logger.Information("Editor preferences loaded from {Path}", PreferencesPath);
                return prefs;
            }

            Logger.Information("No preferences file found, using defaults");
        }
        catch (JsonException ex)
        {
            Logger.Error(ex, "Corrupted preferences file, resetting to defaults");
            // Optionally backup corrupted file
            try
            {
                File.Move(PreferencesPath, PreferencesPath + ".corrupted");
                Logger.Information("Corrupted preferences backed up to {Path}", PreferencesPath + ".corrupted");
            }
            catch
            {
                // Ignore backup failure
            }
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "Failed to load editor preferences from {Path}", PreferencesPath);
        }

        return new EditorPreferences();
    }

    /// <summary>
    /// Disposes resources used by EditorPreferences.
    /// </summary>
    public void Dispose()
    {
        _pendingSaveCts?.Cancel();
        _pendingSaveCts?.Dispose();
        _saveSemaphore?.Dispose();
        GC.SuppressFinalize(this);
    }
}
