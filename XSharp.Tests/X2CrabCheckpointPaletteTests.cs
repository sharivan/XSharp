using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // test_x2_water runs the cartridge's checkpoint and palette services
    // before recording the 128 map entries in package format.
    [Theory]
    [InlineData(0, "ebb0b3175b60024ddcdeae7b06503e357eee2f41e2beae167979dbaaaabaf5ef")]
    [InlineData(1, "aba4d02382c863a917909ed3e9fe11f8f8861dc6c2875523b91b7439be850c07")]
    [InlineData(2, "783cf3965cd9f3ea258dc8498acbcf1078e36747e2dfd5a9df475a8b62d8027f")]
    [InlineData(3, "20552fa5cf51aa89ebeba3ed15e7a95dcc00bc7b57e24eff1460d2d16305fa6a")]
    public void CrabCheckpointPaletteStartsWithTheMapThenOnlyTheSelectedRows(ushort point, string digest)
    {
        PrepareEventSpawning();
        using var graphics = new StageGraphics(engine);
        var root = PalettePackage("X2", 3);
        var state = new JsonLevelLoader(root).ResourcesFor(point);
        LoadStageGraphics(root, state);
        Check(engine.ForegroundPalette);
        Check(engine.BackgroundPalette);

        // Dirty the live row and then retry.
        engine.ForegroundPalette.SetColors(13, [Color.Blue]);
        engine.BackgroundPalette.SetColors(13, [Color.Yellow]);
        LoadStageGraphics(root, state);
        Check(engine.ForegroundPalette);
        Check(engine.BackgroundPalette);

        void Check(Palette palette)
        {
            var colors = new Color[128];
            palette.CopyColors(colors);
            Assert.Equal(Color.FromRgba(0xFF301000u), colors[13]);
            Assert.Equal(digest, MapDigest(colors));
        }
    }
}

[Collection("Engine singleton")]
public sealed class X2CrabWaterEntryTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CrabKeepsBlueWaterThroughReadyArrivalAndTheWalkToTheRight(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        stage.LoadX2(3, 1);
        var game = stage.Game;
        Assert.Equal(new LevelResourceState(2, 0, 9), game.CurrentResourceState);
        // Hold right and repeat the jump input to climb out of the spawn area.
        bool sawArrival = false;
        for (int i = 0; i < 850; i++)
        {
            stage.Tick(i < 330 ? Keys.NONE : i % 100 < 65 ? Keys.RIGHT | Keys.JUMP : Keys.RIGHT);
            if (i < 141) continue;
            sawArrival |= game.Player.PlayerSpawning;
            Assert.Equal(Color.FromRgba(0xFF301000u), game.ForegroundPalette.GetColor(13));
            Assert.Equal(Color.FromRgba(0xFF301000u), game.BackgroundPalette.GetColor(13));
            if (sawArrival && game.Player.Origin.X > 400) break;
        }
        Assert.True(sawArrival);
        Assert.True(game.Player.Origin.X > 400, $"{game.Player.Origin}, {game.Player.State}, locked={game.Player.InputLocked}");
    }
}
