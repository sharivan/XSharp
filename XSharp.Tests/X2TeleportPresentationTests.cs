using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe BeginSpongeTeleport()
    {
        // The recorded floor is 192 pixels below the beam start.
        engine.World.ForegroundLayout.AddMap((128, 192), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>(new { Origin = new Vector(128, 0) });
        player.Prepare(engine.PlayerPhysics);
        player.Origin = (128, 0);
        player.BeginTeleport(18);
        return player;
    }

    [Fact]
    public void X2TeleportShowsEveryBeamAndLandingCellIncludingTheTerminalMarker()
    {
        using var sheet = X2LadderSheet();
        var player = BeginSpongeTeleport();
        var beam = new Player.X1AirPose(60, 255, "Spawn", 0);
        for (int step = 0; step < 22; step++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Equal(PlayerState.SPAWN, player.State);
            Assert.Equal(beam, player.X2LandingPresentation);
            CheckX2StandingCell(player, sheet, beam.Sequence, beam.Index);
        }

        // Basic Movements 167..174. $2F:A4A3..A4B5 shares image $3E
        // between the last timed entry and the script terminator.
        byte[] images = [61, 61, 66, 65, 64, 63, 62, 62];
        byte[] timers = [2, 1, 1, 1, 1, 1, 1, 255];
        for (int step = 0; step < images.Length; step++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Equal(PlayerState.SPAWN_END, player.State);
            Assert.Equal(new Vector(128, 175), player.Origin);
            var cell = new Player.X1AirPose(images[step], timers[step], "SpawnEnd", step + 1);
            Assert.Equal(cell, player.X2LandingPresentation);
            CheckX2StandingCell(player, sheet, cell.Sequence, cell.Index);
        }
    }

    [Fact]
    public void X2TeleportRequestsIdleBeforeBindingTheFirstStandingCell()
    {
        using var sheet = X2LadderSheet();
        var player = BeginSpongeTeleport();
        for (int step = 0; step < 31; step++)
            player.Tick(Keys.NONE, true);

        Assert.True(player.Standing);
        var held = new Player.X1RequestPose(62, "SpawnEnd", 7);
        Assert.Equal(held, player.MovementRequestPresentation);
        Assert.Equal((byte)255, player.X2MovementRequestTicks);
        CheckX2StandingCell(player, sheet, held.Sequence, held.Index);

        using var stream = new MemoryStream();
        using var snapshot = new EngineBinarySerializer(stream);
        snapshot.WriteSnapshotHeader();
        snapshot.WriteObject(player, ignoreItems: true);
        stream.Position = 0;
        Assert.True(snapshot.ReadSnapshotHeader());
        var restored = Assert.IsType<Probe>(snapshot.ReadObject(ignoreItems: true));
        snapshot.Resolve();
        Assert.Equal(held, restored.MovementRequestPresentation);
        Assert.Equal((byte)255, restored.X2MovementRequestTicks);

        // Idle starts with all 80 ticks at 176. The direction request at
        // 189 advances the outgoing idle row one last time, to 67 ticks.
        for (int step = 0; step < 13; step++)
        {
            player.Tick(Keys.NONE, true);
            Assert.True(player.Standing);
            Assert.Null(player.MovementRequestPresentation);
            Assert.Null(player.X2LandingPresentation);
            Assert.Equal(step, player.CurrentAnimation.CurrentFrame);
            CheckX2StandingCell(player, sheet, "Stand", step);
        }
        player.Tick(Keys.LEFT, true);
        Assert.True(player.PreWalking);
        Assert.Equal(new Player.X1AirPose(0, 67, "Stand", 13), player.X2GroundRequestPresentation);
    }
}
