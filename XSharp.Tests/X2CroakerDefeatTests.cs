using XSharp.Enemies.X2;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private CroakerHopper PrepareCroakerDefeat(Type item)
    {
        PrepareMovieInventory(OriginalGame.X2);
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(CroakerHopper));
        PrepareEnemyExplosion();
        PrepareSlidameDestruction();
        PrepareDropSheet(item);
        return (CroakerHopper)Spawn(typeof(CroakerHopper));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BasicMovementsCroakerDefeatUsesOneRowZeroDrawBeforeTheItemSlotSearch(bool bankFull)
    {
        var body = PrepareCroakerDefeat(typeof(SmallHealthRecover));
        body.Origin = (432, 948);
        var small = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(small.TryAllocate(900, out _)); // The preceding native effect owns the first slot.
        var items = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        if (bankFull)
            for (int i = 0; i < 16; i++)
                Assert.True(items.TryAllocate(1000 + i, out _));

        // Basic Movements update 1723. The stage draws before enemy $17.
        engine.RNG.UpdateSeed(0x0968);
        Assert.Equal(0x1C84, engine.RNG.NextValue());
        body.Health = 3;
        Assert.Equal(0x1C84, engine.RNG.Value);
        body.Health = 0;
        Assert.Equal(0x55D9, engine.RNG.Value);
        var explosion = Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Equal(0x1838, explosion.NativeSlotAddress);
        Assert.Equal(new Vector(432, 948), explosion.Origin);
        if (bankFull)
        {
            Assert.Empty(engine.Entities.OfType<Item>());
            Assert.Equal(0, items.FreeCount);
        }
        else
        {
            var drop = Assert.IsType<SmallHealthRecover>(Assert.Single(engine.Entities.OfType<Item>()));
            Assert.True(drop.Spawning && drop.X2HealthRecovery);
            Assert.Equal(0x1518, drop.CameraEventSlotAddress);
            Assert.Equal(new Vector(432, 948), drop.Origin);
        }
        Assert.Equal(0x01DA, engine.RNG.NextValue()); // The small weather owner runs afterward.
    }

    [Theory]
    [InlineData(188, null)]
    [InlineData(189, typeof(SmallHealthRecover))]
    [InlineData(228, typeof(SmallHealthRecover))]
    [InlineData(229, typeof(SmallAmmoRecover))]
    [InlineData(252, typeof(SmallAmmoRecover))]
    [InlineData(253, typeof(LifeUp))]
    public void CroakerDefeatSelectsTheRowZeroBandsIncludingZeroWeightEntries(ushort seed, Type? expected)
    {
        var body = PrepareCroakerDefeat(expected ?? typeof(SmallHealthRecover));
        engine.RNG.UpdateSeed(seed);
        int calls = 0;
        engine.RNG.Advanced += (_, _) => calls++;
        body.Health = 0;
        Assert.Equal(1, calls);
        if (expected == null)
            Assert.Empty(engine.Entities.OfType<Item>());
        else
            Assert.Equal(expected, Assert.Single(engine.Entities.OfType<Item>()).GetType());
    }

    [Fact]
    public void CroakerRetirementDoesNotUseTheDefeatServices()
    {
        var body = PrepareCroakerDefeat(typeof(SmallHealthRecover));
        engine.RNG.UpdateSeed(0x1C84);
        body.Kill();
        Assert.Equal(0x1C84, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<Item>());
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
    }
}
