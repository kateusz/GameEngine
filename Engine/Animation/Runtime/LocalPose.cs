using System.Numerics;

namespace Engine.Animation.Runtime;

public readonly record struct LocalPose(Vector3 Translation, Quaternion Rotation, Vector3 Scale)
{
    public Matrix4x4 ToMatrix() => Matrix4x4.CreateScale(Scale) * Matrix4x4.CreateFromQuaternion(Rotation) * Matrix4x4.CreateTranslation(Translation);
}
