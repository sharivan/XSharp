using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1AxeMaxReleaseTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FirstPileRetiresOnTheCameraEdgeAndKeepsItsProjectilePassOnReturn(bool retreat)
    {
        using var stage = new PackagedStage(originalSlots: true);
        var game = stage.Game;
        stage.LoadX1(2, 0);
        for (int i = 0; i < 600 && !game.Entities.OfType<AxeMax>().Any(actor => actor.Spawning); i++)
            stage.Tick(Keys.RIGHT);
        var actor = Assert.Single(game.Entities.OfType<AxeMax>(), candidate => candidate.Spawning);
        Assert.Equal(0xEE8, actor.CameraEventSlotAddress);
        Assert.Equal(new Vector(440, 666), actor.PixelOrigin);
        Assert.Equal(289, game.Player.PixelOrigin.X.Floor());
        if (retreat)
        {
            // Leave after both projectile records have initialized. First
            // retain the body at X + 320, then leave the retention window.
            for (int age = 1; age <= 65; age++)
            {
                stage.Tick(age < 3 ? Keys.NONE : age <= 34 ? Keys.LEFT : Keys.RIGHT);
                if (age == 31)
                {
                    Assert.Equal(120, game.Camera.Left.Floor());
                    Assert.True(actor.Alive);
                }
                if (age is >= 32 and < 65)
                {
                    if (age == 32) Assert.Equal(118, game.Camera.Left.Floor());
                    Assert.False(actor.Alive || actor.Spawning);
                    Assert.DoesNotContain(game.Entities.OfType<AxeMaxTrunk>(), log => log.Alive || log.Spawning);
                }
            }
            Assert.True(actor.Spawning);
            Assert.Equal(0xEE8, actor.CameraEventSlotAddress);
        }

        CheckThrows(stage, actor, 440, 666, retreat ? 68 : 134, true);
        if (!retreat)
        {
            Assert.Equal(new Vector(251, 617), game.Player.PixelOrigin);
            Assert.Equal(123, game.Camera.Left.Floor());
        }
    }

    [Theory]
    [InlineData(524, 655, 16, 545, 696, 585, 134)]
    [InlineData(795, 607, 6, 801, 944, 663, 104)]
    public void LaterColumnsKeepTheSameLogOrderAfterAnIndependentApproach(
        int start, int floor, int count, int entered, int x, int y, int length)
    {
        using var stage = new PackagedStage(originalSlots: true);
        var game = stage.Game;
        stage.LoadX1(2, 0);
        for (int i = 0; i < 600 && game.Player is not { Alive: true, InputLocked: false, State: PlayerState.STAND }; i++)
            stage.Tick(Keys.RIGHT);
        for (int i = 0; i < 3; i++) stage.Tick(Keys.RIGHT);
        Assert.Equal(PlayerState.PRE_WALK, game.Player.State);
        Assert.Equal(new Vector(130, 671), game.Player.PixelOrigin);

        // Match the independent approach supplied to the original scheduler.
        // Suppress just the columns skipped by moving the initial viewport.
        game.Player.Origin = (start, floor);
        game.Camera.SetOrigin((start, 640), false);
        game.Camera.RestoreX1Follow(0, game.CameraConstraintsBox.Right.Floor() - 256,
            start, new Vector(start - 128, 512), (512, 512, floor));
        foreach (var scanner in game.Entities.OfType<CameraEventSpawner>())
            scanner.RestartScan(_ => false);
        for (int i = 1; i < count; i++) stage.Tick(Keys.RIGHT);
        Assert.Equal(entered - 2, game.Player.PixelOrigin.X.Floor());
        Assert.Equal(entered - 130, game.Camera.Left.Floor());
        Assert.DoesNotContain(game.Entities.OfType<AxeMax>(), actor => actor.Alive || actor.Spawning);
        stage.Tick(Keys.RIGHT);
        Assert.Equal(new Vector(entered, floor), game.Player.PixelOrigin);
        Assert.Equal(entered - 128, game.Camera.Left.Floor());
        var actor = Assert.Single(game.Entities.OfType<AxeMax>(), candidate => candidate.Spawning);
        Assert.Equal(0xE68, actor.CameraEventSlotAddress);
        Assert.Equal(new Vector(x, y), actor.PixelOrigin);
        if (x == 696)
            Assert.Contains(game.Entities, entity => entity.Spawning && entity.CameraEventSlotAddress == 0xEA8);
        CheckThrows(stage, actor, x, y, length, false);
    }

    private static void CheckThrows(PackagedStage stage, AxeMax actor, int x, int y, int length, bool avoid)
    {
        stage.Tick();
        var pile = actor.TrunkBase;
        Assert.Equal(0x1428, pile.CameraEventSlotAddress);
        Assert.Equal(2, pile.TrunkPile.Count);
        var lower = pile.TrunkPile[0].Target;
        var upper = pile.TrunkPile[1].Target;
        Assert.Equal((0x1468, 0x14A8), ((int)lower.CameraEventSlotAddress, (int)upper.CameraEventSlotAddress));
        Assert.True(lower.Spawning && upper.Spawning);
        int[] distance = [0, 0, 0, 1, 2, 3, 5, 7, 9, 11, 13, 16];
        for (int age = 2; age <= length; age++)
        {
            Keys keys = avoid && age is >= 91 and < 120 ? Keys.LEFT : Keys.NONE;
            if (avoid && age >= 113) keys |= Keys.JUMP;
            stage.Tick(keys);
            var control = actor.Lumberjack.OriginalControl;
            var expected = age switch
            {
                < 31 => (2, 0, 31 - age),
                31 => (4, 0, 0),
                < 67 => (4, 2, 67 - age),
                < 96 => (4, 4, 0),
                96 => (4, 6, 0),
                < 132 => (4, 8, 132 - age),
                _ => (4, 10, 0)
            };
            Assert.Equal(expected, ((int)control.Phase, (int)control.Subphase, (int)control.Timer));
            Assert.Equal(new Vector(x + 32, y - 14), actor.Lumberjack.PixelOrigin);
            if (age < 67)
            {
                Assert.Equal(new Vector(x, y - 16), lower.PixelOrigin);
                Assert.Equal(new Vector(x, y - 32), upper.PixelOrigin);
                Assert.True(lower.Idle && upper.Idle);
            }
            if (age is 67 or 68)
            {
                Assert.True(lower.Thrown);
                Assert.Equal(new Vector(age == 67 ? x : x - 3, y - 16), lower.PixelOrigin);
                Assert.Equal(age == 67 ? 1 : 0, upper.TrunkIndex);
            }
            if (age is >= 68 and <= 79)
            {
                Assert.Equal(age < 79, upper.Settling);
                Assert.Equal(new Vector(x, y - 32 + distance[age - 68]), upper.PixelOrigin);
            }
            if (age is 132 or 133)
            {
                Assert.True(upper.Thrown);
                Assert.Equal(new Vector(age == 132 ? x : x - 3, y - 16), upper.PixelOrigin);
            }
        }
    }
}
