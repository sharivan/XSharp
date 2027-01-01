using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, 0, 0, 7, 7)]
    [InlineData(false, 1, 0, 7, 7)]
    [InlineData(false, 2, 0, 7, 6)]
    [InlineData(false, 7, 0, 7, 6)]
    [InlineData(false, 8, 0, 7, 7)]
    [InlineData(false, 3, 0x10, 7, 7)]
    [InlineData(false, 3, 0x20, 7, 7)]
    [InlineData(false, 3, 0x40, 7, 6)]
    [InlineData(false, 3, 0, 0, 0)]
    [InlineData(true, 0, 0x30, 1, 0)]
    [InlineData(true, 0, 0x30, 0, 255)]
    [InlineData(true, 7, 0, 0, 255)]
    public void X3LiftRouteChecksProgressBeforeConsumingTheUpperStopDelay(
        bool returning, int acquired, byte story, byte delay, int expected)
    {
        var lift = PrepareLiftImport(true);
        var ram = LiftRam();
        var deck = ram.AsSpan(0xD58, 64);
        deck[2] = 4;
        deck[0x35] = (byte)(returning ? 0 : 1);
        deck[0x36] = delay;
        ram[0xA04] = 0;
        ram[0x1FD8] = story;
        for (int i = 0; i < 8; ++i)
            ram[0x1FBC + i * 2] = (byte)(i < acquired ? 0x40 : 0x80);
        lift.ImportProgress(ram);
        engine.RestoreX3Terrain(ram);
        Assert.Equal(returning, lift.Returning);
        Assert.Equal(delay, lift.Delay);
        lift.PreThink();
        lift.DoFrame();
        Assert.Equal(expected, lift.Delay);
        Assert.False(lift.InTransit);
    }
}
