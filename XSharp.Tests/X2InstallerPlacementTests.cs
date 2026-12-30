using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2InstallerPlacementTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheTopReceiverKeepsItsPaletteAndTheRouteStaysConsumed(bool limited)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(5, 0);
        for (int t = 0; t < 320; t++) stage.Tick();
        var game = stage.Game;
        game.Camera.NoConstraints = true;
        var scanner = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        void Scan(int x)
        {
            game.Camera.SetOrigin(x, 408, false);
            scanner.RestartScan(e => e is Installer);
            game.CompleteGameplaySpawns();
        }

        Scan(1816);
        var route = Assert.Single(game.AliveEntities.OfType<Installer>(), e => e.Pattern == InstallerPattern.EntranceStack);
        var normal = route.Palette;
        Assert.NotNull(normal);
        Assert.Equal(new Color(176, 184, 184), normal.GetColor(2));
        game.Player.Origin = (1761, 40);
        for (int t = 0; t < 350 && !route.MarkedToRemove; t++)
        {
            route.PreThink();
            route.DoFrame();
            route.PostThink();
            if (t < 252)
                Assert.Same(normal, route.Palette);
            else
            {
                Assert.Equal((byte)5, route.OriginalObjectPalette);
                Assert.Equal(new Color(184, 184, 200), route.Palette.GetColor(2));
            }
        }
        Assert.True(route.MarkedToRemove);
        Assert.False(route.Respawnable);
        game.CompleteGameplaySpawns();
        var top = Assert.Single(game.AliveEntities.OfType<Installer>(), e => e.Pattern == InstallerPattern.InstalledBreakable);
        Assert.True(top.Visible && top.AcceptShots);
        Assert.NotSame(normal, top.Palette);
        for (int index = 0; index < 16; index++)
        {
            Color expected = index switch
            {
                2 => new Color(184, 184, 200),
                3 => new Color(152, 136, 176),
                4 => new Color(120, 88, 152),
                5 => new Color(96, 40, 128),
                _ => normal.GetColor(index)
            };
            Assert.Equal(expected, top.Palette.GetColor(index));
        }
        Assert.Equal((2024, 376), (top.PixelOrigin.X.Floor(), top.PixelOrigin.Y.Floor()));
        stage.Tick();
        Scan(1400);
        Scan(1816);
        Assert.DoesNotContain(game.AliveEntities.OfType<Installer>(), e => e.Pattern == InstallerPattern.EntranceStack);
    }
}
