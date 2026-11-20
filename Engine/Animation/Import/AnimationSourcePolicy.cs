using System.Buffers.Binary;
using System.Text.Json;

namespace Engine.Animation.Import;

internal static class AnimationSourcePolicy
{
    public static IReadOnlyList<string> Validate(string path)
    {
        var extension = Path.GetExtension(path);
        if (!extension.Equals(".gltf", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".glb", StringComparison.OrdinalIgnoreCase)) return [];
        try
        {
            var bytes = File.ReadAllBytes(path);
            ReadOnlyMemory<byte> json = bytes;
            if (extension.Equals(".glb", StringComparison.OrdinalIgnoreCase))
            {
                if (bytes.Length < 20 || BinaryPrimitives.ReadUInt32LittleEndian(bytes) != 0x46546C67
                    || BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(16)) != 0x4E4F534A)
                    return ["Invalid GLB JSON chunk."];
                var count = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(12));
                if (count > bytes.Length - 20) return ["Truncated GLB JSON chunk."];
                json = bytes.AsMemory(20, (int)count);
            }
            using var document = JsonDocument.Parse(json);
            var errors = new List<string>();
            if (!document.RootElement.TryGetProperty("animations", out var animations)) return errors;
            var animationIndex = 0;
            foreach (var animation in animations.EnumerateArray())
            {
                var samplerIndex = 0;
                foreach (var sampler in animation.GetProperty("samplers").EnumerateArray())
                {
                    var interpolation = sampler.TryGetProperty("interpolation", out var mode) ? mode.GetString() : "LINEAR";
                    if (interpolation != "LINEAR") errors.Add($"Animation {animationIndex} sampler {samplerIndex}: {interpolation} interpolation is unsupported; bake/export LINEAR TRS keys.");
                    samplerIndex++;
                }
                animationIndex++;
            }
            return errors;
        }
        catch (Exception e) when (e is IOException or JsonException or InvalidOperationException or KeyNotFoundException or UnauthorizedAccessException)
        {
            return [$"Cannot inspect animation source: {e.Message}"];
        }
    }
}
