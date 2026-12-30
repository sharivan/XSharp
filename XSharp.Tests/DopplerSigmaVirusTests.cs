using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class DopplerSigmaVirusTests
{
    private static DopplerVirusControl Pursuit()
    {
        var virus = new DopplerVirusControl();
        for (int i = 0; i <= 377; i++) virus.Advance(virus.Ready, (1792, 2560), default, i);
        virus.Advance(false, (1792, 2048), default, 0);
        virus.Advance(false, (1792, 2047), default, 1);
        Assert.Equal(2, virus.Phase);
        return virus;
    }

    [Fact]
    public void ThePursuitReadsThePriorCenterBeforeUpdatingTheWorldCoordinates()
    {
        foreach (var (dx, dy, expected) in new[]
        {
            (-30, -37, true), (30, 39, true), (-31, 0, false), (31, 0, false),
            (0, -38, false), (0, 40, false)
        })
        {
            var virus = Pursuit();
            Vector previous = virus.Center;
            Vector player = previous + (dx, dy);
            Assert.Equal(expected, virus.Advance(false, (1856, 1940), player, 16, Consts.HITBOX + player));
            Assert.Equal(expected ? 4 : 2, virus.Phase);
            Assert.Equal(new Vector(1856 + virus.X, 1940 + virus.Y), virus.Center);
            Assert.Equal(111, virus.Scale);
            if (expected) Assert.Equal((128, 72), (virus.X, virus.Y));
        }
    }

    [Fact]
    public void ProtectionLeavesTheScaleClockActiveWithoutTestingContactOrMoving()
    {
        var virus = Pursuit();
        var target = virus.Center;
        Assert.False(virus.Advance(false, (1792, 2046), target, 16, Consts.HITBOX + target, true));
        Assert.Equal((2, 128, 72, 111), (virus.Phase, virus.X, virus.Y, virus.Scale));
        Assert.True(virus.Advance(false, (1792, 2045), target, 17, Consts.HITBOX + target));
        Assert.Equal((4, 128, 72, 111), (virus.Phase, virus.X, virus.Y, virus.Scale));
        for (int i = 0; i < 20; i++)
            Assert.False(virus.Advance(false, (1792, 2045), target, 18 + i, Consts.HITBOX + target));
        Assert.Equal((4, 32), (virus.Phase, virus.Y));
        Assert.False(virus.Advance(false, (1792, 2045), target, 38, Consts.HITBOX + target));
        Assert.Equal((2, 30), (virus.Phase, virus.Y));
    }

    [Fact]
    public void EveryPursuitRowMatchesTheOriginalWithScriptedCameraAndPlayerInputs()
    {
        var virus = new DopplerVirusControl();
        for (int i = 0; i <= 377; i++) virus.Advance(virus.Ready, (1792, 2560), default, i);
        using var data = new MemoryStream();
        for (int i = 0; i <= 512; i++)
        {
            Vector player = (1920, 2100 - i);
            bool contact = virus.Advance(false, (1792, 2048 - i), player, i, Consts.HITBOX + player, i is >= 2 and < 8);
            foreach (int field in new[]
            {
                virus.Action, virus.Phase, virus.X, virus.Y, virus.Scale, virus.Active ? 1 : 0, contact ? 1 : 0
            }) data.WriteByte(checked((byte)field));
        }
        // tools/parity/test_x3_sigma_pursuit.py, $05:A0DC with no player update between calls.
        Assert.Equal("A8CEEAE72E5FD5F0F594FDE71B3AA088EA56DAF860B54C810A292E46DC9EAC44",
            Convert.ToHexString(SHA256.HashData(data.ToArray())));
    }

    [Fact]
    public void HorizontalComparisonWrapsAtZeroAndTheVerticalHighBitStopsTracking()
    {
        var virus = Pursuit();
        for (int i = 2; i <= 57; i++) virus.Advance(false, (1792, 2000), (1792, 1968), i);
        Assert.Equal((72, 128), (virus.X, virus.Y));
        virus.Advance(false, (1792, 2000), (1792, 1968), 58);
        Assert.Equal((71, 128), (virus.X, virus.Y));
        for (int i = 59; i <= 129; i++) virus.Advance(false, (1792, 2000), (1792, 1968), i);
        Assert.Equal((0, 128), (virus.X, virus.Y));
        virus.Advance(false, (1792, 2000), (1792, 1968), 130);
        Assert.Equal((255, 128), (virus.X, virus.Y));
    }

    [Fact]
    public void MovingUpToTheRetreatTargetReturnsBeforeTheFastScaleTick()
    {
        var virus = Pursuit();
        virus.Advance(false, (1792, 1663), (1792, 1792), 3);
        Assert.Equal((6, 71, 112), (virus.Phase, virus.Y, virus.Scale));
        for (int i = 0; i < 39; i++)
        {
            virus.Advance(false, (1792, 1662), default, 4 * i);
            Assert.Equal((70 - i, 112), (virus.Y, virus.Scale));
        }
        virus.Advance(false, (1792, 1662), default, 159);
        Assert.Equal(112, virus.Scale);
        virus.Advance(false, (1792, 1662), default, 160);
        Assert.Equal((32, 111), (virus.Y, virus.Scale));
    }

    [Fact]
    public void TheWorkerMatchesTheOriginalUntilTheDynamicEventIsPublished()
    {
        var virus = new DopplerVirusControl();
        using var bytes = new MemoryStream();
        for (int i = 0; i <= 377; i++)
        {
            Assert.Equal(i == 377, virus.Ready);
            virus.Advance(virus.Ready, (1792, 2560), (1856, 2735), i);
            Assert.Equal(i switch { 1 => 0xA2, 127 => 0xA4, _ => 0 }, virus.Transfer);
            foreach (int field in new[]
            {
                virus.Action, virus.Step, virus.Phase, virus.Timer, virus.Active ? 1 : 0,
                0, virus.Angle, 0, virus.Scale, virus.X, virus.Y, virus.Worker, 0
            }) bytes.WriteByte(checked((byte)field));
        }
        // $05:9F77. +01..03, +3A, +3C..3F, $0880, $0884, $0886, $1F69, $F2.
        Assert.Equal("A539A5B9AE73C49BC7D5EFFA0DAD60D4DFE929E0A040E78D14BCF2809A05B870",
            Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
        Assert.False(virus.Ready);
        Assert.Equal(2, virus.Step);
    }

    [Fact]
    public void AFullEventPoolRetriesWithoutRestartingTheRotationOrTheDelay()
    {
        var virus = new DopplerVirusControl();
        for (int i = 0; i < 400; i++) virus.Advance(false, (1792, 2560), (1856, 2735), i);
        Assert.True(virus.Ready);
        Assert.Equal((112, 0, 0), (virus.Scale, virus.Angle, virus.Timer));
        virus.Advance(true, (1792, 2560), (1856, 2735), 400);
        Assert.False(virus.Ready);
        Assert.Equal(2, virus.Step);
        virus.Advance(false, (1792, 0x800), default, 401);
        Assert.Equal(0, virus.Phase);
        virus.Advance(false, (1792, 0x7FF), default, 402);
        Assert.Equal(2, virus.Phase);
        virus.Advance(false, (1792, 0x680), default, 403);
        Assert.Equal(2, virus.Phase);
        virus.Advance(false, (1792, 0x67F), default, 404);
        Assert.Equal(6, virus.Phase);
        virus.Advance(false, (1792, 0x601), default, 405);
        Assert.True(virus.Active);
        virus.Advance(false, (1792, 0x600), default, 406);
        Assert.False(virus.Active);
        Assert.Equal(4, virus.Action);
    }

    [Fact]
    public void TheSecondaryScrollSkipsTheExpiryThenBothBoundsMoveBeforeTheExitIsTested()
    {
        var scroll = new DopplerAscentControl();
        Assert.False(scroll.Advance(1792, 2304, 2560, 2560));
        Assert.Equal(248, scroll.Timer);
        Assert.Equal(Vector.NULL_VECTOR, scroll.Background);
        for (int i = 1; i <= 247; i++)
        {
            Assert.False(scroll.Advance(1792, 2304, 2560, 2560));
            Assert.Equal(new Vector(1792, i), scroll.Background);
        }
        Assert.False(scroll.Advance(1793, 2304, 2560, 2560));
        Assert.Equal(new Vector(1792, 247), scroll.Background);
        Assert.Equal(2, scroll.Step);
        for (int i = 2560; i > 1536; i--)
        {
            Assert.True(scroll.Advance(1794, 2304, i, i));
            Assert.Equal((i - 1, i - 1), (scroll.Top, scroll.Bottom));
            Assert.Equal(new Vector(1794, 247), scroll.Background);
            Assert.Equal(i == 1537 ? 4 : 2, scroll.Step);
        }
        Assert.False(scroll.Advance(1795, 2303, 1536, 1536));
        Assert.Equal(2, scroll.Action);
        Assert.False(scroll.Advance(1795, 2304, 1536, 1536));
        Assert.Equal(4, scroll.Action);
    }
}
