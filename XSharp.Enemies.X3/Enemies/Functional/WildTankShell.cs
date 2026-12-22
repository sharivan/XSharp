using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $04:F8DE..FB22. Enemy projectile $0D shares the tank's assembly.</summary>
public sealed class WildTankShell : ContentEnemy, INativeProjectileContact
{
    public override EnemyDefinition Definition => WildTank.Data;
    public override bool UsesGenericController => false;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0D;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    private bool retiring;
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
        CheckCollisionWithWorld = true;
        phase = Phase.Flight;
        age = activatedTicks = 0;
        reversed = activated = false;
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
    protected override Box GetHitbox() => frame switch
    {
        13 => new(-23, -5, 46, 10),
        14 => new(-5, -23, 10, 46),
        23 => new(-6, -24, 12, 26),
        15 or 16 => new(-8, -24, 16, 26),
        _ => new(-23, -5, 46, 10)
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
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        age++;
        if (Tank?.Target is not { Alive: true, MarkedToRemove: false } tank)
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
                activatedTicks = 0;
                phase = Phase.Planted;
                Pose(23);
                break;
            case Phase.Planted:
                if (activated)
                    Pose((++activatedTicks / 2 % 4) switch { 0 => 23, 2 => 15, _ => 16 });
                if (tank.RoundsRemaining == 0)
                {
                    if (--countdown == 0)
                    {
                        phase = Phase.Expire;
                        countdown = 16;
                    }
                }
                else if (System.Math.Abs(tank.Origin.X.Floor() - Origin.X.Floor()) < 16 &&
                         System.Math.Abs(tank.Origin.Y.Floor() - Origin.Y.Floor()) < 16)
                {
                    if (activated)
                        Hurt(tank, 3);
                    X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                }
                break;
            case Phase.Expire:
                if (--countdown == 0)
                    X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                else
                    Visible = (countdown & 1) != 0;
                break;
        }
    }

    private void Fly()
    {
        // $02:D7C2 updates the stored velocity before moving, Y inverted here.
        Velocity += (0, FixedSingle.FromSubpixels(64));
        base.DoPhysics();
        if (CameraEventSlotAddress != 0 && !X3ProjectileSlots.InDrawWindow(Origin))
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        if (Landed && Velocity.Y >= 0)
        {
            Velocity = Vector.NULL_VECTOR;
            Origin += (0, 8);
            CheckCollisionWithWorld = false;
            phase = Phase.Planted;
            Pose(23);
            return;
        }
        if (BlockedUp || (Velocity.X < 0 ? BlockedLeft : BlockedRight))
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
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

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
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
