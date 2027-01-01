using XSharp.Bosses.X1;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1AirportBoardingStageTests
{
    private static void ReachAircraft(PackagedStage stage, bool reload = false)
    {
        var game = stage.Game;
        if (reload)
            game.LoadLevel(game.GameManager.InitialLevel, 1);
        else
            stage.LoadX1(5, 1);
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        for (int i = 0; i < 120; i++) stage.Tick();
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = (5520, 160);
        var player = game.Player;
        player.Invincible = true;
        player.Origin = (5610, 284);
        player.Velocity = Vector.NULL_VECTOR;
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        game.CompleteGameplaySpawns();
        // Visit the deck marker at 5632 before the two guns at 6086 and 6190.
        for (int i = 0; i <= 480; i += 4)
        {
            game.Camera.LeftTop = (5520 + i, 160);
            player.Origin = (5610 + i, 284);
            stage.Tick();
        }
        Assert.Equal(2, game.Entities.OfType<DeathRogumerCannon>().Count(c => c.Alive));
        Assert.Equal(2, game.Entities.OfType<DeathRogumerCannonShot>().Count(c => c.Alive));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LowerRouteShowsTheLeftCylinderAndXStandsFromTheFirstFold(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        ReachAircraft(stage);
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        var deck = Assert.Single(game.Entities.OfType<EagleBoarding>(), d => d.Alive);
        var player = game.Player;
        player.Origin = (6249, 317);
        player.Velocity = Vector.NULL_VECTOR;
        for (int t = 0; t < 25 && !deck.BoardingStarted; t++) stage.Tick();
        Assert.Equal(EagleBoarding.Step.Folding, deck.Phase);
        Assert.Equal(PlayerState.FALL, player.State);
        for (int visit = 0; visit <= 410; visit++)
        {
            if (visit == 25) game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
            if (visit != 0) stage.Tick();
            if (visit > 0) Assert.Equal(PlayerState.STAND, player.State);
            if (visit <= 227)
                Assert.Equal(visit is < 2 or >= 17, deck.GetPlayerSolidContact(player).BlockingSides == Direction.DOWN);
            Assert.Equal(visit <= 160, deck.Visible);
            if (visit is 0 or 4 or 8 or 12)
            {
                raster.StartActorPlane();
                deck.Render(null!);
                var rgb = raster.Scanout();
                int left = 0, right = 0;
                int pivot = (int)game.WorldVectorToScreen(deck.PixelOrigin, false).X;
                for (int i = 0; i < rgb.Length; i += 3)
                {
                    if ((rgb[i] | rgb[i + 1] | rgb[i + 2]) == 0) continue;
                    if (i / 3 % 256 < pivot) left++;
                    else right++;
                }
                Assert.Equal((visit switch { 0 => 1793, 4 => 1703, 8 => 1631, _ => 1559 }, 501), (left, right));
            }
            Assert.DoesNotContain(game.Entities.OfType<DeathRogumerCannon>(), c => c.Alive && !c.MarkedToRemove);
            Assert.DoesNotContain(game.Entities.OfType<DeathRogumerCannonShot>(), c => c.Alive && !c.MarkedToRemove);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CannonClaimSurvivesCameraReentryAndResetsOnReload(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        ReachAircraft(stage);
        var game = stage.Game;
        var pair = game.Entities.OfType<DeathRogumerCannon>().OrderBy(c => c.Origin.X.Floor()).ToArray();
        Assert.Equal(2, pair.Length);
        pair[0].Break();
        for (int i = 0; i < 6; i++) stage.Tick();
        Assert.False(pair[0].Alive);
        game.Camera.LeftTop = (5520, 160);
        for (int i = 0; i < 12; i++) stage.Tick();
        Assert.True(pair[1].Alive);
        game.Camera.LeftTop = (6000, 160);
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        for (int i = 0; i < 5; i++) stage.Tick();
        Assert.Same(pair[1], Assert.Single(game.Entities.OfType<DeathRogumerCannon>(), c => c.Alive));
        ReachAircraft(stage, reload: true);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UpperGateRetainsItsOpenDoorwayAndClearsTheTwoGuns(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        ReachAircraft(stage);
        var game = stage.Game;
        var gate = Assert.Single(game.Entities.OfType<X1AirportGate>(), a => a.Alive);
        // Keep the incoming fraction. Starting at integer 6138 takes two
        // fewer 116/256-pixel updates to cross the integer exit threshold.
        game.Player.Origin = (6138.75, 239);
        game.Player.Velocity = Vector.NULL_VECTOR;
        stage.Tick();
        Assert.Equal(4, gate.Phase);
        Assert.Equal(1, gate.Layer);
        Assert.Equal((byte)3, gate.OriginalObjectPriority);
        Assert.True(gate.Visible);
        for (int t = 0; t < 52; t++) stage.Tick();
        Assert.Equal(6, gate.Phase);
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        int[] doorway = [365, 378, 378, 367, 380, 392];
        int travel = 0;
        while (gate.Phase == 6 && travel < 80)
        {
            Assert.False(gate.Visible);
            Assert.DoesNotContain(game.Entities.OfType<DeathRogumerCannon>(), c => c.Alive);
            Assert.DoesNotContain(game.Entities.OfType<DeathRogumerCannonShot>(), c => c.Alive);
            for (int i = 0; i < 6; i++)
            {
                var point = gate.PixelOrigin + (i / 3 * 16, (i % 3 - 1) * 16) + Consts.WORLD_OFFSET;
                var tile = game.World.ForegroundLayout.GetMapFrom(point)!;
                Assert.Equal(doorway[i], tile.ID);
                Assert.Equal(0, (int)tile.CollisionData);
                for (int y = 0; y < 2; y++)
                    for (int x = 0; x < 2; x++)
                        Assert.True(tile[y, x].UpLayer);
            }
            stage.Tick();
            travel++;
        }
        Assert.Equal(75, travel);
        Assert.Equal(8, gate.Phase);
        Assert.True(gate.Visible);
        for (int t = 0; t < 84; t++) stage.Tick();
        Assert.False(game.Player.IsEncounterHeldBy(gate));
    }
}
