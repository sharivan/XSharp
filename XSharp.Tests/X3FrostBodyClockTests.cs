using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3FrostBodyClockTests
{
    private static X3FrostBodyClock Flight(bool right, short speed) =>
        new(0x10D8, 2, 2, 0, 0, 0, 0, speed, right ? (byte)240 : (byte)16, right, right ? (short)1024 : (short)-1024);

    private static void Check(X3FrostBodyClock body, int ordinary, int aligned,
        byte flags = 0, byte ground = 0, bool outside = false)
    {
        Assert.Equal(ordinary, body.CpuMasterCycles(ground, flags, outside));
        Assert.Equal(aligned, (body with { Page = 0x1100 }).CpuMasterCycles(ground, flags, outside));
    }

    [Fact]
    public void ReleaseHasFiveDirectPagePenaltiesInTheWeaponPool()
    {
        Assert.Equal(364, X3FrostBodyClock.Release(0x1100));
        for (ushort page = 0x10D8; page < 0x1318; page += 64)
            Assert.Equal(394, X3FrostBodyClock.Release(page));
    }

    [Theory]
    [InlineData(true, 960, 1046, 974)]
    [InlineData(true, 1008, 1046, 974)]
    [InlineData(true, 1024, 1078, 1000)]
    [InlineData(false, -960, 1056, 984)]
    [InlineData(false, -1024, 1078, 1000)]
    [InlineData(false, -1008, 1078, 1000)]
    public void FlightComparesTheAcceleratedSpeed(bool right, short speed, int ordinary, int aligned)
    {
        var body = Flight(right, speed);
        Check(body, ordinary, aligned);
        Check(body, ordinary + 40, aligned + 34, outside: true);
    }

    [Theory]
    [InlineData(-1503, 854, 794)]
    [InlineData(-1504, 886, 820)]
    [InlineData(-1530, 886, 820)]
    public void FallingClampsBeforeTheTerrainCallback(short speed, int ordinary, int aligned)
    {
        var body = new X3FrostBodyClock(0x10D8, 2, 4, 0, 0, 0, 0, speed, 32, false, -1536);
        Check(body, ordinary, aligned);
        Check(body, ordinary + 82, aligned + 70, ground: 4);
        Check(body with { Disabled = 1 }, ordinary + 38, aligned + 32);
        Check(body with { Disabled = 8 }, ordinary + 160, aligned + 136, ground: 4, outside: true);
    }

    [Theory]
    [InlineData(6, 0, 0, 914, 854)]
    [InlineData(6, 1, 1, 960, 894)]
    [InlineData(6, 1, 0, 1574, 1508)]
    [InlineData(6, 2, 0, 1052, 986)]
    [InlineData(6, 128, 0, 2340, 2184)]
    [InlineData(8, 0, 1, 908, 848)]
    [InlineData(8, 1, 1, 954, 888)]
    [InlineData(8, 3, 0, 1046, 980)]
    [InlineData(8, 128, 0, 1330, 1240)]
    [InlineData(8, 129, 1, 1990, 1894)]
    public void GrowthUsesTheAnimationFlagsBeforeRebinding(byte phase, byte flags, byte previous, int ordinary, int aligned)
    {
        var body = Flight(true, 0) with { Phase = phase, PreviousFlags = previous };
        Check(body, ordinary, aligned, flags, 4);
        Check(body with { Disabled = 8 }, ordinary + 78, aligned + 66, flags, 4, true);
    }

    [Fact]
    public void ExpirationSkipsTheVisibilityCallAndSecondImpactSkipsMotion()
    {
        var body = Flight(true, 0) with { Timer = 1 };
        Check(body with { Phase = 10 }, 734, 674, ground: 4);
        Check(body with { Phase = 12, Timer = 2 }, 846, 786);
        Check(body with { Phase = 12 }, 406, 370, outside: true);
        Check(body with { Routine = 4, Fragments = 2 }, 438, 396);
        Check(body with { Routine = 6, Fragments = 2 }, 438, 396);
    }

    [Fact]
    public void MissingFloorAndFirstImpactRetainTheirOtherServices()
    {
        var body = Flight(true, 0);
        void Unprojected(X3FrostBodyClock input, byte contact = 0, byte flags = 0) =>
            Assert.Throws<NotSupportedException>(() => input.CpuMasterCycles(contact, flags, false));
        Unprojected(body with { Routine = 6 });
        Unprojected(body with { Phase = 0 });
        Unprojected(body, 1);
        Unprojected(body with { Phase = 6 });
        Unprojected(body with { Phase = 8 }, 4, 7);
        Unprojected(body with { Phase = 10 }, 4);
    }
}
