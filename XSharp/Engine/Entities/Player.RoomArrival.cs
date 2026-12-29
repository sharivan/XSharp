using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Serialization;

namespace XSharp.Engine.Entities;

// $00:9F41 saves the shot tiers separately from the player's current
// charge clock. Only Hyper Charge with a nonzero +BE restores the stock.
[XSharp.Serialization.Serializable]
internal readonly record struct X3RoomStock(bool Active, byte First, byte Second, byte Saber);

public partial class Player
{
    [NamedSnapshotOnly] private FixedSingle roomArrivalHealth;
    [NamedSnapshotOnly] private int roomArrivalLives;

    internal X3RoomStock CaptureRoomStock()
    {
        if (Engine.CurrentGame != OriginalGame.X3 || !Engine.NativeHyperChargeSelected || !HyperChargeActive)
            return default;
        var slots = NativeBusterChargeState;
        return new(true, slots.FirstStored, slots.SecondStored, slots.SaberStored);
    }

    // Short reloads schedule a new player and dispatch it on the next
    // visit. $00:9F96 restores the three stored shots here. The ordinary
    // player initialization ($04:80CC..80D0) then clears all three, but
    // the separate +BE resume latch survives through the landing.
    internal void QueueRoomArrival(FixedSingle health, int lives, X3RoomStock stock)
    {
        roomArrivalHealth = health;
        roomArrivalLives = lives;
        if (stock.Active && Engine.CurrentGame == OriginalGame.X3 && Engine.NativeHyperChargeSelected)
        {
            RestoreNativeBusterCharge(new(0, 0, 0, 0, 0, stock.First, stock.Second, stock.Saber));
            RestoreHyperCharge(new(6));
        }
    }

    internal FixedSingle ConsumeRoomArrivalHealth()
    {
        if (roomArrivalHealth <= 0) return Engine.HealthCapacity;
        var health = roomArrivalHealth;
        Lives = roomArrivalLives;
        roomArrivalHealth = 0;
        roomArrivalLives = 0;
        return health;
    }
}
