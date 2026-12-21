using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Presentation-free harness: ownership and frames come from the production
    // capsule; the adapter only puts that source in the headless entity list.
    public sealed class CapsuleWaitProbe : Entity, IPlayerControlSource
    {
        internal ArmorCapsule Capsule = new();
        public bool ControlsPlayer(Player player) => Capsule.ControlsPlayer(player);
        public PlayerControlFrame AdvancePlayerControl(Player player) => Capsule.AdvancePlayerControl(player);
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }
    private CapsuleWaitProbe CapsuleWaitSource(Player player)
    {
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(CapsuleWaitProbe).AssemblyQualifiedName!] = new(typeof(CapsuleWaitProbe)) { Called = true };
        var source = engine.Entities.Create<CapsuleWaitProbe>().Target;
        source.Spawn(); source.NotifySpawn(); source.PostSpawn();
        CapsuleMethod(source.Capsule, "LockPlayer", player, true);
        return source;
    }
    private static void CapsuleMethod(ArmorCapsule capsule, string method, params object[] args) =>
        typeof(ArmorCapsule).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(capsule, args);

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void CapsuleDefersWaitUntilPlayerUpdateAndGroundedWaitRetainsSpeedWithoutMoving(bool floor)
    {
        var player = SolidPlayer();
        if (floor) SolidSource(new(Direction.DOWN, Direction.NONE));
        player.Velocity = (2.5, 1.5); var initial = player.Origin;
        var source = CapsuleWaitSource(player);
        Assert.Equal(new Vector(2.5, 1.5), player.Velocity);
        Assert.Equal(X3PlayerWaitControl.Phase.Pending, source.Capsule.WaitState!.Value.Phase);
        Assert.True(player.InputLocked && player.Invincible);
        player.Tick(Keys.JUMP | Keys.DASH | Keys.RIGHT);
        Assert.Equal(initial, player.Origin);
        Assert.Equal(floor ? new Vector(2.5, 1.5) : Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(floor ? PlayerState.STAND : PlayerState.FALL, player.State);
        player.Tick(Keys.NONE);
        Assert.Equal(floor ? initial : initial + new Vector(0, 0.25), player.Origin);
    }

    [Fact]
    public void CapsuleReleaseOwnsOneNeutralUpdateThenReturnsOrdinaryPhysics()
    {
        var player = SolidPlayer();
        var source = CapsuleWaitSource(player); player.Tick(Keys.NONE);
        CapsuleMethod(source.Capsule, "ReleaseScene");
        Assert.False(player.InputLocked);
        Assert.Equal(X3PlayerWaitControl.Phase.Releasing, source.Capsule.WaitState!.Value.Phase);
        var position = player.Origin;
        player.Tick(Keys.JUMP | Keys.RIGHT);
        Assert.Equal(position, player.Origin); Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.False(source.ControlsPlayer(player));
        // $04:82F8 enters $04:A75B without motion when idle has no floor.
        player.Tick(Keys.NONE);
        Assert.Equal(PlayerState.FALL, player.State);
        Assert.Equal(position, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        player.Tick(Keys.NONE);
        Assert.Equal(position + new Vector(0, 0.25), player.Origin);
    }

    [Fact]
    public void CapsuleWaitPauseDoesNotConsumeInitializationOrAnimateTheController()
    {
        var player = SolidPlayer(); var source = CapsuleWaitSource(player);
        var pending = source.Capsule.WaitState;
        Set("paused", true); player.Tick(Keys.NONE);
        Assert.Equal(pending, source.Capsule.WaitState);
        Set("paused", false); player.Tick(Keys.NONE);
        Assert.Equal(X3PlayerWaitControl.Phase.Air, source.Capsule.WaitState!.Value.Phase);
    }

    [Fact]
    public void RepeatedCapsuleLockKeepsTheRunningWaitAndItsOriginalSavedFlags()
    {
        var player = SolidPlayer(); player.Invincible = false;
        var source = CapsuleWaitSource(player); player.Tick(Keys.NONE); player.Tick(Keys.NONE);
        var state = source.Capsule.WaitState;
        CapsuleMethod(source.Capsule, "LockPlayer", player, true);
        Assert.Equal(state, source.Capsule.WaitState);
        CapsuleMethod(source.Capsule, "ReleaseScene");
        Assert.False(player.InputLocked || player.Invincible);
    }

    [Fact]
    public void ReleasingBeforeWaitInitializationDoesNotInventAPlayerAction()
    {
        var player = SolidPlayer(); player.Velocity = (2.5, -1.25);
        var source = CapsuleWaitSource(player);
        CapsuleMethod(source.Capsule, "ReleaseScene");
        Assert.False(source.ControlsPlayer(player));
        Assert.Equal(new Vector(2.5, -1.25), player.Velocity);
        Assert.Equal(X3PlayerWaitControl.Phase.Done, source.Capsule.WaitState!.Value.Phase);
    }
}
