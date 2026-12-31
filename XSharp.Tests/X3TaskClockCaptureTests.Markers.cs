using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record MarkerState(byte[] Slot, byte Link, byte Palette, ushort Flags);
    private sealed record MarkerCall(ushort Page, byte Stage, ushort X, ushort Y,
        MarkerState Before, MarkerState After, int Window);
    private sealed record MarkerInput(MarkerCall[] Calls, int Skipped, int Other);

    private static int MarkerWork(SweepInput pass, int before, byte[] image, CameraInput? camera, int nested)
    {
        if (pass.Markers is not { } input) return nested;
        Assert.NotNull(camera);
        Assert.NotEmpty(pass.Visits);
        Assert.NotNull(pass.Visibility);
        Assert.NotNull(pass.Wrappers);
        Assert.NotEmpty(input.Calls);
        Assert.InRange(input.Other, 0, before);
        Assert.True(input.Skipped >= 0);
        var wrappers = pass.Wrappers.Calls.Where(w => w.Entry is 0x39BF8D or 0x03C473).ToArray();
        Assert.Equal(wrappers.Length, input.Calls.Length + input.Skipped);
        Assert.Equal(input.Other, nested);
        int clocks = nested, previous = -1;
        foreach (var call in input.Calls)
        {
            Assert.True(call.Window > previous);
            previous = call.Window;
            var window = pass.Visibility.Checks[call.Window];
            Assert.Equal((X3WindowKind.Lifetime, call.Page), (window.Entry.Kind, window.Entry.Page));
            Assert.Equal((camera.NextX, camera.Y), (call.X, call.Y));
            var entry = call.Before;
            byte[] slot = (byte[])entry.Slot.Clone();
            ushort Word(int i) => BinaryPrimitives.ReadUInt16LittleEndian(slot.AsSpan(i));
            Assert.Equal((Word(5), Word(8)), (window.Entry.X, window.Entry.Y));
            Assert.Contains(wrappers, w => w.Pool == 6 && w.Family == slot[10] &&
                w.Entry == (slot[10] == 4 ? 0x03C473 : 0x39BF8D));
            var handler = new X3MarkerClock(call.Page, call.X, call.Y, call.Stage);
            var result = handler.Advance(slot, window.Inside, entry.Link, entry.Palette, entry.Flags,
                image.AsSpan(6 * 0x8000, 0x8000));
            Assert.Equal(call.After.Slot, slot);
            Assert.Equal((call.After.Link, call.After.Palette, call.After.Flags),
                (result.Link, result.Palette, result.UploadFlags));
            clocks += result.CpuMasterCycles;
        }
        Assert.Equal(before, clocks);
        return clocks;
    }
}
