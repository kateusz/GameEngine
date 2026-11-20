using System.Numerics;
using Editor.Features.History.Commands;
using Editor.Tests.History;
using Engine.Animation.Assets;
using Engine.Renderer.Models;
using SceneComponents;
using SceneComponents.Animation;
using SceneComponents.Rendering;
using Shouldly;

namespace Editor.Tests.Animation;

public class AnimatedModelImportTests
{
    private static Model Model() => new("character.glb",[],new ModelSceneNode("root",[],[new("body",[0],[])],Matrix4x4.CreateTranslation(2,0,0)),
        new AnimatedModelData([new("root",-1,Matrix4x4.CreateTranslation(2,0,0))],[new(0,0)],[],[]));
    [Fact]
    public void DropSkinnedModelCreatesSingleHostWithAnimator()
    {
        using var scene=SpawnModelEntityCommandTests.CreateScene(); var command=new SpawnModelEntityCommand(scene,"character",Model(),"assets/character.glb");
        command.Execute(); var host=scene.Entities.Single(); host.HasComponent<AnimatorComponent>().ShouldBeTrue();
        host.GetComponent<ModelRendererComponent>().MeshIndex.ShouldBeNull(); host.GetComponent<ModelRendererComponent>().SuppressDraw.ShouldBeFalse();
        host.GetComponent<TransformComponent>().Translation.ShouldBe(Vector3.Zero);
        command.Undo(); scene.Entities.ShouldBeEmpty(); command.Execute(); scene.Entities.Count().ShouldBe(1);
    }
    [Fact]
    public void ReimportUndoRestoresChildrenTransformsAndOverrides()
    {
        using var scene=SpawnModelEntityCommandTests.CreateScene(); var host=scene.CreateEntity("old");
        host.AddComponent(new TransformComponent { Translation=new(12,3,4) });
        host.AddComponent(new ModelRendererComponent { ModelPath="assets/character.glb",SuppressDraw=true });
        var child=scene.CreateEntity("modified"); child.AddComponent(new TransformComponent { Translation=new(1,2,3) });
        child.AddComponent(new ModelRendererComponent { MeshIndex=0,Color=new(.1f,.2f,.3f,1),Pivot=new(.5f,0,0) }); scene.SetParent(child,host);
        var outside=scene.CreateEntity("other"); outside.AddComponent(new TransformComponent { Translation=new(30,0,0) });
        var command=new ReimportAnimatedModelCommand(scene,host,Model(),"assets/character.glb"); command.Execute();
        scene.Context.Contains(child.Id).ShouldBeFalse(); scene.Context.GetById(host.Id).HasComponent<AnimatorComponent>().ShouldBeTrue();
        command.Undo(); scene.Context.Contains(child.Id).ShouldBeTrue();
        var restored=scene.Context.GetById(child.Id); restored.GetComponent<TransformComponent>().GetTransform().ShouldBe(child.GetComponent<TransformComponent>().GetTransform());
        restored.GetComponent<ModelRendererComponent>().Color.ShouldBe(child.GetComponent<ModelRendererComponent>().Color);
        scene.Context.GetById(outside.Id).ShouldBeSameAs(outside); command.Execute(); command.Undo(); scene.Context.Contains(child.Id).ShouldBeTrue();
    }
    [Fact]
    public void ReimportUndoKeepsEntityAndComponentReferencesForSelectionAndHistory()
    {
        using var scene=SpawnModelEntityCommandTests.CreateScene(); var host=scene.CreateEntity("host");
        host.AddComponent(new TransformComponent()); var renderer=new ModelRendererComponent { SuppressDraw=true,ModelPath="assets/character.glb" }; host.AddComponent(renderer);
        var child=scene.CreateEntity("child"); scene.SetParent(child,host);
        var previous=new AddComponentCommand(child,new VisibilityZoneComponent()); previous.Execute();
        var command=new ReimportAnimatedModelCommand(scene,host,Model(),"assets/character.glb"); command.Execute(); command.Undo();
        scene.Context.GetById(host.Id).ShouldBeSameAs(host);
        host.GetComponent<ModelRendererComponent>().ShouldBeSameAs(renderer); renderer.SuppressDraw.ShouldBeTrue();
        scene.Context.GetById(child.Id).ShouldBeSameAs(child); previous.Undo();
        scene.Context.GetById(child.Id).HasComponent<VisibilityZoneComponent>().ShouldBeFalse();
        command.Execute(); command.Undo(); scene.Context.GetById(host.Id).ShouldBeSameAs(host);
    }
    [Fact]
    public void PreservedIdCollisionFailsBeforeRestoringAnyEntities()
    {
        using var scene=SpawnModelEntityCommandTests.CreateScene(); var root=scene.CreateEntity("root"); var child=scene.CreateEntity("child"); scene.SetParent(child,root);
        var snapshot=EntitySubtreeSnapshot.Capture(scene,root); scene.DestroyEntity(root);
        scene.AddEntity(new ECS.Entity(child.Id,"collision"));
        Should.Throw<InvalidOperationException>(()=>snapshot.Restore(scene,true)); scene.Context.Contains(root.Id).ShouldBeFalse();
    }
}
