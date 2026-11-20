using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Engine.Renderer.Models.RuntimeMesh;

internal readonly record struct RuntimeMeshStamp(
    ulong SourceSize,
    byte[] SourceSha256,
    uint ImporterVersion,
    uint PostProcessFlags)
{
    public static RuntimeMeshStamp FromFile(string sourcePath)
    {
        var bytes = File.ReadAllBytes(sourcePath);
        if (!Path.GetExtension(sourcePath).Equals(".gltf",StringComparison.OrdinalIgnoreCase))return FromBytes(bytes);
        using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        hash.AppendData(bytes);
        using var json=JsonDocument.Parse(bytes);
        if(json.RootElement.TryGetProperty("buffers",out var buffers))
            foreach(var buffer in buffers.EnumerateArray())
            {
                if(!buffer.TryGetProperty("uri",out var value))continue;
                var uri=value.GetString() ?? throw new ArgumentException("glTF buffer URI is empty.");
                if(uri.StartsWith("data:",StringComparison.OrdinalIgnoreCase))continue;
                if(Uri.TryCreate(uri,UriKind.Absolute,out _))throw new ArgumentException("glTF buffers must use local relative URIs.");
                var path=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(sourcePath)!,Uri.UnescapeDataString(uri)));
                var dependency=File.ReadAllBytes(path);
                hash.AppendData(Encoding.UTF8.GetBytes(uri));
                hash.AppendData(BitConverter.GetBytes((long)dependency.Length)); hash.AppendData(dependency);
            }
        return new((ulong)bytes.Length,hash.GetHashAndReset(),RuntimeMeshFormat.ImporterVersion,RuntimeMeshFormat.AssimpPostProcessFlags);
    }

    private static RuntimeMeshStamp FromBytes(ReadOnlySpan<byte> sourceBytes) =>
        new(
            (ulong)sourceBytes.Length,
            SHA256.HashData(sourceBytes),
            RuntimeMeshFormat.ImporterVersion,
            RuntimeMeshFormat.AssimpPostProcessFlags);
}
