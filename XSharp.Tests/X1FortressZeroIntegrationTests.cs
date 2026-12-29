using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1FortressZeroIntegrationTests
{
    [Theory]
    [InlineData(0, 2320, 0x17)]
    [InlineData(3, 1296, 0x18)]
    public void X1FortressZeroSelectsTheVisibleEntranceAndOpensItsScript(ushort point, int y, byte message)
    {
        using var stage = new PackagedStage(originalSlots: true);
        var game = stage.Game;
        Assert.Equal(typeof(FortressZero), game.Content.GetDefaultActorType(OriginalGame.X1, 0x33));
        stage.LoadX1(9, point);
        var markers = game.Entities.OfType<FortressZero>().ToArray();
        Assert.Equal(2, markers.Length);
        var placed = Assert.Single(markers, actor => actor.Origin == new Vector(160, y));
        Assert.False(markers.Single(actor => actor != placed).Alive);
        Assert.Null(FortressZero.Create(game, 1, Vector.NULL_VECTOR));
        bool active = false, reserved = false, positioned = false, held = false, portrait = false, opened = false;
        for (int n = 0; n < 850; n++)
        {
            if (placed.Alive && !placed.MarkedToRemove)
            {
                active = true;
                Assert.Equal(point == 3, placed.VictoryArrival);
                if (game.Player is { Alive: true } player)
                {
                    held |= player.IsEncounterHeldBy(placed);
                    positioned |= player.Origin.X.Floor() == 96;
                }
                else if (!positioned)
                {
                    // Camera admission precedes the normal actor pass. The
                    // marker keeps its coordinates throughout READY.
                    reserved = true;
                    Assert.Equal(new Vector(160, y), placed.Origin);
                    Assert.False(placed.Visible);
                    Assert.Equal(0, placed.Control.Phase);
                }
            }
            else if (active)
                break;
            var face = game.Entities.OfType<IntroDialoguePortrait>().FirstOrDefault(actor => actor.Alive);
            portrait |= face != null;
            var panel = game.Entities.OfType<X1CapsuleDialogueHUD>().FirstOrDefault(actor => actor.Alive);
            if (panel != null)
            {
                Assert.Equal(message, panel.InitialMessageId);
                opened = true;
            }
            stage.Tick(panel != null ? Keys.START : Keys.NONE);
        }
        Assert.True(active && reserved && positioned);
        Assert.True(held);
        Assert.True(portrait && opened);
        Assert.False(placed.Alive && !placed.MarkedToRemove);
        Assert.False(game.Player?.IsEncounterHeldBy(placed) == true);
        Assert.DoesNotContain(game.Entities.OfType<IntroDialoguePortrait>(), face => face.Alive && !face.MarkedToRemove);
    }
}
