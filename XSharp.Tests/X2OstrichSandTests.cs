using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void SandWrapsBothAxesAndDropsOddSumsBeforeExpansion(int scale)
    {
        byte[] page = new byte[256 * 256];
        page[65535] = 1;
        page[255] = 2;
        page[0] = 3;
        int[] tones = [0, 0x080808, 0xF8F8F8, 0x2078F0];
        int size = 2 * scale;
        int[] pixels = Enumerable.Repeat(unchecked((int)0xFF101010), size * size).ToArray();
        BaseEngine.BlendOstrichSand(pixels, size, size, 2, 2, page, tones, 255, -1);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int rgb = y < scale ? (x < scale ? 0x080808 : 0x101010)
                    : x < scale ? 0x848484 : 0x184284;
                Assert.Equal(unchecked((int)0xFF000000) | rgb, pixels[y * size + x]);
            }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2OstrichSandReadsTheTwoResidentBanksAndTheRepeatedPage(bool mounted)
    {
        using var graphics = new StageGraphics(engine);
        engine.Content.RegisterModule(new X2EnemiesModule());
        if (mounted) engine.RegisterAssetAssembly(GetType().Assembly);
        var root = PalettePackage("X2", 7);
        LoadStageGraphics(root, root.DefaultResources);
        var planes = Get<Dictionary<(string, bool), BaseEngine.ScenerySource>>("scenerySources");
        Assert.Equal(2, planes.Count);
        Assert.Contains(("Objects/X2/StagScenery.bin", true), planes.Keys);
        Assert.True(planes.TryGetValue(("Objects/X2/OstrichSand.bin", false), out var page));
        Assert.Equal((256, 256), (page.Width, page.Height));
        Assert.Equal("B0FE5BEACFF521A0261F87579C32BCB308B8D3206D197A61DFAD3B46BF4E18EC",
            Convert.ToHexString(SHA256.HashData(page.Indices)));
        Assert.Equal(9168, page.Indices.Count(n => n == 0));
        Assert.Equal(19888, page.Indices.Count(n => n == 3));
    }

    private PaletteAnimation PlaceOstrichOverlay(bool limited, int id = 0x32, int subtype = 0, int stage = 7,
        int delta = 0, bool pinned = true)
    {
        if (!engine.Entities.OfType<CameraEventSpawner>().Any()) PrepareEventSpawning();
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var source = PalettePackage("X2", 7);
        var fixture = LevelPackageTests.Fixture();
        var metadata = fixture["level.json"];
        metadata["game"] = "X2";
        metadata["id"] = $"X2/{stage:00}";
        metadata["stageId"] = stage;
        if (pinned) metadata["sourceSha1"] = source.Entries["level.json"].GetProperty("sourceSha1").GetString();
        var entry = JsonNode.Parse(source.Entries["events/native.json"][56].GetRawText())!;
        var animation = JsonNode.Parse(source.Entries["entities/entities.json"][117].GetRawText())!;
        entry["id"] = id;
        entry["subtype"] = subtype;
        entry["x"] = 2432 + delta;
        animation["Properties"]!["TargetName"] = "renamed";
        animation["Properties"]!["Program"] = "animations/renamed.json";
        fixture["events/native.json"] = new JsonArray(entry);
        fixture["animations/renamed.json"] = JsonNode.Parse(source.Entries["animations/palette-21.json"].GetRawText())!;
        fixture["entities/entities.json"] = new JsonArray(animation);
        using var stream = LevelPackageTests.Archive(fixture);
        var loader = new JsonLevelLoader(LevelPackage.Read(stream));
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        engine.UseOriginalObjectSlots = limited;
        loader.ApplyEntities(engine);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((2432, 4992), false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).RestartScan();
        engine.CompleteGameplaySpawns();
        var actor = Assert.Single(engine.Entities.OfType<PaletteAnimation>());
        Assert.True(actor.Alive);
        Assert.Equal(limited ? 0x1818 : 0, (int)actor.CameraEventSlotAddress);
        return actor;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2OstrichSandAdvancesScrollWhileHiddenAndSamplesTheLevelClock(bool limited)
    {
        var actor = PlaceOstrichOverlay(limited);
        var player = Target();
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        player.Origin = (2559, 4992);
        TickRecoveryActor(actor);
        Assert.Equal(new Vector(4, -2), actor.Origin);
        Assert.Equal(OstrichSandPhase.Hidden, actor.SandPhase);
        Assert.Equal(5, actor.Remaining);
        Assert.Empty(cues);
        player.Origin = (2560, 4992);
        TickRecoveryActor(actor);
        Assert.Equal(new Vector(8, -4), actor.Origin);
        Assert.Equal(OstrichSandPhase.Visible, actor.SandPhase);
        Assert.Equal(4, actor.Remaining);
        Assert.Equal(0x74, Assert.Single(cues).Command);
        Assert.Equal("Song-17", cues[0].Context);
        Assert.IsAssignableFrom<ISceneOverlayEntity>(actor);
        Assert.True(actor.UpdateAfterCamera);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 127L);
        player.Origin = (5311, 4992);
        TickRecoveryActor(actor);
        Assert.Equal(3, actor.Remaining);
        Assert.Single(cues);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 128L);
        player.Origin = (5312, 4992);
        TickRecoveryActor(actor);
        Assert.Equal(new Vector(16, -8), actor.Origin);
        Assert.Equal(OstrichSandPhase.Hidden, actor.SandPhase);
        Assert.Equal(3, actor.Remaining);
        Assert.Single(cues);
        player.Origin = (5311, -1);
        TickRecoveryActor(actor);
        Assert.Equal(2, actor.Remaining);
        Assert.Equal(2, cues.Count);
        player.Origin = (7391, 4992);
        TickRecoveryActor(actor);
        Assert.False(actor.MarkedToRemove);
        player.Origin = (7392, 4992);
        TickRecoveryActor(actor);
        Assert.Equal(OstrichSandPhase.Complete, actor.SandPhase);
        Assert.True(actor.MarkedToRemove);
        Assert.False(actor.Respawnable);
    }

    [Fact]
    public void X2OstrichSandRetainsTheLeftEndpointAndRearmsOnAnEarlyRetreat()
    {
        var actor = PlaceOstrichOverlay(true);
        var player = Target();
        player.Origin = (1472, 4992);
        TickRecoveryActor(actor);
        Assert.Equal(new Vector(4, -2), actor.Origin);
        Assert.False(actor.MarkedToRemove);
        player.Origin = (1471, 4992);
        TickRecoveryActor(actor);
        Assert.Equal(new Vector(4, -2), actor.Origin);
        Assert.True(actor.MarkedToRemove);
        Assert.True(actor.KilledOnOffscreen);
        Assert.Equal(new Vector(2432, 4992), actor.ProximitySpawnOrigin);
        Assert.Equal(OstrichSandPhase.Hidden, actor.SandPhase);
        FinishRemoval(actor);
        player.Origin = (2432, 4992);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.Same(actor, Assert.Single(engine.Entities.OfType<PaletteAnimation>()));
        Assert.True(actor.Alive);
        TickRecoveryActor(actor);
        Assert.Equal(new Vector(4, -2), actor.Origin);
    }

    [Theory]
    [InlineData(0x33, 0, 7, 0, true)]
    [InlineData(0x32, 1, 7, 0, true)]
    [InlineData(0x32, 0, 6, 0, true)]
    [InlineData(0x32, 0, 7, 1, true)]
    [InlineData(0x32, 0, 7, 0, false)]
    public void X2OstrichSandRejectsUnrelatedPaletteOwners(int id, int subtype, int stage, int delta, bool pinned)
    {
        var actor = PlaceOstrichOverlay(true, id, subtype, stage, delta, pinned);
        Target().Origin = (3000, 4992);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        TickRecoveryActor(actor);
        Assert.Equal(4, actor.Remaining);
        Assert.Empty(cues);
        Assert.False(actor.UpdateAfterCamera);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2OstrichSandRestoresTheCounterPairAndInstructionOfItsSingleOwner(bool duplicate)
    {
        var actor = PlaceOstrichOverlay(true);
        Target().Origin = (3188, 4992);
        var ram = new byte[8192];
        ram[0x1FAD] = 7;
        ram[0xC1] = 0x17;
        var row = ram.AsSpan(0x1878, 32);
        row[0] = row[1] = 1;
        row[4] = 128;
        BinaryPrimitives.WriteInt16LittleEndian(row[5..], 348);
        row[7] = 64;
        BinaryPrimitives.WriteInt16LittleEndian(row[8..], -174);
        row[10] = 0x32;
        row[15] = 10;
        row[19] = 3;
        BinaryPrimitives.WriteUInt16LittleEndian(row[20..], 0x8340);
        row[24] = 3;
        row[27] = 4;
        row[29] = 2;
        if (duplicate) row.CopyTo(ram.AsSpan(0x1898));
        engine.RestoreX2Palettes(ram);
        if (duplicate)
        {
            Assert.Equal(0x1818, actor.CameraEventSlotAddress);
            Assert.Equal(new Vector(2432, 4992), actor.Origin);
            return;
        }
        Assert.Equal(0x1878, actor.CameraEventSlotAddress);
        Assert.Equal(new Vector(348.5, -173.75), actor.Origin);
        Assert.Equal(new Vector(2432, 4992), actor.ProximitySpawnOrigin);
        Assert.Equal((1, 3), (actor.AnimationFrame, actor.Remaining));
        TickRecoveryActor(actor);
        Assert.Equal(new Vector(352.5, -175.75), actor.Origin);
        Assert.Equal((1, 2), (actor.AnimationFrame, actor.Remaining));
        var state = JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X2, actor));
        Assert.Equal(0x32, state.GetProperty("dispatch").GetInt32());
        Assert.Equal(0x21, state.GetProperty("program").GetInt32());
        Assert.Equal(0x8340, state.GetProperty("instruction").GetInt32());
        Assert.Equal(2, state.GetProperty("remaining").GetInt32());
        Assert.True(state.GetProperty("visible").GetBoolean());
    }
}
