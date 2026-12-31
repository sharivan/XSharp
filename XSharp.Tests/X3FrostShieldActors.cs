using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        private readonly Dictionary<ushort, X3FrostShieldControl.State> shields = new();
        public int ShieldVisits { get; private set; }
        public int ShieldClocks { get; private set; }
        public int ShieldBursts { get; private set; }

        private static byte[] ShieldRecord(X3FrostShieldControl.State shot, byte routine, bool visible)
        {
            var row = new byte[64];
            row[0] = 1;
            row[1] = routine;
            row[2] = shot.Phase;
            row[3] = shot.Variant;
            row[10] = 13;
            row[14] = (byte)(visible ? 0x81 : 0);
            row[15] = row[55] = shot.PreviousFlags;
            row[17] = (byte)(shot.Right ? 0x66 : 0x26);
            ActorWord(row, 26, shot.Vx);
            ActorWord(row, 28, shot.NativeVy);
            row[30] = shot.Ay;
            row[31] = unchecked((byte)shot.Ax);
            row[48] = shot.Disabled;
            row[56] = unchecked((byte)shot.Upload);
            row[58] = shot.Timer;
            row[59] = shot.Fragments;
            ActorWord(row, 60, shot.Limit);
            return row;
        }

        private SweepInput ProjectShields(SweepInput sweep, Dictionary<ushort, Slot> before,
            Dictionary<ushort, Slot> after)
        {
            var calls = new List<ShieldCall>();
            int skipped = 0;
            for (ushort page = 0x10D8; page < 0x1318; page += 64)
            {
                bool had = shields.Remove(page, out var old);
                if (!after.TryGetValue(page, out var current))
                {
                    if (had) Assert.Equal(10, old.Routine);
                    continue;
                }
                var weapon = Assert.IsType<X3FrostShieldWeapon>(current.Owner);
                var shot = NormalControl(weapon).Snapshot;
                shields[page] = shot;
                if (held || game.Freezing) continue;
                if (!had || old.Phase == 0)
                {
                    ++skipped; // Accounted for by the separate windup path.
                    continue;
                }

                var links = new ActorLinks(sweep, page);
                bool inside = links.Draw == true;
                byte[] start = ShieldRecord(old, old.Routine, false);
                start[14] = (byte)(before[page].Visible ? 1 : 0);
                // The receiver can queue routine 6 after the weapon has
                // already returned. It is read at the next weapon visit.
                byte routine = shot.Routine;
                if (routine == 6)
                {
                    Assert.Contains(sweep.Collisions!.Scans, c => c.Slot == page);
                    routine = 2;
                }
                byte[] end = ShieldRecord(shot, routine, inside);
                end[43] = links.ContactFlags ?? 0;
                int? steering = null;
                if (old.Phase == 2 && old.Routine == 2)
                    steering = Array.FindIndex(sweep.Display!.Steering!, c => c.Before.Page == page);

                BurstInput? burst = null;
                if (old.Routine == 6)
                {
                    ulong occupied = ((1UL << 40) - 1) & ~vacantSmall;
                    var entry = new X3FrostBurstClock(page, occupied, IcePieces);
                    var (next, count) = entry.Advance(!inside, out int work);
                    ulong taken = occupied;
                    foreach (var (address, slot) in after)
                        if (slot.Owner is X3FrostFragment) taken |= 1UL << ((address - 0x1818) / 32);
                    Assert.Equal(next, taken);
                    burst = new(occupied, IcePieces, next, count);
                    ShieldClocks += work;
                    ++ShieldBursts;
                }
                else
                {
                    var entry = new X3FrostBodyClock(page, old.Routine, old.Phase, old.Disabled, old.Fragments,
                        old.Timer, old.PreviousFlags, old.Phase == 4 ? old.NativeVy : old.Vx,
                        old.Phase == 4 ? old.Ay : unchecked((byte)old.Ax), old.Right, old.Limit);
                    ShieldClocks += entry.CpuMasterCycles(end[43], links.Animation?.After.Flags ?? 0, !inside);
                }

                var call = new ShieldCall(page, start, end, burst, links.Contact, links.Move, links.Window,
                    links.Tick, steering);
                var expected = sweep.Shields!.Calls[calls.Count];
                CheckActor(expected.Before, start, (0, 4), (10, 11), (14, 16), (17, 18), (26, 32),
                    (48, 49), (55, 57), (58, 62));
                CheckActor(expected.After, end, (0, 4), (10, 11), (14, 16), (17, 18), (26, 32),
                    (48, 49), (55, 57), (58, 62));
                if (links.Contact.HasValue) Assert.Equal(expected.After[43], end[43]);
                Assert.Equal(expected with { Before = start, After = end }, call);
                calls.Add(call);
            }
            Assert.Equal(sweep.Shields?.Calls.Length ?? 0, calls.Count);
            if (calls.Count == 0) return sweep;
            Assert.Equal(sweep.Shields!.Skipped, skipped);
            ShieldVisits += calls.Count;
            return sweep with { Shields = new(calls.ToArray(), skipped, sweep.Shields.Other) };
        }
    }
}
