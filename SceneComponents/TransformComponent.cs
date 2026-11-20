using System.Numerics;
using System.Text.Json.Serialization;
using ECS;
using Math;
using SceneComponents.Physics;

namespace SceneComponents;

public class TransformComponent : IComponent
{
    private Vector3 _translation;
    private Vector3 _rotation;
    private Vector3 _scale;

    private Matrix4x4 _cachedTransform;
    private bool _isDirty = true;

    private Matrix4x4 _cachedWorldTransform = Matrix4x4.Identity;
    private Matrix4x4 _cachedParentWorld;
    private bool _worldDirty = true;

    public Vector3 Translation
    {
        get => _translation;
        set
        {
            if (_translation == value)
                return;
            _translation = value;
            _isDirty = true;
            _worldDirty = true;
        }
    }

    public Vector3 Rotation
    {
        get => _rotation;
        set
        {
            if (_rotation == value)
                return;
            _rotation = value;
            _isDirty = true;
            _worldDirty = true;
        }
    }

    public Vector3 Scale
    {
        get => _scale;
        set
        {
            if (_scale == value)
                return;
            _scale = value;
            _isDirty = true;
            _worldDirty = true;
            PhysicsBodyRevision.Bump();
        }
    }

    /// <summary>Local render visibility. Default true. Cascades via EffectiveVisible.</summary>
    public bool Visible { get; set; } = true;

    /// <summary>Runtime cache from the hierarchy walk. Not serialized.</summary>
    [JsonIgnore]
    public bool EffectiveVisible { get; set; } = true;

    public TransformComponent()
    {
        _translation = Vector3.Zero;
        _rotation = Vector3.Zero;
        _scale = Vector3.One;
    }

    public TransformComponent(Vector3 translation, Vector3 rotation, Vector3 scale)
    {
        _translation = translation;
        _rotation = rotation;
        _scale = scale;
    }

    /// <summary>Local TRS matrix (relative to parent, or world if root).</summary>
    public Matrix4x4 GetTransform()
    {
        if (_isDirty)
        {
            // Convert Euler angles to Quaternion
            var quaternion = MathHelpers.QuaternionFromEuler(_rotation);

            // Convert Quaternion to Matrix4x4
            var rotation = MathHelpers.MatrixFromQuaternion(quaternion);
            var translation = Matrix4x4.CreateTranslation(_translation);
            var scale = Matrix4x4.CreateScale(_scale);
            _cachedTransform = scale * rotation * translation;
            _isDirty = false;
        }

        return _cachedTransform;
    }

    /// <summary>Cached world matrix. Written by UpdateWorldTransforms.</summary>
    public Matrix4x4 GetWorldTransform() => _cachedWorldTransform;

    public void SetWorldTransform(Matrix4x4 world)
    {
        _cachedWorldTransform = world;
        // A direct write must not make the next hierarchy update reuse an unrelated world.
        _worldDirty = true;
    }

    /// <summary>Reuses the world matrix until local TRS or the parent's world matrix changes.</summary>
    public Matrix4x4 UpdateWorldTransform(in Matrix4x4 parentWorld)
    {
        if (!_worldDirty && _cachedParentWorld == parentWorld)
            return _cachedWorldTransform;

        _cachedWorldTransform = GetTransform() * parentWorld;
        _cachedParentWorld = parentWorld;
        _worldDirty = false;
        return _cachedWorldTransform;
    }

    public IComponent Clone()
    {
        return new TransformComponent(_translation, _rotation, _scale) { Visible = Visible };
    }
}
