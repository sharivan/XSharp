using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2EntryFieldWindowTests
{
    [Theory]
    [InlineData(735, 792, 2050)]
    [InlineData(1920, 792, 2136)]
    [InlineData(736, 791, 2238)]
    [InlineData(1919, 960, 2300)]
    public void TheFirstVisitScansThePoolAndTheNextUsesThePlayerMargins(int x, int y, int cost)
    {
        var field = new X2EntryMagneticField(new(3, 0, 896, 928, 0xFA3E), new Box(928, 792, 800, 168));
        var queue = new X2GraphicsTransferQueue();
        ulong occupied = 0b1011001;
        Assert.Equal(8376 + 3 * 128, field.Visit(ref occupied, (ushort)x, (ushort)y, queue));
        Assert.Equal(2, field.Owner.Routine);
        Assert.Equal(10, field.Owner.Remaining);
        Assert.Equal(1, field.Owner.EmissionDelay);
        Assert.False(queue.PalettePending);
        Assert.Equal(cost, field.Visit(ref occupied, (ushort)x, (ushort)y, queue));
        Assert.True(field.Owner.Retired);
        Assert.Equal(0b1010001UL, occupied);
        Assert.True(queue.PalettePending);
    }

    [Fact]
    public void TheSteadyEntranceMustHandOffToGravityWhenInsideBothMargins()
    {
        var field = new X2EntryMagneticField(new(3, 0, 896, 928, 0xFA3E), new Box(928, 792, 800, 168));
        var queue = new X2GraphicsTransferQueue();
        ulong occupied = 8;
        Assert.Equal(8376, field.Visit(ref occupied, 736, 792, queue));
        Assert.Throws<NotSupportedException>(() => field.Visit(ref occupied, 736, 792, queue));
        Assert.False(field.Owner.Retired);
        Assert.Equal(8UL, occupied);
        Assert.False(queue.PalettePending);
    }
}
