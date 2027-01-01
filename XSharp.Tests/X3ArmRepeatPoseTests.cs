using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ArmRepeatPoseTests
{
    [Theory]
    [InlineData(false, false, 48, 0xCDE5, 84)]
    [InlineData(false, true, 54, 0xCDFC, 89)]
    [InlineData(false, true, 42, 0xCDD1, 89)]
    [InlineData(true, false, 67, 0xCD92, 93)]
    [InlineData(true, true, 73, 0xCDBD, 97)]
    [InlineData(true, true, 61, 0xCDA6, 97)]
    public void EmissionEntersASecondSingleTickCellWithTheSameImage(
        bool air, bool second, byte selector, ushort script, byte image)
    {
        var firing = new X3ArmFiringControl();
        firing.Restore(new(true, second, air, false, selector, script, 1, false));
        var parts = new X3ArmorFollowers();
        parts.Seed(BizHawkStart.DecodeArmor(OriginalGame.X3, 10, 0));
        parts.Advance((50, 60), true, true, (byte)(image - 1), 1, false, false);

        void Visit(bool pending)
        {
            parts.Advance((50, 60), true, true, firing.Image, firing.Snapshot.Remaining, false, firing.EnteredX3Cell);
            Assert.Equal(pending, parts.Arms.Pose.Pending);
            Assert.Equal(pending, parts.Legs.Pose.Pending);
        }

        Assert.Equal(image, firing.Image);
        Assert.True(firing.EnteredX3Cell);
        Visit(false);
        var launch = firing.Step(false, false, !air);
        Assert.NotEqual(0, launch.Emit);
        Assert.Equal(script + 3, firing.Snapshot.Script);
        Assert.Equal(1, firing.Snapshot.Remaining);
        Assert.Equal(image, firing.Image);
        Assert.True(firing.EnteredX3Cell);
        Visit(true);
        Assert.Equal(0, firing.Step(false, false, !air).Emit);
        Assert.Equal(script + 6, firing.Snapshot.Script);
        Assert.Equal(image + 1, firing.Image);
        Assert.True(firing.EnteredX3Cell);
        Visit(false);
        firing.Step(false, false, !air);
        Assert.False(firing.EnteredX3Cell);
        Visit(false);
    }

    [Fact]
    public void AnInactiveOrX2ArmNeverRebindsTheX3Followers()
    {
        var x3 = new X3ArmFiringControl();
        Assert.False(x3.EnteredX3Cell);
        x3.Begin(false, true);
        Assert.True(x3.EnteredX3Cell);
        x3.Cancel();
        Assert.False(x3.EnteredX3Cell);
        var x2 = new X2ArmFiringControl();
        x2.Begin(false, true);
        Assert.False(x2.EnteredX3Cell);
    }
}
