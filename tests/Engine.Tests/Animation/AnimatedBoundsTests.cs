using System.Numerics;
using Engine.Animation.Assets;
using Engine.Animation.Runtime;
using Engine.Renderer;
using Engine.Renderer.Models;
using Engine.Renderer.Models.RuntimeMesh;
using Shouldly;

namespace Engine.Tests.Animation;

public class AnimatedBoundsTests
{
    [Fact]
    public void CookedModelPreservesJointBounds()
    {
        using var importer = new AssimpModelImporter();
        var source = importer.ImportSource(Path.Combine(AppContext.BaseDirectory, "TestAssets", "Animation", "two-bones.glb"))!;
        source.AnimationData = AnimatedBounds.Prepare(source, source.AnimationData!);
        var bytes = RuntimeMeshWriter.Serialize(source, new(1, new byte[32], RuntimeMeshFormat.ImporterVersion, RuntimeMeshFormat.AssimpPostProcessFlags));
        RuntimeMeshReader.TryRead(bytes, out var decoded).ShouldBeTrue();
        decoded!.AnimationData!.Skins[0].JointBounds.Length.ShouldBe(2);
        decoded.AnimationData.Skins[0].JointBounds.ShouldBe(source.AnimationData.Skins[0].JointBounds);
    }

    [Fact]
    public void BoundsContainSkinnedVerticesWithNonuniformScaleAndRigidAccessory()
    {
        using var importer = new AssimpModelImporter();
        var source = importer.ImportSource(Path.Combine(AppContext.BaseDirectory, "TestAssets", "Animation", "two-bones.glb"))!;
        var data = AnimatedBounds.Prepare(source, source.AnimationData!);
        var locals = new LocalPose[data.Nodes.Length];
        var clip = data.Clips.Single();
        AnimationSampler.Sample(data, clip.Id, .5, locals);
        var joint = data.Skins[0].JointNodeIndices[0];
        locals[joint] = locals[joint] with { Scale = new(2, 3, .5f) };
        var pose = new AnimationPose(data); pose.Update(locals);
        var bounds = AnimatedBounds.Compute(data, pose);
        foreach (var instance in data.MeshInstances)
        {
            var mesh = source.Submeshes[instance.MeshIndex];
            for (var v = 0; v < mesh.Vertices.Count; ++v)
            {
                var p = mesh.Vertices[v].Position;
                Vector3 transformed;
                if (instance.SkinIndex is int skin && mesh.SkinInfluences is { } influences)
                {
                    var i = influences[v]; var palette = pose.GetPalette(skin).Span;
                    transformed = Vector3.Transform(p, palette[(int)i.Joint0]) * i.Weights.X
                        + Vector3.Transform(p, palette[(int)i.Joint1]) * i.Weights.Y
                        + Vector3.Transform(p, palette[(int)i.Joint2]) * i.Weights.Z
                        + Vector3.Transform(p, palette[(int)i.Joint3]) * i.Weights.W;
                }
                else transformed = Vector3.Transform(p, pose.Globals.Span[instance.NodeIndex]);
                Aabb.ContainsPoint(transformed, bounds).ShouldBeTrue();
            }
        }
    }
}
