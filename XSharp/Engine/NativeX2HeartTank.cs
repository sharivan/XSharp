namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Keep the phase in the existing serialized freeze callback. Palette
    // clocks continue while the actor dispatch flags at $1F25..2B are set.
    private bool AcquiringX2HeartTank =>
        OnFreezeComplete == FirstX2HeartTankTick ||
        OnFreezeComplete == SecondX2HeartTankTick ||
        OnFreezeComplete == ReleaseX2HeartTank;

    private void StartNativeX2HeartTankAcquiring()
    {
        // X2 USA $01:E47F..E4CA. 80 setup updates followed by a four-count.
        if (Player == null || Player.Health <= 0 || HealthCapacity >= 32) return;
        PlayCollectionSound(Players.CollectionAudioAction.HeartTank);
        FreezeForUpdates(84, FirstX2HeartTankTick);
    }

    private void FirstX2HeartTankTick() => ApplyX2HeartTankTick(first: true);

    private void SecondX2HeartTankTick() => ApplyX2HeartTankTick(first: false);

    private void ApplyX2HeartTankTick(bool first)
    {
        // $01:E4CA..E501. Health and capacity advance together up to 32.
        if (Player != null && Player.Health > 0 && HealthCapacity < 32)
        {
            HealthCapacity++;
            Player.Health++;
            PlayHealthRecoveryTick();
        }

        if (first && Player != null && Player.Health > 0 && HealthCapacity < 32)
            FreezeForUpdates(4, SecondX2HeartTankTick);
        else
            FreezeForUpdates(1, ReleaseX2HeartTank);
    }

    private void ReleaseX2HeartTank()
    {
        // $01:E502 clears the flags after the player and weapon passes,
        // but before small effects. The saved action resumes next update.
        holdPlayerForCurrentUpdate = holdPlayerWeaponsForCurrentUpdate = true;
    }
}
