using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public enum SoleSolarLight { Bright, Partial, Dim, Dark }

public enum SoleSolarPhase
{
    Initializing, Dormant, Waking, Rising, Open, Charging, Aligning, Beam, Recovering,
    OpeningBurst, Burst, BetweenShots, ClosingBurst, Retracting, Closing, Lowering, Collapsing, LeavingRange
}

/// <summary>X2 $07:AE25. The placement selects a straight beam or a volley of seekers.</summary>
public sealed partial class SoleSolar : ContentEnemy, IPlayerSolidContactSource
{
    public static EnemyDefinition Data { get; } = new(typeof(SoleSolar),
        new(EnemyMotion.Wave, EnemyAttack.Horizontal, Health: 8, Damage: 0, Speed: 1, Range: 128, ShotSpeed: 4),
        nativeAnimation: true)
    {
        PlacementParameters = (placement, origin) => new { Origin = origin, HomingBurst = (byte) placement != 0 }
    };
    // $07:AE25 retains row three, including the separate ground flame.
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.ClassThreeDamage(attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    // $06:C525 is also the platform descriptor read by $07:B3AE.
    // The +1 horizontal offset is mirrored by Entity.Hitbox on the right.
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-10, -16), (12, 10));

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override bool OwnsPlayerCollisionPass => true;

    [XSharp.Serialization.NamedSnapshotOnly]
    private Direction contact;
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool riderAscending;
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool lifted;

    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        new(contact, contact & Direction.BOTH_HORIZONTAL) { CarriesUp = lifted };

    public override int ControllerAge => age;
    public override int ControllerPriority => X2ActorDispatcher.SlotPriority(this);
    protected override bool AutomaticallyRetireOffscreen => ControllerPriority == 0;
    public SoleSolarPhase Phase { get; private set; }
    public bool HomingBurst { get; set; }

    // The stage can update this independently of the strength saved for the next attack.
    public SoleSolarLight Light { get; set; }

    [XSharp.Serialization.NamedSnapshotOnly]
    private EntityReference<SoleSolarLink>? stem;
    [XSharp.Serialization.NamedSnapshotOnly]
    private EntityReference<SoleSolarLink>? spark;
    [XSharp.Serialization.NamedSnapshotOnly]
    private byte bank;
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool chargingFlash;

    protected override byte? OriginalObjectQueue => 2;
    public override byte? OriginalObjectPalette =>
        chargingFlash || PaletteName == "flashingPalette" ? (byte) 0 : bank;
    internal static byte AttachmentPalette => Engine.ObjectTile == 5 ? (byte) 4 : (byte) 6;

    private int age, baseY, remaining, charge;
    private SoleSolarLight strength;
    private bool TooDark => (int) Light >= (HomingBurst ? 3 : 2);

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<SoleSolarSeeker>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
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
        Velocity = Vector.NULL_VECTOR;
        Direction = Direction.LEFT;
        baseY = Origin.Y.Floor();
        bank = AttachmentPalette;
        chargingFlash = false;
        stem = spark = null;
        ResetDefeat();
        SolarDispatcher?.ResetSolarCount(this);
        age = remaining = charge = 0;
        contact = Direction.NONE;
        lifted = riderAscending = false;
        strength = Light;
        Phase = SoleSolarPhase.Initializing;
        Select(Pose.Idle);
        // Initialization installs the first entry without submitting the head.
        Display(submit: false);
    }

    // $00:DA02 runs only on rise, tracking and lowering updates.
    protected override void DoPhysics()
    {
    }

    protected override void UpdateController()
    {
        age++;
        if (Phase == SoleSolarPhase.Collapsing)
        {
            AdvanceDefeat();
            return;
        }

        if (AdvanceCameraDeparture())
            return;
        if (IX2WeatherSource.Read(this) is byte scene && scene <= (byte) SoleSolarLight.Dark)
            Light = (SoleSolarLight) scene;
        var player = Engine.Player;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();

        // $07:B3AE. The body becomes a platform on the first rising step.
        // The stem is a separate draw request and never participates.
        contact = Direction.NONE;
        if (Phase >= SoleSolarPhase.Rising && player != null && player.Health > 0)
        {
            var center = Origin + (Direction == Direction.RIGHT ? -1 : 1, -3);
            contact = X2MovingSolid.Probe(player, center, 11, 13, out var correction, out _);
            if (contact != Direction.NONE)
                player.Origin += correction;
        }

        // $07:AE77 restores the body's own palette before the phase code.
        if (chargingFlash && PaletteName == "flashingPalette")
            PaletteName = Data.Key;
        chargingFlash = Phase == SoleSolarPhase.Charging && !TooDark && (ILogicClockSource.GetTick(this) & 1) != 0;
        if (chargingFlash && Engine.GetPaletteByName("flashingPalette") != null)
            PaletteName = "flashingPalette";

        int targetX = player?.Origin.X.Floor() ?? x;
        bool end = poseIndex == Poses[(int) pose].Length - 1;
        switch (Phase)
        {
            case SoleSolarPhase.Initializing:
                // $07:AEAF spends the first update setting up the stem.
                stem = SoleSolarLink.Create(this, false);
                if (stem is not null)
                    Phase = SoleSolarPhase.Dormant;
                break;

            case SoleSolarPhase.Dormant:
                if (player == null || TooDark || System.Math.Abs(targetX - x) >= 128)
                    break;
                Face(targetX);
                Select(Pose.Wake);
                Phase = SoleSolarPhase.Waking;
                break;

            case SoleSolarPhase.Waking:
                if (end)
                {
                    Velocity = (0, -1);
                    remaining = 64;
                    Phase = SoleSolarPhase.Rising;
                }
                break;

            case SoleSolarPhase.Rising:
                Origin += Velocity;
                if (--remaining == 0)
                {
                    Select(Pose.Open);
                    Phase = SoleSolarPhase.Open;
                }
                break;

            case SoleSolarPhase.Open:
                if (TooDark)
                    Phase = SoleSolarPhase.Retracting;
                else if (end)
                {
                    strength = Light;
                    Face(targetX);
                    spark = SoleSolarLink.Create(this, true);
                    if (spark is not null)
                    {
                        charge = 0;
                        Select(Pose.Charge);
                        Phase = SoleSolarPhase.Charging;
                    }
                }
                break;

            case SoleSolarPhase.Charging:
                if (TooDark)
                    Phase = SoleSolarPhase.Retracting;
                else
                {
                    // $06:C533 is indexed by current light. Carry skips that update's motion.
                    charge += Light switch { SoleSolarLight.Bright => 6, SoleSolarLight.Partial => 3, _ => 1 };
                    if (charge >= 256)
                    {
                        StopCharge();
                        Phase = SoleSolarPhase.Aligning;
                    }
                    else
                        Track(player?.Origin.Y.Floor() ?? y);
                }
                break;

            case SoleSolarPhase.Aligning:
                if (y > baseY - 16)
                    Track(player?.Origin.Y.Floor() ?? y);
                else if (HomingBurst)
                {
                    Select(Pose.OpenBurst);
                    remaining = 3 - (int) strength;
                    Phase = SoleSolarPhase.OpeningBurst;
                }
                else
                {
                    Select(Pose.Beam);
                    Phase = SoleSolarPhase.Beam;
                }
                break;

            case SoleSolarPhase.Beam:
                if (Marker)
                {
                    Fire(Origin);
                    Phase = SoleSolarPhase.Recovering;
                }
                break;

            case SoleSolarPhase.OpeningBurst:
                if (end)
                {
                    Select(Pose.Burst);
                    Phase = SoleSolarPhase.Burst;
                }
                break;

            case SoleSolarPhase.Burst:
                if (SeekerCount >= 5)
                {
                    remaining = 1;
                    Phase = SoleSolarPhase.BetweenShots;
                }
                else if (Marker)
                {
                    if (!LaunchSeeker())
                        remaining = 1;
                    Phase = SoleSolarPhase.BetweenShots;
                }
                break;

            case SoleSolarPhase.BetweenShots:
                if (end)
                {
                    if (--remaining == 0)
                    {
                        Select(Pose.CloseBurst);
                        Phase = SoleSolarPhase.ClosingBurst;
                    }
                    else
                        Phase = SoleSolarPhase.Burst;
                }
                break;

            case SoleSolarPhase.ClosingBurst:
            case SoleSolarPhase.Recovering:
                if (end)
                    Phase = SoleSolarPhase.Open;
                break;

            case SoleSolarPhase.Retracting:
                StopCharge();
                Select(Pose.Close);
                Phase = SoleSolarPhase.Closing;
                break;

            case SoleSolarPhase.Closing:
                if (end)
                {
                    Velocity = (0, 1);
                    riderAscending = false;
                    Phase = SoleSolarPhase.Lowering;
                }
                break;

            case SoleSolarPhase.Lowering:
                if (y < baseY)
                    Origin += Velocity;
                else
                    Phase = SoleSolarPhase.Dormant;
                break;
        }

        // $07:B3B7 transfers whole position words only, after the correction.
        lifted = contact == Direction.DOWN && Origin.Y.Floor() < y;
        if (contact == Direction.DOWN)
            player.Origin += (0, Origin.Y.Floor() - y);
        stem?.Target?.Follow(this);
        spark?.Target?.Follow(this);
        AdvancePose();
        Display();
    }

    private void StopCharge()
    {
        spark?.Target?.Kill();
        spark = null;
    }

    protected override void OnDeath()
    {
        stem?.Target?.Kill();
        StopCharge();
        base.OnDeath();
    }

    private void Face(int targetX) => Direction = targetX < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;

    private void Track(int targetY)
    {
        int y = Origin.Y.Floor();
        int sign;
        if (contact == Direction.DOWN)
        {
            // $07:B311. Crossing the lower bound is allowed. Reversing
            // at either end costs one visit with no displacement.
            sign = riderAscending ? -1 : 1;
            if (riderAscending ? y <= baseY - 64 : y > baseY)
            {
                riderAscending = !riderAscending;
                sign = 0;
            }
        }
        else
        {
            sign = System.Math.Sign(targetY - y);
            if ((sign < 0 && y <= baseY - 64) || (sign > 0 && y > baseY))
                sign = 0;
        }

        int speed = Light == SoleSolarLight.Bright ? 256 : 128;
        Velocity = (0, FixedSingle.FromSubpixels((short) (sign * speed)));
        Origin += Velocity;
    }

    private static X2ActorDispatcher? SolarDispatcher =>
        Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X2
            ? X2EnemyFactories.EnsureDispatcher(Engine) : null;

    private static IX2ProjectileSlotSource? ProjectileBank => SolarDispatcher;

    private static ushort ReserveShot(Sprite shot, IX2ProjectileSlotSource bank)
    {
        if (!bank.ReserveProjectile(shot, out var slot))
            throw new InvalidOperationException("Sole Solar projectile slot changed during allocation.");
        shot.Origin = slot.ApplyFractions(shot.Origin);
        return slot.Address;
    }

    protected override EnemyShot CreateShot(object settings) =>
        ProjectileBank != null ? Engine.Entities.Create<SoleSolarBeam>(settings).Target : base.CreateShot(settings);

    protected override void Fire(Vector target)
    {
        // $07:B05D. A failed beam request still consumes its marker.
        if (ProjectileBank is { HasFreeProjectileSlot: false })
            return;
        int facing = Direction.GetHorizontalSignal();
        Emit(Origin.RoundToFloor() + (8 * facing, -5), (4 * facing, 0), 0);
    }

    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        if (projectile is SoleSolarBeam beam)
            beam.SlotAddress = ReserveShot(beam, ProjectileBank!);
        else
            projectile.PostThinkEvent += RetireBeam;
        projectile.ContactDamage = strength switch { SoleSolarLight.Bright => 5, SoleSolarLight.Partial => 3, _ => 2 };
        PlayNativeSound(0x5E, "Sole Solar primary beam");
    }

    private static void RetireBeam(Entity projectile)
    {
        if (projectile.FrameCounter >= 96)
            projectile.Kill();
    }

    private bool HasSpace => Engine.Entities.Count < Consts.MAX_ENTITIES - 8;
    private int SeekerCount => SolarDispatcher?.SolarCount(this) ??
        Engine.Entities.OfType<SoleSolarSeeker>().Count(child => !child.MarkedToRemove && child.Source.Target == this);

    private bool LaunchSeeker()
    {
        // $07:B12A. Failure shortens this burst before the next end marker.
        var bank = ProjectileBank;
        if (!HasSpace || bank is { HasFreeProjectileSlot: false })
            return false;
        int facing = Direction.GetHorizontalSignal();
        SoleSolarSeeker shot = Engine.Entities.Create<SoleSolarSeeker>();
        shot.Source = Engine.Entities.GetReferenceTo(this);
        shot.Origin = Origin.RoundToFloor() + (12 * facing, -5);
        if (bank != null)
            shot.SlotAddress = ReserveShot(shot, bank);
        shot.LaunchRight = facing > 0;
        shot.Spawn();
        PlayNativeSound(0x13, "Sole Solar homing shot");
        SolarDispatcher?.TrackSolarShot(this, shot);
        return true;
    }

    // Assembly $15 at $2F:B01C. The controller reads the current record before
    // advancing it. The last record signals completion as soon as it is entered.
    private enum Pose { Idle, Wake, Open, Charge, Close, Beam, OpenBurst, Burst, CloseBurst }
    private static readonly (int Frame, int Duration, bool Marker)[][] Poses =
    [
        [(0, 8, false)],
        [(0, 5, false), (1, 5, false), (0, 5, false), (1, 5, false)],
        [(0, 7, false), (2, 6, false), (3, 6, false), (4, 7, false), (5, 4, false), (6, 4, false),
            (7, 15, false), (8, 4, false), (9, 4, false), (10, 4, false), (7, 22, false)],
        [(7, 51, false), (8, 4, false), (9, 4, false), (10, 4, false)],
        [(7, 8, false), (6, 4, false), (5, 4, false), (4, 7, false), (3, 6, false), (2, 5, false),
            (0, 36, false), (0, 2, false)],
        [(7, 6, false), (11, 5, false), (12, 5, false), (13, 4, false), (14, 1, true), (14, 4, false),
            (13, 13, false), (12, 4, false), (11, 4, false), (7, 8, false), (7, 2, false)],
        [(7, 6, false), (11, 5, false), (12, 5, false), (15, 4, false)],
        [(15, 10, false), (16, 1, true), (16, 9, false)],
        [(16, 1, false), (16, 4, false), (15, 13, false), (12, 4, false), (11, 4, false), (7, 6, false), (7, 6, false)]
    ];
    private Pose pose;
    private int poseIndex, poseTicks;
    private bool Marker => Poses[(int) pose][poseIndex].Marker;

    private void Select(Pose next)
    {
        pose = next;
        poseIndex = 0;
        poseTicks = Poses[(int) next][0].Duration;
    }

    private void AdvancePose()
    {
        if (--poseTicks != 0)
            return;
        var sequence = Poses[(int) pose];
        if (++poseIndex == sequence.Length)
            poseIndex = pose is Pose.Wake or Pose.Charge or Pose.Burst ? 0 : sequence.Length - 1;
        poseTicks = sequence[poseIndex].Duration;
    }

    private void Display(bool submit = true)
    {
        SetCurrentAnimationByName("Original", Poses[(int) pose][poseIndex].Frame);
        Animating = false;
        var camera = Engine.Camera.EventScroll;
        Visible = submit && X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            camera.X.Floor(), camera.Y.Floor());
    }
}
