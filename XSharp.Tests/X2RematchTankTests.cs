using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2RematchTankTests
{
    private static string Display(CampaignGameManager manager)
    {
        var screen = new X2RematchReturn();
        screen.Advance(manager, Keys.NONE, Keys.NONE, () => 0x3B98);
        return screen.Password;
    }

    private static string Cells(byte gear, byte hearts) =>
        X2RematchReturn.Display(gear, hearts, false, default, 0x3B98);

    [Theory]
    [InlineData(1, 0x01, 0)]
    [InlineData(2, 0x80, 0x40)]
    [InlineData(3, 0x40, 0x80)]
    [InlineData(4, 0x02, 0x20)]
    [InlineData(5, 0x08, 0x10)]
    [InlineData(6, 0x10, 0)]
    [InlineData(7, 0x04, 0)]
    [InlineData(8, 0x20, 0)]
    public void PackagedTanksKeepTheirPlacementBitsAfterSavingAndRestoring(int stage, byte heart, byte reserve)
    {
        using var run = new PackagedStage(true);
        run.LoadX2(stage, 0);
        var game = run.Game;
        var manager = Assert.IsType<CampaignGameManager>(game.GameManager);
        Assert.Equal(Cells(0, 0), Display(manager));
        var tank = Assert.Single(game.Entities.OfType<HeartTank>());
        Assert.True(manager.TryCollect(PersistentItemKind.HeartTank, tank.PlacementCollectionId));
        Assert.False(manager.TryCollect(PersistentItemKind.HeartTank, tank.PlacementCollectionId));
        Assert.Equal(Cells(0, heart), Display(manager));
        if (reserve != 0)
        {
            var sub = Assert.Single(game.Entities.OfType<SubTankItem>());
            Assert.True(manager.TryCollect(PersistentItemKind.SubTank, sub.PlacementCollectionId));
            Assert.Equal(sub.PlacementCollectionId, Assert.Single(manager.Context.SubTankOrder));
        }
        Assert.Equal(Cells(reserve, heart), Display(manager));
        var state = manager.CaptureState();
        var fresh = new CampaignGameManager("X2", [manager.InitialLevel], manager.InitialLevel.Id);
        fresh.RestoreState(state);
        Assert.Equal(Cells(reserve, heart), Display(fresh));
        Assert.Single(fresh.Context.HeartTanks);
    }

    private static string Placement(string level, PersistentItemKind kind, int x)
    {
        Vector at = (x, 112);
        return $"{level}/{kind}/{at.X.RawValue}/{at.Y.RawValue}";
    }

    private static JsonObject Tank(int id, int x, int mask) =>
        new() { ["type"] = 0, ["id"] = id, ["subtype"] = mask, ["x"] = x, ["y"] = 112 };

    private static void Bind(BaseEngine game, LevelDefinition level, CampaignGameManager manager)
    {
        using var resource = level.OpenPackage();
        var package = LevelPackage.Read(resource);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(game, package);
        manager.OnLevelLoaded(game, level);
    }

    [Fact]
    public void PickupsExtendTheSelectedInventoryAndDoNotChangeItsHandoff()
    {
        using var run = new PackagedStage(false);
        var level = X2SelectedStageTests.Level(events: new JsonArray(
            Tank(5, 100, 0x40), Tank(5, 112, 0x10), Tank(5, 116, 0x80), Tank(11, 132, 8)));
        var selected = X2SelectedStageTests.Select(X2SelectedStageTests.Progress()).PrepareStage(level);
        var manager = selected.CreateCampaign("tanks");
        Bind(run.Game, level, manager);
        // Use the same three empty hunter slots as the CPU display control.
        manager.Context.X2HunterRooms = default;
        byte[] handoff = selected.Progress.ToArray();
        Assert.Equal("2561385335247281", Display(manager));
        string Id(int x) => Placement(level.Id, PersistentItemKind.SubTank, x);
        Assert.False(manager.TryCollect(PersistentItemKind.SubTank, Id(100)));
        Assert.True(manager.TryCollect(PersistentItemKind.SubTank, Id(112)));
        string partial = manager.CaptureState();
        Assert.True(manager.TryCollect(PersistentItemKind.SubTank, Id(116)));
        Assert.True(manager.TryCollect(PersistentItemKind.HeartTank, Placement(level.Id, PersistentItemKind.HeartTank, 132)));
        Assert.Equal(new[] { "@x2/reserve/0", Id(112), Id(116) }, manager.Context.SubTankOrder);
        Assert.Equal("7561385365247251", Display(manager));
        Assert.Equal(2, manager.Context.HeartTanks.Count);
        Assert.Equal(handoff, selected.Progress.ToArray());

        manager.RestoreState(partial);
        Assert.Equal("2511385335247251", Display(manager));
        Assert.True(manager.TryCollect(PersistentItemKind.SubTank, Id(116)));
        Assert.Equal("2561385315247251", Display(manager));
    }

    [Fact]
    public void RestoredInventorySupersedesThePriorSelectionAndMigratesUnmarkedReserves()
    {
        var level = X2SelectedStageTests.Level();
        X2StageCampaign Campaign(byte gear)
        {
            var bytes = X2SelectedStageTests.Progress();
            bytes[0x1FD0 - X2StageProgress.Address] = gear;
            var game = X2SelectedStageTests.Select(bytes).PrepareStage(level).CreateCampaign("resume");
            game.Context.X2HunterRooms = default;
            return game;
        }

        var manager = Campaign(0x42);
        string initial = manager.CaptureState();
        var other = Campaign(0x82);
        manager.RestoreState(other.CaptureState());
        Assert.Equal(Cells(0x82, 0x80), Display(manager));
        Assert.Equal(0x80, manager.Context.X2SubTankMask);
        var legacy = JsonNode.Parse(initial)!;
        Assert.True(legacy["Context"]!.AsObject().Remove("X2SubTankMask"));
        manager.RestoreState(legacy.ToJsonString());
        Assert.Equal(0x40, manager.Context.X2SubTankMask);
        Assert.Equal(Cells(0x42, 0x80), Display(manager));
    }

    [Fact]
    public void LegacyPlacementsRebuildTheMasksAndSuppressNewAliasesAcrossMaps()
    {
        using var run = new PackagedStage(false);
        var level = X2SelectedStageTests.Level(events: new JsonArray(Tank(11, 100, 0x20), Tank(5, 115, 0x40)));
        var manager = new CampaignGameManager("original", [level], level.Id);
        string heart = Placement(level.Id, PersistentItemKind.HeartTank, 100);
        string reserve = Placement(level.Id, PersistentItemKind.SubTank, 115);
        // Pre-mask saves carry the collected IDs. Migrate when the map is known.
        Assert.True(manager.TryCollect(PersistentItemKind.HeartTank, heart));
        Assert.True(manager.TryCollect(PersistentItemKind.SubTank, reserve));
        manager.Context.SubTankEnergy[reserve] = 7;
        string legacy = manager.CaptureState();
        Assert.DoesNotContain("X2SubTankMask", legacy);
        Assert.DoesNotContain("X2HeartTankMask", legacy);
        Bind(run.Game, level, manager);
        Assert.Equal(Cells(0x40, 0x20), Display(manager));
        manager.RestoreState(legacy);
        Assert.Equal(Cells(0x40, 0x20), Display(manager));

        var alternate = X2SelectedStageTests.Level(stage: 6, events: new JsonArray(
            Tank(11, 140, 0x20), Tank(5, 152, 0x40), Tank(5, 170, 0x20)));
        var alias = new LevelDefinition("alternate", alternate.OpenPackage);
        Bind(run.Game, alias, manager);
        Assert.False(manager.TryCollect(PersistentItemKind.HeartTank, Placement(alias.Id, PersistentItemKind.HeartTank, 140)));
        Assert.False(manager.TryCollect(PersistentItemKind.SubTank, Placement(alias.Id, PersistentItemKind.SubTank, 152)));
        Assert.Single(manager.Context.HeartTanks);
        Assert.Equal(reserve, Assert.Single(manager.Context.SubTankOrder));
        Assert.Equal(7, manager.Context.GetSubTankEnergy(reserve));
        Assert.True(manager.TryCollect(PersistentItemKind.SubTank, Placement(alias.Id, PersistentItemKind.SubTank, 170)));
        Assert.Equal(Cells(0x60, 0x20), Display(manager));
        var invalid = JsonNode.Parse(manager.CaptureState())!;
        invalid["Context"]!["X2SubTankMask"] = 0x61;
        Assert.Throws<InvalidDataException>(() => manager.RestoreState(invalid.ToJsonString()));
        Assert.Equal(Cells(0x60, 0x20), Display(manager));
    }

    [Fact]
    public void AuthoredAndAmbiguousTanksDoNotClaimNativePlacementBits()
    {
        using var run = new PackagedStage(false);
        var level = X2SelectedStageTests.Level(events: new JsonArray(
            Tank(5, 90, 0x10), Tank(5, 90, 0x40), Tank(5, 91, 2), Tank(11, 120, 8)));
        var manager = new CampaignGameManager("mixed", [level], level.Id);
        Bind(run.Game, level, manager);
        foreach (int x in new[] { 90, 91, 92 })
            Assert.True(manager.TryCollect(PersistentItemKind.SubTank, Placement(level.Id, PersistentItemKind.SubTank, x)));
        Assert.Equal(Cells(0, 0), Display(manager));
        var other = X2SelectedStageTests.Level(game: "X3", events: new JsonArray(Tank(11, 120, 8)));
        Bind(run.Game, other, manager);
        Assert.True(manager.TryCollect(PersistentItemKind.HeartTank,
            Placement(other.Id, PersistentItemKind.HeartTank, 120)));
        Assert.Equal(Cells(0, 0), Display(manager));
    }
}
