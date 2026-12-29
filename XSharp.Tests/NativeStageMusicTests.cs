using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeStageMusicTests
{
    [Theory]
    [InlineData(OriginalGame.X1, 0x11, "Native/X1/Music/x1-music-11-00-highway-stage-vile.flac")]
    [InlineData(OriginalGame.X2, 0x29, "Native/X2/Music/x2-music-29-09-x-hunter-stage-1-violen-10-x-hunter-stage-2-serges-tank.flac")]
    [InlineData(OriginalGame.X3, 0x2B, "Native/X3/Music/x3-music-2B-05-power-control-center-stage-volt-catfish.flac")]
    [InlineData(OriginalGame.X3, 0x2B, "native/x3/music/x3-music-2b.flac")]
    [InlineData(OriginalGame.X2, 0x29, "Native/X2/Music/x2-music-29.flac")]
    public void NativeMetadataRecognizesBothCanonicalGenerations(OriginalGame game, int command, string file)
    {
        Assert.Equal((byte)command, Resolve(game, command, file));
    }

    [Theory]
    [InlineData("Native/X2/Music/x2-music-29-violen.flac")]
    [InlineData("Native/X2/Music/x2-music-28-09-x-hunter-stage-1-violen-10-x-hunter-stage-2-serges-tank.flac")]
    [InlineData("Native/X3/Music/x2-music-29-09-x-hunter-stage-1-violen-10-x-hunter-stage-2-serges-tank.flac")]
    [InlineData("Native/X2/Music/x2-music-29-09-x-hunter-stage-1-violen-10-x-hunter-stage-2-serges-tank-demo.flac")]
    [InlineData("Custom/x2-music-29.flac")]
    public void ReplacementsKeepAuthoredTiming(string file) => Assert.Null(Resolve(OriginalGame.X2, 0x29, file));

    private static byte? Resolve(OriginalGame game, int nativeCommand, string file) =>
        LevelSoundDefinition.Read(JsonSerializer.SerializeToElement(new { nativeCommand, file })).NativeMusicCommand(game);
}
