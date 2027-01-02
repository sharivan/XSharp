using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Items;

public enum X3DispenserReward { SmallAmmo, SmallHealth, BigAmmo, BigHealth, Life }

public abstract partial class Item
{
    [NamedSnapshotOnly] private bool x3LaunchedHealth;
    [NamedSnapshotOnly] private bool x3LaunchedAmmo;
    [NamedSnapshotOnly] private bool x3LaunchedLife;
    [NamedSnapshotOnly] private bool x3StaticLife;
    // Preserve existing snapshot field names for the shared terrain and support clock.
    [NamedSnapshotOnly] private byte x3HealthContact;
    [NamedSnapshotOnly] private byte x3HealthRemaining;
    [NamedSnapshotOnly] private bool x3HealthBlinkOdd;

    // $01:D6D0 selects list zero for placed and dropped health.
    // $01:D3FF uses the same queue for both sizes of launched ammo.
    // $01:E857 clears the same queue byte on the Heart Tank's first visit.
    private bool X3RecoveryQueue => x3LaunchedHealth || x3LaunchedAmmo || X3PlacedHealth || X3PlacedHeart;
    protected override byte? OriginalObjectQueue => X2RecoveryQueue || X3RecoveryQueue ? (byte)0 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex =>
        X2RecoveryQueue ? X2PreEnemySubmissionOrder(CameraEventSlotAddress) :
        X3RecoveryQueue ? X3SubmissionOrder(CameraEventSlotAddress) : base.ObjectSubmissionIndex;

    internal bool X3LaunchedHealth => x3LaunchedHealth;
    internal bool X3LaunchedAmmo => x3LaunchedAmmo;
    internal bool X3LaunchedLife => x3LaunchedLife;
    internal bool X3LaunchedRecovery => x3LaunchedHealth || x3LaunchedAmmo || x3LaunchedLife;
    internal bool X3StagePickup => X3PlacedPickup || X3LaunchedRecovery;
    internal byte X3RecoveryContact => x3HealthContact;
    internal (byte Remaining, bool Hidden) X3HealthClock => (x3HealthRemaining, x3HealthBlinkOdd);

    // $39:A44B..A4C8. A failed allocation is final. The caller has already
    // spent the reserve before the sixteen-record search starts.
    public static Item DispenseX3(BaseEngine engine, Vector origin, X3DispenserReward reward, bool right) =>
        reward switch
        {
            X3DispenserReward.SmallAmmo => DropX3Recovery<SmallAmmoRecover>(engine, origin, right),
            X3DispenserReward.BigAmmo => DropX3Recovery<BigAmmoRecover>(engine, origin, right),
            X3DispenserReward.SmallHealth => DropX3Recovery<SmallHealthRecover>(engine, origin, right),
            X3DispenserReward.BigHealth => DropX3Recovery<BigHealthRecover>(engine, origin, right),
            X3DispenserReward.Life => DropX3Recovery<LifeUp>(engine, origin, right),
            _ => throw new ArgumentOutOfRangeException(nameof(reward))
        };

    // $04:D5E5 and $02:D83F. A reward shares the 16 stage-object slots.
    // Only the enemy's integer coordinates replace the previous occupant's.
    internal static T DropX3Recovery<T>(BaseEngine engine, Vector origin, bool? right = null) where T : Item, new()
    {
        if (engine.Entities.Count >= Consts.MAX_ENTITIES) return null;
        var objects = SnesObjectPoolController.X3StageObjects(engine);
        if (objects is { Pool.HasFree: false } || !engine.Entities.TryCreate<T>(out var reference))
            return null;

        T item = reference.Target;
        item.x3LaunchedAmmo = item is SmallAmmoRecover or BigAmmoRecover;
        item.x3LaunchedLife = item is LifeUp;
        item.x3LaunchedHealth = !item.x3LaunchedAmmo && !item.x3LaunchedLife;
        item.Origin = origin;
        if (objects != null)
        {
            if (!objects.TryReserveUntilDeath(item, out var slot))
                throw new InvalidOperationException("Expected a free X3 stage-object slot.");
            item.CameraEventSlotAddress = slot.Address;
            item.Origin = slot.ApplyFractions(origin);
            var pool = objects.Pool;
            if (right.HasValue)
            {
                // Life leaves +0B untouched. Its sign survives the factory
                // and controls the launch and support timer at $01:D998/DA5D.
                if (item.x3LaunchedLife)
                    item.x3StaticLife = (pool.ReadRetainedByte(item.Index, 0x0B) & 0x80) != 0;
                else
                    pool.WriteRetainedByte(item.Index, 0x0B, item switch
                    {
                        SmallAmmoRecover => 1,
                        SmallHealthRecover => 2,
                        _ => 0
                    });
                pool.WriteRetainedWord(item.Index, 0x1A, (ushort)(right.Value ? 0x80 : 0xFF80));
                pool.WriteRetainedWord(item.Index, 0x1C, 0xFF00);
                pool.WriteRetainedByte(item.Index, 0x1E, 0x40);
            }
            item.Velocity = objects.RetainedVelocity(item);
            item.x3HealthContact = pool.ReadRetainedByte(item.Index, 0x2B);
        }
        else if (right.HasValue)
            item.Velocity = (FixedSingle.FromSubpixels(right.Value ? 128 : -128), 1);
        item.x3HealthRemaining = 0xFF;
        item.Visible = false;
        item.Spawn();
        return item;
    }

