using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe BeginX3Beam()
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.PlayerBuster = BusterProfile.X3;
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        return BeginSpongeTeleport();
    }

    [Fact]
    public void X3TeleportShowsTheBeamAndReplacesTheLastLandingCellWithIdle()
    {
        using var sheet = X2LadderSheet();
        var player = BeginX3Beam();
        var beam = new Player.X1AirPose(60, 255, "Spawn", 0);
        for (int step = 0; step < 22; step++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Equal(PlayerState.SPAWN, player.State);
            Assert.Equal(beam, player.X3LandingPresentation);
            Assert.Null(player.X2LandingPresentation);
            CheckX2StandingCell(player, sheet, beam.Sequence, beam.Index);
        }

        // Catfish begin 262..269. $3F:CEA1 shows the idle image
        // while the teleport controller still owns the terminal cell.
        byte[] images = [61, 61, 66, 65, 64, 63, 62, 0];
        byte[] timers = [2, 1, 1, 1, 1, 1, 1, 255];
        for (int step = 0; step < images.Length; step++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Equal(PlayerState.SPAWN_END, player.State);
            var pose = new Player.X1AirPose(images[step], timers[step],
                step < 7 ? "SpawnEnd" : "Stand", step < 7 ? step + 1 : 0);
            Assert.Equal(pose, player.X3LandingPresentation);
            CheckX2StandingCell(player, sheet, pose.Sequence, pose.Index);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3TeleportRetainsTheMarkerThenBindsTheFullIdleCellBeforeReadingDirection(bool steer)
    {
        using var sheet = X2LadderSheet();
        var player = BeginX3Beam();
        for (int step = 0; step < 31; step++)
            player.Tick(Keys.NONE, true);

        // $04:9245 requests idle. $04:82F4 binds it one visit later.
        var position = player.Origin;
        Assert.True(player.Standing);
        Assert.Equal(new Player.X1RequestPose(0, "Stand", 0), player.MovementRequestPresentation);
        Assert.Equal((byte)255, player.X3MovementRequestTicks);
        CheckX2StandingCell(player, sheet, "Stand", 0);
        Keys keys = steer ? Keys.LEFT : Keys.NONE;
        player.Tick(keys, true);
        Assert.True(player.Standing);
        Assert.Equal(position, player.Origin);
        Assert.Null(player.MovementRequestPresentation);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
        CheckX2StandingCell(player, sheet, "Stand", 0);

        // The initial +$50 is zero. $04:8376 reaches $A61F, which
        // reloads the neutral row without spending its first tick.
        player.Tick(keys, true);
        if (steer)
        {
            Assert.True(player.PreWalking);
            Assert.Equal((byte)80, player.X3MovementRequestTicks);
            Assert.Equal(position, player.Origin);
        }
        else
        {
            Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
            for (int step = 1; step <= 3; step++)
            {
                player.Tick(Keys.NONE, true);
                Assert.Equal(step, player.CurrentAnimation.CurrentFrame);
                CheckX2StandingCell(player, sheet, "Stand", step);
            }
        }
    }
}
