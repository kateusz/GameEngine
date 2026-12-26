using System.Numerics;

namespace AshenMarch.assets.scripts;

/// <summary>Readable combat / bag / click rules. Engine-free so SelfCheck can run them.</summary>
public static class MarchRules
{
    public const int BagSize = 4;
    public const int HeroMaxHp = 8;
    public const int HeroBaseDamage = 2;
    public const int WeaponBonus = 4;
    public const int ArmorBonus = 2;
    public const int PotionHeal = 3;
    public const int EnemyMaxHp = 8;
    public const int EnemyDamage = 3;
    public const float HeroMoveSpeed = 4.2f;
    public const float EnemyMoveSpeed = 2.6f;
    public const float EnemyAggroRadius = 5.5f;
    public const float MeleeRange = 0.95f;
    public const float PickupRange = 0.7f;
    public const float ClickRadius = 0.7f;
    public const float ArriveRadius = 0.12f;
    public const float AttackInterval = 0.45f;
    public const float EnemyAttackInterval = 0.7f;
    public const float InvulnTime = 0.55f;

    public enum ClickKind
    {
        Ground,
        Enemy,
        Loot
    }

    public readonly record struct ClickTarget(ClickKind Kind, int EntityId, Vector2 Point);

    public readonly record struct Pickable(int EntityId, Vector2 Position);

    public static int WeaponDamage(int baseDamage, int weaponBonus) =>
        baseDamage + System.Math.Max(0, weaponBonus);

    public static int DamageTaken(int rawDamage, int armor) =>
        System.Math.Max(1, rawDamage - System.Math.Max(0, armor));

    public static int FirstFreeSlot(ReadOnlySpan<int> slots)
    {
        for (var i = 0; i < slots.Length; i++)
        {
            if (slots[i] == 0)
                return i;
        }

        return -1;
    }

    public static bool TryPickup(Span<int> slots, int itemId)
    {
        if (itemId == 0)
            return false;

        var index = FirstFreeSlot(slots);
        if (index < 0)
            return false;

        slots[index] = itemId;
        return true;
    }

    public static Vector2 VelocityToward(Vector2 from, Vector2 to, float speed, float arriveRadius)
    {
        var delta = to - from;
        var dist = delta.Length();
        if (dist <= arriveRadius || dist < 1e-5f)
            return Vector2.Zero;
        return delta / dist * speed;
    }

    /// <summary>Closest enemy or loot under the click, otherwise walk to the ground point.</summary>
    public static ClickTarget SelectClick(
        Vector2 click,
        ReadOnlySpan<Pickable> enemies,
        ReadOnlySpan<Pickable> loot,
        float clickRadius)
    {
        var bestKind = ClickKind.Ground;
        var bestId = 0;
        var bestDist = clickRadius;

        foreach (var enemy in enemies)
        {
            var dist = Vector2.Distance(click, enemy.Position);
            if (dist <= bestDist)
            {
                bestDist = dist;
                bestKind = ClickKind.Enemy;
                bestId = enemy.EntityId;
            }
        }

        foreach (var drop in loot)
        {
            var dist = Vector2.Distance(click, drop.Position);
            if (dist <= bestDist)
            {
                bestDist = dist;
                bestKind = ClickKind.Loot;
                bestId = drop.EntityId;
            }
        }

        return new ClickTarget(bestKind, bestId, click);
    }

    public static void Verify()
    {
        var unarmed = WeaponDamage(HeroBaseDamage, 0);
        var armed = WeaponDamage(HeroBaseDamage, WeaponBonus);
        if (armed <= unarmed)
            throw new InvalidOperationException("Weapon bonus must raise damage.");

        var nakedHit = DamageTaken(EnemyDamage, 0);
        var armoredHit = DamageTaken(EnemyDamage, ArmorBonus);
        if (armoredHit >= nakedHit)
            throw new InvalidOperationException("Armor bonus must reduce damage taken.");

        Span<int> bag = stackalloc int[BagSize];
        if (!TryPickup(bag, 11) || !TryPickup(bag, 12) || bag[0] != 11 || bag[1] != 12)
            throw new InvalidOperationException("Pickup must fill the first free bag slots.");
        bag[0] = 0;
        if (FirstFreeSlot(bag) != 0)
            throw new InvalidOperationException("First free slot should reuse an emptied pocket.");

        ReadOnlySpan<Pickable> enemies = [new Pickable(7, new Vector2(1f, 0f))];
        ReadOnlySpan<Pickable> loot = [new Pickable(9, new Vector2(1.4f, 0f))];
        var clickEnemy = SelectClick(new Vector2(1.05f, 0f), enemies, loot, ClickRadius);
        if (clickEnemy.Kind != ClickKind.Enemy || clickEnemy.EntityId != 7)
            throw new InvalidOperationException("Click nearer an enemy should select that enemy.");

        var clickLoot = SelectClick(new Vector2(1.45f, 0f), enemies, loot, ClickRadius);
        if (clickLoot.Kind != ClickKind.Loot || clickLoot.EntityId != 9)
            throw new InvalidOperationException("Click nearer loot should select that drop.");

        var clickGround = SelectClick(new Vector2(8f, 8f), enemies, loot, ClickRadius);
        if (clickGround.Kind != ClickKind.Ground)
            throw new InvalidOperationException("Click far from actors should walk to the ground.");
    }
}
