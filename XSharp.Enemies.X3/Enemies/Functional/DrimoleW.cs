using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:A5B3. Patrol until vertically aligned, then choose a pair of drills or a lob.</summary>
public sealed class DrimoleW : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(DrimoleW),
        new(EnemyMotion.Patrol, EnemyAttack.Horizontal, Health: 18, Damage: 4, Speed: 1.125, ShotSpeed: 2), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public enum Action { Patrol, Lob, FireDrills }
    public Action CurrentAction { get; private set; }
    public int AttackTimer { get; private set; }

    private int age, patrolLeft, stage, poseTicks;
    private bool pendingDeath;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<DrimoleWShot>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        age = stage = poseTicks = AttackTimer = 0;
        patrolLeft = 40;
        pendingDeath = false;
        CurrentAction = Action.Patrol;
        FacePlayer();
        ShowPose();
    }

    private void FacePlayer()
    {
        if (Engine.Player is { } player)
            Direction = player.PixelOrigin.X >= PixelOrigin.X ? Direction.RIGHT : Direction.LEFT;
        Velocity = (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 288), 0);
    }

    // The routine moves only after the two forward probes succeed. Keep the
    // signed patrol speed across reloads, with no second physics displacement.
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override void UpdateController()
    {
        age++;
        if (pendingDeath)
        {
            pendingDeath = false;
            Break();
            return;
        }
        switch (CurrentAction)
        {
            case Action.Patrol:
                Patrol();
                break;
            case Action.Lob:
                if (stage == 0)
                {
                    Launch(lobbed: true, lower: false);
                    stage = 1;
                    AttackTimer = 48;
                    poseTicks = 0;
                }
                // Selector 11 reaches the final flag after three four-tick poses.
                else if (poseTicks >= 12 && --AttackTimer == 0)
                    ResumePatrol();
                break;
            case Action.FireDrills:
                UpdateDrills();
                break;
        }
        // $07:A63B advances the newly selected animation on this update.
        poseTicks++;
        ShowPose();
    }

    private void Patrol()
    {
        // $02:DAB8 compares the integer vertical difference plus 16 against 32.
        if (Engine.Player is { } player && (player.PixelOrigin.Y - PixelOrigin.Y).Floor() is >= -16 and < 16)
        {
            CurrentAction = (Engine.RNG.NextValue() & 1) == 0 ? Action.FireDrills : Action.Lob;
            AttackTimer = 1;
            poseTicks = 0;
            var previous = Direction;
            FacePlayer();
            if (Direction != previous)
                MirrorPatrol();
            return;
        }
        int x = 24 * Direction.GetHorizontalSignal();
        if ((TileAt(Origin + (x, 4)) & 3) == 0 && (TileAt(Origin + (x, 18)) & 3) != 0)
        {
            Origin += Velocity;
            patrolLeft = (patrolLeft - 1) & 255;
            if (patrolLeft != 0)
                return;
        }
        Direction = Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
        Velocity = (-Velocity.X, 0);
        MirrorPatrol();
    }

    private void MirrorPatrol() => patrolLeft = (40 - patrolLeft) & 255;

    internal static byte TileAt(Vector point) =>
        (byte) (Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    private void UpdateDrills()
    {
        // $07:A6C3 gates the countdown on the terminal animation flag.
        // Selectors 09/0A take three eight-tick poses to reach that flag.
        if (stage is 2 or 4 && poseTicks < 24)
            return;
        if (--AttackTimer != 0)
            return;
        if (stage == 4)
        {
            ResumePatrol();
            return;
        }
        if (stage is 0 or 2)
            Fire(Origin);
        stage++;
        AttackTimer = 32;
        poseTicks = 0;
    }

    private void ResumePatrol()
    {
        stage = poseTicks = 0;
        CurrentAction = Action.Patrol;
    }

    private void ShowPose()
    {
        // Assembly 15, selector table $3F:8E92. Use the existing indexed frames.
        int frame = CurrentAction switch
        {
            Action.Patrol => poseTicks / 10 % 3,
            Action.Lob when stage == 1 && poseTicks < 12 => poseTicks / 4 == 1 ? 10 : 9,
            Action.FireDrills when stage == 1 => 5,
            Action.FireDrills when stage == 2 && poseTicks < 24 => 5 - poseTicks / 8,
            Action.FireDrills when stage == 3 => 8,
            Action.FireDrills when stage == 4 && poseTicks < 24 => 8 - poseTicks / 8,
            _ => 0
        };
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void Fire(Vector target) => Launch(lobbed: false, lower: stage == 2);

    private void Launch(bool lobbed, bool lower)
    {
        int side = Direction.GetHorizontalSignal();
        // $06:BD2F..BD46. The lob starts behind the facing side.
        var muzzle = PixelOrigin + (side * (lobbed ? -6 : lower ? 13 : 11), lower ? -2 : -11);
        if (!X3ProjectileSlots.TryCreate(muzzle, out DrimoleWShot shot))
            return;
        int vx = side * 80;
        if (lobbed)
        {
            int delta = (muzzle.X - (Engine.Player?.PixelOrigin.X ?? muzzle.X)).Floor();
            // $07:A893 takes the one's complement before multiplying by eight.
            vx = ~System.Math.Clamp(delta, -80, 64) * 8;
        }
        shot.Lobbed = lobbed;
        shot.Direction = Direction;
        shot.LaunchVelocity = (FixedSingle.FromSubpixels(vx), lobbed ? -5 : 0);
        shot.Spawn();
        if (lobbed)
            PlayNativeSound(0x42, "Drimole-W lob");
        else
            PlayNativeSound(0x13, "Drimole-W primary projectile launch");
    }

    protected override Box GetHitbox() => new(-16, -16, 32, 32); // $06:BD25

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage > 0 && Health <= 0)
        {
            ContactDamage = 0;
            pendingDeath = true;
        }
    }

    protected override bool OnBreak() => !pendingDeath && base.OnBreak();

    protected override void OnExplode()
    {
        // $07:A736 emits both independent projectiles before destruction.
        Launch(lobbed: false, lower: false);
        Launch(lobbed: false, lower: true);
        base.OnExplode();
    }
}

