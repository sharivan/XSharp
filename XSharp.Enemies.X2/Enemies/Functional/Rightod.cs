using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 weather-seed leech. Weather supplies the fallback for a map without an active source.</summary>
public sealed class Rightod : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Rightod),
        new(EnemyMotion.Leech, Health: 1, Damage: 0, Speed: 1.5), nativeAnimation: true);
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.Resolve(X2CommonDamage.ClassTwo, attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override bool ReflectCrystalHunter => true; // $06:F4A2 row 2, Crystal Hunter column 7.
    public override int ControllerAge => motion.Age;
    public RightodWeather Weather { get; set; } = RightodWeather.Rain;
    private RightodMotion motion = new();
    private bool sweepFloor;
    private Keys previousDirections;
    [XSharp.Serialization.NamedSnapshotOnly] private RightodMarker marker;
    internal RightodMarker Marker => marker;
    [field: XSharp.Serialization.NamedSnapshotOnly] internal byte LightningReaction { get; private set; }

    internal void StruckByLightning() => LightningReaction = 6;

    [XSharp.Serialization.NamedSnapshotOnly] private ushort nativeAddress;
    public override bool UpdateAfterCamera => nativeAddress != 0;
    public override int ControllerPriority => nativeAddress == 0 ? base.ControllerPriority : (nativeAddress - 0xD18) / 64;
    protected override byte? OriginalObjectQueue => nativeAddress == 0 ? base.OriginalObjectQueue : (byte)4;
    protected override int? ObjectSubmissionIndex => nativeAddress == 0 ? null : nativeAddress;
    internal void MarkForLightning()
    {
        // Pre-marker named snapshots do not include the three counters.
        if (marker.Block == 0) marker.Start();
        marker.Marked = true;
    }
    public override byte? OriginalObjectPriority => nativeAddress == 0 ? base.OriginalObjectPriority : (byte)2;
    public override byte? OriginalObjectPalette => marker.Masked || PaletteName == "flashingPalette"
        ? (byte)0 : nativeAddress == 0 ? base.OriginalObjectPalette : (byte)7;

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
        motion = new();
        marker.Start();
        LightningReaction = 0;
        var dispatcher = Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault();
        nativeAddress = dispatcher?.WeatherSlot(this) ?? 0;
        base.OnSpawn();
        previousDirections = Keys.NONE;
        sweepFloor = false;
        Velocity = Vector.NULL_VECTOR;
        DisplayPose();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // $06:CA2E has a twelve-pixel foot and a four-pixel center lookahead on spawn.
        for (int i = 0; i < 3; i++)
        {
            var probe = PixelOrigin + (i == 0 ? 0 : i == 1 ? -9 : 9, i == 0 ? 16 : 12);
            var tile = Engine.World.ForegroundLayout.GetMapFrom(probe + Consts.WORLD_OFFSET)?.CollisionData;
            if (tile == CollisionData.LETHAL_SPIKE)
            {
                OnExplode();
                Kill();
                return;
            }
            if (tile is CollisionData.LAVA or CollisionData.SOLID2 or CollisionData.SOLID3
                or CollisionData.UNCLIMBABLE_SOLID or CollisionData.SOLID or CollisionData.BREAKABLE or CollisionData.DOOR)
            {
                int surface = probe.Y.Floor() & ~15;
                Origin += (0, surface - 13 - PixelOrigin.Y.Floor());
                break;
            }
        }
        DisplayPose();
    }

    protected override void UpdateController()
    {
        // $02:C1AB. The discharge changes the routine but does not
        // break this actor, consume the marker or roll a pickup.
        if (LightningReaction != 0)
        {
            Visible = CheckTouchingEntities = false;
            Velocity = Vector.NULL_VECTOR;
            if (LightningReaction == 6)
            {
                Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault()?.SpawnExplosion(Origin);
                LightningReaction = 4;
            }
            else Kill();
            return;
        }
        var player = Engine.Player;
        bool live = player is { Alive: true, Dying: false };
        Keys directions = live ? player.PhysicalKeys & Keys.MOVEMENT_KEYS : Keys.NONE;
        bool attached = motion.Attached;
        bool contact = live && motion.Phase == RightodPhase.Hunting && IntersectsHitboxes(player)
            && !Engine.Entities.OfType<Rightod>().Any(other => other != this && other.Alive
                && !other.MarkedToRemove && other.motion.Attached);
        if (attached && live)
        {
            Direction = player.Direction;
            // First player pose at $06:CA38. The host has no native pose index for the remaining offsets.
            Origin = player.PixelOrigin + (Direction.GetHorizontalSignal() * 4, -25);
        }
        sweepFloor = motion.SweepsFloor || motion.Phase == RightodPhase.Releasing;
        // $02:C2BF and $02:C42F sample the applied byte again. This is
        // independent of the earlier capsule choice at $02:BD18.
        var climate = IX2WeatherSource.Read(this) switch
        {
            2 => RightodWeather.Dormant,
            3 => RightodWeather.Rain,
            null => Weather,
            _ => RightodWeather.Clear
        };
        motion.Step(Origin, live ? player.PixelOrigin : null, climate, contact,
            (directions & ~previousDirections) != 0, Direction == Direction.RIGHT);
        previousDirections = directions;
        CheckCollisionWithWorld = sweepFloor;
        Velocity = motion.Moving ? motion.Velocity : Vector.NULL_VECTOR;
        if (marker.Masked && PaletteName == "flashingPalette")
            PaletteName = Data.Key;
        marker.Visit();
        if (marker.Masked && Engine.GetPaletteByName("flashingPalette") != null)
            PaletteName = "flashingPalette";
        DisplayPose();
    }

    protected override void DoPhysics()
    {
        if (LightningReaction != 0 || !motion.Moving)
            return;
        if (!sweepFloor)
        {
            Origin += Velocity;
            return;
        }
        base.DoPhysics();
        if (motion.Velocity.Y >= 0 && Landed)
        {
            motion.Land();
            Velocity = Vector.NULL_VECTOR;
        }
    }

    public override FixedSingle GetGravity() => 0;
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    protected override Box GetCollisionBox() => motion.SweepsFloor ? new(-14, -15, 28, 26) : GetHitbox();

    protected override Box GetHitbox()
    {
        // X2 $06:CA2E, CA1A, CA24. The scene contact box changes with the weather form.
        if (motion.Phase is RightodPhase.Seed or RightodPhase.Waiting or RightodPhase.Opening
            or RightodPhase.Cooling or RightodPhase.Resting)
            return new(-9, -4, 18, 16);
        return motion.Charged ? new(-9, -23, 18, 32) : new(-9, -11, 18, 20);
    }

    private void DisplayPose()
    {
        SetCurrentAnimationByName("Original", motion.Frame);
        Animating = false;
    }
}
