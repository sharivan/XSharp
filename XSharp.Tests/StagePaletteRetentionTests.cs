using System.Buffers.Binary;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed record PaletteCrossing(string Id, string Game, ushort Stage, int EventIndex,
        int X, int Y, string Axis, int AxisBefore, int AxisAfter, int ObjectTile, int BackgroundTile,
        int FromPalette, int ToPalette, bool Alternate, byte Rows, string BeforeSha256, string NativeSha256,
        string PackageSha256);

    private static PaletteCrossing[] ReadPaletteCrossings([CallerFilePath] string source = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(source)!, "..", "docs", "parity",
            "stage-palette-retention", "crossings.json");
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        return document.RootElement.GetProperty("cases").Deserialize<PaletteCrossing[]>(
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })!;
    }

    public static IEnumerable<object[]> PaletteCrossingStages() =>
        ReadPaletteCrossings().Select(c => (c.Game, c.Stage)).Distinct()
            .Select(stage => new object[] { stage.Game, stage.Stage });

    [Fact]
    public void StagePaletteRetentionCoversEveryDirectedLineAndBothX1Inventories()
    {
        var cases = ReadPaletteCrossings();
        Assert.Equal(292, cases.Select(c => c.Id).Distinct().Count());
        foreach (var (game, total, differences) in new[] { ("X1", 78, 11), ("X2", 116, 18), ("X3", 98, 12) })
        {
            var group = cases.Where(c => c.Game == game).ToArray();
            Assert.Equal(total, group.Length);
            Assert.Equal(differences, group.Count(c => c.NativeSha256 != c.PackageSha256));
        }
    }

    private sealed class StageGraphics : IDisposable
    {
        private readonly List<LevelReaderTests.MemoryTexture> textures = [];
        internal StageGraphics(BaseEngine engine) =>
            LevelReaderTests.PrepareMemoryGraphics(Mock.Get(engine), textures);

        public void Dispose()
        {
            foreach (var texture in textures) texture.Dispose();
        }
    }

    private static LevelPackage PalettePackage(string game, ushort stage) =>
        LevelPackage.Read(LevelReaderTests.ImportedResourceLevels().Select(row => (string)row[0])
            .Single(path => path.EndsWith(Path.Combine(game, $"{stage:00}.xlevel"))));

    private JsonLevelLoader LoadStageGraphics(LevelPackage root, LevelResourceState state)
    {
        var loader = new JsonLevelLoader(root.ForResources(state), root);
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, root.Stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine, state);
        loader.ApplyGraphics(engine);
        return loader;
    }

    private static Color[] PackageColors(LevelPackage root, LevelResourceState state, bool alternate = false)
    {
        var name = alternate ? "ForegroundPaletteAlternate" : "ForegroundPalette";
        return root.ForResources(state).Resources("palettes").Single(item => item.GetProperty("name").GetString() == name)
            .GetProperty("colors").EnumerateArray().Select(item => Color.FromRgba(
                uint.Parse(item.GetString()!.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture))).ToArray();
    }

    private static string MapDigest(Color[] colors)
    {
        Span<byte> packed = stackalloc byte[128 * 4];
        for (int i = 0; i < 128; i++)
            BinaryPrimitives.WriteUInt32LittleEndian(packed[(4 * i)..], unchecked((uint)colors[i].ToRgba()));
        return Convert.ToHexStringLower(SHA256.HashData(packed));
    }

    private static Color[] WithWrittenRows(Color[] previous, Color[] selected, byte rows) =>
        previous.Select((color, index) => (rows & (1 << (index / 16))) != 0 ? selected[index] : color).ToArray();

    private static void CheckPalette(string step, Palette actual, Color[] expected)
    {
        var colors = new Color[actual.Capacity];
        actual.CopyColors(colors);
        int mismatch = colors.AsSpan().CommonPrefixLength(expected);
        Assert.True(mismatch == expected.Length && colors.Length == expected.Length,
            $"{step}, first difference at entry {mismatch} (WRAM 0x{0x300 + 2 * mismatch:X4}).");
    }

    private ChangeDynamicPropertyTrigger ArmPaletteLine(LevelPackage root, PaletteCrossing c)
    {
        var marker = root.Entries["events/native.json"][c.EventIndex];
        Assert.Equal(2, marker.GetProperty("type").GetInt32());
        Assert.Equal(c.Axis == "X" ? 0x17 : 0x1A, marker.GetProperty("id").GetInt32());
        Assert.Equal(c.X, marker.GetProperty("x").GetInt32());
        Assert.Equal(c.Y, marker.GetProperty("y").GetInt32());
        int parameter = marker.GetProperty("subtype").GetInt32();
        var orientation = c.Axis == "X" ? SplitterTriggerOrientation.VERTICAL : SplitterTriggerOrientation.HORIZONTAL;
        engine.Camera.SetOrigin(c.X, c.Y, false);
        var line = engine.AddChangeDynamicPropertyTrigger((c.X, c.Y), DynamicProperty.PALETTE,
            parameter & 15, parameter >> 4, orientation, true).Target;
        // The native probe dispatches just this slot, with the camera held on its marker.
        line.Spawn();
        FinishSpawn(line);
        return line;
    }

    [Theory]
    [MemberData(nameof(PaletteCrossingStages))]
    public void StagePaletteRetentionAcrossNativeCrossingsAndImmediateReturns(string game, ushort stage)
    {
        PrepareEventSpawning();
        var player = Target();
        var type = typeof(ChangeDynamicPropertyTrigger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        using var graphics = new StageGraphics(engine);
        var manager = new LevelTestGameManager(new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        var root = PalettePackage(game, stage);
        var loader = LoadStageGraphics(root, root.DefaultResources);
        var cases = ReadPaletteCrossings().Where(c => c.Game == game && c.Stage == stage).ToArray();
        Assert.NotEmpty(cases);
        foreach (var c in cases)
        {
            manager.Context.WeaponEnergy.Clear();
            if (c.Alternate)
                manager.Context.WeaponEnergy[stage == 4 ? "shotgun_ice" : "storm_tornado"] = 0;
            var initialState = new LevelResourceState(c.ObjectTile, c.BackgroundTile, c.FromPalette);
            var nextState = initialState with { Palette = c.ToPalette };
            var before = PackageColors(root, initialState, c.Alternate);
            var selected = PackageColors(root, nextState, c.Alternate);
            var crossed = WithWrittenRows(before, selected, c.Rows);
            Assert.Equal(c.BeforeSha256, MapDigest(before));
            Assert.Equal(c.PackageSha256, MapDigest(selected));
            Assert.Equal(c.NativeSha256, MapDigest(crossed));

            // Each independent trial starts with exactly the incoming package snapshot.
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine, initialState);
            loader.SelectGraphics(engine, initialState);
            engine.ForegroundPalette.SetColors(0, before);
            engine.BackgroundPalette.SetColors(0, before);
            var line = ArmPaletteLine(root, c);
            int crossings = 0;
            line.SplitterTriggerEvent += (_, _, _) => crossings++;

            void Step(int coordinate, int count, LevelResourceState state, Color[] expected)
            {
                player.Origin = c.Axis == "X" ? new Vector(coordinate, c.Y) : new Vector(c.X, coordinate);
                line.PreThink();
                line.DoFrame();
                Assert.Equal(count, crossings);
                Assert.Equal(state, engine.CurrentResourceState);
                Assert.Equal(coordinate < (c.Axis == "X" ? c.X : c.Y)
                    ? SplitterTriggerDirection.BACKWARD : SplitterTriggerDirection.FORWARD, line.LastObservedSide(player));
                CheckPalette($"{c.Id} step {count} foreground", engine.ForegroundPalette, expected);
                CheckPalette($"{c.Id} step {count} background", engine.BackgroundPalette, expected);
            }

            Step(c.AxisBefore, 0, initialState, before);
            Step(c.AxisAfter, 1, nextState, crossed);
            Step(c.AxisAfter, 1, nextState, crossed);
            var reverse = cases.Single(other => other.EventIndex == c.EventIndex && other.Alternate == c.Alternate &&
                other.AxisBefore == c.AxisAfter && other.AxisAfter == c.AxisBefore);
            var returned = WithWrittenRows(crossed, before, reverse.Rows);
            Step(c.AxisBefore, 2, initialState, returned);

            // Force a visible difference in every row, even for selectors whose snapshots alias.
            var front = Enumerable.Repeat(Color.Blue, 256).ToArray();
            var back = Enumerable.Repeat(Color.Yellow, 256).ToArray();
            engine.ForegroundPalette.SetColors(0, front);
            engine.BackgroundPalette.SetColors(0, back);
            engine.Palette = c.FromPalette;
            CheckPalette(c.Id + " repeated foreground", engine.ForegroundPalette, WithWrittenRows(front, before, reverse.Rows));
            CheckPalette(c.Id + " repeated background", engine.BackgroundPalette, WithWrittenRows(back, before, reverse.Rows));
        }
    }

    [Fact]
    public void StagePaletteRetentionHornetRetryStartsFreshAndHeldProgramRespectsLaterWriters()
    {
        PrepareEventSpawning();
        var player = Target();
        player.Origin = (2944, 1408);
        using var graphics = new StageGraphics(engine);
        var root = PalettePackage("X3", 1);
        var checkpoint = new JsonLevelLoader(root).ResourcesFor(1);
        Assert.Equal(new LevelResourceState(5, 0, 2), checkpoint);
        LoadStageGraphics(root, checkpoint);
        var direct = PackageColors(root, checkpoint);
        CheckPalette("checkpoint", engine.ForegroundPalette, direct);
        CheckPalette("checkpoint", engine.BackgroundPalette, direct);
        var program = StagePalette();
        TickPalette(program);
        engine.ForegroundPalette.SetColors(1, [Color.Blue]);
        engine.BackgroundPalette.SetColors(1, [Color.Yellow]);
        engine.ObjectTile = 4;
        engine.Palette = 1; // $3C:D2BA backwards. Only rows five and seven change.
        TickPalette(program);
        Assert.Equal(0, program.AnimationFrame);
        Assert.Equal(Color.Blue, engine.ForegroundPalette.GetColor(1));
        Assert.Equal(Color.Yellow, engine.BackgroundPalette.GetColor(1));
        Assert.Equal(direct[65], engine.ForegroundPalette.GetColor(65));
        Assert.Equal(direct[65], engine.BackgroundPalette.GetColor(65));
        var saved = LevelPaletteSnapshot.Capture(engine)!;
        var selected = engine.CurrentResourceState;
        LoadStageGraphics(root, checkpoint);
        CheckPalette("retry", engine.ForegroundPalette, direct);
        CheckPalette("retry", engine.BackgroundPalette, direct);
        LoadStageGraphics(root, selected);
        LevelPaletteSnapshot.Read(saved.Serialize()).Apply(engine);
        TickPalette(program);
        Assert.Equal(Color.Blue, engine.ForegroundPalette.GetColor(1));
        Assert.Equal(Color.Yellow, engine.BackgroundPalette.GetColor(1));
        Assert.Equal(direct[65], engine.BackgroundPalette.GetColor(65));
    }

    [Fact]
    public void StagePaletteRetentionX1TileSelectionWaitsForTheActualInventoryPaletteRequest()
    {
        using var graphics = new StageGraphics(engine);
        var manager = new LevelTestGameManager(new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        var root = PalettePackage("X1", 6);
        LoadStageGraphics(root, root.DefaultResources);
        var front = Enumerable.Repeat(Color.Blue, 256).ToArray();
        var back = Enumerable.Repeat(Color.Yellow, 256).ToArray();
        engine.ForegroundPalette.SetColors(0, front);
        engine.BackgroundPalette.SetColors(0, back);
        manager.Context.WeaponEnergy["storm_tornado"] = 0;
        engine.ObjectTile = 1;
        CheckPalette("object selection", engine.ForegroundPalette, front);
        CheckPalette("object selection", engine.BackgroundPalette, back);

        // $80:B512 selects the alternate list for the same raw selector.
        engine.Palette = 0;
        var alternate = PackageColors(root, engine.CurrentResourceState, true);
        CheckPalette("alternate", engine.ForegroundPalette, WithWrittenRows(front, alternate, 0x8C));
        CheckPalette("alternate", engine.BackgroundPalette, WithWrittenRows(back, alternate, 0x8C));
    }

    [Theory]
    [InlineData("disabled")]
    [InlineData("source")]
    [InlineData("id")]
    [InlineData("events")]
    public void StagePaletteRetentionIgnoresUnverifiedOrOptedOutPackages(string mismatch)
    {
        var fixture = LevelPackageTests.Fixture();
        var metadata = fixture["level.json"];
        metadata["game"] = "X1";
        metadata["stageId"] = 0;
        metadata["id"] = mismatch == "id" ? "custom/00" : "X1/00";
        metadata["nativeControllers"] = mismatch != "disabled";
        metadata["sourceSha1"] = mismatch == "source" ? new string('0', 40) : "449A00631208FBCC8D58209E66D0D488674B7FB1";
        if (mismatch != "events") fixture["events/native.json"] = new System.Text.Json.Nodes.JsonArray();
        var layouts = fixture["layouts/layouts.json"].AsArray();
        var background = layouts[0]!.DeepClone();
        background["name"] = "BackgroundLayout";
        layouts.Add(background);
        var colors = fixture["palettes/test.json"]["colors"]!.AsArray();
        while (colors.Count < 256) colors.Add("#FF0000FF");
        using var stream = LevelPackageTests.Archive(fixture);
        using var graphics = new StageGraphics(engine);
        var root = LevelPackage.Read(stream);
        LoadStageGraphics(root, root.DefaultResources);
        engine.ForegroundPalette.SetColors(113, [Color.Blue]);
        engine.Palette = 0;
        Assert.Equal(Color.Blue, engine.ForegroundPalette.GetColor(113));
    }
}
