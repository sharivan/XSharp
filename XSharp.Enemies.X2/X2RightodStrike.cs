using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher
{
    // $08:D7D5 returns on the first intersecting descriptor. $02:CA78
    // tests the selector only after that return. An earlier actor of any
    // other kind therefore prevents a later match for this visit.
    internal Rightod FirstLightningReceiver(Box area) => FirstEnemyContact(area, null) as Rightod;

    // The pipe calls the same scanner, after Morgun has published its
    // outgoing tail in place of the body for this visit ($02:BC85).
    internal bool GasReachesFlame(GasPipe pipe) =>
        FirstEnemyContact(pipe.Hitbox.RoundOriginToFloor(), pipe) is Morgun { ControllerAge: >= 2 };

    private Sprite FirstEnemyContact(Box area, GasPipe pipe)
    {
        if (enemySlots is not { UsesNativeSlots: true })
            return null;
        ushort first = ushort.MaxValue;
        Sprite receiver = null;
        foreach (var actor in Engine.Entities.OfType<Sprite>())
        {
            if (actor == pipe || !actor.Alive || actor.MarkedToRemove || actor.Invincible ||
                !enemySlots.TryGetOwnedSlot(actor.Index, out var slot) || slot.Address >= first)
                continue;
            bool overlaps = pipe != null && actor is Morgun { ControllerAge: >= 2 } morgun
                ? morgun.HasFlameContact(area)
                : X2RightodLightning.Reaches(area, actor);
            if (!overlaps)
                continue;
            first = slot.Address;
            receiver = actor;
        }
        return receiver;
    }
}

public sealed partial class X2RightodLightning
{
    [NamedSnapshotOnly] private bool struckReceiver;

    internal static bool Reaches(Box area, Sprite candidate)
    {
        for (int i = 0; i < candidate.HitboxPartCount; ++i)
        {
            var box = candidate.GetHitboxPart(i).RoundOriginToFloor();
            if (box.Width > 0 && box.Height > 0 && area.IsOverlaping(box, BoxSide.BORDERS, BoxSide.BORDERS))
                return true;
        }
        return false;
    }

    private void ResolveStrike(X2ActorDispatcher dispatcher)
    {
        // $02:C938 sees the previous +$0E but the new position. The
        // $06:CD6A attack center is +1,+5, distinct from the foot probe.
        if (!drawRequested)
            return;
        Box area = new(Origin.RoundToFloor() + (1, 5), (-9, -18), (9, 18));
        var source = image?.Target;
        if (source is { Alive: true, MarkedToRemove: false } &&
            Engine.Player is { Alive: true, Dying: false, NoClip: false, MountedVehicle: null } player &&
            !player.X2EnemyContactBlocked && Reaches(area, player))
        {
            source.Origin = Origin;
            source.Hurt(player, 4);
        }

        // $02:CA70 runs after $08:D752 even if X was hurt. Only the
        // enemy scan observes the sender's +$30 and the one-hit latch.
        if (struckReceiver || source is { Invincible: true } ||
            dispatcher.FirstLightningReceiver(area) is not { } receiver)
            return;
        receiver.StruckByLightning();
        struckReceiver = true;
    }
}
