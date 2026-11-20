using System.Numerics;
using Engine.Renderer.Meshes;
using Engine.Renderer.Shaders;

namespace Engine.Renderer.Pipeline;

internal sealed partial class Graphics3D
{
    private IShader _skinnedModel=null!, _skinnedDepth=null!, _skinnedPointDepth=null!, _skinnedEmissive=null!;
    private SkinPaletteBuffer _skinPalette=null!;
    private IShader? _shadowSurfaceShader;
    private Matrix4x4 _skinShadowViewProjection=Matrix4x4.Identity;
    private Vector3 _skinPointLightPosition;
    private float _skinPointLightRange;

    private void InitializeSkinning()
    {
        _skinPalette=new(rendererApi);
        _skinnedModel=shaderFactory.Create(ShaderId.SkinnedModel); _skinnedDepth=shaderFactory.Create(ShaderId.SkinnedDepth);
        _skinnedPointDepth=shaderFactory.Create(ShaderId.SkinnedPointDepth); _skinnedEmissive=shaderFactory.Create(ShaderId.SkinnedEmissive);
        _skinnedModel.SetInt("u_DiffuseMap",0); _skinnedModel.SetInt("u_MetallicRoughnessMap",1); _skinnedModel.SetInt("u_NormalMap",2);
        _skinnedModel.SetInt("u_OcclusionMap",OcclusionMapSlot); _skinnedModel.SetInt("u_ShadowMap",ShadowMapSlot);
        _skinnedModel.SetInt("u_Irradiance",IrradianceSlot); _skinnedModel.SetInt("u_Prefilter",PrefilterSlot); _skinnedModel.SetInt("u_BrdfLut",BrdfLutSlot);
        for (var i=0;i<LightingMath.MaxPointLights;i++) _skinnedModel.SetInt(PointShadowMapUniforms[i],PointShadowSlot+i);
        foreach (var uniform in new[]{"u_DiffuseUvScale","u_MetallicRoughnessUvScale","u_NormalUvScale","u_OcclusionUvScale"}) _skinnedModel.SetFloat2(uniform,Vector2.One);
        foreach (var shader in new[]{_skinnedDepth,_skinnedPointDepth})
        {
            shader.SetInt("u_DiffuseMap",0); shader.SetFloat2("u_DiffuseUvScale",Vector2.One);
        }
        _skinnedEmissive.SetInt("u_EmissiveMap",0); _skinnedEmissive.SetFloat2("u_EmissiveUvScale",Vector2.One);
    }

    public void DrawSkinnedMesh(in SkinnedMeshDraw draw)
    {
        if (!draw.Mesh.IsSkinned) throw new ArgumentException("DrawSkinnedMesh requires a mesh with a skin vertex stream.");
        _skinPalette.Upload(draw.Palette.Span); _skinPalette.Bind();
        var shader=_shadowPass ? (_pointShadowPass ? _skinnedPointDepth : _skinnedDepth) : _skinnedModel;
        if (_shadowPass)
        {
            shader.SetMat4("u_ViewProjection",_skinShadowViewProjection);
            if (_pointShadowPass)
            {
                shader.SetFloat3("u_LightPosition",_skinPointLightPosition); shader.SetFloat("u_LightRange",_skinPointLightRange);
            }
            ApplyShadowSurface(shader,draw.Mesh);
        }
        else
        {
            BeginColorDraw(shader); SetDrawCulling(!draw.Mesh.DoubleSided);
            var material=new MeshDrawInstance { Tint=draw.Tint,Metallic=draw.Metallic,Roughness=draw.Roughness,Ao=draw.Ao,Emissive=draw.Emissive };
            UploadModelMaterial(draw.Mesh,material,shader);
            BindModelTexture(draw.Mesh.DiffuseTexture,0,"u_DiffuseUvScale",shader);
            BindModelTexture(draw.Mesh.MetallicRoughnessTexture,1,"u_MetallicRoughnessUvScale",shader);
            BindModelTexture(draw.Mesh.NormalTexture,2,"u_NormalUvScale",shader);
            BindModelTexture(draw.Mesh.OcclusionTexture,OcclusionMapSlot,"u_OcclusionUvScale",shader);
        }
        UploadSkinnedDraw(shader,draw);
        if (!_shadowPass) DrawSkinnedEmissive(draw);
        if (!_shadowPass && !_colorPass) { shader.Unbind(); RestoreDrawCulling(); }
    }

    private void UploadSkinnedDraw(IShader shader,in SkinnedMeshDraw draw)
    {
        shader.SetMat4("u_Model",draw.World); shader.SetMat4("u_RigidMeshToModel",draw.RigidMeshToModel);
        if (!_shadowPass) { shader.SetMat4("u_NormalMatrix",ComputeNormalMatrix(draw.World)); shader.SetInt("u_EntityID",draw.EntityId); }
        draw.Mesh.BindLevel(0);
        rendererApi.DrawIndexed(draw.Mesh.GetVertexArray(),(uint)draw.Mesh.IndexCountAt(0));
        RecordDraw(draw.Mesh,1,false);
    }

    private void DrawSkinnedEmissive(in SkinnedMeshDraw draw)
    {
        var mesh=draw.Mesh; var factor=mesh.EmissiveFactor;
        if (mesh.EmissiveTexture is null || factor.X<=0 && factor.Y<=0 && factor.Z<=0) return;
        var state=rendererApi.CaptureState();
        rendererApi.SetBlend(true); rendererApi.SetAdditiveBlend(true); rendererApi.SetDepthWrite(false);
        try
        {
            BindColorShader(_skinnedEmissive);
            _skinnedEmissive.SetFloat3("u_Emissive",factor); SetMapUvScale(_skinnedEmissive,"u_EmissiveUvScale",mesh.EmissiveTexture);
            mesh.EmissiveTexture.Bind(0); UploadSkinnedDraw(_skinnedEmissive,draw);
        }
        finally
        {
            rendererApi.SetAdditiveBlend(false); rendererApi.RestoreState(state);
        }
    }
}
