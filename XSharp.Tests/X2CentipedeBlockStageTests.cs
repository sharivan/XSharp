using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CentipedeBlockStageTests
{
    [Fact]
    public void CheckpointOneAlarmsFallingBlocksAndScans()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        stage.LoadX2(5, 1, levelTest: true, variant: StageVariant.Original);
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var player = game.Player;
        var dispatcher = game.Entities.OfType<X2ActorDispatcher>().Single();
        game.RNG.UpdateSeed(0x634B);
        dispatcher.AlignLogicClock(0);
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        // Raw pad sequence from test_x2_scanner_route. No actor placements
        // or player corrections are injected after the checkpoint.
        for (int t = 0; t < 702; t++)
        {
            var input = t switch
            {
                >= 156 and < 169 => Keys.LEFT,
                >= 400 and < 1720 when t % 20 != 0 => Keys.RIGHT | Keys.JUMP | Keys.DASH,
                >= 36 and < 92 or >= 239 and < 263 or >= 320 and < 2025 => Keys.RIGHT,
                _ => Keys.NONE
            };
            stage.Tick(input);
            var p = player.Origin.RoundToFloor();
            if (t < 36) continue;
            var blocks = game.Entities.OfType<CentipedeBlock>()
                .Where(b => b.Alive && !b.MarkedToRemove)
                .Select(b => (X: b.PixelOrigin.X.Floor(), Y: b.PixelOrigin.Y.Floor())).Order().ToArray();
            writer.Write((ushort)p.X.Floor());
            writer.Write((ushort)p.Y.Floor());
            writer.Write((ushort)game.Camera.Left.Floor());
            writer.Write((ushort)game.Camera.Top.Floor());
            writer.Write(game.RNG.Value);
            writer.Write((byte)player.Health.Floor());
            writer.Write(dispatcher.CompletedScans);
            writer.Write((byte)BleckerSpotlight.AlarmCount(game));
            writer.Write(dispatcher.CurrentLogicCounter);
            writer.Write((byte)blocks.Length);
            foreach (var block in blocks)
            {
                writer.Write((ushort)block.X);
                writer.Write((ushort)block.Y);
            }
            if (t == 133) Assert.Equal(15, player.Health.Floor());
            if (t == 403) Assert.Equal((4240, 1484), Assert.Single(blocks));
            if (t == 435) Assert.Equal(14, player.Health.Floor());
            if (t == 447) Assert.Contains((4272, 1727), blocks);
            if (t == 448) Assert.Contains((4208, 1724), blocks);
            if (t == 486) Assert.DoesNotContain(blocks, b => b.X == 4272);
            if (t == 602) Assert.Equal(1, dispatcher.CompletedScans);
            if (t == 618) Assert.Equal(14, player.Health.Floor());
        }
        Assert.Equal("AC101234F1D683EB63010A8008B33E8364A7C623C34FC72AD96523E953C9E031", Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(buffer.ToArray())));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MarkerSurvivesDescentAndBlocksWriteTheShaft(bool limited)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        stage.LoadX2(5, 1, levelTest: true, variant: StageVariant.Original);
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var source = Assert.Single(game.Entities.OfType<CentipedeBlockSource>());
        Assert.Equal(3960, source.Origin.X.Floor());
        Assert.Equal(400, source.Origin.Y.Floor());
        Assert.True(source.Alive);
        var player = game.Player;
        player.NoClip = true;
        player.Invincible = true;
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = (4096, 1536);
        player.Origin = (4160, 1664);
        player.Velocity = Vector.NULL_VECTOR;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        var map = game.World.ForegroundLayout;
        var cells = new HashSet<int>();
        var poses = new HashSet<int>();
        var seen = new Dictionary<int, int>();
        int[] counts = [1000, 932, 794, 972, 1020];
        for (int t = 0; t < 200; t++)
        {
            stage.Tick();
            Assert.True(source.Alive);
            foreach (var block in game.Entities.OfType<CentipedeBlock>().Where(b => b.Alive && !b.MarkedToRemove))
            {
                int x = block.PixelOrigin.X.Floor(), y = block.PixelOrigin.Y.Floor();
                Assert.InRange(x, 4176, 5328);
                Assert.Equal(16, x & 31);
                if (block.Visible && x <= 4336 && y is >= 1552 and <= 1744)
                {
                    int pose = block.CurrentAnimation.CurrentFrame;
                    if (poses.Add(pose))
                    {
                        raster.StartActorPlane();
                        block.Render(null!);
                        var bytes = raster.Scanout();
                        int pixels = 0;
                        for (int i = 0; i < bytes.Length; i += 3)
                            if ((bytes[i] | bytes[i + 1] | bytes[i + 2]) != 0) pixels++;
                        Assert.Equal(counts[pose], pixels);
                    }
                }
                if (block.CurrentAnimation.CurrentFrame == 4 && y == 1727)
                {
                    if (!seen.TryAdd(x, t) && seen[x] + 1 == t)
                    {
                        // This descent skips the four alarms of the CPU route.
                        // Compare each admitted column with its own source.
                        var upper = map.GetMapFrom((x - 8, y - 8 + 512));
                        Assert.NotSame(game.ResolveLevelMap("ForegroundTilemap", 0), upper);
                        Assert.Same(upper, map.GetMapFrom((x - 8, y - 8)));
                        Assert.Same(map.GetMapFrom((x + 8, y + 8 + 512)), map.GetMapFrom((x + 8, y + 8)));
                        cells.Add(x);
                    }
                }
            }
            if (cells.Count == 6 && poses.Count == 5) break;
        }
        Assert.Equal(5, poses.Count);
        Assert.Equal(6, cells.Count);
        player.Origin = (5336, 1664);
        stage.Tick();
        stage.Tick();
        Assert.False(source.Alive);
        Assert.DoesNotContain(game.Entities.OfType<CentipedeBlock>(), b => b.Alive);
    }

    [Fact]
    public void FinalRouteDoesNotLoadTheShaftSource()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(5, 0, levelTest: true, variant: StageVariant.X2Final);
        Assert.Empty(stage.Game.Entities.OfType<CentipedeBlockSource>());
    }
}
