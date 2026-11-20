using System.Numerics;
using System.Runtime.InteropServices;
using Engine.Animation.Assets;
using Engine.Renderer.Buffers;
using Engine.Renderer.Shaders;

namespace Engine.Renderer.Meshes;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct SkinVertex(int Joint0, int Joint1, int Joint2, int Joint3, Vector4 Weights)
{
    public static BufferLayout Layout { get; } = new([
        new BufferElement(ShaderDataType.Int4,"a_Joints"), new BufferElement(ShaderDataType.Float4,"a_Weights")]);

    public static SkinVertex From(JointInfluence value) => new(Index(value.Joint0,value.Weights.X), Index(value.Joint1,value.Weights.Y),
        Index(value.Joint2,value.Weights.Z),Index(value.Joint3,value.Weights.W),value.Weights);

    private static int Index(uint index,float weight)
    {
        if (weight==0) return 0;
        if (index>=SkinBinding.MaxJoints || !float.IsFinite(weight) || weight<0) throw new ArgumentException("Invalid GPU skin influence.");
        return (int)index;
    }
}
