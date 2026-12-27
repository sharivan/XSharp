using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher : IMovieActorSource
{
    // Never prepare a pool or claim a record from the trace. Imported opaque
    // slots lack managed owners and must remain unlinked in the diagnostics.
    object IMovieActorSource.DescribeMovieActor(Entity actor)
    {
        List<ushort> ownedSlots = null;
        void Observe(ContentObjectSlotPool pool)
        {
            if (pool != null && pool.TryGetOwnedSlot(actor.Index, out var slot))
                (ownedSlots ??= []).Add(slot.Address);
        }
        Observe(enemySlots);
        Observe(projectileSlots);
        object controller = null;
        int? dispatch = null;
        string pool = null;
        switch (actor)
        {
            case Scriver { UseOriginalControl: true } scriver:
                controller = scriver.OriginalState;
                break;
            case Aclanda aclanda:
                controller = aclanda.OriginalState;
                break;
            case AclandaProjectile shot:
                controller = shot.OriginalState;
                break;
            case Beetron { WaitingForContact: true } beetron when ownedSlots != null:
                pool = "enemy";
                dispatch = beetron.Definition.Art.EventId;
                controller = new { waiting = beetron.WaitingForContact, beetron.FirstLink, beetron.SecondLink };
                break;
            case X2BeetronCompanion partner:
                controller = new
                {
                    partner.Tracking, cell = partner.Tracking ? (int?)null : partner.IdleCell,
                    remaining = partner.Tracking ? (int?)null : partner.Remaining
                };
                break;
            case X2VolcanoTransfer transfer when ownedSlots != null:
                pool = "enemy";
                dispatch = 2;
                controller = new
                {
                    phase = transfer.Phase.ToString(), transfer.Page, transfer.Remaining, pending = transfer.RequestPending
                };
                break;
            case X2RightodLightning lightning when ownedSlots != null:
                controller = new
                {
                    step = lightning.WaitKnown ? lightning.Step : (byte?)null,
                    remaining = lightning.WaitKnown && lightning.Step == 2 ? lightning.Remaining : (byte?)null,
                    lightning.Skipped
                };
                break;
            case X2WeatherHelper helper when ownedSlots != null:
                controller = new { owner = helper.OwnerSlot, helper.Response };
                break;
            case X2EnemyDebris debris:
                // Hanged Reploid uses the first fragment table even though
                // its high bit requests randomized velocity ($01:C2D9/01:F085).
                dispatch = debris.FragmentSubtype switch
                {
                    >= 6 and <= 10 or >= 0x94 and <= 0x99 => 0x2B,
                    >= 22 and <= 28 or >= 39 and <= 42 => 0x37,
                    _ => null
                };
                controller = debris.OriginalState;
                break;
            case X2EnemyExplosion explosion:
                controller = explosion.OriginalState;
                break;
            case ContentEnemy enemy when ownedSlots != null && enemy.Definition.ActorType == actor.GetType() &&
                    string.Equals(enemy.Definition.Art.Game, "X2", StringComparison.OrdinalIgnoreCase):
                // X2EnemyRoster.Register binds these exact actor types by EventId.
                pool = "enemy";
                dispatch = enemy.Definition.Art.EventId;
                break;
            case INativeProjectileContact { ProjectileGame: OriginalGame.X2 } projectile when ownedSlots != null:
                pool = "projectile";
                dispatch = projectile.NativeProjectileId;
                break;
            default:
                if (ownedSlots == null) return null;
                break;
        }
        if (ownedSlots != null && controller == null)
            controller = MovieController(actor);
        return new { ownedSlots, pool, dispatch, controller, facingRight = actor.Direction == Direction.RIGHT };
    }

    // Some actors store their controller on a linked logical entity, whose
    // lifetime is separately recorded by MovieSceneTrace. Inspect existing
    // links without invoking the body's lazy Control or EnsureControl getter.
    private object MovieController(Entity actor)
    {
        T Find<T>() where T : Entity, IEntityUpdateOwner
        {
            T found = null;
            foreach (var candidate in Engine.Entities.OfType<T>())
            {
                if (candidate.MarkedToRemove || !ReferenceEquals(candidate.UpdateOwner, actor))
                    continue;
                if (found != null) return null;
                found = candidate;
            }
            return found;
        }

        switch (actor)
        {
            case DiskBoy08 when Find<DiskBoyControl>()?.Motion is { } body:
                return new
                {
                    body.State, body.Step, body.Timer, body.ProximityBand, body.ShieldCondition,
                    body.ShieldVisible, body.DiskOutstanding, body.Animation
                };
            case DiskBoyShield { Motion: { } shield } child:
                return new
                {
                    shield.State, shield.Step, shield.Health, shield.Animation,
                    owner = child.Owner?.Target?.Slot.Address
                };
            case DiskBoyProjectile { Motion: { } disk } shot:
                return new
                {
                    disk.State, disk.Wait, disk.Lifetime, disk.Animation,
                    owner = shot.Owner?.Target?.Slot.Address
                };
            case HangedReploid hanger when Find<HangedReploidControl>() is
                    { Defeat: HangedReploidDefeat.None, Motion: { } hanging }:
                return new
                {
                    hanging.State, hanging.Step, hanging.Animation,
                    support = HangedReploidSupport.Find(hanger)?.Address ?? 0
                };
            case GarakutaRobot when Find<GarakutaRobotControl>()?.Motion is { } robot:
                return new
                {
                    robot.Mode, robot.Step, robot.Layer, robot.Remaining, robot.SpawnIndex,
                    robot.Hidden, robot.Animation
                };
            case GarakutaPiece { Motion: { } piece } part:
                return new
                {
                    piece.Subtype, piece.Arrivals, piece.Animation,
                    owner = part.Body?.Target is { } source && enemySlots.TryGetOwnedSlot(source.Index, out var slot)
                        ? slot.Address : (ushort?)null
                };
            default:
                return null;
        }
    }
}
