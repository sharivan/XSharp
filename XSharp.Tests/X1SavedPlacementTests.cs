using System.Buffers.Binary;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Demos;
using IntroBee = XSharp.Bosses.X1.BeeBlader;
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

    private static LevelPackage IntroBeeRows(Action<JsonArray>? edit = null) =>
        X1EnemyRows(0, row => row.GetProperty("ClassName").GetString() == "enemy_bee_blader", edit);

    private static LevelPackage KuwangerEnemyRows() =>
        X1EnemyRows(7, row => row.GetProperty("ClassName").GetString() == "original_object" &&
            row.GetProperty("Properties").GetProperty("id").GetInt32() == 0x5B);

    private static LevelPackage X1EnemyRows(int stage, Func<JsonElement, bool> select,
        Action<JsonArray>? edit = null)
    {
        using var zip = OpenCameraPackage(stage.ToString("D2"), "X1");
        using var native = zip.GetEntry("events/native.json")!.Open();
        using var events = JsonDocument.Parse(native);
        using var stream = zip.GetEntry("entities/entities.json")!.Open();
        using var entities = JsonDocument.Parse(stream);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = stage;
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(events.RootElement)!;
        // The deck outputs refer to other map entities outside this fixture.
        var actors = JsonSerializer.SerializeToNode(entities.RootElement.EnumerateArray().Where(select)
            .Select(row => new { ClassName = row.GetProperty("ClassName"), Properties = row.GetProperty("Properties") }).ToArray())!.AsArray();
        edit?.Invoke(actors);
        fixture["entities/entities.json"] = actors;
        using var archive = LevelPackageTests.Archive(fixture);
        return LevelPackage.Read(archive);
    }

    private const string SecondBeeMovie = "ultil second Bee Blade";
    private const string FloorMovie = "falling floor area";

    private static string? IntroMoviePath(string clip)
    {
        string? folder = Environment.GetEnvironmentVariable("XSHARP_TEST_BIZHAWK_MOVIES")
            ?? Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES");
        return string.IsNullOrWhiteSpace(folder) ? null : Path.Combine(folder, $"X1 Intro Stage ({clip}).bk2");
    }

    private sealed class IntroMovieTheoryAttribute : TheoryAttribute
    {
        public IntroMovieTheoryAttribute(string clip)
        {
            if (!File.Exists(IntroMoviePath(clip)))
                Skip = $"Set XSHARP_TEST_BIZHAWK_MOVIES to a folder containing X1 Intro Stage ({clip}).bk2.";
        }
    }

    [IntroMovieTheory(SecondBeeMovie)]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void X1IntroReentryBeforeSecondFightRetiresOnlyFirstBee(int index, bool consumed) =>
        VerifyBeeReentry(SecondBeeMovie, index, consumed, "5EF7A973DC0F31A52A92D281F7463D02A39897DB83CB8A147C3F901CB9A9C93C");

    [IntroMovieTheory(FloorMovie)]
    [InlineData("original")]
    [InlineData("renamed")]
    [InlineData("repeatable")]
    public void X1IntroReentryAfterSecondFightPreservesModifiedActors(string variant) =>
        VerifyBeeReentry(FloorMovie, 1, true, "21B5C7D43F1540664130EFE26655FD9D2CAF435B79CDC8F5FF81581F64C30E04", variant);

    private void VerifyBeeReentry(string clip, int index, bool consumed, string tableHash, string variant = "original")
    {
        using var stream = File.OpenRead(IntroMoviePath(clip)!);
        var start = Bk2MovieFile.Read(stream).BizHawk!;
        Assert.True(start.PlayerInitialized);
        Assert.Equal(0, start.Stage);
        Assert.Equal(tableHash, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(start.X1EventTable.Span)));
        Assert.Equal(consumed ? 1 : 0, start.X1EventTable.Span[514 + (40 + index * 8) * 5]);

        var level = IntroBeeRows();
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        engine.Content.RegisterModule(new XSharp.Bosses.X1.X1BossesModule());
        Set("customLevel", new JsonLevelLoader(level));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, level.Stage);
        PrepareFacingSprite<IntroBee>(IntroBee.Data.Key, "Original", 1);
        var player = Target();
        foreach (var action in LevelEntityLoader.Prepare(level)) action(engine);
        int x = 2804 + index * 640;
        var actor = Assert.Single(engine.Entities.OfType<IntroBee>(), e => e.Origin == new Vector(x, 320));
        Assert.False(actor.Respawnable);
        Assert.True(actor.SpawnOnNear && actor.SpawnOnCameraColumn);

        // The saved player is past the first fight. Return to the approach
        // side, otherwise the direction check alone would suppress the spawn.
        if (variant == "renamed") actor.MapClassName = "custom_actor";
        if (variant == "repeatable") actor.Respawnable = true;
        engine.RestoreX1EnemyPlacements(start);
        player.Origin = (x - 12, 320);
        int edge = 2528 + index * 640;
        engine.Camera.SetOrigin(edge - 1 + 128, 259 + 128, false);
        engine.RestartImportedCameraEvents([]);
        Assert.False(actor.Spawning || actor.Alive);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(edge + 128, 259 + 128, false);
        scanner.OnCameraUpdated();
        bool retired = consumed && variant == "original";
        Assert.Equal(!retired, actor.Spawning || actor.Alive);
        if (retired) Assert.False(actor.SpawnOnNear);
    }

    internal static byte[] X1EventTable(LevelPackage level)
    {
        var rows = level.Entries["events/native.json"].EnumerateArray().ToArray();
        var table = new byte[2048];
        static void Word(byte[] bytes, int pos, int n) => BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(pos), (ushort)n);
        for (int i = 0; i <= 256; i++)
            Word(table, i * 2, 0xFA02 + rows.Count(r => r.GetProperty("x").GetInt32() / 32 < i) * 5);
        for (int i = 0; i < rows.Length; i++)
            Word(table, 514 + i * 5 + 1, rows[i].GetProperty("y").GetInt32());
        return table;
    }

    [Theory]
    [InlineData("consumed", true)]
    [InlineData("live", false)]
    [InlineData("moved", false)]
    [InlineData("duplicate", false)]
    [InlineData("repeatable", false)]
    [InlineData("unplaced", false)]
    [InlineData("no-column", false)]
    public void X1SavedNamedPlacementRequiresAnUnambiguousOneShot(string variant, bool consumed)
    {
        var level = IntroBeeRows(rows =>
        {
            var props = rows[0]!["Properties"]!;
            switch (variant)
            {
                case "moved": props["origin"]!["x"] = "2805"; break;
                case "duplicate": rows.Add(rows[0]!.DeepClone()); break;
                case "repeatable": props["Respawnable"] = true; break;
                case "unplaced": props["SpawnOnNear"] = false; break;
                case "no-column": props.AsObject().Remove("SpawnOnCameraColumn"); break;
            }
        });
        var ram = new byte[8192];
        var table = X1EventTable(level);
        table[514 + 40 * 5] = 1;
        ram[0xE68] = variant == "live" ? (byte)1 : (byte)0;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0xE68 + 12), 0xFACA);
        var spent = X1PlacementState.ConsumedEnemies(level, ram, table);
        Assert.Equal(consumed, spent.TryGetValue((2804, 320), out var placement));
        if (consumed) Assert.Equal(new X1PlacementState.Placement(0x22, "enemy_bee_blader"), placement);
        Assert.False(spent.ContainsKey((3444, 320)));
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
        var ram = new byte[8192];
        var table = X1EventTable(level);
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
        var spent = X1PlacementState.ConsumedEnemies(level, ram, table).Keys;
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
            X1PlacementState.ConsumedEnemies(level, start.LowRam.Span, start.X1EventTable.Span).Keys.OrderBy(p => p.X.Floor()));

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
