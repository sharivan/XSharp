using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // The existing freeze serializer retains the callback and the
    // amount it captured. The attribute identifies that callback even
    // when a saved game restores it in the middle of the countdown.
    [AttributeUsage(AttributeTargets.Method)]
    private sealed class X2HealthAwardAttribute : Attribute { }

    internal bool AcquiringX2Health => Freezing && (OnFreezeComplete == ReleaseX2Health ||
        OnFreezeComplete?.Method.IsDefined(typeof(X2HealthAwardAttribute), false) == true);

    private void StartX2HealthRecovery(int amount)
    {
        // $01:D5EE sets the area holds and a fresh four-visit timer.
        FreezeForUpdates(4, [X2HealthAward] () => AwardX2Health(amount));
    }

    private void AdvanceX2HealthClock()
    {
        if (!AcquiringX2Health) return;

        // $08:BBD4 calls $BE18 before testing the hold. The charge
        // counter and the movement script do not advance with the palette.
        Player?.AdvancePickupPalette(OriginalGame.X2);
        if (OnFreezeComplete == ReleaseX2Health) return;

        if (FreezingFrameCounter == 1 && UseOriginalObjectSlots)
            foreach (var actor in aliveEntities)
                if (actor is Item { Collected: true, X2HealthRecovery: true } item &&
                    item is SmallHealthRecover or BigHealthRecover)
                    item.Visible = false;

        // $01:D62A tests current life before DEC, even on an award visit.
        if (Player == null || Player.Health <= 0)
        {
            OnFreezeComplete = ReleaseX2Health;
            FreezingFrames = FreezingFrameCounter + 1;
        }
    }

    private void AwardX2Health(int amount)
    {
        if (Player != null && Player.Health > 0)
        {
            Player.Health = FixedSingle.Min(Player.Health + 1, HealthCapacity);
            PlayHealthRecoveryTick();
            if (amount > 1 && Player.Health < HealthCapacity)
            {
                StartX2HealthRecovery(amount - 1);
                return;
            }
        }
        FreezeForUpdates(1, ReleaseX2Health);
    }

    private void ReleaseX2Health()
    {
        // $01:D65F clears the holds in the item pass. X and weapons
        // have already seen the previous hold. Later actors may run.
        holdPlayerForCurrentUpdate = holdPlayerWeaponsForCurrentUpdate = true;
    }
}
