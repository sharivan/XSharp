using XSharp.Enemies.X3;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        private byte damageColumn = initial[0x1F2F];
        public int BreakVisits { get; private set; }
        public int BreakClocks { get; private set; }
        public int LaunchVisits { get; private set; }
        public int LaunchClocks { get; private set; }

        // $01:A869 spends the first command and claims its four ice pieces
        // before the enemy dispatch. $07:B7CB consumes the next five random
        // values before the small-object pool installs either set of pieces.
        private SweepInput ProjectBreak(SweepInput sweep, ushort page, byte[] start,
            Dictionary<ushort, Slot> before, Dictionary<ushort, Slot> after, byte cursor)
        {
            var shield = Assert.Single(sweep.Shields!.Calls, c => c.Burst != null);
            Assert.Equal(6, shield.Before[1]);
            cursor = (byte)((cursor + 2) & 30);
            ulong effects = shield.Burst!.Next;
            ushort items = 0;
            foreach (ushort address in before.Keys)
                if (address is >= 0x1518 and < 0x1818)
                    items |= (ushort)(1 << ((address - 0x1518) / 48));

            // Claim in pool order. The handler validates every vacancy
            // against the mask. Only fields written or read by these paths
            // are projected. Free records can retain unrelated old bytes.
            var slots = new List<X3BreakSlot>();
            foreach (var (address, actor) in after.OrderBy(p => p.Key))
                if (!before.ContainsKey(address) && actor.Owner is CrablasterShellPiece or X3SmallExplosionEffect)
                {
                    // The launcher rewrites integer coordinates only. Keep
                    // the previous fractions and lifetime word of each slot.
                    var data = new byte[32];
                    data[4] = (byte)actor.Motion.X;
                    data[7] = (byte)actor.Motion.Y;
                    ActorWord(data, 12, actor.Limit);
                    slots.Add(new(address, data));
                }
            foreach (var (address, actor) in after.OrderBy(p => p.Key))
                if (!before.ContainsKey(address) && actor.Owner is SmallHealthRecover or BigHealthRecover)
                    slots.Add(new(address, new byte[48]));
            var allocations = slots.Select(slot => new BreakAllocation(slot.Page, (byte[])slot.Data.Clone(), slot.Data)).ToArray();

            ushort playerX = (ushort)(after[0x9D8].Motion.X >> 8);
            ushort seed = sweep.Input!.After.Seed;
            var end = (byte[])start.Clone();
            var clock = new X3CrablasterBreakClock(page, playerX, damageColumn, cursor, effects, items);
            var result = clock.Advance(end, seed, slots.ToArray(), image.AsSpan(6 * 0x8000, 0x8000));
            BreakVisits++;
            BreakClocks += result.CpuMasterCycles;
            RememberActor(page, end);
            var call = new CrabBreakCall(page, start, end, seed, result.Seed, damageColumn, playerX,
                cursor, result.Queue, result.Command, effects, result.Effects, items, result.Items,
                allocations, ActorWord(start, 12) == 0 ? null : (byte)1, result.EventFlag);
            var expected = Assert.Single(sweep.CrabBreaks!.Calls);
            CheckActor(expected.Before, start, (0, 4), (5, 7), (8, 25), (32, 41));
            CheckActor(expected.After, end, (0, 4), (5, 7), (8, 25), (32, 41));
            Assert.Equal(expected with { Before = start, After = end, Slots = allocations }, call);
            Assert.Equal(expected.Slots.Length, allocations.Length);
            for (int i = 0; i < allocations.Length; ++i)
            {
                var actual = allocations[i];
                var cpu = expected.Slots[i];
                Assert.Equal(cpu.Page, actual.Page);
                CheckActor(cpu.Before, actual.Before, (0, 2));
                CheckActor(cpu.After, actual.After, (0, 2), (5, 7), (8, 12));
                if (actual.After[10] == 0x2B)
                    CheckActor(cpu.After, actual.After, (17, 19), (22, 23), (24, 25));
            }
            sweep = sweep with { CrabBreaks = new([call], 0, sweep.CrabBreaks.Other) };
            return ProjectLaunches(sweep, shield, allocations, result.Seed, before, after);
        }

        private SweepInput ProjectLaunches(SweepInput sweep, ShieldCall shield, BreakAllocation[] allocations,
            ushort seed, Dictionary<ushort, Slot> before, Dictionary<ushort, Slot> after)
        {
            var calls = new List<FragmentStartCall>();
            foreach (var (page, actor) in after.OrderBy(p => p.Key))
            {
                if (before.ContainsKey(page) || actor.Owner is not (X3FrostFragment or CrablasterShellPiece)) continue;
                bool ice = actor.Owner is X3FrostFragment;
                byte[] start;
                if (ice)
                {
                    start = new byte[32];
                    start[0] = 1;
                    start[10] = actor.Family;
                    start[11] = 4;
                    ActorWord(start, 12, shield.Page);
                    start[17] = shield.After[17];
                    start[22] = 0x10;
                    ActorPosition(start, actor.Motion);
                }
                else start = (byte[])allocations.Single(a => a.Page == page).After.Clone();
                var end = (byte[])start.Clone();
                var clock = new X3FragmentStartClock(page, ice, null);
                ushort next = clock.Advance(end, seed, image.AsSpan(6 * 0x8000, 0x8000),
                    image.AsSpan(0x3F * 0x8000, 0x8000), out int cycles);
                LaunchClocks += cycles;
                var call = new FragmentStartCall(page, ice, start, end, seed, next, null);
                var expected = sweep.FragmentStarts!.Calls[calls.Count];
                CheckActor(expected.Before, start, (0, 14), (17, 18), (22, 23));
                CheckActor(expected.After, end, (0, 14), (15, 18), (19, 24), (26, 32));
                Assert.Equal(expected with { Before = start, After = end }, call);
                Assert.Equal((actor.Motion.Vx, actor.Motion.Vy), ((short)ActorWord(end, 26), (short)ActorWord(end, 28)));
                Assert.Equal(actor.Limit, ActorWord(end, 12));
                var frame = scripts[page];
                Assert.Equal((frame.Flags, frame.Timer, frame.Pointer, frame.Pose), (end[15], end[19], ActorWord(end, 20), end[23]));
                calls.Add(call);
                seed = next;
            }
            Assert.Equal(game.RNG.Value, seed);
            Assert.Equal(sweep.FragmentStarts!.Calls.Length, calls.Count);
            LaunchVisits += calls.Count;
            return sweep with { FragmentStarts = new(calls.ToArray(), 0, sweep.FragmentStarts.Other) };
        }
    }
}
