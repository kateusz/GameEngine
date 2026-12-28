using Engine.Platform.OpenGL;
using Engine.Renderer.Shaders;
using Shouldly;

namespace Engine.GraphicsTests;

[Trait("Category", "GraphicsIntegration")]
[Collection("GraphicsIntegration")]
public class ShaderFactoryCacheTests(HeadlessGraphicsContextFixture fixture)
    : IClassFixture<HeadlessGraphicsContextFixture>
{
    [GraphicsFact]
    public void Create_SamePaths_ReturnsCachedInstance_DisposeDeletesProgram()
    {
        _ = fixture;
        var factory = new ShaderFactory();
        try
        {
            var first = factory.Create(ShaderId.Texture);
            var second = factory.Create(ShaderId.Texture);
            first.ShouldBeSameAs(second);

            var id = ((OpenGLShader)first).RendererId;
            id.ShouldNotBe(0u);
            GlBufferQueries.IsProgramAlive(id).ShouldBeTrue();

            factory.Dispose();
            GlBufferQueries.IsProgramAlive(id).ShouldBeFalse();
        }
        finally
        {
            factory.Dispose();
        }
    }

    [GraphicsFact]
    public void Create_InvalidShader_Throws()
    {
        _ = fixture;
        var vert = Path.Combine(Path.GetTempPath(), $"bad-{Guid.NewGuid():N}.vert");
        var frag = Path.Combine(AppContext.BaseDirectory, "assets", "shaders", "OpenGL", "textureShader.frag");
        File.WriteAllText(vert, "not a shader");
        var factory = new ShaderFactory();
        try
        {
            Should.Throw<InvalidOperationException>(() => factory.Create(vert, frag));
        }
        finally
        {
            factory.Dispose();
            File.Delete(vert);
        }
    }
}
