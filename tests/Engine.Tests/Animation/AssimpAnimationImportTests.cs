using Engine.Renderer.Models;
using System.Text.Json.Nodes;
using System.Numerics;
using Engine.Animation.Import;
using Shouldly;

namespace Engine.Tests.Animation;

[Trait("Category", "AssetImport")]
public class AssimpAnimationImportTests
{
    [Fact]
    public void SharedGeometryPreservesDifferentSkinJointSets()
    {
        using var importer=new AssimpModelImporter();
        var source=importer.ImportSource(Path.Combine(AppContext.BaseDirectory,"TestAssets","Animation","shared-two-skins.gltf"))!;
        var data=source.AnimationData!;
        data.Skins.Length.ShouldBe(2);
        data.Skins.Select(s=>string.Join(",",s.JointNodeIndices)).Distinct().Count().ShouldBe(2);
        data.MeshInstances.Where(m=>m.SkinIndex is not null).Select(m=>m.SkinIndex).Distinct().Count().ShouldBe(2);
    }
    [Theory]
    [InlineData(-1f)] [InlineData(float.NaN)]
    public void InvalidNativeWeightIsRejected(float weight)
    {
        WithEditedFixture(_=>{},path=>
        {
            var root=JsonNode.Parse(File.ReadAllText(path))!; var accessor=root["accessors"]![3]!;
            var view=root["bufferViews"]![accessor["bufferView"]!.GetValue<int>()]!;
            var offset=(view["byteOffset"]?.GetValue<int>()??0)+(accessor["byteOffset"]?.GetValue<int>()??0);
            var bin=Path.Combine(Path.GetDirectoryName(path)!,"two-bones.bin"); var bytes=File.ReadAllBytes(bin);
            BitConverter.GetBytes(weight).CopyTo(bytes,offset); File.WriteAllBytes(bin,bytes);
            using var importer=new AssimpModelImporter(); importer.ImportSource(path).ShouldBeNull();
        });
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void SharedGeometryWithRigidUseAndTwoSkinsPreservesBindingsAndSource(bool binary)
    {
        var folder=Path.Combine(Path.GetTempPath(),"shared-skins-"+Guid.NewGuid()); Directory.CreateDirectory(folder);
        try
        {
            var fixtures=Path.Combine(AppContext.BaseDirectory,"TestAssets","Animation");
            var root=JsonNode.Parse(File.ReadAllText(Path.Combine(fixtures,"shared-two-skins.gltf")))!;
            root["nodes"]![4]!["mesh"]=0;
            var buffer=File.ReadAllBytes(Path.Combine(fixtures,"two-bones.bin"));
            var path=Path.Combine(folder,binary?"test.glb":"test.gltf");
            if(binary)
            {
                root["buffers"]![0]!.AsObject().Remove("uri");
                var json=System.Text.Encoding.UTF8.GetBytes(root.ToJsonString()); var padded=(json.Length+3)&~3;
                using var stream=File.Create(path); using var writer=new BinaryWriter(stream);
                writer.Write(0x46546c67u); writer.Write(2u); writer.Write((uint)(28+padded+buffer.Length));
                writer.Write((uint)padded); writer.Write(0x4e4f534au); writer.Write(json);
                for(var i=json.Length;i<padded;i++)writer.Write((byte)32);
                writer.Write((uint)buffer.Length); writer.Write(0x004e4942u); writer.Write(buffer);
            }
            else { File.WriteAllText(path,root.ToJsonString()); File.WriteAllBytes(Path.Combine(folder,"two-bones.bin"),buffer); }
            var original=File.ReadAllBytes(path); using var importer=new AssimpModelImporter(); var source=importer.ImportSource(path)!;
            source.ShouldNotBeNull(); var data=source.AnimationData!;
            data.Skins.Length.ShouldBe(2); data.MeshInstances.Count(m=>m.SkinIndex is null).ShouldBe(1);
            data.Skins.Select(s=>string.Join(",",s.JointNodeIndices)).Distinct().Count().ShouldBe(2);
            File.ReadAllBytes(path).ShouldBe(original); Directory.GetFiles(folder,".animation-import-*").ShouldBeEmpty();
        }
        finally { Directory.Delete(folder,true); }
    }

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
