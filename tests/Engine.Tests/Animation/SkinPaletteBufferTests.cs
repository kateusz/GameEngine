using System.Numerics;
using System.Runtime.InteropServices;
using Engine.Renderer;
using Engine.Renderer.Buffers;
using Engine.Renderer.Pipeline;
using Shouldly;
using NSubstitute;

namespace Engine.Tests.Animation;

public class SkinPaletteBufferTests
{
    private sealed class Capture : IUniformBuffer
    {
        public byte[] Bytes=[]; public uint Binding=uint.MaxValue;
        public void SetData(ReadOnlySpan<byte> data)=>Bytes=data.ToArray();
        public void BindTo(uint bindingPoint)=>Binding=bindingPoint;
        public void Dispose() { }
    }

    [Fact]
    public void PaletteIs16384BytesAtBinding1()
    {
        var buffer=new Capture(); var api=Substitute.For<IRendererAPI>(); api.CreateUniformBuffer(16384).Returns(buffer);
        using var palette=new SkinPaletteBuffer(api); palette.Upload([Matrix4x4.CreateTranslation(.5f,0,0)]); palette.Bind();
        buffer.Bytes.Length.ShouldBe(16384); buffer.Binding.ShouldBe(1u);
        var matrices=MemoryMarshal.Cast<byte,Matrix4x4>(buffer.Bytes.AsSpan()); matrices[0].M41.ShouldBe(.5f); matrices[255].ShouldBe(Matrix4x4.Identity);
    }

    [Fact]
    public void TwoCharactersUploadDifferentPalettes()
    {
        var buffer=new Capture(); var api=Substitute.For<IRendererAPI>(); api.CreateUniformBuffer(16384).Returns(buffer);
        using var palette=new SkinPaletteBuffer(api); palette.Upload([Matrix4x4.Identity]); var first=buffer.Bytes;
        palette.Upload([Matrix4x4.CreateTranslation(1,0,0)]); buffer.Bytes.ShouldNotBe(first);
    }
}
