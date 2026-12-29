using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

internal static class DopplerStageRoute
{
    internal static void ReachFloor(PackagedStage stage)
    {
        for (int i = 0; i < 360 && stage.Game.Player is not
            { Alive: true, PlayerSpawning: false, State: PlayerState.STAND }; i++) stage.Tick();
        var player = stage.Game.Player;
        Assert.NotNull(player);
        Assert.True(player.Alive);
        Assert.False(player.PlayerSpawning);
        Assert.Equal(PlayerState.STAND, player.State);
    }

    internal static BossDoor ApproachPanel(PackagedStage stage, int x)
    {
        var engine = stage.Game;
        var door = Assert.Single(engine.Entities.OfType<BossDoor>(), d => d.Origin.X == x);
        var player = engine.Player;
        var camera = engine.Camera;
        // Skip the preceding platforming only. Rebuild the source scroll bounds,
        // then let contact, locking, crossing and the closing callback run.
        int left = x + 8 - (int)camera.Width;
        var area = new Box(left, 1024, camera.Width, camera.Height);
        engine.SetCameraConstraints(door.Origin, Array.Empty<Vector>(),
            new CameraConstraintRequest(area.Left, area.Right, area.Top, area.Bottom,
                CameraConstraintEdges.Left | CameraConstraintEdges.Right |
                CameraConstraintEdges.Top | CameraConstraintEdges.Bottom));
        player.Origin = door.Origin - (40, 6);
        player.Velocity = Vector.NULL_VECTOR;
        camera.FocusOn = player;
        camera.SetOrigin((left + 128, 1152), false);
        return door;
    }

    internal static void CrossPanel(PackagedStage stage, BossDoor door)
    {
        int opens = 0, closes = 0;
        door.OpeningEvent += _ => opens++;
        door.ClosedEvent += _ => closes++;
        for (int i = 0; i < 90 && !stage.Game.Player.CrossingBossDoor; i++) stage.Tick(Keys.RIGHT);
        Assert.True(stage.Game.Player.CrossingBossDoor);
        for (int i = 0; i < 420 && stage.Game.Player.CrossingBossDoor; i++) stage.Tick();
        Assert.False(stage.Game.Player.CrossingBossDoor);
        Assert.Equal((1, 1), (opens, closes));
        Assert.Equal(BossDoorState.READY, door.State);
        Assert.True(stage.Game.Player.Origin.X > door.Origin.X);
    }

    internal static void EnterChamber(PackagedStage stage)
    {
        var engine = stage.Game;
        var doctor = Assert.IsType<DoctorDoppler>(engine.Boss);
        Assert.False(doctor.Alive || doctor.Spawning || engine.BossBattle);
        // Scan the two camera columns around $48/01 before reaching the
        // final door. Only $48/00 owns the fight after the door closes.
        engine.Camera.FocusOn = null;
        engine.Player.Origin = (2336, 1207);
        engine.Camera.SetOrigin(2336, 1152, false);
        stage.Tick();
        engine.Player.Origin = (2368, 1207);
        engine.Camera.SetOrigin(2368, 1152, false);
        for (int i = 0; i < 10 && !doctor.Flash.Active; i++) stage.Tick();
        Assert.Equal(new StagePaletteFlashStep(0, StagePaletteDirection.FromBlack), doctor.Flash);
        Assert.False(doctor.Alive || doctor.Spawning || engine.BossBattle);
        var door = ApproachPanel(stage, 2552);
        Assert.True(door.StartBossBattle);
        CrossPanel(stage, door);
        Assert.True(engine.BossBattle);
        for (int i = 0; i < 10 && !doctor.Alive; i++) stage.Tick();
        Assert.Same(doctor, engine.Boss);
        Assert.True(doctor.Alive && engine.BossIntroducing && engine.Player.InputLocked);
    }
}
