using System.Buffers.Binary;
using System.Numerics;
using Engine.Animation.Assets;
using Engine.Renderer.Models;
using Engine.Renderer.Models.RuntimeMesh;
using Shouldly;

namespace Engine.Tests.Animation;

public class RuntimeMeshAnimationTests
{
    private static RuntimeMeshStamp Stamp => new(1, new byte[32], RuntimeMeshFormat.ImporterVersion, RuntimeMeshFormat.AssimpPostProcessFlags);
    private static SourceModel Source()
    {
        using var importer = new AssimpModelImporter();
        var model = importer.ImportSource(Path.Combine(AppContext.BaseDirectory, "TestAssets", "Animation", "two-bones.glb"))!;
        model.AnimationData = AnimationTestModels.TwoSkins();
        foreach (var mesh in model.Submeshes)
            mesh.SkinInfluences = Enumerable.Repeat(new JointInfluence(0, 0, 0, 0, new Vector4(1, 0, 0, 0)), mesh.Vertices.Count).ToArray();
        return model;
    }

    [Fact]
    public void ExternalBufferEditsInvalidateCookEvenWithPreservedTimestamps()
    {
        var folder=Path.Combine(Path.GetTempPath(),"buffer-cook-"+Guid.NewGuid()); Directory.CreateDirectory(folder);
        try
        {
            var source=Path.Combine(folder,"two-bones.gltf"); var buffer=Path.Combine(folder,"two-bones.bin");
            foreach(var file in new[]{"two-bones.gltf","two-bones.bin"})File.Copy(Path.Combine(AppContext.BaseDirectory,"TestAssets","Animation",file),Path.Combine(folder,file));
            RuntimeMeshBuilder.TryEnsureUpToDate(source).ShouldBeTrue(); var before=File.ReadAllBytes(source+".mesh");
            var time=File.GetLastWriteTimeUtc(buffer); var bytes=File.ReadAllBytes(buffer);
            bytes[0]^=1; File.WriteAllBytes(buffer,bytes); File.SetLastWriteTimeUtc(buffer,time);
            RuntimeMeshBuilder.TryEnsureUpToDate(source).ShouldBeTrue(); File.ReadAllBytes(source+".mesh").ShouldNotBe(before);
            File.Delete(buffer); RuntimeMeshBuilder.TryEnsureUpToDate(source).ShouldBeFalse();
        }
        finally { Directory.Delete(folder,true); }
    }

    [Fact]
    public void RoundTrip_TwoSkinsAndClips()
    {
        var source = Source();
        var file = RuntimeMeshWriter.Serialize(source, Stamp);
        RuntimeMeshReader.TryRead(file, out var decoded).ShouldBeTrue();
        decoded!.AnimationData.ShouldNotBeNull();
        decoded.AnimationData.Skins.Length.ShouldBe(2);
        decoded.AnimationData.Clips.Single().DurationSeconds.ShouldBe(1.0);
        decoded.AnimationData.Fingerprint.ShouldBe(source.AnimationData!.Fingerprint);
        decoded.Submeshes[0].SkinInfluences![0].Weights.ShouldBe(new Vector4(1, 0, 0, 0));
    }

    [Theory]
    [InlineData(1u)]
    [InlineData(2u)]
    public void LegacyVersions1And2RemainReadable(uint version)
    {
        var source = Source();
        source.AnimationData = null;
        foreach (var mesh in source.Submeshes) mesh.SkinInfluences = null;
        RuntimeMeshReader.TryRead(RuntimeMeshWriter.Serialize(source, Stamp, version), out var decoded).ShouldBeTrue();
        decoded!.AnimationData.ShouldBeNull();
    }

    [Fact]
    public void LegacyWriterDoesNotSilentlyDropAnimation()
    {
        Should.Throw<ArgumentException>(() => RuntimeMeshWriter.Serialize(Source(), Stamp, 2));
    }

    [Fact]
    public void TruncatedAnimationAndOverflowingOffsetsAreRejected()
    {
        var file = RuntimeMeshWriter.Serialize(Source(), Stamp);
        RuntimeMeshReader.TryRead(file[..^1], out _).ShouldBeFalse();
        BinaryPrimitives.WriteUInt64LittleEndian(file.AsSpan(116), ulong.MaxValue - 7);
        RuntimeMeshReader.TryRead(file, out _).ShouldBeFalse();
        file = RuntimeMeshWriter.Serialize(Source(), Stamp);
        var sectionOffset = (int)BinaryPrimitives.ReadUInt64LittleEndian(file.AsSpan(116));
        var weightsOffset = (int)BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan(sectionOffset + 56));
        BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(sectionOffset + weightsOffset + 4), 999);
        RuntimeMeshReader.TryRead(file, out _).ShouldBeFalse();
    }

    [Fact]
    public void StaleV2CharacterIsRecooked()
    {
        var folder = Path.Combine(Path.GetTempPath(), "animation-cook-" + Guid.NewGuid());
        Directory.CreateDirectory(folder);
        try
        {
            var path = Path.Combine(folder, "character.glb");
            File.Copy(Path.Combine(AppContext.BaseDirectory, "TestAssets", "Animation", "two-bones.glb"), path);
            var old = Source();
            old.AnimationData = null;
            foreach (var mesh in old.Submeshes) mesh.SkinInfluences = null;
            var stamp = new RuntimeMeshStamp((ulong)new FileInfo(path).Length, new byte[32], 8, RuntimeMeshFormat.AssimpPostProcessFlags);
            File.WriteAllBytes(RuntimeMeshPaths.SiblingPath(path), RuntimeMeshWriter.Serialize(old, stamp, 2));
            RuntimeMeshBuilder.TryEnsureUpToDate(path).ShouldBeTrue();
            RuntimeMeshReader.TryRead(File.ReadAllBytes(RuntimeMeshPaths.SiblingPath(path)), out var cooked).ShouldBeTrue();
            cooked!.AnimationData.ShouldNotBeNull();
            cooked.Submeshes.Single(m => m.SkinInfluences != null).LodIndices.ShouldBeEmpty();
        }
        finally { Directory.Delete(folder, true); }
    }

    [Fact]
    public void BadJointAndCyclicNodeGraphAreRejected()
    {
        var file = RuntimeMeshWriter.Serialize(Source(), Stamp);
        var sectionOffset = (int)BinaryPrimitives.ReadUInt64LittleEndian(file.AsSpan(116));
        sectionOffset.ShouldBeGreaterThan(128);
        // First directory table: count, offset, length. First node record: UTF8 length/name, parent.
        var nodeOffset = (int)BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan(sectionOffset + 20));
        var nameLength = BinaryPrimitives.ReadInt32LittleEndian(file.AsSpan(sectionOffset + nodeOffset));
        BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(sectionOffset + nodeOffset + 4 + nameLength), 0);
        RuntimeMeshReader.TryRead(file, out _).ShouldBeFalse();
    }
}
