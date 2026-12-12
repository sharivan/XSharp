using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1StrictPenguinCaveWalkOffRequestsFallBeforeDisplacement()
    {
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        // Cave frames 271..273. The center foot has just cleared the ledge.
        player.Origin = (FixedSingle.FromSubpixels(428088 - 1536 * 256), FixedSingle.FromSubpixels(290729 - 1024 * 256));
        player.Walk(Direction.RIGHT);
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        var lastWalk = player.Origin;
        player.Tick(Keys.RIGHT);
        Assert.Equal(PlayerState.FALL, player.State);
        Assert.Equal(lastWalk, player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(376), player.Velocity.X);
        Assert.Equal(FixedSingle.FromSubpixels(0), player.Velocity.Y);
        player.Tick(Keys.RIGHT);
        Assert.Equal(FixedSingle.FromSubpixels(428464 - 1536 * 256), player.Origin.X);
        Assert.Equal(FixedSingle.FromSubpixels(290793 - 1024 * 256), player.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(64), player.Velocity.Y);
    }
}
