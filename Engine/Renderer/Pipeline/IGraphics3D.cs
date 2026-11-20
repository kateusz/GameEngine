using System.Numerics;
using Engine.Renderer.Meshes;
using Engine.Renderer.Textures;

namespace Engine.Renderer.Pipeline;

public interface IGraphics3D : IGraphics
{
    void BeginScene(in SceneView view);
    void EndScene();
    void DrawCube(Matrix4x4 transform, Vector4 color, int entityId = -1, Texture2D? texture = null,
        float tilingFactor = 1.0f, float metallic = 0f, float roughness = 0.5f, float ao = 1f,
        Vector3 emissive = default);
    void DrawMesh(Matrix4x4 transform, Mesh mesh, Vector4 tint, int entityId = -1,
        float metallic = 0f, float roughness = 0.5f, float ao = 1f, Vector3 emissive = default);

    /// <summary>
    /// One draw for every entry. Callers group by mesh and by tint / metallic / roughness / AO / emissive.
    /// </summary>
    void DrawMeshInstances(Mesh mesh, ReadOnlySpan<MeshDrawInstance> instances, int level = 0);
    void DrawSkinnedMesh(in SkinnedMeshDraw draw) => throw new NotSupportedException("This graphics implementation does not support skinning.");
    void SetAmbientLight(Vector3 color, float strength);
    void SetDirectionalLight(Vector3 direction, Vector3 color);
    void SetPointLights(ReadOnlySpan<PointLightData> lights);
    void BeginShadowPass(Matrix4x4 lightViewProjection);
    void BeginShadowCascade(Matrix4x4 lightViewProjection, int cascade);
    void EndShadowPass();
    void SetDirectionalShadow(Matrix4x4 lightViewProjection, bool enabled);
    void SetFarDirectionalShadow(Matrix4x4 lightViewProjection);
    void SetShadowQuality(ShadowQuality quality);
    ShadowQuality ShadowQuality { get; }
    bool BeginPointShadowFace(
        int lightIndex, int entityId, int face,
        Matrix4x4 viewProjection, Vector3 lightPosition, float range);
    bool UseCachedPointShadow(int lightIndex, int entityId);
    void EndPointShadowFace();
    void SetSkybox(string? path);
    void DrawSkybox(Matrix4x4 skyViewProjection);
    void ResetStats();
    /// <summary>Binds the host-owned shadow map store for the current frame (null = fallback).</summary>
    void BindShadowMapStore(ShadowMapStore? store) { }
    /// <summary>Retires fallback scene-owned shadow backing while the graphics context is current.</summary>
    void ReleaseSceneResources() { }
    /// <summary>Returns true when scene identity changed (host should retire its own shadow maps).</summary>
    bool ActivateScene(object identity) => false;
    Statistics GetStats();
}

public readonly struct MeshDrawInstance
{
    public Matrix4x4 Transform { get; init; }
    public int EntityId { get; init; }
    public Vector4 Tint { get; init; }
    public float Metallic { get; init; }
    public float Roughness { get; init; }
    public float Ao { get; init; }
    public Vector3 Emissive { get; init; }
}
