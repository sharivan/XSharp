using System.Globalization;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3MeterClockTests
{
    private static int[][] Read(string name) =>
        File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", $"x3-meter-{name}.csv"))
            .Skip(1).Select(line => line.Split(',').Select(n => int.Parse(n, CultureInfo.InvariantCulture)).ToArray()).ToArray();

    internal static byte[] Setup(int[] row)
    {
        var m = new byte[8192];
        m[0x30] = 3;
        m[0x36] = 0x3F;
        m[0x37] = 1;
        m[0xC3] = 0xB1;
        m[0x9CB] = m[0x9CE] = m[0x9CF] = 0xFF;
        m[0x9E6] = 1;
        m[0xE4] = 3;
        m[0xE6] = 1;
        // Only the two JSR returns are live at $DD59.
        Convert.FromHexString("CCCCCCCC5C9C8B99").CopyTo(m, 0x136);
        m[0x9FF] = (byte)row[0];
        m[0x1FD2] = (byte)row[1];
        m[0xCEF] = (byte)row[2];
        m[0xA0B] = (byte)row[3];
        m[0x1FBA + row[3]] = (byte)row[4];
        m[0x1F22] = (byte)row[5];
        m[0x1F23] = (byte)row[6];
        return m;
    }

    private static X3MeterTaskResume Run(SnesNtscCpuClock clock, byte[] memory) =>
        X3TaskReturnClock.ResumeFromMeters(clock, memory, [], new(0x4180), new(0x4080));

    [Fact]
    public void OriginalSetupAndRefreshCallsLeadToTheSameFixedPlayer()
    {
        var states = Read("states");
        Assert.Equal(72, states.Length);
        foreach (int[] row in states)
        {
            var memory = Setup(row);
            var copy = (byte[])memory.Clone();
            var result = Run(new SnesNtscCpuClock(180 * 1364, 0, 180), memory);
            var meters = result.Meters;
            Assert.Equal(row[7..], new int[] { meters.CpuMasterCycles, meters.Health, meters.VehicleHealth,
                meters.Energy, meters.HealthMode, meters.WeaponMode, meters.ReservedSprites & 255,
                meters.ReservedSprites >> 8, meters.ReservedBytes });
            Assert.Equal(row[7] + 2550 + 1756, result.Sprites.CpuToFinalPoll);
            Assert.Null(result.Sprites.Task.DiscardedPost);
            Assert.Equal(new X3SpriteCall(0x8DDF, 0x8FEB, 0x9D8, 0), Assert.Single(result.Sprites.Records));
            Assert.Equal(copy, memory);
        }
    }

    [Theory]
    [InlineData(16, 0, 0, 0, 4, 4, 9720)]
    [InlineData(0, 0, 4, 0, 4, 4, 9720)]
    [InlineData(0, 0, 0, 0, 0, 6, 8708)]
    [InlineData(0, 0, 6, 0, 6, 6, 8598)]
    [InlineData(0, 16, 4, 88, 0, 0, 14012)]
    [InlineData(16, 14, 4, 92, 0, 0, 14448)]
    [InlineData(14, 14, 2, 92, 2, 2, 8722)]
    public void SwitchingBackClearsEightRecordsEvenOnLaterVisits(byte old, byte selected, byte mode,
        byte ammo, byte dispatch, byte next, int cycles)
    {
        var request = X3MeterWork.SelectWeapon(old, selected, mode);
        Assert.Equal((dispatch, next), request);
        var memory = Setup([20, 20, 0, selected, ammo, 0, request.Dispatch]);
        var result = Run(new SnesNtscCpuClock(180 * 1364, 0, 180), memory).Meters;
        Assert.Equal((cycles, request.AfterDraw), (result.CpuMasterCycles, result.WeaponMode));
    }

    [Fact]
    public void EveryMeterBranchReturnsToTheOriginalPcAndStackWhenInterrupted()
    {
        var states = Read("states");
        var polls = Read("polls");
        Assert.Equal(385, polls.Length);
        foreach (int[] row in polls)
        {
            var clock = new SnesNtscCpuClock(210 * 1364, 0, 210);
            // Line 225 H6 at the instruction's last cycle. Remove 40
            // refresh clocks from each of the 15 intervening lines.
            clock.AdvanceCpuWork(15 * (1364 - 40) + 6 - row[1]);
            var result = Run(clock, Setup(states[row[0]]));
            var hit = result.Sprites.Task.Acknowledgement.Interrupt!.Value;
            bool implied = row[6] != 0;
            Assert.Equal((row[3], row[4], implied), (hit.ResumePc, hit.StackPointer, hit.ReplacedIdle));
            Assert.Equal(225 * 1364 + 6 + (implied ? 8 : row[5]), hit.AcceptedAt);
            Assert.NotNull(hit.BlockedHandler);
            Assert.Null(result.Sprites.InterruptedRecord);
            Assert.Equal(states[row[0]][7], result.Meters.CpuMasterCycles);
        }
    }

    [Fact]
    public void RefreshBitsAloneCanPostponeTheNextPad()
    {
        var memory = Setup([21, 22, 8, 14, 0x57, 2, 2]);
        var before = Run(new SnesNtscCpuClock(218 * 1364, 0, 218), memory);
        memory[0x9FF] |= 128;
        memory[0x1FC8] |= 128;
        var refresh = Run(new SnesNtscCpuClock(218 * 1364, 0, 218), memory);
        Assert.Equal(1250, before.Meters.CpuMasterCycles);
        Assert.Equal(5138, refresh.Meters.CpuMasterCycles);
        Assert.Null(before.Sprites.Task.DiscardedPost);
        Assert.NotNull(refresh.Sprites.Task.DiscardedPost);
        Assert.Equal((21, 0x57), ((int)refresh.Meters.Health, (int)refresh.Meters.Energy));
        Assert.Equal(before.Sprites.Task.TaskCounter, refresh.Sprites.Task.TaskCounter);
        Assert.Equal(0x4080, refresh.Sprites.Task.NormalHandler.First.Previous);
        Assert.Equal(0x0100, refresh.Sprites.Task.NormalHandler.First.Pressed);
    }

    [Theory]
    [InlineData(0x1F1F, 1)]
    [InlineData(0x1F20, 10)]
    [InlineData(0x1F22, 1)]
    [InlineData(0x1F22, 14)]
    [InlineData(0x1F23, 8)]
    [InlineData(0x9FF, 128)]
    [InlineData(0x1FD2, 0)]
    [InlineData(0xA0B, 3)]
    [InlineData(0xA0B, 20)]
    [InlineData(0x13A, 0)]
    [InlineData(0xE9, 33)]
    public void UnsupportedSetupLeavesTheCallerUntouched(int address, byte value)
    {
        var memory = Setup([21, 22, 8, 14, 0x57, 2, 2]);
        memory[address] = value;
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() => Run(clock, memory));
        Assert.Equal(0, clock.MasterCycles);
    }
}
