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
            ValidateWeights(document.RootElement,path,bytes,errors);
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
        catch (Exception e) when (e is IOException or JsonException or InvalidOperationException or KeyNotFoundException or UnauthorizedAccessException or ArgumentException or OverflowException or FormatException or IndexOutOfRangeException)
        {
            return [$"Cannot inspect animation source: {e.Message}"];
        }
    }

    // Assimp discards nonpositive/NaN influences before exposing bones. Inspect the raw
    // glTF weights as well so invalid authoring data cannot silently become rigid vertices.
    private static void ValidateWeights(JsonElement root,string path,byte[] source,List<string> errors)
    {
        if(!root.TryGetProperty("meshes",out var meshes))return;
        var loaded=new Dictionary<int,byte[]>();
        var accessors=root.GetProperty("accessors");
        var views=root.GetProperty("bufferViews");
        var buffers=root.GetProperty("buffers");
        byte[] Buffer(int index)
        {
            if(loaded.TryGetValue(index,out var cached))return cached;
            var buffer=buffers[index]; byte[] bytes;
            if(buffer.TryGetProperty("uri",out var uriValue))
            {
                var uri=uriValue.GetString()!;
                if(uri.StartsWith("data:",StringComparison.OrdinalIgnoreCase))
                {
                    var comma=uri.IndexOf(',');
                    if(comma<0 || !uri[..comma].EndsWith(";base64",StringComparison.OrdinalIgnoreCase))throw new ArgumentException("Unsupported buffer data URI.");
                    bytes=Convert.FromBase64String(uri[(comma+1)..]);
                }
                else
                {
                    if(Uri.TryCreate(uri,UriKind.Absolute,out _))throw new ArgumentException("Weight buffers must use local relative URIs.");
                    bytes=File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(path)!,Uri.UnescapeDataString(uri)));
                }
            }
            else
            {
                var start=checked(20+(int)BinaryPrimitives.ReadUInt32LittleEndian(source.AsSpan(12)));
                if(index!=0 || start+8>source.Length || BinaryPrimitives.ReadUInt32LittleEndian(source.AsSpan(start+4))!=0x004e4942)
                    throw new ArgumentException("Missing GLB weight buffer.");
                bytes=source.AsSpan(start+8,checked((int)BinaryPrimitives.ReadUInt32LittleEndian(source.AsSpan(start)))).ToArray();
            }
            loaded[index]=bytes; return bytes;
        }
        static int Offset(JsonElement element) => element.TryGetProperty("byteOffset",out var offset)?offset.GetInt32():0;
        void Scan(JsonElement view,int offset,int count,int stride,string label)
        {
            var bytes=Buffer(view.GetProperty("buffer").GetInt32());
            var start=checked(Offset(view)+offset);
            if(count<0 || stride<16 || offset<0 || start<0 || (long)offset+(long)System.Math.Max(0,count-1)*stride+(count>0?16:0)>view.GetProperty("byteLength").GetInt64()
                || (long)start+(long)System.Math.Max(0,count-1)*stride+(count>0?16:0)>bytes.Length)
                throw new ArgumentException($"{label}: weight accessor is outside its buffer.");
            for(var i=0;i<count;i++)for(var j=0;j<4;j++)
            {
                var value=BinaryPrimitives.ReadSingleLittleEndian(bytes.AsSpan(checked(start+i*stride+j*4)));
                if(!float.IsFinite(value) || value<0) { errors.Add($"{label}: joint weights must be finite and nonnegative."); return; }
            }
        }
        var meshIndex=0;
        foreach(var mesh in meshes.EnumerateArray())
        {
            foreach(var primitive in mesh.GetProperty("primitives").EnumerateArray())
                foreach(var attribute in primitive.GetProperty("attributes").EnumerateObject().Where(a=>a.Name.StartsWith("WEIGHTS_",StringComparison.Ordinal)))
                {
                    var accessor=accessors[attribute.Value.GetInt32()]; var type=accessor.GetProperty("componentType").GetInt32();
                    var label=$"Mesh {meshIndex} {attribute.Name}";
                    if(type is not (5121 or 5123 or 5126))throw new ArgumentException($"{label}: unsupported weight component type.");
                    if(type!=5126)continue;
                    if(accessor.GetProperty("type").GetString()!="VEC4")throw new ArgumentException($"{label}: weights require VEC4.");
                    if(accessor.TryGetProperty("bufferView",out var viewId))
                    {
                        var view=views[viewId.GetInt32()];
                        Scan(view,Offset(accessor),accessor.GetProperty("count").GetInt32(),view.TryGetProperty("byteStride",out var stride)?stride.GetInt32():16,label);
                    }
                    if(accessor.TryGetProperty("sparse",out var sparse))
                    {
                        var values=sparse.GetProperty("values");
                        Scan(views[values.GetProperty("bufferView").GetInt32()],Offset(values),sparse.GetProperty("count").GetInt32(),16,label);
                    }
                }
            meshIndex++;
        }
    }
}
