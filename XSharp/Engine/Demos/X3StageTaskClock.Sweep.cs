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
using XSharp.Gameplay;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    private sealed partial class Sweep
    {
        private readonly BaseEngine game;
        private readonly Scene before, after;
        private readonly byte[] state;
        private readonly X3MainInput input;
        private readonly int decode, camera;
        private readonly bool opening;
        private ulong small;
        private byte iceCount;
        private int pools, wrappers, display, motion, visibility, collisions, terrain, bodies;
        private int prepass, shoulders, movement, tail, post, services;
        public int Front => decode + camera + pools + wrappers + display + motion + visibility + collisions + terrain +
            bodies + prepass + shoulders + movement + tail + post + services;

        public Sweep(X3StageTaskClock clock, int decode, int camera)
        {
            this.decode = decode;
            this.camera = camera;
            game = clock.game;
            opening = clock.opening;
            state = clock.state;
            input = clock.input;
            before = clock.before;
            after = clock.after;
        }

        public bool Measure()
        {
            if (!(opening ? Air() : Player())) return false;
            services = X3SweepServiceClock.EmptyVehicle(0) + X3SweepServiceClock.ApplyScrollAnchor(state);
            foreach (var (page, actor) in before.Actors)
            {
                if (page is >= 0x1818 and < 0x1D18) small |= 1UL << ((page - 0x1818) / 32);
                if (actor.Owner is X3FrostFragment) iceCount++;
            }
            Span<ulong> visits = stackalloc ulong[Pools.Length];
            visits.Clear();
            for (byte pool = 0; pool < 7; ++pool)
            {
                var (first, stride, count) = Pools[pool];
                for (int i = 0; i < count; ++i)
                {
                    ushort page = (ushort)(first + stride * i);
                    bool had = before.Actors.TryGetValue(page, out var old);
                    bool has = after.Actors.TryGetValue(page, out var now);
                    // Player allocations precede weapons and charge.
                    // Early actors can allocate effects before their pass.
                    if (!had && (!has || pool is not (0 or 1 or 5))) continue;
                    visits[pool] |= 1UL << i;
                    if (!Visit(page, old, now, had, has)) return false;
                    wrappers += new X3ActorWrapperClock(pool, 0).ActiveCpuMasterCycles;
                }
            }

            for (int i = 0; i < 3; ++i) state[0xAE8 + i * 32] = 0;
            foreach (var part in game.Player.X3Followers.Active)
            {
                int page = part.Address;
                visits[7] |= 1UL << ((page - 0xAE8) / 32);
                state[page] = 1;
                state[page + 14] = (byte)(part.Submitted ? 1 : 0);
                wrappers += new X3ActorWrapperClock(7, part.Dispatch).ActiveCpuMasterCycles;
                bodies += new X3ArmorFollowerClock(part.Address, part.Initialization).CpuMasterCycles;
                if (!part.Submitted) continue;
                if (part.Pose.Image is not byte image) return false;
                Submit(part.Sheet, image, part.Pose.Y, (part.Pose.Attributes & 64) != 0, (part.Pose.Attributes & 128) != 0);
            }
            pools = X3ActorSweepClock.CpuMasterCycles(visits);
            return true;
        }

        private bool Visit(ushort page, Actor old, Actor now, bool had, bool has)
        {
            if (had && old.Fragment) return Fragment(page, old, now, has);
            if (!has && old.Enemy is { Family: 0x11, Phase: 4 })
                return BreakShell();
            if (!has)
                return old.Owner is X3DashDust or X3GroundDashSpark or X3SmallExplosionEffect || old.Enemy.Family == 4;
            switch (now.Owner)
            {
                case VerticalLift:
                    return had && Deck(page, old, now);
                case CameraLockTrigger region:
                    return had && Region(page, region);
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
                        bodies += service.MinimumCycles((byte)old.Support, out _);
                    }
                    return true;
                case X3FrostShieldWeapon shot:
                    shots[(page - 0x10D8) / 64] = new(shot.NativeWeaponIndex, now.Flight.Disabled,
                        Box(now, (byte)(now.Right ? 0x66 : 0x26), shot.FlightBox));
                    return had && Shield(page, old, now);
                case ChargingEffect:
                    var x = game.Player;
                    var charge = after.Charge;
                    var particle = new X3ChargeParticleClock(page, !had, state[0x9FF], after.Selection, charge.Counter,
                        charge.Phase, x.PlayingX3Zero, x.HasX3ArmUpgrade, charge.SaberStored != 0);
                    particle.Advance(before.Selection, out int work);
                    bodies += work;
                    Tick(page, old, now, !had);
                    Draw(page, now, now);
                    return true;
                case BigHealthRecover or SmallHealthRecover:
                    return had && HealthItem(page, old, now);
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
                    Tick(page, old, now);
                    Draw(page, now, now);
                    return true;
                case X3GroundDashSpark:
                    var spark = new X3MovementSparkClock(page, (byte)(had ? 1 : 0), 1, 0);
                    bodies += spark.Advance((byte)(game.Player.Dashing ? 0x14 : 4)).CpuMasterCycles;
                    if (!had) return true;
                    Tick(page, old, now);
                    Draw(page, now, now);
                    return true;
                case X3FrostFragment:
                case IX3TaskActor when now.Enemy.Family == 0x2B:
                    if (had) return false;
                    bodies += new X3FragmentStartClock(page, now.Owner is X3FrostFragment, null).DirectMinimum;
                    return true;
                case IX3TaskActor:
                    return had && Enemy(page, old, now);
                default:
                    return false;
            }
        }

        // The pending death emits the four shell pieces and the small
        // explosion before the late effects pass. Count the individual
        // searches only after confirming their slots and order.
        private bool BreakShell()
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
            if (!has) return true;
            Move(page, old.Motion, X3MotionKind.SubtractBoth, ay: 48);
            Tick(page, old, now);
            var gate = new X3EffectDisplayGate(page, (byte)((page - 0x1818) & 32), (byte)now.Age);
            display += gate.CpuMasterCycles;
            if (gate.Submitted) Draw(page, now, now);
            return true;
        }

        private bool Shield(ushort page, Actor old, Actor now)
        {
            var s = old.Flight;
            if (s.Variant != 0 || s.Upload >= 0) return false;
            if (s.Routine == 6 && s.Fragments == 0)
            {
                var entry = new X3FrostBurstClock(page, small, iceCount);
                var (next, count) = entry.Advance(!Draw(page, now, now), out int cost);
                for (int i = 0; i < 40; ++i)
                    if (((next ^ small) & (1UL << i)) != 0 &&
                        (!after.Actors.TryGetValue((ushort)(0x1818 + 32 * i), out var piece) || piece.Owner is not X3FrostFragment))
                        return false;
                (small, iceCount) = (next, count);
                bodies += cost;
                return true;
            }
            if (s.Routine != 2 || s.Phase is not (2 or 4 or 6 or 8 or 10))
                return false;
            bool flight = s.Phase == 2;
            if (flight)
            {
                new X3FrostFlightClock(page, s.Timer, s.NativeVy, (byte)(input.Held >> 8)).Advance(out int cost);
                display += cost;
                Move(page, old.Motion, X3MotionKind.SubtractSigned, (byte)s.Ax);
            }
            if (s.Phase == 4) Move(page, old.Motion, X3MotionKind.SubtractBoth, ay: s.Ay);
            if (flight || s.Phase is 6 or 8) Tick(page, old, now, s.Phase != now.Flight.Phase);
            ushort box = (ushort)(flight ? 0xB9F4 : s.Phase == 10 ? 0xBA08 : 0xB9EA);
            byte flags = Terrain(page, old, now, box, moving: s.Phase < 6);
            bool submitted = Draw(page, now, now);
            var body = new X3FrostBodyClock(page, s.Routine, s.Phase, s.Disabled, s.Fragments, s.Timer,
                s.PreviousFlags, flight ? s.Vx : s.NativeVy, flight ? (byte)s.Ax : s.Ay, s.Right, s.Limit);
            bodies += body.CpuMasterCycles(flags, 0, !submitted);
            return true;
        }

        private bool HealthItem(ushort page, Actor old, Actor now)
        {
            bool small = now.Owner is SmallHealthRecover;
            if (now.Age > 1 && !Check(page, old, X3WindowKind.Lifetime)) return false;
            if (now.Age == 2) return true;
            bool moved = old.Motion.Y != now.Motion.Y;
            Actor provisional = now;
            if (moved)
                provisional = now with { Motion = Move(page, old.Motion, X3MotionKind.SubtractBoth, ay: 55) };
            if (!Draw(page, provisional, now)) return false;
            if (now.Age <= 2 || old.Motion.Vy > 0 && now.Motion.Vy == 0) return true;
            ushort box = (ushort)(small ? 0xD4CB : 0xD4D5);
            byte flags = Terrain(page, old, now, box, (byte)(old.Support == 0 ? 0x24 : 0), old.Support < 2);
            if (Pair(page, Box(now, 0x24, box)).Hit) return false;
            var meter = new X3HealthItemMeters(state[0x9FF], state[0x1FD2], 0, 0);
            var item = new X3HealthItemClock(page, (byte)(small ? 2 : 0), old.Motion.Vy,
                (byte)(old.Support > 0 || old.Age == 2 ? 4 : 0));
            var phase = (byte)(old.Support >= 2 ? 4 : old.Motion.Vy > 0 ? 0 : 2);
            var start = new X3HealthItemState(1, 2, phase, (byte)(old.Support == 2 ? 0 : 1),
                (byte)(phase < 4 ? 255 : 242 - old.Support), 0);
            var step = item.Advance(start, meter, flags, false);
            bodies += step.CpuMasterCycles;
            if (step.Tick) Tick(page, old, now, rebound: true);
            return true;
        }

        private bool Enemy(ushort page, Actor old, Actor now)
        {
            byte side = (byte)(now.Right ? 0x6B : 0x2B);
            switch (old.Enemy.Family)
            {
                case 9:
                    return Spark(page, old, now);
                case 0x11:
                    return Volley(page, old, now);
                case 0x18:
                    return Gunner(page, old, now);
                case 3:
                    if (now.Age < 3) return true;
                    Tick(page, old, now);
                    if (!Check(page, old, X3WindowKind.Lifetime) || !Scan(page, old, Box(old, 0x2B, 0xD14D))) return false;
                    bool draw = Draw(page, old, now);
                    bodies += new X3RotorClock(page, 2, 0).Advance(2, true, 0, draw).CpuMasterCycles;
                    return true;
                case 4:
                    if (now.Age == 1) return true;
                    if (!before.Actors.Values.Any(a => a.Enemy.Family == 6 && a.Visible)) return false;
                    if (!Check(page, now, X3WindowKind.Lifetime)) return false;
                    Tick(page, old, now);
                    if (old.Visible && Pair(page, Box(now, side, 0xD17D)).Hit) return false;
                    Draw(page, now, now);
                    bodies += old.Visible ? 2478 : 2232;
                    return true;
                case 6:
                    if (now.Age < 2 || old.Enemy.Phase > 2) return false;
                    var commander = Box(now, side, 0xBCD3);
                    if (!Scan(page, old, commander) || old.Visible && Pair(page, commander).Hit) return false;
                    if (old.Motion.X != now.Motion.X || old.Motion.Y != now.Motion.Y)
                        Move(page, old.Motion, X3MotionKind.VelocityOnly);
                    Tick(page, old, now);
                    Draw(page, now, now);
                    bodies += (old.Enemy.Phase == 0 ? 2550 : 2600) - (old.Visible ? 0 : 246);
                    return true;
                default:
                    return false;
            }
        }
    }
}
