using System.Numerics;
using ECS;

namespace AshenMarch.assets.scripts;

/// <summary>Player combat, click orders, and the four-slot bag. Lives on the Player entity.</summary>
[SerializableComponent]
public class HeroComponent : IGameComponent
{
    public int Hp { get; set; } = MarchRules.HeroMaxHp;
    public int MaxHp { get; set; } = MarchRules.HeroMaxHp;
    public int BaseDamage { get; set; } = MarchRules.HeroBaseDamage;
    public int Armor { get; set; }

    public bool HasMoveTarget { get; set; }
    public Vector2 MoveTarget { get; set; }
    public int AttackTargetId { get; set; }
    public int LootTargetId { get; set; }
    public float AttackCooldown { get; set; }
    public float InvulnTimer { get; set; }

    public int Slot0 { get; set; }
    public int Slot1 { get; set; }
    public int Slot2 { get; set; }
    public int Slot3 { get; set; }
    public int EquippedWeaponId { get; set; }
    public int EquippedArmorId { get; set; }

    public float SpawnX { get; set; } = -6f;
    public float SpawnY { get; set; } = -4f;
    public float MoveSpeed { get; set; } = MarchRules.HeroMoveSpeed;

    public int GetSlot(int index) => index switch
    {
        0 => Slot0,
        1 => Slot1,
        2 => Slot2,
        3 => Slot3,
        _ => 0
    };

    public void SetSlot(int index, int itemId)
    {
        switch (index)
        {
            case 0: Slot0 = itemId; break;
            case 1: Slot1 = itemId; break;
            case 2: Slot2 = itemId; break;
            case 3: Slot3 = itemId; break;
        }
    }

    public IComponent Clone() => new HeroComponent
    {
        Hp = Hp,
        MaxHp = MaxHp,
        BaseDamage = BaseDamage,
        Armor = Armor,
        HasMoveTarget = HasMoveTarget,
        MoveTarget = MoveTarget,
        AttackTargetId = AttackTargetId,
        LootTargetId = LootTargetId,
        AttackCooldown = AttackCooldown,
        InvulnTimer = InvulnTimer,
        Slot0 = Slot0,
        Slot1 = Slot1,
        Slot2 = Slot2,
        Slot3 = Slot3,
        EquippedWeaponId = EquippedWeaponId,
        EquippedArmorId = EquippedArmorId,
        SpawnX = SpawnX,
        SpawnY = SpawnY,
        MoveSpeed = MoveSpeed
    };
}
