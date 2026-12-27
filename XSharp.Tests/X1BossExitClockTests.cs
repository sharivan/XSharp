using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1BossExitCountsEveryScriptCellEvenWithoutAtlasUpdates(bool animate)
    {
        using var sheet = X2LadderSheet();
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        var player = BeginX1BossExit(source, ram);
        for (int i = 2676; i <= 3146; i++)
        {
            source.ReadExactly(ram);
            if (i != 2676)
                player.Tick(Keys.NONE, animate);
            var cell = player.X1VictoryPresentation!.Value;
            Assert.Equal((i, ram[0xBBF], ram[0xBBB], BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBBC))),
                (i, cell.Image, cell.Ticks, cell.Cursor));
            Assert.Equal((ram[0xBB9] & 64) == 0 ? Direction.LEFT : Direction.RIGHT, player.Direction);
            Assert.Equal(cell, player.X1VictoryPresentation);
        }
        player.Tick(Keys.NONE, animate);
        Assert.False(player.Visible);
        Assert.Null(player.X1VictoryPresentation);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1BossExitDoesNotInventAnIncomingWaitOrTakeOverIntro(bool intro)
    {
        engine.PlayerProfile = PlayerProfile.X1Strict;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)8);
        var player = X1VictoryPlayer();
        if (intro)
            player.RequestX1IntroExit();
        else
            DefeatBoss(player);
        Assert.Null(player.X1VictoryPresentation);
        player.Tick(Keys.NONE, true);
        Assert.Null(player.X1VictoryPresentation);
        player.Tick(Keys.NONE, true);
        Assert.Equal(Player.X1VictoryPhase.Walk, player.VictoryPhase);
        Assert.Equal(!intro, player.X1VictoryPresentation.HasValue);
    }
}
