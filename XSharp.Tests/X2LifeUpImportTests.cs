using System.Buffers.Binary;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2PlacedLifeHasOneExportedEntityForEachReviewedExtraLife()
    {
        int count = 0;
        for (int stage = 0; stage < 13; stage++)
        {
            using var archive = OpenCameraPackage(stage.ToString("D2"), "X2");
            using var native = archive.GetEntry("events/native.json")!.Open();
            using var entries = archive.GetEntry("entities/entities.json")!.Open();
            using var events = JsonDocument.Parse(native);
            using var entities = JsonDocument.Parse(entries);
            var markers = events.RootElement.EnumerateArray().Where(row =>
                row.GetProperty("type").GetInt32() == 0 && row.GetProperty("id").GetInt32() == 4).ToArray();
            var placements = entities.RootElement.EnumerateArray().Where(e =>
                e.GetProperty("ClassName").GetString() == "life_up").Select(e =>
                JsonLevelLoader.Position(e.GetProperty("Properties").GetProperty("origin"))).ToArray();
            Assert.Equal(markers.Length, placements.Length);
            foreach (var marker in markers)
            {
                Assert.Equal(0x80, marker.GetProperty("subtype").GetInt32());
                Assert.Single(placements, placement => placement == JsonLevelLoader.Position(marker));
                count++;
            }
        }
        Assert.Equal(19, count);
    }

    private byte[] PrepareLifeScene(bool pending = false, bool native = true)
    {
        using var zip = OpenCameraPackage("01", "X2");
        var fixture = LevelPackageTests.Fixture();
        foreach (string path in new[] { "level.json", "events/native.json" })
        {
            using var stream = zip.GetEntry(path)!.Open();
            fixture[path] = JsonNode.Parse(stream)!;
        }
        fixture["level.json"]["nativeControllers"] = native;
        using var archive = LevelPackageTests.Archive(fixture);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, LevelPackage.Read(archive));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)1);

        var ram = new byte[8192];
        ram[0x1FAD] = 1;
        ram[0x9D9] = 2;
        // Synthetic occupancy of row 2. The first two rows are vacant.
        // A stale or moving coordinate must never replace the link to marker 10.
        var record = ram.AsSpan(0x1578, 48);
        record[0] = 1;
        record[4] = 23;
        record[7] = 11;
        BinaryPrimitives.WriteUInt16LittleEndian(record[5..], 848);
        BinaryPrimitives.WriteUInt16LittleEndian(record[8..], pending ? (ushort)688 : (ushort)691);
        record[10] = 4;
        record[11] = 0x80;
        BinaryPrimitives.WriteUInt16LittleEndian(record[12..], 0xFA02 + 10 * 5);
        BinaryPrimitives.WriteInt16LittleEndian(record[28..], -275);
        if (!pending)
        {
            record[1] = record[2] = 2;
            record[3] = 1;
            record[0x0F] = 0x80;
            record[0x13] = 2;
            BinaryPrimitives.WriteUInt16LittleEndian(record[0x14..], 0xBB2C);
            record[0x16] = 0x11;
            record[0x17] = 1;
            record[0x1E] = 55;
            BinaryPrimitives.WriteUInt16LittleEndian(record[0x20..], 0xE34D);
            record[0x26] = 255;
            record[0x2F] = 2;
        }
        return ram;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2PlacedLifeImportsOnlyItsLinkedStageOwnerAndKeepsTheUnmovedMarker(bool pending)
    {
        var slots = PrepareLifePlacement();
        var ram = PrepareLifeScene(pending);
        var life = engine.AddLifeUp((848, 688));
        var other = engine.AddLifeUp((848, 691));
        engine.RestartImportedCameraEvents([], ram);
        Assert.Equal(0x1578, life.CameraEventSlotAddress);
        Assert.True(slots.Pool.IsVacant(0) && slots.Pool.IsVacant(1));
        Assert.Equal(15, slots.Pool.FreeCount);
        Assert.Equal(pending, life.Spawning);
        Assert.Equal(!pending, life.Alive);
        Assert.False(other.Spawning || other.Alive);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(848 * 256 + 23),
            FixedSingle.FromSubpixels((pending ? 688 : 691) * 256 + 11)), life.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(275)), life.Velocity);
        Assert.False(life.Visible);
        if (!pending)
            Assert.Equal(6, life.CurrentAnimation.CurrentFrame);

        var frame = new MovieSceneActors.Frame(engine);
        Assert.Equal(0x1578, Assert.Single(frame.OwnedSlots(life)));
        var details = JsonSerializer.SerializeToElement(frame.State(life));
        Assert.Equal(4, details.GetProperty("dispatch").GetInt32());
        Assert.Equal(new[] { 848 << 16, 688 << 16 }, details.GetProperty("marker").Deserialize<int[]>());
        Assert.Equal(pending ? 0 : 2, details.GetProperty("phase").GetInt32());
        Assert.Equal(pending ? 0 : 2, details.GetProperty("movement").GetInt32());
        Assert.Equal(!pending, details.GetProperty("launched").GetBoolean());

        engine.Camera.SetOrigin(848, 688, false);
        engine.CompleteGameplaySpawns();
        Vector before = life.Origin;
        TickRecoveryActor(life);
        Assert.True(life.Visible);
        Assert.Equal(before + (0, FixedSingle.FromSubpixels(pending ? 0 : 330)), life.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(pending ? 275 : 330)), life.Velocity);
        Assert.Equal(pending ? 0 : 7, life.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2PlacedLifeResumesSupportedAndTerminalDescentWithoutOneExtraSetup(bool supported)
    {
        PrepareLifePlacement();
        var ram = PrepareLifeScene();
        var record = ram.AsSpan(0x1578, 48);
        BinaryPrimitives.WriteInt16LittleEndian(record[28..], -1280);
        if (supported)
        {
            record[2] = record[0x2B] = 4;
            record[0x26] = 0xF0;
            record[0x2F] = 0;
        }
        var life = engine.AddLifeUp((848, 688));
        engine.RestartImportedCameraEvents([], ram);
        Assert.True(life.Alive);
        var before = life.Origin;
        engine.Camera.SetOrigin(848, 688, false);
        TickRecoveryActor(life);
        // The unsupported floor recheck returns first. In flight the move
        // spends 1,335 subpixels before the stored velocity caps at five.
        Assert.Equal(before + (0, FixedSingle.FromSubpixels(supported ? 0 : 1335)), life.Origin);
        Assert.Equal(new Vector(0, supported ? 0 : 5), life.Velocity);
        Assert.Equal(supported ? 6 : 7, life.CurrentAnimation.CurrentFrame);
        Assert.Equal(!supported, life.Visible);
    }

    [Theory]
    [InlineData(0, 0)]      // Stale inactive row.
    [InlineData(0, 0x81)]   // Restricted controller.
    [InlineData(1, 4)]      // Collection has already run.
    [InlineData(2, 6)]
    [InlineData(3, 0)]
    [InlineData(5, 0)]      // Foreign horizontal position.
    [InlineData(10, 2)]     // A health item.
    [InlineData(11, 0)]     // A dynamic drop.
    [InlineData(11, 0x82)]
    [InlineData(12, 0x33)]  // Unaligned event link.
    [InlineData(12, 0x2F)]  // Another selector.
    [InlineData(12, 0xE3)]  // A different $04/$80 in the same stage.
    [InlineData(0x0F, 0)]
    [InlineData(0x13, 0)]
    [InlineData(0x14, 0x2D)]
    [InlineData(0x16, 0x12)]
    [InlineData(0x17, 0)]
    [InlineData(0x1A, 1)]
    [InlineData(0x1D, 1)]
    [InlineData(0x1E, 0)]
    [InlineData(0x20, 0x82)]
    [InlineData(0x26, 239)] // A timed drop cannot be a placed extra life.
    [InlineData(0x28, 1)]   // Collider belongs to the collector.
    [InlineData(0x2F, 0)]   // A completed landing cannot retain $FF.
    public void X2PlacedLifeRejectsUnprovenOwners(int offset, byte value)
    {
        var slots = PrepareLifePlacement();
        var ram = PrepareLifeScene();
        ram[0x1578 + offset] = value;
        var item = engine.AddLifeUp((848, 688));
        engine.RestartImportedCameraEvents([], ram);
        Assert.False(item.Alive || item.Spawning);
        Assert.Equal(0, item.CameraEventSlotAddress);
        Assert.Equal(16, slots.Pool.FreeCount);
    }

    [Theory]
    [InlineData("wrong-stage")]
    [InlineData("non-native")]
    [InlineData("duplicate-source")]
    [InlineData("duplicate-placement")]
    [InlineData("occupied-slot")]
    public void X2PlacedLifeRejectsAmbiguityAndPreservesExistingSlotOwners(string scenario)
    {
        var slots = PrepareLifePlacement();
        var ram = PrepareLifeScene(native: scenario != "non-native");
        var life = engine.AddLifeUp((848, 688));
        switch (scenario)
        {
            case "wrong-stage": ram[0x1FAD] = 2; break;
            case "duplicate-source": ram.AsSpan(0x1578, 48).CopyTo(ram.AsSpan(0x15A8, 48)); break;
            case "duplicate-placement": engine.AddLifeUp((848, 688)); break;
            case "occupied-slot": Assert.True(slots.Pool.TryAllocateAt(1000, 2, out _)); break;
        }
        engine.RestartImportedCameraEvents([], ram);
        Assert.False(life.Alive || life.Spawning);
        Assert.Equal(0, life.CameraEventSlotAddress);
        Assert.Equal(scenario == "occupied-slot" ? 15 : 16, slots.Pool.FreeCount);
    }
}
