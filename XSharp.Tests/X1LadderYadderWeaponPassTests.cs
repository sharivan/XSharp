using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-2, 15, 108)] // First recorded receiver, contact Y at the overlap midpoint.
    [InlineData(2, 13, 113)]  // Second receiver, its last pixel of motion selects the gun Y.
    [InlineData(-2, 24, 113)] // The target enters the inclusive boundary on its own update.
    public void X1LadderYadderChecksWeaponsAfterMoving(int offset, int gap, int contactY)
    {
        PrepareEventSpawning();
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.UseOriginalObjectSlots = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        Prepare(typeof(LadderYadder));
        PrepareBusterSheet();
        PrepareEnemyExplosion();
        Floor();
        var player = Target();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManXStrict);
        player.Direction = Direction.RIGHT;
        player.Origin = (75 + offset, 108 + gap);
        var body = (LadderYadder)Spawn(typeof(LadderYadder));
        body.SpawnOnCameraColumn = true;
        body.UpdatePartition(true);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        void AdvanceClock() => clock.SetValue(engine, engine.FrameCounter + 1);

        // Run the initial hold. Empty terrain above reverses the climb
        // on the first moving visit, advancing Y from 100 to 101.
        for (int i = 0; i < 31; i++)
        {
            AdvanceClock();
            TickRecoveryActor(body);
        }
        Assert.Equal(1, body.OriginalControl.HoldWait);
        AdvanceClock();
        var shot = Assert.IsType<X1FullCharge>(engine.ShootCharged(player, player.Origin, 6).Target);
        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        TickRecoveryActor(shot);
        TickRecoveryActor(body);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal((FixedSingle)3, body.Health);

        AdvanceClock();
        player.Origin += (3, -2);
        TickRecoveryActor(shot);
        Assert.Equal(new Vector(103 + offset, 100 + gap), shot.Origin);
        Assert.Equal((FixedSingle)3, body.Health);
        TickRecoveryActor(body);
        Assert.Equal(new Vector(100, 101), body.Origin);
        Assert.Equal(FixedSingle.ZERO, body.Health);
        Assert.True(body.MarkedToRemove);
        Assert.True(shot.Damage > 0);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
        Assert.Equal(0, pool.ReadRetainedByte(shot.Index, 0x30));
        Assert.Equal(103 + offset, pool.ReadRetainedWord(shot.Index, 0x33));
        Assert.Equal(contactY, pool.ReadRetainedWord(shot.Index, 0x35));
    }

    [Theory]
    [InlineData("x1-strict", false, true)]
    [InlineData("x1-strict", true, false)]
    [InlineData("x2", true, true)]
    [InlineData("x3", true, true)]
    public void X1LadderYadderLeavesOrdinaryTouchForOtherDispatches(string profile, bool placed, bool earlyMotion)
    {
        Prepare(typeof(LadderYadder));
        engine.UpdatePlayerPhysicsBeforeActors = earlyMotion;
        Target().CapturePhysics(PlayerPhysicsProfile.FromName(profile));
        var body = (LadderYadder)Spawn(typeof(LadderYadder));
        body.SpawnOnCameraColumn = placed;
        Assert.False(body.OwnsWeaponCollisionPass);
    }
}