/// <summary>X3 USA $08:BE75. Projectile 07 shares its owner's sheet and remains independent after launch.</summary>
public sealed class DrimoleWShot : ContentEnemy, INativeProjectileContact
{
    public override EnemyDefinition Definition => DrimoleW.Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    protected override bool AutomaticallyRetireOffscreen => CameraEventSlotAddress == 0;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 7;
    public bool Lobbed { get; set; }

    private int age, drilling;
    private bool pendingImpact, retiring;

    [Precache]
    internal static void Precache()
    {
        // The body already precached assembly 15.
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = drilling = 0;
        pendingImpact = retiring = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Health = Lobbed ? 1 : 8;
        ContactDamage = Lobbed ? 1 : 2;
        HitResponse = Lobbed ? HitResponse.IGNORE : HitResponse.ACCEPT;
        Velocity = LaunchVelocity;
        if (!Lobbed)
            Direction = Velocity.X < 0 ? Direction.LEFT : Direction.RIGHT;
        ShowPose();
    }

    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => Lobbed ? new(-4, -4, 8, 8) : new(-9, -7, 18, 14);

    protected override void UpdateController()
    {
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        if (pendingImpact)
        {
            Break();
            return;
        }

        age++;
        // $02:D7C2 subtracts acceleration from native upward speed before moving.
        if (Lobbed)
            Velocity = (Velocity.X, Velocity.Y + FixedSingle.FromSubpixels(64));
        Origin += Velocity;
        // $08:BF17 tests the new position before touching terrain or the player.
        if (CameraEventSlotAddress != 0 && !X3ProjectileSlots.InDrawWindow(Origin))
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        if (Lobbed)
        {
            int x = Velocity.X < 0 ? -4 : 4;
            int y = Velocity.Y < 0 ? -4 : 4;
            if ((Velocity.X != 0 && (DrimoleW.TileAt(Origin + (x, 0)) & 15) != 0) ||
                (Velocity.Y != 0 && (DrimoleW.TileAt(Origin + (0, y)) & 15) != 0))
                QueueImpact();
        }
        else if (age == 16)
        {
            // The sixteenth movement still uses the slow launch speed.
            Velocity = (Direction.GetHorizontalSignal() * 2, 0);
        }
        else if (drilling != 0)
        {
            if (--drilling == 0)
            {
                X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                if (retiring) Visible = true; // Already submitted on this pass.
                return;
            }
            PlayNativeSound(0x45, "Drimole-W drilling");
        }
        else if (age > 16 && HitsWall())
        {
            Velocity = LaunchVelocity;
            drilling = 48;
        }
        ShowPose();
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (Lobbed && victim is Player && damage > 0)
            QueueImpact();
    }

    private void QueueImpact()
    {
        pendingImpact = true;
        ContactDamage = 0;
        CheckTouchingEntities = false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        Lobbed || X3EnemyDamage.TryReceiver0D(attacker, damage, out _) ? 0 : base.GetWeaponDamage(attacker, damage);

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Lobbed || !X3EnemyDamage.TryReceiver0D(attacker, damage, out bool reflect))
            return base.OnTakeDamage(attacker, ref damage);

        if (reflect && attacker is Weapon weapon)
        {
            weapon.ReflectionSoundGame = OriginalGame.X3;
            weapon.Reflect();
        }
        damage = 0;
        return false;
    }

    private bool HitsWall()
    {
        // $06:D1CB horizontal probe at the leading edge, center and both ends.
        int x = Direction.GetHorizontalSignal() * 9;
        return (DrimoleW.TileAt(Origin + (x, 0)) & 3) != 0 ||
               (DrimoleW.TileAt(Origin + (x, -2)) & 3) != 0 ||
               (DrimoleW.TileAt(Origin + (x, 2)) & 3) != 0;
    }

    private void ShowPose()
    {
        // Selectors 01 and 02 loop every three frames. The transition to
        // selector 02 advances it immediately on update 16.
        int frame = Lobbed ? 17 : age < 16 ? 11 + age / 4 % 3 : 14 + (age - 15) / 2 % 3;
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void DropItems() { }
}
