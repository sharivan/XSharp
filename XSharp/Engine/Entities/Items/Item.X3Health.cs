using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Items;

public abstract partial class Item
{
    [NamedSnapshotOnly] private bool x3LaunchedHealth;
    [NamedSnapshotOnly] private bool x3LaunchedAmmo;
    // Preserve existing snapshot field names for the shared terrain and support clock.
    [NamedSnapshotOnly] private byte x3HealthContact;
    [NamedSnapshotOnly] private byte x3HealthRemaining;
    [NamedSnapshotOnly] private bool x3HealthBlinkOdd;

    internal bool X3LaunchedHealth => x3LaunchedHealth;
    internal bool X3LaunchedAmmo => x3LaunchedAmmo;
    internal bool X3LaunchedRecovery => x3LaunchedHealth || x3LaunchedAmmo;
    internal bool X3StagePickup => X3PlacedPickup || X3LaunchedRecovery;
    internal byte X3RecoveryContact => x3HealthContact;

    // $04:D5E5 and $02:D83F. A reward shares the 16 stage-object slots.
    // Only the enemy's integer coordinates replace the previous occupant's.
    internal static T DropX3Recovery<T>(BaseEngine engine, Vector origin) where T : Item, new()
    {
        if (engine.Entities.Count >= Consts.MAX_ENTITIES) return null;
        var objects = SnesObjectPoolController.X3StageObjects(engine);
        if (!objects.Pool.HasFree || !engine.Entities.TryCreate<T>(out var reference))
            return null;

        T item = reference.Target;
        if (!objects.TryReserveUntilDeath(item, out var slot))
            throw new InvalidOperationException("Expected a free X3 stage-object slot.");
        item.CameraEventSlotAddress = slot.Address;
        item.Origin = slot.ApplyFractions(origin);
        item.Velocity = objects.RetainedVelocity(item);
        item.x3LaunchedAmmo = item is SmallAmmoRecover or BigAmmoRecover;
        item.x3LaunchedHealth = !item.x3LaunchedAmmo;
        item.x3HealthContact = objects.Pool.ReadRetainedByte(item.Index, 0x2B);
        item.x3HealthRemaining = 0xFF;
        item.Visible = false;
        item.Spawn();
        return item;
    }

    // $01:D3FB..D532 (ammo) and $01:D6CC..D81F (health) share the
    // launch, terrain probes and support clock. Only ammo pulses in flight.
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
            if (X3LaunchedRecovery)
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
            Velocity = (0, FixedSingle.FromSubpixels(X3LaunchedRecovery ? -0x2F5 : 0));
            Visible = false;
            return;
        }

        bool rising = X3LaunchedRecovery ? Velocity.Y < 0 : FrameCounter == 2;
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
            if (!X3LaunchedAmmo && DurationFrameCounter == 2) OnLanded();
            // The shared idle sequence already omits the first spent tick.
            Animating = DurationFrameCounter >= 3;
            if (DurationFrameCounter < 3) DurationFrameCounter++;
            if (X3LaunchedRecovery && grounded)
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
        if (X3LaunchedAmmo) Animating = true;
        if (!X3LaunchedRecovery || Engine.Player is { Dying: false } player && player.Health > 0)
            CheckRecoveryContact();
    }
}
