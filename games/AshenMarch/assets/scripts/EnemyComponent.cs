using ECS;

namespace AshenMarch.assets.scripts;

/// <summary>Pooled dungeon foe. Dead bodies park off-screen until restart.</summary>
[SerializableComponent]
public class EnemyComponent : IGameComponent
{
    public int Hp { get; set; } = MarchRules.EnemyMaxHp;
    public int MaxHp { get; set; } = MarchRules.EnemyMaxHp;
    public bool Alive { get; set; }
    public float AggroRadius { get; set; } = MarchRules.EnemyAggroRadius;
    public int Damage { get; set; } = MarchRules.EnemyDamage;
    public float MoveSpeed { get; set; } = MarchRules.EnemyMoveSpeed;
    public float AttackCooldown { get; set; }
    public float SpawnX { get; set; }
    public float SpawnY { get; set; }
    public bool StartsAlive { get; set; }

    public IComponent Clone() => new EnemyComponent
    {
        Hp = Hp,
        MaxHp = MaxHp,
        Alive = Alive,
        AggroRadius = AggroRadius,
        Damage = Damage,
        MoveSpeed = MoveSpeed,
        AttackCooldown = AttackCooldown,
        SpawnX = SpawnX,
        SpawnY = SpawnY,
        StartsAlive = StartsAlive
    };
}
