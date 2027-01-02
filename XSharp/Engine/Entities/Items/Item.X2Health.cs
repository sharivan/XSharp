using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Items;

public abstract partial class Item : IX2ObjectLayout
{
    // $01:D3ED and $01:D439 submit drops ahead of the enemy pool. Even
    // outside the viewport, these pieces occupy slots until $00:D859
    // rejects the origin. The legacy atlas pivots below the native center.
    private bool X2RecoveryQueue => CameraEventSlotAddress != 0 && X2HealthRecovery;
    private static readonly X2ObjectPiece[] SmallRecoveryPieces = [new(-4, -8, 8)];
    private static readonly X2ObjectPiece[] LargeHealthPieces =
        [new(0, -6, 8), new(-8, -6, 8), new(0, -14, 8), new(-8, -14, 8)];
    private static readonly X2ObjectPiece[] LargeAmmoPieces =
        [new(0, -6, 8), new(0, -14, 8), new(-8, -6, 8), new(-8, -14, 8)];

    System.ReadOnlySpan<X2ObjectPiece> IX2ObjectLayout.ObjectPieces => !X2RecoveryQueue ? default : this switch
    {
        SmallHealthRecover or SmallAmmoRecover => SmallRecoveryPieces,
        BigHealthRecover => LargeHealthPieces,
        BigAmmoRecover => LargeAmmoPieces,
        _ => default
    };

    // Preserve the snapshot field name. $01:D3ED also handles launched ammo.
    private bool x2LaunchedHealth;

    internal bool X2HealthFloorContact { get; private set; }
    internal bool X2HealthCeilingContact { get; private set; }

    private protected void ReadX2HealthContact(byte flags)
    {
        X2HealthFloorContact = (flags & 4) != 0;
        X2HealthCeilingContact = (flags & 8) != 0;
    }

    internal bool X2PlacedHealth => this is (SmallHealthRecover or BigHealthRecover) &&
        SpawnOnNear && DurationFrames == 0 && !UseX1RecoveryMotion && Engine.CurrentGame == OriginalGame.X2;

    internal bool X2PlacedHeart => this is HeartTank && X2PlacedTank;

    internal bool X2PlacedTank => this is PlacedTankItem && (this is SubTankItem || Engine.UseOriginalObjectSlots) &&
        SpawnOnNear && SpawnOnCameraColumn && DurationFrames == 0 && Engine.CurrentGame == OriginalGame.X2 &&
        Engine.PlayerProfile.SourceGame == OriginalGame.X2;

    // All 19 exported extra lives are $04/$80. The separate $08:E060
    // drop path does not write a placement subtype or an admission link.
    internal bool X2PlacedLife => this is LifeUp && SpawnOnNear && SpawnOnCameraColumn &&
        DurationFrames == 0 && !UseX1RecoveryMotion && Engine.UseOriginalObjectSlots &&
        Engine.CurrentGame == OriginalGame.X2 && Engine.PlayerProfile.SourceGame == OriginalGame.X2 &&
        Engine.CurrentLevelPackage?.NativeControllersEnabled != false;

    internal bool X2StagePickup => X2HealthRecovery || X2PlacedTank || X2PlacedLife;

    internal bool X2HealthRecovery => x2LaunchedHealth || X2PlacedHealth;

    /// <summary>Allocate a native X2 health drop after the enemy has drawn its item class.</summary>
    public static void DropX2Health(BaseEngine engine, Vector origin, bool large) =>
        DropX2Recovery(engine, origin, large, ammo: false);

    /// <summary>Allocate a native X2 ammunition drop on the shared recovery bank.</summary>
    public static void DropX2Ammo(BaseEngine engine, Vector origin, bool large) =>
        DropX2Recovery(engine, origin, large, ammo: true);

    private static void DropX2Recovery(BaseEngine engine, Vector origin, bool large, bool ammo)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;

