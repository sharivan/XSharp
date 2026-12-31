using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional arrival that owns the native READY sequence and
/// replaces the following teleport. The stage chooses the arrival once.</summary>
public interface IStageArrival
{
    /// <summary>Some arrivals use the opening clock for camera work
    /// and draw their own banner only after the player lands.</summary>
    bool ShowOpeningReady => true;
    bool ShowPlayerHealth => true;
    bool TryBeginReady();
    void AdvanceReady(bool release);
    bool TryBeginPlayer(Player player);
}

public partial class Player
{
    internal bool HidesArrivalHealth => sceneInputOwner?.Target is
        { Alive: true, MarkedToRemove: false } and IStageArrival { ShowPlayerHealth: false };

    private bool TryStartStageArrival()
    {
        if (Engine.Editing || NoClip || Engine.ReadyHUD?.Arrival is not Entity owner ||
            owner is not IStageArrival arrival || !arrival.TryBeginPlayer(this))
            return false;

        // A spawn does not become Alive until OnPostSpawn. Reserve the
        // ordinary scene lock here so no input slips through on visit one.
        sceneInputOwner = Engine.Entities.GetReferenceTo(owner);
        spawning = false;
        spawnCollisionUpdatesRemaining = 0;
        CanGoOutOfCameraBounds = true;
        Velocity = Vector.NULL_VECTOR;
        SetState(PlayerState.STAND, Direction.RIGHT, 0);
        return true;
    }

    /// <summary>Only the scene controlling this arrival may end the
    /// collision bypass, independently of the ordinary teleport timer.</summary>
    public void EndArrivalBypass(Entity owner)
    {
        if (owner is IStageArrival && sceneInputOwner?.Target == owner)
            CheckCollisionWithWorld = CheckCollisionWithSolidSprites = true;
    }
}
