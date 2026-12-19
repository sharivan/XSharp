using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 $02:BCBD flight, capsule attachment and single release.</summary>
public sealed class SkyFarmer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SkyFarmer),
        new(EnemyMotion.Fly, EnemyAttack.Spawn, Health: 4, Damage: 2, Speed: 3, Period: 300,
            ChildType: typeof(WeatherSeed)), nativeAnimation: true)
    {
        PlacementParameters = (placement, origin) => new { Origin = origin, DropAhead = (byte) placement != 0 }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;

    /// <summary>Sampled when the capsule is allocated.</summary>
    public bool Rainy { get; set; }
    /// <summary>Drop within 72 pixels in front of the player instead of directly overhead.</summary>
    public bool DropAhead { get; set; }

    private enum Flight { Begin, Patrol, Drop, Ascend, Aim, Approach, Wait, Turn, Escape }
    private Flight flight;
    private EntityReference<WeatherSeed>? capsule;
    private int age, remaining, animationTick, targetY;
    private bool patrolInWeatherZone, escapeLeft;
    private short upward;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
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
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        flight = Flight.Begin;
        patrolInWeatherZone = InsideWeatherZone();
        age = animationTick = 0;
        remaining = 300;
        Velocity = Vector.NULL_VECTOR;
        ShowFrame(1);
        capsule = null;
        if (SpawnChild(typeof(WeatherSeed), PixelOrigin + (0, 16)) is WeatherSeed seed)
        {
            seed.Carried = true;
            seed.Rainy = Rainy;
            capsule = Engine.Entities.GetReferenceTo(seed);
        }
    }

    protected override void UpdateController()
    {
        age++;
        if (capsule?.Target is not { MarkedToRemove: false, Carried: true } seed || (!seed.Alive && !seed.Spawning))
            capsule = null;

        var player = Engine.Player;
        Vector target = player?.PixelOrigin ?? PixelOrigin;
        int anchor = 16;
        switch (flight)
        {
            case Flight.Begin:
                Velocity = ((Aim(target) & 16) == 0 ? 3 : -3, 0);
                flight = Flight.Patrol;
                break;

            case Flight.Patrol:
                // $02:BDDC expires before both the drop test and the horizontal move.
                if (--remaining == 0)
                {
                    upward = 0x180;
                    flight = Flight.Ascend;
                    break;
                }
                if (capsule is not null && player is not null &&
                    ShouldDrop(target.X.Floor(), player.Direction == Direction.RIGHT))
                {
                    flight = Flight.Drop;
                    animationTick = 0;
                }
                Origin += Velocity;
                if (flight == Flight.Drop)
                    anchor = AdvanceDrop();
                else
                    AdvanceFlight();
                if ((patrolInWeatherZone && !InsideWeatherZone()) || TouchesTerrain())
                    Velocity = (-Velocity.X, 0);
                break;

            case Flight.Drop:
                anchor = AdvanceDrop();
                break;

            case Flight.Ascend:
                // $00:D957 adds acceleration to the positive-up word before moving.
                upward = unchecked((short) (upward + 0x18));
                Velocity = (Velocity.X, FixedSingle.FromSubpixels(-upward));
                Origin += Velocity;
                break;

            case Flight.Aim:
                int angle = Aim(target);
                targetY = target.Y.Floor();
                escapeLeft = (angle & 16) != 0;
                Velocity = ApproachVelocity(angle);
                animationTick = 0;
                ShowFrame(1);
                flight = Flight.Approach;
                break;

            case Flight.Approach:
                Origin += Velocity;
                AdvanceFlight();
                if (TouchesTerrain() || System.Math.Abs(targetY - Origin.Y.Floor()) < 16)
                {
                    remaining = 30;
                    flight = Flight.Wait;
                }
                break;

            case Flight.Wait:
                if (--remaining == 0)
                    flight = Flight.Turn;
                break;

            case Flight.Turn:
                // Double the velocity of angle 4 or 28, chosen from the saved aim.
                Velocity = (FixedSingle.FromSubpixels(escapeLeft ? -722 : 722), FixedSingle.FromSubpixels(-722));
                flight = Flight.Escape;
                break;

            case Flight.Escape:
                Origin += Velocity;
                break;
        }

        if (capsule?.Target is { } held)
            held.Origin = PixelOrigin + (0, anchor);
    }

    private bool ShouldDrop(int playerX, bool facesRight)
    {
        int delta = Origin.X.Floor() - playerX;
        if (!DropAhead)
            return System.Math.Abs(delta) < 9;
        return delta == 0 || (delta > 0) == facesRight && System.Math.Abs(delta) < 73;
    }

    private bool InsideWeatherZone() => Origin.X.Floor() is >= 0xB88 and < 0x12F0;

    private bool TouchesTerrain()
    {
        // Host solid-block probes at the leading edges of $06:C918.
        int x = Origin.X.Floor(), y = Origin.Y.Floor() - 6;
        int side = x + (Velocity.X < 0 ? -17 : 17);
        return (Velocity.X != 0 && (Solid(side, y - 20) || Solid(side, y) || Solid(side, y + 20))) ||
            (Velocity.Y > 0 && (Solid(x - 17, y + 20) || Solid(x, y + 20) || Solid(x + 17, y + 20)));

        bool Solid(int px, int py) =>
            (Engine.World.ForegroundLayout.GetMapFrom(new Vector(px, py) + Consts.WORLD_OFFSET)?.CollisionData
                ?? CollisionData.NONE).IsSolidBlock();
    }

    private int Aim(Vector target) => NativeAim32.Select((ushort) Origin.X.Floor(), (ushort) Origin.Y.Floor(),
        (ushort) target.X.Floor(), (ushort) target.Y.Floor(), Octant);

    // $06:B04F folds the four slope steps around each octant boundary.
    private static byte Octant(int index)
    {
        int step = index & 7;
        int angle = (index & 8) == 0 ? step : 8 - step;
        if ((index & 16) != 0)
            angle = 16 - angle;
        if ((index & 32) != 0)
            angle = -angle;
        return (byte) (angle & 31);
    }

    private static Vector ApproachVelocity(int angle)
    {
        // $06:F324 is symmetric. Values are signed 8.8, positive up in the source.
        static int Component(int direction)
        {
            ReadOnlySpan<int> quarter = [0, 99, 195, 284, 361, 425, 472, 501, 512];
            int step = direction & 15;
            int value = quarter[step <= 8 ? step : 16 - step];
            return (direction & 16) == 0 ? value : -value;
        }
        return new(FixedSingle.FromSubpixels(Component(angle)), FixedSingle.FromSubpixels(-Component(angle + 8)));
    }

    private void AdvanceFlight()
    {
        animationTick = (animationTick + 1) % 5;
        ShowFrame(animationTick is 2 or 4 ? 0 : 1);
    }

    private int AdvanceDrop()
    {
        // $2F:B7DA begins on the triggering patrol tick and advances immediately.
        // The release marker detaches the capsule before the new anchor is copied.
        animationTick++;
        if (animationTick == 27)
            ReleaseCapsule();
        if (animationTick == 33)
            flight = Flight.Aim;
        ShowFrame(animationTick switch
        {
            < 8 => 1,
            < 11 => 2,
            < 19 => 3,
            < 27 => 4,
            < 30 => 5,
            < 33 => 4,
            _ => 5
        });
        return animationTick < 8 ? 17 : animationTick < 11 ? 21 : 25;
    }

    private void ShowFrame(int frame)
    {
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    private void ReleaseCapsule()
    {
        if (capsule?.Target is { MarkedToRemove: false } seed)
            seed.Carried = false;
        capsule = null;
    }

    protected override void OnBroke()
    {
        ReleaseCapsule();
        base.OnBroke();
    }

    protected override void OnDeath()
    {
        // A removed placement must not leave a permanently attached capsule.
        capsule?.Target?.Kill();
        capsule = null;
        base.OnDeath();
    }

    protected override Box GetHitbox() => new(-9, -10, 18, 24); // $06:C913.
    protected override void DoPhysics() { }
}
