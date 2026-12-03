using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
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
