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

/// <summary>X3 USA $07:D82C..DBED. Reverses after hovering and reacts to a rise
/// in the number of player shots during the traverse.</summary>
public sealed class Tombort : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Tombort),
        new(EnemyMotion.Fly, EnemyAttack.Spread, Health: 18, Damage: 6, Speed: 2, Burst: 3), nativeAnimation: true)
    {
        // $06:C165. Unknown placements use the normal distance.
        PlacementParameters = (placement, origin) => new
        {
            Origin = origin,
            FlightTicks = placement switch { 1 => 48, 2 => 32, _ => 64 }
        }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public int FlightTicks { get; set; } = 64;

    private enum Phase { Hover, Fly, Open, Close }
    private Phase phase;
    private int age, remaining, animationAge, playerShots;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<TombortShot>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = Engine.Player is { } player && player.Origin.X.Floor() >= Origin.X.Floor()
            ? Direction.RIGHT : Direction.LEFT;
        Velocity = (2 * Direction.GetHorizontalSignal(), 0);
        age = playerShots = 0;
        Hover();
        ShowPose();
    }

    private void Hover()
    {
        phase = Phase.Hover;
        remaining = 96;
        animationAge = 0;
    }

    protected override void UpdateController()
    {
        age++;
        switch (phase)
        {
            case Phase.Hover:
                if (--remaining == 0)
                {
                    Direction = Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
                    Velocity = (2 * Direction.GetHorizontalSignal(), (Engine.RNG.NextValue() & 1) == 0 ? 2 : 0);
                    remaining = FlightTicks;
                    phase = Phase.Fly;
                }
                break;
            case Phase.Fly:
                // $07:D9CB compares the active player-shot count before moving.
                int previous = playerShots;
                playerShots = Engine.Player is { } player
                    ? Engine.Entities.OfType<Weapon>().Count(w => (w.Alive || w.Spawning) && !w.MarkedToRemove &&
                        w.Shooter == player && w.BlocksWeaponSwitch)
                    : 0;
                if (playerShots > previous)
                {
                    phase = Phase.Open;
                    animationAge = 0;
                    break;
                }
                Origin += Velocity;
                if (--remaining == 0)
                    Hover();
                else if (remaining == FlightTicks / 2 && Velocity.Y > 0)
                    // $07:D9EF complements the native word rather than negating it.
                    Velocity = (Velocity.X, FixedSingle.FromSubpixels(-511));
                break;
            case Phase.Open:
                if (animationAge == 18)
                {
                    Fire(Origin);
                    phase = Phase.Close;
                    animationAge = 0;
                }
                break;
            case Phase.Close:
                if (animationAge == 24)
                    phase = Phase.Fly;
                break;
        }
        animationAge++;
        ShowPose();
    }

    // Assembly $47 selectors 1, 9, 4 and 15. The final pose flag is read
    // before advancing the animation, including the tick a script is selected.
    private void ShowPose()
    {
        int frame = phase switch
        {
            Phase.Hover => (animationAge % 69) switch
            {
                < 8 => 16, < 14 => 17, < 49 => 16, < 55 => 17, < 63 => 16, _ => 17
            },
            Phase.Open => animationAge switch { < 6 => 19, < 12 => 5, < 18 => 6, _ => 7 },
            Phase.Close => animationAge switch { < 6 => 7, < 12 => 6, < 18 => 5, < 24 => 19, _ => 4 },
            _ => 4
        };
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void DoPhysics()
    {
        // The controller consumes stored velocity only during flight.
    }

    protected override Box GetHitbox() => new(-20, -7, 44, 16);

    protected override void Fire(Vector target)
    {
        // $07:DA1A requests angles in descending slot order. $05:CA55
        // doubles the 8.8 vectors selected at $06:E18E.
        int sign = Direction.GetHorizontalSignal();
        Launch(818, 614);
        Launch(614, 818);
        Launch(248, 992);

        void Launch(int x, int y)
        {
            var muzzle = new Vector(Origin.X.Floor() - 12 * sign, Origin.Y.Floor() + 12);
            if (!X3ProjectileSlots.TryCreate(muzzle, out TombortShot shot)) return;
            shot.LaunchVelocity = (FixedSingle.FromSubpixels(sign * x), FixedSingle.FromSubpixels(y));
            shot.Spawn();
        }
    }
}

/// <summary>X3 projectile 0F, ordinary shot branch $05:CA55 and $05:CAE7.</summary>
public sealed class TombortShot : ContentEnemy, INativeProjectileContact
{
    public override EnemyDefinition Definition => Tombort.Data;
    public override bool UsesGenericController => false;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0F;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    private bool retiring;
    public override int ControllerAge => (int) FrameCounter;

    [Precache]
    internal static void Precache()
    {
        // The parent owns the sheet.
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
        Health = ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        Direction = Velocity.X < 0 ? Direction.LEFT : Direction.RIGHT;
        SetCurrentAnimationByName("Original", 15);
        Animating = false;
    }

    protected override Box GetHitbox() => new(-5, -4, 8, 8);

    protected override void UpdateController()
    {
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        // $05:CAE7 submits the previous position before integrating.
        if (CameraEventSlotAddress != 0 && !X3ProjectileSlots.InDrawWindow(Origin))
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        Origin += Velocity;
        var map = Engine.World.ForegroundLayout.GetMapFrom(Origin + Consts.WORLD_OFFSET);
        if (((byte) (map?.CollisionData ?? 0) & 15) != 0)
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
    }

    protected override void DoPhysics()
    {
    }

    protected override void DropItems()
    {
    }
}
