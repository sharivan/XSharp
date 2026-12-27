using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2CameraLockReleasesBeforeTheNewlyExposedColumnClaimsItsSlot()
    {
        PrepareCameraLocks(rows: [], game: "X2");
        var previous = engine.AddCameraLockTrigger(new Box(383, 128, 32, 64), [], Vector.NULL_VECTOR).Target;
        var next = engine.AddCameraLockTrigger(new Box(736, 128, 32, 64), [], Vector.NULL_VECTOR).Target;
        engine.CompleteGameplaySpawns();
        engine.Camera.SetOrigin(256 + 128, 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(previous.Spawning);
        Assert.Equal(0x1D18, previous.CameraEventSlotAddress);
        engine.CompleteGameplaySpawns();

        // Right 415 equals the inclusive near edge of the old view.
        engine.Camera.SetOrigin(479 + 128, 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(previous.Alive);
        Assert.False(next.Spawning || next.Alive);
        previous.PreThink();
        previous.DoFrame();
        engine.Camera.SetOrigin(480 + 128, 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(previous.KilledOnOffscreen);
        Assert.False(previous.MarkedToRemove || previous.Alive || previous.Spawning);
        Assert.Equal(0, previous.CameraEventSlotAddress);
        Assert.True(next.Spawning);
        Assert.Equal(0x1D18, next.CameraEventSlotAddress);
    }

    [Fact]
    public void X2CameraLockUsesTheNewVerticalScrollAndTheTopOfTheWholeRegion()
    {
        PrepareCameraLocks(rows: [], game: "X2");
        var region = engine.AddCameraLockTrigger(new Box(1952, 800, 32, 144), [], Vector.NULL_VECTOR).Target;
        engine.CompleteGameplaySpawns();
        engine.Camera.SetOrigin(1981, 888, false);
        engine.NotifyCameraUpdated();
        Assert.True(region.Spawning);
        engine.CompleteGameplaySpawns();
        engine.Camera.SetOrigin(1981, 481 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(region.Alive);
        region.PreThink();
        region.DoFrame();
        engine.Camera.SetOrigin(1981, 480 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(region.KilledOnOffscreen);
        Assert.False(region.MarkedToRemove || region.Alive || region.Spawning);
        Assert.Equal(0, region.CameraEventSlotAddress);
    }

    private byte[] PrepareX2LinkedLocks()
    {
        var ram = PrepareX2LineImport(1104, 640);
        var type = typeof(CameraLockTrigger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };

        // Stage 2 marks the same lock twice. The selector and cached rectangle
        // are identical. WRAM admission rows 12 and 13 identify the placements.
        using var zip = OpenCameraPackage("02", "X2");
        var fixture = LevelPackageTests.Fixture();
        foreach (string path in new[] { "level.json", "events/native.json" })
        {
            using var stream = zip.GetEntry(path)!.Open();
            fixture[path] = JsonNode.Parse(stream)!;
        }
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)2);
        ram[0x1FAD] = 2;
        Convert.FromHexString("0102000098F0C0034002000143FA0000").CopyTo(ram, 0x1D48);
        Convert.FromHexString("0100000000D00400800200013EFA0000").CopyTo(ram, 0x1D58);
        return ram;
    }

    [Fact]
    public void X2ImportedCameraLocksRestoreRowIdentitySparseOwnersAndVisitPhase()
    {
        var ram = PrepareX2LinkedLocks();
        var bounds = new Box(1232, 640, 32, 320);
        var upper = engine.AddCameraLockTrigger(bounds, [], Vector.NULL_VECTOR).Target;
        var lower = engine.AddCameraLockTrigger(bounds, [], (0, 256)).Target;
        engine.CompleteGameplaySpawns();
        engine.RestartImportedCameraEvents([], ram);
        Assert.True(lower.Alive && !lower.Spawning);
        Assert.True(upper.Spawning && !upper.Alive);
        Assert.Equal(0x1D48, lower.CameraEventSlotAddress);
        Assert.Equal(0x1D58, upper.CameraEventSlotAddress);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X2).Pool;
        Assert.True(slots.IsVacant(0));
        Assert.False(slots.IsVacant(3) || slots.IsVacant(4));
    }

    [Theory]
    [InlineData(0x1D48, 2)] // Not an ordinary allocation.
    [InlineData(0x1D49, 1)] // Reserved lock dispatch.
    [InlineData(0x1D4D, 0)] // Outside the cached rectangle directory.
    [InlineData(0x1D53, 2)] // Wrong selector for the saved row.
    [InlineData(0x1D54, 0x44)] // Misaligned admission row.
    [InlineData(0x1D54, 0x3E)] // Two owners for the same marker.
    [InlineData(0x1D5D, 0xD1)] // Pending marker differs from its source.
    public void X2ImportedCameraLockRejectsUnprovenRowsAsAGroup(int offset, byte value)
    {
        var ram = PrepareX2LinkedLocks();
        ram[offset] = value;
        var bounds = new Box(1232, 640, 32, 320);
        var upper = engine.AddCameraLockTrigger(bounds, [], Vector.NULL_VECTOR).Target;
        var lower = engine.AddCameraLockTrigger(bounds, [], (0, 256)).Target;
        engine.CompleteGameplaySpawns();
        engine.RestartImportedCameraEvents([], ram);
        Assert.True(upper.Spawning);
        Assert.Equal(0x1D18, upper.CameraEventSlotAddress);
        Assert.False(lower.Alive);
        Assert.NotEqual(0x1D48, lower.CameraEventSlotAddress);
        Assert.NotEqual(0x1D58, upper.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData(0x01, "PastX")]
    [InlineData(0x41, "PastY")]
    [InlineData(0x81, "AtOrBeforeX")]
    [InlineData(0xC1, "AtOrBeforeY")]
    public void X2CheckpointMovieActorDescribesTheManagedMarker(int parameter, string activation)
    {
        var marker = PrepareCheckpointTrigger(parameter, 0);
        var state = X2MovieActor(marker);
        Assert.Equal(activation, state.GetProperty("activation").GetString());
        Assert.Equal(1, state.GetProperty("target").GetInt32());
        Assert.False(marker.Triggered);
    }
}
