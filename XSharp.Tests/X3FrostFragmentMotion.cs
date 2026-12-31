using XSharp.Enemies.X3;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        private readonly Dictionary<ushort, (byte Active, byte Age)> fragments = new();
        public int FragmentTicks { get; private set; }
        public int FragmentRetirements { get; private set; }
        public int FragmentClocks { get; private set; }

        // $02:FD23 checks ice during recovery. Shell pieces enter at
        // $FD2B and pause with ordinary actors. Both share the same
        // small-slot sweep and observe earlier decrements of $0A82.
        private SweepInput ProjectFragments(SweepInput sweep, Dictionary<ushort, Slot> before,
            Dictionary<ushort, Slot> after)
        {
            var calls = new List<FragmentCall>();
            IcePieces = (byte)before.Values.Count(actor => actor.Owner is X3FrostFragment);
            byte count = IcePieces;
            foreach (var (page, old) in before.OrderBy(item => item.Key))
            {
                bool ice = old.Owner is X3FrostFragment;
                if (!ice && (game.Freezing || old.Owner is not CrablasterShellPiece)) continue;

                if (!fragments.TryGetValue(page, out var cursor))
                    cursor = (ice ? (byte)0x88 : (byte)1, 0);
                var entry = new X3FragmentClock(page, ice, old.Family, initial[0x1F5F],
                    (ushort)(old.Motion.X >> 8), (ushort)cameraLeft, (ushort)cameraTop, 48);
                var start = new X3FragmentState(cursor.Active, cursor.Age, (ushort)(old.Motion.Y >> 8),
                    old.Limit, old.Motion.Vy, count);
                var (end, moves) = entry.Advance(start, out int clocks);
                Assert.Equal(moves, after.TryGetValue(page, out var now) && ReferenceEquals(old.Owner, now.Owner));
                if (moves)
                {
                    Assert.Equal(end.Limit, now.Limit);
                    fragments[page] = (end.Active, end.Age);
                }
                else
                {
                    fragments.Remove(page);
                    ++FragmentRetirements;
                }
                count = end.Count;
                calls.Add(new(entry, start, end, moves));
                FragmentClocks += clocks;
            }

            if (calls.Count == 0)
            {
                Assert.Null(sweep.Fragments);
                return sweep;
            }
            Assert.NotNull(sweep.Fragments);
            Assert.Equal(sweep.Fragments.Calls, calls);
            FragmentTicks += calls.Count;
            return sweep with { Fragments = sweep.Fragments with { Calls = calls.ToArray() } };
        }
    }
}
