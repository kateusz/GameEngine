using Engine.Animation.Assets;
using Engine.Animation.Controllers;
using Engine.Renderer.Models.RuntimeMesh;

namespace Engine.Animation.Packaging;

/// <summary>Shared CPU-only packaging gate for all controllers, including assets not referenced by a scene.</summary>
public static class AnimationAssetPreparation
{
    public static AnimationAssetPreparationResult Prepare(string projectRoot,bool cookModels,CancellationToken cancellationToken=default)
    {
        var errors=new List<string>(); var validated=0;
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            var root=Path.GetFullPath(projectRoot); var assets=Path.Combine(root,"assets");
            if(!Directory.Exists(assets))return new(true,[],0);
            var comparison=OperatingSystem.IsWindows()?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal;
            var models=new Dictionary<string,AnimatedModelData?>(OperatingSystem.IsWindows()?StringComparer.OrdinalIgnoreCase:StringComparer.Ordinal);
            foreach(var controller in Directory.EnumerateFiles(assets,"*",SearchOption.AllDirectories)
                .Where(f=>Path.GetExtension(f).Equals(".animcontroller",StringComparison.OrdinalIgnoreCase)).Order(StringComparer.Ordinal))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var relative=Path.GetRelativePath(root,controller).Replace('\\','/');
                try
                {
                    if(!AnimationControllerSerializer.TryLoad(controller,out var definition,out var error)) { errors.Add($"{relative}: {error}"); continue; }
                    var modelKey=definition!.ModelPath.Replace('\\','/'); if(modelKey.StartsWith("assets/",StringComparison.OrdinalIgnoreCase))modelKey=modelKey[7..];
                    var source=Path.GetFullPath(Path.Combine(assets,modelKey));
                    if(!source.StartsWith(assets+Path.DirectorySeparatorChar,comparison)) { errors.Add($"{relative}: model must be inside project assets."); continue; }
                    if(!models.TryGetValue(source,out var model))
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        if(cookModels && File.Exists(source) && !RuntimeMeshBuilder.TryEnsureUpToDate(source))
                        { errors.Add($"{relative}: failed to prepare model '{definition.ModelPath}'."); models[source]=null; continue; }
                        var mesh=RuntimeMeshPaths.SiblingPath(source);
                        if(!File.Exists(mesh) || new FileInfo(mesh).Length>RuntimeMeshFormat.MaxFileBytes)
                        { errors.Add($"{relative}: missing or oversized runtime mesh for '{definition.ModelPath}'."); models[source]=null; continue; }
                        var bytes=File.ReadAllBytes(mesh);
                        if(!RuntimeMeshReader.TryReadStamp(bytes,out var stamp) || stamp.ImporterVersion!=RuntimeMeshFormat.ImporterVersion
                            || stamp.PostProcessFlags!=RuntimeMeshFormat.AssimpPostProcessFlags || !RuntimeMeshReader.TryRead(bytes,out var decoded))
                        { errors.Add($"{relative}: invalid or outdated runtime mesh for '{definition.ModelPath}'; reimport the source model."); models[source]=null; continue; }
                        if(File.Exists(source) && (stamp.SourceSize!=(ulong)new FileInfo(source).Length || File.GetLastWriteTimeUtc(mesh)<File.GetLastWriteTimeUtc(source)))
                        { errors.Add($"{relative}: stale runtime mesh for '{definition.ModelPath}'; cook model dependencies first."); models[source]=null; continue; }
                        model=decoded!.AnimationData; models[source]=model;
                    }
                    if(model is null) { errors.Add($"{relative}: '{definition.ModelPath}' has no valid skeletal animation data."); continue; }
                    var validation=AnimationControllerValidator.Validate(definition,model);
                    if(validation.Count>0)errors.AddRange(validation.Select(e=>$"{relative}: {e}")); else validated++;
                }
                catch(Exception e) when(e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
                { errors.Add($"{relative}: {e.Message}"); }
            }
            cancellationToken.ThrowIfCancellationRequested();
        }
        catch(OperationCanceledException) { errors.Add("Animation asset preparation was cancelled."); }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or ArgumentException) { errors.Add(e.Message); }
        return new(errors.Count==0,errors.AsReadOnly(),validated);
    }
}
