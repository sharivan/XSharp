using System.Buffers.Binary;
using System.Text.Json.Nodes;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [X1RomFact]
    public void IntroCarrierExportIncludesTheGroupRequestedByTheAlignmentController()
    {
        var writer = new XSharp.Exporter.LevelWriter();
        writer.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!, 0);
        Assert.Contains((7, 1, 3), writer.RequiredResourceStates);
        Assert.Contains((8, 1, 3), writer.RequiredResourceStates);
    }

    [Fact]
    public void IntroCarrierLegacyGroupUsesThePreparedMapWithoutEditingTheArchive()
    {
        var package = IntroCheckpointPackage();
        var approach = new LevelResourceState(7, 1, 3);
        var arrival = approach with { ObjectTile = 8 };
        var original = package.Entries["resources/index.json"].GetRawText();
        Assert.Contains(arrival, package.AvailableResourceStates);
        Assert.Same(package.ForResources(approach), package.ForResources(arrival));
        Assert.Equal(original, package.Entries["resources/index.json"].GetRawText());
        Assert.Equal(approach, new JsonLevelLoader(package.ForResources(arrival), package).ResourcesFor(2));
    }

    [Theory]
    [InlineData(true, true, 8)]
    [InlineData(true, false, 7)]
    [InlineData(false, true, 7)]
    public void IntroCarrierSelectsObjectGraphicsOnTheFinalHalfPixelBeforeTheDecoderWait(
        bool native, bool hasArrival, int expected)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 0;
        fixture["level.json"]["nativeControllers"] = native;
        var index = JsonNode.Parse("""
            [{"objectTile":7,"backgroundTile":1,"palette":3,"path":null},
             {"objectTile":9,"backgroundTile":1,"palette":3,"path":null}]
            """)!.AsArray();
        if (hasArrival)
            index.Add(JsonNode.Parse("""{"objectTile":8,"backgroundTile":1,"palette":3,"path":null}"""));
        fixture["resources/index.json"] = index;
        using var input = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(input);
        var approach = new LevelResourceState(7, 1, 3);
        Assert.Equal(hasArrival, package.AvailableResourceStates.Contains(approach with { ObjectTile = 8 }));

        var carrier = PrepareCarrierImport(true);
        using var graphics = new StageGraphics(engine);
        LoadStageGraphics(package, approach);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        var palette = engine.ForegroundPalette;
        var tilemap = engine.ForegroundTilemap;
        var ram = CarrierRam(true);
        // Start one hold tick before alignment. X is 7489 + 7/8, nine
        // pixels short of the center target, just outside the signed test.
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0xE68 + 5), 7489);
        ram[0xE68 + 0x33] = 1;
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        engine.Player.AlignX1LogicClock(ram[0xB9C]);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        AdvanceImportedCarrier(carrier);
        Assert.Equal(6, carrier.Motion.Step);
        Assert.Equal(approach, engine.CurrentResourceState);
        AdvanceImportedCarrier(carrier);
        Assert.Equal(6, carrier.Motion.Step);
        Assert.Equal(approach, engine.CurrentResourceState);
        AdvanceImportedCarrier(carrier);
        Assert.Equal(8, carrier.Motion.Step);
        Assert.Equal(approach with { ObjectTile = expected }, engine.CurrentResourceState);
        Assert.Same(palette, engine.ForegroundPalette);
        Assert.Same(tilemap, engine.ForegroundTilemap);
        Assert.Null(carrier.Motion.Passenger);

        // A later selector wins. A blocked decoder does not repeat the request.
        engine.ObjectTile = 9;
        AdvanceImportedCarrier(carrier);
        Assert.Equal(8, carrier.Motion.Step);
        Assert.Equal(approach with { ObjectTile = 9 }, engine.CurrentResourceState);
    }
}
