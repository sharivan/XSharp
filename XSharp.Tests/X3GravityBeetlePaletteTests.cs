using XSharp.Bosses.X3;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X3.GravityBeetleControl;

namespace XSharp.Tests;

public sealed class X3GravityBeetlePaletteTests
{
    private static ushort[] Words(GravityBeetlePalette row) =>
        Enumerable.Range(0, 16).Select(i => row[i]).ToArray();

    [Theory]
    [InlineData(Phase.DashWindup)]
    [InlineData(Phase.Dashing)]
    [InlineData(Phase.DashStop)]
    public void RotationPreservesZeroAndStepsEveryComponentIndependently(Phase phase)
    {
        var row = new GravityBeetlePalette();
        var initial = Words(row);
        Assert.False(row.Tick(phase));
        Assert.Equal(initial[0], row[0]);
        Assert.Equal(initial[15], row[1]);
        for (int i = 2; i <= 15; i++)
            Assert.Equal(initial[i - 1], row[i]);

        Assert.False(row.Tick(Phase.RestoringPalette));
        Assert.Equal(4 | (6 << 5) | (7 << 10), (int)row[1]); // 5,5,6 toward 3,7,16
        Assert.Equal(3 | (8 << 5) | (17 << 10), (int)row[2]);
        var saved = BossSnapshot.Restore(row);
        for (int i = 2; i <= 29; i++)
        {
            Assert.Equal(i == 29, saved.Tick(Phase.RestoringPalette));
            Assert.Equal(i == 29, row.Tick(Phase.RestoringPalette));
            Assert.Equal(Words(row), Words(saved));
            if (i == 28)
                Assert.Equal(initial, Words(row));
        }
    }

    [Theory]
    [InlineData(Phase.Interrupted)]
    [InlineData(Phase.Defeated)]
    public void ImmediateCopyRestoresEveryWord(Phase phase)
    {
        var row = new GravityBeetlePalette();
        var original = Words(row);
        row.Tick(Phase.Dashing);
        row.Tick(Phase.RestoringPalette);
        Assert.NotEqual(original[1], row[1]);
        Assert.False(row.Tick(phase));
        Assert.Equal(original, Words(row));
    }

    [Theory]
    [InlineData(8, 1)]
    [InlineData(9, 29)]
    [InlineData(10, 28)]
    [InlineData(12, 27)]
    public void BodyKeepsDashDescriptorUntilTheFirstAlreadyMatchingUpdate(int travel, int duration)
    {
        var body = new GravityBeetleControl();
        var row = new GravityBeetlePalette();
        var input = new Input(default, PlayerGrounded: true, Grounded: true, Draw: () => 0);
        void Step(bool wall = false) => body.Tick(input with { Wall = wall, PaletteRestored = row.Tick(body.State) });

        for (int i = 0; i < 500 && body.State != Phase.DashWindup; i++)
            Step();
        Assert.Equal(Phase.DashWindup, body.State);
        for (int i = 0; i < 70; i++)
            Step();
        Assert.Equal(Phase.Dashing, body.State);
        for (int i = 1; i <= travel; i++)
            Step(i == travel);
        Assert.Equal(Phase.DashStop, body.State);
        for (int i = 0; i < 72; i++)
            Step();
        for (int i = 0; i < duration; i++)
        {
            Assert.Equal(Phase.RestoringPalette, body.State);
            Assert.True(body.DashShape);
            Assert.Equal(0x0D, body.Receiver);
            Step();
        }
        Assert.Equal(Phase.Ready, body.State);
        Assert.False(body.DashShape);
        Assert.Equal(0x14, body.Receiver);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [SourceFact]
    public void LocalImageConfirmsTheSharedRowAndDashDispatchSites()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        var row = new GravityBeetlePalette();
        for (int i = 0; i < 16; i++)
            Assert.Equal(rom.Number(0x0CEA88 + i * 2, 2), (int)row[i]);
        foreach (int site in new[] { 0x13F5D8, 0x13F608, 0x13F668 })
            Assert.Equal(0xF7DA20, rom.Number(site, 3));
        Assert.Equal(0xF80020, rom.Number(0x13F67A, 3));
        Assert.Equal(0x02E016, rom.Number(0x13F80C, 3));
    }
}
