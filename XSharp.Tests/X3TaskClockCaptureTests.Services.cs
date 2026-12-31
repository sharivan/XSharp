using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record ScrollAnchor(ushort Owner, ushort CameraX = 0, ushort CameraY = 0,
        ushort X = 0, ushort Y = 0, ushort ReferenceX = 0, ushort ReferenceY = 0,
        ushort After = 0, ushort ScrollX = 0, ushort ScrollY = 0);

    private sealed record ServiceInput(int Other, byte? Vehicle = null, ScrollAnchor? Anchor = null);

    private static int SweepServiceWork(ServiceInput? input, int other, int clocks)
    {
        if (input == null) return clocks;
        Assert.True(input.Vehicle.HasValue || input.Anchor != null);
        Assert.InRange(input.Other, 0, other);
        Assert.Equal(input.Other, clocks);
        if (input.Vehicle is byte state)
            clocks += X3SweepServiceClock.EmptyVehicle(state);
        if (input.Anchor is { } anchor)
        {
            // $DD27 runs between the camera passes. Use the reference
            // seen at this call, which can be gone by the end of the task.
            Span<byte> ram = stackalloc byte[8192];
            ram.Clear();
            int page = anchor.Owner;
            if (page != 0)
            {
                Assert.InRange(page, 1, ram.Length - 22);
                BinaryPrimitives.WriteUInt16LittleEndian(ram[0x1F42..], anchor.Owner);
                BinaryPrimitives.WriteUInt16LittleEndian(ram[0x1E5D..], anchor.CameraX);
                BinaryPrimitives.WriteUInt16LittleEndian(ram[0x1E60..], anchor.CameraY);
                BinaryPrimitives.WriteUInt16LittleEndian(ram[(page + 5)..], anchor.X);
                BinaryPrimitives.WriteUInt16LittleEndian(ram[(page + 8)..], anchor.Y);
                BinaryPrimitives.WriteUInt16LittleEndian(ram[(page + 18)..], anchor.ReferenceX);
                BinaryPrimitives.WriteUInt16LittleEndian(ram[(page + 20)..], anchor.ReferenceY);
            }
            clocks += X3SweepServiceClock.ApplyScrollAnchor(ram);
            Assert.Equal(anchor.After, BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1F42..]));
            Assert.Equal(anchor.ScrollX, BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E9D..]));
            Assert.Equal(anchor.ScrollY, BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1EA0..]));
        }
        Assert.Equal(other, clocks);
        return clocks;
    }

    [Fact]
    public void SweepServicesKeepMissingCallsDistinctFromTheirEmptyBranches()
    {
        Assert.Equal(703, SweepServiceWork(null, 703, 703));
        Assert.Equal(703, SweepServiceWork(new(607, Vehicle: 0), 703, 607));
        Assert.Equal(703, SweepServiceWork(new(555, Anchor: new(0)), 703, 555));
        Assert.Equal(703, SweepServiceWork(new(459, 0, new(0)), 703, 459));
        ScrollAnchor anchor = new(0x1098, 1394, 1024, 1442, 1000, 3, 0xFFFF, 0, 0xFFD3, 23);
        Assert.Equal(703, SweepServiceWork(new(39, 0, anchor), 703, 39));
        Assert.Throws<NotSupportedException>(() => SweepServiceWork(new(607, Vehicle: 1), 703, 607));
    }
}
