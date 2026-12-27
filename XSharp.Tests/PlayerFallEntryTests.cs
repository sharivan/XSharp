using XSharp.Engine;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    // Moth reaching the capsule 161, 231, 278 and Moth capsule 1216.
    [InlineData("x2", 32, -915, 64)]
    [InlineData("x2", 32, -1011, 64)]
    [InlineData("x2", 32, -1235, 64)]
    [InlineData("x2", 32, -499, 64)]
    [InlineData("x2", 128, -915, 64)]
    [InlineData("x2", 0, -915, 64)]
    [InlineData("x3", 32, -915, 32)]
    [InlineData("x1-strict", 32, -915, 32)]
    public void MagneticFieldActsAfterX2JumpRelease(string profile, int gravity, int initialSpeed, int firstStep)
    {
        var player = SolidPlayer(profile);
        player.AscendingJump(15);
        player.FieldGravity = gravity;
        player.Velocity = (0, FixedSingle.FromSubpixels(initialSpeed));
        var start = player.Origin;
        player.PushKeys(Keys.JUMP);
        player.Tick(Keys.NONE, true);
        Assert.True(player.Falling);
        Assert.Equal(FixedSingle.FromSubpixels(firstStep), player.Velocity.Y);
        Assert.Equal(start.Y + player.Velocity.Y, player.Origin.Y);
        Assert.Equal(gravity, player.FieldGravity);

        var next = player.Origin;
        player.Tick(Keys.NONE, true);
        Assert.Equal(FixedSingle.FromSubpixels(firstStep + (gravity == 0 ? 64 : gravity)), player.Velocity.Y);
        Assert.Equal(next.Y + player.Velocity.Y, player.Origin.Y);
    }

    [Theory]
    [InlineData(32)]
    [InlineData(128)]
    public void SustainedX2JumpAndExistingFallKeepFieldGravity(int gravity)
    {
        var player = SolidPlayer("x2");
        player.AscendingJump(15);
        player.FieldGravity = gravity;
        player.Velocity = (0, FixedSingle.FromSubpixels(-915));
        player.PushKeys(Keys.JUMP);
        player.Tick(Keys.JUMP, true);
        Assert.Equal(FixedSingle.FromSubpixels(-915 + gravity), player.Velocity.Y);

        player.Fall();
        player.Velocity = (0, 1);
        player.Tick(Keys.NONE, true);
        Assert.Equal(1 + FixedSingle.FromSubpixels(gravity), player.Velocity.Y);
    }
}
