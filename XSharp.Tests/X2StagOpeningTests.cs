using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2StagOpeningTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StagOpeningTracksTheSkyAndSplitCloudsThroughReadyAndTheFirstScroll(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true)
        {
            IncludeStageObject = name => limited || name != "Objects/X2/StagScenery.bin"
        };
        var game = stage.Game;
        Mock.Get(game).Protected().SetupGet<bool>("SupportsSnesColorComposition").Returns(true);
        stage.LoadX2(4, 0);
        // X2 USA checkpoint 0. In the paired normal and paused reload,
        // the VRAM/CGRAM captures at READY, descent, landing and running
        // use BG2 (0,1256), (0,1260), (0,1311) and (10,1311).
        // Hash all 256x224 BG2-over-BG3 pixels as three bytes, R5 G5 B5.
        const string opening = "A90DE7267E96718EDE74CD61D43A38E30BA789C0C391A8F2E9593E64F1B0F265";
        for (int tick = 0; tick <= 331; tick++)
        {
            stage.Tick(tick > 313 ? Keys.RIGHT : Keys.NONE);
            switch (tick)
            {
                case 160:
                    Assert.True(game.ReadyHUD is { Alive: true, Visible: true });
                    Check(0, 2512, opening);
                    break;
                case 290:
                    Assert.True(game.Player.Alive);
                    Check(0, 2520, "22D1151F7A5304777269863EF3EB996B0A2E558FEBC2E0616C289FD9CF423366");
                    break;
                case 304:
                    Check(0, 2623, "2A518DC8D616A6631D2E5B5AADC71489E3E4EF555756C3EC38B5BF241E401027");
                    break;
                case 331:
                    Check(21, 2623, "74D475453BC086BB5BA84227524DC8A86A2D518CAC0C4D72B6835A27BCAADAB7");
                    break;
            }
        }

        void Check(int x, int y, string expected)
        {
            Assert.Equal(new Vector(x, y), game.Camera.LeftTop.RoundToFloor());
            Assert.Equal(expected, ReadBackground(game));
        }
    }

    // The SNES displays source row VOFS+1 first. Use the actual scene
    // destination and uploaded L8 texture. Both flips and the palette bank
    // have already been applied by LevelAtlas.
    private static string ReadBackground(BaseEngine game)
    {
        var engine = Mock.Get(game);
        var grid = game.World.BackgroundLayout;
        var scene = Mock.Get(grid[5, 0]);
        engine.Invocations.Clear();
        scene.Invocations.Clear();
        game.RenderLowerWorld(true, false, true, false, BackgroundLayout.FindScroll(), Color.Black);
        var sky = Assert.Single(engine.Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
        Assert.Same(game.BackgroundPalette, sky.Arguments[1]);
        var plane = Assert.IsType<LevelReaderTests.MemoryTexture>(sky.Arguments[0]);
        var skyBox = game.WorldBoxToScreen((Box)sky.Arguments[3], false);
        var passes = scene.Invocations.Where(c => c.Method.Name == "RenderLayer").ToList();
        Assert.Equal(new object[] { 0, 1 }, passes.Select(c => c.Arguments[0]));
        var tiles = Assert.IsType<LevelReaderTests.MemoryTexture>(passes[0].Arguments[1]);
        Assert.Same(game.BackgroundPalette, passes[0].Arguments[2]);
        var box = game.WorldBoxToScreen((Box)passes[0].Arguments[^1], false);
        int left = -(int)box.Left, top = 5 * 256 - (int)box.Top;
        var rgb = new byte[256 * 224 * 3];
        for (int y = 0, i = 0; y < 224; y++)
        for (int x = 0; x < 256; x++)
        {
            int u = x + left, v = y + top;
            int skyPixel = (y - (int)skyBox.Top) * plane.Pitch + x - (int)skyBox.Left;
            int index = plane.Bytes[skyPixel];
            if (grid.GetMapAtCell(v / 16, u / 16) is { } map)
            {
                int px = map.ID % 32 * 16 + (u & 15), py = map.ID / 32 * 16 + (v & 15);
                int tile = tiles.Bytes[py * tiles.Pitch + px];
                if (game.BackgroundPalette.GetColor(tile).A != 0) index = tile;
            }
            var color = game.BackgroundPalette.GetColor(index);
            rgb[i++] = (byte)(color.R >> 3);
            rgb[i++] = (byte)(color.G >> 3);
            rgb[i++] = (byte)(color.B >> 3);
        }
        return Convert.ToHexString(SHA256.HashData(rgb));
    }
}
