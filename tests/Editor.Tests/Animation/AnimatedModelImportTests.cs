using System.Numerics;
using Editor.Features.History.Commands;
using Editor.Features.Models;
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
    public void AssignmentCapturesSelectionBeforeLoadCompletes()
    {
        using var scene=SpawnModelEntityCommandTests.CreateScene(); var a=scene.CreateEntity("a"); var b=scene.CreateEntity("b");
        foreach(var e in new[]{a,b})e.AddComponent(new ModelRendererComponent());
        var selected=new List<ECS.Entity> { a,b }; var gesture=new ModelAssignmentContext(scene,selected);
        selected.Clear(); selected.Add(a); // MultiField/Inspector selection has changed while a cold load is pending.
        new AssignModelsCommand(gesture,Model(),"new.glb").Execute().ShouldBeTrue();
        a.HasComponent<AnimatorComponent>().ShouldBeTrue(); b.HasComponent<AnimatorComponent>().ShouldBeTrue();
    }

    [Fact]
    public void StaticMultiAssignmentPreservesChildrenAndIsUndoable()
    {
        using var scene=SpawnModelEntityCommandTests.CreateScene();
        var a=scene.CreateEntity("one"); var b=scene.CreateEntity("two"); var child=scene.CreateEntity("child"); scene.SetParent(child,a);
        foreach(var e in new[]{a,b})e.AddComponent(new ModelRendererComponent { ModelPath="old",MeshIndex=3 });
        var command=new AssignModelsCommand(new(scene,[a,b]),new Model("static.glb",[]),"new.glb"); command.Execute().ShouldBeTrue();
        scene.Context.GetById(child.Id).ShouldBeSameAs(child); a.GetComponent<ModelRendererComponent>().ModelPath.ShouldBe("new.glb");
        command.Undo(); a.GetComponent<ModelRendererComponent>().MeshIndex.ShouldBe(3); b.GetComponent<ModelRendererComponent>().ModelPath.ShouldBe("old");
    }

    [Fact]
    public void AssignmentSnapshotsAllTargetsAndBatchesUndo()
    {
        using var scene=SpawnModelEntityCommandTests.CreateScene();
        var targets=new[]{scene.CreateEntity("one"),scene.CreateEntity("two")};
        foreach(var e in targets)e.AddComponent(new ModelRendererComponent { ModelPath="old",SuppressDraw=true });
        var captured=new ModelAssignmentContext(scene,targets); var command=new AssignModelsCommand(captured,Model(),"new.glb");
        command.Execute().ShouldBeTrue(); foreach(var e in targets)e.HasComponent<AnimatorComponent>().ShouldBeTrue();
        command.Undo(); foreach(var e in targets)e.GetComponent<ModelRendererComponent>().ModelPath.ShouldBe("old");
        command.Execute().ShouldBeTrue(); command.Undo();
        targets[1].RemoveComponent<ModelRendererComponent>(); targets[1].AddComponent(new ModelRendererComponent());
        command.Execute().ShouldBeFalse(); targets[0].GetComponent<ModelRendererComponent>().ModelPath.ShouldBe("old");
    }

    [Fact]
    public void AssignmentRejectsMatchingIdInNewSceneAndReplacedComponents()
    {
        using var a=SpawnModelEntityCommandTests.CreateScene(); using var b=SpawnModelEntityCommandTests.CreateScene();
        var old=a.CreateEntity("old"); old.AddComponent(new ModelRendererComponent());
        var other=b.CreateEntity("other"); old.Id.ShouldBe(other.Id);
        var context=new ModelAssignmentContext(a,[old]); context.IsCurrent(b).ShouldBeFalse();
        old.RemoveComponent<ModelRendererComponent>(); old.AddComponent(new ModelRendererComponent()); context.IsCurrent(a).ShouldBeFalse();
    }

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
    public void ReimportRedoKeepsForwardRendererUsedByLaterHistory()
    {
        using var scene=SpawnModelEntityCommandTests.CreateScene(); var host=scene.CreateEntity("host");
        host.AddComponent(new TransformComponent()); host.AddComponent(new ModelRendererComponent());
        var import=new ReimportAnimatedModelCommand(scene,host,Model(),"assets/character.glb"); import.Execute();
        var forward=host.GetComponent<ModelRendererComponent>();
        var clear=new ClearImportedModelCommand(scene,host,forward); clear.Execute(); clear.Undo(); import.Undo();
        import.Execute(); clear.Execute(); host.GetComponent<ModelRendererComponent>().ModelPath.ShouldBeNull();
        host.GetComponent<ModelRendererComponent>().ShouldBeSameAs(forward);
    }
    [Fact]
    public void StaleEntityFromAnotherSceneCannotReimportMatchingId()
    {
        using var a=SpawnModelEntityCommandTests.CreateScene(); using var b=SpawnModelEntityCommandTests.CreateScene();
        var old=a.CreateEntity("old"); var unrelated=b.CreateEntity("other"); old.Id.ShouldBe(unrelated.Id);
        var child=b.CreateEntity("child"); b.SetParent(child,unrelated);
        new ReimportAnimatedModelCommand(b,old,Model(),"assets/character.glb").Execute().ShouldBeFalse();
        b.Context.Contains(child.Id).ShouldBeTrue();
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
