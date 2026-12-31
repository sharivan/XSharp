using XSharp.Engine.Parity;
using Xunit;
using static XSharp.Tests.X3EventClockTests;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        public int MarkerVisits { get; private set; }
        public int MarkerClocks { get; private set; }

        // The type-two sweep follows the player, the palette programs
        // and the ordinary camera clamp. New placements wait one sweep.
        public SweepInput ProjectMarkers(SweepInput sweep, byte[] ram, byte palette, ushort flags)
        {
            var calls = new List<MarkerCall>();
            var windows = sweep.Visibility?.Checks ?? [];
            for (int index = 0; index < windows.Length; index++)
            {
                var (entry, inside) = windows[index];
                ushort page = entry.Page;
                if (page is < 0x1D18 or >= 0x1E18) continue;
                Assert.Equal(X3WindowKind.Lifetime, entry.Kind);
                var start = ActorRecord(page, 16);
                if (start[0] == 0)
                {
                    // Reuse the marker's old fractions and only replace
                    // the fields written by $02:D832.
                    int i = Array.FindIndex(Catfish, e => e.Family == 2 && e.X == entry.X && e.Y == entry.Y);
                    Assert.True(i >= 0);
                    start[0] = 1;
                    ActorWord(start, 5, entry.X);
                    ActorWord(start, 8, entry.Y);
                    start[10] = Catfish[i].Selector;
                    start[11] = Catfish[i].Parameter;
                    ActorWord(start, 12, 0xFA02 + 5 * i);
                }
                var before = new MarkerState(start, (byte)(ActorWord(start, 12) == 0 ? 0 : 1), palette, flags);
                var end = (byte[])start.Clone();
                var marker = new X3MarkerClock(page, ActorWord(ram, 0x9DD), ActorWord(ram, 0x9E0), ram[0x1FAE]);
                var step = marker.Advance(end, inside, before.Link, palette, flags, image.AsSpan(6 * 0x8000, 0x8000));
                MarkerClocks += step.CpuMasterCycles;
                palette = step.Palette;
                flags = step.UploadFlags;
                RememberActor(page, end);
                var after = new MarkerState(end, step.Link, palette, flags);
                var call = new MarkerCall(page, marker.Stage, marker.PlayerX, marker.PlayerY, before, after, index);
                var expected = sweep.Markers!.Calls[calls.Count];
                Assert.Equal(expected.Before.Slot, start);
                Assert.Equal(expected.After.Slot, end);
                Assert.Equal(expected with { Before = expected.Before with { Slot = start },
                    After = expected.After with { Slot = end } }, call);
                calls.Add(call);
            }
            Assert.Equal((ram[0x1F1A], ActorWord(ram, 0xA1)), (palette, flags));
            Assert.Equal(sweep.Markers?.Calls.Length ?? 0, calls.Count);
            MarkerVisits += calls.Count;
            return sweep with { Markers = calls.Count == 0 ? null : new(calls.ToArray(), 0, sweep.Markers!.Other) };
        }
    }
}
