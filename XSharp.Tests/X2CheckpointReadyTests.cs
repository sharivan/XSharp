using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CheckpointReadyTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OstrichUndergroundCheckpointTracksTheCameraAfterEntryAndReload(bool reload)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(7, 2);
        var game = stage.Game;
        if (reload)
        {
            for (int t = 0; t < 330; t++) stage.Tick();
            game.ReloadLevel();
        }
        for (int t = 0; t < 330; t++) stage.Tick();
        var follow = Assert.IsType<BackgroundFollow>(BackgroundLayout.FindScroll());
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
        Assert.Equal(new Vector(2856, 2318), follow.BackgroundCameraPosition);
        for (int t = 0; t < 45; t++)
        {
            stage.Tick(Keys.RIGHT);
            Assert.Equal(game.Camera.LeftTop.Scale(0.5f).RoundToFloor(), follow.BackgroundCameraPosition);
        }

        // Beyond the pit, the fixed outdoor page would show through the open wall.
        game.Camera.FocusOn = null;
        game.Camera.StopMoving();
        game.Player.Origin = (6480, 4687);
        game.Camera.SetOrigin((6480, 4748), false);
        game.Camera.FocusOn = game.Player;
        for (int t = 0; t < 40; t++) stage.Tick();
        Assert.Equal(new Vector(3176, 2318), follow.BackgroundCameraPosition);
    }

    [Fact]
    public void CrabBreathUsesTheIntegratedPositionBeforeTheFloorResponse()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(3, 1);
        for (int t = 0; t <= 288; t++) stage.Tick();
        var p = stage.Game.Player;
        Assert.Equal(1112, p.Origin.Y.Floor());
        p.RestoreX2Breath(59);
        stage.Tick();
        Assert.Equal(1119, p.Origin.Y.Floor());
        var bubble = Assert.Single(stage.Game.Entities.OfType<X3WaterSplash>(), e => e.Selector == 3);
        // $08:C141 reads 1120, then $08:D261 corrects the player down to 1119.
        Assert.Equal(FixedSingle.FromSubpixels((1120 - 6) * 256 - 320), bubble.Origin.Y);
        Assert.Equal(1, bubble.BreathPhase);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CrabCheckpointCountsTheFirstWetVisitAfterTheBeamCrossesTheSurface(bool limited)
    {
        // The X2 CPU dispatches $08:C12D before committing the next
        // tile flag. The PKG visit 277 publishes wet=1 with timer zero.
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        stage.LoadX2(3, 1);
        var game = stage.Game;
        game.HealthCapacity = 18;
        game.RNG.UpdateSeed(45320);
        for (int t = 0; t <= 338; t++)
        {
            stage.Tick();
            var player = game.Player;
            if (t is >= 276 and <= 278)
            {
                Assert.Equal(PlayerState.SPAWN, player.State);
                Assert.Equal((368, 1024 + 8 * (t - 277)), (player.Origin.X.Floor(), player.Origin.Y.Floor()));
                Assert.Equal(8, player.Velocity.Y.Floor());
                Assert.Equal(t >= 277, player.WorldCollider.Underwater);
            }
            if (t < 336) continue;
            var bubbles = game.Entities.OfType<X3WaterSplash>().Where(e => e.Selector == 3);
            if (t == 336)
            {
                Assert.Empty(bubbles);
                continue;
            }
            var bubble = Assert.Single(bubbles);
            Assert.Equal(t - 336, bubble.BreathPhase);
            Assert.Equal(375, bubble.Origin.X.Floor());
            Assert.Equal(FixedSingle.FromSubpixels(1113 * 256 - 320 * (t - 336)), bubble.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(-320), bubble.Velocity.Y);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MothCheckpointAdvancesTheSmallEffectDuringHiddenReadyAndStationaryTeleport(bool limited)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(1, 1);
        var game = stage.Game;
        game.Camera.X2RetryClock = 33;
        game.RNG.UpdateSeed(0xC236);
        using var visits = new MemoryStream();
        using var trace = new BinaryWriter(visits);
        for (int tick = 0; tick <= 305; tick++)
        {
            stage.Tick();
            if (tick < 106) continue;

            // The first movement is producer 1246. Allocation at 1079
            // precedes 164 READY visits and the two stationary visits.
            int producer = tick + 972;
            Assert.Equal(producer is >= 1079 and <= 1245, game.ReadyHUD?.Alive == true);
            Assert.Equal(producer is >= 1113 and <= 1242, game.ReadyHUD is { Alive: true, Visible: true });
            if (producer >= 1079)
                Assert.Equal(System.Math.Min(15, 1 + (producer - 1079) / 2), game.GameplayBrightness);
            Assert.Equal(producer == 1245, game.Player.Spawning);
            Assert.Equal(producer >= 1246, game.Player.Alive);
            if (producer <= 1246 || producer == 1277)
                Assert.Equal(producer switch
                {
                    <= 1243 => 0xC236,
                    1244 => 0x467C,
                    1245 => 0xD34F,
                    1246 => 0x79C8,
                    _ => 0x8043
                }, (int)game.RNG.Value);

            var glass = Assert.Single(game.Entities.OfType<PaletteAnimation>(),
                p => p.Alive && p.Program == "animations/palette-1E.json");
            Assert.Equal(limited ? 0x1818 : 0, (int)glass.CameraEventSlotAddress);
            if (producer is >= 1079 and <= 1245)
            {
                var opening = game.ReadyHUD!.X2Opening.GetValueOrDefault();
                if (limited)
                    Assert.Equal(33 + System.Math.Max(0, producer - 1243), (int)ILogicClockSource.GetTick(game.Camera));
                trace.Write((byte)game.GameplayBrightness);
                trace.Write(game.RNG.Value);
                trace.Write((ushort)opening.Script);
                trace.Write((byte)opening.Ticks);
                trace.Write((byte)opening.DisplayDelay);
                trace.Write((byte)opening.Image);
                trace.Write(game.ReadyHUD.Visible);
                trace.Write((byte)glass.Remaining);
                for (int i = 71; i <= 77; i++)
                {
                    var color = game.World.ForegroundLayout.Palette.GetColor(i);
                    trace.Write((ushort)((color.R >> 3) | (color.G >> 3) << 5 | (color.B >> 3) << 10));
                }
            }

            int age = producer - 1081;
            int expected = age < 0 ? 0 : age / 8 % 2;
            Assert.Equal(expected, glass.AnimationFrame);
            Assert.Equal(age < 0 ? 0 : 8 - age % 8, glass.Remaining);
            if (age < 0) continue;
            Assert.Equal(expected == 0 ? 0xFFE0E8E0u : 0xFFC8D8C0u,
                unchecked((uint)game.World.ForegroundLayout.Palette.GetColor(71).ToBgra()));
        }
        // linux_x2_pararoid_floor.opening_trace, X2 US.
        Assert.Equal("CDD244738AB4CBFE5A446D78800050FB9C95874D42A9195ABBBB6E79E78A7EFF",
            Convert.ToHexString(SHA256.HashData(visits.ToArray())));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    public void NormalX2StagesShareTheBannerAndTheFirstMovingPlayerVisit(int number)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(number, 0);
        var game = stage.Game;
        for (int tick = 0; tick <= 274; tick++)
        {
            stage.Tick();
            if (tick < 107)
            {
                Assert.True(game.SpawningBlackScreen);
                Assert.Null(game.ReadyHUD);
                continue;
            }
            Assert.False(game.SpawningBlackScreen);
            Assert.Equal(tick < 274, game.ReadyHUD?.Alive == true);
            Assert.Equal(tick is >= 141 and <= 270, game.ReadyHUD is { Alive: true, Visible: true });
            if (tick <= 271)
                Assert.Equal(271 - tick, game.ReadyHUD!.X2Opening!.Value.Remaining);
            Assert.Equal(tick == 273, game.Player.Spawning);
            Assert.Equal(tick == 274, game.Player.Alive);
        }
    }
}
