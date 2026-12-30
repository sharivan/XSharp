using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal bool ReloadingRoom { get; private set; }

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
