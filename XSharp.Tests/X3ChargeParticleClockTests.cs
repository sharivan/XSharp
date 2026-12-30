using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ChargeParticleClockTests
{
    [Theory]
    [InlineData(128, 0, 42, 4, false, true, false, 42, 480, 450)]
    [InlineData(1, 0x12, 42, 4, false, true, false, 42, 544, 514)]
    [InlineData(1, 0, 42, 2, false, true, false, 41, 730, 688)]
    [InlineData(1, 0, 42, 12, false, true, false, 41, 704, 662)]
    [InlineData(1, 14, 140, 2, false, true, false, 140, 856, 802)]
    [InlineData(1, 0, 0, 4, false, false, false, 255, 1100, 1040)]
    [InlineData(1, 0, 81, 4, false, false, false, 80, 1064, 992)]
    [InlineData(1, 14, 80, 4, false, true, false, 80, 1128, 1050)]
    [InlineData(1, 14, 139, 4, false, true, false, 139, 1280, 1208)]
    [InlineData(1, 14, 140, 4, false, true, false, 140, 1396, 1306)]
    [InlineData(1, 14, 141, 4, false, false, false, 140, 1226, 1154)]
    [InlineData(1, 0, 141, 4, false, true, false, 140, 1270, 1192)]
    [InlineData(1, 0, 142, 4, false, true, false, 141, 1216, 1150)]
    [InlineData(1, 0, 201, 10, false, true, false, 200, 1264, 1198)]
    [InlineData(1, 0, 201, 10, false, true, true, 200, 1310, 1238)]
    [InlineData(1, 0, 201, 10, true, false, true, 200, 1252, 1180)]
    public void TheEntryReadsTheLocalSelectionBeforeChangingFamily(byte health, byte weapon, byte counter,
        byte phase, bool zero, bool arms, bool saber, byte expected, int unaligned, int aligned)
    {
        foreach (bool first in new[] { false, true })
        {
            var entry = new X3ChargeParticleClock(0x0B48, first, health, weapon, counter, phase, zero, arms, saber);
            var selection = entry.Advance(0, out int work);
            Assert.Equal(expected, selection.Value);
            Assert.Equal(unaligned + (first ? 1538 : 0), work);
            Assert.Equal(selection, (entry with { Page = 0x0C00 }).Advance(0, out int other));
            Assert.Equal(aligned + (first ? 1424 : 0), other);

            var particle = X3ChargeParticleState.Start(0).Advance(health, weapon, counter, phase, zero || arms, saber);
            Assert.Equal(selection.Alive, particle.Active);
            if (particle.Active) Assert.Equal(expected, particle.Sample);
        }
    }
}
