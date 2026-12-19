using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 event 23, mounted branch of $07:DE81. The rider moves at a fixed
/// height until both terrain probes miss, stops, then accelerates away.</summary>
public sealed class SnowRider : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SnowRider),
        new(EnemyMotion.Patrol, EnemyAttack.Lob, Health: 9, Damage: 3, Speed: 2.5, Period: 48,
            ShotSpeed: 2, DeathChildType: typeof(SnowRiderPilot)), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    // Keep the precache dependency. Only the explicit ejection below may create a pilot.
    private static readonly EnemyProfile MountedProfile = Data.Profile with { DeathChildType = null };
    protected override EnemyProfile SelectProfile() => MountedProfile;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;

    private enum Phase { Ride, Stop, Accelerate }
    private Phase phase;
    private int age, turnDelay, shotDelay;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<SnowRiderPellet>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        AttachLegacyAnimation();
        InitializeBody();
    }

    private bool AttachLegacyAnimation() =>
        X3LegacyAnimation.Attach(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    private void InitializeBody()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
        age = turnDelay = 0;
        shotDelay = 48;
        phase = Phase.Ride;
        Velocity = (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 0x280), 0);
        SetCurrentAnimationByName("Original", 0);
        Animating = false;
    }

    protected override void UpdateController()
    {
        if (age == 0 && AttachLegacyAnimation())
            InitializeBody();

        age++;
        if (OutsideActiveArea())
        {
            Kill(); // $07:DF78, the retirement branch skips both destruction and ejection.
            return;
        }

        if (phase != Phase.Stop)
            Origin += Velocity;
        if (--shotDelay == 0)
        {
            shotDelay = 48;
            Fire(Origin);
        }

        switch (phase)
        {
            case Phase.Ride:
                if (!Supported(10) && !Supported(18))
                {
                    phase = Phase.Stop;
                    turnDelay = 128;
                }
                break;
            case Phase.Stop:
                // $07:DFFA uses a signed underflow test.
                if (--turnDelay < 0)
                {
                    Direction = Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
                    Velocity = Vector.NULL_VECTOR;
                    phase = Phase.Accelerate;
                }
                break;
            case Phase.Accelerate:
                if (Velocity.X.Abs >= FixedSingle.FromSubpixels(0x280))
                    phase = Phase.Ride;
                else
                    Velocity += (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 0x10), 0);
                break;
        }
        // $3F:91A1, selector 0 loops two updates per pose through all mounted states.
        CurrentAnimation.CurrentFrame = (age >> 1) & 1;
    }

    private bool Supported(int down)
    {
        int ahead = Direction == Direction.RIGHT ? 16 : -32;
        var map = Engine.World.ForegroundLayout.GetMapFrom(Origin + (ahead, down) + Consts.WORLD_OFFSET);
        return ((int) (map?.CollisionData ?? 0) & 3) != 0;
    }

    private bool OutsideActiveArea()
    {
        var camera = Engine.Camera;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        if (x - camera.Left.Floor() is >= -64 and < 320 && y - camera.Top.Floor() is >= -64 and < 288)
            return false;
        return Engine.Player is not { } player || System.Math.Abs(x - player.Origin.X.Floor()) >= 336 ||
            System.Math.Abs(y - player.Origin.Y.Floor()) >= 336;
    }

    protected override void Fire(Vector target)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        // $07:E136 copies integer coordinates. $08:BE13/$BE2D select the rear muzzle.
        int sign = -Direction.GetHorizontalSignal();
        SnowRiderPellet pellet = Engine.Entities.Create<SnowRiderPellet>();
        pellet.Origin = (Origin.X.Floor() + sign * 32, Origin.Y.Floor() - 8);
        pellet.LaunchVelocity = (sign * 2, -4);
        pellet.Spawn();
    }

    protected override void OnBroke()
    {
        if (SpawnChild(typeof(SnowRiderPilot), Origin) is SnowRiderPilot pilot)
            pilot.Ejected = true;
        base.OnBroke();
    }

    // $06:C1A0, mirrored by the entity's direction.
    protected override Box GetHitbox() => new(-20, -9, 50, 28);
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
}

/// <summary>Event 23's rear pellet, projectile 01 mounted branch ($08:BC6B).</summary>
public sealed class SnowRiderPellet : ContentEnemy, IEnemyProjectile
{
    public override EnemyDefinition Definition => SnowRider.Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    private int age;
    private static readonly EnemyProfile PelletProfile = new(EnemyMotion.Fly, Health: 16, Damage: 0);
    protected override EnemyProfile SelectProfile() => PelletProfile;

    [Precache]
    internal static void Precache() { }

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
        age = 0;
        Direction = LaunchVelocity.X < 0 ? Direction.LEFT : Direction.RIGHT;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        SetCurrentAnimationByName("Original", 2);
        Animating = false;
    }

    protected override void UpdateController()
    {
        age++;
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor(), y = Origin.Y.Floor() - camera.Top.Floor();
        if (x is < -32 or >= 288 || y is < -32 or >= 256 || Landed || BlockedUp || BlockedLeft || BlockedRight)
        {
            Kill();
            return;
        }
        // $08:BD32 calls $02:D6F8, applying gravity before integrating both axes.
        Velocity += (0, FixedSingle.FromSubpixels(0x40));
    }

    protected override void OnTouching(Entity entity)
    {
        base.OnTouching(entity);
        // $08:BCBE clears contact damage. The separate player-ice state is not modeled.
        if (entity is Player { Alive: true } && !MarkedToRemove)
            Kill();
    }

    protected override Box GetHitbox() => new(-6, -6, 12, 12);
    protected override Box GetCollisionBox() => new(-3, -3, 6, 6);
    protected override FixedSingle GetCollisionBoxLegsHeight() => 1;
    public override FixedSingle GetGravity() => 0;
}
