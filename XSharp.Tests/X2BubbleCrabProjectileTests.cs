using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Tools.Enemies;
using Xunit;
using Shot = XSharp.Bosses.X2.BubbleCrabProjectile;
using Kind = XSharp.Bosses.X2.BubbleCrabProjectile.Kind;

namespace XSharp.Tests;

public sealed class X2BubbleCrabProjectileTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 source.";
        }
    }

    [SourceFact]
    public void DispatchAndAllThreeDestinationSlotsMatchSource()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("0939E42D8F3FB2FF8ADA1E8A69A67650172F452136CF8817066E808DBB4FAD4D", Digest(0x07E5F0, 0x07E837));
        Assert.Equal("6ED646C7BD82999016C1A80AC3105F4C866C991BF14D19F071F0E43C27FD3BE8", Digest(0x04A9DA, 0x04AB66));
        for (byte pattern = 0; pattern < 4; pattern++)
        for (byte index = 0; index < 3; index++)
        {
            var crab = new Shot(Kind.Crab, 160 << 8, 101 << 8, false, pattern: pattern, index: index);
            for (int i = 0; i < 65; i++) crab.Advance(16, 0, 100, 0, 0);
            Assert.Equal(16 + rom.Number(0x06C9FA + 8 * pattern + 2 * index, 2), crab.X);
        }
        string Digest(int start, int end) => Convert.ToHexString(SHA256.HashData(rom.Read(start, end - start)));
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, -1)]
    public void LinkedShotUsesTwoOffsetsAndFirstMovesAfterRelease(bool right, int sign)
    {
        var shot = new Shot(Kind.Linked, (120 << 8) + 192, 96 << 8, right);
        for (int i = 0; i < 26; i++) shot.Advance(0, 0, 0, 0, 0);
        Assert.False(shot.Detached);
        Assert.Equal(120 + sign * 14, shot.X);
        shot.Advance(0, 0, 0, 0, 0);
        Assert.True(shot.Detached);
        Assert.False(shot.Contact);
        Assert.Equal(120 + sign * 28, shot.X);
        Assert.Equal(90, shot.Y);
        shot.Advance(0, 0, 0, 0, 0);
        Assert.Equal(120 + sign * 31, shot.X);
        Assert.Equal((90 << 8) + 240, shot.YRaw);
        Assert.True(shot.Contact);
        Assert.False(shot.CheckWeapons);
        shot.Touched();
        for (int i = 0; i < 36; i++) shot.Advance(0, 0, 0, 0, 0);
        Assert.True(shot.Active);
        Assert.False(shot.Contact);
        shot.Advance(0, 0, 0, 0, 0);
        Assert.False(shot.Active);
    }

    [Fact]
    public void SpreadReflectsBothAxesAndSurvivesOrdinarySummonClear()
    {
        var shot = new Shot(Kind.Spread, 128 << 8, 80 << 8, false, 384, -256);
        shot.Advance(0, 0, 0, 0, 0, clear: true, resolve: s =>
        {
            Assert.Equal((128 << 8) + 384, s.XRaw);
            Assert.Equal(81, s.Y);
            return new(129 << 8, 80 << 8, 5);
        });
        Assert.Equal(-384, shot.Horizontal);
        Assert.Equal(256, shot.Upward);
        shot.AcceptHit(0);
        Assert.False(shot.Explode);
        shot.Advance(0, 0, 0, 0, 0);
        Assert.True(shot.Explode);
        Assert.False(shot.Active);
    }

    [Fact]
    public void DefeatClearsSpreadOnlyAfterOneLastMovementAndSkipsContact()
    {
        var shot = new Shot(Kind.Spread, 100 << 8, 90 << 8, true, 512, 256);
        shot.Advance(0, 0, 0, 0, 0, defeat: true);
        Assert.Equal(102, shot.X);
        Assert.Equal(89, shot.Y);
        Assert.True(shot.Active);
        Assert.False(shot.Contact);
        Assert.False(shot.Explode);
        shot.Advance(0, 0, 0, 0, 0, defeat: true);
        Assert.False(shot.Active);
        Assert.True(shot.Explode);
        Assert.Equal(102, shot.X);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ShieldReleaseLeavesTheCrabToAimOnceAfterCurrentMotion(bool clear)
    {
        var crab = new Shot(Kind.Crab, 128 << 8, 101 << 8, false, pattern: 3, index: 1);
        var shield = new Shot(Kind.Shield, 0, 0, false);
        crab.Advance(0, 0, 100, 0, 0);
        Assert.False(crab.CheckWeapons);
        Assert.Equal(80, crab.Horizontal);
        shield.Advance(0, 0, 100, 0, 0, clear, crab);
        if (!clear)
        {
            Assert.Equal(99 << 8, shield.YRaw);
            shield.AcceptHit(0, crab);
        }
        Assert.False(shield.Active);
        Assert.True(crab.CheckWeapons);
        crab.Advance(0, 0, 103, 0, 0);
        Assert.Equal((103 << 8) + 128, crab.YRaw);
        Assert.Equal(Shot.Phase.Dive, crab.State);
        crab.Advance(0, 0, 104, crab.X, crab.Y);
        Assert.Equal(-1024, crab.Upward);
        crab.Advance(0, 0, 105, 240, 80);
        Assert.Equal(-1024, crab.Upward);
        Assert.Equal(111, crab.Y);
    }
}
