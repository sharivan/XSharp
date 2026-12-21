using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private RideArmorModule PrepareModule(RideArmorModuleType model, RideArmorModels owned)
    {
        PrepareEventSpawning();
        var manager = new DemoGameManager("modules", new LevelDefinition("test", () => new MemoryStream()));
        manager.Context.RideArmors = owned;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        PrepareFacingSprite<RideArmorModule>(nameof(XSharp.Engine.Entities.Objects.RideArmorStation), "StationSelector", 20);
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"] = JsonNode.Parse($$$"""
            [{"ClassName":"item_ride_armor_module","Properties":{"Model":"{{{model}}}",
              "origin":{"x":"120","y":"128"},"SpawnOnNear":true,"Respawnable":true}}]
            """)!;
        using var stream = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(stream))) action(engine);
        return Assert.Single(engine.Entities.OfType<RideArmorModule>());
    }

    [Theory]
    [InlineData(RideArmorModuleType.Kangaroo, RideArmorModels.Kangaroo, 4)]
    [InlineData(RideArmorModuleType.Hawk, RideArmorModels.Hawk, 8)]
    [InlineData(RideArmorModuleType.Frog, RideArmorModels.Frog, 12)]
    public void RideArmorModulePickupPreservesOtherModelsAndSuppressesReentry(RideArmorModuleType model,
        RideArmorModels expected, int first)
    {
        var module = PrepareModule(model, RideArmorModels.Chimera);
        Assert.Equal(model, module.Model);
        Assert.True(module.SpawnOnNear && module.Respawnable && module.CanSpawnFromProximity());
        module.Spawn();
        FinishSpawn(module);
        Assert.Equal(new Box(112, 120, 16, 16).LeftTop, module.Hitbox.LeftTop);
        Assert.Equal(new Vector(128, 136), module.Hitbox.RightBottom);
        int[] relative = [1, 0, 2, 3, 2, 0];
        for (int i = 0; i < 24; i++)
        {
            Assert.Equal(first + relative[System.Math.Max(0, i - 2) / 2 % 6], module.CurrentAnimation.CurrentFrame);
            module.PreThink();
            module.DoFrame();
        }

        var player = Target();
        typeof(Item).GetMethod("OnStartTouch", BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(module, [player]);
        Assert.True(module.Collected && module.MarkedToRemove);
        Assert.Equal(expected | RideArmorModels.Chimera, engine.GameManager.Context.RideArmors);
        Assert.False(module.CanSpawnFromProximity());
        Assert.True(engine.Freezing);
        Assert.Equal(16, engine.FreezingFrames);
        engine.GameManager.Context.RideArmors = RideArmorModels.Chimera;
        Assert.True(module.CanSpawnFromProximity());
    }

    [Fact]
    public void RideArmorModuleCanBeFoundBeforeObtainingChimera()
    {
        var module = PrepareModule(RideArmorModuleType.Frog, RideArmorModels.Hawk);
        Assert.True(module.CanSpawnFromProximity());
        engine.GameManager.Context.RideArmors |= RideArmorModels.Frog;
        Assert.False(module.CanSpawnFromProximity());
        module.Spawn();
        FinishSpawn(module);
        Assert.True(module.MarkedToRemove);
        Assert.False(engine.Freezing);
    }
}
