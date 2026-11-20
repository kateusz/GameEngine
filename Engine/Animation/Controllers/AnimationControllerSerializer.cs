using System.Text.Json;
using System.Text.Json.Serialization;

namespace Engine.Animation.Controllers;

public static class AnimationControllerSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true, IncludeFields = true, Converters = { new JsonStringEnumConverter() }
    };

    public static AnimationControllerDefinition Clone(AnimationControllerDefinition definition) =>
        JsonSerializer.Deserialize<AnimationControllerDefinition>(JsonSerializer.SerializeToUtf8Bytes(definition, Options), Options)!;

    public static bool TryLoad(string path, out AnimationControllerDefinition? definition, out string? error)
    {
        definition = null; error = null;
        try
        {
            if (new FileInfo(path).Length > 16 * 1024 * 1024) throw new JsonException("Animation controller exceeds 16 MiB.");
            var parsed = JsonSerializer.Deserialize<AnimationControllerDefinition>(File.ReadAllText(path), Options);
            if (parsed is null) { error = "Empty animation controller."; return false; }
            var errors = AnimationControllerValidator.Validate(parsed);
            if (errors.Count != 0) { error = string.Join("\n", errors); return false; }
            definition = parsed with { ModelPath = parsed.ModelPath.Replace('\\', '/') };
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or ArgumentException or NotSupportedException)
        {
            error = e.Message; return false;
        }
    }

    public static bool TrySave(string path, AnimationControllerDefinition definition, out string? error)
    {
        error = null; string? temporary = null;
        try
        {
            var errors = AnimationControllerValidator.Validate(definition);
            if (errors.Count != 0) { error = string.Join("\n", errors); return false; }
            var fullPath = Path.GetFullPath(path); var folder = Path.GetDirectoryName(fullPath)!;
            Directory.CreateDirectory(folder);
            var json = JsonSerializer.Serialize(definition with { ModelPath = definition.ModelPath.Replace('\\', '/') }, Options);
            temporary = Path.Combine(folder, Path.GetFileName(fullPath) + "." + Guid.NewGuid().ToString("N") + ".tmp");
            File.WriteAllText(temporary, json);
            File.Move(temporary, fullPath, overwrite: true); temporary = null;
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or ArgumentException or NotSupportedException)
        {
            error = e.Message; return false;
        }
        finally { if (temporary is not null) { try { File.Delete(temporary); } catch (IOException) { } catch (UnauthorizedAccessException) { } } }
    }
}
