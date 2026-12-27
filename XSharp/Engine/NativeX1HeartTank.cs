using XSharp.Engine.Entities.Items;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // The camera can expose new slots during the pickup update. The
    // $1F13..18 dispatch holds defer initialization until restoration.
    internal bool AcquiringX1HeartTank => Freezing && (OnFreezeComplete == FirstX1HeartTankTick ||
        OnFreezeComplete == SecondX1HeartTankTick || OnFreezeComplete == CompleteNativeX1HeartTankAcquiring);

    private bool AcquiringX1PlacedTank => AcquiringX1HeartTank ||
        Freezing && OnFreezeComplete == CompleteNativeX1SubTankAcquiring;

    internal void StartNativeX1SubTankAcquiring()
    {
        // $81:E67A writes 80. All 80 decrements run before the restore visit.
        PlayCollectionSound(Players.CollectionAudioAction.SubTank);
        FreezeForUpdates(81, CompleteNativeX1SubTankAcquiring);
    }

    private void CompleteNativeX1SubTankAcquiring() => RestoreX1TankDispatchers();

    private void FirstX1HeartTankTick() => NativeX1HeartTankAcquiringStep(2);
    private void SecondX1HeartTankTick() => NativeX1HeartTankAcquiringStep(1);

    private void StartNativeX1HeartTankAcquiring()
    {
        // X1 USA $81:EAD3..EB1C:80 setup updates, then the initial four-count
        // health interval. Item contact occurs after player movement.
        if (Player == null || Player.Health <= 0 || HealthCapacity >= 32) return;
        PlayCollectionSound(Players.CollectionAudioAction.HeartTank);
        Player.BeginX1HeartHold();
        FreezeForUpdates(84, FirstX1HeartTankTick);
    }

    private void NativeX1HeartTankAcquiringStep(int remaining)
    {
        // $81:EB2A..EB61 increments capacity/HP before command0C. The native
        // capacity limit can terminate a partially fulfilled two-point upgrade.
        if (Player != null && Player.Health > 0 && HealthCapacity < 32)
        {
            HealthCapacity++;
            Player.Health++;
            // The heart dispatcher changes both values while normal HUD
            // updates are frozen. Rebuild the live meter without a HUD tick.
            if (HP is { Alive: true, MarkedToRemove: false } meter && !IsInterfaceEntity(meter))
                meter.RefreshPlayerHealth();
            PlayHealthRecoveryTick();
            remaining--;
            RetainNativeX1HeartGrant(remaining);
        }
        if (remaining > 0 && Player != null && Player.Health > 0 && HealthCapacity < 32)
            FreezeForUpdates(4, SecondX1HeartTankTick);
        else
            FreezeForUpdates(1, CompleteNativeX1HeartTankAcquiring);
    }

    // A freeze can also be started directly, without an item. Record a
    // grant only for a unique live owner on the actual award updates.
    private void RetainNativeX1HeartGrant(int remaining)
    {
        if (!UseOriginalObjectSlots || CurrentGame != XSharp.Engine.Content.OriginalGame.X1 || Entities == null)
            return;
        HeartTank owner = null;
        foreach (var actor in Entities)
        {
            if (actor is not HeartTank { Alive: true, MarkedToRemove: false, Collected: true, NativeTiming: true,
                CameraEventSlotAddress: not 0 } tank)
                continue;
            if (owner != null) return;
            owner = tank;
        }
        owner?.RetainX1Grant(remaining);
    }

    private void CompleteNativeX1HeartTankAcquiring()
    {
        Player?.EndX1HeartHold();
        RestoreX1TankDispatchers();
    }

    private void RestoreX1TankDispatchers()
    {
        // $81:EB62 and $81:E68E restore after this update's frozen player pass.
        // $84:9FAD restores the saved player state and performs one real RNG
        // draw before its ROM-mirror check; this is not a seed correction.
        HoldPlayerForCurrentUpdate();
        RNG.NextValue();
    }
}
