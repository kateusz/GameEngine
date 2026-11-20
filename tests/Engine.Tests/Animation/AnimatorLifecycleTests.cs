using ECS;
using Engine.Animation.Runtime;
using SceneComponents.Animation;
using SceneComponents.Rendering;
using Shouldly;

namespace Engine.Tests.Animation;

public class AnimatorLifecycleTests
{
    private static Entity Character(Context context,int id)
    {
        var entity=new Entity(id,"character"); entity.AddComponent(new AnimatorComponent { StartClipId="a" });
        entity.AddComponent(new ModelRendererComponent { ModelPath="assets/models/example.glb" }); context.Register(entity); return entity;
    }

    [Fact]
    public void ReusedEntityIdHasFreshInstance()
    {
        var context=new Context(); var store=new SceneAnimatorStore(context); var model=AnimatorComponentTests.Model();
        var first=Character(context,1); store.GetOrCreate(first,model).Tick(.5);
        context.Remove(1); var second=Character(context,1); store.RemoveMissing(context);
        store.GetOrCreate(second,model).Tick(0); second.GetComponent<AnimatorComponent>().CurrentTimeSeconds.ShouldBe(0);
    }

    [Fact]
    public void StopAndSceneSwitchReleaseOldRuntime()
    {
        var context=new Context(); var store=new SceneAnimatorStore(context); var entity=Character(context,1);
        store.GetOrCreate(entity,AnimatorComponentTests.Model()).Tick(.5); store.Clear();
        store.TryGet(1,out _).ShouldBeFalse(); entity.GetComponent<AnimatorComponent>().Status.ShouldBe(AnimatorStatus.Stopped);
    }

    [Fact]
    public void AnimatorOnLegacyMeshIndexReportsReimportRequired()
    {
        var context=new Context(); var store=new SceneAnimatorStore(context); var entity=Character(context,1);
        entity.GetComponent<ModelRendererComponent>().MeshIndex=0;
        Should.Throw<ArgumentException>(()=>store.GetOrCreate(entity,AnimatorComponentTests.Model()));
        entity.GetComponent<AnimatorComponent>().LastError!.ShouldContain("reimport",Case.Insensitive);
    }

    [Fact]
    public void ModelGenerationChangeRecreatesInstance()
    {
        var context=new Context(); var store=new SceneAnimatorStore(context); var entity=Character(context,1);
        var previous=store.GetOrCreate(entity,AnimatorComponentTests.Model()); previous.Tick(.5);
        var replacement=store.GetOrCreate(entity,AnimatorComponentTests.Model()); replacement.ShouldNotBeSameAs(previous);
        replacement.Tick(0); entity.GetComponent<AnimatorComponent>().CurrentTimeSeconds.ShouldBe(0);
    }

    [Fact]
    public void RemovedEntityWithUnfinishedLoadDoesNotResurrect()
    {
        var context=new Context(); var store=new SceneAnimatorStore(context); var entity=Character(context,1);
        entity.GetComponent<AnimatorComponent>().PlayClip("b"); context.Remove(1);
        Should.Throw<ArgumentException>(()=>store.GetOrCreate(entity,AnimatorComponentTests.Model()));
        store.TryGet(1,out _).ShouldBeFalse();
    }
}
