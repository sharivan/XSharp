using System.Text.RegularExpressions;
using XSharp.Engine.Levels;
using Xunit;

namespace AudioExtractor.Tests;

public sealed class NativeStageMusicTests
{
    [Theory]
    [InlineData("X1", 0x11, "x1-music-11-00-highway-stage-vile")]
    [InlineData("x2", 0x29, "x2-music-29-09-x-hunter-stage-1-violen-10-x-hunter-stage-2-serges-tank")]
    [InlineData("X3", 0x17, "x3-music-17-10-doppler-stage-1-godkarmachine-o-inary-11-doppler-stage-2-vile-destroyed-volt-kurageil")]
    [InlineData("x1", 0x1E, "x1-music-1E-maverick-battle")]
    [InlineData("X1", 0x2E, "x1-music-2E-maverick-intro")]
    [InlineData("x2", 0x1B, "x2-music-1B-fortress-boss-battle")]
    [InlineData("X2", 0x26, "x2-music-26-fortress-boss-intro")]
    [InlineData("X2", 0x27, "x2-music-27-maverick-intro")]
    [InlineData("X2", 0x1A, "x2-music-1A-maverick-battle")]
    [InlineData("X3", 0x27, "x3-music-27-maverick-intro")]
    [InlineData("x3", 0x1A, "x3-music-1A-maverick-battle")]
    [InlineData("X3", 0x30, "x3-music-30")]
    public void KnownLabelsRetainTheGameAndHexCommand(string game, int command, string expected) =>
        Assert.Equal(expected, NativeStageMusic.Stem(game, command));

    [Theory]
    [InlineData("X1", 0x308B0, 13)]
    [InlineData("X2", 0x3083A, 13)]
    [InlineData("X3", 0x3090B, 14)]
    public void CheckStageLabelsAgainstTheCommandTableWhenAvailable(string game, int offset, int count)
    {
        string? path = Environment.GetEnvironmentVariable($"XSHARP_TEST_ROM_{game}");
        if (string.IsNullOrWhiteSpace(path))
            return;
        using var stream = File.OpenRead(path);
        stream.Position = offset;
        for (int stage = 0; stage < count; stage++)
        {
            int command = stream.ReadByte();
            Assert.InRange(command, 0x10, 0x31);
            string name = NativeStageMusic.Stem(game, command);
            string stem = Assert.IsType<string>(NativeStageFiles.Stem(game, stage));
            Assert.Contains("-" + Regex.Replace(stem.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-'), name);
            Assert.StartsWith($"{game.ToLowerInvariant()}-music-{command:X2}-", name);
            Assert.DoesNotContain("--", name);
            Assert.Equal(name, Path.GetFileName(name));
        }
    }
}
