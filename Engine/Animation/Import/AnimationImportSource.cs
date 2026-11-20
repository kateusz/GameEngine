using System.Buffers.Binary;
using System.Text;
using System.Text.Json.Nodes;

namespace Engine.Animation.Import;

/// <summary>Separates glTF mesh/skin uses before Assimp's per-mesh bone extraction.</summary>
internal sealed class AnimationImportSource : IDisposable
{
    public string Path { get; }
    private readonly bool _temporary;
    private AnimationImportSource(string path,bool temporary=false) { Path=path; _temporary=temporary; }
    public static AnimationImportSource Prepare(string path)
    {
        var binary=System.IO.Path.GetExtension(path).Equals(".glb",StringComparison.OrdinalIgnoreCase);
        if(!binary && !System.IO.Path.GetExtension(path).Equals(".gltf",StringComparison.OrdinalIgnoreCase))return new(path);
        var bytes=File.ReadAllBytes(path);
        var oldLength=binary ? checked((int)BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(12))) : bytes.Length;
        var json=JsonNode.Parse(binary ? bytes.AsSpan(20,oldLength) : bytes.AsSpan())!;
        if(json["nodes"] is not JsonArray nodes || json["meshes"] is not JsonArray meshes)return new(path);
        var uses=new Dictionary<(int Mesh,int Skin),int>(); var first=new HashSet<int>(); var changed=false;
        foreach(var node in nodes)
        {
            if(node?["mesh"] is not { } meshValue)continue;
            var mesh=meshValue.GetValue<int>(); var skin=node["skin"]?.GetValue<int>() ?? -1;
            var key=(mesh,skin);
            if(!uses.TryGetValue(key,out var index))
            {
                index=mesh;
                if(!first.Add(mesh)) { index=meshes.Count; meshes.Add(meshes[mesh]!.DeepClone()); changed=true; }
                uses[key]=index;
            }
            node["mesh"]=index;
        }
        if(!changed)return new(path);
        var payload=Encoding.UTF8.GetBytes(json.ToJsonString());
        if(binary)
        {
            var padded=(payload.Length+3)&~3; var result=new byte[checked(20+padded+bytes.Length-20-oldLength)];
            bytes.AsSpan(0,20).CopyTo(result); BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(8),(uint)result.Length);
            BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(12),(uint)padded);
            result.AsSpan(20,padded).Fill(0x20); payload.CopyTo(result,20);
            bytes.AsSpan(20+oldLength).CopyTo(result.AsSpan(20+padded)); payload=result;
        }
        // Same directory preserves the native importer's resolution of external buffer/image URIs.
        var temporary=System.IO.Path.Combine(System.IO.Path.GetDirectoryName(path)!,".animation-import-"+Guid.NewGuid().ToString("N")+System.IO.Path.GetExtension(path));
        try { using var stream=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write); stream.Write(payload); }
        catch { if(File.Exists(temporary))File.Delete(temporary); throw; }
        return new(temporary,true);
    }
    public void Dispose() { if(_temporary)File.Delete(Path); }
}
