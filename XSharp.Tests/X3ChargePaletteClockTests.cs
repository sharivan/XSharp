using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ChargePaletteClockTests
{
    private static readonly X3ChargePaletteClock Active = new(2, 1, 2, 6, false, 0, 0, 0, 0, 32, 1);

    [Theory]
    [InlineData(0, 1, 162, 1)]
    [InlineData(2, 2, 222, 1)]
    [InlineData(2, 0, 222, 255)]
    public void CountdownAndInactivePaletteDoNotLoadPrograms(byte level, byte timer, int clocks, byte after)
    {
        var state = Active with { Level = level, Timer = timer };
        Assert.Equal(new X3ChargePaletteVisit(clocks, after, 2, null, false), state.Advance());
    }

    [Theory]
    [InlineData(0, 0, false, 6156)]
    [InlineData(0, 0xE0, false, 6156)]
    [InlineData(0, 0xF0, false, 11200)]
    [InlineData(2, 0xF0, false, 6102)]
    [InlineData(14, 0, false, 6102)]
    [InlineData(18, 0, false, 6182)]
    [InlineData(18, 0xFF, false, 11226)]
    [InlineData(0, 0xFF, true, 5896)]
    public void AllFourPairsAlternateBetweenBiasedAndOrdinaryCopies(byte weapon, byte chips, bool zero, int restore)
    {
        for (byte start = 0; start < 16; start += 4)
        {
            var state = Active with { Next = start, Weapon = weapon, Chips = chips, Zero = zero };
            byte companion = (byte)(start + 2);
            Assert.Equal(new X3ChargePaletteVisit(5724, 2, companion, start, false), state.Advance());
            Assert.Equal(new X3ChargePaletteVisit(restore, 2, start, companion, false),
                (state with { Next = companion }).Advance());
        }
    }

    [Theory]
    [InlineData(1, 1, 1, 32, 0, 268, false)]
    [InlineData(0, 0, 0, 32, 0, 344, false)]
    [InlineData(0, 1, 0, 128, 0, 408, false)]
    [InlineData(0, 0, 1, 32, 1, 472, false)]
    [InlineData(0, 1, 0, 1, 15, 472, false)]
    [InlineData(0, 0, 1, 32, 16, 1010, true)]
    [InlineData(0, 1, 0, 1, 0, 1010, true)]
    public void NotificationUsesOnlyEligibleStoredAttacks(byte first, byte second, byte saber, byte health,
        byte logic, int clocks, bool notify)
    {
        var state = Active with
        {
            Level = 1, Timer = 2, First = first, Second = second, Saber = saber, Health = health, Logic = logic
        };
        Assert.Equal(new X3ChargePaletteVisit(clocks, 1, 2, null, notify), state.Advance());
    }

    [Fact]
    public void UnsupportedProgramsAreRejectedOnlyWhenRead()
    {
        var invalid = Active with { Weapon = 3 };
        Assert.Throws<NotSupportedException>(() => invalid.Advance());
        Assert.Throws<NotSupportedException>(() => (Active with { Next = 5 }).Advance());
        Assert.Throws<NotSupportedException>(() => (Active with { Next = 16 }).Advance());
        Assert.Equal(222, (invalid with { Timer = 2 }).Advance().CpuMasterCycles);
        Assert.Equal(5724, (invalid with { Next = 0 }).Advance().CpuMasterCycles);
    }
}
