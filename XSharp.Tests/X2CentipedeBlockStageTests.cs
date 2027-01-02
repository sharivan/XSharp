using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using XSharp.Engine.Entities.Weapons;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CentipedeBlockStageTests
{
    private static void StartRoute(PackagedStage stage, bool allowHeldDash)
    {
        var game = stage.Game;
        stage.LoadX2(5, 1, levelTest: true, variant: StageVariant.Original);
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var player = game.Player;
        game.RNG.UpdateSeed(0x634B);
        // The actors and the wall dust consume the same logic clock and RNG.
        game.AlignX2LogicClock(0);
        player.CapturePhysics(player.Physics with { AllowHeldDashGroundJumps = allowHeldDash });
    }

    private static Keys RouteInput(int t) => t switch
    {
        >= 156 and < 169 => Keys.LEFT,
        >= 400 and < 1720 when t % 20 != 0 => Keys.RIGHT | Keys.JUMP | Keys.DASH,
        >= 36 and < 92 or >= 239 and < 263 or >= 320 and < 2025 => Keys.RIGHT,
        _ => Keys.NONE
    };

    [Theory]
    [InlineData(471, 625)]
    [InlineData(471, 560)]
    [InlineData(540, 625)]
    [InlineData(540, 580)]
    public void ScannerSuspendsTheChargeClockAndSamplesShotOnReturn(int press, int release)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        StartRoute(stage, false);
        var game = stage.Game;
        var player = game.Player;
        for (int t = 0; t <= 625; t++)
        {
            stage.Tick(RouteInput(t) | (t >= press && t < release ? Keys.SHOT : Keys.NONE));
            if (t < 511) continue;
            var state = player.NativeBusterChargeState;
            int counter = press == 471 ? 40 : 0;
            int phase = press == 471 ? 4 : 0;
            if (t >= 619)
            {
                if (release == 625)
                {
                    counter += System.Math.Min(t, 624) - (press == 471 ? 618 : 619);
                    if (press == 540) phase = 2;
                }
                if (t >= release) phase = 0;
            }
            Assert.Equal((t, counter, phase), (t, (int)state.Counter, (int)state.Phase));
            if (phase == 4)
                Assert.Equal((t, t % 2 + 1), (t, (int)state.PaletteTimer));
            var shots = game.Entities.OfType<BusterWeapon>().Where(b => b.Alive && !b.MarkedToRemove);
            if (t == 625 && press == 471 && release == 625)
                Assert.Equal(1, Assert.Single(shots).NativeWeaponIndex);
            else
                Assert.Empty(shots);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CheckpointOneAlarmsFallingBlocksAndScans(bool allowHeldDash)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        StartRoute(stage, allowHeldDash);
        var player = game.Player;
        var dispatcher = game.Entities.OfType<X2ActorDispatcher>().Single();
        using var scanners = new MemoryStream();
        using var scanWriter = new BinaryWriter(scanners);
        using var fractions = new MemoryStream();
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        // Raw pad sequence from test_x2_scanner_route. No actor placements
        // or player corrections are injected after the checkpoint.
        for (int t = 0; t <= 3064; t++)
        {
            stage.Tick(RouteInput(t));
            // Native routine 2, from initialization through the last
            // active visit. Earlier slots can still hold stale positions.
            foreach (var scanner in game.Entities.OfType<TargetingScanner>()
                .Where(s => t <= 1654 && s.Alive && !s.MarkedToRemove && s.Phase >= ScannerPhase.Assemble)
                .OrderBy(s => s.ControllerPriority))
            {
                scanWriter.Write((ushort)t);
                scanWriter.Write((byte)(scanner.ControllerPriority - 100));
                scanWriter.Write((byte)scanner.Station);
                scanWriter.Write((byte)scanner.SearchLevel);
                scanWriter.Write((ushort)scanner.PixelOrigin.X.Floor());
                scanWriter.Write((ushort)scanner.PixelOrigin.Y.Floor());
            }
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
            fractions.WriteByte((byte)(player.Origin.X.RawFracPart >> 8));
            fractions.WriteByte((byte)(player.Origin.Y.RawFracPart >> 8));
            // $0A43 holds its incoming 14 through the entire first scan,
            // including the visit that restores the previous action.
            int protection = t switch
            {
                >= 164 and < 224 => 224 - t,
                >= 466 and < 512 => 526 - t,
                >= 512 and <= 619 => 14,
                >= 620 and < 633 => 633 - t,
                >= 802 and < 862 => 862 - t,
                >= 910 and < 970 => 970 - t,
                >= 1093 and < 1153 => 1153 - t,
                >= 1193 and < 1253 => 1253 - t,
                >= 2954 and < 3014 => 3014 - t,
                >= 3046 => 3106 - t,
                _ => 0
            };
            Assert.Equal((t, protection), (t, player.RemainingInvincibilityFrames));
            if (t == 133) Assert.Equal(15, player.Health.Floor());
            if (t == 403) Assert.Equal((4240, 1484), Assert.Single(blocks));
            if (t == 435) Assert.Equal(14, player.Health.Floor());
            if (t == 447) Assert.Contains((4272, 1727), blocks);
            if (t == 448) Assert.Contains((4208, 1724), blocks);
            if (t == 486) Assert.DoesNotContain(blocks, b => b.X == 4272);
            if (t == 602) Assert.Equal(1, dispatcher.CompletedScans);
            if (t == 618) Assert.Equal(14, player.Health.Floor());
            if (t == 701)
                Assert.Equal("AC101234F1D683EB63010A8008B33E8364A7C623C34FC72AD96523E953C9E031", Digest(buffer));
            if (t == 702)
            {
                Assert.Equal(allowHeldDash ? 4520 : 4518, p.X.Floor());
                Assert.Equal(FixedSingle.FromSubpixels(allowHeldDash ? 885 : 376), player.Velocity.X);
                if (allowHeldDash) return;
            }
            if (t == 1137)
            {
                Assert.Equal(5273, p.X.Floor());
                Assert.True(player.ResolvedWallContactWith(XSharp.Engine.Collision.CollisionData.SOLID));
            }
            if (t == 1138) Assert.Equal(0, player.WalkingResumeUpdatesRemaining);
            if (t == 1162) Assert.Equal(FixedSingle.FromSubpixels(376), player.Velocity.X);
            if (t == 1163)
            {
                Assert.True(player.TakingDamage);
                Assert.Equal(FixedSingle.FromSubpixels(-138), player.Velocity.X);
            }
            if (t == 1195) Assert.Equal(FixedSingle.FromSubpixels(256), player.Velocity.X);
            if (t == 1554) Assert.Equal(1, dispatcher.CompletedScans);
            if (t == 1555) Assert.Equal(2, dispatcher.CompletedScans);
            if (t == 2923) Assert.Equal(6, player.Health.Floor());
            if (t == 3015) Assert.Equal(2, player.Health.Floor());
        }
        Assert.Equal("75D7BA915DF85D8363BBD5DE4BB26FCA2A73516F0C49AC02A98607900E5B74AD", Digest(buffer));
        Assert.Equal("D8C16E46591A66A3410F46BC5D1FA20B5CAB26CD68F079AC7105F369E645104A", Digest(fractions));

        Assert.Equal("4412D1656ADA0411615030DA7C60FFB1C84CA1BF0E55F3D869631DA6EBFE60F5", Digest(scanners));

        static string Digest(MemoryStream data) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data.ToArray()));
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
