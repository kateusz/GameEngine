using Engine.GraphicsTests.ImageRegression;
using Engine.Platform.SilkNet;
using Engine.Renderer.Buffers.FrameBuffer;
using Shouldly;
using Silk.NET.OpenGL;

namespace Engine.GraphicsTests;

[Trait("Category", "GraphicsIntegration")]
[Collection("GraphicsIntegration")]
public class MultisampleFrameBufferTests(HeadlessGraphicsContextFixture fixture)
    : IClassFixture<HeadlessGraphicsContextFixture>
{
    [GraphicsFact]
    public void CreateScene_WithSamples_AllocatesCompleteMultisampledTarget_AndResolveReadsBackTheClearColor()
    {
        var gl = SilkNetContext.GL;
        using var scene = fixture.FrameBufferFactory.CreateScene(64, 48, samples: 4);

        scene.IsMultisampled.ShouldBeTrue();
        scene.GetSpecification().Samples.ShouldBe(4u);
        scene.Bind();
        try
        {
            gl.CheckFramebufferStatus(FramebufferTarget.Framebuffer).ShouldBe(GLEnum.FramebufferComplete);
            gl.ClearColor(1f, 0f, 0f, 1f);
            gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            scene.ClearAttachment(1, 7);
        }
        finally
        {
            scene.Unbind();
        }

        var resolved = scene.ResolveMultisampled();
        resolved.ShouldNotBeNull();
        resolved!.IsMultisampled.ShouldBeFalse();
        resolved.GetSpecification().Samples.ShouldBe(1u);

        var pixels = GlFramebufferCapture.ReadColorRgba8(resolved);
        var center = ((48 / 2) * 64 + 64 / 2) * 4;
        pixels[center].ShouldBe((byte)255);
        pixels[center + 1].ShouldBe((byte)0);
        pixels[center + 2].ShouldBe((byte)0);

        // Picking goes through the resolve too: same entity id the multisampled target was cleared with.
        scene.ReadPixel(1, 32, 24).ShouldBe(7);
        fixture.RendererApi.GetError().ShouldBe(0);
    }

    [GraphicsFact]
    public void SceneTarget_WithoutSamples_StaysSingleSample_AndResolveIsNull()
    {
        using var scene = fixture.FrameBufferFactory.CreateScene(64, 48);

        scene.IsMultisampled.ShouldBeFalse();
        scene.ResolveMultisampled().ShouldBeNull();
    }

    [GraphicsFact]
    public void BeginPixelRead_ReturnsFalseWhileInFlight_AndTheValueOnALaterPoll()
    {
        using var scene = fixture.FrameBufferFactory.Create(FramebufferTestSpecs.ColorAndEntityId());
        scene.Bind();
        try
        {
            SilkNetContext.GL.ClearColor(0f, 0f, 0f, 1f);
            SilkNetContext.GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            scene.ClearAttachment(1, 23);
        }
        finally
        {
            scene.Unbind();
        }

        // No request queued yet: nothing to hand back.
        scene.TryReadPixelAsync(out _).ShouldBeFalse();

        scene.BeginPixelRead(1, 32, 32);
        var value = 0;
        // Poll until the GPU signals the fence; a blocking wait here is exactly what the API avoids.
        var ready = false;
        for (var i = 0; i < 1000 && !ready; i++)
            ready = scene.TryReadPixelAsync(out value);

        ready.ShouldBeTrue();
        value.ShouldBe(23);
        fixture.RendererApi.GetError().ShouldBe(0);
    }
}
