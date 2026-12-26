using ECS;

namespace AshenMarch.assets.scripts;

/// <summary>Pooled ground drop. Item id in the bag is this entity's id.</summary>
[SerializableComponent]
public class LootComponent : IGameComponent
{
    public const int Weapon = 0;
    public const int Armor = 1;
    public const int Potion = 2;

    public bool Active { get; set; }
    public int Kind { get; set; }
    public int Bonus { get; set; }
    public float SpawnX { get; set; }
    public float SpawnY { get; set; }
    public bool StartsActive { get; set; }

    public IComponent Clone() => new LootComponent
    {
        Active = Active,
        Kind = Kind,
        Bonus = Bonus,
        SpawnX = SpawnX,
        SpawnY = SpawnY,
        StartsActive = StartsActive
    };
}
