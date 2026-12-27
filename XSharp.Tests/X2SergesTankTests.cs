using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void SergesTankIsTheOnlyDirectRoomPlacementInItsFamily()
    {
        var package = X2EncounterTerrain("10", new Box(2560, 256, 512, 224));
        var placements = package.Entries["events/native.json"].EnumerateArray().Where(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() is 0x61 or 0x63);
        var body = Assert.Single(placements);
        Assert.Equal((69, 0x61, 0), (body.GetProperty("index").GetInt32(),
            body.GetProperty("id").GetInt32(), body.GetProperty("subtype").GetInt32()));
        Assert.Equal((2624, 368), (body.GetProperty("x").GetInt32(), body.GetProperty("y").GetInt32()));
        var registry = new EnemyContentRegistry();
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X2, 0x61));
        registry.RegisterModule(new X2BossesModule());
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X2, 0x63));
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X2, 0x56));
        Assert.Equal("XSharp.Bosses.X2.SergesTank", registry.GetDefaultActorType(OriginalGame.X2, 0x61)?.FullName);
        foreach (ushort variant in new ushort[] { 2, 4, 6 })
        {
            Assert.True(registry.TryCreate(OriginalGame.X2, 0x61, engine, variant, (2624, 368), out var rejected));
            Assert.Null(rejected);
        }
        foreach (ushort stage in new ushort[] { 9, 11 })
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
            Assert.True(registry.TryCreate(OriginalGame.X2, 0x61, engine, 0, (2624, 368), out var rejected));
            Assert.Null(rejected);
        }
        Assert.Null(engine.Boss);
    }
}
