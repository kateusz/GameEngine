namespace Engine.Renderer.Buffers.FrameBuffer;

public interface IFrameBuffer : IBindable
{
    uint GetColorAttachmentRendererId(int index = 0);
    uint GetDepthAttachmentRendererId();
    FrameBufferSpecification GetSpecification();
    void Resize(uint width, uint height);
    int ReadPixel(int attachmentIndex, int x, int y);

    /// <summary>
    /// Queues a one-pixel read into a pack buffer without waiting for the GPU.
    /// Poll with <see cref="TryReadPixelAsync"/>; the value arrives about a frame later.
    /// </summary>
    void BeginPixelRead(int attachmentIndex, int x, int y);

    /// <summary>
    /// Returns <c>true</c> and the queued pixel once the GPU finished, or <c>false</c> while it is still
    /// in flight (the request is kept, call again next frame).
    /// </summary>
    bool TryReadPixelAsync(out int value);

    /// <summary>True when the attachments are multisampled and must be resolved before sampling or reading.</summary>
    bool IsMultisampled { get; }

    /// <summary>
    /// Single-sample copy of this target, or <c>null</c> when <see cref="IsMultisampled"/> is false.
    /// Valid for the rest of the frame that rendered into this target.
    /// </summary>
    IFrameBuffer? ResolveMultisampled();

    void ClearAttachment(int attachmentIndex, int value);
    void BindDepthCubemapFace(int face);
}