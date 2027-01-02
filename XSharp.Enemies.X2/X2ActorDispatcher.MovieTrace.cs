using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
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
            case ArmorCapsule { Game: OriginalGame.X2 } capsule when ownedSlots != null:
                pool = "enemy";
                dispatch = 0x4D;
                if (capsule.X2ControlState is { } state)
                    controller = new
                    {
                        phase = state.Phase.ToString(), state.Animation, state.Entry, state.AnimationRemaining,
                        acquisition = state.Acquisition?.Phase.ToString(), remaining = state.Acquisition?.Remaining,
                        walkoutEntry = state.Acquisition?.WalkoutEntry,
                        walkoutRemaining = state.Acquisition?.WalkoutRemaining
                    };
                break;
            case X2ArmorCapsuleOverlayEffect overlay when ownedSlots != null:
                pool = "enemy";
                dispatch = 0x4E;
                if (overlay.ControlState is { } reward)
                    controller = new
                    {
                        part = reward.Part.ToString(), reward.Outbound, phase = reward.Phase.ToString(),
                        reward.Entry, reward.Remaining
                    };
                break;
            case Scriver { UseOriginalControl: true } scriver:
                controller = scriver.OriginalState;
                break;
            // $07:A71D installs the linked companion as enemy $18.
            // Its owner and role are distinct from body $17 in this bank.
            case CroakerHopperCompanion when ownedSlots != null:
                pool = "enemy";
                dispatch = 0x18;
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
            case SeaCanthllerPart when enemySlots != null && enemySlots.TryGetOwnedSlot(actor.Index, out _):
                // $07:D7D0..D7F0 claims a type $2A enemy record before
                // $03:90D0 can defer setup while slot one is active.
                pool = "enemy";
                dispatch = 0x2A;
                break;
            case X2BeetronCompanion partner:
                controller = new { partner.Tracking, partner.Cell, remaining = partner.ClockRemaining };
                break;
            case MagneticScrap { IsSmallEffect: true } scrap:
                pool = "effect";
                dispatch = 0x1A;
                var flight = scrap.OriginalState;
                controller = new
                {
                    kind = scrap.Kind.ToString(), flight.Initialized, flight.Upward,
                    flight.Speed, flight.Target, flight.UpperY, flight.LowerY
                };
                break;
            case MagneticField { HasX2Slot: true } field:
                pool = "effect";
                dispatch = 0x1B;
                controller = new { field.EmissionDelay };
                break;
            case X2MagneticTransfer scenery when ownedSlots != null:
                pool = "enemy";
                dispatch = 2;
                controller = new
                {
                    phase = scenery.Phase.ToString(), scenery.Page, scenery.Remaining, pending = scenery.RequestPending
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
                pool = "enemy";
                dispatch = 0x2B;
                controller = lightning.DescribeLightning();
                break;
            case X2WeatherHelper helper when ownedSlots != null:
                controller = new { owner = helper.OwnerSlot, helper.Response };
                break;
            case SoleSolarLink link:
                // Frame.OwnedSlots already observes this shared effect bank.
                pool = "effect";
                dispatch = 0x10;
                controller = link.DescribeSolarLink();
                break;
            case X2EnemyDebris debris:
                // Hanged Reploid uses the first fragment table even though
                // its high bit requests randomized velocity ($01:C2D9/01:F085).
                dispatch = debris.FragmentSubtype switch
                {
                    >= 6 and <= 10 or >= 0x94 and <= 0x99 => 0x2B,
                    >= 0xA0 and <= 0xA4 or >= 0xF7 and <= 0xF9 => 0x2B,
                    >= 0xAE and <= 0xB3 => 0x2B,
                    // Sea Canthller $03:974A..9754 sets $2B before $01:F12A repurposes +0B.
                    >= 0x64 and <= 0x66 => 0x2B,
                    >= 22 and <= 28 or >= 39 and <= 42 => 0x37,
                    _ => null
                };
                controller = debris.OriginalState;
                break;
            case X2EnemyExplosion explosion:
                controller = explosion.OriginalState;
                break;
            case TubamailLaunch { Alive: true } jet:
                pool = "effect";
                dispatch = 0x10;
                controller = new
                {
                    subtype = 0x25, state = 0x16,
                    animationRemaining = jet.Pose.Remaining, animationFlags = jet.Pose.Flags,
                    animationFrame = jet.Pose.Frame, animationScript = jet.Pose.ScriptAddress
                };
                break;
            case CannonDriverAmbient { IsTubamailTrail: true, Motion: { } trail }:
                pool = "effect";
                dispatch = 0x10;
                controller = new
                {
                    subtype = 0x14, state = 0x10,
                    animationRemaining = trail.Animation.Remaining, animationFlags = trail.Animation.Flags,
                    animationFrame = trail.Animation.Frame, animationScript = trail.Animation.ScriptAddress
                };
                break;
            case Tubamail child when ownedSlots != null:
                // The child shares $57's graphics definition but runs the $58 handler.
                pool = "enemy";
                dispatch = 0x58;
                controller = child.FallingState;
                break;
            case ContentEnemy enemy when ownedSlots != null && enemy.Definition.ActorType == actor.GetType() &&
                    string.Equals(enemy.Definition.Art.Game, "X2", StringComparison.OrdinalIgnoreCase):
                // $6A borrows the timed pipe's graphics but has a distinct handler.
                pool = "enemy";
                dispatch = enemy is GasPipe { ContinuousFire: true } ? 0x6A : enemy.Definition.Art.EventId;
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
        T Find<T>() where T : Entity, IEntityUpdateOwner =>
            FindLinked<T>(candidate => ReferenceEquals(candidate.UpdateOwner, actor));

        T FindLinked<T>(Func<T, bool> linked) where T : Entity
        {
            T found = null;
            foreach (var candidate in Engine.Entities.OfType<T>())
            {
                if (candidate.MarkedToRemove || !linked(candidate))
                    continue;
                if (found != null) return null;
                found = candidate;
            }
            return found;
        }

        switch (actor)
        {
            case Rightod receiver:
                var marker = receiver.Marker;
                return new { marker.Marked, marker.Block, marker.Reload, marker.Divider, receiver.LightningReaction };
            case GasPipe pipe:
                return new
                {
                    action = pipe.ActionName, pipe.Remaining, pipe.Presented, pipe.Releasing,
                    animationRemaining = pipe.PipeAnimation.Remaining,
                    animationFlags = pipe.PipeAnimation.Flags,
                    animationFrame = pipe.PipeAnimation.Frame,
                    animationScript = pipe.PipeAnimation.ScriptAddress
                };
            case SeaCanthller when FindLinked<SeaCanthllerEncounter>(e =>
                ReferenceEquals(e.Body?.Target, actor))?.Route is { } route:
                return new { route.Cursor, route.Attack, route.AttackCooldown };
            case SeaCanthllerPart linked:
                var animation = linked.ActivePartAnimation;
                var beam = linked.Part == 1 ? FindLinked<SeaCanthllerSearchlight>(s =>
                    ReferenceEquals(s.Part?.Target, actor)) : null;
                return new
                {
                    subtype = linked.Part,
                    owner = linked.Body?.Target is { } parent && enemySlots != null &&
                        enemySlots.TryGetOwnedSlot(parent.Index, out var bodySlot) ? bodySlot.Address : (ushort?)null,
                    initialized = animation != null,
                    sweepPhase = beam?.SweepPhase,
                    animationRemaining = animation?.Remaining,
                    animationFlags = animation?.Flags,
                    animationFrame = animation?.Frame,
                    animationScript = animation?.ScriptAddress
                };
            case DiskBoy08 when Find<DiskBoyControl>()?.Motion is { } body:
                return new
                {
                    body.State, body.Step, body.Timer, body.ProximityBand, body.ShieldCondition,
                    body.ShieldVisible, body.DiskOutstanding, body.Animation
                };
            case DiskBoyShield { Motion: { } shield } child:
                return new
                {
                    mode = shield.Finished ? 4 : 2,
                    shield.State, shield.Step, shield.Health, shield.Animation,
                    owner = child.Owner?.Target?.Slot.Address
                };
            case DiskBoyProjectile shot when projectileSlots != null && projectileSlots.TryGetOwnedSlot(shot.Index, out _):
            {
                // $05:9086 reads the original slot word even after the body
                // is gone. Resolving the entity reference loses this value.
                var owner = projectileSlots.ReadRetainedWord(shot.Index, 0x37);
                var animationTable = shot.SpriteSheetName == DiskBoy08.Data.Key
                    ? DiskBoy08.Data.Art.OriginalAnimation?.Table : null;
                if (shot.Motion is not { } disk)
                    return new { owner, animationTable };
                var box = shot.Hitbox;
                return new
                {
                    owner, animationTable, disk.State, disk.Wait, disk.Lifetime, disk.Animation, disk.Gravity, disk.Brake,
                    reference = new[] { shot.LastOrigin.X.Floor(), shot.LastOrigin.Y.Floor() },
                    contactDamage = shot.ContactDamage.RawValue,
                    hitbox = new[] { (box.Left - shot.Origin.X).RawValue, (box.Top - shot.Origin.Y).RawValue,
                        box.Width.RawValue, box.Height.RawValue }
                };
            }
            case SoleSolar solar:
                return solar.DescribeSolar();
            case HangedReploid { Spawning: true }:
            case GarakutaRobot { Spawning: true }:
                return new { mode = 0 };
            case HangedReploid hanger when Find<HangedReploidControl>() is { Motion: { } hanging } owner:
                if (owner.Defeat != HangedReploidDefeat.None || hanging.CleanupPending)
                    return new { mode = 4 };
                return new
                {
                    mode = 2, hanging.State, hanging.Step, hanging.Animation,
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
