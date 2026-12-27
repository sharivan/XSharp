using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Igloo PrepareX1IglooReceiver()
    {
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.UseOriginalObjectSlots = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var igloo = PrepareIglooGenerator();
        igloo.SpawnOnCameraColumn = true;
        igloo.CheckTouchingEntities = false;
        PrepareBusterSheet();
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Enemy Helmet Hit"] = 0;
        engine.Player.Direction = Direction.RIGHT;
        return igloo;
    }

    private static void AdmitIglooShot(Weapon shot)
    {
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.CheckTouchingEntities = false;
        shot.KillOnOffscreen = false;
    }

    [Fact]
    public void X1IglooUsesThePreviousViewportFlagForContact()
    {
        var igloo = PrepareX1IglooReceiver();
        var camera = engine.Camera;
        var home = camera.Origin;
        igloo.Origin = (camera.Left + 48, camera.Top + 100);
        camera.SetOrigin(home + (81, 0), false);
        TickTombotActor(igloo);
        Assert.False(igloo.Visible);
        Assert.False(igloo.MarkedToRemove);

        // Rev 1 $82:80B4 includes X = -32. $87:E381 restores +$0E
        // after this update's collision scan has already returned.
        camera.SetOrigin(home + (80, 0), false);
        var lemon = (BusterLemon)engine.ShootLemon(engine.Player, engine.Player.Origin, true, 42).Target;
        AdmitIglooShot(lemon);
        lemon.Origin = igloo.Origin;
        TickTombotActor(igloo);
        Assert.True(igloo.Visible);
        Assert.True(lemon.Damage > 0);
        TickTombotActor(igloo);
        Assert.Equal(FixedSingle.ZERO, lemon.Damage);
    }

    [Fact]
    public void X1IglooChecksTheCompletedDashShotBeforeTheNextWeaponUpdate()
    {
        var igloo = PrepareX1IglooReceiver();
        // Translate the collision by (-5120, -576) into the test camera.
        igloo.Origin = (144.15625, 106.2578125);
        var lemon = (BusterLemon)engine.ShootLemon(engine.Player, engine.Player.Origin, true, 42).Target;
        AdmitIglooShot(lemon);
        lemon.Origin = (87.75, 112);

        // Ride 237..240. The shot crosses the left edge during the horizontal sweep.
        Assert.False(lemon.CanHit(igloo));
        TickTombotActor(lemon);
        TickRecoveryActor(igloo);
        Assert.Equal(new Vector(93.75, 112), lemon.Origin);
        Assert.Equal(new Vector(6, 0), lemon.Velocity);
        Assert.Equal(FixedSingle.ZERO, lemon.Damage);
        Assert.Equal(Igloo.HP, igloo.Health);
        TickTombotActor(lemon);
        Assert.Equal(new Vector(93.75, 112), lemon.Origin);
        Assert.Equal(new Vector(-6, -3), lemon.Velocity);
        TickTombotActor(lemon);
        Assert.Equal(new Vector(87.75, 109.25), lemon.Origin);
    }

    [Fact]
    public void X1IglooTakesOneWeaponInSlotOrderAndDefersTheFullChargeRicochet()
    {
        var igloo = PrepareX1IglooReceiver();
        // Translate the collision by (-5504, -512) into the test camera.
        igloo.Origin = (144, 90);
        // Make entity creation and shot slot allocation deliberately disagree.
        var lemon = (BusterLemon)engine.ShootLemon(engine.Player, engine.Player.Origin, true, 42).Target;
        var charge = (X1FullCharge)engine.ShootCharged(engine.Player, engine.Player.Origin, 42).Target;
        AdmitIglooShot(charge);
        AdmitIglooShot(lemon);
        charge.Velocity = (-6, 2.5); // Retained +$1A and +$1C from the earlier ricochet.
        for (int i = 0; i < 9; i++)
            TickTombotActor(charge);

        // Ride 353..354. +$1C survives launch but never contributes to motion.
        charge.Origin = (79.75, 118.25);
        lemon.Origin = (87, 114);
        TickTombotActor(charge);
        TickRecoveryActor(lemon);
        Assert.Equal(new Vector(87.75, 118.25), charge.Origin);
        Assert.Equal(new Vector(8, 2.5), charge.Velocity);
        Assert.True(charge.CanHit(igloo));
        Assert.True(lemon.CanHit(igloo));
        TickRecoveryActor(igloo);
        Assert.Equal(Igloo.HP, igloo.Health);
        Assert.Equal(FixedSingle.ZERO, charge.Damage);
        Assert.True(lemon.Damage > 0);
        Assert.Equal(new Vector(87.75, 118.25), charge.Origin);

        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
        Assert.Equal(1, pool.ReadRetainedByte(charge.Index, 0x30));
        Assert.Equal(102, pool.ReadRetainedWord(charge.Index, 0x33));
        Assert.Equal(107, pool.ReadRetainedWord(charge.Index, 0x35));

        // 355..368. The earlier slot changes to the saved contact and no
        // longer blocks the scan. The pellet is eligible on that same update.
        for (int age = 0; age < 14; age++)
        {
            TickTombotActor(charge);
            TickRecoveryActor(lemon);
            TickRecoveryActor(igloo);
            Assert.True(charge.Exploding);
            Assert.Equal(2, pool.ReadRetainedByte(charge.Index, 0x30));
            Assert.False(charge.MarkedToRemove);
            Assert.Equal(new Vector(102.75, 107.25), charge.Origin);
            Assert.Equal(new Vector(8, 2.5), charge.Velocity);
            Assert.Equal(4, charge.X1TransferParts);
            Assert.Equal(age switch { 0 or 4 => 16, 10 or 12 => 4, _ => 0 }, charge.X1TransferTiles);
            if (age == 0)
            {
                Assert.Equal(FixedSingle.ZERO, lemon.Damage);
                Assert.Equal(new Vector(99, 114), lemon.Origin);
                Assert.Equal(new Vector(6, 0), lemon.Velocity);
            }
            if (age == 1)
            {
                Assert.Equal(new Vector(99, 114), lemon.Origin);
                Assert.Equal(new Vector(-6, -3), lemon.Velocity);
            }
        }
        TickTombotActor(charge);
        Assert.True(charge.MarkedToRemove);
        Assert.Equal(Igloo.HP, igloo.Health);
    }
}
