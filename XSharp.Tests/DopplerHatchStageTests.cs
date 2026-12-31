using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerHatchStageTests
{
    [Fact]
    public void OnlyTheOptionalModuleOwnsTheHatchProgram()
    {
        var content = new EnemyContentRegistry();
        Assert.False(content.TryCreateEntity("logic_x3_hatch", null!, default, out _));
        using var stage = new PackagedStage(false);

        content.RegisterModule(new X3BossesModule());
        Assert.Throws<InvalidOperationException>(() => content.TryCreateEntity("logic_x3_hatch", stage.Game, default, out _));
    }

    internal static void Approach(PackagedStage stage, int x = 1911, int y = 2781, Keys held = Keys.NONE)
    {
        var engine = stage.Game;
        var camera = engine.Camera;
        var player = engine.Player;
        var panel = Assert.Single(engine.Entities.OfType<DopplerHatch>());
        var controller = Assert.Single(engine.Entities.OfType<X3CameraBoundsController>());
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        void CameraTo(int y) => camera.SetOrigin(camera.Origin + new Vector(1792, y) - camera.LeftTop, false);
        Assert.False(panel.Alive);
        // Isolate the original one-pixel admission crossing separately
        // from the contact seed. No stage marker is manually spawned.
        CameraTo(2793);
        scanner.OnCameraUpdated();
        Assert.False(panel.Spawning || panel.Alive);
        CameraTo(2792);
        scanner.OnCameraUpdated();
        Assert.True(panel.Spawning || panel.Alive);
        Assert.Equal(new Vector(1911, 2760), panel.PixelOrigin);
        CameraTo(2688);
        controller.CompleteDoorScroll(true);
        controller.CompleteDoorScroll(false);
        Assert.True(controller.TrySetSceneBounds(new Box(1792, 2688, 256, 1120), out _));
        player.Origin = (x, y);
        player.Velocity = (0, -2.5);
        for (int i = 0; i < 6 && !panel.Control.Held; i++) stage.Tick(Keys.JUMP | held);
        Assert.True(panel.Control.Held,
            $"Contact at {player.Origin}, {camera.LeftTop}, panel {panel.Control.Phase}, input {player.InputLocked}");
        Assert.True(engine.FreezingSprites);
        Assert.True(player.InputLocked);
        if (engine.UseOriginalObjectSlots)
            Assert.InRange((int)panel.CameraEventSlotAddress, 0x1518, 0x17F8);
        else
            Assert.Equal(0, (int)panel.CameraEventSlotAddress);
    }

    [Fact]
    public void TheLiveHatchAdmitsItsNeighborAndRestoresSupportAfterClosure()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(13, 0, levelTest: true);
        var engine = stage.Game;
        for (int i = 0; i < 400 && engine.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var panel = Assert.Single(engine.Entities.OfType<DopplerHatch>());
        var transfer = Assert.Single(engine.Entities.OfType<X3PropellerTransfer>(), a => a.Program == 5);
        Approach(stage);
        var origin = engine.Player.Origin;
        for (int i = 0; i < 180 && !panel.Control.Closed; i++) stage.Tick();
        Assert.True(panel.Control.Closed, $"Camera {engine.Camera.LeftTop}, state {panel.Control.Phase}, player {engine.Player.Origin}");
        Assert.Equal(2560, engine.Camera.Top.Floor());
        Assert.True(transfer.Alive);
        Assert.InRange((origin.Y - engine.Player.Origin.Y).Floor(), 47, 49);
        Assert.False(engine.FreezingSprites);
        for (int i = 0; i < 3; i++)
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", i + 1),
                engine.World.ForegroundLayout.GetMapFrom(new Vector(1895 + i * 16, 2760) + Consts.WORLD_OFFSET));
        for (int i = 0; i < 30 && panel.Alive; i++) stage.Tick();
        Assert.False(panel.Alive);
        Assert.True(engine.Player.Alive);
    }
}
