using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private PaletteAnimation PlaceCameraPalette(string program, int delay = 0, bool holdLast = false, bool immediate = false)
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var actor = engine.Entities.Create<PaletteAnimation>(new
        {
            Origin = new Vector(200, 128),
            Program = program,
            InitialDelay = delay,
            InitializeImmediately = immediate,
            AdvanceOnInitialization = immediate,
            RequireLivingPlayer = false
        }).Target;
        actor.Prepare(new PaletteAnimationData
        {
            LoopFrame = holdLast ? -1 : 0,
            Frames = [new() { Duration = 5, Colors = [1] }, new() { Duration = 5, Colors = [2] }]
        });
        actor.Place(respawnable: !holdLast && !immediate);
        return actor;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CameraPaletteSlotsSeparateX2TimedSceneryFromSmallEffects(bool bounded)
    {
        PrepareX2PaletteStage(bounded);
        // X2/08 has a timed controller and an ordinary effect at the same
        // coordinates. X2/07's immediate overlay is also non-respawnable.
        var timed = PlaceCameraPalette("evening", delay: 7, holdLast: true);
        var normal = PlaceCameraPalette("normal");
        var overlay = PlaceCameraPalette("overlay", immediate: true);
        var delayedLoop = PlaceCameraPalette("delayed-loop", delay: 7);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.All(new[] { timed, normal, overlay, delayedLoop }, actor => Assert.True(actor.Alive));
        Assert.Equal(-7, timed.Remaining);
        Assert.Equal(bounded ? 0x1D18 : 0, timed.CameraEventSlotAddress);
        Assert.Equal(bounded ? 0x1818 : 0, normal.CameraEventSlotAddress);
        Assert.Equal(bounded ? 0x1838 : 0, overlay.CameraEventSlotAddress);
        Assert.Equal(bounded ? 0x1858 : 0, delayedLoop.CameraEventSlotAddress);
        if (!bounded)
        {
            Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
            return;
        }
        var events = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X2).Pool;
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.Equal(15, events.FreeCount);
        Assert.Equal(37, effects.FreeCount);
        timed.Kill();
        Assert.Equal(16, events.FreeCount);
        Assert.Equal(37, effects.FreeCount);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1PaletteSlotsSeparateControllersFromSmallEffects(bool bounded)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = bounded;
        var controller = PlaceCameraPalette("progress", holdLast: true);
        controller.UseControllerSlot = true;
        controller.SpawnOnCameraColumn = true;
        var normal = PlaceCameraPalette("cycling");
        normal.SpawnOnCameraColumn = true;
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(controller.Alive && normal.Alive);
        Assert.Equal(bounded ? 0x1D08 : 0, controller.CameraEventSlotAddress);
        Assert.Equal(bounded ? 0x1928 : 0, normal.CameraEventSlotAddress);
        if (bounded)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1D08, 16, 16, OriginalGame.X1).Pool;
            Assert.Equal(15, pool.FreeCount);
            controller.Kill();
            Assert.Equal(16, pool.FreeCount);
            Assert.Equal(1, engine.FindFreeX1SmallEffectSlot(31));
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CameraPaletteSlotsHonorExplicitPolicyForCustomPrograms(bool controller)
    {
        PrepareX2PaletteStage(true);
        var actor = PlaceCameraPalette("custom", delay: 7, holdLast: !controller);
        actor.UseControllerSlot = controller;
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(actor.Alive);
        Assert.Equal(controller ? 0x1D18 : 0x1818, actor.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, true)]
    [InlineData(OriginalGame.X3, false)]
    public void CameraPaletteSlotsKeepEffectFractionsAcrossSpawnAndReleaseOnDeath(OriginalGame game, bool bounded)
    {
        if (game == OriginalGame.X2) PrepareX2PaletteStage(bounded);
        else PrepareTerrainGroup(bounded, 0);
        var actor = PlaceCameraPalette("cycling");
        var effects = bounded ? SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool : null;
        if (effects != null)
        {
            var ram = new byte[8192];
            ram[0x1818 + 4] = 64;
            ram[0x1818 + 7] = 128;
            effects.RestoreVacantRecords(ram);
        }
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(actor.Spawning);
        Assert.Equal(bounded ? 0x1818 : 0, actor.CameraEventSlotAddress);
        var home = new Vector(200, 128);
        var expected = bounded ? new Vector(200.25, 128.5) : home;
        Assert.Equal(expected, actor.Origin);
        engine.CompleteGameplaySpawns();
        Assert.True(actor.Alive);
        Assert.Equal(expected, actor.Origin);
        Assert.Equal(home, actor.ProximitySpawnOrigin);
        if (effects == null)
        {
            Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
            return;
        }
        Assert.Equal(39, effects.FreeCount);
        actor.Kill();
        Assert.Equal(0, actor.CameraEventSlotAddress);
        Assert.Equal(40, effects.FreeCount);
        Assert.True(effects.TryAllocate(5000, out var reused));
        Assert.Equal(expected, reused.ApplyFractions(home));
    }

    [Theory]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X2, false)]
    [InlineData(OriginalGame.X3, false)]
    public void CameraPaletteSlotsRejectFullPoolUntilTheNextEntry(OriginalGame game, bool timed)
    {
        if (game == OriginalGame.X2) PrepareX2PaletteStage(true);
        else PrepareTerrainGroup(true, 0);
        var actor = PlaceCameraPalette("custom", delay: timed ? 7 : 0, holdLast: timed);
        var slots = timed
            ? SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, game)
            : SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        for (int i = 0; i < slots.Capacity; i++)
            Assert.True(slots.Pool.TryAllocate(5000 + i, out _));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.False(actor.Spawning);
        Assert.Equal(0, actor.CameraEventSlotAddress);
        slots.Pool.Release(5000, Vector.NULL_VECTOR);
        scanner.OnCameraUpdated();
        Assert.False(actor.Spawning);
        engine.Camera.SetOrigin(640, 128, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(320, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(actor.Spawning);
        Assert.Equal(slots.StartAddress, actor.CameraEventSlotAddress);
        Assert.False(slots.Pool.HasFree);
    }
}
