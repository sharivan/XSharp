using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void AgileFlyerIsTheOnlyDirectPlacementOfTheFortressThreeFamily()
    {
        PrepareX2CameraPool(true);
        var package = X2EncounterTerrain("11", new Box(3072, 3072, 256, 224));
        var placement = Assert.Single(package.Entries["events/native.json"].EnumerateArray().Where(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() is 0x59 or 0x5D));
        Assert.Equal((104, 0x59, 0), (placement.GetProperty("index").GetInt32(),
            placement.GetProperty("id").GetInt32(), placement.GetProperty("subtype").GetInt32()));
        var origin = new Vector(placement.GetProperty("x").GetInt32(), placement.GetProperty("y").GetInt32());
        Assert.Equal(new Vector(3200, 3200), origin);
        var registry = engine.Content;
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X2, 0x59));
        registry.RegisterModule(new X2BossesModule());
        Assert.Equal("XSharp.Bosses.X2.AgileFlyer", registry.GetDefaultActorType(OriginalGame.X2, 0x59)?.FullName);
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X2, 0x5D));
        foreach (ushort variant in new ushort[] { 1, 2, 4 })
        {
            Assert.True(registry.TryCreate(OriginalGame.X2, 0x59, engine, variant, origin, out var rejected));
            Assert.Null(rejected);
        }
        foreach (ushort stage in new ushort[] { 9, 10, 12 })
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
            Assert.True(registry.TryCreate(OriginalGame.X2, 0x59, engine, 0, origin, out var rejected));
            Assert.Null(rejected);
        }
        Assert.Null(engine.Boss);
    }
}
