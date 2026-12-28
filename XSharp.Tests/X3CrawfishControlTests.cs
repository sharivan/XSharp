using System.Linq;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Graphics.Snes;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Enemy, Player, X3CameraBoundsController) PrepareCrawfishControl()
    {
        PrepareEventSpawning();
        var player = Target();
        player.Origin = (5466, 2735);
        EncounterTerrain(PalettePackage("X3", 6), new Box(5376, 2560, 512, 256));
        engine.Camera.SetOrigin((5504, 2672), false);
        PrepareFacingSprite<X3CameraBoundsController>("CameraStub", "Original", 1);
        engine.Camera.FocusOn = player;
        engine.Camera.NoConstraints = false;
        engine.CameraConstraintsBox = new Box(5376, 2560, engine.Camera.Width, engine.Camera.Height);
        var camera = engine.Entities.Create<X3CameraBoundsController>().Target;
        camera.Spawn();
        FinishSpawn(camera);
        camera.PreThink();
        camera.DoFrame();
        camera.PostThink();
        PrepareEnemyExplosion();

        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x2A, engine, 0, (5608, 2688), out var placed));
        var body = Assert.IsAssignableFrom<Enemy>(placed);
        body.Spawn();
        FinishSpawn(body);
        Assert.Equal(16, (int)body.Health);
        Assert.False(body.Visible);
        Assert.Equal(0, (int)body.ContactDamage);
        Assert.Equal(48, (int)body.Hitbox.Width);
        Assert.Equal(96, (int)body.Hitbox.Height);
        return (body, player, camera);
    }

    [Fact]
    public void CrawfishControlUnitTakesNormalAndDashDamageAndDefersThePlayerLock()
    {
        var (body, player, _) = PrepareCrawfishControl();
        foreach (var (column, hp) in new[] { (0, 13), (1, 8), (2, 0) })
        {
            var shot = new Receiver02Shot(OriginalGame.X3, (byte)column, true);
            typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(shot, true);
            shot.Origin = body.Origin;
            shot.Hurt(body, 1);
            Assert.Equal(hp, (int)body.Health);
            Assert.False(body.MarkedToRemove);
            Assert.False(player.InputLocked);
        }
        AdvanceHammaHamma(body, 1);
        Assert.True(player.InputLocked);
        Assert.Empty(engine.Entities.OfType<BossDefeatExplosion>());
        AdvanceHammaHamma(body, 1);
        Assert.Single(engine.Entities.OfType<BossDefeatExplosion>());
    }

    [Fact]
    public void CrawfishControlUnitIncludesTouchingCornersButNotOnePixelFurther()
    {
        var (body, player, _) = PrepareCrawfishControl();
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var shot = engine.ShootLemon(player, player.Origin, false).Target;
        StartArmWeapon(shot);
        shot.PreThink();
        shot.DoFrame();
        foreach (int x in new[] { -1, 1 })
        foreach (int y in new[] { -1, 1 })
        {
            shot.Origin = body.Origin + (28*x, 52*y);
            Assert.True(shot.CanHit(body));
            shot.Origin += (x, 0);
            Assert.False(shot.CanHit(body));
            shot.Origin += (-x, y);
            Assert.False(shot.CanHit(body));
        }
        shot.Origin = body.Origin;
        AdvanceHammaHamma(body, 1);
        Assert.Equal(13, (int)body.Health);
    }

    [Fact]
    public void CrawfishControlUnitCoversTheTransferAndRestoresOnlyTheDestinationCells()
    {
        var (body, player, camera) = PrepareCrawfishControl();
        int Map(int x, int y) => engine.World.ForegroundLayout.GetMapFrom((x, y)).ID;
        var source = new[] { 993, 1009, 977, 1014, 1014, 1014, 688, 712, 728, 689, 713, 729, 690, 714, 730, 691 };
        int[] Cells() => new[] {5656, 5640, 5576, 5592, 5608, 5624}
            .SelectMany(x => new[] { 2712, 2728, 2744 }.Where(y => x != 5576 || y == 2744).Select(y => Map(x, y))).ToArray();
        Assert.Equal(source, Cells());
        var effectVisits = new[] {2, 12, 20, 26, 35, 45, 53, 59, 68, 78, 86, 92, 101, 111, 119, 125, 134};
        var offsets = new[] {(16,-16), (0,48), (-8,1), (-16,-23), (24,8), (-8,25), (8,-40), (-24,-7)};
        var director = Assert.IsAssignableFrom<IPlayerControlSource>(body);
        var shake = Assert.IsAssignableFrom<ICameraShakeSource>(body);
        Vector start = (5471.99609375, 2735);
        player.Origin = start;
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        var leftover = engine.ShootLemon(player, start, false).Target;
        StartArmWeapon(leftover);
        body.Break();
        for (int visit = 1; visit <= 410; visit++)
        {
            camera.BeforePlayerUpdate(player);
            AdvanceHammaHamma(body, 1);
            engine.Camera.PostThink();
            camera.OnCameraUpdated();
            Assert.Equal(visit >= 141, leftover.MarkedToRemove);
            Assert.Equal(visit <= 191, shake.CameraShakeActive);
            Assert.Equal(visit <= 284, player.InputLocked);
            Assert.Equal(visit == 410, body.MarkedToRemove);
            int shifted = System.Math.Clamp(visit - 157, 0, 128) * 2;
            Assert.Equal(start + (shifted, 0), player.Origin);
            Assert.Equal(5376 + shifted, engine.Camera.Left.Floor());
            Assert.Equal(2560, engine.Camera.Top.Floor());
            Assert.Equal(5376 + shifted, camera.EffectiveBounds.MinX);
            Assert.Equal(5376 + shifted, camera.EffectiveBounds.MaxX);
            Assert.Equal(5376 + shifted, camera.RequestedBounds.MinX);
            Assert.Equal(5376 + shifted, camera.RequestedBounds.MaxX);
            if (visit == 285)
            {
                Assert.True(director.ControlsPlayer(player));
                director.AdvancePlayerControl(player);
                Assert.False(director.ControlsPlayer(player));
            }
            var effects = engine.Entities.OfType<BossDefeatExplosion>().ToArray();
            Assert.Equal(effectVisits.Count(t => t <= visit), effects.Length);
            if (effectVisits.Contains(visit))
            {
                var delta = effects.Last().PixelOrigin - body.PixelOrigin;
                Assert.Contains((delta.X.Floor(), delta.Y.Floor()), offsets);
            }
            Assert.Equal(visit < 141 ? source : visit < 285 ? new int[16] :
                source.Take(6).Concat(new int[10]).ToArray(), Cells());
            Assert.Equal(1019, Map(5576, 2728));
            Assert.Equal(830, Map(5672, 2744));
            Assert.Equal(704, Map(5576, 2760));
            byte? white = visit switch
            {
                < 17 or 410 => null,
                <= 141 => (byte)((visit - 17) >> 2),
                < 285 => 31,
                _ => (byte)((127 - (visit - 285)) >> 2)
            };
            Assert.Equal(white, engine.X3FixedWhite());
            Assert.Equal(white.HasValue, engine.ConfigureX3StageFlash());
            if (visit != 141) continue;
            var frame = Get<SnesWindowColorFrame>("snesColor");
            Assert.Equal(0x13, frame.MainScreen);
            Assert.Equal(0x37, frame.MathEnable);
            int black = unchecked((int)0xFF000000);
            foreach (var layer in new[] { SnesColorLayer.Bg1, SnesColorLayer.Bg2,
                         SnesColorLayer.ObjectLow, SnesColorLayer.ObjectHigh, SnesColorLayer.Backdrop })
            {
                int[] pixels = Enumerable.Repeat(black, 256*224).ToArray();
                frame.Apply(pixels, 256, 224, layer);
                Assert.Equal(layer == SnesColorLayer.ObjectLow ? black : -1, pixels[0]);
                Assert.Equal(pixels[0], pixels[^1]);
            }
        }
    }

    [Fact]
    public void CrawfishControlUnitRemovedDuringBrighteningReleasesThePilotAndColorMath()
    {
        var (body, player, _) = PrepareCrawfishControl();
        body.Break();
        AdvanceHammaHamma(body, 93);
        Assert.True(player.InputLocked);
        Assert.Equal((byte)19, engine.X3FixedWhite());
        body.Kill();
        FinishRemoval(body);
        Assert.False(player.InputLocked);
        Assert.Null(engine.X3FixedWhite());
    }
}
