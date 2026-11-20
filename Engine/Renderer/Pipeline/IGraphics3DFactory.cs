namespace Engine.Renderer.Pipeline;

public interface IGraphics3DFactory
{
    /// <summary>Creates initialized host state on the graphics thread; shared assets remain factory-owned.</summary>
    IGraphics3D Create();
}
