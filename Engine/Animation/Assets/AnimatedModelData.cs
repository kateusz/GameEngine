using System.Collections.Immutable;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace Engine.Animation.Assets;

public sealed record AnimationNode(string Name, int ParentIndex, Matrix4x4 BindTransform);
public sealed record ModelMeshInstance(int MeshIndex, int NodeIndex, int? SkinIndex = null);

public sealed class AnimatedModelData
{
    public ImmutableArray<AnimationNode> Nodes { get; }
    public ImmutableArray<ModelMeshInstance> MeshInstances { get; }
    public ImmutableArray<SkinBinding> Skins { get; }
    public ImmutableArray<AnimationClip> Clips { get; }
    public ImmutableArray<AnimationBounds> MeshBounds { get; }
    public string Fingerprint { get; }

    public AnimatedModelData(IEnumerable<AnimationNode> nodes, IEnumerable<ModelMeshInstance> meshInstances,
        IEnumerable<SkinBinding> skins, IEnumerable<AnimationClip> clips, IEnumerable<AnimationBounds>? meshBounds = null)
    {
        Nodes = nodes.ToImmutableArray(); MeshInstances = meshInstances.ToImmutableArray();
        Skins = skins.ToImmutableArray(); Clips = clips.ToImmutableArray();
        MeshBounds = (meshBounds ?? []).ToImmutableArray();
        if (Nodes.Length is 0 or > 8192) throw new ArgumentException("Model must have 1–8192 nodes.");
        for (var i = 0; i < Nodes.Length; ++i)
        {
            if (Nodes[i].ParentIndex < -1 || Nodes[i].ParentIndex >= i || !AnimationMatrix.IsFinite(Nodes[i].BindTransform))
                throw new ArgumentException("Nodes must be finite and ordered parent before child.");
            Runtime.AnimationSampler.FromMatrix(Nodes[i].BindTransform);
        }
        if (Skins.Any(s => s.MeshIndex < 0 || !ValidNode(s.NodeIndex) || s.JointNodeIndices.Any(n => !ValidNode(n)))
            || MeshInstances.Any(m => m.MeshIndex < 0 || !ValidNode(m.NodeIndex) || m.SkinIndex is int s && (s < 0 || s >= Skins.Length))
            || Clips.Any(c => c.Channels.Any(ch => !ValidNode(ch.NodeIndex)))
            || Clips.Select(c => c.Id).Distinct(StringComparer.Ordinal).Count() != Clips.Length)
            throw new ArgumentException("Invalid skeleton, mesh binding or clip reference.");
        using var bytes = new MemoryStream();
        using (var writer = new BinaryWriter(bytes, Encoding.UTF8, leaveOpen: true))
        {
            foreach (var n in Nodes) { writer.Write(n.Name); writer.Write(n.ParentIndex); WriteMatrix(writer, n.BindTransform); }
            foreach (var s in Skins)
            {
                writer.Write(s.MeshIndex); writer.Write(s.NodeIndex);
                foreach (var j in s.JointNodeIndices) writer.Write(j);
                foreach (var m in s.InverseBinds) WriteMatrix(writer, m);
            }
            foreach (var c in Clips) { writer.Write(c.Id); writer.Write(ClipIdentity.Create(c.Name, false, c.Channels)); }
        }
        Fingerprint = Convert.ToHexString(SHA256.HashData(bytes.ToArray()));
    }

    private bool ValidNode(int index) => index >= 0 && index < Nodes.Length;

    internal static void WriteMatrix(BinaryWriter w, Matrix4x4 m)
    {
        w.Write(m.M11); w.Write(m.M12); w.Write(m.M13); w.Write(m.M14);
        w.Write(m.M21); w.Write(m.M22); w.Write(m.M23); w.Write(m.M24);
        w.Write(m.M31); w.Write(m.M32); w.Write(m.M33); w.Write(m.M34);
        w.Write(m.M41); w.Write(m.M42); w.Write(m.M43); w.Write(m.M44);
    }
}
