using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1FortressAmbushIntegrationTests
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void X1FortressCorridorCameraFollowsXAfterTheSecondDoor(bool slots, bool broken)
    {
        using var stage = new PackagedStage(originalSlots: slots);
        var game = stage.Game;
        stage.LoadX1(9, 1);
        var corridor = Assert.Single(game.Entities.OfType<X1FortressCorridor>());
        Assert.Equal(new Vector(2688, 1392), corridor.Origin);
        bool waiting = false, released = false;
        for (int i = 0; i < 1800; i++)
        {
            // Walk through the first door, then wall-kick up to the higher door.
            stage.Tick(Keys.RIGHT | (i >= 880 && i % 50 < 24 ? Keys.JUMP : Keys.NONE));
            if (game.Player is not { Alive: true } player || player.CrossingBossDoor || player.PixelOrigin.X < 2600)
                continue;
            Assert.Equal(2560, game.CameraConstraintsBox.Left.Floor());
            if (player.PixelOrigin.X < 2688)
            {
                Assert.True(corridor.Alive);
                Assert.Equal(2816, game.CameraConstraintsBox.Right.Floor());
                if (broken)
                {
                    if (!waiting)
                        X1FortressEncounter.For(game).BreakArmor();
                    else
                        Assert.Equal(10, game.ObjectTile);
                }
                waiting = true;
            }
            else
            {
                Assert.Equal(4096, game.CameraConstraintsBox.Right.Floor());
                released = true;
                if (player.PixelOrigin.X >= 2864) break;
            }
        }
        Assert.True(waiting && released);
        Assert.False(corridor.Alive && !corridor.MarkedToRemove);
        Assert.True(game.Player.PixelOrigin.X >= 2864);
        Assert.True(game.Camera.Left > 2560);
    }

    [Fact]
    public void X1FortressAmbushWaitsForTheFirstDoorAndOutlastsItsPlayerHold()
    {
        using var stage = new PackagedStage(originalSlots: true);
        var game = stage.Game;
        stage.LoadX1(9, 1);
        Assert.Equal(typeof(FortressAmbush), game.Content.GetDefaultActorType(OriginalGame.X1, 0x66));
        var marker = Assert.Single(game.Entities.OfType<FortressAmbush>());
        Assert.Equal(new Vector(2432, 1424), marker.Origin);
        Assert.Null(FortressAmbush.Create(game, 0, Vector.NULL_VECTOR));
        Assert.Null(FortressAmbush.Create(game, 8, Vector.NULL_VECTOR));
        bool crossed = false, started = false, entered = false;
        for (int i = 0; i < 850; i++)
        {
            stage.Tick(Keys.RIGHT);
            if (game.Player is not { Alive: true } player) continue;
            if (player.CrossingBossDoor)
            {
                crossed = true;
                Assert.False(player.IsEncounterHeldBy(marker));
                continue;
            }
            if (marker.Control is not { Phase: 2 } control) continue;
            Assert.True(crossed);
            Assert.InRange(marker.CameraEventSlotAddress, 0x0E68, 0x11E8);
            Assert.Equal(6, control.Action);
            Assert.False(marker.Visible);
            if (control.Step == 0)
            {
                Assert.Equal(2176, marker.Origin.X.Floor());
                Assert.Equal(1280, marker.Origin.Y.Floor());
                Assert.False(player.IsEncounterHeldBy(marker));
                started = true;
                continue;
            }
            Assert.True(player.IsEncounterHeldBy(marker));
            Assert.Equal(2683, marker.Origin.X.Floor());
            Assert.Equal(180, control.HoldTime);
            Assert.Equal(0, control.EventIndex);
            if (control.Step != 4) continue;
            Assert.True(player.Origin.X.Floor() >= 2304);
            entered = true;
            break;
        }
        Assert.True(started && entered);
        var x = game.Player.Origin.X;
        var commands = new List<(int Visit, byte Id)>();
        int elapsed = 0;
        game.NativeSoundRequested += request =>
        {
            if (request.Source == typeof(FortressAmbush).FullName)
            {
                Assert.Equal(OriginalGame.X1, request.Game);
                Assert.Equal("Common", request.Context);
                commands.Add((elapsed, request.Command));
            }
        };
        var gains = new List<float>();
        int[] events = [1, 81, 111, 141, 171, 179, 209, 229, 249, 289];
        for (int visit = 1; visit <= 290; visit++)
        {
            elapsed = visit;
            stage.Tick(Keys.RIGHT);
            if ((object)marker is IStageMusicEffect effect) gains.Add(effect.StageMusicGain);
            Assert.Equal(visit < 180, game.Player.IsEncounterHeldBy(marker));
            if (visit <= 180) Assert.Equal(x, game.Player.Origin.X);
            Assert.Equal(System.Math.Max(0, 180 - visit), marker.Control.HoldTime);
            Assert.Equal(events.Count(v => v <= visit), marker.Control.EventIndex);
            Assert.Equal(visit < 290 ? 2 : 4, marker.Control.Phase);
        }
        Assert.Equal(new (int, byte)[] {
            (1, 3), (81, 2), (111, 19), (141, 59), (171, 60),
            (179, 9), (209, 57), (229, 58), (249, 57), (289, 42)
        }, commands);
        Assert.Equal(290, gains.Count);
        Assert.True(gains[0] > gains[60] && gains[60] > 0);
        Assert.Equal(0f, gains[130]);
        Assert.True(game.Player.Origin.X > x);
        stage.Tick(Keys.RIGHT);
        Assert.False(marker.Alive && !marker.MarkedToRemove);
        Assert.False(game.Player.IsEncounterHeldBy(marker));
        Assert.Equal(0, X1FortressEncounter.For(game).Progress);
    }
}
