using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BubbleCrabWaterTests
{
    [Theory]
    [InlineData(512)]
    [InlineData(1024)]
    public void AllSixteenTargetsPreserveTheFractionAndWrapToTheFirstRecord(ushort top)
    {
        var water = BubbleCrabWater.Start(top);
        Assert.Equal(top + 240, (int)water.Waterline);
        int[] speeds = [256, -64, 512, -256, 64, -512, 64, -256, 64, -512, -64, 256, -64, 512, 64, -256, 256];
        int[] moves = [128, 128, 48, 32, 61, 16, 64, 48, 320, 12, 157, 24, 160, 32, 61, 112, 48];
        int[] lines = [112, 144, 48, 80, 64, 96, 80, 128, 48, 72, 112, 88, 128, 64, 48, 160, 112];
        int[] delays = [180, 150, 130, 80, 90, 120, 180, 120, 220, 50, 300, 100, 480, 120, 200, 240, 180];
        for (int i = 0; i < moves.Length; i++)
        {
            Assert.Equal(i & 15, water.Index);
            Assert.Equal(speeds[i], (int)water.Upward);
            for (int n = 0; n < moves[i]; n++)
            {
                int prior = water.YRaw;
                water.Advance(top);
                Assert.Equal(prior - speeds[i], water.YRaw);
                Assert.Equal(0, water.Wait);
            }
            int target = ((top + lines[i]) << 8) + (i is >= 4 and <= 9 or >= 14 ? 192 : 0);
            Assert.Equal(target, water.YRaw);
            water.Advance(top);
            Assert.Equal((i + 1) & 15, water.Index);
            Assert.Equal(delays[i], water.Wait);
            for (int n = 0; n < delays[i]; n++)
            {
                water.Advance(top);
                Assert.Equal(target, water.YRaw);
            }
            Assert.Equal(0, water.Wait);
        }
    }

    [Fact]
    public void DefeatStopsOnTheNextMotionTurnWithoutDraining()
    {
        var water = BubbleCrabWater.Start(512);
        water.Advance(512);
        water.Advance(512, defeated: true);
        Assert.True(water.Retired);
        water.Advance(512);
        Assert.Equal(751, water.Waterline);

        water = BubbleCrabWater.Start(512);
        for (int i = 0; i < 129; i++) water.Advance(512);
        water.Advance(512, defeated: true);
        Assert.Equal(179, water.Wait);
        var restored = BossSnapshot.Restore(water);
        for (int i = 0; i < 179; i++) restored.Advance(512);
        Assert.False(restored.Retired);
        Assert.Equal(0, restored.Wait);
        restored.Advance(512);
        Assert.True(restored.Retired);
        Assert.Equal(624, restored.Waterline);
    }

    [Fact]
    public void TargetComparisonUsesTheLiveCameraAndTheLowByteOnly()
    {
        var water = BubbleCrabWater.Start(512);
        water.Advance(512); // Publish 751 before changing the camera.
        water.Advance(639);
        Assert.Equal(180, water.Wait);
        Assert.Equal(751, water.Waterline);
        var other = BubbleCrabWater.Start(512);
        other.Advance(512);
        other.Advance(383);
        Assert.Equal(180, other.Wait);
        Assert.Equal(751, other.Waterline);
    }

    [SourceFact]
    public void MovementProgramTablesAndBodyDescriptorsMatchTheUsaRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        // Player dispatch, crossing, spawn, tile-only breath and live splash/bubble follow-up.
        foreach (var (start, length, hash) in new[]
        {
            (0x089445, 87, "5891EC71C7E7868D6BB61BAEE24607433C711410BD92CFE8B501E587A758FF7E"),
            (0x08C029, 40, "26D4CFB66A772A06FB80D15E56B78DA9AA76D3CC21B3EF6A5D79E454E50CC0D6"),
            (0x08C0B2, 45, "6169FF525E1573F0E05598744FD79AE60CA7A42DC27BBC2B1A02AADE4E0ECC89"),
            (0x08C12D, 68, "CCA62BA3D4E1677261F35A5DCBB0CBB7243C419A063EF34C4064F0D50913FC1F"),
            (0x01EBBE, 55, "2A055C95DCACFDAACB4EA4850BA976E59738A6BCB10CBBCAC2ED92ACB7E49AF2")
        })
            Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(rom.Read(start, length))));
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        Assert.Equal("87CD1A6AAAA26FBB68CD366FE7A19C10ABD4FD0C6FF278B472B1E869BB766903",
            Convert.ToHexString(SHA256.HashData(rom.Read(0x04D971, 0x04DA33 - 0x04D971))));
        Assert.Equal("D2C03EAC4DF42C48401053C46A75E23C3364CE18850A7067D4F147443E884BB8",
            Convert.ToHexString(SHA256.HashData(rom.Read(0x06EA09, 80))));
        foreach (int record in new[] { 0x06C644, 0x06C64E })
            Assert.Equal("FE0010100C", Convert.ToHexString(rom.Read(record + 5, 5)));
        Assert.Equal("A9FF8F91CD7F", Convert.ToHexString(rom.Read(0x07C350, 6)));

        var water = BubbleCrabWater.Start(512);
        int previous = 0;
        for (int i = 0; i < 16; i++)
        {
            int record = 0x06EA09 + 4 * i;
            int target = rom.Number(record);
            int height = rom.Number(0x06EA49 + target);
            int speed = rom.Number(0x06EA53 + rom.Number(record + 1), 2);
            Assert.Equal(target < previous ? -speed : speed, (int)water.Upward);
            for (int n = 0; n < 600 && water.Wait == 0; n++) water.Advance(512);
            Assert.Equal(512 + height, (int)water.Waterline);
            Assert.Equal(rom.Number(record + 2, 2), water.Wait);
            while (water.Wait > 0) water.Advance(512);
            previous = target;
        }
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the supplied X2 image.";
        }
    }
}
