using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Items;

public abstract partial class Item
{
    // All five published type-zero ammunition placements have selector
    // $01/80. A launched drop in the same bank has a different entry path.
    internal bool X1PlacedAmmo => this is BigAmmoRecover && SpawnOnNear && SpawnOnCameraColumn &&
        DurationFrames == 0 && Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1 &&
        Engine.PlayerProfile is StrictMegaManXPlayerProfile;

    private void AdvanceX1PlacedAmmo()
    {
        if (Collected || collectionCarrier is not null) return;
        Animating = false;
        if (FrameCounter == 0)
        {
            // Rev 1 $81:DEC3. The launch visit still owns both speed words.
            Visible = InX1Viewport();
            return;
        }
        if (KillOnOffscreen && !InRecoveryWindow(64))
        {
            // $81:DF06 sends placed objects to the rearm path immediately.
            RetireForProximity();
            return;
        }
        if (FrameCounter == 1)
        {
            // $81:DF30 tests the placement bit after selecting the launch
            // speed. Placed ammo clears that impulse before any integration.
            Velocity = Vector.NULL_VECTOR;
            Visible = false;
            return;
        }

        var pool = OwnedX1PickupPool();
        byte contact = pool?.ReadRetainedByte(Index, 0x2B) ?? 0;
        if (FrameCounter == 2)
        {
            // $81:DF3F..59 checks the previous occupant's ceiling flag.
            // The apex consumes a displacement, but neither a terrain
            // sample nor an animation tick. A ceiling skips the move too.
            bool move = (contact & 8) == 0;
            if (move) Origin += new Vector(0, FixedSingle.FromSubpixels(0x37));
            Visible = move && InX1Viewport();
            return;
        }

        var previous = Origin;
        bool grounded = DurationFrameCounter >= 2;
        if (!grounded)
        {
            // $81:DF80 consumes the prior floor bit. The settling visit
            // still integrates once and retains the final downward speed.
            bool settling = (contact & 4) != 0 || DurationFrameCounter == 1;
            if (settling) pool?.WriteRetainedWord(Index, 0x26, 0x00F0);
            Velocity += new Vector(0, FixedSingle.FromSubpixels(0x37));
            Origin += Velocity;
            if (Velocity.Y > 5) Velocity = (0, 5);
            Visible = InX1Viewport();
            var result = ProbeRecoveryTerrain(previous, settling);
            DurationFrameCounter = settling ? 2 : (result.Contact & 4) != 0 ? 1 : 0;
        }
        else
        {
            // $81:DFE0 probes before submission. $81:DFF9 skips the
            // countdown for placements. The item is eligible on re-entry.
            if ((ProbeRecoveryTerrain(previous, true).Contact & 4) == 0)
            {
                DurationFrameCounter = 0;
                Velocity = Vector.NULL_VECTOR;
                Visible = false;
                return;
            }
            Visible = InX1Viewport();
        }
        Animating = true;
        CheckRecoveryContact();
    }
}
