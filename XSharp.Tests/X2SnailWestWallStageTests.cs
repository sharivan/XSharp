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
    [Fact]
    public void EasternTrapMatchesTheColdRouteFromTheApproachToTheDoor()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(6, 3);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var graphics = new Mock<IX2ObjectGraphicsTask>();
        game.X2ObjectGraphicsTask = graphics.Object;
        using var entry = new MemoryStream();
        using var intro = new BinaryWriter(entry);
        using var trace = new MemoryStream();
        using var output = new BinaryWriter(trace);
        using var motion = new MemoryStream();
        using var sample = new BinaryWriter(motion);
        CrystalSnailShot trap = null!;
        for (int n = 1116; n <= 3566; n++)
        {
            Keys held = n is >= 1421 and <= 1595 or >= 2400 and < 3016 or >= 3120 ? Keys.RIGHT : Keys.NONE;
            if (n is >= 3016 and < 3059) held |= Keys.LEFT;
            if (n is >= 2541 and < 2605 or >= 3016 and < 3059 or >= 3120 and < 3200) held |= Keys.DASH;
            if (n is >= 2559 and < 2605) held |= Keys.JUMP;
            // Slot one as seen at dispatch, before the end-of-frame uploads.
            if (n is 1774 or 1813) graphics.Setup(g => g.IsActive(6)).Returns(n == 1774);
            if (n is not (>= 1746 and <= 1773 or 2165 or >= 2487 and <= 2535 or 3020 or 3127))
                stage.Tick(held);
            // Import the clock once before the first step towards the gate.
            if (n == 1420)
            {
                foreach (var receiver in game.Entities.OfType<IX2LogicClockReceiver>())
                    receiver.AlignLogicClock(232);
                game.RNG.UpdateSeed(30170);
            }
            if (n < 1421) continue;
            var player = game.Player;
            if (n < 2535)
            {
                intro.Write(player.Origin.X.RawValue >> 8);
                intro.Write(player.Origin.Y.RawValue >> 8);
                intro.Write((ushort)game.Camera.Left.Floor());
                intro.Write(game.RNG.Value);
                intro.Write(game.Entities.OfType<ILogicClockSource>().Single().LogicCounter);
                if (n < 1745) continue;
            }
            var boss = game.Entities.OfType<CrystalSnail>().Single(s => s.Alive);
            if (n < 2535)
            {
                if (n == 1745) graphics.Verify(g => g.Request(6, 8), Times.Once);
                intro.Write((short)(player.Velocity.X.RawValue >> 8));
                intro.Write((short)(player.Velocity.Y.RawValue >> 8));
                intro.Write((ushort)boss.Origin.X.Floor());
                intro.Write((ushort)boss.Origin.Y.Floor());
                intro.Write((byte)boss.Control.Health);
                continue;
            }
            sample.Write(player.Origin.X.RawValue >> 8);
            sample.Write(player.Origin.Y.RawValue >> 8);
            sample.Write((short)(player.Velocity.X.RawValue >> 8));
            sample.Write((short)(player.Velocity.Y.RawValue >> 8));
            sample.Write((ushort)boss.Origin.X.Floor());
            sample.Write((ushort)boss.Origin.Y.Floor());
            sample.Write((byte)player.Health.Floor());
            sample.Write(game.RNG.Value);
            if (n is 2592 or 2593)
            {
                Assert.Equal(5584 * 256 + 47, player.Origin.X.RawValue >> 8);
                Assert.Equal(n == 2593, player.TakingDamage);
                Assert.Equal(n == 2592 ? 885 : -138, player.Velocity.X.RawValue >> 8);
            }
            if (n is >= 3059 and <= 3102)
                Assert.Equal(5554 * 256 + 85, player.Origin.X.RawValue >> 8);
            if (n is 3563 or 3564) Assert.Equal(n == 3564, player.TakingDamage);
            if (n < 3268) continue;
            if (n >= 3564)
            {
                Assert.False(game.Player.IsCaptured);
                Assert.Equal(n <= 3565, trap.Alive && !trap.MarkedToRemove && trap.Visible);
                if (n == 3565)
                    Assert.Equal(Phase.Retire, trap.Projectile!.State);
                if (n > 3564) continue;
            }
            output.Write((ushort)boss.Origin.X.Floor());
            output.Write((ushort)boss.Origin.Y.Floor());
            output.Write(game.RNG.Value);
            Assert.Equal(n < 3563 ? 8 : 4, player.Health.Floor());
            Assert.Equal(n is >= 3271 and <= 3563, player.IsCaptured);
            if (!player.IsCaptured) continue;
            Assert.Equal((5609, 687), (player.PixelOrigin.X.Floor(), player.PixelOrigin.Y.Floor()));
            var shot = Assert.IsType<CrystalSnailShot>(player.CaptureOwner);
            if (n == 3271)
            {
                trap = shot;
                Assert.Equal((5605, 680), (shot.Origin.X.Floor(), shot.Origin.Y.Floor()));
                continue;
            }
            Assert.Equal(n is >= 3285 and <= 3311 && n % 2 == 1 ? 515 : 512,
                game.ObserveForegroundScroll().Y.Floor());
            int exposed = (n - 3271) switch
            {
                1 => 273, 2 => 462, 3 => 457, 4 => 510, 5 => 454,
                6 or 7 => 2, 8 => 305, 9 => 300, <= 27 => 327,
                290 => 324, 291 => 312, 292 => 287,
                _ => 339
            };
            Assert.Equal(exposed, CheckHeldFrame(game, n - 3271, east: true));
        }
        graphics.Verify(g => g.Request(6, 8), Times.Once);
        Assert.Equal("1c12da8bc7d7c23ac5c4d13788988419c693674d5aac5491adf96ca22e22021e",
            Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(entry.ToArray())));
        Assert.Equal("9cda0026d55ba7a23965f60a5abccb8ac2c3cce61b5c0ebf5f39fde7286cadb6",
            Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(motion.ToArray())));
        Assert.Equal("1575FF03FC4E713E8F910AB263995A0482100970359607CD36E8E2A6492E555D",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(trace.ToArray())));
    }

    [Fact]
    public void CrystalByTheEastWallAfterTheDive()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(6, 3);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        const int capture = 1754;
        for (int t = 0; t <= capture + 265; t++)
        {
            Keys held = t is >= 377 and <= 449 or >= 1257 ? Keys.RIGHT : Keys.NONE;
            if (t is >= 1398 and < 1462) held |= Keys.DASH;
            if (t is >= 1416 and < 1462) held |= Keys.JUMP;
            stage.Tick(held);
            if (t < capture)
            {
                Assert.False(game.Player.IsCaptured);
                continue;
            }
            int age = t - capture;
            if (age == 265)
            {
                Assert.False(game.Player.IsCaptured);
                Assert.True(game.Player.TakingDamage);
                continue;
            }
            var shot = Assert.IsType<CrystalSnailShot>(game.Player.CaptureOwner);
            Assert.Equal((5609, 687), (game.Player.PixelOrigin.X.Floor(), game.Player.PixelOrigin.Y.Floor()));
            if (t == capture)
            {
                Assert.Equal(Phase.Capture, shot.Projectile!.State);
                Assert.Equal((5598, 676), (shot.Origin.X.Floor(), shot.Origin.Y.Floor()));
            }
            else
            {
                Assert.Equal(age is >= 14 and <= 40 && age % 2 == 0 ? 515 : 512,
                    game.ObserveForegroundScroll().Y.Floor());
                // The other shots and the next dive reach X at different
                // times than on the cold-boot route. Measure both layers.
                int scene = CheckHeldFrame(game, age, east: true);
                Assert.Equal(age switch
                {
                    1 => 368, 2 => 474, 3 => 468, 4 => 513, 5 => 507,
                    6 or 7 => 2, 8 => 350, 262 => 335, 263 => 310, 264 => 271,
                    _ => 339
                }, scene);
            }
        }
    }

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

    internal static int CheckHeldFrame(BaseEngine game, int age, bool east = false)
    {
        var (pose, image, crystalPixels, exposed) = age switch
        {
            1 => (7, 51, 208, 368),
            2 or 3 => (8, 51, 85, 474),
            4 or 5 => (9, 51, 30, 525),
            6 or 7 => (10, 51, 1076, 2),
            8 => (11, 51, 502, 350),
            _ => (11, 52, 502, 339)
        };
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
        var camera = game.ObserveForegroundScroll();
        var x = X2IndexedActorPlane.Compose(camera, [body], null);
        var ice = X2IndexedActorPlane.Compose(camera, [shell], null);
        var scene = X2IndexedActorPlane.Compose(camera, draws, null);
        var plane = east ? X2IndexedActorPlane.Compose(camera, [body, shell], null) : scene;
        Assert.Equal(image == 51 ? 548 : 530, x.Count(p => p != 0));
        int visible = 0, covered = 0, inScene = 0;
        for (int i = 0; i < plane.Length; i++)
        {
            if (x[i] != 0 && ice[i] == 0)
            {
                if (plane[i] == x[i]) visible++;
                if (scene[i] == x[i]) inScene++;
            }
            if (ice[i] != 0 && plane[i] == ice[i]) covered++;
        }
        Assert.Equal((exposed, crystalPixels), (visible, covered));
        if (pose == 10)
        {
            int cx = (player.PixelOrigin.X - camera.X).Floor();
            int cy = (player.PixelOrigin.Y - camera.Y).Floor();
            int dark = player.Palette.GetColor(15).ToBgra();
            int Column(int offset) => cx + (player.Direction == Direction.RIGHT ? -1 - offset : offset);
            Assert.Equal(dark, scene[(cy + 12) * 256 + Column(9)]);
            Assert.Equal(dark, scene[(cy + 13) * 256 + Column(10)]);
        }
        return inScene;
    }
}
