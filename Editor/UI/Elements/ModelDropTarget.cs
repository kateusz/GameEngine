using Editor.AssetPicker;
using Editor.Features.Models;
using Editor.UI.Drawers;
using Engine.Project;
using Engine.Renderer.Models;
using Serilog;

namespace Editor.UI.Elements;

/// <summary>
/// Model asset field: opens Asset Browser; Content Browser drop still supported.
/// </summary>
public class ModelDropTarget(AssetPathField assetPathField)
{
    private static readonly ILogger Logger = Log.ForContext(typeof(ModelDropTarget));
    private static readonly string[] SupportedExtensions = AssetKind.Model.Extensions;

    public static bool IsSupported(string path) =>
        DragDropDrawer.HasValidExtension(path, SupportedExtensions);

    public void Draw(
        string label,
        Action<string?, Model?> onModelChanged,
        EditorModelLoadService modelLoadService,
        string? currentModelPath = null, Func<bool>? isCurrent=null, Action? onRequest=null) =>
        assetPathField.Draw(
            label,
            AssetKind.Model,
            currentModelPath,
            relative =>
            {
                if(isCurrent?.Invoke()==false)return;
                onRequest?.Invoke();
                if (relative is null)
                {
                    onModelChanged(null, null);
                    return;
                }

                LoadModel(PathBuilder.Resolve(relative), modelLoadService, onModelChanged, relative,isCurrent);
            });

    private static void LoadModel(
        string absolutePath,
        EditorModelLoadService modelLoadService,
        Action<string?, Model?> onModelChanged,
        string? relativePath = null,Func<bool>? isCurrent=null)
    {
        var relative = relativePath ?? PathBuilder.ToAssetRelativePath(absolutePath);
        modelLoadService.Request(absolutePath, model =>
        {
            if(isCurrent?.Invoke()==false)return;
            if (model == null)
            {
                Logger.Warning("Failed to load model from {Path}", absolutePath);
                return;
            }

            onModelChanged(relative, model);
        },isCurrent:isCurrent);
    }
}
