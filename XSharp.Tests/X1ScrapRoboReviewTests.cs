using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1ScrapRoboReviewTests
{
    [Fact]
    public void PassengerPacketDoesNotEnableAnIndependentScrapRoboController()
    {
        var art = ScrapRobo.Data.Art;
        Assert.Equal("x1/32-object-32", art.SourcePacket);
        Assert.Equal(0x32, art.EventId);
        Assert.True(new ScrapRobo().UsesGenericController);
        Assert.Null(ScrapRobo.Data.Profile.ChildType);
        Assert.Null(ScrapRobo.Data.Profile.DeathChildType);
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned source.";
        }
    }

    [SourceRomFact]
    public void PassengerDispatchAndEmissionsRemainDistinctFromTheAdjacentObject()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        var art = ScrapRobo.Data.Art;
        Assert.Equal(art.RomSha1, rom.Sha1);
        var passenger = rom.LogicEntry(art.EventId);
        Assert.Equal(0x80FAC1, passenger.Trampoline);
        Assert.Equal(0x83CF70, passenger.Entry);
        Assert.Equal(0x52, rom.Number(rom.Profile.Sprites + 2 * (art.EventId - 1)));

        // $83:D725 requests a projectile. $83:D78A requests a separate object.
        Assert.Equal(0x16, rom.Number(0x83D72F));
        int child = rom.Number(0x83D794);
        Assert.Equal(0x33, child);
        Assert.Equal(0x88A382, rom.LogicEntry(child).Entry);
    }
}
