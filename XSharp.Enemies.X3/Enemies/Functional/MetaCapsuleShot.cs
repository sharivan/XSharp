using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 projectile $0A, $04:F242..F62A. A suspended spark splits on its first terrain impact.</summary>
public sealed class MetaCapsuleShot : ContentEnemy, INativeProjectileContact
{
    public override EnemyDefinition Definition => MetaCapsule.Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0A;
    public EntityReference<MetaCapsule> Owner { get; set; }
    public int Remaining { get; private set; }

    private enum Motion { Suspended, Free, AlongFloor, AlongCeiling, AlongLeftWall, AlongRightWall }
    private Motion motion, initialMotion;
    private int age, inheritedTime;

    [Precache]
    internal static void Precache()
    {
        // Reuses the body's prepared sheet.
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        SpawnFacedToPlayer = false;
        base.OnSpawn();
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        UpsideDown = Owner?.Target?.CeilingMounted == true;
        Health = 3;
        ContactDamage = 2;
        // $04:F2B4 checks player contact but skips the regular weapon pass.
        HitResponse = HitResponse.IGNORE;
        motion = initialMotion;
        age = 0;
        Remaining = motion == Motion.Suspended ? 30 : inheritedTime;
        SetCurrentAnimationByName("Original", 20);
        Animating = false;
    }

    protected override void UpdateController()
    {
        age++;
        if (motion == Motion.Suspended)
        {
            if (Owner?.Target is not { Alive: true, MarkedToRemove: false })
            {
                Kill();
                return;
            }

            if (--Remaining == 0)
            {
                motion = Motion.Free;
                Remaining = 120;
                Velocity = Aim();
            }
        }
        else
            Travel();

        if (motion != Motion.Suspended)
        {
            // The launch update already debits the first tick of the travelling life.
            if (--Remaining == 0)
            {
                Kill();
                return;
            }
            if (Remaining < 48)
            {
                int period = Remaining >= 32 ? 2 : Remaining >= 16 ? 4 : 8;
                Visible = Remaining % period == 0;
                if (motion != Motion.Free)
                {
                    var speed = FixedSingle.FromSubpixels(Remaining >= 32 ? 256 : Remaining >= 16 ? 170 : 128);
                    Velocity = motion is Motion.AlongFloor or Motion.AlongCeiling
                        ? new Vector(Velocity.X < 0 ? -speed : speed, 0)
                        : new Vector(0, Velocity.Y < 0 ? -speed : speed);
                }
            }
        }

        int frame = (age / 2 % 4) switch { 1 => 21, 3 => 22, _ => 20 };
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
        if (KillOnOffscreen && Origin.Y.Floor() - Engine.Camera.Top.Floor() < 8)
            Kill();
    }

    // $04:D308 and $06:B42C select an angle. $06:E18E stores X and positive-up Y.
    private static ReadOnlySpan<byte> Octants =>
    [
        0, 1, 2, 3, 4, 0, 0, 0, 8, 7, 6, 5, 4, 0, 0, 0,
        16, 15, 14, 13, 12, 0, 0, 0, 8, 9, 10, 11, 12, 0, 0, 0,
        0, 31, 30, 29, 28, 0, 0, 0, 24, 25, 26, 27, 28, 0, 0, 0,
        16, 17, 18, 19, 20, 0, 0, 0, 24, 23, 22, 21, 20, 0, 0, 0
    ];

    private static int Component(int angle)
    {
        ReadOnlySpan<int> quarter = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int step = angle & 15;
        int value = quarter[step > 8 ? 16 - step : step];
        return (angle & 16) == 0 ? value : -value;
    }

    private Vector Aim()
    {
        Vector target = Engine.Player?.Origin ?? Origin;
        int angle = NativeAim32.Select((ushort) Origin.X.Floor(), (ushort) Origin.Y.Floor(),
            (ushort) target.X.Floor(), (ushort) target.Y.Floor(), static index => Octants[index]);
        return new Vector(FixedSingle.FromSubpixels(Component(angle)), FixedSingle.FromSubpixels(-Component(angle + 8)));
    }

    private void Travel()
    {
        // Only the free spark can split. Both copies then stay on the contacted
        // surface, turning at the next inside or outside corner.
        var incoming = Velocity;
        base.DoPhysics();
        bool wall = incoming.X < 0 ? BlockedLeft : incoming.X > 0 && BlockedRight;
        bool horizontal = incoming.Y < 0 ? BlockedUp : incoming.Y > 0 && Landed;
        switch (motion)
        {
            case Motion.Free:
                if (wall)
                    Follow(incoming.X < 0 ? Motion.AlongLeftWall : Motion.AlongRightWall,
                        incoming.Y > 0 ? 2 : -2);
                else if (horizontal)
                    Follow(incoming.Y < 0 ? Motion.AlongCeiling : Motion.AlongFloor,
                        incoming.X < 0 ? -2 : 2);
                else
                    return;
                Split();
                break;
            case Motion.AlongFloor:
            case Motion.AlongCeiling:
                bool floor = motion == Motion.AlongFloor;
                if (wall)
                    Follow(incoming.X < 0 ? Motion.AlongLeftWall : Motion.AlongRightWall, floor ? -2 : 2);
                else if (!(floor ? Landed : BlockedUp))
                    Follow(incoming.X < 0 ? Motion.AlongRightWall : Motion.AlongLeftWall, floor ? 2 : -2);
                break;
            case Motion.AlongLeftWall:
            case Motion.AlongRightWall:
                bool left = motion == Motion.AlongLeftWall;
                if (horizontal)
                    Follow(incoming.Y < 0 ? Motion.AlongCeiling : Motion.AlongFloor, left ? 2 : -2);
                else if (!(left ? BlockedLeft : BlockedRight))
                    Follow(incoming.Y < 0 ? Motion.AlongFloor : Motion.AlongCeiling, left ? -2 : 2);
                break;
        }
    }

    private void Follow(Motion surface, int speed)
    {
        motion = surface;
        Velocity = surface is Motion.AlongFloor or Motion.AlongCeiling
            ? new Vector(speed, 0) : new Vector(0, speed);
    }

    private void Split()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;

        MetaCapsuleShot copy = Engine.Entities.Create<MetaCapsuleShot>();
        copy.Owner = Owner;
        copy.Origin = Origin;
        copy.initialMotion = motion;
        copy.inheritedTime = Remaining;
        copy.LaunchVelocity = new Vector(-Velocity.X, -Velocity.Y);
        copy.Spawn();
    }

    // Travel performs the only sweep, after the aim delay and before timer decay.
    protected override void DoPhysics() { }
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
    protected override Box GetHitbox() => new(-7, -7, 16, 16);
    protected override Box GetCollisionBox() => new(-5, -5, 12, 12);
    protected override void DropItems() { }
}
