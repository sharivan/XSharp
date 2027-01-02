using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // $84:A925 increments packed RGB from black even on the last visit,
    // when $84:A956 also closes the caller's submission gate.
    [Fact]
    public void X1DefeatPaletteRaisesBossRgbWithoutRemovingCoverage()
    {
        var boss = new X1DefeatProbe();
        var advance = typeof(Boss).GetMethod("AdvanceDefeatFading", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action<bool, int>>(boss);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        int Word(int index) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x300 + 2 * index));
        for (int i = 0; i <= 2232; i++)
            source.ReadExactly(ram);
        Assert.Equal(0, Word(255));
        var saved = Enumerable.Range(0, 256).Select(Word).ToArray();
        static Color Rgb(int word, int alpha) =>
            new((word & 31) << 3, (word >> 5 & 31) << 3, (word >> 10 & 31) << 3, alpha);
        Color Render(int index, FadingControl fade, int alpha) =>
            FadingControl.Apply(FadingControl.Apply(Rgb(saved[index], alpha), fade), engine.FadingControl);
        for (int tick = 0; tick <= 443; tick++)
        {
            source.ReadExactly(ram);
            advance(true, tick);
            bool flash = Word(0) == 0xFFFF;
            Assert.Equal(flash ? 1f : 0f, engine.FadingControl.FadingLevel.X);
            for (int i = 0; i < 128; ++i)
            {
                int alpha = i % 16 == 0 ? 0 : 255;
                var expected = Rgb(Word(i), alpha);
                Assert.Equal(expected, Render(i, engine.World.ForegroundLayout.FadingControl, alpha));
                Assert.Equal(expected, Render(i, engine.World.BackgroundLayout.FadingControl, alpha));
            }
            if (tick >= 353) continue;
            for (int i = 192; i < 208; i++)
            {
                int alpha = i == 192 ? 0 : i - 65;
                Assert.Equal(Rgb(Word(i), alpha), Render(i, boss.FadingControl, alpha));
            }
        }
    }

    [Fact]
    public void X1DefeatPaletteDoesNotReplaceTheLegacyAlphaFade()
    {
        var boss = new X1DefeatProbe();
        var advance = typeof(Boss).GetMethod("AdvanceDefeatFading", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action<bool, int>>(boss);
        var input = new Color(73, 104, 201, 181);
        advance(false, 283);
        Assert.Equal(input, FadingControl.Apply(input, boss.FadingControl));
        advance(false, 355);
        Assert.Equal(181, FadingControl.Apply(input, boss.FadingControl).A);
        advance(false, 384);
        Assert.Equal(0, FadingControl.Apply(input, boss.FadingControl).A);
    }

    // Rev 1 WRAM retains $0300..04FF on every update. Predict each word
    // from one pre-effect snapshot, including the raw $FFFF fills.
    [Fact]
    public void X1DefeatPaletteMatchesAllWorkingWordsThroughTheAward()
    {
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        ushort Word(int index) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x300 + 2 * index));
        for (int i = 0; i <= 2172; i++)
            source.ReadExactly(ram);
        var saved = Enumerable.Range(0, 256).Select(Word).ToArray();
        // 60 frozen samples, 443 effect samples and the award.
        for (int tick = -60; tick <= 443; tick++)
        {
            source.ReadExactly(ram);
            var palette = new X1DefeatPalette(tick);
            for (int index = 0; index < saved.Length; index++)
                Assert.Equal(Word(index), palette.Word(index, saved[index]));
        }
    }

    [Theory]
    [InlineData(0, 127, 0x801C, 0x801F)]
    [InlineData(0, 128, 0x801C, 0x801C)]
    [InlineData(120, 191, 0x801C, 0xFFFF)]
    [InlineData(122, 192, 0x801C, 0x801F)]
    [InlineData(132, 207, 0x801C, 0x001E)]
    [InlineData(132, 208, 0x801C, 0x043F)]
    [InlineData(352, 191, 0x801C, 0x801C)]
    [InlineData(353, 191, 0x801C, 0x001C)]
    [InlineData(353, 192, 0x801F, 0x7BDF)]
    [InlineData(413, 192, 0x801C, 0x001C)]
    public void X1DefeatPaletteKeepsBitFifteenUntilAComponentRewrite(int tick, int index, int saved, int expected)
    {
        Assert.Equal((ushort)expected, new X1DefeatPalette(tick).Word(index, (ushort)saved));
    }
}
