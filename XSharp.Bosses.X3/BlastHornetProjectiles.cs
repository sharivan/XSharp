using XSharp.Engine.Entities;
using Body = XSharp.Bosses.X3.BlastHornetControl;

namespace XSharp.Bosses.X3;

/// <summary>Per-body mailboxes for the three X3 projectile $21 roles.</summary>
[XSharp.Serialization.Serializable]
public sealed class BlastHornetProjectiles
{
    public bool TrackerExpired { get; private set; }
    public bool TrackerLocked { get; private set; }
    public bool BeesReturned { get; private set; }
    public int PendingReturns { get; private set; }

    // $39:9E69 publishes the tracker's active phase to the projectile dispatcher.
    public static bool SwarmActive(Body.Phase phase) => phase is Body.Phase.TrackerWindup or
        Body.Phase.TrackerPose or Body.Phase.Signal or Body.Phase.Dispatch or Body.Phase.BeeDelay or
        Body.Phase.EndSignal or Body.Phase.WaitForBees;

    public void ObserveTracker(bool expired, bool locked)
    {
        // An acquiring tracker can still lock after an expiry indication. The two
        // bits also coexist when an already locked tracker finally retires.
        TrackerExpired |= expired;
        TrackerLocked |= locked;
    }

    public void ReturnBee(int remaining)
    {
        if (remaining + PendingReturns >= 4) return;
        PendingReturns++;
        BeesReturned = remaining + PendingReturns == 4;
    }

    public Body.Input Prepare(Body.Input input) => Prepare(input, X3BossProjectiles.FreeSlots());

    /// <summary>Consume callbacks exactly once, immediately before the admitted body tick.</summary>
    public Body.Input Prepare(Body.Input input, int freeSlots)
    {
        var prepared = input with
        {
            FreeShots = System.Math.Clamp(freeSlots, 0, 8),
            // $39:9DDD clears $36. $39:A1DA increments the launch argument $3B.
            // No positive write to $36 was found, so an active volley only takes slots.
            VolleyActive = false,
            TrackerFinished = TrackerLocked || TrackerExpired,
            ReturnedBees = PendingReturns
        };
        PendingReturns = 0;
        return prepared;
    }

    public void Interrupt(BlastHornet body)
    {
        foreach (var shot in Entity.Engine.Entities.OfType<BlastHornetProjectile>().ToArray())
            if (shot.Owner == body && !shot.MarkedToRemove)
                shot.Interrupt();
    }

    public void Launch(BlastHornet body, Body.ShotBatch batch)
    {
        if (batch.Kind == Body.ShotKind.Tracker)
        {
            // $39:A052..A067 clears $3F even on an unsuccessful tracker attempt.
            TrackerExpired = TrackerLocked = BeesReturned = false;
            PendingReturns = 0;
        }

        for (int index = 0; index < batch.Count; index++)
        {
            if (!X3BossProjectiles.TryCreate(batch.Origin, out BlastHornetProjectile shot))
            {
                // Only a host-side capacity change after Prepare can make a counted
                // allocation fail. Balance the bee already deducted by the body.
                if (batch.Kind == Body.ShotKind.Bee)
                    ReturnBee(body.Control.BeesRemaining);
                break;
            }
            shot.Launch(body, batch with { Origin = shot.Origin }, index);
        }
    }
}
