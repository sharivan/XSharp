using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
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
    [NamedSnapshotOnly] private byte x2ArrivalSteps;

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
        // $00:9D6E starts a fresh player slot. Initialization ($22/00)
        // and the first beam dispatch ($22/02) do not integrate position.
        bool hub = Engine.CurrentGame == OriginalGame.X2 && Engine.CurrentStage == 12 &&
            Engine.CurrentCheckpoint?.Point == 1;
        x2ArrivalSteps = hub || Engine.CurrentCheckpoint is { Point: >= 2 and <= 9 } point &&
            Engine.IsX2RematchRoom((byte)point.Point) ? (byte)2 : (byte)0;
        if (stock.Active && Engine.CurrentGame == OriginalGame.X3 && Engine.NativeHyperChargeSelected)
        {
            RestoreNativeBusterCharge(new(0, 0, 0, 0, 0, stock.First, stock.Second, stock.Saber));
            RestoreHyperCharge(new(6));
        }
    }

    internal bool StartingX2Rematch => x2ArrivalSteps == 2 && Engine.InX2RematchRoom;

    private bool X2RematchTakesOverBeam => inputLocked && Engine.BossIntroducing && state == PlayerState.SPAWN &&
        Engine.Boss is IX2RematchBoss room && Engine.IsX2RematchRoom(room.RematchCheckpoint);

    private bool PrepareX2RematchArrival()
    {
        if (!spawning || NoClip)
        {
            x2ArrivalSteps = 0;
            return false;
        }
        // A rematch which posts $1E before the end of the beam hands
        // the descent to the scene on the next player visit. The oil
        // surface supports that action, but cannot stop a teleport.
        if (X2RematchTakesOverBeam)
        {
            if (Engine.Paused) return true;
            spawning = false;
            x2ArrivalSteps = spawnCollisionUpdatesRemaining = 0;
            CheckCollisionWithWorld = CheckCollisionWithSolidSprites = true;
            Velocity = Vector.NULL_VECTOR;
            return false;
        }
        if (x2ArrivalSteps == 0) return false;
        if (!Engine.Paused) x2ArrivalSteps--;
        Velocity = x2ArrivalSteps == 0 ? Physics.TeleportSpeed * Vector.DOWN_VECTOR : Vector.NULL_VECTOR;
        sceneControlPrepared = true;
        sceneControlMotion = Vector.NULL_VECTOR;
        sceneControlPose = PlayerState.SPAWN;
        return true;
    }

    internal FixedSingle ConsumeRoomArrivalHealth()
    {
        if (roomArrivalHealth <= 0)
        {
            x2ArrivalSteps = 0;
            return Engine.HealthCapacity;
        }
        var health = roomArrivalHealth;
        Lives = roomArrivalLives;
        roomArrivalHealth = 0;
        roomArrivalLives = 0;
        return health;
    }
}
