using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal bool ReloadingRoom { get; private set; }

    private bool UseX2ArrivalLimits => CurrentGame == OriginalGame.X2 &&
        (romLoaded || customLevel?.NativePaletteWrites == true);

    // $00:E5FD..E60C starts both upper limits at the entry camera Y.
    // A short room reload and a full stage load share this step.
    private void SetArrivalCameraTop()
    {
        if (!UseX2ArrivalLimits || CurrentCheckpoint is not { } room) return;
        var bounds = room.Hitbox;
        var top = room.CameraPos.Y;
        if (top > bounds.Top && top + Camera.Height <= bounds.Bottom)
            CameraConstraintsBox = new(bounds.Left, top, bounds.Width, bounds.Bottom - top);
    }

    // At the end of the beam $08:A628 calls $00:E67B. Restore both
    // $1E6A and $1E78 from checkpoint +$14 without easing or disturbing
    // the other edges. A scene that took over the beam owns its bounds.
    internal void ReleaseArrivalCameraTop()
    {
        if (!UseX2ArrivalLimits || CurrentCheckpoint is not { } room) return;
        var bounds = CameraConstraintsBox;
        var top = room.Hitbox.Top;
        if (bounds.Top != room.CameraPos.Y || top >= bounds.Top) return;
        var controller = NativeCameraBoundsController.FindX2(this);
        if (controller?.ReleaseArrivalTop(bounds.Top.Floor(), top.Floor()) == true) return;
        CameraConstraintsBox = new(bounds.Left, top, bounds.Width, bounds.Bottom - top);
    }

    /// <summary>The X2 and X3 rematch transporters clear map actors and
    /// rebuild the room. They do not start a new life or reset inventory.</summary>
    internal bool TryReloadRoom(ushort checkpoint) =>
        TryReloadRoom(checkpoint, Player?.CaptureRoomStock() ?? default);

    internal bool TryReloadRoom(ushort checkpoint, X3RoomStock stock)
    {
        if (ReloadingRoom || loadingLevel || CurrentGame is not (OriginalGame.X2 or OriginalGame.X3) ||
            Player is not { Alive: true, Dying: false, MarkedToRemove: false } departing ||
            departing.Health <= 0 || checkpoints == null || checkpoint >= checkpoints.Count)
            return false;

        var health = departing.Health;
        int lives = departing.Lives;
        ushort seed = RNG.Value;
        ReloadingRoom = true;
        try
        {
            LoadLevel(CurrentStage, checkpoint);
            // $00:9C5D clears X2's player work, including $0A0B. The
            // X3 short reload preserves the equipped weapon and its stock.
            if (CurrentGame == OriginalGame.X2)
                TrySelectWeapon(null);
            lastLives = lives;
            Player.QueueRoomArrival(health, lives, stock);
            SpawnPlayer();
            RNG.UpdateSeed(seed);
            return true;
        }
        finally
        {
            ReloadingRoom = false;
        }
    }
}
