using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using Xunit;
using Phase = XSharp.Bosses.X2.CrystalSnailProjectile.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SnailWestWallStageTests
{
    [Theory]
    [InlineData(325, 1434, 1)]
    [InlineData(363, 1499, 0)]
    public void WalkingInFromTheGateLeavesTwoPixelsOfXVisibleBeforeTheCrystalOpens(
        int approach, int capture, int slot)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(6, 3);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        // Start counting when the checkpoint loads. Vary only the input
        // timing to select which of the three shots catches X.
        int lastAge = slot == 0 ? 163 : 69;
        for (int tick = 0; tick <= capture + lastAge; tick++)
        {
            int age = tick - capture;
            stage.Tick(tick >= approach && tick <= approach + 72 ? Keys.RIGHT
                : age is >= -120 and <= 0 ? Keys.LEFT : Keys.NONE);
            if (tick == approach + 72) Assert.True(game.Player.CrossingBossDoor);
            if (age is -427 or -399 or -375 or -355 or -339) CheckLanding(game);
            if (age is >= -308 and <= -304) CheckEmergence(game, right: false, retained: false);
            if (age == 0)
            {
                var shots = game.Entities.OfType<CrystalSnailShot>().Where(s => s.Alive && s.Projectile != null)
                    .OrderBy(s => s.ControllerPriority).ToArray();
                Assert.Equal(3, shots.Length);
                for (int i = 0; i < shots.Length; i++)
                    Assert.Equal(i == slot ? Phase.Capture : Phase.Flight, shots[i].Projectile!.State);
                Assert.Same(shots[slot], game.Player.CaptureOwner);
                Assert.Equal((5398, 5412), (game.Player.Origin.X.Floor(), shots[slot].Origin.X.Floor()));
            }
            if (age > 0) CheckHeldFrame(game, age);
        }
    }

    private sealed class ObjectGraphics : IX2ObjectGraphicsTask
    {
        public (byte Resource, int Offset)? Source { get; set; }
        public void Request(int stage, int loadSet) { }
        public bool IsActive(int stage) => false;
        public (byte Resource, int Offset)? ResidentTile(int stage, int tile) =>
            stage == 6 && tile == 0x1F6 ? Source : null;
    }

    [Fact]
    public void EmergingAndTurningUseOnlyTheReportedSourceOfTheBackingTile()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(6, 3);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var graphics = new ObjectGraphics();
        game.X2ObjectGraphicsTask = graphics;

        // Walking past the first dive makes the next retreat face right.
        // The host supplies ownership only, never a pose or pixels.
        for (int tick = 0; tick <= 1648; tick++)
        {
            graphics.Source = tick switch
            {
                1125 => (0x22, 0x400),
                1126 => (0x21, 0x420),
                1127 or 1350 or 1646 or 1647 => (0x21, 0x400),
                _ => null
            };
            stage.Tick(tick switch
            {
                >= 20 and <= 395 => Keys.RIGHT,
                >= 1312 and <= 1500 => Keys.LEFT,
                >= 1501 => Keys.RIGHT,
                _ => Keys.NONE
            });
            if (tick is >= 1124 and <= 1128 or >= 1349 and <= 1351 or >= 1646)
                CheckEmergence(game, tick >= 1646, tick is 1127 or 1350 or 1646 or 1647);
        }
    }

    private static int[] DrawBody(BaseEngine game, CrystalSnail boss)
    {
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(boss.ObjectPlane);
        var draw = Assert.Single(mock.Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite)
            && ReferenceEquals(c.Arguments[1], boss.Palette));
        return X2IndexedActorPlane.Compose(game, draw);
    }

    private static void CheckLanding(BaseEngine game)
    {
        var boss = Assert.Single(game.Entities.OfType<CrystalSnail>(), b => b.Alive);
        Assert.Equal((686, 703), (boss.Origin.Y.Floor(), boss.CollisionBox.Bottom.Floor()));
        var pixels = DrawBody(game, boss);
        Assert.Equal(1020, pixels.Count(p => p != 0));
        Assert.Equal(701, game.Camera.Top.Floor() + Array.FindLastIndex(pixels, p => p != 0) / 256);
    }

    private static void CheckEmergence(BaseEngine game, bool right, bool retained)
    {
        var boss = Assert.Single(game.Entities.OfType<CrystalSnail>(), b => b.Alive);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, boss.Direction);
        Assert.Equal(19, boss.CurrentAnimation.CurrentFrame);
        var pixels = DrawBody(game, boss);
        Assert.Equal(retained ? 1149 : 1138, pixels.Count(p => p != 0));
        int x = (boss.Origin.X - game.Camera.Left).Floor();
        int y = (boss.Origin.Y - game.Camera.Top).Floor();
        int Pixel(int dx, int dy) => pixels[(y + dy) * 256 + x + (right ? -dx - 1 : dx)];
        int Back(int ink) => retained ? boss.Palette.GetColor(ink).ToBgra() : 0;
        // $08 masks part of $F6. A hole in both remains transparent.
        Assert.Equal(0, Pixel(-20, 3));
        Assert.Equal(boss.Palette.GetColor(14).ToBgra(), Pixel(-18, 3));
        Assert.Equal(Back(2), Pixel(-18, 4));
        Assert.Equal(Back(4), Pixel(-15, 2));
        Assert.Equal(Back(3), Pixel(-13, 0));
    }

    internal static void CheckHeldFrame(BaseEngine game, int age)
    {
        // The opening flashes leave most of the player visible. When
        // pose 10 closes, only two dark pixels of the held cell remain.
        if (age == 1) CheckTrap(game, 7, 51, 208, 368);
        if (age is 2 or 3) CheckTrap(game, 8, 51, 85, 474);
        if (age is 4 or 5) CheckTrap(game, 9, 51, 30, 525);
        if (age is 6 or 7) CheckTrap(game, 10, 51, 1076, 2);
        if (age == 8) CheckTrap(game, 11, 51, 502, 350);
        if (age >= 9) CheckTrap(game, 11, 52, 502, 339);
    }

    private static void CheckTrap(BaseEngine game, int pose, int image, int crystalPixels, int exposed)
    {
        var player = game.Player;
        var crystal = Assert.IsType<CrystalSnailShot>(player.CaptureOwner);
        Assert.True(player.Visible && crystal.Visible);
        Assert.Equal(image, player.X2CapturePresentation!.Value.Image);
        var animation = crystal.CurrentAnimation;
        Assert.Equal(pose, animation.CurrentFrame);
        var texture = animation.SpriteSheet.GetFrameSequence(animation.FrameSequenceName)[pose].Texture;
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(player.ObjectPlane);
        var draws = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite) &&
            i.Arguments[1] is Palette { Name: "X2 Buster Player" or CrystalSnailAtlas.Sheet }).ToArray();
        var body = Assert.Single(draws, call => ReferenceEquals(player.Palette, call.Arguments[1]));
        var shell = Assert.Single(draws, call => ReferenceEquals(crystal.Palette, call.Arguments[1]) &&
            ReferenceEquals(texture, call.Arguments[0]));
        Assert.True(Array.IndexOf(draws, body) < Array.IndexOf(draws, shell));
        var x = X2IndexedActorPlane.Compose(game, body);
        var ice = X2IndexedActorPlane.Compose(game, shell);
        var plane = X2IndexedActorPlane.Compose(game, draws);
        Assert.Equal(image == 51 ? 548 : 530, x.Count(p => p != 0));
        int visible = 0, covered = 0;
        for (int i = 0; i < plane.Length; i++)
        {
            if (x[i] != 0 && ice[i] == 0 && plane[i] == x[i]) visible++;
            if (ice[i] != 0 && plane[i] == ice[i]) covered++;
        }
        Assert.Equal((exposed, crystalPixels), (visible, covered));
        if (pose == 10)
        {
            int cx = (player.PixelOrigin.X - game.Camera.Left).Floor();
            int cy = (player.PixelOrigin.Y - game.Camera.Top).Floor();
            int dark = player.Palette.GetColor(15).ToBgra();
            int Column(int offset) => cx + (player.Direction == Direction.RIGHT ? -1 - offset : offset);
            Assert.Equal(dark, plane[(cy + 12) * 256 + Column(9)]);
            Assert.Equal(dark, plane[(cy + 13) * 256 + Column(10)]);
        }
    }
}
