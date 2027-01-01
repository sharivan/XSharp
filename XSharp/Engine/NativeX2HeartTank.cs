using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Keep the phase in the existing serialized freeze callback. Palette
    // clocks continue while the actor dispatch flags at $1F25..2B are set.
    internal bool AcquiringX2HeartTank => Freezing &&
        (OnFreezeComplete == FirstX2HeartTankTick ||
         OnFreezeComplete == SecondX2HeartTankTick ||
         OnFreezeComplete == ReleaseX2HeartTank);

    // Contact follows movement. The two award callbacks reset the
    // counter while the hold is active. Release follows a held visit.
    internal bool DispatchingX2HeartTank => AcquiringX2HeartTank
        ? OnFreezeComplete != FirstX2HeartTankTick || FreezingFrameCounter > 1
        : OnFreezeComplete == ReleaseX2HeartTank && IsPlayerUpdateHeld(Player);

    private void AdvanceX2HeartEffects(bool restricted)
    {
        if (restricted)
        {
            // $08:BBD4 visits $BE18 before testing the movement hold,
            // including on the visit that clears it in the item pass.
            Player?.AdvancePickupPalette(OriginalGame.X2);
        }
        else
        {
            // Contact follows the player dispatch. Finish the follower
            // copies and the small palette pass before suspending the host.
            Player?.AdvanceX2ArmorFollowers();
            AdvanceOpeningPalettes();
        }

        if (CurrentGame != OriginalGame.X2 || CurrentStage != 2 || Player == null)
            return;
        IX2WeatherSource.Find(Player)?.ObserveHeartTankPass(restricted);
    }

    private void StartNativeX2HeartTankAcquiring()
    {
        // X2 USA $01:E47F..E4CA. 80 setup updates followed by a four-count.
        if (Player == null || Player.Health <= 0 || HealthCapacity >= 32) return;
        // $00:CF2F tests the small pool gate before the item sets it.
        // Freezing this visit will suppress the usual post-camera update.
        AdvanceX2HeartEffects(restricted: false);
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
            // $01:E4CA updates $09FF and $1FD1 during the hold. The HUD
            // does not run its usual post-think until the player resumes.
            if (HP is { Alive: true, MarkedToRemove: false } meter && !IsInterfaceEntity(meter))
                meter.RefreshPlayerHealth();
            PlayHealthRecoveryTick();
        }

        if (first && Player != null && Player.Health > 0 && HealthCapacity < 32)
            FreezeForUpdates(4, SecondX2HeartTankTick);
        else
            FreezeForUpdates(1, ReleaseX2HeartTank);
    }

    private void ReleaseX2HeartTank()
    {
        // $01:E502 clears the gates after the player, weapon and positive
        // small-slot passes. The saved action resumes next update.
        holdPlayerForCurrentUpdate = holdPlayerWeaponsForCurrentUpdate = true;
    }
}
