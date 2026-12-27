using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0, 0, 128, 272, 0, 0)]
    [InlineData(1, 3, 7296, 1296, 8, 3)]
    public void X2SelectedStageUsesTheImportedCheckpointGeometryResourcesAndCampaignAtFirstSpawn(
        byte checkpointOverride, ushort point, int x, int y, int objects, int palette)
    {
        var bytes = X2SelectedStageTests.Progress();
        bytes[0x1FB2 - X2StageProgress.Address] = checkpointOverride;
        bytes[0x1FB3 - X2StageProgress.Address] = 6;
        var selected = X2SelectedStageTests.Select(bytes).PrepareStage(X2SelectedStageTests.LevelDirectory());
        var campaign = selected.CreateCampaign("selected-stage");
        Assert.Equal(point, campaign.InitialCheckpoint);
        Assert.Equal("05.xlevel", Path.GetFileName(campaign.InitialLevel.FilePath));

        using var input = campaign.InitialLevel.OpenPackage();
        var package = LevelPackage.Read(input);
        var root = new JsonLevelLoader(package);
        root.ValidateCheckpoint(campaign.InitialCheckpoint);
        var state = root.ResourcesFor(campaign.InitialCheckpoint);
        Assert.Equal(new LevelResourceState(objects, 0, palette), state);
        var loader = new JsonLevelLoader(package.ForResources(state), package);
        var player = SolidPlayer("x2");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, campaign);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine, selected.Level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine, state);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, loader.Stage);
        campaign.OnLevelLoaded(engine, selected.Level);

        Assert.Equal(OriginalGame.X2, engine.CurrentGame);
        Assert.Equal(5, engine.CurrentStage);
        Assert.Equal(31, engine.World.ForegroundLayout.SceneColCount);
        Assert.Equal(16, engine.World.ForegroundLayout.SceneRowCount);
        var checkpoint = package.Entries["checkpoints/checkpoints.json"][point];
        Assert.Equal(new Vector(x, y), JsonLevelLoader.Position(checkpoint.GetProperty("spawn")));
        Assert.Equal(new Vector(x - 128, y), JsonLevelLoader.Position(checkpoint.GetProperty("camera")));
        Assert.Equal(18, JsonLevelLoader.ReadTeleportCollisionDelay(package.Game, package.Entries["level.json"], checkpoint));
        Assert.Equal(18, engine.HealthCapacity.Floor());
        Assert.Equal(ArmorParts.Arms, engine.PlayerArmorParts);

        // Match the cached lives assignment between SpawnX and the campaign callback.
        player.Lives = Consts.X_INITIAL_LIVES;
        campaign.OnPlayerSpawned(engine);
        Assert.Equal(6, player.Lives);
        player.Lives--;
        campaign.OnPlayerSpawned(engine);
        Assert.Equal(5, campaign.Context.Lives);
        Assert.Equal(2, campaign.Context.WeaponEnergy.Count);
        Assert.Throws<InvalidOperationException>(() => campaign.LoadSelectedStage(engine, selected));
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(11, 0x80)]
    [InlineData(5, 0x40)]
    public void X2SelectedStageBindsOnlyUnambiguousAlreadyCollectedNativeTanksBeforeProximity(int id, int mask)
    {
        PrepareEventSpawning();
        JsonObject Placement(int x, int flag) => new()
        {
            ["type"] = 0, ["id"] = id, ["subtype"] = flag, ["x"] = x, ["y"] = 112
        };
        var level = X2SelectedStageTests.Level(events: new JsonArray(
            Placement(96, mask), Placement(97, mask >> 1), Placement(97, mask), Placement(98, mask >> 1)));
        var selected = X2SelectedStageTests.Select(X2SelectedStageTests.Progress()).PrepareStage(level);
        var campaign = selected.CreateCampaign("placements");
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, campaign);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine, level);
        if (id == 11)
            PrepareFacingSprite<HeartTank>("X Weapons", "HeartTank", 44);
        else
            PrepareFacingSprite<SubTankItem>("X Weapons", "SubTank", 44);
        PlacedTankItem Add(int x) => id == 11 ? engine.AddHeartTank((x, 112)) : engine.AddSubTank((x, 112));
        var owned = Add(96);
        Assert.True(campaign.WasCollected(owned.PlacementCollectionId));
        Assert.False(owned.CanSpawnFromProximity());
        Assert.True(Add(97).CanSpawnFromProximity());
        Assert.True(Add(98).CanSpawnFromProximity());
        Assert.True(Add(99).CanSpawnFromProximity());
    }
}
