using System.Buffers.Binary;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private byte[] PrepareX2Bg3Slot(bool bounded = true, bool native = true, bool matching = true)
    {
        PrepareX2CameraPool(bounded);
        Target();
        using var zip = OpenCameraPackage("04", "X2");
        var fixture = LevelPackageTests.Fixture();
        foreach (string path in new[] { "level.json", "events/native.json" })
        {
            using var stream = zip.GetEntry(path)!.Open();
            fixture[path] = JsonNode.Parse(stream)!;
        }
        fixture["level.json"]["nativeControllers"] = native;
        if (!matching) fixture["level.json"]["sourceSha1"] = new string('0', 40);
        using var archive = LevelPackageTests.Archive(fixture);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, LevelPackage.Read(archive));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) 4);

        var ram = new byte[8192];
        ram[0x1FAD] = 4;
        ram[0x9D9] = 2;
        // Stage 04 marker 27. The fractional Y is a retained byte, outside
        // the placement's integer coordinates.
        var row = ram.AsSpan(0x1838, 32);
        row[0] = row[1] = 1;
        row[7] = 192;
        row[10] = 0x3E;
        BinaryPrimitives.WriteUInt16LittleEndian(row[5..], 912);
        BinaryPrimitives.WriteUInt16LittleEndian(row[8..], 1696);
        BinaryPrimitives.WriteUInt16LittleEndian(row[12..], 0xFA02 + 5 * 27);
        return ram;
    }

    [Fact]
    public void X2Bg3SlotKeepsTheFirstTwoDustAllocationsAndTheirRetainedFractions()
    {
        var ram = PrepareX2Bg3Slot();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        foreach (int i in new[] { 0, 2, 3 })
        {
            int address = 0x1818 + i * 32;
            ram[address] = 0x81;
            ram[address + 1] = 4;
            ram[address + 10] = 0x33;
            Assert.True(pool.TryRestoreOwner(1000 + i, address, ram.AsSpan(address, 32)));
        }
        ram[0x1898 + 7] = 128;
        ram[0x18B8 + 7] = 16;
        pool.RestoreVacantRecords(ram);
        engine.RestoreX2Scenery(ram);
        Assert.True(pool.TryAllocate(1010, out var kick));
        Assert.Equal(new SnesObjectSlot(0x1898, 0, 128), kick);
        var flash = kick.ApplyFractions((2691, 1483));
        Assert.Equal(379776, flash.Y.RawValue >> 8);
        pool.Release(1010, flash);

        Assert.True(pool.TryAllocate(1011, out var first));
        Assert.Equal(kick, first);
        var dust = new X2DustMotion();
        dust.Initialize(first.ApplyFractions((2703, 1438)));
        for (int i = 0; i < 20; i++) dust.Step();
        Assert.Equal(364896, dust.Origin.Y.RawValue >> 8);
        Assert.True(pool.TryAllocate(1012, out var second));
        Assert.Equal(new SnesObjectSlot(0x18B8, 0, 16), second);
        Assert.Equal(355856, second.ApplyFractions((2724, 1390)).Y.RawValue >> 8);
        for (int i = 0; i < 4; i++) dust.Step();
        pool.Release(1011, dust.Origin);
        Assert.True(pool.TryAllocate(1013, out var next));
        Assert.Equal(new SnesObjectSlot(0x1898, 0, 192), next);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0x80)]
    public void X2Bg3SlotRestoresTheAlternateMarkerOnceAndKeepsItWhileGated(byte restricted, byte gate)
    {
        var ram = PrepareX2Bg3Slot();
        ram[0x1F29] = restricted;
        ram[0x1F3F] = gate;
        var record = ram.AsSpan(0x1CF8, 32);
        ram.AsSpan(0x1838, 32).CopyTo(record);
        ram[0x1838] = ram[0x1839] = 0; // Unoccupied record still contains $3E.
        BinaryPrimitives.WriteUInt16LittleEndian(record[5..], 1248);
        BinaryPrimitives.WriteUInt16LittleEndian(record[8..], 1536);
        BinaryPrimitives.WriteUInt16LittleEndian(record[12..], 0xFA02 + 5 * 36);

        engine.RestoreX2Scenery(ram);
        engine.RestoreX2Scenery(ram);
        var marker = Assert.Single(engine.Entities.Where(e => e.CameraEventSlotAddress == 0x1CF8));
        Assert.True(marker.Alive && marker.UpdateAfterCamera);
        Assert.Equal(1248, marker.Origin.X.Floor());
        Assert.Equal(1536 * 256 + 192, marker.Origin.Y.RawValue >> 8);
        for (int i = 0; i < 30; i++) StepScenery(marker);
        Assert.False(marker.MarkedToRemove);
        var frame = new MovieSceneActors.Frame(engine);
        Assert.Equal(0x1CF8, Assert.Single(frame.OwnedSlots(marker)));
        Assert.Equal(0x3E, JsonSerializer.SerializeToElement(frame.State(marker)).GetProperty("dispatch").GetInt32());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(pool.IsVacant(1));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) 3);
        StepScenery(marker);
        Assert.True(marker.MarkedToRemove);
        Assert.True(pool.IsVacant(39));
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X2_STAG_SCENE")]
    [InlineData(3488, 78)]
    public void X2Bg3SlotSurvivesTheCaptureAndExplainsThePreHoldDustFractions(int samples, int expectedDust)
    {
        _ = PrepareX2Bg3Slot();
        string scene = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_STAG_SCENE")!;
        using var stream = File.OpenRead(Directory.Exists(scene) ? Path.Combine(scene, "scene-memory.bin") : scene);
        var ram = new byte[8192];
        stream.ReadExactly(ram);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        // Isolate $3E by reserving the other observed owners. Replay only
        // allocation requests, integer spawn coordinates and releases.
        for (int slot = 0x1818; slot < 0x1D18; slot += 32)
            if (ram[slot] != 0 && ram[slot + 10] != 0x3E)
                Assert.True(pool.TryRestoreOwner(slot, slot, ram.AsSpan(slot, 32)));
        pool.RestoreVacantRecords(ram);
        engine.RestoreX2Scenery(ram);
        var owner = Assert.Single(engine.Entities.Where(e => e.CameraEventSlotAddress == 0x1838));
        var active = new Dictionary<int, X2DustMotion>();
        int checkedDust = 0;
        bool beforeHold = true;
        for (int sample = 0; sample < samples; sample++)
        {
            if (sample != 0)
            {
                byte previous = ram[0x9CC];
                stream.ReadExactly(ram);
                if (ram[0x9CC] == previous) beforeHold = false;
            }
            Assert.Equal(1, ram[owner.CameraEventSlotAddress]);
            Assert.Equal(1, ram[owner.CameraEventSlotAddress + 1]);
            Assert.Equal(0x3E, ram[owner.CameraEventSlotAddress + 10]);
            Assert.Equal(0, ram[0x1F29]);
            Assert.Equal(0, ram[0x1F3F] & 0x80);
            Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x1E5D)) >> 1,
                BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBD)));
            Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x1E60)) >> 1,
                BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBF)));
            if (!beforeHold) continue;
            for (int slot = 0x1818; slot < 0x1D18; slot += 32)
            {
                var row = ram.AsSpan(slot, 32);
                if (row[0] == 0 || row[10] is not (0x10 or 0x31) || row[22] != 0x17)
                {
                    if (active.Remove(slot, out var finished))
                        pool.Release(slot, finished.Origin);
                    continue;
                }
                int x = BinaryPrimitives.ReadUInt16LittleEndian(row[5..]);
                int y = BinaryPrimitives.ReadUInt16LittleEndian(row[8..]);
                if (!active.TryGetValue(slot, out var dust))
                {
                    Assert.True(pool.TryAllocate(slot, out var selected));
                    Assert.Equal(slot, selected.Address);
                    dust = new X2DustMotion();
                    dust.Initialize(selected.ApplyFractions((x, y)));
                    active.Add(slot, dust);
                }
                else if (row[10] == 0x31)
                    dust.Step();
                Assert.Equal((x << 8) + row[4], dust.Origin.X.RawValue >> 8);
                Assert.Equal((y << 8) + row[7], dust.Origin.Y.RawValue >> 8);
                checkedDust++;
            }
        }
        Assert.Equal(stream.Length, stream.Position);
        Assert.Equal(expectedDust, checkedDust);
    }

    [Theory]
    [InlineData("unbounded")]
    [InlineData("custom")]
    [InlineData("revision")]
    [InlineData("stage")]
    [InlineData("pending")]
    [InlineData("bad-latch")]
    [InlineData("activity")]
    [InlineData("selector")]
    [InlineData("parameter")]
    [InlineData("position")]
    [InlineData("misaligned")]
    [InlineData("other-marker")]
    [InlineData("duplicate")]
    [InlineData("word-only")]
    [InlineData("claimed")]
    public void X2Bg3SlotRejectsUnprovenOwnersWithoutRelocatingThem(string reason)
    {
        var ram = PrepareX2Bg3Slot(reason != "unbounded", reason != "custom", reason != "revision");
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var record = ram.AsSpan(0x1838, 32);
        switch (reason)
        {
            case "stage": ram[0x1FAD] = 2; break;
            case "pending": record[1] = 0; break;
            case "bad-latch": record[1] = 2; break;
            case "activity": record[0] = 0x81; break;
            case "selector": record[10] = 0x33; break;
            case "parameter": record[11] = 1; break;
            case "position": record[8]++; break;
            case "misaligned": record[12]++; break;
            case "other-marker": BinaryPrimitives.WriteUInt16LittleEndian(record[12..], 0xFA02 + 5 * 36); break;
            case "duplicate":
            case "word-only":
                record.CopyTo(ram.AsSpan(0x1858));
                if (reason == "word-only") ram[0x1858] = 0;
                break;
            case "claimed": Assert.True(pool.TryAllocateAt(1000, 1, out _)); break;
        }

        int before = pool.FreeCount;
        engine.RestoreX2Scenery(ram);
        Assert.Equal(before, pool.FreeCount);
        if (reason == "claimed")
        {
            Assert.True(pool.TryGetOwnedSlot(1000, out var prior));
            Assert.Equal(0x1838, prior.Address);
        }
    }
}