    // $01:D3FB..D532 (ammo) and $01:D6CC..D81F (health) share the
    // launch, terrain probes and support clock with life ($01:D989..DA9B).
    // Ammo and life advance their animation during flight.
    // Placed health skips the upward impulse but still visits setup and apex.
    private void AdvanceX3Recovery()
    {
        if (collectionCarrier is not null) return;
        if (Collected)
        {
            // A timed recovery resumes item dispatch on the gate-release
            // update. Mode four frees the slot on the following pass.
            if (X3LaunchedRecovery) KillOnNextFrame();
            return;
        }
        Animating = false;
        if (FrameCounter == 0)
        {
            Visible = InRecoveryWindow(32);
            return;
        }
        if (KillOnOffscreen && !InRecoveryWindow(64))
        {
            if (X3LaunchedRecovery && !x3StaticLife)
            {
                Visible = false;
                KillOnNextFrame();
            }
            else
                RetireForProximity();
            return;
        }
        if (FrameCounter == 1)
        {
            Velocity = (0, FixedSingle.FromSubpixels(X3LaunchedRecovery && !x3StaticLife ? -0x2F5 : 0));
            if (X3LaunchedRecovery && CameraEventSlotAddress != 0)
                SnesObjectPoolController.X3StageObjects(Engine).Pool.WriteRetainedWord(Index, 0x1E, 0x37);
            Visible = false;
            return;
        }

        bool rising = X3LaunchedRecovery && !x3StaticLife ? Velocity.Y < 0 : FrameCounter == 2;
        if (rising && (x3HealthContact & 8) != 0)
        {
            // $01:D748 uses the previous ceiling bit before integration.
            Velocity = Vector.NULL_VECTOR;
            Visible = false;
            return;
        }

        Vector previous = Origin;
        bool grounded = DurationFrameCounter >= 2;
        if (!grounded)
        {
            Velocity += new Vector(0, FixedSingle.FromSubpixels(0x37));
            Origin += Velocity;
            if (Velocity.Y > 5) Velocity = (0, 5);
        }
        Visible = InRecoveryWindow(32);
        if (rising && Velocity.Y > 0)
        {
            // $01:D75A preserves the apex fraction and skips contact.
            Velocity = Vector.NULL_VECTOR;
            return;
        }

        bool landing = X3LaunchedRecovery && DurationFrameCounter == 1;
        if (landing)
        {
            // $01:D777 commits support from the preceding terrain pass.
            if (x3HealthRemaining >= 0x80) x3HealthRemaining = Consts.ITEM_DURATION_FRAMES;
            x3HealthBlinkOdd = false;
        }
        if (X3LaunchedRecovery && !rising && !grounded && x3HealthRemaining < Consts.ITEM_BLINKING_FRAMES)
        {
            byte clock = Engine.Player?.X3LogicCounter ?? unchecked((byte)Engine.FrameCounter);
            Visible &= (clock & 1) != 0;
        }

        // The previous contact selects the wider probe and allows one
        // last integration. Support then holds both the fraction and speed.
        var terrain = ProbeRecoveryTerrain(previous, DurationFrameCounter != 0);
        if (X3LaunchedRecovery) x3HealthContact = terrain.Contact;
        if ((terrain.Contact & 4) == 0 && !landing)
        {
            DurationFrameCounter = 0;
            if (grounded)
            {
                Velocity = Vector.NULL_VECTOR;
                if (X3LaunchedRecovery) Visible = false;
                return;
            }
        }
        else if (!rising)
        {
            if (!X3LaunchedAmmo && !X3LaunchedLife && DurationFrameCounter == 2) OnLanded();
            // The shared idle sequence already omits the first spent tick.
            Animating = DurationFrameCounter >= 3;
            if (DurationFrameCounter < 3) DurationFrameCounter++;
            if (X3LaunchedRecovery && !x3StaticLife && grounded)
            {
                // $01:D7F2 checks the old count before decrementing.
                if (x3HealthRemaining < Consts.ITEM_BLINKING_FRAMES)
                    x3HealthBlinkOdd = !x3HealthBlinkOdd;
                if (--x3HealthRemaining == 0)
                {
                    Visible = Animating = false;
                    KillOnNextFrame();
                    return;
                }
                if (x3HealthBlinkOdd) Visible = false;
            }
        }
        // $01:D493, D4E5 and D52E advance the same ammo animation after
        // terrain. Collection cancels that tick, as do setup and the apex.
        if (X3LaunchedAmmo || X3LaunchedLife) Animating = true;
        if (!X3LaunchedRecovery || Engine.Player is { Dying: false } player && player.Health > 0)
            CheckRecoveryContact();
    }
}
