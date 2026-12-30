using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class SceneControlProbe : Entity, IPlayerControlSource
    {
        internal bool Active = true;
        internal PlayerControlFrame Frame;
        internal int Updates;
        public bool ControlsPlayer(Player player) => Active;
        public PlayerControlFrame AdvancePlayerControl(Player player) { Updates++; return Frame; }
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    private SceneControlProbe SceneSource(PlayerControlFrame frame)
    {
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(SceneControlProbe).AssemblyQualifiedName!] = new(typeof(SceneControlProbe)) { Called = true };
        var source = engine.Entities.Create<SceneControlProbe>().Target;
        source.Frame = frame; source.Spawn(); source.NotifySpawn(); source.PostSpawn();
        return source;
    }

    [Theory]
    [InlineData("legacy")] [InlineData("x1")] [InlineData("x2")] [InlineData("x3")]
    public void SceneCanRetainNonzeroSpeedWhileRequestingNoDisplacement(string profile)
    {
        var player = SolidPlayer(profile);
        var source = SceneSource(new(new Vector(2.75, 1.5), Vector.NULL_VECTOR, PlayerState.STAND, true));
        var position = player.Origin; var previous = player.Velocity;
        player.Tick(Keys.RIGHT | Keys.JUMP | Keys.DASH);
        Assert.Equal(position, player.Origin);
        Assert.Equal(source.Frame.Velocity, player.Velocity);
        Assert.Equal(previous, player.LastVelocity);
        Assert.True(player.Standing); Assert.False(player.WallJumping);
        Assert.Equal(1, source.Updates);
    }

    [Theory]
    [InlineData("legacy")] [InlineData("x1")] [InlineData("x2")] [InlineData("x3")]
    public void SceneMotionIsIndependentOfStoredSpeedAndDoesNotReceiveGravityTwice(string profile)
    {
        var player = SolidPlayer(profile);
        var source = SceneSource(new(new Vector(9, 10), new Vector(1.25, 0.5), PlayerState.FALL));
        var position = player.Origin; var previous = player.Velocity;
        player.Tick(Keys.LEFT);
        Assert.Equal(position + source.Frame.Motion, player.Origin);
        Assert.Equal(position + source.Frame.Motion, player.RequestedPhysicsOrigin);
        Assert.Equal(source.Frame.Velocity, player.Velocity);
        Assert.Equal(previous, player.LastVelocity);
        Assert.Equal(PlayerState.FALL, player.State);
    }

    [Theory]
    [InlineData(true, 5, true)]
    [InlineData(true, 6, false)]
    [InlineData(false, 5, false)]
    [InlineData(false, 1, false)]
    public void X2WaitKeepsTheFootProbeWhenItsSupportDisappears(bool hadSupport, int gap, bool lands)
    {
        var player = SolidPlayer("x2");
        for (int x = 240; x <= 272; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 272), CollisionData.SOLID);
        player.Origin = (256.25, 255.375 - gap - 5);
        player.Velocity = (0, 4.75);
        var wait = new X2PlayerWaitControl();
        if (hadSupport)
        {
            wait.Advance(new(true, 0, 0, 1408));
            wait.Advance(new(false, 0, 0, 1408));
        }
        wait.Advance(new(false, 0, 0, 1408));
        var restored = new X2PlayerWaitControl();
        restored.Restore(wait.Snapshot);
        var source = SceneSource(X2PlayerWaitAdapter.Advance(player, restored));
        Assert.Equal(new Vector(0, 5), source.Frame.Motion);

        player.Tick(Keys.RIGHT | Keys.JUMP);
        Assert.Equal(new Vector(256.25, lands ? 255.375 : 255.375 - gap), player.Origin);
        Assert.Equal(lands, player.Landed);
        Assert.True(player.Falling);
        Assert.Equal(new Vector(0, 5), player.Velocity);
        source.Frame = X2PlayerWaitAdapter.Advance(player, restored);
        player.Tick(Keys.NONE);
        Assert.Equal(lands, player.Standing);
    }

    [Fact]
    public void SceneMotionStillCollidesWithMapGeometryAndRetainsItsControllerSpeed()
    {
        var player = SolidPlayer(); player.Origin = (200, 200);
        for (int row = 160; row <= 240; row += 16)
            engine.World.ForegroundLayout.AddMap((224, row), CollisionData.SOLID);
        var source = SceneSource(new(new Vector(40, 0), new Vector(40, 0), PlayerState.STAND));
        var previous = player.Velocity;
        player.Tick(Keys.NONE);
        Assert.True(player.Origin.X < 240);
        Assert.True(player.BlockedRight);
        Assert.Equal(source.Frame.Velocity, player.Velocity);
        Assert.Equal(previous, player.LastVelocity);
    }

    [Fact]
    public void LastLiveSceneAdvancesAloneAndRemovalRestoresThePreviousOwner()
    {
        var player = SolidPlayer();
        var first = SceneSource(new(new Vector(1, 0), new Vector(1, 0), PlayerState.STAND));
        var second = SceneSource(new(new Vector(2, 0), new Vector(2, 0), PlayerState.STAND));
        var start = player.Origin;
        player.Tick(Keys.NONE);
        Assert.Equal(start + new Vector(2, 0), player.Origin);
        Assert.Equal(0, first.Updates); Assert.Equal(1, second.Updates);
        second.Kill(); player.Tick(Keys.NONE);
        Assert.Equal(start + new Vector(3, 0), player.Origin);
        Assert.Equal(1, first.Updates); Assert.Equal(1, second.Updates);
        first.Kill(); player.Tick(Keys.RIGHT); player.Tick(Keys.RIGHT);
        Assert.True(player.Origin.X > start.X + 3);
    }

    [Fact]
    public void NoClipBypassesSceneOwnershipAndDoesNotAdvanceItsController()
    {
        var player = SolidPlayer();
        var source = SceneSource(new(Vector.NULL_VECTOR, Vector.NULL_VECTOR, PlayerState.STAND));
        var start = player.Origin; player.NoClip = true;
        player.Tick(Keys.RIGHT); player.Tick(Keys.RIGHT); // Preserve the normal one-update turn pause.
        Assert.True(player.Origin.X > start.X);
        Assert.Equal(0, source.Updates);
    }

    [Fact]
    public void PausedSceneDoesNotAdvanceItsControllerOrConsumeRequestedMotion()
    {
        var player = SolidPlayer();
        var source = SceneSource(new(new Vector(2, 0), new Vector(2, 0), PlayerState.STAND));
        player.Tick(Keys.NONE);
        var position = player.Origin;
        Set("paused", true);
        player.Tick(Keys.NONE);
        Assert.Equal(position, player.Origin); Assert.Equal(1, source.Updates);
        Set("paused", false);
        player.Tick(Keys.NONE);
        Assert.Equal(position + new Vector(2, 0), player.Origin); Assert.Equal(2, source.Updates);
    }
}
