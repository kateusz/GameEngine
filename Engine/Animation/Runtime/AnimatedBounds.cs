using System.Numerics;
using Engine.Animation.Assets;
using Engine.Renderer;
using Engine.Renderer.Models.RuntimeMesh;

namespace Engine.Animation.Runtime;

internal static class AnimatedBounds
{
    public static AnimatedModelData Prepare(SourceModel source, AnimatedModelData data)
    {
        var skins = new List<SkinBinding>();
        foreach (var skin in data.Skins)
        {
            var mesh = source.Submeshes[skin.MeshIndex];
            var bounds = new AnimationBounds?[skin.JointNodeIndices.Length];
            AnimationBounds? rigid = null;
            if (mesh.SkinInfluences is not { } influences || influences.Length != mesh.Vertices.Count)
                throw new ArgumentException("Skin influences do not match mesh vertices.");
            for (var v = 0; v < influences.Length; ++v)
            {
                var p = mesh.Vertices[v].Position; var i = influences[v];
                if (i.Weights == Vector4.Zero) rigid = Add(rigid, p);
                else
                {
                    Include(i.Joint0, i.Weights.X); Include(i.Joint1, i.Weights.Y); Include(i.Joint2, i.Weights.Z); Include(i.Joint3, i.Weights.W);
                }
                void Include(uint joint, float weight)
                {
                    if (weight <= 0) return;
                    if (joint >= bounds.Length) throw new ArgumentException("Skin influence references an invalid joint.");
                    bounds[joint] = Add(bounds[joint], Vector3.Transform(p, skin.InverseBinds[(int)joint]));
                }
            }
            skins.Add(new(skin.MeshIndex, skin.NodeIndex, skin.JointNodeIndices, skin.InverseBinds, bounds, rigid));
        }
        return new(data.Nodes, data.MeshInstances, skins, data.Clips,
            source.Submeshes.Select(m => new AnimationBounds(m.BoundsMin, m.BoundsMax)));
    }

    public static Aabb Compute(AnimatedModelData data, AnimationPose pose)
    {
        AnimationBounds? result = null;
        foreach (var mesh in data.MeshInstances)
        {
            if (mesh.SkinIndex is int index)
            {
                var skin = data.Skins[index];
                for (var j = 0; j < skin.JointBounds.Length; ++j)
                    if (skin.JointBounds[j] is { } box) Include(box, pose.Globals.Span[skin.JointNodeIndices[j]]);
                if (skin.RigidBounds is { } rigid) Include(rigid, pose.Globals.Span[mesh.NodeIndex]);
            }
            else if (mesh.MeshIndex < data.MeshBounds.Length) Include(data.MeshBounds[mesh.MeshIndex], pose.Globals.Span[mesh.NodeIndex]);
        }
        return result is { } value ? new(value.Min, value.Max) : Aabb.UnitCube;

        void Include(AnimationBounds box, Matrix4x4 matrix)
        {
            Span<Vector3> corners = stackalloc Vector3[8];
            Aabb.TransformCorners(matrix, new(box.Min, box.Max), corners);
            foreach (var corner in corners) result = Add(result, corner);
        }
    }

    private static AnimationBounds Add(AnimationBounds? box, Vector3 point) => box is { } b
        ? new(Vector3.Min(b.Min, point), Vector3.Max(b.Max, point)) : new(point, point);
}
