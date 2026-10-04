using Editor.Platform;
using Editor.UI.Drawers;
using Engine.Core;
using Engine.Renderer.Textures;

namespace Editor.UI.Elements;

/// <summary>
/// Drag-and-drop target for texture files (.png, .jpg) from the content browser.
/// On Windows, clicking opens a native file dialog.
/// </summary>
public static class TextureDropTarget
{
    private static readonly string[] SupportedExtensions = [".png", ".jpg"];
    private const string FileFilter = "Images (*.png;*.jpg)|*.png;*.jpg|All files (*.*)|*.*";

    /// <summary>
    /// Draws a drag-and-drop target button for textures.
    /// </summary>
    /// <param name="label">Label to display for the property</param>
    /// <param name="onTexturePathChanged">Callback invoked with an asset-relative path when a texture is dropped</param>
    /// <param name="textureFactory">Texture factory for creating textures</param>
    /// <param name="currentTexturePath">Currently assigned texture path (can be null)</param>
    public static void Draw(string label, Action<string> onTexturePathChanged, ITextureFactory textureFactory, string? currentTexturePath = null)
    {
        UIPropertyRenderer.DrawPropertyRow(label, () =>
        {
            var buttonLabel = !string.IsNullOrEmpty(currentTexturePath)
                ? Path.GetFileName(currentTexturePath)
                : FilePicker.IsAvailable ? "Open..." : "Drop texture here";

            if (ButtonDrawer.DrawFullWidthButton(buttonLabel) && FilePicker.IsAvailable)
            {
                string? initial = null;
                try
                {
                    initial = !string.IsNullOrEmpty(currentTexturePath)
                        ? PathBuilder.Resolve(currentTexturePath)
                        : PathBuilder.AssetsPath;
                }
                catch (InvalidOperationException)
                {
                    initial = Environment.CurrentDirectory;
                }

                var picked = FilePicker.PickFile("Open Texture", FileFilter, initial);
                if (!string.IsNullOrEmpty(picked)
                    && DragDropDrawer.HasValidExtension(picked, SupportedExtensions))
                {
                    onTexturePathChanged(PathBuilder.ToAssetRelativePath(picked));
                }
            }

            DragDropDrawer.HandleFileDropTarget(
                DragDropDrawer.ContentBrowserItemPayload,
                path =>
                {
                    var texturePath = PathBuilder.Resolve(path);
                    return DragDropDrawer.IsValidFile(texturePath, SupportedExtensions);
                },
                path =>
                {
                    var texturePath = PathBuilder.Resolve(path);
                    textureFactory.Create(texturePath);
                    onTexturePathChanged(PathBuilder.ToAssetRelativePath(path));
                });
        });
    }
}
