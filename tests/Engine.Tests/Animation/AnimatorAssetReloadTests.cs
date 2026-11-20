using Engine.Renderer.Buffers;
using Engine.Renderer.Buffers.VertexArray;
using Engine.Renderer.Meshes;
using Engine.Renderer.Models;
using NSubstitute;
using Shouldly;

namespace Engine.Tests.Animation;

public class AnimatorAssetReloadTests
{
    [Fact]
    public void ReloadDuringPreviewDefersRetirementUntilFrameEnd()
    {
        var first=Substitute.For<IVertexArray>(); var second=Substitute.For<IVertexArray>();
        var vaoFactory=Substitute.For<IVertexArrayFactory>(); vaoFactory.Create().Returns(first,second);
        var vboFactory=Substitute.For<IVertexBufferFactory>(); vboFactory.Create(Arg.Any<List<Mesh.Vertex>>()).Returns(Substitute.For<IVertexBuffer>());
        var indices=Substitute.For<IIndexBuffer>(); indices.Count.Returns(3); first.IndexBuffer.Returns(indices); second.IndexBuffer.Returns(indices);
        var indexFactory=Substitute.For<IIndexBufferFactory>(); indexFactory.Create(Arg.Any<uint[]>(),Arg.Any<int>()).Returns(indices);
        using var factory=new ModelFactory((_,_)=>
        {
            var mesh=new Mesh(); mesh.Vertices.AddRange([new(),new(),new()]); mesh.Indices.AddRange([0u,1u,2u]);
            return ([mesh],(ModelSceneNode?)null);
        },vaoFactory,vboFactory,indexFactory);
        var path=Path.GetFullPath("assets/models/test.glb"); var old=factory.Create(path)!;
        var replacement=factory.Reload(path,[])!;
        factory.Create(path).ShouldBeSameAs(old); first.DidNotReceive().Dispose();
        factory.BeginFrame(); factory.Create(path).ShouldBeSameAs(replacement);
        replacement.Generation.ShouldNotBe(old.Generation); first.DidNotReceive().Dispose();
        factory.EndFrame(); first.Received(1).Dispose(); second.DidNotReceive().Dispose();
    }
}
