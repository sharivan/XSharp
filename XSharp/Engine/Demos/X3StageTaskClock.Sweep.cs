using System;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Gameplay;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    // $05:E485, in 32-byte units. The empty lists on 42 and 44
    // still pay for the directory lookup on a change of image.
    internal static ReadOnlySpan<byte> FrostUploads(int pose) => pose switch
    {
        41 or 52 or 53 => [5, 5],
        43 => [4, 4, 23, 3],
        50 => [2],
        51 => [4, 3],
        _ => []
    };

    private static ushort ProjectileBox(Actor actor) => actor.Enemy.Family switch
    {
        3 => 0xD14D,
        4 when actor.Enemy.Stage == 0 => 0xD17D,
        4 when actor.Enemy.Stage == 0x80 => 0xD15F,
        4 when actor.Enemy.Stage == 0x81 => 0xD173,
        9 => 0xD1F9,
        _ => 0
    };

    private sealed partial class Sweep
    {
        private readonly BaseEngine game;
        private readonly Scene before, after;
        private readonly byte[] state;
        private readonly X3MainInput input;
        private readonly int decode, camera;
        private readonly bool opening;
        private ulong small;
        private ushort claimedHealth;
        private byte iceCount;
        private ushort breakingIce;
        private bool iceHit;
        private ushort iceImpact;
        private bool rebindArmor, createShield;
        private int pools, wrappers, display, motion, visibility, collisions, terrain, bodies;
        private int prepass, shoulders, movement, tail, post, services;
        public int Front => decode + camera + pools + wrappers + display + motion + visibility + collisions + terrain +
            bodies + prepass + shoulders + movement + tail + post + services;

        public Sweep(X3StageTaskClock clock, int decode, int camera)
        {
            this.decode = decode;
            this.camera = camera;
            if (clock.TraceSprites) Sprites = [];
            game = clock.game;
            opening = clock.opening;
            state = clock.state;
            input = clock.input;
            before = clock.before;
            after = clock.after;
        }

        public bool Measure()
        {
            if (after.Frozen || before.Frozen) return Recovery();
            if (!(opening || before.AirWeapon ? Air() : Player())) return false;
            services = X3SweepServiceClock.EmptyVehicle(0) + X3SweepServiceClock.ApplyScrollAnchor(state);
            if (!PrepareSlots()) return false;
            Span<ulong> visits = stackalloc ulong[Pools.Length];
            visits.Clear();
            for (byte pool = 0; pool < 7; ++pool)
            {
                var (first, stride, count) = Pools[pool];
                // $1F35 defers the weapon until after the receiver
                // scans. A late impact must be claimed exactly once.
                if (first == 0x1818 && createShield)
                {
                    // $BB0F raised $1F35 during the first pass. $D9DB
                    // repeats both lists after the enemies. The spent
                    // charge is gone. The shield ticks and submits again.
                    if (after.Actors.Keys.Any(slot => slot is >= 0x0B48 and < 0x0CC8 or > 0x10D8 and < 0x1318))
                        return false;
                    var shield = after.Actors[0x10D8];
                    if (!FormShield(0x10D8, shield, shield)) return false;
                    wrappers += new X3ActorWrapperClock(0, 0).ActiveCpuMasterCycles;
                }
                if (first == 0x1818 && breakingIce != 0)
                {
                    if (!iceHit) return false;
                    if (iceImpact == 0)
                    {
                        var burst = new X3FrostBurstClock(breakingIce, small, iceCount);
                        if (!Fragments(burst.DetachedImpact(out int cost), cost)) return false;
                    }
                }
                for (int i = 0; i < count; ++i)
                {
                    ushort page = (ushort)(first + stride * i);
                    bool had = before.Actors.TryGetValue(page, out var old);
                    bool has = after.Actors.TryGetValue(page, out var now);
                    if (had && has && old.Owner != now.Owner && ArcTransfer(page, old, now, after)) has = false;
                    // Player allocations precede weapons and charge.
                    // Early actors can allocate effects before their pass.
                    // A reflected capsule spark ahead of the projectile
                    // cursor is also visited immediately.
                    if (!had && (!has || pool is not (0 or 1 or 5) && page != reflectedSpark)) continue;
                    visits[pool] |= 1UL << i;
                    if (!Visit(page, old, now, had, has)) return false;
                    wrappers += new X3ActorWrapperClock(pool, 0).ActiveCpuMasterCycles;
                }
            }

            if (recoilRequested != after.PendingRecoil || !Followers(out visits[7])) return false;
            pools = createShield
                ? X3ActorSweepClock.CpuMasterCycles(visits, [1, 0])
                : X3ActorSweepClock.CpuMasterCycles(visits);
            return true;
        }

        private bool PrepareSlots()
        {
            foreach (var (page, actor) in before.Actors)
            {
                if (page is >= 0x1818 and < 0x1D18) small |= 1UL << ((page - 0x1818) / 32);
                if (actor.Owner is X3FrostFragment) iceCount++;
                if (actor.Carried)
                {
                    if (actor.Support <= 0 && !actor.IceWaitPhase.HasValue) return false;
                    shots[(page - 0x10D8) / 64] = new(0x16, state[page + 0x30],
                        Box(actor, (byte)(actor.Right ? 0x66 : 0x26), 0xBACA));
                }
            }
            return true;
        }

        private bool Followers(out ulong visited)
        {
            visited = 0;
            for (int i = 0; i < 3; ++i) state[0xAE8 + i * 32] = 0;
            foreach (var part in game.Player.X3Followers.Active)
            {
                int page = part.Address;
                visited |= 1UL << ((page - 0xAE8) / 32);
                state[page] = 1;
                state[page + 14] = (byte)(part.Submitted ? 1 : 0);
                wrappers += new X3ActorWrapperClock(7, part.Dispatch).ActiveCpuMasterCycles;
                byte initialization = rebindArmor ? (byte)0 : part.Initialization;
                bodies += new X3ArmorFollowerClock(part.Address, initialization).CpuMasterCycles;
                if (!part.Submitted) continue;
                if (part.Pose.Image is not byte image) return false;
                Submit(part.Sheet, image, part.Pose.Y, (part.Pose.Attributes & 64) != 0, (part.Pose.Attributes & 128) != 0);
            }
            return true;
        }

        private bool Visit(ushort page, Actor old, Actor now, bool had, bool has)
        {
            if ((had ? old : now).Owner is X3FrostTrail trail)
                return IceTrail(page, trail, old, now, had, has);
            if (had && old.Fragment) return Fragment(page, old, now, has);
            if (had && old.Owner is BigHealthRecover { X3LaunchedHealth: true } && old.Support < 0)
                return ReserveDelay(page, old, now, has);
            if (!has && old.Enemy is { Family: 0x11, Phase: 4 })
            {
                if (old.Health == 0) return BreakShell(old);
                // $07:B812 goes straight to $02:D917 for a window exit.
                bodies += old.Owner.UseX3CameraEventSlot ? 820 : 672;
                return !old.Visible;
            }
            if (!has) return Retire(page, old);
            switch (now.Owner)
            {
                case VerticalLift:
                    return had && Deck(page, old, now);
                case CameraLockTrigger region:
                    return had && Region(page, region);
                case ChangeDynamicPropertyTrigger or BackgroundScrollTrigger:
                    return had && Marker(page, old, now);
                case X3GravityWellPlatform:
                    if (!had || now.Motion != old.Motion) return false;
                    Tick(page, old, now);
                    Draw(page, now, now);
                    var pair = Pair(page, Box(old, 0x2B, 0xC5D4));
                    bodies += new X3IdlePlatformClock(page, state[0x9FF]).Work(pair);
                    return !pair.Hit;
                case PaletteAnimation program:
                    if (had)
                    {
                        var rect = program.ActivationBounds;
                        var player = after.Actors[PlayerPage];
                        var service = new X3PaletteProgramClock(page, player.X, player.Y, player.Health,
                            (ushort)rect.Left.Floor(), (ushort)rect.Right.Floor(), (ushort)rect.Top.Floor(),
                            (ushort)rect.Bottom.Floor(), (byte)program.CurrentColorCount);
                        bodies += service.MinimumCycles((byte)old.Support, out bool active);
                        // The short slots are all unaligned. A palette
                        // loop reads an extra relative displacement.
                        if (active && old.Support == 1 && now.Image <= old.Image)
                            bodies += 196 + 4 * 6;
                    }
                    return true;
                case NativeX3Buster:
                    return had && FullShot(page, old, now);
                case X3BusterTrailEffect:
                    return BusterTrail(page, old, now, had);
                case X3ArmOrbWeapon:
                    return ArmOrb(page, old, now, had);
                case X3ArmOrbTrail reader:
                    return Trail(page, now, reader, had);
                case X3FrostShieldWeapon shot:
                    if (had && old.WaitingForIce) return WaitForIce(page, old, now);
                    if (now.Carried)
                        return had ? Carry(page, old, now) : StartShield(page, now);
                    if (shot.Charged)
                        return had ? DetachedIce(page, old, now) : StartIce(page, now);
                    shots[(page - 0x10D8) / 64] = new(shot.NativeWeaponIndex, now.Flight.Disabled,
                        Box(now, (byte)(now.Right ? 0x66 : 0x26), shot.FlightBox));
                    return had ? Shield(page, old, now, shot.AnimationCue) : LaunchShield(page, now);
                case ChargingEffect effect:
                    var x = game.Player;
                    var charge = after.Charge;
                    var particle = new X3ChargeParticleClock(page, !had, state[0x9FF], after.Selection, charge.Counter,
                        charge.Phase, x.PlayingX3Zero, x.HasX3ArmUpgrade, charge.SaberStored != 0);
                    particle.Advance(effect.X3PreviousSelection, out int work);
                    bodies += work;
                    if (had) Tick(page, old, now);
                    else
                    {
                        // $01:84C1 binds image zero with a one-tick
                        // duration. The same visit advances to image one.
                        if (now.Image != 1) return false;
                        display += X3AnimationTick.MinimumCycles(page, true);
                    }
                    Draw(page, now, now);
                    return true;
                case BigHealthRecover { X3PlacedHealth: true }:
                    return had && PlacedHealth(page, old, now);
                case BigHealthRecover or SmallHealthRecover:
                    return had && HealthItem(page, old, now);
                case X3WeaponImpact:
                    // $01:F528 ticks selector 09/01 before checking its
                    // marker. Managed frames count the individual ticks.
                    if (!had && page == iceImpact)
                    {
                        if (now.Image != 0 || now.Priority != 0xFF) return false;
                        bodies += 704;
                        display += X3AnimationStart.BaseCycles;
                        Tick(page, now, now);
                        return Draw(page, now, now with { Image = 0 });
                    }
                    if (!had || old.Image is < 0 or >= 6 || now.Image != old.Image + 1 ||
                        now.Priority != 0xFF || now.Motion != old.Motion) return false;
                    int pose = now.Image < 4 ? 0 : now.Image < 6 ? 1 : 2;
                    bodies += pose == 2 ? 322 : 244;
                    display += X3AnimationTick.MinimumCycles(page, now.Image is 4 or 6);
                    return Draw(page, now, now with { Image = pose });
                case X3SmallExplosionEffect:
                    bodies += new X3SmallExplosionClock(page, (byte)(had ? 1 : 0))
                        .Advance(had ? (byte)0 : null).CpuMasterCycles;
                    if (had) Tick(page, old, now);
                    Draw(page, now, now);
                    return true;
                case X3DashDust:
                    bodies += new X3DashDustClock(page, (byte)(had ? 1 : 0), 0, 0).Work(out _);
                    if (!had) return true;
                    Move(page, old.Motion, X3MotionKind.SubtractXAddY, ay: 16);
                    // The final pair of records share the same image.
                    if (old.Image == now.Image && now.Motion.Vy == 24 * 16)
                        display += X3AnimationTick.MinimumCycles(page, true);
                    else Tick(page, old, now);
                    Draw(page, now, now);
                    return true;
                case X3RecoilSpark:
                    if (after.Movement != PlayerState.TAKING_DAMAGE || now.X != target.X || now.Y != target.Y)
                        return false;
                    bodies += new X3MovementSparkClock(page, (byte)(had ? 1 : 0), 0, 0).Advance(0x0E).CpuMasterCycles;
                    if (!had) return !now.Visible;
                    Tick(page, old, now);
                    Draw(page, now, now);
                    return true;
                case X3GroundDashSpark flash:
                    var spark = new X3MovementSparkClock(page, (byte)(had ? 1 : 0), flash.Subtype, 0);
                    byte action = game.Player.ArmorAirDashAction ?? (byte)(game.Player.Dashing ? 0x14 : 4);
                    bodies += spark.Advance(action).CpuMasterCycles;
                    if (!had && !flash.SubmitOnSpawn) return true;
                    Tick(page, old, now, !had);
                    Draw(page, now, now);
                    return true;
                case X3FrostFragment:
                case IX3TaskActor when now.Enemy.Family == 0x2B:
                    if (had) return false;
                    bodies += new X3FragmentStartClock(page, now.Owner is X3FrostFragment, null).DirectMinimum;
                    return true;
                case IX3TaskActor when now.Enemy is { Family: 0x10, Phase: 16 }:
                    return Exhaust(page, old, now, had);
                case IX3TaskActor when now.Enemy.Family == 0x16:
                    return had && Capsule(page, old, now);
                case IX3TaskActor when now.Enemy.Family == 0x0A:
                    return had ? CapsuleShot(page, old, now) : ReflectedSpark(page, now);
                case IX3TaskActor when now.Enemy.Family == 0x0B && page < 0x10D8:
                    return had && Caterpillar(page, old, now);
                case IX3TaskActor when now.Enemy.Family == 0x27:
                    return had && Tread(page, now);
                case IX3TaskActor:
                    return had && Enemy(page, old, now);
                default:
                    return false;
            }
        }

        // The pending death emits the four shell pieces and the small
        // explosion before the late effects pass. Count the individual
        // searches only after confirming their slots and order.
        private bool BreakShell(Actor old)
        {
            for (int i = 0; i < 5; i++)
            {
                int index = System.Numerics.BitOperations.TrailingZeroCount(~small);
                if (index >= 40 || !after.Actors.TryGetValue((ushort)(0x1818 + index * 32), out var effect))
                    return false;
                bool explosion = i == 4;
                if (explosion ? effect.Owner is not X3SmallExplosionEffect : effect.Enemy.Family != 0x2B)
                    return false;
                bodies += X3CrablasterBreakClock.ClaimCycles(index, explosion);
                small |= 1UL << index;
            }

            // $04:D5E5 chooses a health item on drop row seven. It
            // copies the integer origin after the item pass has ended.
            if (old.Enemy.Stage != 7) return true;
            for (int i = 0; i < 16; ++i)
            {
                ushort page = (ushort)(0x1518 + 48 * i);
                if ((claimedHealth & (1 << i)) != 0 || before.Actors.ContainsKey(page)) continue;
                if (!after.Actors.TryGetValue(page, out var reward) ||
                    reward.Owner is not Item { X3LaunchedHealth: true } || reward.X != old.X || reward.Y != old.Y)
                    break;
                bodies += X3CrablasterBreakClock.OutsideClaims(old.X, after.Actors[PlayerPage].X,
                    reward.Owner is SmallHealthRecover, i, old.Owner.UseX3CameraEventSlot);
                claimedHealth |= (ushort)(1 << i);
                break;
            }
            return true;
        }

        private bool Fragment(ushort page, Actor old, Actor now, bool has)
        {
            bool ice = old.Owner is X3FrostFragment;
            var piece = new X3FragmentClock(page, ice, (byte)(ice ? 0x37 : 0x2B), 0, old.X, (ushort)after.Left,
                (ushort)after.Top, 48);
            var start = new X3FragmentState((byte)(ice ? 0x88 : 1), (byte)old.Age, old.Y, old.Limit, old.Motion.Vy, 1);
            var (_, moves) = piece.Advance(start, out int clocks);
            bodies += clocks;
            if (moves != has || Check(page, old, X3WindowKind.Lifetime) != has) return false;
            if (!has)
            {
                // $02:FDD5 tail-jumps to $D928 for both families.
                // The ice counter at $FDD2 is part of the body above.
                bodies += 22 + 3 * 38 + 22 + 44;
                return true;
            }
            Move(page, old.Motion, X3MotionKind.SubtractBoth, ay: 48);
            Tick(page, old, now);
            if (now.Enemy is { Family: 0x2B, Stage: 0x1F or 0x2B } && (now.Age & 15) == 0)
            {
                display += X3AnimationTick.MinimumCycles(page, true) - X3AnimationTick.MinimumCycles(page, false)
                    + X3AnimationTick.LoopCycles(page);
                // $04:B9A2 and $B9A7 both cross the page for the last cell.
                if (now.Enemy.Stage == 0x2B && now.Image == 27) display += 12;
            }
            var gate = new X3EffectDisplayGate(page, (byte)((page - 0x1818) & 32), (byte)now.Age);
            display += gate.CpuMasterCycles;
            if (gate.Submitted) Draw(page, now, now);
            return true;
        }

        private ushort clearedArc, clearedProjectile;

        // $04:CC0E can clear an actor after its own visit. The final
        // projection survives Kill, while the animation has already
        // been reset. Only reconstruct a spark on its first moving tick.
        private bool ClearedProjectile(ushort weapon, X3ActorCollider shield, ushort page, Actor old)
        {
            var now = Actor.Read(old.Owner);
            byte flags;
            if (old.Enemy is { Family: 9, Stage: < 4, Volley: 96 } && old.Age == 1 && old.Image == 11)
            {
                now = now with { Image = old.Image };
                if (!now.Visible || !Spark(page, old, now)) return false;
                flags = Facing(now);
            }
            else if (old.Enemy is { Family: 4, Phase: 6, Stage: 0x80 or 0x81 } &&
                now.Enemy.Phase == 4 && !now.Visible)
            {
                flags = (byte)((now.Right ? 0x6B : 0x2B) | (old.Enemy.Stage == 0x81 ? 128 : 0));
                if (!Arc(page, old, now, flags)) return false;
            }
            else return false;
            var pair = new X3ActorPairClock(weapon, shield, Box(now, flags, ProjectileBox(old)));
            if (!pair.Advance(Boxes, out int work).Hit) return false;
            collisions += work;
            clearedProjectile = page;
            return true;
        }

        // On its first visit a rotating arc uses the original spawn
        // point, even when its owner has moved or died later in the
        // sweep. The two variants face opposite directions.
        private bool ClearedArc(ushort page, X3ActorCollider shield, ushort address, Actor arc)
        {
            if (clearedArc != 0 || arc.Age != 0 ||
                arc.Enemy is not { Family: 4, Phase: 6, Stage: 0x80 or 0x81, Volley: 0 } ||
                !before.Actors.TryGetValue(arc.Enemy.Parent, out var owner) || owner.Enemy.Family != 6 ||
                arc.X != owner.X || arc.Y != owner.Y) return false;
            bool upper = arc.Enemy.Stage == 0x81;
            byte facing = (byte)((owner.Right == upper ? 0x6B : 0x2B) | (upper ? 128 : 0));
            var target = Box(arc, facing, (ushort)(upper ? 0xD173 : 0xD15F));
            var pair = new X3ActorPairClock(page, shield, target);
            if (!pair.Advance(Boxes, out int work).Hit) return false;
            collisions += work;
            clearedArc = address;
            return true;
        }

        private bool WaitForIce(ushort page, Actor old, Actor now)
        {
            // $01:BD2A samples the shared count before the effect pass.
            // Each occupied slot returns separately without another tick.
            if (now.IceWaitPhase != (iceCount == 0 ? 1 : 0) || old.Visible || now.Visible ||
                old.Motion != now.Motion || old.Right != now.Right || old.Carried != now.Carried)
                return false;
            // A dry child reaches this branch with +$30 nonzero through
            // $BCDD, $BCFE or $BD19. The receiver checks only zero versus
            // nonzero and never reads its collider. Keep the parent lock.
            if (!old.Carried)
                shots[(page - 0x10D8) / 64] = new(0x21, 1, default);
            // The first visit with no remaining fragments advances +02.
            // Both the parent and child retain their slots until $BD36.
            bodies += iceCount == 0 ? 258 : 220;
            return true;
        }

        private bool StartShield(ushort page, Actor now)
        {
            var player = after.Actors[PlayerPage];
            if (!createShield || page != 0x10D8 || now.Support != 360 || now.FormationPhase != 0 || now.Image != 41 ||
                now.Right != player.Right || now.DryReceiverLock is null or 0 ||
                !X3BusterControl.TryGunOrigin(default, (byte)player.Image, false, out var gun) ||
                now.X != player.X + (now.Right ? -gun.X : gun.X) || now.Y != player.Y + gun.Y)
                return false;
            shots[0] = new(0x16, now.DryReceiverLock.Value, Box(now, (byte)(now.Right ? 0x66 : 0x26), 0xBACA));
            bodies += X3FrostWindupClock.ChargedStart(now.Right, gun.X < 0, gun.Y < 0);
            return Draw(page, now, now);
        }

        private bool FormShield(ushort page, Actor old, Actor now)
        {
            // $01:BB25 precedes the active timer and the projectile scan.
            // Receivers still see the lock inherited on allocation.
            if (old.Support != 360 || now.Support != 360 || old.DryReceiverLock is null or 0 ||
                old.DryReceiverLock != now.DryReceiverLock ||
                !X3BusterControl.TryGunOrigin(default, (byte)after.Actors[PlayerPage].Image, false, out var gun))
                return false;

            bool changed = old.Image != now.Image;
            bodies += (now.Right ? 958 : 926) + (gun.X < 0 ? 18 : 0) + (gun.Y < 0 ? 18 : 0);
            if (old.FormationPhase == 0)
            {
                // $01:BB81 tests the marker after ticking. On the last
                // marked countdown it also binds the dry script.
                bodies += 198 + 130 + 62;
                if (now.FormationPhase == 2 && old.Image == 44 && now.Image == 50)
                {
                    bodies += 230 + 348 + 254 + 62 + 32;
                    display += X3AnimationStart.BaseCycles + 2026;
                    changed = false; // the first tick only decremented image 44
                }
                else
                {
                    if (now.FormationPhase != 0 || now.Image is < 41 or > 44) return false;
                    bodies += now.Image == 44 ? 146 : 84;
                }
            }
            else if (now.FormationPhase == 2 && now.Image is >= 50 and <= 53)
            {
                // $01:BBE7 advances the strip before looking up the gun.
                bodies += 260 + 62 + 114 + 48;
            }
            else
            {
                // The marker is already set on entry. No tick or scan
                // until the following dispatch.
                if (now.FormationPhase.HasValue || old.Image != 53 || changed) return false;
                bodies += 384 + 48;
                return Draw(page, now, now);
            }
            display += X3AnimationTick.MinimumCycles(page, changed);
            // $04:BCA2 returns early for an unchanged pose.
            int packets = FrostUploads(now.Image).Length;
            display += !changed ? 232 : packets == 0 ? 944 : 944 + 1100 * packets - 18;
            return Draw(page, now, now);
        }

        // $1F35 delays a carried shield until after the projectile and
        // receiver passes. Receivers see the previous shield. $04:CC0E
        // then checks that old shape against each updated projectile.
        private bool Carry(ushort page, Actor old, Actor now)
        {
            var parent = (X3FrostShieldWeapon)now.Owner;
            if (!old.Carried || parent.DispatchRoutine is not (2 or 6) ||
                parent.TraceController is not { Timer: int timer } ||
                shots[(page - 0x10D8) / 64] is not { } shot) return false;
            if (old.FormationPhase.HasValue) return FormShield(page, old, now);
            if (old.Support == 1)
            {
                if (page != 0x10D8 || !now.WaitingForIce || !old.Visible || now.Visible ||
                    timer != 180 || old.Motion != now.Motion || before.Actors.ContainsKey(0x1118) ||
                    !after.Actors.TryGetValue(0x1118, out var ice) ||
                    ice.Owner is not X3FrostShieldWeapon { Charged: true, Detached: true }) return false;
                var expiry = new X3FrostBurstClock(page, small, iceCount);
                return Fragments(expiry.Detach(parent.DispatchRoutine, out int work), work);
            }
            if (timer != old.Support - 1) return false;
            int visited = 0;
            int winner = parent.InterceptedSlot;
            int? clear = null;
            for (ushort address = 0x1318; address < 0x1518; address += 64)
            {
                if (!after.Actors.TryGetValue(address, out var projectile))
                {
                    if (winner != visited || !before.Actors.TryGetValue(address, out var candidate)) continue;
                    if (candidate.Enemy is { Family: 3, Phase: 2 })
                    {
                        if (!ClearRotor(page, shot.Collider, address, candidate)) return false;
                    }
                    else if (candidate.Enemy is { Family: 4, Phase: 6 } && candidate.Age == 0)
                    {
                        if (!ClearedArc(page, shot.Collider, address, candidate)) return false;
                    }
                    else if (!ClearedProjectile(page, shot.Collider, address, candidate)) return false;
                    clear = new X3EarthArcClock(address, 0, 0, false).ShieldClear(visited);
                    break;
                }
                ushort shape = ProjectileBox(projectile);
                if (shape == 0) return false;
                bool fresh = !before.Actors.TryGetValue(address, out var previous) || previous.Owner != projectile.Owner;
                if (fresh)
                {
                    // Late reservations replace position and facing. Only
                    // the hitbox at +$20 survives until first dispatch.
                    shape = Word(state, address + 0x20);
                    if (shape is not (0xD17D or 0xD14D or 0xD173 or 0xD15F or 0xD1F9) ||
                        !after.Actors.TryGetValue(projectile.Enemy.Parent, out var body)) return false;
                    switch (projectile.Enemy.Family, projectile.Enemy.Stage, body.Enemy.Family)
                    {
                        case (3, 0, 6):
                        case (9, < 4, 0x11):
                            projectile = projectile with { Right = body.Right };
                            break;
                        case (4, 0 or 0x80 or 0x81, 6):
                            projectile = projectile with { Right = body.Right != projectile.Enemy.ArcMirrored };
                            break;
                        default:
                            return false;
                    }
                }
                byte flags = projectile.Enemy.Family == 9 ? Facing(projectile) : (byte)(projectile.Right ? 0x6B : 0x2B);
                if (!fresh && shape == 0xD173) flags |= 128;
                var pair = new X3ActorPairClock(page, shot.Collider, Box(projectile, flags, shape));
                if (pair.Advance(Boxes, out int cost).Hit) return false;
                collisions += cost;
                visited++;
            }
            if (winner >= 0 && !clear.HasValue) return false;
            // $01:BCFE restores dry phase four without clearing routine
            // six. A receiver can set it just before this late dispatch.
            bodies += 370 + (parent.DispatchRoutine == 6 ? 254 : 0) + (clear ?? 1830 + 110 * visited);
            // $01:8C24 sign-extends each gun offset before mirroring
            // the horizontal coordinate. Use the unmirrored pair.
            byte image = (byte)after.Actors[PlayerPage].Image;
            if (!X3BusterControl.TryGunOrigin(default, image, false, out var gun))
            {
                if (!now.WaitingForIce || !old.Visible || now.Visible || old.Motion != now.Motion)
                    return false;
                var burst = new X3FrostBurstClock(page, small, iceCount);
                return Fragments(burst.MissingGun(out int work), work);
            }
            if (now.WaitingForIce || now.Support != timer) return false;
            bodies += 162 + (now.Right ? 958 : 926) + (gun.X < 0 ? 18 : 0) + (gun.Y < 0 ? 18 : 0);
            Draw(page, now, now);
            return true;
        }

        private bool LaunchShield(ushort page, Actor now)
        {
            var player = after.Actors[PlayerPage];
            if (page != (before.Actors.ContainsKey(0x10D8) ? 0x1118 : 0x10D8) ||
                (input.Pressed & 0x4000) == 0 || now.Right != player.Right ||
                now.Flight is not { Routine: 2, Phase: 0, Variant: 0, Disabled: 4, Remaining: 2 } ||
                !X3BusterControl.TryGunOrigin(default, (byte)player.Image, false, out var gun) ||
                now.X != player.X + (now.Right ? -gun.X : gun.X) || now.Y != player.Y + gun.Y)
                return false;
            // $01:A6B6 reads material at the muzzle before installing the strip.
            Direct(0, 0);
            // $01:A683 uses the unmirrored signs before reflecting X.
            bodies += X3FrostWindupClock.Anchored(now.Right, gun.X < 0, gun.Y < 0);
            display += X3AnimationStart.BaseCycles;
            if (now.GraphicsRequest == 0x66 && now.Flight.Upload == 1)
                bodies += X3FrostWindupClock.InitialUploadCycles;
            else if (now.GraphicsRequest.HasValue || now.Flight.Upload != -1) return false;
            return Draw(page, now, now);
        }

        private bool Windup(ushort page, Actor old, Actor now, (byte Flags, bool Queued) cue)
        {
            var s = old.Flight;
            // $01:A72E reads material five pixels down and right before
            // the horizontal step. Impact and recoil have their own path.
            if (Material(old.X + 5, old.Y + 5) >= 0x33 || (s.PreviousFlags & 128) != 0)
                return false;
            Direct(5, 5);
            var step = Move(page, old.Motion, X3MotionKind.HorizontalOnly);
            if (step.X != now.Motion.X || (Terrain(page, old, now, 0xB9EA) & 3) != 0)
                return false;

            display += X3AnimationTick.MinimumCycles(page, s.Remaining == 1);
            if (s.Remaining == 1) display += X3AnimationTick.PageCrossing(s.Animation + 3);
            if ((cue.Flags & 128) != 0) display += X3AnimationStart.BaseCycles;
            if (s.Upload >= 0)
            {
                if (now.GraphicsRequest != 0x62 + s.Upload * 2 || now.Flight.Upload != s.Upload - 1) return false;
                bodies += X3FrostWindupClock.UploadCycles(s.Upload);
            }
            // The last request clears +$30 before the countdown.
            bodies += X3FrostWindupClock.TickCycles(s.Upload != 0 && s.Disabled != 0, s.Right,
                cue.Flags, s.PreviousFlags, cue.Queued);
            if (!Draw(page, now, now)) bodies += 40;
            return true;
        }

        private bool StartIce(ushort page, Actor now)
        {
            // $BD43 reserved this slot after the receivers ran. The
            // new body cannot hit anything until the next sweep.
            var player = after.Actors[PlayerPage];
            if (page != 0x1118 || now.Support != 180 || now.Image != 23 || now.Right != player.Right ||
                !before.Actors.TryGetValue(0x10D8, out var parent) || !parent.Carried || parent.Support != 1 ||
                !X3BusterControl.TryGunOrigin(default, (byte)player.Image, false, out var gun) ||
                now.X != player.X + (now.Right ? -gun.X : gun.X) || now.Y != player.Y + gun.Y) return false;
            bodies += X3FrostBurstClock.StartIce(now.Right, gun.X < 0, gun.Y < 0);
            display += X3AnimationStart.BaseCycles;
            return Draw(page, now, now);
        }

        private bool DetachedIce(ushort page, Actor old, Actor now)
        {
            if (now.WaitingForIce)
            {
                // A winning receiver can select $01:BCFE before the
                // child decrements +$3A or takes a motion step.
                if (breakingIce != 0 || old.Support <= 0 || !old.Visible || now.Visible ||
                    old.Motion != now.Motion || old.Right != now.Right ||
                    now.Owner is not X3FrostShieldWeapon { Detached: true, TraceController: { Timer: int timer } } ||
                    timer != old.Support || !before.Actors.Values.Any(a => a.Carried && a.WaitingForIce))
                    return false;
                shots[(page - 0x10D8) / 64] = new(0x21, 0,
                    Box(old, (byte)(old.Right ? 0x66 : 0x26), 0xBAD8));
                breakingIce = page;
                return true;
            }
            // $01:BC9B decrements +$3A. The static image has no tick.
            // The parent waits at $01:BD2A in its own slot.
            bool capped = old.Motion.Vy <= -2048;
            var start = capped ? old.Motion with { Vy = -2048 } : old.Motion;
            if (old.Support != now.Support + 1 || !old.Visible ||
                old.Image != 23 || now.Image != 23 || old.Right != now.Right) return false;
            // $01:BCB0 probes the integrated position. A ceiling corrects
            // integer Y only. $BCB4 tests the sides and floor, not bit 3.
            var moved = Move(page, start, X3MotionKind.SubtractBoth, ay: 32);
            var contact = TerrainContact(page, old, now with { Motion = moved }, 0xBAD8);
            if (contact.Flags is not (0 or 4 or 8) || contact.X != now.X || contact.Y != now.Y ||
                moved.X != now.Motion.X || (moved.Y & 255) != (now.Motion.Y & 255)) return false;
            if (contact.Flags == 4)
            {
                moved = moved with { Vy = 0 };
                // $01:BCBE clears vertical speed every visit. Only every
                // eighth tick accelerates the ice and searches for a trail.
                if ((state[0x9CC] & 7) == 0)
                {
                    if (!EmitIceTrail(now)) return false;
                    moved = moved with { Vx = (short)(old.Right ? 768 : -768) };
                }
                else bodies += 130 - 6; // $BCBC falls through instead of branching.
            }
            if (moved.Vx != now.Motion.Vx || moved.Vy != now.Motion.Vy || !Draw(page, now, now)) return false;
            // The parent defers the entire weapon pass until after
            // receiver scans. Once alone the child moves before them.
            var shot = before.Actors.Values.Any(a => a.Carried) ? old : now;
            shots[(page - 0x10D8) / 64] = new(0x21, 0,
                Box(shot, (byte)(shot.Right ? 0x66 : 0x26), 0xBAD8));
            bodies += 76 + 76 + 412 + (capped ? 32 : 0) + 22 + 240;
            return true;
        }

        private ushort newTrail;

        private bool EmitIceTrail(Actor ice)
        {
            // $01:BD65 searches from $1818. A full pool still takes
            // the velocity path at $01:BCCE.
            int index = System.Numerics.BitOperations.TrailingZeroCount(~small);
            bodies += (index == 40 ? 832 : 1472) - 6 + (ice.Right ? 32 : 0) + 174 * index;
            if (index == 40) return true;
            if (newTrail != 0) return false;
            newTrail = (ushort)(0x1818 + 32 * index);
            small |= 1UL << index;
            return after.Actors.TryGetValue(newTrail, out var effect) &&
                effect.Owner is X3FrostTrail trail && trail.Emitter == ice.Owner;
        }

        private bool IceTrail(ushort page, X3FrostTrail trail, Actor old, Actor now, bool had, bool has)
        {
            // $02:F263 sets up the animation without submitting it.
            if (!had)
            {
                bodies += 1628;
                return page == newTrail && has && !now.Visible && now.Image == 58;
            }
            // $02:F36F follows the emitter before checking the marker.
            if (old.Image == 61)
            {
                bodies += 658;
                return !has;
            }
            if (!has || now.Owner != old.Owner || old.Image is < 58 or > 60 ||
                trail.Emitter is not { } emitter || !after.Actors.Values.Any(ice =>
                    ice.Owner == emitter && ice.X == now.X && ice.Y == now.Y) ||
                (old.Motion.X & 255) != (now.Motion.X & 255) || (old.Motion.Y & 255) != (now.Motion.Y & 255))
                return false;
            // $02:F387 and $02:F38B delegate the window and animation.
            bodies += 524;
            Tick(page, old, now);
            Draw(page, now, now);
            return true;
        }

        private bool Fragments((ulong Occupied, byte Count) result, int cost)
        {
            for (int i = 0; i < 40; ++i)
                if (((result.Occupied ^ small) & (1UL << i)) != 0 &&
                    (!after.Actors.TryGetValue((ushort)(0x1818 + 32 * i), out var piece) || piece.Owner is not X3FrostFragment))
                    return false;
            (small, iceCount) = result;
            bodies += cost;
            return true;
        }

        private bool Shield(ushort page, Actor old, Actor now, (byte Flags, bool Queued) cue)
        {
            var s = old.Flight;
            if (s.Variant != 0) return false;
            if (s.Routine == 2 && s.Phase == 0) return Windup(page, old, now, cue);
            if (s.Upload >= 0) return false;
            if (s.Routine is 4 or 6 && s.Fragments != 0)
            {
                // A second impact reaches $01:A871 before any
                // animation, motion, terrain or visibility service.
                if (now.Visible || old.Motion != now.Motion ||
                    now.Flight is not { Routine: 10, Disabled: 8 } || now.Flight.Phase != s.Phase)
                    return false;
                var terminal = new X3FrostBodyClock(page, s.Routine, s.Phase, s.Disabled,
                    s.Fragments, s.Timer, s.PreviousFlags, s.NativeVy, s.Ay, s.Right, s.Limit);
                bodies += terminal.CpuMasterCycles(0, 0, false);
                return true;
            }
            if (s.Routine == 6 && s.Fragments == 0)
            {
                var entry = new X3FrostBurstClock(page, small, iceCount);
                return Fragments(entry.Advance(!Draw(page, now, now), out int cost), cost);
            }
            if (s.Routine != 2 || s.Phase is not (2 or 4 or 6 or 8 or 10))
                return false;
            if (s.Phase == 10 && s.Timer == 0)
            {
                if (!old.Visible || now.Visible || old.Motion != now.Motion || s.Disabled != 0 ||
                    s.Fragments != 2 || now.Flight is not { Routine: 10, Phase: 10 }) return false;
                var burst = new X3FrostBurstClock(page, small, iceCount);
                return Fragments(burst.GroundTimeout(out int cost), cost);
            }
            bool flight = s.Phase == 2;
            if (flight)
            {
                new X3FrostFlightClock(page, s.Timer, s.NativeVy, (byte)(input.Held >> 8)).Advance(out int cost);
                display += cost;
                Move(page, old.Motion, X3MotionKind.SubtractSigned, (byte)s.Ax);
            }
            if (s.Phase == 4) Move(page, old.Motion, X3MotionKind.SubtractBoth, ay: s.Ay);
            if (flight) Tick(page, old, now, s.Phase != now.Flight.Phase);
            // Growth ticks the old strip first, even when the same
            // visit immediately installs the next phase's first cell.
            if (s.Phase is 6 or 8)
                display += X3AnimationTick.MinimumCycles(page, s.Remaining == 1);
            ushort box = (ushort)(flight ? 0xB9F4 : s.Phase == 10 ? 0xBA08 : 0xB9EA);
            byte flags = Terrain(page, old, now, box, moving: s.Phase < 6);
            bool submitted = Draw(page, now, now);
            var body = new X3FrostBodyClock(page, s.Routine, s.Phase, s.Disabled, s.Fragments, s.Timer,
                s.PreviousFlags, flight ? s.Vx : s.NativeVy, flight ? (byte)s.Ax : s.Ay, s.Right, s.Limit);
            bodies += body.CpuMasterCycles(flags, cue.Flags, !submitted);
            return true;
        }

        private bool ReserveDelay(ushort page, Actor old, Actor now, bool has)
        {
            // $01:D921 runs after the lifetime check. A negative
            // DurationFrameCounter counts down to the reserve cue.
            // Neither retained velocity nor floor contact moves the item.
            if (old.Support < -4 || !Check(page, old, X3WindowKind.Lifetime)) return false;
            var item = new X3HealthItemClock(page, 0, old.Motion.Vy, 0);
            var timer = new X3HealthItemState(1, 2, 6, 6, (byte)-old.Support, 0);
            var step = item.Advance(timer, new(state[0x9FF], state[0x1FD2], 0, 0));
            if (has != (step.State.Active != 0) || has && (now.Owner != old.Owner || now.Visible ||
                old.Motion != now.Motion || now.Support != -step.State.Timer)) return false;
            bodies += step.CpuMasterCycles;
            return true;
        }

        private bool HealthItem(ushort page, Actor old, Actor now)
        {
            bool small = now.Owner is SmallHealthRecover;
            if (now.Age > 1 && !Check(page, old, X3WindowKind.Lifetime)) return false;
            var meter = new X3HealthItemMeters(state[0x9FF], state[0x1FD2], before.FirstReserve, 0);
            var item = new X3HealthItemClock(page, (byte)(small ? 2 : 0), old.Motion.Vy,
                (byte)(old.Support > 0 || old.Age == 2 ? 4 : 0));
            bool launched = now.Owner is Item { X3LaunchedHealth: true };
            if (now.Age == 2)
            {
                // $01:D75A installs the launch velocity without moving.
                if (launched) bodies += item.Advance(new(1, 2, 0, 0, 255, 0), meter).CpuMasterCycles;
                return true;
            }
            bool moved = old.Motion.Y != now.Motion.Y;
            Actor provisional = now;
            if (moved)
                provisional = now with { Motion = Move(page, old.Motion, X3MotionKind.SubtractBoth, ay: 55) };
            if (now.Age <= 1)
            {
                // The first visit binds the strip and submits immediately.
                if (launched) bodies += item.Advance(new(1, 0, 0, 0, 0, 0), meter).CpuMasterCycles;
                return Draw(page, provisional, now);
            }
            if (old.Motion.Vy > 0 && now.Motion.Vy == 0)
            {
                // Integrate once before detecting the sign crossing.
                // The apex skips both terrain and player contact.
                if (launched && old.Motion.Vy < 55)
                    bodies += item.Advance(new(1, 2, 0, 1, 255, 0), meter).CpuMasterCycles;
                return Draw(page, provisional, now);
            }
            ushort box = (ushort)(small ? 0xD4CB : 0xD4D5);
            byte flags = Terrain(page, old, now, box, (byte)(old.Support == 0 ? 0x24 : 0), old.Support < 2);
            bool collect = Pair(page, Box(now, 0x24, box)).Hit;
            if (collect && (!launched || !after.Frozen && meter.Health != meter.Capacity)) return false;
            var phase = (byte)(old.Support >= 2 ? 4 : old.Motion.Vy > 0 ? 0 : 2);
            // The support counter saturates at three. $01:D7F2
            // tests the separate lifetime and flips blink parity before
            // contact. A hidden visit still ticks the strip.
            byte remaining = (byte)(phase < 4 ? 255 : launched ? old.Recovery.Remaining : 242 - old.Support);
            var start = new X3HealthItemState(1, 2, phase, (byte)(old.Support == 2 ? 0 : 1),
                remaining, (byte)(old.Recovery.Hidden ? 1 : 0));
            var step = item.Advance(start, meter, flags, collect);
            // The contact visit still submits the idle pose. The first
            // decrement belongs to the following visit.
            if (collect && after.Frozen)
            {
                if (step.Request != 0x98) return false;
            }
            else if (collect)
            {
                // $D87E also retires a small pickup or the last unit
                // of a large pickup immediately. Only a two-unit grant
                // holds the item through the four-visit delay.
                if (after.FirstReserve != meter.Reserve + step.ReserveGain) return false;
                if (step.ReserveGain == 1)
                {
                    if (step.State is not { Routine: 4, Phase: 6, Mode: 0 } || now.Support < 0) return false;
                }
                else if (step.ReserveGain != 2 || step.State is not { Phase: 6, Mode: 6, Timer: 4 } ||
                    now.Support != -4) return false;
            }
            if (step.Draw ? !Draw(page, provisional, now) : now.Visible) return false;
            bodies += step.CpuMasterCycles;
            if (step.Tick)
            {
                // The idle strip omits the first spent tick. Its odd
                // indices begin a two-tick cell. Index seven follows
                // the loop word. A landing starts a different script.
                bool next = old.Support >= 3 && now.Support >= 3 && old.Image is 0 or 2 or 4 or 6 &&
                    now.Image == old.Image + 1;
                display += X3AnimationTick.MinimumCycles(page, next);
                if (next && now.Image == 7) display += X3AnimationTick.LoopCycles(page);
            }
            return true;
        }

        private bool Arc(ushort page, Actor old, Actor now, byte side)
        {
            if (now.Age == 1)
            {
                if (now.Visible) return false;
                var init = new X3EarthArcClock(page, 0, 0, false);
                if (now.Enemy is { Phase: 6, Stage: 0x80 or 0x81, Volley: 5 })
                    bodies += init.StartRotation(now.Enemy.Stage == 0x81).CpuMasterCycles;
                else if (now.Enemy is { Phase: 2, Volley: 7 })
                    bodies += init.Advance(null, null, null, null).CpuMasterCycles;
                else return false;
                return true;
            }
            if (old.Enemy is { Phase: 6, Parent: 0, Volley: >= 2 and <= 6, ReleasedArcVelocity: { } velocity })
            {
                if (now.Enemy.Phase != 4 || now.Visible || now.Enemy.Volley != old.Enemy.Volley - 1) return false;
                var rotating = new X3EarthArcClock(page, 2, (byte)old.Enemy.Volley, old.Visible);
                bodies += rotating.LostOwner(old.Right != now.Right, velocity.Vx, velocity.Vy).CpuMasterCycles;
                return true;
            }
            if (now.Enemy.Phase == 4 && !now.Visible && old.Enemy.Volley >= 2 &&
                now.Enemy.Volley == old.Enemy.Volley - 1 &&
                before.Actors.TryGetValue(old.Enemy.Parent, out var retiring) &&
                retiring.Enemy is { Family: 6, CommanderReleasing: false } &&
                (retiring.Enemy.Phase == 6 && (retiring.Health == 0 || retiring.Enemy.Flight.Wait == 0) ||
                 retiring.Enemy.Phase == 4 && retiring.Health == 0) &&
                after.Actors.TryGetValue(old.Enemy.Parent, out var released) && released.Enemy.CommanderReleasing)
            {
                var owner = retiring.Motion;
                var ending = new X3EarthArcClock(page, 2, (byte)old.Enemy.Volley, old.Visible);
                if (old.Enemy.Phase == 6)
                    bodies += ending.RetiringOwner(old.Right != now.Right, owner.Vx, owner.Vy).CpuMasterCycles;
                else if (old.Enemy.Phase == 2)
                {
                    var last = new X3ArcParent(4, (byte)(retiring.Health == 0 ? 0 : 2), 0,
                        owner.X, owner.Y, owner.Vx, owner.Vy, false);
                    bodies += ending.Advance(last, null, null, null).CpuMasterCycles;
                }
                else return false;
                return true;
            }
            if (old.Enemy.Phase == 6) return RotateArc(page, old, now, side);
            // $ED4F still reads the last velocity while the owner
            // is retiring (04/04). No animation tick or drawing follows.
            if (old.Enemy is { Phase: 2, Volley: >= 1 and <= 7 } && !old.Visible && !now.Visible &&
                now.Enemy.Phase == 4 && now.Enemy.Volley == old.Enemy.Volley - 1 &&
                before.Actors.TryGetValue(old.Enemy.Parent, out var gone) && !gone.Visible &&
                gone.Enemy is { Family: 6, CommanderReleasing: true } && !after.Actors.ContainsKey(old.Enemy.Parent))
            {
                var last = gone.Motion;
                var cleared = new X3ArcParent(4, 4, 0, last.X, last.Y, last.Vx, last.Vy, false);
                var ending = new X3EarthArcClock(page, 2, (byte)old.Enemy.Volley, false);
                bodies += ending.Advance(cleared, null, null, null).CpuMasterCycles;
                return true;
            }
            if (old.Enemy.Phase != 2 || old.Enemy.Volley is < 1 or > 7 ||
                !before.Actors.TryGetValue(old.Enemy.Parent, out var parent) ||
                parent.Enemy.Family != 6 || !parent.Visible ||
                !Check(page, now, X3WindowKind.Lifetime)) return false;
            Tick(page, old, now);
            if (old.Visible && TouchesPlayer(page, Box(now, side, 0xD17D))) return false;
            bool draw = Draw(page, now, now);
            var motion = parent.Motion;
            var anchor = new X3ArcParent(2, parent.Enemy.Phase, 1, motion.X, motion.Y, motion.Vx, motion.Vy, false);
            var arc = new X3EarthArcClock(page, 2, (byte)old.Enemy.Volley, old.Visible);
            var next = arc.Advance(anchor, true, old.Visible ? false : null, draw);
            bodies += next.CpuMasterCycles;
            return true;
        }

        // $07:B714 calls the receiver after the volley or patrol step.
        // The ordinary shield has moved, while a carried shield still
        // supplies the position and speed from the previous dispatch.
        private bool ShieldStrike(ushort page, Actor old, Actor now, X3ActorCollider receiver)
        {
            var scan = new X3ReceiverScanClock(page, old.Health, 0, 0x81, 0, receiver);
            var winner = scan.Advance(Boxes, shots, out int cost);
            collisions += cost;
            if (winner.Slot == 0 || shots[(winner.Slot - 0x10D8) / 64] is not { Family: 0x0D or 0x16 } shield)
                return false;
            bool carried = shield.Family == 0x16;
            if (!(carried ? before : after).Actors.TryGetValue(winner.Slot, out var shot) ||
                (carried ? !shot.Carried : shot.Flight.Routine != 6)) return false;
            // $04:D784 repeats the pair before choosing the impact point.
            var hit = new X3ActorPairClock(page, receiver, shield.Collider).Advance(Boxes, out cost);
            if (!hit.Hit || hit.OverlapX is null or 0 || hit.OverlapY is null or 0) return false;
            collisions += cost;
            var shape = shield.Collider.Read(Boxes);
            var feedback = new X3DefeatFeedbackClock(shot.Motion.Vx, now.Right, shield.Collider.X >= receiver.X);
            bodies += feedback.Cycles(hit, shape[2], shape[3]) + 178 + 44;
            return true;
        }

        private bool Enemy(ushort page, Actor old, Actor now)
        {
            byte side = (byte)(now.Right ? 0x6B : 0x2B);
            switch (old.Enemy.Family)
            {
                case 9:
                    return old.Enemy.Stage == 4 ? Ring(page, old, now) : Spark(page, old, now);
                case 0x0B:
                    return Missile(page, old, now, side);
                case 0x11:
                    if (old.Age == 0 && now.Age == 1)
                    {
                        bool right = (short)(after.Actors[PlayerPage].X - now.X) >= 0;
                        if (now.Right != right || now.Visible || now.Image != 0 || now.Health != 12 ||
                            now.Enemy is not { Phase: 2, Volley: 48 }) return false;
                        bodies += X3CrablasterClock.Setup(right);
                        display += X3AnimationStart.BaseCycles;
                        return true;
                    }
                    return old.Health < 5 ? BrokenCrab(page, old, now) : IntactCrab(page, old, now);
                case 0x18:
                    return Gunner(page, old, now);
                case 3:
                    if (old.Enemy.Phase == 4)
                        return Shatter(old, now, rotor: true);
                    if (now.Age < 3)
                    {
                        // $04:EB26 initializes on the projectile pass
                        // after the body claimed a late rotor slot.
                        if (now.Age == 2 && !now.Visible &&
                            before.Actors.TryGetValue(old.Enemy.Parent, out var owner) && owner.Enemy.Family == 6)
                            bodies += new X3RotorClock(page, 0, 0).Advance(2).CpuMasterCycles;
                        return true;
                    }
                    Tick(page, old, now);
                    if (!Check(page, old, X3WindowKind.Lifetime)) return false;
                    // The projectile pass sees a defeated owner's
                    // header before the later body can release it.
                    if (before.Actors.TryGetValue(old.Enemy.Parent, out var parent) &&
                        parent.Enemy.Family == 6 && parent.Age >= 2 && (parent.Health == 0 || parent.Enemy.CommanderReleasing))
                    {
                        if (now.Enemy.Phase != 4 || now.Visible || now.Health != old.Health) return false;
                        bodies += new X3RotorClock(page, 2, 0).Advance(4, true).CpuMasterCycles;
                        return true;
                    }
                    var rotor = Box(old, (byte)(old.Right ? 0x6B : 0x2B), 0xD14D);
                    ushort winner = Winner(page, old, rotor);
                    if (winner != 0)
                    {
                        if (old.Health != 12 || now.Health != 0 || now.Enemy.Phase != 4 ||
                            shots[(winner - 0x10D8) / 64] is not { Family: 0x0D, Collider.Descriptor: 0xB9EA } frost ||
                            !after.Actors.TryGetValue(winner, out var shot) ||
                            shot.Flight is not { Routine: 6, Phase: 4 }) return false;
                        var hit = new X3ActorPairClock(page, rotor, frost.Collider).Advance(Boxes, out int repeated);
                        collisions += repeated;
                        bodies += new X3RotorClock(page, 2, 0).FrostDefeat(hit, shot.Motion.Vx, old.Right,
                            frost.Collider.X >= rotor.X).CpuMasterCycles;
                        return true;
                    }
                    bool draw = Draw(page, old, now);
                    bodies += new X3RotorClock(page, 2, 0).Advance(2, true, 0, draw).CpuMasterCycles;
                    return true;
                case 4:
                    return Arc(page, old, now, side);
                case 6:
                    return Commander(page, old, now, side);
                default:
                    return false;
            }
        }
    }
}
