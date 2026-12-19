using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void SpawnImportedActor(Entity actor)
    {
        actor.Spawn();
        engine.spawnedEntities.Remove(actor);
        FinishSpawn(actor);
    }

    [Theory]
    [InlineData("01010000407E1C7CB3010205A80E81000024000172A8088B0000000140F94000", 19)]
    [InlineData("01010000B06E1C09B3010205A80E8100002400016CA80889000030FE10F94000", 14)]
    public void ImportedExplosionResumesWithoutStartingAnotherSound(string hex, int age)
    {
        PrepareEventSpawning();
        PrepareExplosionSlotFixture();
        var record = Convert.FromHexString(hex);
        var registry = new EnemyContentRegistry();
        HashSet<Type> prepared = [typeof(X1SmallExplosionEffect)];
        var import = registry.GetX1EffectImporter(2, prepared);
        Assert.NotNull(import);
        var burst = Assert.IsType<X1SmallExplosionEffect>(import(engine, 1, record));
        SpawnImportedActor(burst);
        Assert.Equal(age, burst.FrameCounter);
        Assert.Equal(ExplosionEffectSound.NONE, burst.EffectSound);
        Assert.Equal(new Vector(BitConverter.ToUInt16(record, 5) + record[4] / 256.0,
            BitConverter.ToUInt16(record, 8) + record[7] / 256.0), burst.Origin);
        record[19] = 4;
        Assert.Null(import(engine, 1, record));
        record[19] = 1;
        record[20]++;
        Assert.Null(import(engine, 1, record));
        prepared.Clear();
        Assert.Null(registry.GetX1EffectImporter(2, prepared));
    }

    [Fact]
    public void X1ActorAdaptersAreScopedToPreparedTypesAndModuleRegistration()
    {
        var registry = new EnemyContentRegistry();
        HashSet<Type> prepared = [typeof(RoadAttackerCarrier), typeof(RoadAttacker)];
        var ram = CarrierRam(true);
        Assert.Empty(registry.GetX1ActorImporters(prepared));
        Assert.False(registry.SupportsX1EncounterHold(ram, prepared));
        registry.RegisterModule(new X1EnemiesModule());
        Assert.Equal(2, registry.GetX1ActorImporters(prepared).Count());
        Assert.True(registry.SupportsX1EncounterHold(ram, prepared));
        Assert.False(registry.SupportsX1EncounterHold(CarrierRam(false), prepared));
        prepared.Remove(typeof(RoadAttackerCarrier));
        Assert.Equal(typeof(RoadAttacker), Assert.Single(registry.GetX1ActorImporters(prepared)).Actor);
        Assert.False(registry.SupportsX1EncounterHold(ram, prepared));
        Assert.Throws<InvalidOperationException>(() =>
            registry.RegisterX1ActorImporter<RoadAttacker>(RoadAttacker.TryImportPair));
    }

    [Theory]
    [InlineData("01010000C06E1C29C8010F02680F81800069000526B21F910000000040F94000", 17, 5, true)]
    [InlineData("01010000006E1C50EE010F10680F8180006900CE55B21FA300000000C0F84000", 35, 206, true)]
    [InlineData("0101000040771C409F010F0EA80E01800029000146B21F990000C0FF40FD4000", 25, 1, false)]
    public void ImportedRoadDebrisStartsOnTheSavedImageAndSubpixel(string hex, int image, int remaining, bool visible)
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        var record = Convert.FromHexString(hex);
        var part = Assert.IsType<RoadAttackerDebris>(RoadAttackerDebris.Import(engine, 5, record));
        SpawnImportedActor(part);
        Assert.Equal(5, part.NativeSlot);
        Assert.Equal(visible, part.Visible);
        Assert.Equal(image, part.Image);
        Assert.Equal(remaining, part.Remaining);
        Assert.Equal(new Vector(BitConverter.ToUInt16(record, 5) + record[4] / 256.0,
            BitConverter.ToUInt16(record, 8) + record[7] / 256.0), part.Origin);
        Assert.Equal(new Vector(BitConverter.ToInt16(record, 26) / 256.0, -BitConverter.ToInt16(record, 28) / 256.0),
            part.Velocity);
        record[19] = 0;
        Assert.Null(RoadAttackerDebris.Import(engine, 5, record));
        record[19] = 1;
        record[20]++;
        Assert.Null(RoadAttackerDebris.Import(engine, 5, record));
        record[11] = 0xFF;
        Assert.Null(RoadAttackerDebris.Import(engine, 5, record));
    }
}
