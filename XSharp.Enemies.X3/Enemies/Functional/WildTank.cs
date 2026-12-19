using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $07:D011. A buried ambush or exposed tank followed by a patrol, volley and charge.</summary>
public sealed class WildTank : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(WildTank),
        new(EnemyMotion.Patrol, EnemyAttack.Lob, Health: 18, Damage: 4, Speed: 0.5, Range: 64, Burst: 3),
        nativeAnimation: true)
    {
        PlacementParameters = (placement, origin) => new { Origin = origin, StartsBuried = placement == 0 }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public bool StartsBuried { get; set; }
    public override int ControllerAge => age;
    public int RoundsRemaining { get; private set; }

    private enum Phase { Buried, Emerge, Wait, Patrol, Aim, Raise, Fire, Reload, Lower, Charge }
    private Phase phase;
    private int age, ticks;
    private List<EntityReference<WildTankShell>> shells = [];

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<WildTankShell>();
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
        age = ticks = 0;
        (shells ??= []).Clear();
        RoundsRemaining = 3;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Velocity = Vector.NULL_VECTOR;
        FacePlayer();
        phase = StartsBuried ? Phase.Buried : Phase.Wait;
        Invincible = StartsBuried;
        ContactDamage = StartsBuried ? 0 : Data.Profile.Damage;
        Pose(2);
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics()
    {
        // $02:D7F3 and $02:D812 are invoked explicitly by individual actions.
    }

    protected override void UpdateController()
    {
        if (age == 0 && AttachLegacyAnimation())
            InitializeBody();

        age++;
        ticks++;
        switch (phase)
        {
            case Phase.Buried:
                if (Engine.Player is not { Alive: true } player)
                    return;
                int distance = player.Origin.X.Floor() - Origin.X.Floor();
                if (distance is < -16 or >= 16)
                    return;
                Invincible = false;
                ContactDamage = Data.Profile.Damage;
                Velocity = (0, FixedSingle.FromSubpixels(-32));
                Enter(Phase.Emerge, 2);
                break;

            case Phase.Emerge:
                Origin += Velocity;
                // The out-of-table selector $19 already has the end bit set.
                // Keep the last valid pose on its single transition update.
                Pose(RaisingFrame(ticks % 14));
                if (ticks == 81)
                {
                    Velocity = Vector.NULL_VECTOR;
                    Enter(Phase.Wait, 2);
                }
                break;

            case Phase.Wait:
                if (ticks != 60)
                    return;
                FacePlayer();
                Velocity = (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 128), 0);
                Enter(Phase.Patrol, 0);
                break;

            case Phase.Patrol:
                Origin += Velocity;
                Pose(ticks / 4 % 3);
                if (PathBlocked())
                {
                    Turn();
                    Velocity = (-Velocity.X, 0);
                    return;
                }
                shells.RemoveAll(reference => reference.Target is not { Alive: true, MarkedToRemove: false });
                if (shells.Count >= 2 || Engine.Player is not { Alive: true } target ||
                    System.Math.Abs(target.Origin.X.Floor() - Origin.X.Floor()) >= 64)
                    return;
                RoundsRemaining = 3;
                FacePlayer();
                phase = Phase.Aim;
                break;

            case Phase.Aim:
                Enter(Phase.Raise, 2);
                break;

            case Phase.Raise:
                Pose(RaisingFrame(ticks));
                if (ticks == 9)
                    StartFiring();
                break;

            case Phase.Fire:
                Pose(FiringFrame(ticks));
                if (ticks == 24)
                    Fire(Origin);
                if (ticks == 62)
                {
                    RoundsRemaining--;
                    Enter(Phase.Reload, 5);
                }
                break;

            case Phase.Reload:
                if (ticks == 48)
                {
                    if (RoundsRemaining != 0)
                        StartFiring();
                    else
                        Enter(Phase.Lower, 5);
                }
                break;

            case Phase.Lower:
                Pose(7 - RaisingFrame(ticks));
                if (ticks == 9)
                {
                    Velocity = (2 * Direction.GetHorizontalSignal(), 0);
                    Enter(Phase.Charge, 0);
                }
                break;

            case Phase.Charge:
                if (ticks >= 70 && PathBlocked())
                {
                    Turn();
                    Enter(Phase.Wait, 2);
                    return;
                }
                Origin += Velocity;
                Pose(ticks / 2 % 3);
                break;
        }
    }

    private void StartFiring()
    {
        FacePlayer();
        Enter(Phase.Fire, 5);
    }

    private void FacePlayer()
    {
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
    }

    private void Turn() => Direction = Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;

    private bool PathBlocked()
    {
        // $07:D379..D3C6 samples the leading tread, independently of the contact box.
        int x = Origin.X.Floor() + (Velocity.X < 0 ? -20 : 20);
        int y = Origin.Y.Floor();
        int Tile(int dy) => (int) (Engine.World.ForegroundLayout.GetMapFrom(
            new Vector(x, y + dy) + Consts.WORLD_OFFSET)?.CollisionData ?? 0) & 0x7F;
        return Tile(5) != 0 || Tile(19) <= 2;
    }

    protected override void Fire(Vector target)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        WildTankShell shell = Engine.Entities.Create<WildTankShell>();
        shell.Tank = Engine.Entities.GetReferenceTo(this);
        shell.Facing = Direction;
        shell.Origin = (Origin.X.Floor() + (Direction == Direction.RIGHT ? -4 : 3), Origin.Y.Floor() - 33);
        // $06:D28F is indexed by the rounds left before recoil completes.
        int vx = RoundsRemaining switch { 3 => 672, 2 => 592, _ => 512 };
        shell.LaunchVelocity = (FixedSingle.FromSubpixels(Direction == Direction.RIGHT ? vx : ~vx), -5);
        shell.Spawn();
        shells.Add(Engine.Entities.GetReferenceTo(shell));
    }

    private void Enter(Phase next, int frame)
    {
        phase = next;
        ticks = 0;
        Pose(frame);
    }

    private void Pose(int frame)
    {
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    private static int RaisingFrame(int elapsed) => elapsed switch
    {
        < 2 => 2, < 5 => 3, < 9 => 4, _ => 5
    };

    // Assembly $29 selector 04 at $3F:9519. Only the one-tick frame at +24
    // raises the fire flag. Later repetitions of the same pose are recoil.
    private static int FiringFrame(int elapsed) => elapsed switch
    {
        < 4 => 5, < 7 => 6, < 10 => 7, < 20 => 8, < 24 => 11,
        25 or 30 or 31 or >= 38 and < 41 or >= 50 and < 54 => 9,
        27 or 34 or 35 or >= 44 and < 47 or >= 58 and < 62 => 10,
        _ => 5
    };
}
