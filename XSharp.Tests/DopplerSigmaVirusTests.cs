using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class DopplerSigmaVirusTests
{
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
