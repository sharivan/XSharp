using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

/// <summary>The original fortress selects an encounter by checkpoint.
/// A boss can request a return only for the room that admitted it.</summary>
public interface IX2RematchBoss
{
    byte RematchCheckpoint { get; }
}

public abstract partial class BaseEngine
{
    private byte localX2RematchMask;

    internal byte X2RematchMask
    {
        get => GameManager?.Context.X2RematchMask ?? localX2RematchMask;
        set
        {
            if (GameManager != null) GameManager.Context.X2RematchMask = value;
            else localX2RematchMask = value;
        }
    }

    internal ushort PrepareX2RematchProgress(ushort level, ushort point)
    {
        if (ReloadingRoom) return point;
        // $1FD9 survives the completed hub's handoff to the final visit.
        if (CurrentGame == OriginalGame.X2 && level == 5 && !gameOver && X2RematchMask == 0xFF &&
            GameManager?.Context is CampaignContext { NativeStageVariant: 4 } &&
            CurrentLevelPackage?.NativeControllersEnabled == true &&
            CurrentStageVariant is Levels.StageVariant.Automatic or Levels.StageVariant.X2Final)
            return point;
        if (CurrentGame != OriginalGame.X2 || level != 12 || !respawning || gameOver ||
            CurrentLevelPackage?.NativeControllersEnabled == false)
        {
            X2RematchMask = 0;
            return point;
        }
        // $00:99BD even returns an entrance death to the hub. An old
        // package without the additional checkpoint must still load.
        return checkpoints is { Count: > 1 } ? (ushort)1 : point;
    }

    internal void PlaceX2RematchExit(Vector origin)
    {
        if (CurrentGame != OriginalGame.X2 || CurrentStage != 12 || checkpoints is not { Count: > 1 }) return;
        var exit = Entities.Create<X2RematchExit>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        exit.Place(respawnable: false);
    }

    internal void FinishX2Rematches(Player player)
    {
        if (CurrentGame != OriginalGame.X2 || CurrentStage != 12 || player != Player || player.StageExitActive ||
            !player.Alive || player.Dying || player.Health <= 0) return;
        // $2A:EFF2 increments $1F36 and writes $1FAE, leaving the
        // checkpoint selector alone. $00:9938 then starts the room timer.
        if (GameManager?.Context is CampaignContext campaign) campaign.NativeStageVariant = 4;
        if (CurrentLevelDefinition != null) GameManager?.CompleteStage(CurrentLevelDefinition.Id);
        player.X2VictoryBypass = SkipX2VictoryPose();
        player.BeginX2Victory();
    }

    internal void PlaceX2RematchPad(byte selector, Vector origin)
    {
        if (CurrentGame != OriginalGame.X2 || CurrentStage != 12 || checkpoints == null || selector >= checkpoints.Count ||
            !X2RematchPad.IsSelector(selector)) return;
        var marker = Entities.Create<X2RematchMarker>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        marker.Selector = selector;
        marker.Place(respawnable: false);
    }

    internal bool InX2RematchRoom => CurrentGame == OriginalGame.X2 && CurrentStage == 12 &&
        CurrentCheckpoint is { Point: >= 2 and <= 9 } room && IsX2RematchRoom((byte)room.Point);

    public bool IsX2RematchRoom(byte point) =>
        CurrentGame == OriginalGame.X2 && CurrentStage == 12 && point is >= 2 and <= 9 &&
        CurrentCheckpoint?.Point == point && (X2RematchMask & X2RematchPad.Mask(point)) == 0;

    private void TryFinishX2Rematch(Boss actor, Player player)
    {
        if (actor is not IX2RematchBoss rematch || !IsX2RematchRoom(rematch.RematchCheckpoint) ||
            player != Player || player is not { Alive: true, Dying: false } || player.Health <= 0 ||
            checkpoints is not { Count: > 1 }) return;
        RequestRoomTransfer(new X2RematchReturn(this, rematch.RematchCheckpoint));
    }

    // The per-boss branches set the relevant $1FD9 bit, then $08:E2F1
    // selects checkpoint one. A failed reload cannot consume a victory.
    private sealed class X2RematchReturn(BaseEngine engine, byte point) : IRoomTransferSource
    {
        public void Complete()
        {
            if (!engine.IsX2RematchRoom(point)) return;
            byte previous = engine.X2RematchMask;
            engine.X2RematchMask |= X2RematchPad.Mask(point);
            if (!engine.TryReloadRoom(1))
                engine.X2RematchMask = previous;
            else if (Consts.ENABLE_OST)
                engine.ResumeStageMusic(OriginalGame.X2, 0x2C);
        }
    }
}
