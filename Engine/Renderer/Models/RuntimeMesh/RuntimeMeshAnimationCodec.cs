using System.Buffers.Binary;
using System.Numerics;
using System.Text;
using Engine.Animation.Assets;
using Engine.Animation.Runtime;

namespace Engine.Renderer.Models.RuntimeMesh;

/// <summary>Bounded, independently versioned CPU animation section of runtime mesh v3.</summary>
internal static class RuntimeMeshAnimationCodec
{
    private const int HeaderSize = 80;
    private const int TableCount = 5;
    private static readonly byte[] Magic = "MULANIM1"u8.ToArray();
    private static readonly UTF8Encoding Utf8 = new(false, true);

    public static byte[] Encode(SourceModel source)
    {
        if (source.AnimationData is not { } data) return [];
        data = AnimatedBounds.Prepare(source, data);
        var tables = new (int Count, byte[] Bytes)[TableCount];
        tables[0] = (data.Nodes.Length, Write(w =>
        {
            foreach (var n in data.Nodes) { String(w, n.Name); w.Write(n.ParentIndex); AnimatedModelData.WriteMatrix(w, n.BindTransform); }
        }));
        tables[1] = (data.MeshInstances.Length, Write(w =>
        {
            foreach (var m in data.MeshInstances) { w.Write(m.MeshIndex); w.Write(m.NodeIndex); w.Write(m.SkinIndex ?? -1); }
        }));
        tables[2] = (data.Skins.Length, Write(w =>
        {
            foreach (var s in data.Skins)
            {
                w.Write(s.MeshIndex); w.Write(s.NodeIndex); w.Write(s.JointNodeIndices.Length);
                for (var j = 0; j < s.JointNodeIndices.Length; ++j)
                {
                    w.Write(s.JointNodeIndices[j]); AnimatedModelData.WriteMatrix(w, s.InverseBinds[j]); Bounds(w, s.JointBounds[j]);
                }
                Bounds(w, s.RigidBounds);
            }
        }));
        tables[3] = (source.Submeshes.Count, Write(w =>
        {
            foreach (var m in source.Submeshes)
            {
                w.Write(m.SkinInfluences?.Length ?? 0);
                foreach (var influence in m.SkinInfluences ?? [])
                {
                    w.Write(influence.Joint0); w.Write(influence.Joint1); w.Write(influence.Joint2); w.Write(influence.Joint3);
                    w.Write(influence.Weights.X); w.Write(influence.Weights.Y); w.Write(influence.Weights.Z); w.Write(influence.Weights.W);
                }
            }
        }));
        tables[4] = (data.Clips.Length, Write(w =>
        {
            foreach (var c in data.Clips)
            {
                String(w, c.Id); String(w, c.Name); w.Write(c.DurationSeconds); w.Write(c.Channels.Length);
                foreach (var channel in c.Channels)
                {
                    w.Write(channel.NodeIndex);
                    Vectors(w, channel.Translations);
                    w.Write(channel.Rotations.Length);
                    foreach (var k in channel.Rotations) { w.Write(k.Time); w.Write(k.Value.X); w.Write(k.Value.Y); w.Write(k.Value.Z); w.Write(k.Value.W); }
                    Vectors(w, channel.Scales);
                }
            }
        }));
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes, Utf8, leaveOpen: true);
        writer.Write(new byte[HeaderSize]);
        for (var t = 0; t < tables.Length; ++t)
        {
            if (tables[t].Count == 0) continue;
            while (bytes.Position % 8 != 0) writer.Write((byte)0);
            var offset = checked((uint)bytes.Position);
            writer.Write(tables[t].Bytes);
            var end = bytes.Position;
            bytes.Position = 16 + t * 12;
            writer.Write(tables[t].Count); writer.Write(offset); writer.Write(tables[t].Bytes.Length);
            bytes.Position = end;
        }
        bytes.Position = 0;
        writer.Write(Magic); writer.Write(2u); writer.Write(2u);
        return bytes.ToArray();
    }

    public static bool TryDecode(ReadOnlySpan<byte> bytes, SourceModel source, out AnimatedModelData? model)
    {
        model = null;
        try
        {
            if (bytes.Length < HeaderSize || !bytes[..8].SequenceEqual(Magic)
                || BinaryPrimitives.ReadUInt32LittleEndian(bytes[8..]) is not (1 or 2)
                || BinaryPrimitives.ReadUInt32LittleEndian(bytes[12..]) != 2) return false;
            var version = BinaryPrimitives.ReadUInt32LittleEndian(bytes[8..]);
            Span<int> counts = stackalloc int[TableCount];
            Span<int> offsets = stackalloc int[TableCount];
            Span<int> lengths = stackalloc int[TableCount];
            var previousEnd = HeaderSize;
            for (var t = 0; t < TableCount; ++t)
            {
                var entry = bytes[(16 + t * 12)..];
                counts[t] = checked((int)BinaryPrimitives.ReadUInt32LittleEndian(entry));
                offsets[t] = checked((int)BinaryPrimitives.ReadUInt32LittleEndian(entry[4..]));
                lengths[t] = checked((int)BinaryPrimitives.ReadUInt32LittleEndian(entry[8..]));
                if (counts[t] == 0)
                {
                    if (offsets[t] != 0 || lengths[t] != 0) return false;
                    continue;
                }
                if (offsets[t] < previousEnd || offsets[t] % 8 != 0 || lengths[t] <= 0
                    || offsets[t] > bytes.Length || lengths[t] > bytes.Length - offsets[t]) return false;
                previousEnd = checked(offsets[t] + lengths[t]);
            }
            if (counts[0] is 0 or > RuntimeMeshFormat.MaxNodeCount || counts[1] > 32768
                || counts[2] > RuntimeMeshFormat.MaxMeshCount || counts[3] != source.Submeshes.Count || counts[4] > 4096
                || previousEnd != bytes.Length) return false;
            var r = new Reader(bytes.Slice(offsets[0], lengths[0]));
            r.Require(counts[0], 72);
            var nodes = new AnimationNode[counts[0]];
            for (var i = 0; i < nodes.Length; ++i) nodes[i] = new(r.String(), r.Int(), r.Matrix());
            r.End();
            r = new(bytes.Slice(offsets[1], lengths[1]));
            r.Require(counts[1], 12);
            var meshes = new ModelMeshInstance[counts[1]];
            for (var i = 0; i < meshes.Length; ++i)
            {
                var mesh = r.Int(); var node = r.Int(); var skin = r.Int();
                if (skin < -1 || mesh < 0 || mesh >= source.Submeshes.Count) return false;
                meshes[i] = new(mesh, node, skin < 0 ? null : skin);
            }
            r.End();
            r = new(bytes.Slice(offsets[2], lengths[2]));
            r.Require(counts[2], 80);
            var skins = new SkinBinding[counts[2]];
            for (var i = 0; i < skins.Length; ++i)
            {
                var mesh = r.Int(); var node = r.Int(); var joints = r.Count(256, 68);
                if (mesh < 0 || mesh >= source.Submeshes.Count) return false;
                var indices = new int[joints]; var binds = new Matrix4x4[joints];
                var boxes = version >= 2 ? new AnimationBounds?[joints] : [];
                for (var j = 0; j < joints; ++j)
                {
                    indices[j] = r.Int(); binds[j] = r.Matrix();
                    if (version >= 2) boxes[j] = r.Bounds();
                }
                skins[i] = new(mesh, node, indices, binds, boxes, version >= 2 ? r.Bounds() : null);
            }
            r.End();
            r = new(bytes.Slice(offsets[3], lengths[3]));
            r.Require(counts[3], 4);
            var influences = new JointInfluence[]?[counts[3]];
            for (var m = 0; m < influences.Length; ++m)
            {
                var vertexCount = r.Count(RuntimeMeshFormat.MaxVertexCount, 32);
                if (vertexCount == 0) continue;
                if (vertexCount != source.Submeshes[m].Vertices.Count) return false;
                var values = new JointInfluence[vertexCount];
                for (var v = 0; v < values.Length; ++v)
                {
                    var j0 = r.UInt(); var j1 = r.UInt(); var j2 = r.UInt(); var j3 = r.UInt();
                    var w = new Vector4(r.Float(), r.Float(), r.Float(), r.Float());
                    var sum = w.X + w.Y + w.Z + w.W;
                    if (!float.IsFinite(sum) || w.X < 0 || w.Y < 0 || w.Z < 0 || w.W < 0 || sum != 0 && MathF.Abs(sum - 1) > 1e-4f) return false;
                    values[v] = new(j0, j1, j2, j3, w);
                }
                influences[m] = values;
            }
            r.End();
            r = new(bytes.Slice(offsets[4], lengths[4]));
            r.Require(counts[4], 20);
            var clips = new AnimationClip[counts[4]];
            for (var i = 0; i < clips.Length; ++i)
            {
                var id = r.String(); var name = r.String(); var duration = r.Double();
                var channelCount = r.Count(RuntimeMeshFormat.MaxNodeCount, 16);
                var channels = new AnimationChannel[channelCount];
                for (var c = 0; c < channels.Length; ++c)
                {
                    var node = r.Int(); var positions = r.Vectors();
                    var rotationCount = r.Count(16_000_000, 24);
                    var rotations = new RotationKey[rotationCount];
                    for (var k = 0; k < rotations.Length; ++k) rotations[k] = new(r.Double(), new(r.Float(), r.Float(), r.Float(), r.Float()));
                    channels[c] = new(node, positions, rotations, r.Vectors());
                }
                clips[i] = new(id, name, duration, channels);
            }
            r.End();
            var decoded = new AnimatedModelData(nodes, meshes, skins, clips, source.Submeshes.Select(m => new AnimationBounds(m.BoundsMin, m.BoundsMax)));
            foreach (var instance in meshes)
                if (instance.SkinIndex is int s)
                {
                    if (skins[s].MeshIndex != instance.MeshIndex || influences[instance.MeshIndex] is not { } values) return false;
                    var count = skins[s].JointNodeIndices.Length;
                    foreach (var value in values)
                        if (value.Weights.X > 0 && value.Joint0 >= count || value.Weights.Y > 0 && value.Joint1 >= count
                            || value.Weights.Z > 0 && value.Joint2 >= count || value.Weights.W > 0 && value.Joint3 >= count) return false;
                }
            for (var m = 0; m < influences.Length; ++m) source.Submeshes[m].SkinInfluences = influences[m];
            model = version >= 2 ? decoded : AnimatedBounds.Prepare(source, decoded);
            return true;
        }
        catch (Exception e) when (e is ArgumentException or FormatException or OverflowException or InvalidOperationException)
        {
            return false;
        }
    }

    private static byte[] Write(Action<BinaryWriter> action)
    {
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes, Utf8, leaveOpen: true);
        action(writer);
        return bytes.ToArray();
    }
    private static void String(BinaryWriter w, string value)
    {
        var bytes = Utf8.GetBytes(value);
        if (bytes.Length > RuntimeMeshFormat.MaxStringBytes) throw new ArgumentException("Animation string exceeds format limit.");
        w.Write(bytes.Length); w.Write(bytes);
    }
    private static void Vectors(BinaryWriter w, IReadOnlyList<VectorKey> keys)
    {
        w.Write(keys.Count);
        foreach (var k in keys) { w.Write(k.Time); w.Write(k.Value.X); w.Write(k.Value.Y); w.Write(k.Value.Z); }
    }
    private static void Bounds(BinaryWriter w, AnimationBounds? value)
    {
        w.Write(value.HasValue ? 1 : 0);
        if (value is not { } b) return;
        w.Write(b.Min.X); w.Write(b.Min.Y); w.Write(b.Min.Z);
        w.Write(b.Max.X); w.Write(b.Max.Y); w.Write(b.Max.Z);
    }

    private ref struct Reader(ReadOnlySpan<byte> bytes)
    {
        private ReadOnlySpan<byte> _remaining = bytes;
        private ReadOnlySpan<byte> Take(int count)
        {
            if (count < 0 || count > _remaining.Length) throw new FormatException("Truncated animation section.");
            var result = _remaining[..count]; _remaining = _remaining[count..]; return result;
        }
        public int Int() => BinaryPrimitives.ReadInt32LittleEndian(Take(4));
        public uint UInt() => BinaryPrimitives.ReadUInt32LittleEndian(Take(4));
        public float Float() => BinaryPrimitives.ReadSingleLittleEndian(Take(4));
        public double Double() => BinaryPrimitives.ReadDoubleLittleEndian(Take(8));
        public void Require(int count, int minimumSize)
        {
            if (count < 0 || count > _remaining.Length / minimumSize) throw new FormatException("Invalid animation count.");
        }
        public int Count(int maximum, int minimumSize)
        {
            var count = Int();
            if (count > maximum) throw new FormatException("Animation count exceeds limit.");
            Require(count, minimumSize); return count;
        }
        public string String() => Utf8.GetString(Take(Count(RuntimeMeshFormat.MaxStringBytes, 1)));
        public Matrix4x4 Matrix() => new(Float(), Float(), Float(), Float(), Float(), Float(), Float(), Float(), Float(), Float(), Float(), Float(), Float(), Float(), Float(), Float());
        public AnimationBounds? Bounds()
        {
            var present = Int();
            if (present == 0) return null;
            if (present != 1) throw new FormatException("Invalid bounds flag.");
            return new(new(Float(), Float(), Float()), new(Float(), Float(), Float()));
        }
        public VectorKey[] Vectors()
        {
            var keys = new VectorKey[Count(16_000_000, 20)];
            for (var i = 0; i < keys.Length; ++i) keys[i] = new(Double(), new(Float(), Float(), Float()));
            return keys;
        }
        public void End() { if (!_remaining.IsEmpty) throw new FormatException("Trailing animation table data."); }
    }
}
