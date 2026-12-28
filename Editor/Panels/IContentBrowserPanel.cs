namespace Editor.Panels;

public interface IContentBrowserPanel
{
    void Init();
    void DrawContent();
    void RenderPopups();
    void SetRootDirectory(string rootDir);
}
