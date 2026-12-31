using Moq;
using XSharp.Engine;
using XSharp.Enemies.X3;
using Xunit;

namespace XSharp.Tests;

public sealed class X3IntroLifeTests
{
    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 12)]
    public void TheMeterWaitsForZeroToLeaveAndDoesNotWaitForTheBanner(bool slots, int delay)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX3(0, 0);
        var game = stage.Game;
        var calls = Mock.Get(game).Invocations;
        var seen = new HashSet<X3IntroControl.Phase>();
        int visible = 0;
        for (int visit = 0; visit < 2350; visit++)
        {
            var prior = game.Entities.OfType<X3IntroScene>().SingleOrDefault()?.Flight;
            bool talk = prior?.Partner.State == X3IntroPartner.Phase.Talk;
            stage.Tick(talk && delay-- <= 0 ? Keys.SHOT : Keys.NONE);
            if (game.Player?.Alive != true || game.HP?.Alive != true) continue;
            var flight = Assert.Single(game.Entities.OfType<X3IntroScene>()).Flight!;
            seen.Add(flight.State);
            bool shouldDraw = flight.State is X3IntroControl.Phase.Reload
                or X3IntroControl.Phase.Return or X3IntroControl.Phase.Done;
            calls.Clear();
            game.HP.Render(game);
            bool drawn = calls.Any(c => c.Method.Name == nameof(BaseEngine.RenderSprite));
            Assert.True(shouldDraw == drawn, $"Meter={drawn} in {flight.State}, partner={flight.Partner.State} at {visit}");
            if (drawn) visible++;
            if (flight.State == X3IntroControl.Phase.Done) break;
        }
        Assert.Contains(X3IntroControl.Phase.Partner, seen);
        Assert.Contains(X3IntroControl.Phase.Done, seen);
        Assert.Equal(220 + 2, visible);
    }

    [Fact]
    public void CheckpointOneAlreadyHasTheMeter()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX3(0, 1);
        var game = stage.Game;
        for (int i = 0; i < 350 && game.HP?.Alive != true; i++) stage.Tick();
        Assert.True(game.HP.Alive);
        var calls = Mock.Get(game).Invocations;
        calls.Clear();
        game.HP.Render(game);
        Assert.Contains(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
    }
}
