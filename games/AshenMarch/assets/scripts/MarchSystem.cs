using System.Numerics;
using ECS;
using ECS.Systems;
using Input;
using SceneComponents;
using SceneComponents.Camera;
using SceneComponents.Physics;
using SceneComponents.Rendering;
using Scripting;

namespace AshenMarch.assets.scripts;

/// <summary>
/// Click-to-move ARPG slice: LMB orders, physics sliding, melee, bag, camera HUD.
/// Pooled enemies and loot are pre-placed; scripts never spawn or destroy entities.
/// </summary>
[Register(typeof(IGameSystem))]
public class MarchSystem(
    Context context,
    IKeyboardInput keyboard,
    IMouseInput mouse,
    ICameraQueries cameraQueries,
    IPhysicsContacts contacts) : IGameSystem
{
    private static readonly Vector2 Graveyard = new(1000f, 1000f);
    private static readonly Vector4 Hidden = Vector4.Zero;
    private static readonly Vector4 White = Vector4.One;
    private static readonly Vector4 HitFlash = new(1f, 0.4f, 0.35f, 1f);
    private static readonly Vector4 EquippedTint = new(1f, 0.92f, 0.45f, 1f);

    public int Priority => 115;

    public void OnInit()
    {
        MarchRules.Verify();
        Console.WriteLine("Ashen March: LMB move/attack/loot, 1-4 equip, R restart.");
    }

    public void OnShutdown() { }

    public void OnUpdate(TimeSpan deltaTime)
    {
        contacts.DrainContacts();

        var game = FindGame();
        var player = context.GetByName("Player");
        if (game == null ||
            !player.TryGetComponent<HeroComponent>(out var hero) ||
            !player.TryGetComponent<TransformComponent>(out var playerTransform))
            return;

        var dt = (float)deltaTime.TotalSeconds;
        if (dt > 0.05f)
            dt = 0.05f;

        var playerPos = Pos(playerTransform);

        if (game.Phase == MarchGameComponent.Dead)
        {
            StopBody(player);
            StopAllEnemies();
            if (keyboard.WasKeyPressed(KeyCodes.R))
            {
                Restart(game, player, hero);
                playerPos = new Vector2(hero.SpawnX, hero.SpawnY);
            }
            FollowCamera(playerPos);
            SyncHud(hero, game, playerPos);
            return;
        }

        TickTimers(hero, dt);
        HandleEquipKeys(hero);
        HandleClick(hero, playerPos);
        MoveHero(hero, player, playerPos);
        UpdateEnemies(hero, player, playerPos, dt);
        ResolveHeroAttack(hero, playerPos);
        TryPickupLoot(hero, playerPos);

        if (hero.Hp <= 0)
        {
            hero.Hp = 0;
            game.Phase = MarchGameComponent.Dead;
            hero.HasMoveTarget = false;
            hero.AttackTargetId = 0;
            hero.LootTargetId = 0;
            StopBody(player);
            StopAllEnemies();
            Console.WriteLine("You fell. Press R to restart.");
        }

        FollowCamera(playerPos);
        SyncHud(hero, game, playerPos);
        SyncActorVisuals(hero, game);
    }

    private MarchGameComponent? FindGame()
    {
        foreach (var (_, game) in context.View<MarchGameComponent>())
            return game;
        return null;
    }

    private static void TickTimers(HeroComponent hero, float dt)
    {
        if (hero.AttackCooldown > 0f)
            hero.AttackCooldown -= dt;
        if (hero.InvulnTimer > 0f)
            hero.InvulnTimer -= dt;
    }

    private void HandleEquipKeys(HeroComponent hero)
    {
        if (keyboard.WasKeyPressed(KeyCodes.D1))
            EquipSlot(hero, 0);
        if (keyboard.WasKeyPressed(KeyCodes.D2))
            EquipSlot(hero, 1);
        if (keyboard.WasKeyPressed(KeyCodes.D3))
            EquipSlot(hero, 2);
        if (keyboard.WasKeyPressed(KeyCodes.D4))
            EquipSlot(hero, 3);
    }

    private void EquipSlot(HeroComponent hero, int index)
    {
        var itemId = hero.GetSlot(index);
        if (itemId == 0 || !TryLoot(itemId, out var loot))
            return;

        if (loot.Kind == LootComponent.Potion)
        {
            hero.Hp = System.Math.Min(hero.MaxHp, hero.Hp + System.Math.Max(1, loot.Bonus));
            hero.SetSlot(index, 0);
            if (hero.EquippedWeaponId == itemId)
                hero.EquippedWeaponId = 0;
            if (hero.EquippedArmorId == itemId)
                hero.EquippedArmorId = 0;
            Console.WriteLine($"Drank a draught. HP {hero.Hp}/{hero.MaxHp}");
            return;
        }

        if (loot.Kind == LootComponent.Weapon)
        {
            hero.EquippedWeaponId = itemId;
            Console.WriteLine($"Equipped weapon (+{loot.Bonus} damage).");
        }
        else if (loot.Kind == LootComponent.Armor)
        {
            hero.EquippedArmorId = itemId;
            hero.Armor = loot.Bonus;
            Console.WriteLine($"Equipped armor (+{loot.Bonus} armor).");
        }
    }

    private void HandleClick(HeroComponent hero, Vector2 playerPos)
    {
        var world = cameraQueries.ScreenToWorld2D(mouse.Position);
        if (world is not { } click)
            return;

        var pressed = mouse.WasButtonPressed(MouseButtons.Left);
        var held = mouse.IsButtonDown(MouseButtons.Left);
        if (!pressed && !held)
            return;

        if (pressed)
        {
            var enemies = CollectAliveEnemies();
            var loot = CollectActiveLoot();
            var target = MarchRules.SelectClick(click, enemies, loot, MarchRules.ClickRadius);
            hero.AttackTargetId = target.Kind == MarchRules.ClickKind.Enemy ? target.EntityId : 0;
            hero.LootTargetId = target.Kind == MarchRules.ClickKind.Loot ? target.EntityId : 0;
            hero.HasMoveTarget = true;
            hero.MoveTarget = target.Kind == MarchRules.ClickKind.Ground
                ? click
                : TargetPoint(target, playerPos);
            return;
        }

        // Hold-to-steer only while walking the ground, like a click-to-move ARPG.
        if (hero.AttackTargetId == 0 && hero.LootTargetId == 0)
        {
            hero.HasMoveTarget = true;
            hero.MoveTarget = click;
        }
    }

    private Vector2 TargetPoint(MarchRules.ClickTarget target, Vector2 fallback)
    {
        if (target.EntityId != 0 && context.Contains(target.EntityId) &&
            context.GetById(target.EntityId).TryGetComponent<TransformComponent>(out var transform))
            return Pos(transform);
        return fallback;
    }

    private void MoveHero(HeroComponent hero, Entity player, Vector2 playerPos)
    {
        if (hero.AttackTargetId != 0)
        {
            if (!TryLiveEnemy(hero.AttackTargetId, out var enemyEntity, out _))
            {
                hero.AttackTargetId = 0;
            }
            else if (enemyEntity.TryGetComponent<TransformComponent>(out var enemyTransform))
            {
                hero.HasMoveTarget = true;
                hero.MoveTarget = Pos(enemyTransform);
            }
        }
        else if (hero.LootTargetId != 0)
        {
            if (!TryActiveLoot(hero.LootTargetId, out var lootEntity) ||
                !lootEntity.TryGetComponent<TransformComponent>(out var lootTransform))
            {
                hero.LootTargetId = 0;
            }
            else
            {
                hero.HasMoveTarget = true;
                hero.MoveTarget = Pos(lootTransform);
            }
        }

        var arrive = hero.AttackTargetId != 0 ? MarchRules.MeleeRange * 0.85f
            : hero.LootTargetId != 0 ? MarchRules.PickupRange * 0.7f
            : MarchRules.ArriveRadius;

        var velocity = hero.HasMoveTarget
            ? MarchRules.VelocityToward(playerPos, hero.MoveTarget, hero.MoveSpeed, arrive)
            : Vector2.Zero;

        if (velocity == Vector2.Zero && hero.AttackTargetId == 0 && hero.LootTargetId == 0)
            hero.HasMoveTarget = false;

        if (player.TryGetComponent<RigidBody2DComponent>(out var body))
            body.Velocity = velocity;
    }

    private void UpdateEnemies(HeroComponent hero, Entity player, Vector2 playerPos, float dt)
    {
        foreach (var (entity, enemy) in context.View<EnemyComponent>())
        {
            if (enemy.AttackCooldown > 0f)
                enemy.AttackCooldown -= dt;

            if (!enemy.Alive || !entity.TryGetComponent<TransformComponent>(out var transform))
            {
                StopBody(entity);
                continue;
            }

            var pos = Pos(transform);
            var toPlayer = playerPos - pos;
            var dist = toPlayer.Length();
            var chasing = dist <= enemy.AggroRadius;

            if (entity.TryGetComponent<RigidBody2DComponent>(out var body))
            {
                body.Velocity = chasing
                    ? MarchRules.VelocityToward(pos, playerPos, enemy.MoveSpeed, MarchRules.MeleeRange * 0.8f)
                    : Vector2.Zero;
            }

            if (chasing && dist <= MarchRules.MeleeRange && enemy.AttackCooldown <= 0f && hero.InvulnTimer <= 0f)
            {
                var taken = MarchRules.DamageTaken(enemy.Damage, CurrentArmor(hero));
                hero.Hp -= taken;
                hero.InvulnTimer = MarchRules.InvulnTime;
                enemy.AttackCooldown = MarchRules.EnemyAttackInterval;
                Console.WriteLine($"Hit for {taken}. HP {System.Math.Max(hero.Hp, 0)}/{hero.MaxHp}");
            }
        }
    }

    private void ResolveHeroAttack(HeroComponent hero, Vector2 playerPos)
    {
        if (hero.AttackTargetId == 0 || hero.AttackCooldown > 0f)
            return;
        if (!TryLiveEnemy(hero.AttackTargetId, out var entity, out var enemy))
        {
            hero.AttackTargetId = 0;
            return;
        }

        if (!entity.TryGetComponent<TransformComponent>(out var transform))
            return;
        if (Vector2.Distance(playerPos, Pos(transform)) > MarchRules.MeleeRange)
            return;

        var damage = MarchRules.WeaponDamage(hero.BaseDamage, CurrentWeaponBonus(hero));
        enemy.Hp -= damage;
        hero.AttackCooldown = MarchRules.AttackInterval;
        Console.WriteLine($"Strike for {damage}. Foe HP {System.Math.Max(enemy.Hp, 0)}");

        if (enemy.Hp <= 0)
            KillEnemy(entity, enemy);
    }

    private void TryPickupLoot(HeroComponent hero, Vector2 playerPos)
    {
        foreach (var (entity, loot) in context.View<LootComponent>())
        {
            if (!loot.Active || !entity.TryGetComponent<TransformComponent>(out var transform))
                continue;
            if (Vector2.Distance(playerPos, Pos(transform)) > MarchRules.PickupRange)
                continue;

            Span<int> bag = stackalloc int[MarchRules.BagSize];
            for (var i = 0; i < MarchRules.BagSize; i++)
                bag[i] = hero.GetSlot(i);

            if (!MarchRules.TryPickup(bag, entity.Id))
            {
                if (hero.LootTargetId == entity.Id)
                    hero.LootTargetId = 0;
                continue;
            }

            for (var i = 0; i < MarchRules.BagSize; i++)
                hero.SetSlot(i, bag[i]);

            ParkLoot(entity, loot);
            if (hero.LootTargetId == entity.Id)
                hero.LootTargetId = 0;
            Console.WriteLine($"Picked up {KindName(loot.Kind)}.");
            break;
        }
    }

    private void KillEnemy(Entity entity, EnemyComponent enemy)
    {
        var dropAt = entity.TryGetComponent<TransformComponent>(out var transform)
            ? Pos(transform)
            : Graveyard;

        enemy.Alive = false;
        enemy.Hp = 0;
        ParkActor(entity);
        DropLoot(dropAt);
        Console.WriteLine("Foe down.");
    }

    private void DropLoot(Vector2 at)
    {
        foreach (var (entity, loot) in context.View<LootComponent>())
        {
            if (loot.Active || BagHolds(entity.Id))
                continue;

            loot.Active = true;
            loot.Kind = RollDrop(entity.Id);
            loot.Bonus = loot.Kind switch
            {
                LootComponent.Weapon => MarchRules.WeaponBonus,
                LootComponent.Armor => MarchRules.ArmorBonus,
                _ => MarchRules.PotionHeal
            };
            ShowLoot(entity, loot, at);
            return;
        }
    }

    private bool BagHolds(int itemId)
    {
        foreach (var (_, hero) in context.View<HeroComponent>())
        {
            for (var i = 0; i < MarchRules.BagSize; i++)
            {
                if (hero.GetSlot(i) == itemId)
                    return true;
            }
        }

        return false;
    }

    private static int RollDrop(int seed) => System.Math.Abs(seed) % 3;

    private void Restart(MarchGameComponent game, Entity player, HeroComponent hero)
    {
        game.Phase = MarchGameComponent.Playing;
        hero.Hp = hero.MaxHp;
        hero.Armor = 0;
        hero.HasMoveTarget = false;
        hero.AttackTargetId = 0;
        hero.LootTargetId = 0;
        hero.AttackCooldown = 0f;
        hero.InvulnTimer = 0f;
        hero.Slot0 = hero.Slot1 = hero.Slot2 = hero.Slot3 = 0;
        hero.EquippedWeaponId = 0;
        hero.EquippedArmorId = 0;
        Teleport(player, new Vector2(hero.SpawnX, hero.SpawnY));

        foreach (var (entity, enemy) in context.View<EnemyComponent>())
        {
            enemy.Hp = enemy.MaxHp;
            enemy.AttackCooldown = 0f;
            enemy.Alive = enemy.StartsAlive;
            if (enemy.Alive)
                ReviveActor(entity, new Vector2(enemy.SpawnX, enemy.SpawnY));
            else
                ParkActor(entity);
        }

        foreach (var (entity, loot) in context.View<LootComponent>())
        {
            loot.Active = loot.StartsActive;
            if (loot.Active)
                ShowLoot(entity, loot, new Vector2(loot.SpawnX, loot.SpawnY));
            else
                ParkLoot(entity, loot);
        }

        Console.WriteLine("The march begins again.");
    }

    private void FollowCamera(Vector2 playerPos)
    {
        var camera = context.GetByName("Camera");
        if (!camera.TryGetComponent<TransformComponent>(out var transform))
            return;
        transform.Translation = new Vector3(playerPos.X, playerPos.Y, transform.Translation.Z);
    }

    private void SyncHud(HeroComponent hero, MarchGameComponent game, Vector2 playerPos)
    {
        var camera = context.GetByName("Camera");
        var cam = camera.TryGetComponent<TransformComponent>(out var camTransform)
            ? Pos(camTransform)
            : playerPos;
        var halfH = game.CameraOrthoSize;
        var aspect = 16f / 9f;
        if (camera.TryGetComponent<CameraComponent>(out var camComp) && camComp.AspectRatio > 0.1f)
            aspect = camComp.AspectRatio;
        var halfW = halfH * aspect;

        for (var i = 0; i < hero.MaxHp; i++)
        {
            var heart = context.GetByName($"Heart{i}");
            PlaceHud(heart, cam.X - halfW + 0.55f + i * 0.42f, cam.Y + halfH - 0.45f, 0.38f);
            if (heart.TryGetComponent<SpriteRendererComponent>(out var sprite))
            {
                sprite.TexturePath = i < hero.Hp ? "textures/heart.png" : "textures/heart_empty.png";
                sprite.Color = White;
            }
        }

        for (var i = 0; i < MarchRules.BagSize; i++)
        {
            var slot = context.GetByName($"Slot{i}");
            var x = cam.X - 1.15f + i * 0.7f;
            var y = cam.Y - halfH + 0.5f;
            PlaceHud(slot, x, y, 0.55f);
            var itemId = hero.GetSlot(i);
            var equipped = itemId != 0 && (itemId == hero.EquippedWeaponId || itemId == hero.EquippedArmorId);
            if (slot.TryGetComponent<SpriteRendererComponent>(out var slotSprite))
                slotSprite.Color = equipped ? EquippedTint : White;

            var icon = context.GetByName($"SlotIcon{i}");
            PlaceHud(icon, x, y, 0.38f);
            if (icon.TryGetComponent<SpriteRendererComponent>(out var iconSprite))
            {
                if (itemId != 0 && TryLoot(itemId, out var loot))
                {
                    iconSprite.TexturePath = TextureForKind(loot.Kind);
                    iconSprite.Color = White;
                }
                else
                {
                    iconSprite.Color = Hidden;
                }
            }
        }

        PlaceHud(context.GetByName("EquipWeapon"), cam.X + halfW - 1.3f, cam.Y - halfH + 0.5f, 0.5f);
        PlaceHud(context.GetByName("EquipArmor"), cam.X + halfW - 0.7f, cam.Y - halfH + 0.5f, 0.5f);
        SetEquipIcon("EquipWeapon", hero.EquippedWeaponId, "textures/sword.png");
        SetEquipIcon("EquipArmor", hero.EquippedArmorId, "textures/armor.png");

        var banner = context.GetByName("FallenBanner");
        PlaceHud(banner, cam.X, cam.Y, 4.2f, 1.3f);
        if (banner.TryGetComponent<SpriteRendererComponent>(out var bannerSprite))
            bannerSprite.Color = game.Phase == MarchGameComponent.Dead ? White : Hidden;
    }

    private void SetEquipIcon(string name, int itemId, string texture)
    {
        var entity = context.GetByName(name);
        if (!entity.TryGetComponent<SpriteRendererComponent>(out var sprite))
            return;
        sprite.TexturePath = texture;
        sprite.Color = itemId != 0 ? White : Hidden;
    }

    private static void PlaceHud(Entity entity, float x, float y, float scaleX, float scaleY = 0f)
    {
        if (!entity.TryGetComponent<TransformComponent>(out var transform))
            return;
        transform.Translation = new Vector3(x, y, 0.4f);
        transform.Scale = new Vector3(scaleX, scaleY > 0f ? scaleY : scaleX, 1f);
        transform.Visible = true;
    }

    private void SyncActorVisuals(HeroComponent hero, MarchGameComponent game)
    {
        var player = context.GetByName("Player");
        if (player.TryGetComponent<SpriteRendererComponent>(out var playerSprite))
        {
            playerSprite.Color = game.Phase == MarchGameComponent.Dead
                ? Hidden
                : hero.InvulnTimer > 0f && (int)(hero.InvulnTimer * 12f) % 2 == 0
                    ? HitFlash
                    : White;
        }

        foreach (var (entity, enemy) in context.View<EnemyComponent>())
        {
            if (entity.TryGetComponent<TransformComponent>(out var transform))
                transform.Visible = enemy.Alive && game.Phase != MarchGameComponent.Dead;
            if (entity.TryGetComponent<SpriteRendererComponent>(out var sprite))
                sprite.Color = enemy.Alive && game.Phase != MarchGameComponent.Dead ? White : Hidden;
        }

        foreach (var (entity, loot) in context.View<LootComponent>())
        {
            if (entity.TryGetComponent<TransformComponent>(out var transform))
                transform.Visible = loot.Active;
            if (entity.TryGetComponent<SpriteRendererComponent>(out var sprite))
            {
                sprite.TexturePath = TextureForKind(loot.Kind);
                sprite.Color = loot.Active ? White : Hidden;
            }
        }
    }

    private MarchRules.Pickable[] CollectAliveEnemies()
    {
        var list = new List<MarchRules.Pickable>();
        foreach (var (entity, enemy) in context.View<EnemyComponent>())
        {
            if (!enemy.Alive || !entity.TryGetComponent<TransformComponent>(out var transform))
                continue;
            list.Add(new MarchRules.Pickable(entity.Id, Pos(transform)));
        }

        return list.ToArray();
    }

    private MarchRules.Pickable[] CollectActiveLoot()
    {
        var list = new List<MarchRules.Pickable>();
        foreach (var (entity, loot) in context.View<LootComponent>())
        {
            if (!loot.Active || !entity.TryGetComponent<TransformComponent>(out var transform))
                continue;
            list.Add(new MarchRules.Pickable(entity.Id, Pos(transform)));
        }

        return list.ToArray();
    }

    private bool TryLiveEnemy(int id, out Entity entity, out EnemyComponent enemy)
    {
        entity = null!;
        enemy = null!;
        if (id == 0 || !context.Contains(id))
            return false;
        entity = context.GetById(id);
        return entity.TryGetComponent<EnemyComponent>(out enemy!) && enemy.Alive;
    }

    private bool TryActiveLoot(int id, out Entity entity)
    {
        entity = null!;
        if (id == 0 || !context.Contains(id))
            return false;
        entity = context.GetById(id);
        return entity.TryGetComponent<LootComponent>(out var loot) && loot.Active;
    }

    private bool TryLoot(int id, out LootComponent loot)
    {
        loot = null!;
        return id != 0 && context.Contains(id) && context.GetById(id).TryGetComponent(out loot!);
    }

    private int CurrentWeaponBonus(HeroComponent hero) =>
        TryLoot(hero.EquippedWeaponId, out var loot) && loot.Kind == LootComponent.Weapon ? loot.Bonus : 0;

    private int CurrentArmor(HeroComponent hero) =>
        TryLoot(hero.EquippedArmorId, out var loot) && loot.Kind == LootComponent.Armor ? loot.Bonus : hero.Armor;

    private void StopAllEnemies()
    {
        foreach (var (entity, _) in context.View<EnemyComponent>())
            StopBody(entity);
    }

    private static void StopBody(Entity entity)
    {
        if (entity.TryGetComponent<RigidBody2DComponent>(out var body))
            body.Velocity = Vector2.Zero;
    }

    private static void ParkActor(Entity entity)
    {
        Teleport(entity, Graveyard);
        if (entity.TryGetComponent<TransformComponent>(out var transform))
            transform.Visible = false;
        StopBody(entity);
    }

    private static void ReviveActor(Entity entity, Vector2 at)
    {
        Teleport(entity, at);
        if (entity.TryGetComponent<TransformComponent>(out var transform))
            transform.Visible = true;
    }

    private static void ParkLoot(Entity entity, LootComponent loot)
    {
        loot.Active = false;
        if (entity.TryGetComponent<TransformComponent>(out var transform))
        {
            transform.Translation = new Vector3(Graveyard.X, Graveyard.Y, 0f);
            transform.Visible = false;
        }
    }

    private static void ShowLoot(Entity entity, LootComponent loot, Vector2 at)
    {
        loot.Active = true;
        if (entity.TryGetComponent<TransformComponent>(out var transform))
        {
            transform.Translation = new Vector3(at.X, at.Y, 0.05f);
            transform.Visible = true;
        }

        if (entity.TryGetComponent<SpriteRendererComponent>(out var sprite))
        {
            sprite.TexturePath = TextureForKind(loot.Kind);
            sprite.Color = White;
        }
    }

    // ponytail: Dynamic bodies ignore transform writes; flipping IsBullet changes PhysicsBodyIdentity
    // so the next physics tick recreates the body at the current transform. Ceiling: identity churn
    // on every park/restart. Upgrade path: an engine teleport that writes the Box2D pose.
    private static void Teleport(Entity entity, Vector2 at)
    {
        if (entity.TryGetComponent<TransformComponent>(out var transform))
            transform.Translation = new Vector3(at.X, at.Y, 0f);
        if (!entity.TryGetComponent<RigidBody2DComponent>(out var body))
            return;

        body.Velocity = Vector2.Zero;
        body.IsBullet = !body.IsBullet;
    }

    private static Vector2 Pos(TransformComponent transform) =>
        new(transform.Translation.X, transform.Translation.Y);

    private static string TextureForKind(int kind) => kind switch
    {
        LootComponent.Weapon => "textures/sword.png",
        LootComponent.Armor => "textures/armor.png",
        _ => "textures/potion.png"
    };

    private static string KindName(int kind) => kind switch
    {
        LootComponent.Weapon => "a blade",
        LootComponent.Armor => "a coat",
        _ => "a draught"
    };
}
