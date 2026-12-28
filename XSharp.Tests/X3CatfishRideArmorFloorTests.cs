using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Sprite CreateCatfishFloor(bool slots = false)
    {
        PrepareEventSpawning();
        EncounterTerrain(PalettePackage("X3", 5), new Box(3184, 1392, 192, 160));
        engine.Camera.SetOrigin(3280, 1440, false);
        Target().Origin = (3280, 1455);
        PrepareEnemyExplosion();
        engine.UseOriginalObjectSlots = slots;
        var floor = Assert.IsAssignableFrom<Sprite>(engine.AddObjectEvent(0x3A, 0, (3280, 1488)));
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(floor));
        if (slots) Assert.Equal(0x0D18, floor.CameraEventSlotAddress);
        floor.Spawn();
        floor.NotifySpawn();
        floor.PostSpawn();
        return floor;
    }

    private ChimeraRideArmor FloorVehicle(ChimeraState phase, int x, int y)
    {
        PrepareRideArmor();
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Spawn();
        armor.CreateResources();
        armor.NotifySpawn();
        armor.PostSpawn();
        typeof(ChimeraRideArmor).GetProperty(nameof(armor.Phase))!.SetValue(armor, phase);
        typeof(Sprite).GetProperty(nameof(armor.CheckCollisionWithSolidSprites))!.SetValue(armor, true);
        armor.Origin = (x + 0.25, y + 0.75);
        return armor;
    }

    private void AssertCatfishFloor(int columns, bool full = false)
    {
        int index = 0;
        foreach (int x in new[] { 3272, 3288, 3256, 3304 })
        {
            foreach (int y in new[] { 1480, 1496 })
            {
                var map = engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET);
                Assert.Equal(index < columns ? 0 : 0x3B, (int)map.CollisionData);
                if (index < columns) Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 0), map);
            }
            index++;
        }
        var points = engine.Entities.OfType<X3SmallExplosionEffect>().Select(effect => effect.Origin).ToArray();
        if (full)
        {
            Assert.Empty(points);
            return;
        }
        Assert.Equal(columns * 2, points.Length);
        foreach (int x in new[] { 3272, 3288, 3256, 3304 }.Take(columns))
        {
            Assert.Contains(new Vector(x, 1504), points);
            Assert.Contains(new Vector(x, 1488), points);
        }
    }

    [Fact]
    public void CatfishRideArmorFloorStillOpensWithNoExplosionSlots()
    {
        var floor = CreateCatfishFloor(slots: true);
        var pool = ReserveCarrierRecords(0, effects: true);
        FloorVehicle(ChimeraState.Idle, 3280, 1438);
        StepGansekiCarrier(floor, 2);
        AssertCatfishFloor(0);
        StepGansekiCarrier(floor, 17);
        AssertCatfishFloor(4, full: true);
        Assert.Equal(0, pool.FreeCount);
        StepGansekiCarrier(floor);
        Assert.True(floor.MarkedToRemove);
    }

    [Theory]
    [InlineData(ChimeraState.Empty)]
    [InlineData(ChimeraState.Idle)]
    [InlineData(ChimeraState.Falling)]
    public void CatfishRideArmorFloorStartsOnTopContactAndFinishesWithoutARider(ChimeraState state)
    {
        var floor = CreateCatfishFloor();
        StepGansekiCarrier(floor, 3); // X on foot, no armor.
        AssertCatfishFloor(0);
        var armor = FloorVehicle(state, 3280, 1439);
        StepGansekiCarrier(floor);
        Assert.Equal(new Vector(3280.25, 1438.75), armor.Origin);
        AssertCatfishFloor(0);
        armor.Origin = (3200, 1400);
        for (int visit = 1; visit <= 17; visit++)
        {
            StepGansekiCarrier(floor);
            AssertCatfishFloor(visit < 17 ? 2 : 4);
            Assert.False(floor.MarkedToRemove);
        }
        StepGansekiCarrier(floor);
        Assert.True(floor.MarkedToRemove);
        Assert.False(floor.Respawnable);
    }

    [Theory]
    [InlineData(ChimeraState.Falling, 3280, 1437)]
    [InlineData(ChimeraState.Idle, 3280, 1537)]
    [InlineData(ChimeraState.Idle, 3326, 1488)]
    [InlineData(ChimeraState.Exploding, 3280, 1439)]
    public void CatfishRideArmorFloorRejectsOtherContacts(ChimeraState state, int x, int y)
    {
        var floor = CreateCatfishFloor();
        FloorVehicle(state, x, y);
        StepGansekiCarrier(floor, 20);
        AssertCatfishFloor(0);
    }
}
