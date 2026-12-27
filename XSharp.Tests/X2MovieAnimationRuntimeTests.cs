using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static JsonElement MoviePlayerScript(PlayerWeaponController controller) =>
        JsonSerializer.SerializeToElement(((IMovieActorSource)controller).DescribeMovieActor(controller),
            JsonSerializerOptions.Web).GetProperty("x2PlayerAnimation");

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2MovieAnimationConsumesTheLastAcceptedInputExactlyOnce(bool empty)
    {
        var player = PrepareX2Launch(BaseEngine.StrikeChainWeaponId);
        player.SetStandState();
        PlayerWeaponController controller = engine.Entities.Create<PlayerWeaponController>();
        controller.StartMovieAnimationTrace(IdleX2MovieAnimation());
        engine.Demo.StartInputPlayback(new DemoMovie(empty ? Array.Empty<Keys>() : new[] { Keys.NONE }));
        Assert.Equal(!empty, engine.Demo.TryResolveInput(Keys.NONE, out _));
        Assert.Equal(DemoMode.Completed, engine.Demo.Mode);
        controller.BeforePlayerUpdate(player);
        controller.AfterPlayerMotion(player);
        var final = MoviePlayerScript(controller);
        Assert.Equal(empty ? 0 : 1, final.GetProperty("updates").GetInt32());
        Assert.Equal(empty ? 4 : 3, final.GetProperty("timer").GetInt32());

        Assert.False(engine.Demo.TryResolveInput(Keys.NONE, out _));
        controller.BeforePlayerUpdate(player);
        controller.AfterPlayerMotion(player);
        Assert.Equal(final.GetRawText(), MoviePlayerScript(controller).GetRawText());
        engine.Demo.StopPlayback();
        controller.StopMovieAnimationTrace();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2MovieAnimationStrikeChainRenewsTheCurrentPhaseWithoutAnotherLaunch(bool charged)
    {
        var player = PrepareX2Launch(BaseEngine.StrikeChainWeaponId);
        player.Fall();
        player.ClearFloorContact();
        PlayerWeaponController controller = engine.Entities.Create<PlayerWeaponController>();
        controller.StartMovieAnimationTrace(IdleX2MovieAnimation());
        engine.Demo.StartInputPlayback(new DemoMovie(Enumerable.Repeat(Keys.NONE, 24)));
        JsonElement Step()
        {
            controller.BeforePlayerUpdate(player);
            controller.AfterPlayerMotion(player);
            return MoviePlayerScript(controller);
        }

        Assert.Equal(3, Step().GetProperty("timer").GetInt32());
        controller.BeforePlayerUpdate(player);
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var hook = Assert.Single(engine.Entities.OfType<X2StrikeChainWeapon>());
        controller.AfterPlayerMotion(player);
        var launch = MoviePlayerScript(controller);
        Assert.True(hook.Spawning);
        Assert.Equal(8, Assert.Single(launch.GetProperty("shots").EnumerateArray()).GetInt32());
        Assert.Equal(0xA5D3, launch.GetProperty("scriptAddress").GetInt32());
        Assert.Equal(2, launch.GetProperty("timer").GetInt32());
        Assert.Equal(34, launch.GetProperty("frameFlags").GetInt32());
        Assert.NotEmpty(launch.GetProperty("transfers").EnumerateArray());

        hook.NotifySpawn();
        hook.PostSpawn();
        var repeat = Step();
        Assert.Empty(repeat.GetProperty("shots").EnumerateArray());
        Assert.Empty(repeat.GetProperty("transfers").EnumerateArray());
        Assert.Equal(1, repeat.GetProperty("timer").GetInt32());
        Assert.Equal(34 | 128, repeat.GetProperty("frameFlags").GetInt32());
        Assert.Equal(35, Step().GetProperty("frameFlags").GetInt32());
        Assert.Equal(35 | 128, Step().GetProperty("frameFlags").GetInt32());
        hook.Kill();

        // The previous tail already consumed one of the 16 firing ticks.
        for (int i = 0; i < 15; i++)
            Assert.InRange(Step().GetProperty("cachedFrame").GetInt32(), 35, 36);
        var released = Step();
        Assert.Equal(27, released.GetProperty("cachedFrame").GetInt32());
        Assert.Equal(0xA530, released.GetProperty("scriptAddress").GetInt32());
        engine.Demo.StopPlayback();
        controller.StopMovieAnimationTrace();
    }

    [Fact]
    public void X2MovieAnimationImmediateWallKickRunsTheFirstSlideCellBeforeTakeoff()
    {
        var control = new X2PlayerAnimationControl();
        control.ImportInitialState(IdleX2MovieAnimation());
        control.Step(new(PlayerState.FALL, PlayerState.FALL, 1, 1, true, false, false, 0, false));
        control.Step(new(PlayerState.FALL, PlayerState.WALL_SLIDE, 1, 1, true, false, false, 0, false));
        Assert.Equal(new X2PlayerAnimationState(2, 0, 25, 0xA52A), control.State);
        control.Step(new(PlayerState.WALL_SLIDE, PlayerState.WALL_JUMP, 1, 0, false, false, true, 1, false));
        Assert.Equal(new X2PlayerAnimationState(5, 0, 39, 0xA5F6), control.State);
        Assert.Equal(39, control.CachedFrame);
        Assert.NotEmpty(control.LastTransfers);
        control.Step(new(PlayerState.WALL_JUMP, PlayerState.WALL_JUMP, 0, -5, true, false, true, 2, false));
        Assert.Equal(new X2PlayerAnimationState(3, 0, 42, 0xA5EE), control.State);
        Assert.Equal(42, control.CachedFrame);
    }
}
