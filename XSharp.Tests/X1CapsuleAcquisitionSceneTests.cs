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
    [Theory]
    [InlineData(Keys.SHOT, false)]
    [InlineData(Keys.NONE, true)]
    public void CapsuleDialoguePreservesShotEdgeWithoutPassingMovement(Keys held, bool expectPress)
    {
        var player = SolidPlayer("x1-strict");
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X1CapsulePlayerScene).AssemblyQualifiedName!] = new(typeof(X1CapsulePlayerScene)) { Called = true };
        var scene = engine.Entities.Create<X1CapsulePlayerScene>(new { PlayerOwner = player }).Target;
        scene.Spawn();
        scene.NotifySpawn();
        scene.PostSpawn();
        player.PushKeys(held | Keys.RIGHT);
        Assert.False(player.PressingShot);
        Assert.Equal(held, player.Keys);
        scene.Release();
        player.PushKeys(Keys.SHOT);
        Assert.True(player.PressingShot);
        Assert.Equal(expectPress, player.PressedShot);
    }

    [Fact]
    public void GroundedCapsuleHandoffDoesNotLandAgainOnTheFirstWalkingStep()
    {
        var player = SolidPlayer("x1-strict");
        player.Velocity = Vector.NULL_VECTOR;
        SolidSource(new(Direction.DOWN));
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X1CapsulePlayerScene).AssemblyQualifiedName!] = new(typeof(X1CapsulePlayerScene)) { Called = true };
        var scene = engine.Entities.Create<X1CapsulePlayerScene>(new { PlayerOwner = player }).Target;
        scene.Spawn();
        scene.NotifySpawn();
        scene.PostSpawn();
        typeof(Player).GetProperty(nameof(Player.Shooting))!.SetValue(player, true);
        scene.CaptureAt(player.Origin.X);
        Assert.False(player.Shooting);
        player.Tick(Keys.NONE);
        Assert.True(player.Standing);

        scene.BeginWalkout();
        scene.SetWalkoutInput(Keys.RIGHT, Keys.RIGHT);
        player.Tick(Keys.NONE);
        Assert.Equal(PlayerState.PRE_WALK, player.State);
        scene.SetWalkoutInput(Keys.RIGHT, Keys.NONE);
        player.Tick(Keys.NONE);
        Assert.Equal(PlayerState.PRE_WALK, player.State);
        Assert.Equal(player.Physics.PreWalkingSpeed, player.Velocity.X);
    }

    [Fact]
    public void PendingCapsuleCaptureUsesTheCurrentFractionAndAppliesItsPaletteOnInitialization()
    {
        var player = CapturePlayer();
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X1CapsulePlayerScene).AssemblyQualifiedName!] = new(typeof(X1CapsulePlayerScene)) { Called = true };
        var scene = engine.Entities.Create<X1CapsulePlayerScene>(new { PlayerOwner = player }).Target;
        scene.Spawn();
        player.Origin = (128.75, 64.5);
        scene.RequestCaptureAt(140);
        scene.ApplyPaletteResource(0x100);

        Assert.True(scene.InitializeInCurrentUpdate);
        Assert.Equal(new Vector(128.75, 64.5), player.Origin);
        player.Origin = (130.25, 64.5);
        scene.NotifySpawn();
        scene.PostSpawn();

        Assert.False(scene.InitializeInCurrentUpdate);
        Assert.Equal(new Vector(140.25, 64.5), player.Origin);
        Assert.Equal(X1CapsulePlayerScene.ScenePhase.AcquisitionWait, scene.Phase);
        Assert.Equal((ushort)0x100, scene.PaletteState?.PlayerResource);
    }

    [Fact]
    public void X1CapsuleCelebrationHandsOffToIdleWithoutItsRetainedWalkingVelocity()
    {
        var player = SolidPlayer("x1");
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X1CapsulePlayerScene).AssemblyQualifiedName!] = new(typeof(X1CapsulePlayerScene)) { Called = true };
        var scene = engine.Entities.Create<X1CapsulePlayerScene>(new { PlayerOwner = player }).Target;
        typeof(X1CapsulePlayerScene).GetMethod("OnSpawn", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(scene, null);
        player.Velocity = (engine.PlayerPhysics.WalkingSpeed, 0);
        scene.RequestCelebration();
        var animation = (X1CapsulePlayerAnimation)typeof(X1CapsulePlayerScene)
            .GetField("celebration", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scene)!;
        // Reach the native terminal marker without instantiating the cosmetic crystal.
        for (int i = 0; i < 100; i++)
        {
            var before = animation.Snapshot;
            if (!animation.Advance().Finished) continue;
            animation.Restore(before);
            var terminal = scene.AdvancePlayerControl(player);
            Assert.Equal(player.Velocity, terminal.Velocity);
            Assert.Equal(Vector.NULL_VECTOR, terminal.Motion);
            Assert.True(scene.ControlsPlayer(player));
            var handoff = scene.AdvancePlayerControl(player);
            Assert.True(handoff.ResetMovement);
            Assert.Equal(Vector.NULL_VECTOR, handoff.Velocity);
            Assert.Equal(Vector.NULL_VECTOR, handoff.Motion);
            Assert.False(scene.ControlsPlayer(player));
            return;
        }
        Assert.Fail("The capsule celebration never reached its terminal marker.");
    }

    [Fact]
    public void X1AcquisitionRequiresOwnershipAndRejectsUnsupportedOrRepeatedStartsWithoutChangingState()
    {
        var player = CapturePlayer();
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X1CapsulePlayerScene).AssemblyQualifiedName!] = new(typeof(X1CapsulePlayerScene)) { Called = true };
        var scene = engine.Entities.Create<X1CapsulePlayerScene>(new { PlayerOwner = player }).Target;
        Assert.Throws<InvalidOperationException>(() => scene.BeginAcquisition(2, player.Origin));
        typeof(X1CapsulePlayerScene).GetMethod("OnSpawn", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(scene, null);
        player.Origin = (128.75, 64); player.Velocity = (2, -3);
        Assert.Throws<ArgumentOutOfRangeException>(() => scene.BeginAcquisition(3, (130, 64)));
        Assert.Null(scene.AcquisitionState); Assert.Equal(new Vector(128.75, 64), player.Origin);
        scene.BeginAcquisition(2, (130, 64));
        Assert.Equal(new Vector(130.75, 64), player.Origin);
        Assert.Equal(new Vector(2, -3), player.Velocity);
        Assert.Equal(X1CapsulePlayerScene.ScenePhase.AcquisitionWait, scene.Phase);
        var state = scene.AcquisitionState;
        Assert.Throws<InvalidOperationException>(() => scene.BeginAcquisition(4, (200, 64)));
        Assert.Equal(state, scene.AcquisitionState); Assert.Equal(new Vector(130.75, 64), player.Origin);
        scene.Release();
        Assert.Throws<InvalidOperationException>(() => scene.BeginAcquisition(2, player.Origin));
        Assert.False(player.InputLocked); Assert.False(player.Invincible);
    }
}
