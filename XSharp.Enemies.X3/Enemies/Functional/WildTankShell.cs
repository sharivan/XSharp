using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $04:F8DE..FB22. Enemy projectile $0D shares the tank's assembly.</summary>
public sealed class WildTankShell : ContentEnemy, INativeProjectileContact, IX3WeaponTarget
{
    // $04:F929 and $04:FA3C
    public override bool IgnoresTriadThunderField => phase == Phase.Flight;

    public override EnemyDefinition Definition => WildTank.Data;
    public override bool UsesGenericController => false;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0D;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    bool IX3WeaponTarget.Submitted => Visible;
    bool IX3WeaponTarget.ActiveForTargeting => Visible && !retiring;
    private bool retiring, detonate;
    private enum Shape { Flight, Landing, Armed, Standing }
    private Shape shape;
    public EntityReference<WildTank> Tank { get; set; }
    public Direction Facing { get; set; }
    public override int ControllerAge => age;

    private enum Phase { Flight, Planted, Activate, Expire }
    private Phase phase;
    private int age, frame, countdown, activatedTicks;
    private bool reversed, activated;

    [Precache]
    internal static void Precache()
    {
        // The owner's precache prepares this sheet.
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 4;
        ContactDamage = 2;
        Direction = Facing;
        CheckCollisionWithSolidSprites = false;
        CheckCollisionWithWorld = false;
        phase = Phase.Flight;
        age = activatedTicks = 0;
        reversed = activated = retiring = detonate = false;
        shape = Shape.Flight;
        countdown = 127;
        Pose(12);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Velocity = LaunchVelocity;
        Direction = Facing;
    }

    protected override Box GetCollisionBox() => new(-5, -5, 10, 10);
    // $06:D25D..D28E. Each record has separate player and weapon boxes.
    // The tall stationary record also applies while frame 23 is held.
    protected override Box GetHitbox() => shape switch
    {
        Shape.Landing => new(-6, -24, 12, 26),
        Shape.Armed => new(-8, -24, 16, 26),
        _ => new(-5, -5, 10, 10)
    };

    private Box PlayerContact() => shape switch
    {
        Shape.Landing or Shape.Armed => Hitbox,
        Shape.Flight when frame != 14 => new(Origin, (-23, -5), (23, 5)),
        _ => new(Origin, (-5, -23), (5, 23))
    };

    public override FixedSingle GetGravity() => 0;
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    protected override void DoPhysics()
    {
        // Flight owns the acceleration and sweep. A planted shell does not move.
    }

    protected override void UpdateController()
    {
        if (detonate)
        {
            detonate = retiring = false;
            Break();
            return;
        }
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        age++;
        if (Tank?.Target is not { Alive: true, MarkedToRemove: false } tank)
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }

        if (tank.Exiting)
        {
            Detonate();
            return;
        }
        if (phase != Phase.Flight && CameraEventSlotAddress != 0 && !X3ProjectileSlots.InDrawWindow(Origin))
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }

        switch (phase)
        {
            case Phase.Flight:
                Fly();
                break;
            case Phase.Activate:
                activated = true;
                activatedTicks = 1;
                shape = Shape.Armed;
                phase = Phase.Planted;
                Pose(23);
                break;
            case Phase.Planted:
                if (activated)
                    Pose((++activatedTicks / 2 % 4) switch { 0 => 23, 2 => 15, _ => 16 });
                // $04:FAA6 falls through to the owner test even after the last recoil.
                if (tank.RoundsRemaining == 0 && --countdown == 0)
                {
                    phase = Phase.Expire;
                    countdown = 16;
                    break;
                }
                shape = Shape.Standing;
                if (System.Math.Abs(tank.Origin.X.Floor() - Origin.X.Floor()) < 16 &&
                    System.Math.Abs(tank.Origin.Y.Floor() - Origin.Y.Floor()) < 16)
                {
                    tank.ReceiveShell(activated);
                    Detonate();
                    return;
                }
                break;
            case Phase.Expire:
                if (--countdown == 0)
                {
                    Detonate();
                    return;
                }
                break;
        }

        if (retiring || MarkedToRemove) return;
        if (OwnsWeaponCollisionPass) CheckFirstX3Weapon();
        if (!retiring && !MarkedToRemove && phase != Phase.Activate)
            X3EnemyContact.CheckPlayer(this, PlayerContact());
    }

    private void Detonate()
    {
        if (CameraEventSlotAddress == 0)
        {
            Break();
            return;
        }
        retiring = detonate = true;
        CheckTouchingEntities = Visible = false;
        ContactDamage = 0;
    }

    protected override bool OnBreak() => !retiring && base.OnBreak();

    protected override void OnBroke()
    {
        WildTankFragment.EmitShell(this);
        base.OnBroke();
    }

    private void Fly()
    {
        // $02:D7C2 updates the stored velocity before moving, Y inverted here.
        Velocity += (0, FixedSingle.FromSubpixels(64));
        // $04:F9AD tests the moved origin before terrain correction.
        var next = Origin + Velocity;
        if (CameraEventSlotAddress != 0 && !X3ProjectileSlots.InDrawWindow(next))
        {
            Origin = next;
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }

        // $04:F927 sets +2F. Use the five-pixel terrain radii without the
        // usual four-pixel lookahead. $04:FA0E gives a floor hit priority.
        var hit = X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout, Origin, Velocity,
            GetCollisionBox(), 0, floorLookahead: 0);
        Origin = hit.Position;
        if ((hit.Flags & 4) != 0)
        {
            Velocity = Vector.NULL_VECTOR;
            Origin += (0, 8);
            phase = Phase.Planted;
            shape = Shape.Landing;
            Pose(23);
            return;
        }
        if (hit.Flags != 0)
        {
            Detonate();
            return;
        }

        var threshold = FixedSingle.FromSubpixels(384);
        if (Velocity.Y <= -threshold)
            return;
        if (Velocity.Y <= threshold)
            Pose(13);
        else if (Velocity.Y <= 5)
        {
            if (!reversed)
            {
                Direction = Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
                reversed = true;
            }
            Pose(12);
        }
        else
            Pose(14);
    }

    private static int Reaction(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack
        { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: var column }
        && column < X3EnemyDamageData.Receiver07.Length ? X3EnemyDamageData.Receiver07[column] : -1;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        Reaction(attacker, damage) switch
        {
            -1 => base.GetWeaponDamage(attacker, damage),
            0x80 => 0,
            var value => value
        };

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (retiring) return false;
        int reaction = Reaction(attacker, damage);
        if (reaction is not (0 or 0x80)) return base.OnTakeDamage(attacker, ref damage);
        if (reaction == 0x80 && attacker is Weapon weapon)
        {
            weapon.ReflectionSoundGame = OriginalGame.X3;
            weapon.Reflect();
        }
        damage = 0;
        return false;
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage > 0 && Health <= 0 && CameraEventSlotAddress != 0)
            Detonate();
        if (phase == Phase.Planted && damage > 0 && Health > 0 &&
            attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true,
                NativeWeaponIndex: 0x1B or 0x09 or 0x0F or 0x12 })
            phase = Phase.Activate;
    }

    private void Pose(int index)
    {
        frame = index;
        SetCurrentAnimationByName("Original", index);
        Animating = false;
    }

    protected override void DropItems()
    {
    }
}
