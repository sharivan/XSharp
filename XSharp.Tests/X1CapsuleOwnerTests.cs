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
        Assert.False(scene.ControlsPlayer(player));
        Assert.Null(MovieSceneTrace.SelectedX1CapsulePose(engine, player));
        scene.NotifySpawn();
        scene.PostSpawn();
        Assert.Equal("Pending", Dispatch());
        player.Tick(Keys.NONE, true);
        Assert.Equal("Grounded", Dispatch());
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
        CheckX1CapsuleTexture(player, wait, 0);
        player.Tick(Keys.NONE, true);
        Assert.Equal("Celebration", MovieSceneTrace.X1CapsuleDispatch(engine, player));
        var animation = (X1CapsulePlayerAnimation)typeof(X1CapsulePlayerScene)
            .GetField("celebration", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scene)!;
        animation.Restore(new(false, 3, 32, false));
        player.Tick(Keys.NONE, true);
        Assert.Equal("IdleInitialization", MovieSceneTrace.X1CapsuleDispatch(engine, player));
        CheckX1CapsuleTexture(player, celebration, 0);
        player.Tick(Keys.NONE, true);
        Assert.Null(MovieSceneTrace.X1CapsuleDispatch(engine, player));
    }
}
