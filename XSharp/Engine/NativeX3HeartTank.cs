using XSharp.Engine.Content;
using XSharp.Serialization;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // $01:E980..EA1A. Keep the hold, reward visits and queued restoration
    // in the existing serialized screen timer and named completion callback.
    private const int X3HeartWait = 80;
    private const int X3HeartInterval = 4;

    internal bool AcquiringX3HeartTank => Freezing && OnFreezeComplete == ReleaseX3HeartTank;

    // Contact queues the hold after the player pass. On release the player has
    // already waited, and the queued restoration is consumed on the next update.
    internal bool DispatchingX3HeartTank => OnFreezeComplete == ReleaseX3HeartTank &&
        (Freezing ? FreezingFrameCounter > 1 : IsPlayerUpdateHeld(Player));

    [NotSerializable]
    private bool resumingX3HeartTank;
    internal bool ResumingX3HeartTank => resumingX3HeartTank;

    private void StartNativeX3HeartTankAcquiring()
    {
        // $01:E968..E97F checks capacity after the item has committed ownership.
        if (Player == null || Player.Health <= 0 || HealthCapacity >= 32) return;
        x3RecoveryStarted = true;
        PlayCollectionSound(Players.CollectionAudioAction.HeartTank);
        FreezeForUpdates(X3HeartWait + 2 * X3HeartInterval + 1, ReleaseX3HeartTank);
    }

    private void AdvanceX3HeartTankClock()
    {
        resumingX3HeartTank = false;
        if (OnFreezeComplete == null || OnFreezeComplete != ReleaseX3HeartTank) return;
        if (!Freezing)
        {
            // $04:D130 queues the saved action after the player pass.
            // Consume the request once, on the next player update.
            OnFreezeComplete = null;
            if (PlayerProfile.SourceGame == OriginalGame.X3)
            {
                resumingX3HeartTank = true;
                Player?.ResumeX3HeartTankMotion();
            }
            return;
        }

        // Action $18 holds the pose and motion, but $04:8207 still services
        // the charge palette, including on the last held player update.
        Player?.AdvanceX3HeartTankPalette();
        int visit = FreezingFrameCounter;
        if (visit <= X3HeartWait || visit >= FreezingFrames) return;

        // $01:E9C2 checks HP on each visit to the increment phase, even
        // when its four-count has not yet expired.
        if (Player == null || Player.Health <= 0 || HealthCapacity >= 32)
        {
            FreezingFrames = visit + 1;
            return;
        }
        if ((visit - X3HeartWait) % X3HeartInterval != 0) return;

        HealthCapacity++;
        Player.Health++;
        PlayHealthRecoveryTick();
        if (HealthCapacity >= 32)
            FreezingFrames = visit + 1;
    }

    // $01:E9FA clears the dispatch gates in the item pass. The normal
    // weapon pass and player have already waited. The late pool can run.
    private void ReleaseX3HeartTank() => FinishX3Recovery();
}
