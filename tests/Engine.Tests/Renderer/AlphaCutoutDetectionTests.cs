using Engine.Platform.OpenGL;
using Engine.Renderer.Models;
using Shouldly;

namespace Engine.Tests.Renderer;

[Trait("Category", "Unit")]
public class AlphaCutoutDetectionTests
{
    private const string Bistro = @"C:\Users\matku\Documents\game-engine-projects\3d\assets\models\Bistro_v5_2";
    private static string Textures => Path.Combine(Bistro, "Textures");

    private static string Tex(string name) => Path.Combine(Textures, name);

    [Theory]
    [InlineData("Foliage_Linde_Tree_Large_Green_Leaves_BaseColor.dds")]
    [InlineData("Foliage_Leaves_BaseColor.dds")]
    [InlineData("Foliage_Ivy_leaf_a_BaseColor.dds")]
    [InlineData("MASTER_Curtains_BaseColor.dds")]
    public void HasTransparentTexels_LeafAndClothCards_AreTransparent(string name)
    {
        var path = Tex(name);
        if (!File.Exists(path))
            return;

        TextureFileDecoder.HasTransparentTexels(path).ShouldBeTrue();
    }

    [Theory]
    [InlineData("Concrete_BaseColor.dds")]
    [InlineData("Pavement_Cobblestone_02_BaseColor.dds")]
    [InlineData("Awnings_Fabric_BaseColor.dds")]
    [InlineData("Cutlery_chrome_BaseColor.dds")]
    public void HasTransparentTexels_SolidSurfaces_AreNotTransparent(string name)
    {
        var path = Tex(name);
        if (!File.Exists(path))
            return;

        TextureFileDecoder.HasTransparentTexels(path).ShouldBeFalse();
    }

    [Fact]
    public void DiffuseHasTransparency_ResolvesRelativePath()
    {
        if (!Directory.Exists(Textures))
            return;

        AssimpModelImporter.AlphaCutoutDetector
            .DiffuseHasTransparency(Bistro, "Textures/Foliage_Leaves_BaseColor.dds")
            .ShouldBeTrue();

        AssimpModelImporter.AlphaCutoutDetector
            .DiffuseHasTransparency(Bistro, "Textures/Concrete_BaseColor.dds")
            .ShouldBeFalse();

        AssimpModelImporter.AlphaCutoutDetector
            .DiffuseHasTransparency(Bistro, string.Empty)
            .ShouldBeFalse();
    }
}
