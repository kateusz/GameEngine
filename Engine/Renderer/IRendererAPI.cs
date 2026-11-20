using Engine.Renderer.Buffers;
using Engine.Renderer.Buffers.VertexArray;
using Engine.Renderer.Textures;
using System.Numerics;

namespace Engine.Renderer;

/// <summary>
/// The GL state that fullscreen passes toggle and must hand back unchanged.
/// Software-tracked by the renderer API: no <c>glGet</c> is issued to capture or restore it.
/// </summary>
public readonly record struct RenderState(bool DepthTest, bool Blend, bool DepthWrite, bool CullFace);
public readonly record struct RenderTargetState(int DrawFramebuffer,int ReadFramebuffer,int X,int Y,int Width,int Height,int CullMode);

public interface IRendererAPI
{
    void SetClearColor(Vector4 color);
    void Clear();
    void BindTexture2D(uint textureId, int slot = 0);
    void BindTextureCube(uint textureId, int slot = 0);
    bool TryCreateSkyCapture(string absolutePath, out uint cubemapId, out ISkyCapture capture);
    bool TryCreateBrdfLut(out uint textureId);
    void DeleteTexture(uint textureId);
    void BindDefaultFramebuffer();
    void SetBoundTexture2DFilterLinear();
    void DrawIndexed(IVertexArray vertexArray, uint count);

    /// <summary>
    /// Draws <paramref name="vertexArray"/> once for each element of <paramref name="instances"/>.
    /// The vertex array must already be bound. Instance attributes are written onto that binding.
    /// </summary>
    void DrawIndexedInstanced(IVertexArray vertexArray, uint indexCount, ReadOnlySpan<MeshInstanceData> instances);
    void DrawArrays(IVertexArray vertexArray, uint vertexCount);
    void DrawLines(IVertexArray vertexArray, uint vertexCount);
    void SetLineWidth(float width);
    void SetDepthTest(bool enabled);
    void SetBlend(bool enabled);
    /// <summary>One, One for the emissive add. False restores SrcAlpha, OneMinusSrcAlpha.</summary>
    void SetAdditiveBlend(bool enabled);
    /// <summary>When false, depth buffer is not written (transparent pass).</summary>
    void SetDepthWrite(bool enabled);
    /// <summary>Enables culling without changing its selected face. Disable for double-sided materials.</summary>
    void SetFaceCulling(bool enabled);
    /// <summary>Selects front or back faces without enabling or disabling culling.</summary>
    void SetCullFrontFaces(bool cullFront);
    void SetPolygonMode(PolygonMode mode);
    void SetViewport(int x, int y, uint width, uint height);
    /// <summary>Snapshot of the tracked toggle state, for passes that restore it on exit.</summary>
    RenderState CaptureState();
    void RestoreState(RenderState state);
    RenderTargetState CaptureTargetState() => default;
    void RestoreTargetState(RenderTargetState state) { }
    IUniformBuffer CreateUniformBuffer(int byteSize);
    void Init();
    int GetError();
}
