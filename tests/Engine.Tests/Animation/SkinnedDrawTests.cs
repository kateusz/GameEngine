using Engine.Renderer.Shaders;
using Shouldly;

namespace Engine.Tests.Animation;

public class SkinnedDrawTests
{
    [Theory]
    [InlineData(ShaderId.SkinnedModel,"skinnedModel.vert","modelShader.frag")]
    [InlineData(ShaderId.SkinnedDepth,"skinnedDepth.vert","depth.frag")]
    [InlineData(ShaderId.SkinnedPointDepth,"skinnedPointDepth.vert","pointDepth.frag")]
    [InlineData(ShaderId.SkinnedEmissive,"skinnedModel.vert","emissive.frag")]
    public void FourPassVariantsResolveExistingFragments(ShaderId id,string vertex,string fragment)
    {
        var paths=EngineShaderPaths.Resolve(id); Path.GetFileName(paths.Vert).ShouldBe(vertex); Path.GetFileName(paths.Frag).ShouldBe(fragment);
    }
}
