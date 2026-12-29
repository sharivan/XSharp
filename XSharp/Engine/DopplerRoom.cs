using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private byte localDopplerPad, localDopplerCompletion;

    // $39:A2D0 samples the completion mask once. The room keeps its decision
    // even after the dispenser retires and the last pad leaves the camera.
    public bool DopplerHubLocked { get; private set; }

    public void InitializeDopplerHubDoors() =>
        DopplerHubLocked = CurrentGame == OriginalGame.X3 && CurrentStage == 12 &&
            DopplerCompletionMask != byte.MaxValue;

    public byte DopplerCompletionMask
    {
        get => GameManager?.Context.DopplerCompletionMask ?? localDopplerCompletion;
        internal set
        {
            if (GameManager != null) GameManager.Context.DopplerCompletionMask = value;
            else localDopplerCompletion = value;
        }
    }

    internal DopplerRoute? ActiveDopplerRematch
    {
        get => DopplerRoute.Select(GameManager?.Context.DopplerPad ?? localDopplerPad);
        set
        {
            byte pad = value?.Pad ?? 0;
            if (GameManager != null) GameManager.Context.DopplerPad = pad;
            else localDopplerPad = pad;
        }
    }

    internal ushort PrepareDopplerProgress(ushort level, ushort point)
    {
        DopplerHubLocked = false;
        if (ReloadingRoom) return point;
        ActiveDopplerRematch = null;
        if (CurrentGame != OriginalGame.X3 || level != 12 || !respawning || gameOver)
        {
            DopplerCompletionMask = 0;
            return point;
        }
        // $00:9D2F. A retry with lives remaining uses the hub after
        // any nonzero checkpoint, including the independent room 7.
        return point == 0 ? (ushort)0 : (ushort)1;
    }

    internal void AddDopplerPad(byte number, Vector origin)
    {
        if (CurrentGame != OriginalGame.X3 || CurrentStage != 12 || DopplerRoute.Select(number) == null) return;
        var pad = Entities.Create<DopplerPad>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        pad.Pad = number;
        pad.Place(respawnable: false);
    }

    internal bool TryEnterDopplerRoom(byte pad) =>
        TryEnterDopplerRoom(pad, Player?.CaptureRoomStock() ?? default);

    internal bool TryEnterDopplerRoom(byte pad, X3RoomStock stock)
    {
        if (CurrentGame != OriginalGame.X3 || CurrentStage != 12 || ActiveDopplerRematch.HasValue ||
            DopplerRoute.Select(pad) is not { } route || (DopplerCompletionMask & route.Mask) != 0)
            return false;

        ActiveDopplerRematch = route;
        if (TryReloadRoom(route.Checkpoint, stock)) return true;
        ActiveDopplerRematch = null;
        return false;
    }

    private DopplerRoute? SelectedDopplerRoom()
    {
        if (CurrentGame != OriginalGame.X3 || CurrentStage != 12 || ActiveDopplerRematch is not { } route ||
            (DopplerCompletionMask & route.Mask) != 0) return null;
        int point = loadingLevel ? customCheckpoint : CurrentCheckpoint?.Point ?? customCheckpoint;
        return point == route.Checkpoint ? route : null;
    }

    /// <summary>Place the selected rematch without subscribing it to stage
    /// victory. The three rejected records in room 6 still reserve their
    /// original enemy positions until the first dispatch.</summary>
    public Enemy CreateDopplerCandidate<T>(ushort markerId, Vector origin) where T : Boss, new()
    {
        if (SelectedDopplerRoom() is not { } selected || DopplerRoute.ForActor(markerId) is not { } marker ||
            marker.Checkpoint != selected.Checkpoint) return null;

        Enemy actor;
        if (marker.Room == selected.Room)
        {
            var chosen = Entities.Create<T>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            chosen.RematchPad = selected.Pad;
            actor = chosen;
        }
        else
            actor = Entities.Create<DopplerRejectedCandidate>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;

        actor.Place(respawnable: false);
        return actor;
    }

    internal bool AdmitDopplerBoss(Boss actor)
    {
        if (BossBattle && Boss == actor) return true;
        if (SelectedDopplerRoom() is not { } route || route.Pad != actor.RematchPad)
        {
            actor.Kill();
            return false;
        }
        // Startup actions $22 and $1E leave the matching slot pending.
        if (Player is not { Alive: true, Dying: false, State: PlayerState.STAND } ||
            Player.Health <= 0 || !TryBeginPlacedBoss(actor, true)) return false;
        actor.BossDefeatedEvent += FinishDopplerRematch;
        return true;
    }

    private void FinishDopplerRematch(Boss actor, Player player)
    {
        actor.BossDefeatedEvent -= FinishDopplerRematch;
        if (SelectedDopplerRoom() is not { } route || route.Pad != actor.RematchPad ||
            player != Player || player.Dying || player.Health <= 0 || !RequestRoomTransfer(new HubReturn(this)))
            return;
        // $04:D8E1 issues the stage command with the old checkpoint and mask.
        ResumeStageMusic(OriginalGame.X3, 0x29);
        DopplerCompletionMask |= route.Mask;
        ActiveDopplerRematch = null;
    }

    private sealed class HubReturn(BaseEngine engine) : IRoomTransferSource
    {
        public void Complete() => engine.TryReloadRoom(1);
    }
}
