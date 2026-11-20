using Editor.Features.Components;
using Editor.Features.Scripting;
using Engine.Project;
using Engine.Scripting;
using Serilog;

namespace Editor.Panels;

public class ContentBrowserActions(
    IProjectContext projectContext,
    GameScriptWorkspace scriptWorkspace,
    IGameComponentFactory gameComponentFactory,
    global::Editor.Features.Animation.AnimationAssetSession? animationAssets=null)
{
    private static readonly ILogger Logger = Log.ForContext<ContentBrowserActions>();
    public void CreateAnimationController(string relativeModelPath,string directory)
    {
        var name=Path.GetFileNameWithoutExtension(relativeModelPath); var path=Path.Combine(directory,name+".animcontroller"); var suffix=1;
        while(File.Exists(path))path=Path.Combine(directory,name+"-"+suffix+++".animcontroller");
        animationAssets?.CreateForModel(relativeModelPath,path);
    }

    public async Task<(bool Success, string? Error)> CreateSystemAsync(string baseName)
    {
        if (projectContext.ScriptsDir is not { } scriptsDir)
            return (false, "Open a project first.");

        var className = GameSystemTemplates.ToClassName(baseName);
        var filePath = Path.Combine(scriptsDir, $"{className}.cs");
        if (File.Exists(filePath))
            return (false, "System file already exists.");

        await File.WriteAllTextAsync(filePath, GameSystemTemplates.Generate(className));
        Logger.Information("Created game system file {Path}", filePath);

        var (compiled, errors) = scriptWorkspace.TryCompileAllScripts();
        return compiled ? (true, null) : (false, string.Join('\n', errors.Take(5)));
    }

    public Task<(bool Success, string? Error)> CreateComponentAsync(string baseName) =>
        gameComponentFactory.CreateFileAsync(baseName);
}
