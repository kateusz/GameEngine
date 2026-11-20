using System.Numerics;
using System.Runtime.InteropServices;
using Engine.Animation.Assets;
using Engine.Renderer.Buffers;
using Engine.Renderer.Buffers.VertexArray;
using Engine.Renderer.Meshes;
using NSubstitute;
using Shouldly;

namespace Engine.Tests.Animation;

public class SkinVertexTests
{
    private sealed class Buffers : IVertexBufferFactory
    {
        public IVertexBuffer Base { get; }=Substitute.For<IVertexBuffer>();
        public IVertexBuffer Skin { get; }=Substitute.For<IVertexBuffer>();
        public SkinVertex[]? Uploaded { get; private set; }
        public IVertexBuffer Create(uint size)=>Base;
        public IVertexBuffer Create(List<Mesh.Vertex> vertices)=>Base;
        public IVertexBuffer Create(ReadOnlySpan<SkinVertex> vertices) { Uploaded=vertices.ToArray();return Skin; }
    }

    [Fact]
    public void SkinStreamStartsAtAttribute6WithoutOverwritingPosition()
    {
        var mesh=new Mesh(); mesh.Vertices.AddRange([new(),new(),new()]); mesh.Indices.AddRange([0u,1u,2u]);
        mesh.SkinInfluences=Enumerable.Repeat(new JointInfluence(7,0,0,0,new Vector4(1,0,0,0)),3).ToArray();
        var vao=Substitute.For<IVertexArray>(); var arrays=Substitute.For<IVertexArrayFactory>(); arrays.Create().Returns(vao);
        var indices=Substitute.For<IIndexBufferFactory>(); indices.Create(Arg.Any<uint[]>(),Arg.Any<int>()).Returns(Substitute.For<IIndexBuffer>());
        var buffers=new Buffers(); mesh.Initialize(arrays,buffers,indices);
        buffers.Uploaded!.Length.ShouldBe(3); buffers.Uploaded[0].Joint0.ShouldBe(7);
        Marshal.SizeOf<SkinVertex>().ShouldBe(32);
        vao.Received().AddVertexBuffer(buffers.Base); vao.Received().AddVertexBuffer(buffers.Skin,6);
        mesh.IsSkinned.ShouldBeTrue();
    }

    [Fact]
    public void StaticInstancingLayoutIsUnchanged()
    {
        Mesh.Vertex.Layout.Elements.Count.ShouldBe(6);
        var influence=new JointInfluence(1,uint.MaxValue,uint.MaxValue,uint.MaxValue,new Vector4(1,0,0,0));
        SkinVertex.From(influence).Joint1.ShouldBe(0);
    }
}
