using System.Buffers.Binary;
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
    private byte[] PrepareX2LineImport(ushort left, ushort top)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)4);
        var type = typeof(ChangeDynamicPropertyTrigger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Target().Origin = (left + 128, top + 112);
        engine.Camera.SetOrigin(left + 128, top + 128, false);

        var ram = new byte[8192];
        ram[0x1FAD] = ram[0xD1] = ram[0xD2] = 4;
        ram[0x9D9] = ram[0x1E59] = 2;
        ram[0x9FF] = 18;
        ram[0x1E58] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1E5D), left);
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1E60), top);
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1E7A), left);
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1E7C), top);
        return ram;
    }

    [Fact]
    public void X2ImportedDynamicLinesKeepSparseSlotsAndRetireAgainstCurrentScroll()
    {
        var ram = PrepareX2LineImport(2534, 1385);
        ChangeDynamicPropertyTrigger Place(int y) => engine.AddChangeDynamicPropertyTrigger((2512, y),
            DynamicProperty.OBJECT_TILE, 3, 2, SplitterTriggerOrientation.VERTICAL, true).Target;
        var upper = Place(1376);
        var lower = Place(1632);
        engine.CompleteGameplaySpawns();
        // The checkpoint's own scan has reserved the first two consecutive records.
        engine.RestartImportedCameraEvents([]);
        Assert.Equal(0x1D28, lower.CameraEventSlotAddress);
        var crossings = new List<SplitterTriggerDirection>();
        lower.SplitterTriggerEvent += (_, _, side) => crossings.Add(side);

        // Stag has a free record with a stale selector between two live lines.
        // Bytes +4 and +7 are unrelated to the integer placement.
        Convert.FromHexString("01020000F7D009056005152347FB0000").CopyTo(ram, 0x1D18);
        Convert.FromHexString("0000000002D009056005152347FB0000").CopyTo(ram, 0x1D28);
        Convert.FromHexString("01020000E3D00909600615234CFB0000").CopyTo(ram, 0x1D38);
        engine.RestartImportedCameraEvents([], ram);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X2).Pool;
        Assert.True(upper.Alive && lower.Alive);
        Assert.False(upper.Spawning || lower.Spawning);
        Assert.Equal(0x1D18, upper.CameraEventSlotAddress);
        Assert.True(slots.IsVacant(1));
        Assert.Equal(0x1D38, lower.CameraEventSlotAddress);
        Assert.Equal(new Vector(2512, 1632), lower.Origin);
        Assert.Equal(SplitterTriggerDirection.FORWARD, upper.LastObservedSide(engine.Player));
        Assert.Equal(SplitterTriggerDirection.FORWARD, lower.LastObservedSide(engine.Player));
        Assert.Empty(crossings);

        engine.Camera.SetOrigin(2542 + 128, 1346 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(lower.Alive);
        lower.PreThink();
        lower.DoFrame();
        engine.Camera.SetOrigin(2540 + 128, 1342 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(upper.Alive);
        Assert.True(lower.KilledOnOffscreen);
        Assert.False(lower.Alive || lower.Spawning || lower.MarkedToRemove);
        Assert.True(slots.IsVacant(2));
        Assert.Empty(crossings);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void X2ImportedDynamicLinePreservesFirstVisitAndReleasesBeforeSameBandClaim(byte phase)
    {
        // At left 479 the old marker still lies exactly 64 pixels behind the camera.
        var ram = PrepareX2LineImport(479, 128);
        ChangeDynamicPropertyTrigger Place(int x) => engine.AddChangeDynamicPropertyTrigger((x, 192),
            DynamicProperty.OBJECT_TILE, 0, 0, SplitterTriggerOrientation.HORIZONTAL, true).Target;
        var old = Place(415);
        var next = Place(736);
        engine.CompleteGameplaySpawns();
        var crossings = new List<SplitterTriggerDirection>();
        old.SplitterTriggerEvent += (_, _, side) => crossings.Add(side);
        ram[0x1D18] = 1;
        ram[0x1D19] = ram[0x1D1A] = phase;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1D1D), 415);
        ram[0x1D20] = 192;
        ram[0x1D22] = 0x18;
        engine.RestartImportedCameraEvents([], ram);
        Assert.Equal(phase == 0, old.Spawning);
        Assert.Equal(phase == 2, old.Alive);
        Assert.False(next.Spawning || next.Alive);
        Assert.Empty(crossings);
        if (phase == 0)
        {
            Assert.Null(old.LastObservedSide(engine.Player));
            engine.CompleteGameplaySpawns();
        }
        else
            Assert.Equal(SplitterTriggerDirection.BACKWARD, old.LastObservedSide(engine.Player));

        engine.Player.Origin = (608, 192);
        old.PreThink();
        old.DoFrame();
        Assert.Equal(SplitterTriggerDirection.FORWARD, old.LastObservedSide(engine.Player));
        if (phase == 0)
            Assert.Empty(crossings);
        else
            Assert.Equal(SplitterTriggerDirection.FORWARD, Assert.Single(crossings));
        Assert.True(old.Alive && !old.MarkedToRemove);
        engine.Camera.SetOrigin(480 + 128, 128 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(old.KilledOnOffscreen);
        Assert.False(old.Alive || old.Spawning);
        Assert.True(next.Spawning);
        Assert.Equal(0x1D18, next.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData("wrong-stage")]
    [InlineData("partial-scroll")]
    [InlineData("reserved-phase")]
    [InlineData("reserved-side")]
    [InlineData("different-values")]
    [InlineData("ambiguous")]
    public void X2ImportedDynamicLinesLeaveTheCheckpointScanIntactWhenUnconfirmed(string condition)
    {
        var ram = PrepareX2LineImport(128, 128);
        ChangeDynamicPropertyTrigger Place() => engine.AddChangeDynamicPropertyTrigger((256, 192),
            DynamicProperty.PALETTE, 1, 7, SplitterTriggerOrientation.HORIZONTAL, true).Target;
        var line = Place();
        Convert.FromHexString("0102020000000100C0001A7100000000").CopyTo(ram, 0x1D48);
        switch (condition)
        {
            case "wrong-stage": ram[0x1FAD]++; break;
            case "partial-scroll": ram[0x1E7A]++; break;
            case "reserved-phase": ram[0x1D49] = 4; break;
            case "reserved-side": ram[0x1D4A] = 1; break;
            case "different-values": ram[0x1D53] = 0x17; break;
            case "ambiguous": Place(); break;
        }
        engine.CompleteGameplaySpawns();
        engine.RestartImportedCameraEvents([], ram);
        Assert.True(line.Spawning);
        Assert.False(line.Alive);
        Assert.Equal(0x1D18, line.CameraEventSlotAddress);
        Assert.Null(line.LastObservedSide(engine.Player));
    }
}
