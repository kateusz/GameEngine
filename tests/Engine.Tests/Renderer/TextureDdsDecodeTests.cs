using Engine.Platform.OpenGL;
using Shouldly;

namespace Engine.Tests.Renderer;

[Trait("Category", "Unit")]
public class TextureDdsDecodeTests
{
    // Real Bistro exterior asset: BC1 with a full mip chain, which Pfim hands back one buffer.
    private const string BistroTextures =
        @"C:\Users\matku\Documents\game-engine-projects\3d\assets\models\Bistro_v5_2\Textures";

    [Fact]
    public void DecodePfim_TopMipOnly_MatchesExpectedSizeAndSurvivesUpload()
    {
        var path = Path.Combine(BistroTextures, "Concrete_BaseColor.dds");
        if (!File.Exists(path))
            return; // asset pack not present on this machine

        var decoded = TextureFileDecoder.Decode(path, sRgb: true);

        decoded.Width.ShouldBe(2048);
        decoded.Height.ShouldBe(2048);
        decoded.Data.Length.ShouldBe(decoded.Width * decoded.Height * 4);

        // Before the fix this threw with "5 bpp" because the mip chain leaked into the buffer.
        var (rgba, width, height) = TextureRasterToRgba8.Decode(path, sRgb: true);
        width.ShouldBe(2048);
        height.ShouldBe(2048);
        (rgba.Length / (double)(width * height)).ShouldBe(4.0);

        // Concrete is grey: every channel must agree, which no byte-offset slice would produce.
        var r = 0L;
        var g = 0L;
        var b = 0L;
        var pixels = width * height;
        for (var i = 0; i < pixels; i++)
        {
            r += rgba[i * 4];
            g += rgba[i * 4 + 1];
            b += rgba[i * 4 + 2];
        }

        var meanR = r / (double)pixels;
        var meanG = g / (double)pixels;
        var meanB = b / (double)pixels;
        meanR.ShouldBeInRange(140d, 180d);
        meanG.ShouldBeInRange(140d, 180d);
        meanB.ShouldBeInRange(140d, 180d);
        (meanG - meanR).ShouldBeInRange(-8d, 8d);
        (meanG - meanB).ShouldBeInRange(-8d, 8d);
    }

    [Fact]
    public void DecodePfim_Rgb24Normal_ProducesThreeBytePixels()
    {
        var path = Path.Combine(BistroTextures, "Foliage_Leaves_Normal.dds");
        if (!File.Exists(path))
            return;

        var decoded = TextureFileDecoder.Decode(path, sRgb: false);

        decoded.Width.ShouldBe(2048);
        decoded.Data.Length.ShouldBe(decoded.Width * decoded.Height * 3);
    }
}
