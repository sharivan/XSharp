using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class PlayerVerticalIntegrationTests
{
    private sealed class Probe : Player
    {
        internal Vector Integrate(bool floor = false, bool ceiling = false)
        {
            return IntegratePhysicsVelocity(floor, ceiling);
        }
    }

    private static void Set(Player player, string field, object value)
    {
        typeof(Player).GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(player, value);
    }

    [Theory]
    [InlineData("legacy", false)]
    [InlineData("x1", false)]
    [InlineData("x1-strict", true)]
    [InlineData("x2", true)]
    [InlineData("x3", true)]
    public void GroundJumpPreparationDependsOnTheSelectedProfile(string name, bool prepared)
    {
        var player = new Probe();
        player.CapturePhysics(PlayerPhysicsProfile.FromName(name));
        Set(player, "jumping", true);
        Set(player, "jumpingFrames", 1);
        player.Velocity = (2, -player.Physics.JumpSpeed);
        var displacement = player.Integrate();
        Assert.Equal(prepared ? FixedSingle.ZERO : (FixedSingle) 2, displacement.X);
        Assert.Equal(prepared ? FixedSingle.ZERO : -player.Physics.JumpSpeed + player.Physics.Gravity, displacement.Y);
        Assert.Equal(prepared ? -player.Physics.JumpSpeed : displacement.Y, player.Velocity.Y);
    }

    [Theory]
    [InlineData("x2", false)]
    [InlineData("x3", false)]
    [InlineData("x3", true)]
    public void LaunchAppliesGravityAfterPreparationOrImmediatelyFromFullWalk(string name, bool walking)
    {
        var player = new Probe();
        player.CapturePhysics(PlayerPhysicsProfile.FromName(name));
        Set(player, "jumping", true);
        Set(player, "immediateWalkingJump", walking);
        Set(player, "jumpingFrames", walking ? 1 : 2);
        var speed = walking ? player.Physics.WalkingSpeed : player.Physics.DashSpeed;
        player.Velocity = (speed, -player.Physics.JumpSpeed);
        Assert.Equal(new Vector(speed, FixedSingle.FromSubpixels(-1299)), player.Integrate(floor: walking));
    }

    [Fact]
    public void X2PendingWallKickPreservesStoredVelocityWithoutMoving()
    {
        var player = new Probe();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        Set(player, "jumping", true);
        Set(player, "jumpingFrames", 1);
        typeof(Player).GetProperty(nameof(Player.WallJumping))!.SetValue(player, true);
        player.Velocity = (0, -5);
        Assert.Equal(Vector.NULL_VECTOR, player.Integrate());
        Assert.Equal((FixedSingle) (-5), player.Velocity.Y);
    }

    [Fact]
    public void SuppressedGravityKeepsVelocityHistoryUntouched()
    {
        var player = new Probe();
        Set(player, "state", PlayerState.LADDER);
        player.Velocity = (2, 3);
        player.Velocity = (4, 9);
        Assert.Equal(new Vector(4, 9), player.Integrate());
        Assert.Equal(new Vector(2, 3), player.LastVelocity);
    }

    [Theory]
    [InlineData(1472, 1472, 1536)]
    [InlineData(45, 64, 109)]
    public void SpriteAdapterPreservesQuantizedClampAndApexHistory(int initial, int final, int previous)
    {
        var player = new Probe();
        player.Velocity = (2, FixedSingle.FromSubpixels(initial));
        Assert.Equal(FixedSingle.FromSubpixels(final), player.Integrate().Y);
        Assert.Equal(FixedSingle.FromSubpixels(previous), player.LastVelocity.Y);
        Assert.Equal((FixedSingle) 2, player.LastVelocity.X);
    }

    [Theory]
    [InlineData("x2")]
    [InlineData("x3")]
    public void DetachedRecoilUsesTheCapturedGravityWithoutAPresentationHost(string profile)
    {
        var player = new Probe();
        player.CapturePhysics(PlayerPhysicsProfile.FromName(profile));
        Set(player, "state", PlayerState.TAKING_DAMAGE);
        player.Velocity = (0, FixedSingle.FromSubpixels(-128));
        Assert.Equal(FixedSingle.FromSubpixels(-64), player.Integrate().Y);
    }

    [Theory]
    [InlineData(PlayerState.FALL, false, 109)]
    [InlineData(PlayerState.GOING_UP, false, 109)]
    [InlineData(PlayerState.JUMP, true, 64)]
    [InlineData(PlayerState.TAKING_DAMAGE, false, 64)]
    public void ArmFallRemainderDoesNotChangeOrdinaryJumpOrDamagePhysics(PlayerState state, bool jumping, int expected)
    {
        var player = new Probe();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        Set(player, "state", state);
        Set(player, "jumping", jumping);
        Set(player, "jumpingFrames", 3);
        player.RestoreNativeArmFallRemainder(true);
        player.Velocity = (0, FixedSingle.FromSubpixels(45));
        Assert.Equal(FixedSingle.FromSubpixels(expected), player.Integrate().Y);
    }
}
