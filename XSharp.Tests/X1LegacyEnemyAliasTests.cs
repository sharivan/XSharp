using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;
using X1 = XSharp.Enemies.X1;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Sprite? LoadX1LegacyEnemyAlias(string alias, int subtype)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = alias,
            Properties = new { origin = new { x = 800, y = 640 }, subid = subtype }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        return engine.Entities.OfType<Sprite>().SingleOrDefault(actor => actor.MapClassName == alias);
    }

    [Theory]
    [InlineData("enemy_planty", 0x06, 0, typeof(X1.Planty))]
    [InlineData("enemy_crusher", 0x0F, 0, typeof(X1.Crusher))]
    [InlineData("enemy_road_attacker", 0x11, 0, typeof(X1.RoadAttacker))]
    [InlineData("enemy_dodge_blaster", 0x13, 0x40, typeof(X1.DodgeBlaster))]
    [InlineData("enemy_gulpfer", 0x1D, 0, typeof(X1.Gulpfer))]
    [InlineData("enemy_mad_pecker", 0x1E, 0, typeof(X1.MadPecker))]
    [InlineData("enemy_amenhopper", 0x20, 0, typeof(X1.Amenhopper))]
    [InlineData("enemy_ball_devoux", 0x27, 0x80, typeof(X1.BallDeVoux))]
    [InlineData("enemy_mole_borer", 0x2C, 0, typeof(X1.MoleBorer))]
    [InlineData("enemy_armor_soldier", 0x2F, 0, typeof(X1.ArmorSoldier))]
    [InlineData("enemy_armor_soldier", 0x2F, 0x80, typeof(X1.ArmorSoldier))]
    [InlineData("enemy_hotarion", 0x37, 0, typeof(X1.Hotarion))]
    [InlineData("enemy_compressor", 0x39, 0, typeof(X1.Compressor))]
    [InlineData("enemy_ladder_yadder", 0x3B, 0, typeof(X1.LadderYadder))]
    [InlineData("enemy_ray_field", 0x42, 0x34, typeof(X1.RayField))]
    [InlineData("enemy_ray_trap", 0x44, 0, typeof(X1.RayTrap))]
    [InlineData("enemy_missiles", 0x46, 1, typeof(X1.Missile))]
    [InlineData("enemy_flame_pillar", 0x47, 0, typeof(X1.FlamePillar))]
    [InlineData("enemy_sky_claw", 0x49, 0, typeof(X1.SkyClaw))]
    [InlineData("enemy_sky_claw", 0x49, 0x81, typeof(X1.SkyClaw))]
    [InlineData("enemy_rolling_gabyoall", 0x4F, 0, typeof(X1.RollingGabyoall))]
    [InlineData("enemy_death_rogumer_cannon", 0x50, 0, typeof(X1.DeathRogumerCannon))]
    [InlineData("enemy_lift_cannon", 0x59, 0, typeof(X1.LiftCannon))]
    public void X1LegacyEnemyAliasUsesTheRegisteredNumericActor(string alias, int id, int subtype, Type expected)
    {
        PrepareEventSpawning();
        engine.Content.RegisterModule(new X1.X1EnemiesModule());
        if (expected == typeof(X1.ArmorSoldier)) PrepareArmorContent();
        else PrepareFamily(expected, []);

        var numeric = engine.AddObjectEvent((ushort)id, (ushort)subtype, (640, 512));
        Assert.IsType(expected, numeric);
        var named = LoadX1LegacyEnemyAlias(alias, subtype);
        Assert.IsType(expected, named);
        var enemy = Assert.IsAssignableFrom<ContentEnemy>(named);
        Assert.Equal(new Vector(800, 640), enemy.Origin);
        Assert.Equal(enemy.Origin, enemy.ProximitySpawnOrigin);
        Assert.True(enemy.SpawnOnNear);
        Assert.Equal(numeric.SpawnOnCameraColumn, enemy.SpawnOnCameraColumn);
        Assert.Equal(numeric.Respawnable, enemy.Respawnable);
        Assert.False(enemy.Alive || enemy.Spawning);

        // Several native selectors become named properties during placement.
        switch (enemy)
        {
            case X1.ArmorSoldier soldier:
                Assert.Equal(subtype == 0x80, soldier.StartsArmored);
                break;
            case X1.DodgeBlaster blaster:
                Assert.True(blaster.StartFacingRight);
                break;
            case X1.RayField field:
                Assert.Equal(X1.RayFieldPattern.Cross, field.Pattern);
                Assert.True(field.DelayedCharge && field.TriggersSpecialEvent);
                break;
            case X1.SkyClaw claw:
                Assert.Equal(subtype == 0x81, claw.EmergesFromBelow);
                Assert.Equal(subtype == 0, claw.Respawnable);
                break;
        }
    }

    [Fact]
    public void X1LegacyEnemyAliasKeepsTheEngineFallbackWithoutTheEnemyModule()
    {
        PrepareEventSpawning();
        var numeric = engine.AddObjectEvent(0x06, 0, (640, 512));
        Assert.IsType<XSharp.Engine.Entities.Enemies.Planty>(numeric);
        var named = Assert.IsType<XSharp.Engine.Entities.Enemies.Planty>(LoadX1LegacyEnemyAlias("enemy_planty", 0));
        Assert.Equal(new Vector(800, 640), named.Origin);
        Assert.True(named.SpawnOnNear);
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(true, 2)]
    public void X1LegacyEnemyAliasRespectsReservedArmorSubtypes(bool objects, int subtype)
    {
        PrepareEventSpawning();
        engine.Content.RegisterModule(new X1.X1EnemiesModule());
        if (objects)
        {
            engine.Content.RegisterModule(new X1ObjectsModule());
            PrepareArmorContent();
        }

        var numeric = engine.AddObjectEvent(0x2F, (ushort)subtype, (640, 512));
        var named = LoadX1LegacyEnemyAlias("enemy_armor_soldier", subtype);
        if (objects && subtype == 1)
        {
            Assert.True(Assert.IsType<RideArmor>(numeric).NativeEventPlacement);
            Assert.True(Assert.IsType<RideArmor>(named).NativeEventPlacement);
        }
        else
        {
            // The enemy module handled the event and deliberately returned no actor.
            Assert.Null(numeric);
            Assert.Null(named);
        }
        Assert.Empty(engine.Entities.OfType<XSharp.Engine.Entities.Enemies.ArmorSoldier>());
    }
}
