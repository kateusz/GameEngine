using ECS;

namespace AshenMarch.assets.scripts;

/// <summary>Session state and tunables for the Ashen March slice. Lives on the Game entity.</summary>
[SerializableComponent]
public class MarchGameComponent : IGameComponent
{
    public const int Playing = 0;
    public const int Dead = 1;

    public int Phase { get; set; } = Playing;

    public float CameraOrthoSize { get; set; } = 6f;

    public IComponent Clone() => new MarchGameComponent
    {
        Phase = Phase,
        CameraOrthoSize = CameraOrthoSize
    };
}