        var objects = engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16) : null;
        if (objects is { Pool.HasFree: false } || engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;

        // $08:DFF5 writes the two integer words. The allocator preserves
        // fractions and the previous occupant's velocity through initialization.
        var position = origin.RoundToFloor();
        Item item = (ammo, large) switch
        {
            (true, true) => engine.DropBigAmmoRecover(position, Consts.ITEM_DURATION_FRAMES),
            (true, false) => engine.DropSmallAmmoRecover(position, Consts.ITEM_DURATION_FRAMES),
            (false, true) => engine.DropBigHealthRecover(position, Consts.ITEM_DURATION_FRAMES),
            _ => engine.DropSmallHealthRecover(position, Consts.ITEM_DURATION_FRAMES)
        };
        item.x2LaunchedHealth = true;
        if (objects != null && !item.TryReserveX2Health(position))
            item.Kill();
    }

    internal bool TryReserveX2Health(Vector position)
    {
        var objects = SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 48, 16);
        if (!objects.TryReserveUntilDeath(this, out var slot))
            return false;

        CameraEventSlotAddress = slot.Address;
        Origin = slot.ApplyFractions(position);
        Velocity = objects.RetainedVelocity(this);
        ReadX2HealthContact(objects.Pool.ReadRetainedByte(Index, 0x2B));
        if (X2PlacedLife)
            Visible = false;
        return true;
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0 && X2StagePickup) &&
        base.RestorePropertyOnSpawn(name);

    internal void ResumeSupportedX2Health(Vector velocity)
    {
        Velocity = velocity;
        ReadX2HealthContact(4);
        DurationFrameCounter = 3;
        if (this is BigHealthRecover big)
            big.State = BigHealthRecoverState.IDLE;
        else if (this is SmallHealthRecover small)
            small.State = SmallHealthRecoverState.IDLE;
    }

    // $01:D439, D497, D4E4 and D534. The two item sizes share the
    // centered rectangles at $06:E278 / E26E for both motion and collection.
    private void AdvanceX2Health()
    {
        if (collectionCarrier is not null) return;
        if (Collected)
        {
            // $01:D679 advances the item to deletion after the release.
            if (this is SmallHealthRecover or BigHealthRecover && !Engine.Freezing)
                KillOnNextFrame();
            return;
        }

        Animating = false;
        if (FrameCounter == 0 && DurationFrameCounter == 0)
        {
            Visible = InsideX2HealthDrawWindow();
            return;
        }
        if (KillOnOffscreen && !InRecoveryWindow(64))
        {
            if (x2LaunchedHealth)
                KillOnNextFrame();
            else
                RetireForProximity();
            return;
        }
        if (FrameCounter == 1 && DurationFrameCounter == 0)
        {
            Velocity = (0, FixedSingle.FromSubpixels(x2LaunchedHealth ? -0x2F5 : 0));
            Visible = false;
            return;
        }

        Vector previous = Origin;
        bool supported = DurationFrameCounter >= 2;
        bool rising = !supported && (Velocity.Y < 0 || (!x2LaunchedHealth && FrameCounter == 2));
        if (rising && X2HealthCeilingContact)
        {
            // $01:D497 skips integration, submission and collection on a
            // previous ceiling hit. The following visit starts falling.
            Velocity = Vector.NULL_VECTOR;
            Visible = false;
            return;
        }
        if (!supported)
        {
            Velocity += new Vector(0, FixedSingle.FromSubpixels(0x37));
            Origin += Velocity;
            Visible = InsideX2HealthDrawWindow();
            // The apex visit retains its final fraction, clears the speed
            // and returns before contact. Placed items start at this visit.
            if (rising && Velocity.Y >= 0)
            {
                Velocity = Vector.NULL_VECTOR;
                // $01:D439..D4E3 leaves the old slot's floor bit intact
                // through setup and apex. A placement skips the rising
                // probes that normally replace it before $01:D4E4.
                if (!x2LaunchedHealth && CameraEventSlotAddress != 0 && X2HealthFloorContact)
                    DurationFrameCounter = 1;
                return;
            }
            if (Velocity.Y > 5)
                Velocity = (0, 5);
        }

        // The previous support bit selects one last integration and a
        // wider terrain probe. Supported items keep both stored speed bytes.
        var terrain = ProbeRecoveryTerrain(previous, DurationFrameCounter != 0);
        ReadX2HealthContact(terrain.Contact);
        if (!rising && X2HealthCeilingContact)
            Velocity = Vector.NULL_VECTOR;
        // $01:D4E4 selects the support pass from the old floor flag. Even
        // over empty space, that pass rechecks terrain before moving again.
        if (!X2HealthFloorContact && DurationFrameCounter != 1)
        {
            DurationFrameCounter = 0;
            if (supported)
            {
                Velocity = Vector.NULL_VECTOR;
                return;
            }
        }
        else
        {
            if (DurationFrameCounter == 2)
                OnLanded();
            if (supported)
            {
                Visible = InsideX2HealthDrawWindow();
                Animating = DurationFrameCounter > 2;
                if (x2LaunchedHealth)
                {
                    // $01:D55F tests the old value before the decrement.
                    int remaining = DurationFrames - (DurationFrameCounter - 2);
                    if (remaining <= 1)
                    {
                        Animating = false;
                        KillOnNextFrame();
                        return;
                    }
                    if (remaining < Consts.ITEM_BLINKING_FRAMES && !Blinking)
                        Blinking = true;
                }
            }
            if (x2LaunchedHealth || DurationFrameCounter < 3)
                DurationFrameCounter++;
        }

        // $01:D40B rejects a zero-HP player. D4D4, D524 and D57A all
        // check integer overlap after motion and enter collection immediately.
        if (Engine.Player is { Dying: false } player && player.Health > 0)
            CheckRecoveryContact();
    }

    private protected bool InsideX2HealthDrawWindow()
    {
        // $00:D859 has a smaller vertical than horizontal draw margin.
        var camera = Engine.Camera;
        if (camera == null) return true;
        int dx = Origin.X.Floor() - camera.Left.Floor();
        int dy = Origin.Y.Floor() - camera.Top.Floor();
        return dx >= -32 && dx < camera.Width.Floor() + 32 &&
            dy >= -16 && dy < camera.Height.Floor() + 16;
    }
}
