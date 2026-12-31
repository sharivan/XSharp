using System.Buffers.Binary;
using XSharp.Enemies.X3;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Parity;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        // Indices point into the services reconstructed earlier in this
        // pass. A call can have both lifetime and ordinary visibility.
        private sealed class ActorLinks(SweepInput sweep, ushort page)
        {
            private static int? Index<T>(T[]? calls, Predicate<T> match)
            {
                int i = calls == null ? -1 : Array.FindIndex(calls, match);
                return i < 0 ? null : i;
            }

            public int? Tick { get; } = Index(sweep.Display?.Ticks, c => c.Before.Page == page);
            public int? Move { get; } = Index(sweep.Motion?.Moves, c => c.Entry.Page == page);
            public int? Contact { get; } = Index(sweep.Terrain?.Contacts, c => c.Page == page);
            public int? Pair { get; } = Index(sweep.Collisions?.Pairs, c => c.Before.Page == page);
            public int? Scan { get; } = Index(sweep.Collisions?.Scans, c => c.Before.Page == page);
            public int? Window { get; } = Index(sweep.Visibility?.Checks,
                c => c.Entry.Page == page && c.Entry.Kind == X3WindowKind.Ordinary);
            public int? Lifetime { get; } = Index(sweep.Visibility?.Checks,
                c => c.Entry.Page == page && c.Entry.Kind == X3WindowKind.Lifetime);

            public FrameCall? Animation => Tick is int i ? sweep.Display!.Ticks[i] : null;
            public byte? ContactFlags => Contact is int i ? sweep.Terrain!.Contacts![i].Flags : null;
            public bool? Hit => Pair is int i ? sweep.Collisions!.Pairs[i].Result.Hit : null;
            public ushort? Weapon => Scan is int i ? sweep.Collisions!.Scans[i].Slot : null;
            public bool? Inside => Lifetime is int i ? sweep.Visibility!.Checks[i].Inside : null;
            public bool? Draw => Window is int i ? sweep.Visibility!.Checks[i].Inside : null;
        }

        private static ushort ActorWord(byte[] row, int offset) =>
            BinaryPrimitives.ReadUInt16LittleEndian(row.AsSpan(offset));

        private static void ActorWord(byte[] row, int offset, int value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(offset), (ushort)value);

        private static void ActorScript(byte[] row, X3AnimationTick tick)
        {
            row[15] = tick.Flags;
            row[19] = tick.Timer;
            ActorWord(row, 20, tick.Pointer);
            row[23] = tick.Pose;
        }

        // Import a stale field only once, from the startup state. Reuse
        // preserves the fractions, local counters and former velocities.
        private readonly Dictionary<ushort, byte[]> actorRows = new();
        private byte[] ActorRecord(ushort page, int length) =>
            actorRows.TryGetValue(page, out var data) ? data : initial.AsSpan(page, length).ToArray();

        private void RememberActor(ushort page, byte[] end)
        {
            var copy = (byte[])end.Clone();
            copy[14] &= 0x7F;
            actorRows[page] = copy;
        }

        private static void CheckActor(byte[] expected, byte[] actual, params (int Start, int End)[] fields)
        {
            Assert.Equal(expected.Length, actual.Length);
            foreach (var (start, end) in fields)
                Assert.Equal(expected[start..end], actual[start..end]);
        }

        public int ArcVisits { get; private set; }
        public int ArcClocks { get; private set; }
        public int RotorVisits { get; private set; }
        public int RotorClocks { get; private set; }
        public int CommanderVisits { get; private set; }
        public int CommanderClocks { get; private set; }
        public int ItemVisits { get; private set; }
        public int ItemClocks { get; private set; }
        private byte savedAction = initial[0xA42];
        private byte reserve = initial[0x1FB7];

        private SweepInput ProjectEnemyActors(SweepInput sweep, Dictionary<ushort, Slot> before,
            Dictionary<ushort, Slot> after)
        {
            var arcs = new List<ArcCall>();
            var rotor = new List<RotorCall>();
            var items = new List<HealthItemCall>();
            var commanders = new List<CommanderCall>();
            bool direct = held || game.Freezing;

            // The projectile pass sees the previous owner. The commander
            // subsequently sees this visit's rotor state, even if dying.
            if (!held)
                foreach (var (page, old) in before.OrderBy(p => p.Key))
                {
                    if (old.Owner is EarthCommanderRotor)
                        rotor.Add(ProjectRotor(sweep, page, old, before));
                    if (old.Owner is EarthCommanderArc { Rotating: false } arc)
                        arcs.Add(ProjectArc(sweep, page, old, arc, before, after));
                }
            foreach (var (page, old) in before.OrderBy(p => p.Key))
            {
                after.TryGetValue(page, out var current);
                if (old.Owner is SmallHealthRecover or BigHealthRecover)
                    items.Add(ProjectHealthItem(sweep, page, old, current, before[0x09D8], after[0x09D8]));
                if (old.Owner is EarthCommander && !game.Freezing)
                    commanders.Add(ProjectCommander(sweep, page, old, current, before, after));
            }
            for (ushort page = 0x1818; page < 0x1D18; page += 32)
            {
                before.TryGetValue(page, out var old);
                after.TryGetValue(page, out var current);
                if ((old.Owner ?? current.Owner) is X3SmallExplosionEffect)
                    rotor.Add(ProjectSmallExplosion(sweep, page, old, current));
            }

            Assert.Equal(sweep.Rotor?.Calls.Length ?? 0, rotor.Count);
            Assert.Equal(sweep.HealthItems?.Calls.Length ?? 0, items.Count);
            Assert.Equal(sweep.Commanders?.Calls.Length ?? 0, commanders.Count);
            Assert.Equal(sweep.Arcs?.Calls.Length ?? 0, arcs.Count);
            ArcVisits += arcs.Count;
            RotorVisits += rotor.Count;
            ItemVisits += items.Count;
            CommanderVisits += commanders.Count;
            return sweep with
            {
                Arcs = arcs.Count == 0 ? null : new(arcs.ToArray(), 0, sweep.Arcs!.Other),
                Rotor = rotor.Count == 0 ? null : new(rotor.ToArray(), 0, sweep.Rotor!.Other,
                    direct ? rotor.Select(c => c.Before.Length == 32 ? 0x01F31C : 0x04EB26).ToArray() : null),
                HealthItems = items.Count == 0 ? null : new(items.ToArray(), 0, sweep.HealthItems!.Other,
                    direct ? Enumerable.Repeat(0x01D6BD, items.Count).ToArray() : null),
                Commanders = commanders.Count == 0 ? null : new(commanders.ToArray(), 0, sweep.Commanders!.Other,
                    direct ? Enumerable.Repeat(0x07995D, commanders.Count).ToArray() : null)
            };
        }

        // $04:EC0A sees the owner's preceding state. The projectile pool
        // runs before $07:995D. Spinning arcs take a different handler.
        private ArcCall ProjectArc(SweepInput sweep, ushort page, Slot old, EarthCommanderArc arc,
            Dictionary<ushort, Slot> before, Dictionary<ushort, Slot> after)
        {
            var links = new ActorLinks(sweep, page);
            var (owner, body) = before.Single(pair => ReferenceEquals(pair.Value.Owner, arc.Owner.Target));
            var state = actorRows[owner];
            var motion = body.Motion;
            var parent = new X3ArcParent(state[1], state[2], (byte)(body.Visible ? 0x81 : 0),
                motion.X, motion.Y, (short)ActorWord(state, 26), (short)ActorWord(state, 28), false);
            var start = ActorRecord(page, 64);
            start[0] = 1;
            start[10] = old.Family;
            start[11] = (byte)(arc.Mirrored ? 0 : 1);
            start[22] = 9;
            ActorWord(start, 62, owner);
            ActorPosition(start, old.Motion);
            var entry = new X3EarthArcClock(page, start[1], start[57], start[14] != 0);
            var step = entry.Advance(parent, links.Inside, links.Hit, links.Draw);
            ArcClocks += step.CpuMasterCycles;
            var end = (byte[])start.Clone();
            (end[0], end[1], end[57]) = (step.Active, step.Routine, step.Timer);
            end[14] = (byte)(links.Draw == true ? 0x81 : 0);
            if (entry.Routine == 0)
            {
                ActorWord(end, 32, 0xD17D);
                end[39] = 1;
            }
            if (step.X is int x && step.Y is int y)
            {
                var actual = after[page].Motion;
                Assert.Equal((x, y), (actual.X, actual.Y));
                ActorPosition(end, actual);
            }
            Assert.Equal(step.Active != 0, after.ContainsKey(page));
            ActorScript(end, scripts[page]);
            if (step.Active == 0) end[15] = 0;
            RememberActor(page, end);

            var call = new ArcCall(page, start, end, parent, links.Tick, links.Lifetime, links.Pair, links.Window);
            var expected = sweep.Arcs!.Calls.Single(c => c.Page == page);
            CheckActor(expected.Before, start, (0, 4), (10, 12), (14, 15), (22, 23), (62, 64));
            if (entry.Routine != 0)
                CheckActor(expected.Before, start, (15, 16), (19, 24), (32, 34), (39, 40), (57, 58));
            if (step.X.HasValue) CheckActor(expected.After, end, (4, 10));
            CheckActor(expected.After, end, (0, 4), (10, 12), (14, 16), (19, 24), (57, 58), (62, 64));
            Assert.Equal(expected with { Before = start, After = end }, call);
            return call;
        }

        private RotorCall ProjectRotor(SweepInput sweep, ushort page, Slot old, Dictionary<ushort, Slot> before)
        {
            var links = new ActorLinks(sweep, page);
            byte[] start = ActorRecord(page, 64);
            start[0] = 1;
            start[10] = old.Family;
            start[39] = (byte)old.Health;
            byte? owner = null;
            if (start[1] != 4)
            {
                ushort commander = before.Single(p => p.Value.Owner is EarthCommander).Key;
                owner = actorRows[commander][1];
            }
            var step = new X3RotorClock(page, start[1], start[2]).Advance(owner ?? 0, links.Inside, links.Weapon, links.Draw);
            return RotorReturn(sweep, page, start, links, step, owner);
        }

        private RotorCall ProjectSmallExplosion(SweepInput sweep, ushort page, Slot old, Slot current)
        {
            var links = new ActorLinks(sweep, page);
            var start = old.Owner == null ? new byte[32] : ActorRecord(page, 32);
            start[0] = 1;
            start[10] = (old.Owner == null ? current : old).Family;
            start[11] = 5;
            start[22] = 8;
            var step = new X3SmallExplosionClock(page, start[1]).Advance(links.Animation?.After.Flags);
            Assert.Equal(step.Active != 0, current.Owner != null);
            return RotorReturn(sweep, page, start, links, step, null);
        }

        private RotorCall RotorReturn(SweepInput sweep, ushort page, byte[] start, ActorLinks links,
            X3ActorBodyStep step, byte? owner)
        {
            var end = (byte[])start.Clone();
            (end[0], end[1], end[2]) = (step.Active, step.Routine, step.Phase);
            end[14] = (byte)(links.Draw == true ? 0x81 : 0);
            ActorScript(end, scripts[page]);
            if (end[0] == 0) end[15] = 0;
            RememberActor(page, end);
            RotorClocks += step.CpuMasterCycles;
            var call = new RotorCall(page, start, end, owner, links.Tick, links.Lifetime, links.Scan, links.Window);
            var expected = sweep.Rotor!.Calls.Single(c => c.Page == page);
            CheckActor(expected.Before, start, (0, 3), (10, 11));
            if (links.Tick.HasValue) CheckActor(expected.Before, start, (15, 16), (19, 22), (23, 24));
            if (links.Scan.HasValue) Assert.Equal(expected.Before[39], start[39]);
            if (start.Length == 32) CheckActor(expected.Before, start, (11, 12), (22, 23));
            CheckActor(expected.After, end, (0, 3), (14, 16), (19, 22), (23, 24));
            Assert.Equal(expected with { Before = start, After = end }, call);
            return call;
        }

        private static void ActorPosition(byte[] row, X3ActorMotion motion)
        {
            row[4] = (byte)motion.X;
            ActorWord(row, 5, motion.X >> 8);
            row[7] = (byte)motion.Y;
            ActorWord(row, 8, motion.Y >> 8);
        }

        private HealthItemCall ProjectHealthItem(SweepInput sweep, ushort page, Slot old, Slot current,
            Slot player, Slot nextPlayer)
        {
            var links = new ActorLinks(sweep, page);
            byte[] start = ActorRecord(page, 48);
            if (start[1] == 0)
            {
                start[0] = 1;
                start[10] = old.Family;
                start[11] = (byte)(old.Owner is SmallHealthRecover ? 2 : 0);
                ActorPosition(start, old.Motion);
            }

            var meters = new X3HealthItemMeters((byte)player.Health, initial[0x1FD2], reserve, savedAction);
            var clock = new X3HealthItemClock(page, start[11], (short)ActorWord(start, 28), start[43]);
            var step = clock.Advance(X3HealthItemState.Read(start), meters, links.ContactFlags, links.Hit);
            ItemClocks += step.CpuMasterCycles;
            var end = (byte[])start.Clone();
            var state = step.State;
            (end[0], end[1], end[2], end[3]) = (state.Active, state.Routine, state.Phase, state.Mode);
            (end[38], end[39]) = (state.Timer, state.Counter);
            if (start[1] == 0)
            {
                end[17] = 0x24;
                ActorWord(end, 32, start[11] == 2 ? 0xD4CB : 0xD4D5);
                end[22] = 0x12;
            }
            if (current.Owner != null)
            {
                ActorPosition(end, current.Motion);
                if (step.Move || start[1] == 2 && start[2] == 0 && start[3] == 0)
                    ActorWord(end, 28, current.Motion.Vy);
                ActorScript(end, scripts[page]);
            }
            if (step.Draw) end[14] = 0x81;
            if (step.State.Active == 0) end[14] = end[15] = 0;
            end[43] = links.ContactFlags ?? start[43];
            RememberActor(page, end);
            reserve += (byte)step.ReserveGain;
            if (step.Request == 0x98)
                savedAction = FrostDisplayState.Movement(game.Player.State);
            var call = new HealthItemCall(page, start, end, meters, (byte)nextPlayer.Health, reserve,
                step.Request ?? 0, links.Lifetime, links.Move, links.Window, links.Contact, links.Pair, links.Tick);
            var expected = sweep.HealthItems!.Calls.Single(c => c.Page == page);
            CheckActor(expected.Before, start, (0, 12), (14, 16), (17, 18), (19, 24), (28, 30),
                (32, 34), (38, 40), (43, 44));
            CheckActor(expected.After, end, (0, 12), (14, 16), (17, 18), (19, 24), (28, 30),
                (32, 34), (38, 40), (43, 44));
            Assert.Equal(expected with { Before = start, After = end }, call);
            return call;
        }

        private CommanderCall ProjectCommander(SweepInput sweep, ushort page, Slot old, Slot current,
            Dictionary<ushort, Slot> before, Dictionary<ushort, Slot> after)
        {
            static byte Projectiles(Dictionary<ushort, Slot> slots)
            {
                byte mask = 0;
                for (int i = 0; i < 8; ++i)
                    if (slots.ContainsKey((ushort)(0x1318 + 64 * i))) mask |= (byte)(1 << i);
                return mask;
            }

            var links = new ActorLinks(sweep, page);
            var start = ActorRecord(page, 64);
            start[0] = 1;
            start[10] = old.Family;
            start[11] = 0;
            ActorPosition(start, old.Motion);
            if (links.Scan != null) start[39] = (byte)old.Health;
            var entry = new X3CommanderState(start[0], start[1], start[2], start[3], start[53], start[54],
                start[55], start[56], start[57], (short)ActorWord(start, 26), (short)ActorWord(start, 28));
            byte? rotor = entry.Routine == 2 ? actorRows[ActorWord(start, 60)][1] : null;
            byte? occupied = entry.Routine == 0 || entry.Routine == 2 && (entry.Volley == 0 || rotor == 4)
                ? Projectiles(before) : null;
            var motion = current.Owner == null ? old.Motion : current.Motion;
            ushort x = (ushort)(after[0x09D8].Motion.X >> 8);
            var services = new X3CommanderServices((ushort)(motion.X >> 8), (ushort)(motion.Y >> 8), x,
                ActorWord(start, 58), occupied ?? 0, rotor, old.Visible, links.Hit, links.Weapon, links.Draw);
            var step = new X3EarthCommanderClock(page).Advance(entry, services);
            CommanderClocks += step.CpuMasterCycles;

            var end = (byte[])start.Clone();
            var state = step.State;
            (end[0], end[1], end[2], end[3]) = (state.Active, state.Routine, state.Phase, state.Side);
            (end[53], end[54], end[55], end[56], end[57]) =
                (state.Stage, state.Angle, state.Delay, state.Wait, state.Volley);
            ActorWord(end, 26, state.Vx);
            ActorWord(end, 28, state.Vy);
            ActorPosition(end, motion);
            if (entry.Routine == 0)
            {
                end[22] = 9;
                ActorWord(end, 58, old.Motion.Y >> 8);
                ActorWord(end, 32, 0xBCD3);
                if (step.InstalledRotor is ushort address) ActorWord(end, 60, address);
            }
            end[14] = (byte)(links.Draw == true ? 0x81 : 0);
            ActorScript(end, scripts[page]);
            if (state.Active == 0) end[15] = 0;
            RememberActor(page, end);
            byte? allocated = occupied.HasValue ? step.Allocated : null;
            if (occupied is byte taken) Assert.Equal(Projectiles(after), taken | step.Allocated);
            var call = new CommanderCall(page, start, end, x, rotor, occupied, allocated, links.Tick, links.Scan,
                links.Pair, links.Window, links.Move, null, null);
            var expected = sweep.Commanders!.Calls.Single(c => c.Page == page);
            CheckActor(expected.Before, start, (0, 12), (14, 16), (19, 24), (26, 30), (32, 34), (53, 62));
            if (links.Scan.HasValue) Assert.Equal(expected.Before[39], start[39]);
            CheckActor(expected.After, end, (0, 12), (14, 16), (19, 24), (26, 30), (32, 34), (53, 62));
            Assert.Equal(expected with { Before = start, After = end }, call);
            return call;
        }
    }
}
