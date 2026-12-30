using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3TerrainLookupClockTests
{
    [Theory]
    [InlineData(false, false, 2180)]
    [InlineData(false, true, 2196)]
    [InlineData(true, false, 2268)]
    [InlineData(true, true, 2284)]
    public void BothEntriesExtendEachNegativeAxisIndependently(bool direct, bool wide, int forward)
    {
        sbyte[] edges = [-128, -1, 0, 127];
        foreach (sbyte x in edges)
        foreach (sbyte y in edges)
        {
            int extra = (x, y) switch
            {
                (< 0, < 0) => 64,
                (< 0, _) or (_, < 0) => 32,
                _ => 0
            };
            var probe = new X3TerrainLookupClock(direct, wide, x, y);
            Assert.Equal(forward + extra, probe.CpuMasterCycles);
        }
    }
}
