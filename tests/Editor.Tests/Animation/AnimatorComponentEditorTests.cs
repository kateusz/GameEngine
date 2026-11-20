using Editor.AssetPicker;
using Editor.ComponentEditors.Animation;
using Engine.Animation.Controllers;
using SceneComponents.Animation;
using SceneComponents.Rendering;
using Shouldly;
using Engine.Scene.Serializer;
using Editor.Tests.History;
using System.Text.Json.Nodes;

namespace Editor.Tests.Animation;

public class AnimatorComponentEditorTests
{
    [Fact]
    public void AnimatorReferenceSurvivesSceneAndPrefabRoundTrip()
    {
        var directory=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"animator-roundtrip-"+Guid.NewGuid());
        try
        {
            using var source=SpawnModelEntityCommandTests.CreateScene(); var entity=source.CreateEntity("actor");
            entity.AddComponent(new AnimatorComponent { ControllerPath="assets/animations/actor.animcontroller",StartClipId="idle",PlaybackSpeed=.75f,Autoplay=false });
            var registry=new ComponentSerializerRegistry(); var options=new SerializerOptions(); var serializer=new SceneSerializer(registry,options);
            using var target=SpawnModelEntityCommandTests.CreateScene();
            serializer.Deserialize(target,JsonNode.Parse(serializer.SerializeToString(source))!.AsObject());
            target.Entities.Single().GetComponent<AnimatorComponent>().ControllerPath.ShouldBe("assets/animations/actor.animcontroller");
            var prefabs=new PrefabSerializer(registry,options); prefabs.SerializeToPrefab(source,entity,"actor",directory);
            var clone=prefabs.CreateEntityFromPrefab(target,System.IO.Path.Combine(directory,"assets","prefabs","actor.prefab"));
            clone.GetComponent<AnimatorComponent>().PlaybackSpeed.ShouldBe(.75f); clone.GetComponent<AnimatorComponent>().Autoplay.ShouldBeFalse();
            clone.GetComponent<AnimatorComponent>().Status.ShouldBe(AnimatorStatus.Stopped);
        }
        finally { if(System.IO.Directory.Exists(directory))System.IO.Directory.Delete(directory,true); }
    }
    [Fact]
    public void MissingControllerShowsErrorAndLegacyBindingRequiresReimport()
    {
        var model=AnimationPreviewSessionTests.Model(); var renderer=new ModelRendererComponent();
        var component=new AnimatorComponent { ControllerPath=System.IO.Path.Combine(System.IO.Path.GetTempPath(),Guid.NewGuid()+".animcontroller") };
        AnimatorComponentEditor.ValidateBinding(component,renderer,model,p=>p).ShouldNotBeEmpty();
        renderer.MeshIndex=0;
        AnimatorComponentEditor.ValidateBinding(component,renderer,model,p=>p).Single().ShouldContain("reimport");
    }
    [Fact]
    public void MissingClipOffersNewBindingAndPickerUsesControllerExtension()
    {
        var component=new AnimatorComponent { StartClipId="missing" }; var renderer=new ModelRendererComponent();
        AnimatorComponentEditor.ValidateBinding(component,renderer,AnimationPreviewSessionTests.Model(),p=>p).Single().ShouldContain("missing");
        AssetKind.AnimationController.Extensions.ShouldBe([".animcontroller"]);
    }
}
