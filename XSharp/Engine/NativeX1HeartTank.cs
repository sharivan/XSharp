namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private void StartNativeX1HeartTankAcquiring()
    {
        // X1 USA $81:EAD3..EB1C:80 setup updates, then the initial four-count
        // health interval. Item contact occurs after player movement.
        if (Player == null || Player.Health <= 0 || HealthCapacity >= 32) return;
        PlayCollectionSound(Players.CollectionAudioAction.HeartTank);
        FreezeForUpdates(84, () => NativeX1HeartTankAcquiringStep(2));
    }

    private void NativeX1HeartTankAcquiringStep(int remaining)
    {
        // $81:EB2A..EB61 increments capacity/HP before command0C. The native
        // capacity limit can terminate a partially fulfilled two-point upgrade.
        if (Player != null && Player.Health > 0 && HealthCapacity < 32)
        {
            HealthCapacity++;
            Player.Health++;
            PlayHealthRecoveryTick();
            remaining--;
        }
        if (remaining > 0 && Player != null && Player.Health > 0 && HealthCapacity < 32)
            FreezeForUpdates(4, () => NativeX1HeartTankAcquiringStep(remaining));
        else
            FreezeForUpdates(1, CompleteNativeX1HeartTankAcquiring);
    }

    private void CompleteNativeX1HeartTankAcquiring()
    {
        // $81:EB62 restores dispatchers after this update's frozen player pass.
        // $84:9FAD restores the saved player state and performs one real RNG
        // draw before its ROM-mirror check; this is not a seed correction.
        HoldPlayerForCurrentUpdate();
        RNG.NextValue();
    }
}
