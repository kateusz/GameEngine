using System.Numerics;
using Engine.Renderer.Meshes;

namespace Engine.Renderer;

public readonly record struct SkinnedMeshDraw(Mesh Mesh, Matrix4x4 World, Matrix4x4 RigidMeshToModel,
    ReadOnlyMemory<Matrix4x4> Palette, Vector4 Tint, int EntityId=-1,
    float Metallic=0, float Roughness=.5f, float Ao=1, Vector3 Emissive=default);
