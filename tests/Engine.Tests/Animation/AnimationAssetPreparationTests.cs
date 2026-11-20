using Engine.Animation.Controllers;
using Engine.Animation.Packaging;
using Engine.Renderer.Models;
using Shouldly;

namespace Engine.Tests.Animation;

public class AnimationAssetPreparationTests : IDisposable
{
    private readonly string _root=Path.Combine(Path.GetTempPath(),"animation-assets-"+Guid.NewGuid());
    public AnimationAssetPreparationTests() { Directory.CreateDirectory(Path.Combine(_root,"assets","models")); Directory.CreateDirectory(Path.Combine(_root,"assets","animations")); }
    public void Dispose() => Directory.Delete(_root,true);
    private string Setup(string clip="")
    {
        var model=Path.Combine(_root,"assets","models","actor.glb");
        File.Copy(Path.Combine(AppContext.BaseDirectory,"TestAssets","Animation","two-bones.glb"),model);
        using var importer=new AssimpModelImporter(); var data=importer.ImportSource(model)!.AnimationData!;
        var id=Guid.NewGuid(); var controller=new AnimationControllerDefinition { ModelPath="assets/models/actor.glb",EntryStateId=id,States=[new(id,"ExampleState",clip==""?data.Clips[0].Id:clip)] };
        AnimationControllerSerializer.TrySave(Path.Combine(_root,"assets","animations","actor.animcontroller"),controller,out var error).ShouldBeTrue(error); return model;
    }
    [Fact]
    public void PackagingDetectsAndRecooksExternalBufferEdits()
    {
        var folder=Path.Combine(_root,"assets","models");
        foreach(var file in new[]{"two-bones.gltf","two-bones.bin"})File.Copy(Path.Combine(AppContext.BaseDirectory,"TestAssets","Animation",file),Path.Combine(folder,file));
        var id=Guid.NewGuid(); var source=Path.Combine(folder,"two-bones.gltf");
        using(var importer=new AssimpModelImporter())
        {
            var clip=importer.ImportSource(source)!.AnimationData!.Clips[0].Id;
            AnimationControllerSerializer.TrySave(Path.Combine(_root,"assets","animations","actor.animcontroller"),
                new() { ModelPath="assets/models/two-bones.gltf",EntryStateId=id,States=[new(id,"start",clip)] },out _).ShouldBeTrue();
        }
        AnimationAssetPreparation.Prepare(_root,true).Success.ShouldBeTrue();
        var bin=Path.Combine(folder,"two-bones.bin"); var time=File.GetLastWriteTimeUtc(bin); var bytes=File.ReadAllBytes(bin); bytes[0]^=1;
        File.WriteAllBytes(bin,bytes); File.SetLastWriteTimeUtc(bin,time);
        AnimationAssetPreparation.Prepare(_root,false).Success.ShouldBeFalse();
        AnimationAssetPreparation.Prepare(_root,true).Success.ShouldBeTrue();
        File.Delete(bin); AnimationAssetPreparation.Prepare(_root,false).Success.ShouldBeFalse();
    }

    [Fact]
    public void InvalidUnreferencedControllerStopsPackaging()
    {
        File.WriteAllText(Path.Combine(_root,"assets","animations","broken.animcontroller"),"{}");
        var result=AnimationAssetPreparation.Prepare(_root,true); result.Success.ShouldBeFalse();
        result.Errors.ShouldContain(e=>e.Contains("assets/animations/broken.animcontroller"));
    }
    [Fact]
    public void MissingOrStaleMeshIsCookedBeforeValidation()
    {
        var model=Setup(); var mesh=model+".mesh";
        AnimationAssetPreparation.Prepare(_root,true).Success.ShouldBeTrue(); File.Exists(mesh).ShouldBeTrue();
        File.SetLastWriteTimeUtc(mesh,DateTime.UtcNow.AddHours(-1));
        AnimationAssetPreparation.Prepare(_root,true).Success.ShouldBeTrue(); File.GetLastWriteTimeUtc(mesh).ShouldBeGreaterThan(File.GetLastWriteTimeUtc(model));
    }
    [Fact]
    public void MissingClipNamesAssetAndState()
    {
        Setup("gone"); var result=AnimationAssetPreparation.Prepare(_root,true); result.Success.ShouldBeFalse();
        result.Errors.ShouldContain(e=>e.Contains("actor.animcontroller") && e.Contains("ExampleState") && e.Contains("gone"));
    }
    [Fact]
    public void SourceFreePreparedAssetsValidateWithoutAssimpImport()
    {
        var model=Setup(); AnimationAssetPreparation.Prepare(_root,true).Success.ShouldBeTrue(); File.Delete(model);
        var result=AnimationAssetPreparation.Prepare(_root,false); result.Success.ShouldBeTrue(string.Join('\n',result.Errors)); result.ControllersValidated.ShouldBe(1);
        AnimationAssetPreparation.Prepare(_root,true).Success.ShouldBeTrue();
    }
    [Fact]
    public void CancelledPreparationDoesNotReportSuccessfulPublish()
    {
        using var cancellation=new CancellationTokenSource(); cancellation.Cancel();
        AnimationAssetPreparation.Prepare(_root,true,cancellation.Token).Success.ShouldBeFalse();
    }
    [Fact]
    public void NoControllersPreservesCurrentPackaging() => AnimationAssetPreparation.Prepare(_root,true).Success.ShouldBeTrue();
}
