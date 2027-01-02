using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>The effect of the applied X2 weather ($1F53) on Sabottein.</summary>
public enum SabotteinWeather
{
    FullGrowth, LimitedGrowth, Dormancy, NoPlanting
}

// Values are animation selectors from $2F:B78D. A dormant plant has no running script.
public enum SabotteinPhase : byte
{
    Dormant, Emerging = 0x0E, Short = 0x0F, Growing = 0x10, Tall = 0x11,
    Burrowing = 0x17, Retracting = 0x18
}

/// <summary>X2 $02:C665. Growth follows the weather at animation markers.</summary>
public sealed class Sabottein : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Sabottein),
        new(EnemyMotion.Stationary, Health: 21, Damage: 2, Speed: 0), nativeAnimation: true);
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.Resolve(X2CommonDamage.ClassTwo, attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override bool ReflectCrystalHunter => true; // $06:F3A4 weapon row 2, entry 7.
    public override int ControllerAge => age;
    public SabotteinWeather Weather { get; set; }
    public SabotteinPhase Phase { get; private set; }

    // Collision and growth state are independent. In particular, retracting
    // from a completed tall stem keeps the tall box until the next marker.
    private enum Body { Short, Tall, None }
    private Body body;
    private int age;
    private SabotteinAnimation animation = new();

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
        age = 0;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Velocity = Vector.NULL_VECTOR;
        if (!TryRoot() || Weather == SabotteinWeather.NoPlanting)
        {
            OnExplode();
            Kill();
            return;
        }

        if (Weather == SabotteinWeather.Dormancy)
            Enter(SabotteinPhase.Dormant, Body.None);
        else
            Enter(SabotteinPhase.Emerging, Body.Short);
        SyncBody();
    }

    // $08:CD5E, $08:D14E and $08:D242. The initial $CB18 terrain
    // box probes the center with a four-pixel allowance, then both edges.
    private bool TryRoot()
    {
        CollisionData Tile(Vector position) =>
            Engine.World.ForegroundLayout.GetMapFrom(position + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;

        if ((byte) Tile(PixelOrigin) >= 0x33)
            return false;
        for (int i = 0; i < 3; i++)
        {
            var probe = PixelOrigin + (i == 0 ? 0 : i == 1 ? -6 : 6, i == 0 ? 22 : 18);
            var terrain = Tile(probe);
            if (terrain == CollisionData.LETHAL_SPIKE)
                return false;
            if (terrain is CollisionData.LAVA or CollisionData.SOLID2 or CollisionData.SOLID3
                or CollisionData.UNCLIMBABLE_SOLID or CollisionData.SOLID or CollisionData.BREAKABLE or CollisionData.DOOR)
            {
                int top = probe.Y.Floor() & ~15;
                Origin += (0, top - 19 - PixelOrigin.Y.Floor());
                break;
            }
        }
        return true;
    }

    protected override void DoPhysics()
    {
    }

    protected override Box GetHitbox() => body switch
    {
        Body.Short => new(-6, 4, 12, 12),   // $06:CB18
        Body.Tall => new(-6, -16, 14, 32),  // $06:CB22
        _ => Box.EMPTY_BOX
    };

    private void SyncBody()
    {
        bool visible = Phase != SabotteinPhase.Dormant;
        if (Visible != visible)
            Visible = visible;
        HitResponse = body == Body.None ? HitResponse.IGNORE : HitResponse.ACCEPT;
        ContactDamage = body == Body.None ? 0 : Definition.Profile.Damage;
        if (visible)
            SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    protected override void UpdateController()
    {
        age++;
        if (Phase == SabotteinPhase.Dormant)
        {
            if (CanGrow)
                Enter(SabotteinPhase.Emerging, Body.None);
        }
        else
        {
            // $08:C673 advances before the phase handler checks the marker.
            animation.Advance();
            if (animation.EndMarker)
                AtMarker();
        }
        SyncBody();
    }

    private bool CanGrow => Weather is SabotteinWeather.FullGrowth or SabotteinWeather.LimitedGrowth;

    private void AtMarker()
    {
        switch (Phase)
        {
            case SabotteinPhase.Emerging:
            case SabotteinPhase.Short:
                if (!CanGrow)
                    Enter(SabotteinPhase.Burrowing, Body.None);
                else if (Weather == SabotteinWeather.FullGrowth)
                    Enter(SabotteinPhase.Growing, Body.Short);
                else if (Phase == SabotteinPhase.Emerging)
                    Enter(SabotteinPhase.Short, Body.Short);
                break;
            case SabotteinPhase.Growing:
                if (Weather == SabotteinWeather.FullGrowth)
                    Enter(SabotteinPhase.Tall, Body.Tall);
                else
                    Enter(SabotteinPhase.Retracting, Body.Short);
                break;
            case SabotteinPhase.Tall:
                if (Weather != SabotteinWeather.FullGrowth)
                    Enter(SabotteinPhase.Retracting, Body.Tall);
                break;
            case SabotteinPhase.Retracting when body == Body.Tall:
                // $02:C81E follows the completed tall state.
                Enter(Weather switch
                {
                    SabotteinWeather.FullGrowth => SabotteinPhase.Growing,
                    SabotteinWeather.LimitedGrowth => SabotteinPhase.Short,
                    _ => SabotteinPhase.Burrowing
                }, Body.Short);
                break;
            case SabotteinPhase.Retracting:
            case SabotteinPhase.Burrowing:
                // Interrupted growth uses $02:C7D6 even though it plays
                // the same $18 sequence as the fully extended stem.
                Enter(CanGrow ? SabotteinPhase.Emerging : SabotteinPhase.Dormant, Body.None);
                break;
        }
    }

    private void Enter(SabotteinPhase phase, Body collision)
    {
        Phase = phase;
        body = collision;
        if (phase != SabotteinPhase.Dormant)
            animation.Set((byte) phase);
    }
}

/// <summary>Sabottein scripts for X2 family $2D, from the $2F:B78D table.</summary>
[XSharp.Serialization.Serializable]
internal sealed class SabotteinAnimation : X2AnimationCursor
{
    private static readonly Dictionary<byte, X2AnimationScript> Scripts = new()
    {
        [0x0E] = new(0xB85D,
        [
            new(8, 0, 31), new(6, 0, 32), new(6, 0, 33), new(6, 0, 34),
            new(6, 0, 35), new(6, 0, 36), new(6, 0, 37), new(37, 0x80, 38)
        ], 0),
        [0x0F] = new(0xB877,
        [
            new(2, 0, 39), new(2, 0, 40), new(2, 0, 41), new(2, 0, 42),
            new(2, 0, 41), new(2, 0, 42), new(2, 0, 41), new(2, 0x80, 42)
        ], 0),
        [0x10] = new(0xB891,
        [
            new(6, 0, 43), new(6, 0, 44), new(6, 0, 45), new(32, 0x80, 46)
        ], 0),
        [0x11] = new(0xB89F,
        [
            new(2, 0, 49), new(2, 0, 48), new(2, 0, 47),
            new(2, 0, 50), new(2, 0, 51), new(2, 0, 52),
            new(2, 0, 50), new(2, 0, 51), new(2, 0, 52),
            new(2, 0, 50), new(2, 0, 51), new(2, 0, 52), new(37, 0x80, 46)
        ], 3),
        [0x17] = new(0xB938,
        [
            new(37, 0, 38), new(6, 0, 37), new(6, 0, 36), new(6, 0, 35),
            new(6, 0, 34), new(6, 0, 33), new(6, 0, 32), new(8, 0x80, 31)
        ], 0),
        [0x18] = new(0xB952,
        [
            new(32, 0, 46), new(6, 0, 45), new(6, 0, 44), new(6, 0x80, 43)
        ], 0)
    };

    protected override X2AnimationScript Script(byte id) => Scripts[id];
}
