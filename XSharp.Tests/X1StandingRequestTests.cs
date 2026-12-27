using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1IdleToPreparationResolvesFiringChangesBeforePublishingTheRequest(bool refire)
    {
        var player = X1TransitionPlayer();
        player.Tick(Keys.SHOT, true);
        int age = refire ? 3 : Consts.SHOT_DURATION;
        for (int i = 1; i < age; i++)
            player.Tick(Keys.NONE, true);
        Assert.Equal((byte)0x32, player.X1StandPresentation!.Value.Image);
        var before = player.Origin;
        player.Tick(Keys.RIGHT | (refire ? Keys.SHOT : Keys.NONE), true);
        Assert.True(player.PreWalking);
        Assert.Equal(before, player.Origin);
        Assert.Equal(refire, player.Shooting);
        Assert.Equal(refire ? new Player.X1RequestPose(0x31, "Shooting", 0) :
            new Player.X1RequestPose(0, "Stand", 0), player.X1RequestPresentation);
        Assert.Equal((byte)(refire ? 2 : 80), player.X1MovementRequestTicks);
        player.Tick(Keys.RIGHT, true);
        Assert.Null(player.X1RequestPresentation);
        if (refire)
            Assert.Equal(new Player.X1AirPose(0x31, 2, "Shooting", 0), player.X1PreWalkFiringPresentation);
        else
            Assert.Equal((byte)7, player.X1PreWalkTicks);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4)]
    public void X1PreparationReleaseKeepsTheClockBeforeTheNextMovement(int moved)
    {
        var player = X1TransitionPlayer();
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        Assert.Null(player.X1PreWalkTicks);
        Assert.Equal("Stand", player.X1RequestPresentation!.Value.Sequence);

        for (int i = 0; i < moved; i++)
            player.Tick(Keys.RIGHT, true);
        var before = player.Origin;
        player.Tick(Keys.NONE, true);

        Assert.True(player.Standing);
        Assert.Equal(before, player.Origin);
        Assert.Equal(new Player.X1RequestPose(0x51, "PreWalking", 0), player.X1RequestPresentation);
        Assert.Equal((byte)(8 - moved), player.X1MovementRequestTicks);
        Assert.Null(player.X1PreWalkTicks);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void X1PreparationUnderflowRestartsTheCellAtAnyMovementStep(int expiry)
    {
        var player = X1TransitionPlayer();
        player.Tick(Keys.SHOT, true);
        for (int i = 1; i < Consts.SHOT_DURATION - expiry; i++)
            player.Tick(Keys.NONE, true);
        player.Tick(Keys.RIGHT, true);
        for (int step = 1; step <= 4; step++)
        {
            player.Tick(Keys.RIGHT, true);
            Assert.True(player.PreWalking);
            Assert.Equal(step < expiry, player.Shooting);
            if (step < expiry)
                Assert.NotNull(player.X1PreWalkFiringPresentation);
            else
                Assert.Equal((byte)(8 - (step - expiry)), player.X1PreWalkTicks);
        }
        player.Tick(Keys.RIGHT, true);
        Assert.Equal((byte)(4 + expiry), player.X1MovementRequestTicks);
        Assert.Equal(new Player.X1RequestPose(0x51, "PreWalking", 0), player.X1RequestPresentation);
    }

    [Fact]
    public void X1IdleToPreparationInitializesTheIncomingFiringRowAfterAnImmediateWalkRelease()
    {
        var player = X1TransitionPlayer();
        player.Walk(Direction.RIGHT);
        player.Tick(Keys.RIGHT | Keys.SHOT, true);
        player.Tick(Keys.NONE, true);
        player.WalkingResumeUpdates = 0;
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        Assert.Equal(new Player.X1RequestPose(0x31, "Shooting", 0), player.X1RequestPresentation);
        Assert.Equal((byte)2, player.X1MovementRequestTicks);
    }

    [Fact]
    public void X1IdleToPreparationConsumesTheImportedSpawnCountdown()
    {
        var player = X1TransitionPlayer();
        var slot = new byte[0x80];
        slot[1] = 2;
        slot[0x13] = 0xFF;
        slot[0x14] = 0x5C;
        slot[0x15] = 0xA3;
        slot[0x17] = 0x3E;
        slot[0x6F] = 0x22;
        player.RestoreX1StandPresentation(slot);
        Assert.Equal((byte)0x3E, player.X1RequestPresentation!.Value.Image);
        player.Tick(Keys.RIGHT, true);
        Assert.Equal(new Player.X1RequestPose(0, "Stand", 0), player.X1RequestPresentation);
        Assert.Equal((byte)80, player.X1MovementRequestTicks);
        player.Tick(Keys.RIGHT, true);
        Assert.Equal((byte)7, player.X1PreWalkTicks);
    }
}
