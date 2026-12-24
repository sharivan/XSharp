using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareDepartureContact(string profile)
    {
        foreach (string name in new[] { "Victory", "PreTeleporting" })
            engine.GetSpriteSheetByName("X").AddFrameSquence(name)
                .AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 4);

        var player = SolidPlayer(profile);
        player.CheckTouchingEntities = true;
        player.Origin = (90, 90);
        player.UpdatePartition(true);
        return player;
    }

    // A script can own the input lock without starting a departure.
    private static void LockForDepartureContact(Probe player, bool? victory)
    {
        if (victory is bool withVictoryPose)
        {
            player.StartTeleporting(withVictoryPose);
            Assert.Equal(withVictoryPose ? PlayerState.VICTORY : PlayerState.PRE_TELEPORTING, player.State);
        }
        else player.InputLocked = true;

        Assert.True(player.InputLocked);
        Assert.False(player.Teleporting);
        Assert.Equal(victory.HasValue, player.TeleportSequenceActive);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TriggerDepartureKeepsTheX1VictoryWalkUnderPlayerControl(bool warp)
    {
        var player = PrepareDepartureContact("x1-strict");
        BaseTrigger field = warp ? OutputEntity<TriggerTeleport>("warp") : OutputEntity<TriggerPush>("wind");
        field.Hitbox = new Box(64, 64, 64, 64);
        if (field is TriggerTeleport teleport) teleport.Destination = new Vector(210, 110);
        if (field is TriggerPush push) push.Push = (-2, 0);
        var origin = player.Origin;
        player.BeginX1Victory();
        Assert.True(player.X1VictoryActive);
        Assert.False(player.Teleporting);
        field.PreThink();
        field.DoFrame();
        field.PostThink();
        Assert.Equal(0u, field.Triggers);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.ExternalVelocity);
    }

    [Theory]
    [InlineData("x1")]
    [InlineData("x1-strict")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void TriggerDepartureRejectsWarpAfterBossDefeatBeforeTeleportStarts(string profile)
    {
        var player = PrepareDepartureContact(profile);
        var field = OutputEntity<TriggerTeleport>("warp");
        field.Hitbox = new Box(64, 64, 64, 64);
        field.Destination = new Vector(210, 110);
        var origin = player.Origin;

        DefeatBoss(player);
        Assert.True(player.InputLocked);
        Assert.False(player.TeleportSequenceActive);
        field.PreThink();
        field.DoFrame();
        field.PostThink();

        Assert.Equal(origin, player.Origin);
        Assert.Equal(0u, field.Triggers);
    }

    [Theory]
    [InlineData("x1-strict", false, false, false)]
    [InlineData("x2", true, false, false)]
    [InlineData("x3", null, false, false)]
    [InlineData("x1-strict", false, true, false)]
    [InlineData("x3", true, true, false)]
    [InlineData("x2", null, true, false)]
    [InlineData("x1-strict", false, false, true)]
    [InlineData("x2", true, false, true)]
    [InlineData("x3", null, false, true)]
    public void TriggerDeparturePushHonorsTheSequenceBeforeApplyingForce(
        string profile, bool? victory, bool once, bool afterCamera)
    {
        var player = PrepareDepartureContact(profile);
        var field = OutputEntity<TriggerPush>("current");
        field.Hitbox = new Box(64, 64, 64, 64);
        field.Push = (-2, 0);
        field.PushOnce = once;
        field.DisplaceAfterCamera = afterCamera;
        LockForDepartureContact(player, victory);
        var origin = player.Origin;
        var velocity = player.Velocity;
        var external = player.ExternalVelocity;
        field.PreThink();
        field.DoFrame();
        field.PostThink();

        bool apply = !victory.HasValue;
        Assert.Equal(apply && afterCamera ? origin + field.Push : origin, player.Origin);
        Assert.Equal(apply && once ? velocity + field.Push : velocity, player.Velocity);
        Assert.Equal(apply && !once && !afterCamera ? external + field.Push : external, player.ExternalVelocity);
        Assert.Equal(apply ? 1u : 0u, field.Triggers);
        Assert.Equal(!(apply && once), field.Enabled);
        Assert.True(player.InputLocked);
    }

    [Theory]
    [InlineData("x1-strict", false)]
    [InlineData("x3", true)]
    [InlineData("x2", null)]
    public void TriggerDepartureRechecksPostCameraPushAfterTheTriggerCallback(string profile, bool? victory)
    {
        var player = PrepareDepartureContact(profile);
        var field = OutputEntity<TriggerPush>("current");
        field.Hitbox = new Box(64, 64, 64, 64);
        field.Push = (-2, 0);
        field.DisplaceAfterCamera = true;
        field.TriggerEvent += (_, _) => LockForDepartureContact(player, victory);
        var origin = player.Origin;
        field.PreThink();
        field.DoFrame();
        Assert.Equal(1u, field.Triggers);
        Assert.True(player.InputLocked);
        Assert.Equal(origin, player.Origin);
        field.PostThink();
        Assert.Equal(victory.HasValue ? origin : origin + field.Push, player.Origin);
    }

    [Theory]
    [InlineData("x1-strict", false)]
    [InlineData("x2", true)]
    [InlineData("x3", true)]
    [InlineData("x3", null)]
    public void TriggerDepartureTeleportContactPreservesPositionAndMotionDuringExit(string profile, bool? victory)
    {
        var player = PrepareDepartureContact(profile);
        var field = OutputEntity<TriggerTeleport>("warp");
        field.Hitbox = new Box(64, 64, 64, 64);
        var destination = new Vector(210, 110);
        field.Destination = destination;
        LockForDepartureContact(player, victory);
        player.Velocity = (1, 2);
        player.AddExternalVelocity((3, 0));
        var origin = player.Origin;
        var lastOrigin = player.LastOrigin;
        var velocity = player.Velocity;
        var external = player.ExternalVelocity;
        field.PreThink();
        field.DoFrame();
        field.PostThink();

        Assert.Equal(victory.HasValue ? origin : destination, player.Origin);
        Assert.Equal(victory.HasValue ? lastOrigin : destination, player.LastOrigin);
        Assert.Equal(victory.HasValue ? velocity : Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(victory.HasValue ? external : Vector.NULL_VECTOR, player.ExternalVelocity);
        Assert.Equal(victory.HasValue ? 0u : 1u, field.Triggers);
        Assert.True(player.InputLocked);
    }
}
