using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1CapsuleOwnerShowsOnlyTheQueuedOrSelectedControlSource()
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.X1Strict;
        var player = StandingPlayer(engine.PlayerPhysics, Keys.NONE);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X1CapsulePlayerScene).AssemblyQualifiedName!] = new(typeof(X1CapsulePlayerScene)) { Called = true };
        var scene = engine.Entities.Create<X1CapsulePlayerScene>(new { PlayerOwner = player }).Target;
        string? Dispatch() => MovieSceneTrace.X1CapsuleDispatch(engine, player);
        Assert.Null(Dispatch());
        scene.Spawn();
        Assert.Equal("Queued", Dispatch());
        Assert.Equal(PlayerState.CAPSULE_WAIT_REQUEST, player.State);
        Assert.False(scene.ControlsPlayer(player));
        Assert.Null(MovieSceneTrace.SelectedX1CapsulePose(engine, player));
        scene.NotifySpawn();
        scene.PostSpawn();
        Assert.Equal("Pending", Dispatch());
        Assert.Equal(PlayerState.CAPSULE_WAIT_REQUEST, player.State);
        player.Tick(Keys.NONE, true);
        Assert.Equal("Grounded", Dispatch());
        Assert.Equal(PlayerState.CAPSULE_WAIT, player.State);
        Assert.Null(MovieSceneTrace.SelectedX1CapsulePose(engine, player));
        var before = scene.WaitState;
        player.NoClip = true;
        Assert.Null(Dispatch());
        player.NoClip = false;
        var other = SceneSource(default);
        Assert.Null(Dispatch());
        other.Kill();
        Assert.Equal("Grounded", Dispatch());
        Assert.Equal(before, scene.WaitState);
        Assert.Equal(0, other.Updates);
        scene.Release();
        Assert.Null(Dispatch());
        Assert.Equal(PlayerState.STAND, player.State);
    }

    [Fact]
    public void X1CapsuleOwnerLosesSupportBeforeSelectingTheAirScriptAndCanLandAgain()
    {
        using var sheet = X2LadderSheet();
        var (player, scene) = StartX1CapsuleWait(false);
        player.Tick(Keys.NONE, true);
        Assert.Equal(PlayerState.CAPSULE_WAIT, player.State);
        var ground = player.Origin;
        player.Origin = (ground.X, ground.Y - 64);
        player.ClearFloorContact();
        player.Tick(Keys.NONE, true);
        Assert.Equal(PlayerState.CAPSULE_WAIT_REQUEST, player.State);
        Assert.True(player.Standing);
        player.Tick(Keys.NONE, true);
        Assert.Equal(PlayerState.CAPSULE_AIR_WAIT, player.State);
        Assert.True(player.Falling);
        player.Origin = ground;
        player.Tick(Keys.NONE, true);
        Assert.Equal(PlayerState.CAPSULE_WAIT, player.State);
        scene.Release();
        Assert.Equal(PlayerState.STAND, player.State);
    }

    [Fact]
    public void X1CapsuleOwnerChangesAtTheRequestWhileTheOldImageRemainsVisible()
    {
        using var sheet = X2LadderSheet();
        using var wait = RegisterX1CapsuleSheet(X3CapsulePresentation.WaitKeyFor(XSharp.Engine.Content.OriginalGame.X1), 20);
        using var celebration = RegisterX1CapsuleSheet(X3CapsulePresentation.PlayerKeyFor(XSharp.Engine.Content.OriginalGame.X1), 5);
        var (player, scene) = StartX1CapsuleWait(true);
        player.Tick(Keys.NONE, true);
        scene.RequestCelebration();
        Assert.Equal("CelebrationRequest", MovieSceneTrace.X1CapsuleDispatch(engine, player));
        Assert.Equal(PlayerState.CAPSULE_CELEBRATION_REQUEST, player.State);
        CheckX1CapsuleTexture(player, wait, 0);
        player.Tick(Keys.NONE, true);
        Assert.Equal("Celebration", MovieSceneTrace.X1CapsuleDispatch(engine, player));
        Assert.Equal(PlayerState.CAPSULE_CELEBRATION, player.State);
        var animation = (X1CapsulePlayerAnimation)typeof(X1CapsulePlayerScene)
            .GetField("celebration", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scene)!;
        animation.Restore(new(false, 3, 32, false));
        player.Tick(Keys.NONE, true);
        Assert.Equal("IdleInitialization", MovieSceneTrace.X1CapsuleDispatch(engine, player));
        Assert.Equal(PlayerState.STAND, player.State);
        CheckX1CapsuleTexture(player, celebration, 0);
        player.Tick(Keys.NONE, true);
        Assert.Null(MovieSceneTrace.X1CapsuleDispatch(engine, player));
    }
}
