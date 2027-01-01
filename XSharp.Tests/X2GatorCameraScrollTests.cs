using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Gator Capsule states 206, 332 and 374. Each $1E5D crosses a column
    // before the tracking coordinate reaches it. The camera pass reserves
    // $0D18 with the new body still awaiting its first dispatch.
    [Theory]
    [InlineData(91, 539, 95, 538, 32, 372, 668, 0x57)]
    [InlineData(506, 544, 510, 544, 16, 768, 616, 0x3F)]
    [InlineData(636, 512, 639, 512, 60, 912, 616, 0x3F)]
    public void X2GatorCameraAdmitsTheEnteringColumnOnTheVisiblePulse(
        int oldX, int oldY, int x, int y, int remaining, int actorX, int actorY, ushort type)
    {
        PrepareX2CameraPool(true);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)8);
        Prepare(type == 0x57 ? typeof(TubamailS) : typeof(Tiranos));
        Target();
        Assert.True(engine.Content.TryCreate(engine.CurrentGame, type, engine, 0, (actorX, actorY), out var enemy));
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        FinishSpawn(dispatcher);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var shake = SpawnTestController<ScreenShake>();
        shake.UseSourceLogicClock = true;
        shake.AffectBackground = false;
        shake.DurationVariationMask = 31;
        shake.RepeatInterval = 64;
        shake.MaximumPlayerX = 3840;
        shake.RestorePulse((byte)(remaining + 1), 1, true);

        var camera = engine.Camera;
        engine.CameraConstraintsBox = new Box(0, 0, 1024, 1024);
        camera.SetOrigin(oldX + 128, oldY + 128, false);
        scanner.OnCameraUpdated();
        Assert.False(enemy.Spawning || enemy.Alive);

        shake.AdvancePulse();
        camera.MoveToLeftTop(new Vector(x, y));
        camera.PostThink();
        Assert.Equal(new Vector(oldX, oldY), camera.PreviousScroll);
        Assert.Equal(new Vector(x, y), camera.LeftTop);
        Assert.Equal(new Vector(x + 2, y), camera.EventScroll);
        scanner.OnCameraUpdated();
        Assert.True(enemy.Spawning);
        Assert.False(enemy.Alive);
        Assert.Equal(100, dispatcher.LinkedEnemyPriority(Assert.IsAssignableFrom<Sprite>(enemy)));

        // The next camera update preserves the published register, even
        // though this pulse has already returned to its zero half-cycle.
        shake.AdvancePulse();
        camera.PostThink();
        Assert.Equal(new Vector(x + 2, y), camera.PreviousScroll);
        Assert.Equal(camera.LeftTop, camera.EventScroll);
    }

    [Theory]
    [InlineData(0, 2, 0, true)]
    [InlineData(0, 2, 1, true)]
    [InlineData(0, 2, 2, false)]
    [InlineData(0, 4, 0, false)]
    [InlineData(4, 2, 0, false)]
    [InlineData(2, 4, 0, true)]
    public void X2GatorImportsPreviousScrollOnlyForStageSetupOrTracking(byte mode, byte task, byte phase, bool restore)
    {
        WarmGatorScenery();
        var ram = GatorReady();
        ram[0xD0] = 2;
        ram[0xD1] = 4;
        ram[0xD2] = task;
        ram[0xD3] = phase;
        ram[0x1E59] = mode;
        GatorWord(ram, 0x1E7A, 120);
        GatorWord(ram, 0x1E7C, 288);
        var previous = engine.Camera.PreviousScroll;
        engine.RestoreX2Scenery(ram);
        Assert.Equal(restore ? new Vector(120, 288) : previous, engine.Camera.PreviousScroll);
    }

    [Fact]
    public void X2GatorReadyAndActiveImportsReplaceTheWarmupScrollWithoutAddingAPulseTwice()
    {
        var (_, shake) = WarmGatorScenery();
        var ram = GatorReady();
        ram[0x1E59] = 2;
        GatorWord(ram, 0x1E7C, 512);
        var camera = engine.Camera;
        camera.SetOrigin(128, 672, false);
        camera.PostThink();
        engine.RestoreX2Scenery(ram);
        camera.SetOrigin(128, 640, false);
        Assert.Equal(new Vector(0, 512), camera.PreviousScroll);
        Assert.Equal(camera.LeftTop, camera.EventScroll);

        // The active pulse in state 182 is already in the published X.
        GatorWord(ram, 0x1E5D, 17);
        GatorWord(ram, 0x1E60, 544);
        GatorWord(ram, 0x1E7A, 12);
        GatorWord(ram, 0x1E7C, 544);
        ram[0x1E88] = ram[0x1E8E] = ram[0x1E90] = 1;
        ram[0x1E89] = 56;
        ram[0x1E92] = 2;
        var pulse = engine.RestoreX2Scenery(ram);
        camera.SetOrigin(new Vector(17 + 128, 544 + 128) - pulse, false);
        Assert.Equal(new Vector(12, 544), camera.PreviousScroll);
        Assert.Equal(new Vector(15, 544), camera.LeftTop);
        Assert.Equal(new Vector(17, 544), camera.EventScroll);
        shake.AdvancePulse();
        camera.PostThink();
        Assert.Equal(new Vector(17, 544), camera.PreviousScroll);
        Assert.Equal(camera.LeftTop, camera.EventScroll);
    }

    [Theory]
    [InlineData(8, false)]
    [InlineData(1, true)]
    public void X2CustomPresentationShakesLeaveTheEventScanAlone(ushort stage, bool sourceClock)
    {
        var (_, shake) = WarmGatorScenery();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        shake.UseSourceLogicClock = sourceClock;
        Assert.Equal(new Vector(2, 0), shake.CameraShakeOffset);
        engine.Camera.PostThink();
        Assert.Equal(engine.Camera.LeftTop, engine.Camera.EventScroll);
    }
}
