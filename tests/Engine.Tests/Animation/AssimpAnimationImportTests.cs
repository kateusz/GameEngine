using Engine.Renderer.Models;
using System.Text.Json.Nodes;
using System.Numerics;
using Engine.Animation.Import;
using Shouldly;

namespace Engine.Tests.Animation;

[Trait("Category", "AssetImport")]
public class AssimpAnimationImportTests
{
    [Theory]
    [InlineData("glb")]
    [InlineData("gltf")]
    [InlineData("fbx")]
    public void ImportsEquivalentLinearClip(string extension)
    {
        using var importer = new AssimpModelImporter();
        var source = importer.ImportSource(Path.Combine(AppContext.BaseDirectory, "TestAssets", "Animation", "two-bones." + extension));
        source.ShouldNotBeNull();
        source.AnimationData.ShouldNotBeNull();
        source.AnimationData.Skins.Single().JointNodeIndices.Length.ShouldBe(2);
        source.AnimationData.Clips.Single().DurationSeconds.ShouldBe(1.0, 1e-5);
        source.Submeshes.Count.ShouldBe(2);
        source.Submeshes.Count(s => s.SkinInfluences is not null).ShouldBe(1);
    }

    [Fact]
    public void HelperNodeSurvivesImport()
    {
        using var importer = new AssimpModelImporter();
        var source = importer.ImportSource(Path.Combine(AppContext.BaseDirectory, "TestAssets", "Animation", "two-bones.glb"))!;
        source.AnimationData!.Nodes.ShouldContain(n => n.Name == "helper");
        source.AnimationData.MeshInstances.ShouldContain(m => m.SkinIndex == null);
    }

    [Fact]
    public void MissingChannelKeepsBindComponent()
    {
        using var importer = new AssimpModelImporter();
        var source = importer.ImportSource(Path.Combine(AppContext.BaseDirectory, "TestAssets", "Animation", "two-bones.glb"))!;
        var channel = source.AnimationData!.Clips.Single().Channels.Single();
        channel.Scales[0].Value.ShouldBe(Vector3.One);
        channel.Rotations[0].Value.ShouldBe(Quaternion.Identity);
    }

    [Fact]
    public void NativePureRotationUsesRowVectorConvention()
    {
        var native = new Matrix4x4(0,-1,0,0, 1,0,0,0, 0,0,1,0, 0,0,0,1);
        Vector3.Transform(Vector3.UnitX, AssimpAnimationExtractor.ToAnimationMatrix(native)).ShouldBe(Vector3.UnitY);
    }

    [Fact]
    public void DuplicateNodeReferenceFailsClearly()
    {
        WithEditedFixture(root => root["nodes"]![0]!["name"] = "bone0", path =>
        {
            using var importer = new AssimpModelImporter();
            importer.ImportSource(path).ShouldBeNull();
        });
    }

    [Fact]
    public void SkinnedMeshRetainsSeparateBindings()
    {
        WithEditedFixture(root =>
        {
            var copy = root["meshes"]![0]!.DeepClone();
            root["meshes"]!.AsArray().Add(copy);
            root["nodes"]![4]!["mesh"] = 2;
            root["nodes"]![4]!["skin"] = 0;
        }, path =>
        {
            using var importer = new AssimpModelImporter();
            var source = importer.ImportSource(path)!;
            source.AnimationData!.Skins.Length.ShouldBe(2);
            source.AnimationData.Skins[0].MeshIndex.ShouldNotBe(source.AnimationData.Skins[1].MeshIndex);
        });
    }

    private static void WithEditedFixture(Action<JsonNode> edit, Action<string> assert)
    {
        var folder = Path.Combine(Path.GetTempPath(), "GameEngine-animation-" + Guid.NewGuid());
        Directory.CreateDirectory(folder);
        try
        {
            var fixtures = Path.Combine(AppContext.BaseDirectory, "TestAssets", "Animation");
            File.Copy(Path.Combine(fixtures, "two-bones.bin"), Path.Combine(folder, "two-bones.bin"));
            var root = JsonNode.Parse(File.ReadAllText(Path.Combine(fixtures, "two-bones.gltf")))!;
            edit(root);
            var path = Path.Combine(folder, "test.gltf");
            File.WriteAllText(path, root.ToJsonString());
            assert(path);
        }
        finally { Directory.Delete(folder, true); }
    }
}
