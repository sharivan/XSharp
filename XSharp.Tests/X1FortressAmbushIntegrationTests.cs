using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1FortressAmbushIntegrationTests
{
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
        int[] events = [1, 81, 111, 141, 171, 179, 209, 229, 249, 289];
        for (int visit = 1; visit <= 290; visit++)
        {
            stage.Tick(Keys.RIGHT);
            Assert.Equal(visit < 180, game.Player.IsEncounterHeldBy(marker));
            if (visit <= 180) Assert.Equal(x, game.Player.Origin.X);
            Assert.Equal(System.Math.Max(0, 180 - visit), marker.Control.HoldTime);
            Assert.Equal(events.Count(v => v <= visit), marker.Control.EventIndex);
            Assert.Equal(visit < 290 ? 2 : 4, marker.Control.Phase);
        }
        Assert.True(game.Player.Origin.X > x);
        stage.Tick(Keys.RIGHT);
        Assert.False(marker.Alive && !marker.MarkedToRemove);
        Assert.False(game.Player.IsEncounterHeldBy(marker));
        Assert.Equal(0, X1FortressEncounter.For(game).Progress);
    }
}
