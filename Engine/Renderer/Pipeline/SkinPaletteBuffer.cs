using System.Numerics;
using System.Runtime.InteropServices;
using Engine.Animation.Assets;
using Engine.Renderer.Buffers;

namespace Engine.Renderer.Pipeline;

internal sealed class SkinPaletteBuffer(IRendererAPI renderer) : IDisposable
{
    private readonly IUniformBuffer _buffer=renderer.CreateUniformBuffer(SkinBinding.MaxJoints*64);
    private readonly Matrix4x4[] _matrices=new Matrix4x4[SkinBinding.MaxJoints];
    public void Upload(ReadOnlySpan<Matrix4x4> matrices)
    {
        if (matrices.Length is 0 or > SkinBinding.MaxJoints) throw new ArgumentException("Skin palette must contain 1–256 matrices.");
        _matrices.AsSpan().Fill(Matrix4x4.Identity); matrices.CopyTo(_matrices);
        _buffer.SetData(MemoryMarshal.AsBytes(_matrices.AsSpan()));
    }
    public void Bind()=>_buffer.BindTo(1);
    public void Dispose()=>_buffer.Dispose();
}
