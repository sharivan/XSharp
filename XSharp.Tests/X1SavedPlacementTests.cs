using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Objects.X1;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.MegaTortoise;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("waiting", true)]
    [InlineData("arrived", true)]
    [InlineData("retired", false)]
    [InlineData("moving", false)]
    [InlineData("invalid-height", false)]
    [InlineData("duplicate-slot", false)]
    [InlineData("duplicate-placement", false)]
    [InlineData("other-stage", false)]
    public void X1SavedElevatorKeepsItsSlotAndFractionAcrossTheInitialScan(string variant, bool supported)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        engine.Content.RegisterModule(new X1ObjectsModule());
        Set("customLevel", new JsonLevelLoader(KuwangerEnemyRows()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)(variant == "other-stage" ? 8 : 7));
        PrepareFacingSprite<BoomerKuwangerElevator>(BoomerKuwangerElevator.Data.Key, "Original", 1);
        var lift = Assert.IsType<BoomerKuwangerElevator>(engine.AddObjectEvent(0x3D, 0, (1280, 4416)));
        if (variant == "duplicate-placement") engine.AddObjectEvent(0x3D, 0, (1280, 4416));
        const int address = 0xE68;
        bool arrived = variant == "arrived";
        var ram = new byte[8192];
        Convert.FromHexString(arrived ? "0102040100800580CF0A3D009DFA0180" :
            "010200000080058080113D009DFA0180").CopyTo(ram, address);
        if (variant == "retired") ram[address] = 0;
        if (variant == "moving") ram[address + 2] = 2;
        if (variant == "invalid-height") ram[address + 8]--;
        if (variant == "duplicate-slot") Array.Copy(ram, address, ram, address + 64, 64);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15);
        slots.Pool.RestoreVacantRecords(ram);
        var (_, import) = Assert.Single(engine.Content.GetX1ActorImporters(new HashSet<Type> { typeof(BoomerKuwangerElevator) }));
        Assert.Equal(supported, import(engine, slots, ram, SpawnImportedActor));
        Assert.Equal(supported, lift.Alive);
        Assert.Equal(supported, slots.Pool.TryGetOwnedSlot(lift.Index, out var slot));
        if (!supported) return;
        Assert.Equal(address, slot.Address);
        Assert.False(import(engine, slots, ram, SpawnImportedActor));
        engine.Camera.SetOrigin((1140, 4550), false);
        engine.RestartImportedCameraEvents([typeof(BoomerKuwangerElevator)]);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        for (int i = 0; i < 2; i++)
        {
            lift.PreThink();
            lift.DoFrame();
            lift.PostThink();
            Assert.True(lift.Alive);
            Assert.Equal(new Vector(1408, FixedSingle.FromSubpixels((arrived ? 2767 : 4480) * 256 + 128)), lift.Origin);
            Assert.Equal(Vector.NULL_VECTOR, lift.Velocity);
            Assert.Equal(arrived, lift.Arrived);
            Assert.Equal(address, lift.CameraEventSlotAddress);
        }
        Assert.Empty(requests);
    }

    private static LevelPackage KuwangerEnemyRows()
    {
        using var zip = OpenCameraPackage("07", "X1");
        using var native = zip.GetEntry("events/native.json")!.Open();
        using var events = JsonDocument.Parse(native);
        using var stream = zip.GetEntry("entities/entities.json")!.Open();
        using var entities = JsonDocument.Parse(stream);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 7;
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(events.RootElement)!;
        fixture["entities/entities.json"] = JsonSerializer.SerializeToNode(entities.RootElement.EnumerateArray().Where(row =>
            row.GetProperty("ClassName").GetString() == "original_object" &&
            row.GetProperty("Properties").GetProperty("id").GetInt32() == 0x5B).ToArray())!;
        using var archive = LevelPackageTests.Archive(fixture);
        return LevelPackage.Read(archive);
    }

    [Theory]
    [InlineData("consumed", true)]
    [InlineData("available", false)]
    [InlineData("live", false)]
    [InlineData("different-column", false)]
    [InlineData("different-row", false)]
    [InlineData("unknown-status", false)]
    [InlineData("truncated", false)]
    public void X1SavedPlacementRequiresAMatchingTableAndNoLiveOwner(string variant, bool consumed)
    {
        var level = KuwangerEnemyRows();
        var rows = level.Entries["events/native.json"].EnumerateArray().ToArray();
        var ram = new byte[8192];
        var table = new byte[2048];
        static void Word(byte[] bytes, int pos, int n) => BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(pos), (ushort)n);
        for (int i = 0; i <= 256; i++)
            Word(table, i * 2, 0xFA02 + rows.Count(r => r.GetProperty("x").GetInt32() / 32 < i) * 5);
        for (int i = 0; i < rows.Length; i++)
            Word(table, 514 + i * 5 + 1, rows[i].GetProperty("y").GetInt32());
        const int offset = 514 + 25 * 5;
        table[offset] = 1;
        // A retired slot still has the old type, subtype and placement pointer.
        Convert.FromHexString("00000000006004C0D0115B407FFA").CopyTo(ram, 0xEE8);
        switch (variant)
        {
            case "available": table[offset] = 0; break;
            case "live": ram[0xEE8] = 1; break;
            case "different-column": table[70]++; break;
            case "different-row": table[offset + 1]++; break;
            case "unknown-status": table[offset] = 2; break;
            case "truncated": table = table[..^1]; break;
        }
        var spent = X1PlacementState.ConsumedEnemies(level, ram, table);
        Assert.Equal(consumed, spent.Contains(new Vector(1120, 4560)));
        Assert.DoesNotContain(new Vector(1194, 4688), spent);
    }

    [Fact]
    public void X1SavedPlacementIsNotRespawnedWhenTheCameraReentersTheColumn()
    {
        string? path = Environment.GetEnvironmentVariable("XSHARP_TEST_X1_WALL_MOVIE");
        if (string.IsNullOrEmpty(path))
        {
            var folder = Environment.GetEnvironmentVariable("XSHARP_TEST_BIZHAWK_MOVIES")
                ?? Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES");
            if (string.IsNullOrEmpty(folder)) return;
            path = Path.Combine(folder, "X Physics Collision Regresion in XSharp.bk2");
            if (!File.Exists(path)) return;
        }
        using var stream = File.OpenRead(path);
        var start = Bk2MovieFile.Read(stream).BizHawk!;
        var level = KuwangerEnemyRows();
        Assert.Equal(7, start.Stage);
        Assert.Equal(2048, start.X1EventTable.Length);
        Assert.Equal("D17D801D2B8352538DE63CC1A103AC4A9FE447BE89AE50F7E601DE6BD5157494",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(start.X1EventTable.Span)));
        Assert.Equal(new Vector[] { (1104, 4816), (1120, 4560), (1194, 4688) },
            X1PlacementState.ConsumedEnemies(level, start.LowRam.Span, start.X1EventTable.Span).OrderBy(p => p.X.Floor()));

        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        Set("customLevel", new JsonLevelLoader(level));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, level.Stage);
        PrepareFacingSprite<MegaTortoise>("MegaTortoise", "Idle", 1);
        Get<List<SpriteSheet>>("spriteSheets")[^1].AddFrameSquence("Attacking")
            .AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        foreach (var action in LevelEntityLoader.Prepare(level)) action(engine);
        var actors = engine.Entities.OfType<MegaTortoise>().ToArray();
        Assert.True(actors.Length > 3);
        engine.RestoreX1EnemyPlacements(start);
        engine.Camera.SetOrigin(start.CameraX + 128, start.CameraY + 128, false);
        engine.RestartImportedCameraEvents([]);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        foreach (int top in new[] { 4450, 4420, 4450, 4430, 4450 })
        {
            engine.Camera.SetOrigin(start.CameraX + 128, top + 128, false);
            scanner.OnCameraUpdated();
            Assert.DoesNotContain(actors, actor => actor.Spawning || actor.Alive);
        }
        Assert.Equal(3, actors.Count(a => !a.SpawnOnNear));
        Assert.Contains(actors, a => a.SpawnOnNear && a.Origin == new Vector(1091, 5072));
    }
}
