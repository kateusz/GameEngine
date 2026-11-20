using System.Numerics;
using Engine.Animation.Assets;
using Engine.Renderer.Models.RuntimeMesh;
using Serilog;
using NativeScene = Silk.NET.Assimp.Scene;
using NativeNode = Silk.NET.Assimp.Node;

namespace Engine.Animation.Import;

internal static class AssimpAnimationExtractor
{
    private static readonly ILogger Logger = Log.ForContext(typeof(AssimpAnimationExtractor));

    public static unsafe AnimatedModelData? Extract(NativeScene* scene, IReadOnlyDictionary<uint, int> meshMap,
        IReadOnlyList<SourceSubmesh> submeshes)
    {
        var hasSkin = meshMap.Keys.Any(index => scene->MMeshes[index]->MNumBones > 0);
        if (!hasSkin && scene->MNumAnimations == 0) return null;
        var nodes = new List<AnimationNode>();
        var meshes = new List<ModelMeshInstance>();
        var addresses = new Dictionary<nint, int>();
        var names = new Dictionary<string, List<int>>(StringComparer.Ordinal);
        Walk(scene->MRootNode, -1);
        var skins = new List<SkinBinding>();
        var meshSkins = new Dictionary<int, int>();
        foreach (var pair in meshMap)
        {
            var nativeMesh = scene->MMeshes[pair.Key];
            if (nativeMesh->MNumBones == 0) continue;
            if (nativeMesh->MNumBones > SkinBinding.MaxJoints) throw new ArgumentException("Skin exceeds 256 joints.");
            var meshNode = meshes.First(m => m.MeshIndex == pair.Value).NodeIndex;
            var jointNodes = new List<int>();
            var inverseBinds = new List<Matrix4x4>();
            var influences = Enumerable.Range(0, (int)nativeMesh->MNumVertices).Select(_ => new List<VertexInfluence>()).ToArray();
            for (uint j = 0; j < nativeMesh->MNumBones; ++j)
            {
                var bone = nativeMesh->MBones[j];
                var nodeIndex = bone->MNode != null && addresses.TryGetValue((nint)bone->MNode, out var exact)
                    ? exact : ResolveNode(bone->MName.AsString);
                jointNodes.Add(nodeIndex);
                inverseBinds.Add(ToAnimationMatrix(bone->MOffsetMatrix));
                for (uint w = 0; w < bone->MNumWeights; ++w)
                {
                    var value = bone->MWeights[w];
                    if (value.MVertexId >= influences.Length) throw new ArgumentException("Bone weight has an invalid vertex index.");
                    if (!float.IsFinite(value.MWeight) || value.MWeight<0)
                        throw new ArgumentException($"Mesh '{nativeMesh->MName.AsString}', bone '{bone->MName.AsString}': weight must be finite and nonnegative.");
                    influences[value.MVertexId].Add(new(j, value.MWeight));
                }
            }
            if (influences.Any(v => v.Select(i => i.JointIndex).Distinct().Count() > 4))
                Logger.Warning("Reduced vertex influences to four for mesh {Mesh}", nativeMesh->MName.AsString);
            submeshes[pair.Value].SkinInfluences = influences.Select(v => JointInfluence.Reduce(v.ToArray())).ToArray();
            meshSkins[pair.Value] = skins.Count;
            skins.Add(new(pair.Value, meshNode, jointNodes, inverseBinds));
        }
        for (var i = 0; i < meshes.Count; ++i)
            if (meshSkins.TryGetValue(meshes[i].MeshIndex, out var skinIndex)) meshes[i] = meshes[i] with { SkinIndex = skinIndex };
        var clipNames = new string[scene->MNumAnimations];
        for (uint a = 0; a < scene->MNumAnimations; ++a) clipNames[a] = scene->MAnimations[a]->MName.AsString;
        var clips = new List<AnimationClip>();
        for (uint a = 0; a < scene->MNumAnimations; ++a)
        {
            var animation = scene->MAnimations[a];
            if (animation->MNumMeshChannels != 0 || animation->MNumMorphMeshChannels != 0)
                throw new ArgumentException("Mesh and morph animation channels are unsupported.");
            var ticks = animation->MTicksPerSecond;
            if (!double.IsFinite(ticks) || ticks <= 0)
            {
                ticks = 25;
                Logger.Warning("Animation {Clip} has no time unit; interpreting as 25 ticks/second", clipNames[a]);
            }
            var channels = new List<AnimationChannel>();
            var duration = animation->MDuration / ticks;
            for (uint c = 0; c < animation->MNumChannels; ++c)
            {
                var channel = animation->MChannels[c];
                var positions = ReadVectors(channel->MPositionKeys, channel->MNumPositionKeys, ticks);
                var scales = ReadVectors(channel->MScalingKeys, channel->MNumScalingKeys, ticks);
                var rotations = new RotationKey[channel->MNumRotationKeys];
                for (uint r = 0; r < channel->MNumRotationKeys; ++r)
                {
                    var key = channel->MRotationKeys[r];
                    var q = key.MValue;
                    rotations[r] = new(key.MTime / ticks, new Quaternion(q.X, q.Y, q.Z, q.W));
                }
                channels.Add(new(ResolveNode(channel->MNodeName.AsString), positions, rotations, scales));
                foreach (var t in positions.Select(k => k.Time).Concat(scales.Select(k => k.Time)).Concat(rotations.Select(k => k.Time)))
                    duration = System.Math.Max(duration, t);
            }
            var name = clipNames[a];
            var id = ClipIdentity.Create(name, clipNames.Count(n => n == name) == 1, channels);
            if (!clips.Any(c => c.Id == id)) clips.Add(new(id, name, duration, channels));
        }
        return new(nodes, meshes, skins, clips);

        int ResolveNode(string name)
        {
            if (!names.TryGetValue(name, out var candidates) || candidates.Count != 1)
                throw new ArgumentException($"Animation node '{name}' is missing or ambiguous.");
            return candidates[0];
        }

        void Walk(NativeNode* node, int parent)
        {
            if (nodes.Count >= 8192) throw new ArgumentException("Animation hierarchy exceeds 8192 nodes.");
            var index = nodes.Count;
            var name = node->MName.AsString;
            addresses[(nint)node] = index;
            if (!names.TryGetValue(name, out var list)) names[name] = list = [];
            list.Add(index);
            nodes.Add(new(name, parent, ToAnimationMatrix(node->MTransformation)));
            for (uint m = 0; m < node->MNumMeshes; ++m)
                if (meshMap.TryGetValue(node->MMeshes[m], out var compact)) meshes.Add(new(compact, index));
            for (uint c = 0; c < node->MNumChildren; ++c) Walk(node->MChildren[c], index);
        }
    }

    // Native aiMatrix4x4 is column-vector convention. Do not guess from translation:
    // a pure rotation must be transposed too. System.Numerics uses row vectors.
    internal static Matrix4x4 ToAnimationMatrix(Matrix4x4 value) => Matrix4x4.Transpose(value);

    private static unsafe VectorKey[] ReadVectors(Silk.NET.Assimp.VectorKey* keys, uint count, double ticks)
    {
        var result = new VectorKey[count];
        for (uint i = 0; i < count; ++i) result[i] = new(keys[i].MTime / ticks, keys[i].MValue);
        return result;
    }
}
