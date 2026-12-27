using System.Buffers.Binary;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static ChangeDynamicPropertyTrigger X1PlacementLine() => new()
    {
        Orientation = SplitterTriggerOrientation.VERTICAL,
        Property = DynamicProperty.OBJECT_TILE,
        Forward = 6,
        Backward = 5
    };

    private byte[] ReleaseX1Placement(LevelPackage package, Entity actor, Vector position, bool placed = true)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        var bank = actor switch
        {
            HeartTank => SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16),
            Jamminger => SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15),
            _ => CameraEventSpawner.X1EventSlots(engine)
        };
        actor.ApplyLevelProperty(nameof(Entity.Origin), position);
        actor.SpawnOnNear = placed;
        actor.Index = 71;
        Assert.True(bank.TryReserveUntilDeath(actor, out var slot));
        actor.CameraEventSlotAddress = slot.Address;
        bank.Pool.WriteRetainedWord(actor.Index, 12, 0xFB6A);
        bank.Pool.WriteRetainedByte(actor.Index, 11, 0x42);
        // The actor can move far away from the original event before removal.
        bank.ReleaseSlot(actor, (115, 124));
        return bank.Pool.VacantRecord(0).ToArray();
    }

    [Theory]
    [InlineData("00", 5344, 320, 0x36, 0, 0xFB7E)]
    [InlineData("00", 5520, 274, 0x36, 0, 0xFB83)]
    [InlineData("00", 5024, 384, 0x15, 0x56, 0xFB79)]
    [InlineData("07", 1618, 874, 0x0B, 0x20, 0xFB4C)]
    [InlineData("08", 5260, 692, 0x0B, 0x01, 0xFB4C)]
    public void X1SlotPlacementPreservesNativeEventOrdinalAcrossFamilies(
        string level, int x, int y, int id, int parameter, int link)
    {
        var package = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X1", level + ".xlevel"));
        Entity actor = id switch
        {
            0x36 => new Jamminger(),
            0x0B => new HeartTank(),
            _ => X1PlacementLine()
        };
        var record = ReleaseX1Placement(package, actor, (x, y));
        Assert.Equal(id, record[10]);
        Assert.Equal(parameter, record[11]);
        Assert.Equal(link, BinaryPrimitives.ReadUInt16LittleEndian(record.AsSpan(12)));
    }

    [Theory]
    [InlineData("disabled")]
    [InlineData("wrongOrdinal")]
    [InlineData("differentFamily")]
    [InlineData("differentSelector")]
    [InlineData("differentPosition")]
    [InlineData("duplicate")]
    [InlineData("invalidParameter")]
    [InlineData("unplaced")]
    public void X1SlotPlacementLeavesUnverifiedLinksAndParametersUntouched(string reason)
    {
        var fixture = LevelPackageTests.Fixture();
        var row = new JsonObject
        {
            ["index"] = 0, ["type"] = 0, ["id"] = 11, ["subtype"] = 32, ["match"] = 0,
            ["x"] = 144, ["y"] = 96, ["flags"] = 0
        };
        var events = new JsonArray(row);
        fixture["events/native.json"] = events;
        switch (reason)
        {
            case "disabled": fixture["level.json"]["nativeControllers"] = false; break;
            case "wrongOrdinal": row["index"] = 1; break;
            case "differentFamily": row["type"] = 2; break;
            case "differentSelector": row["id"] = 5; break;
            case "differentPosition": row["y"] = 97; break;
            case "duplicate":
                var twin = row.DeepClone();
                twin["index"] = 1;
                events.Add(twin);
                break;
            case "invalidParameter": row["subtype"] = 0x21; break;
        }
        using var archive = LevelPackageTests.Archive(fixture);
        var record = ReleaseX1Placement(LevelPackage.Read(archive), new HeartTank(), (144, 96), reason != "unplaced");
        Assert.Equal(0x42, record[11]);
        Assert.Equal(0xFB6A, BinaryPrimitives.ReadUInt16LittleEndian(record.AsSpan(12)));
    }
}
