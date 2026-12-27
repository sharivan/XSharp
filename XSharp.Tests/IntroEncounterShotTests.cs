using XSharp.Enemies.X1;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.NPCs.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void IntroStunShotRetainsOldSpeedsOnlyUntilTheHiddenAimPass()
    {
        var actor = PrepareIntroArmorTarget();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        var ram = new byte[8192];
        ram[0x1428 + 0x0B] = 0x46;
        ram[0x1428 + 0x1B] = 4;
        ram[0x1428 + 0x1D] = 0xFB;
        ram[0x1428 + 0x27] = 3;
        pool.RestoreVacantRecords(ram);
        actor.Combat.Phase = 0x18;
        actor.Combat.Step = 4;
        actor.AdvanceCombat(new RoadAttackerCarrier(), engine.Player, _ => 0);
        var shot = Assert.Single(engine.Entities.OfType<IntroStunShot>());
        Assert.True(shot.Spawning);
        Assert.False(shot.Visible);
        Assert.Equal(new Vector(4, 5), shot.Velocity);
        Assert.Equal(3, shot.Health.Floor());

        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        var velocity = shot.Velocity;
        var origin = shot.Origin;
        Assert.Equal(1, shot.Health.Floor());
        Assert.NotEqual(Vector.NULL_VECTOR, velocity);
        Assert.NotEqual(new Vector(4, 5), velocity);
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        Assert.False(shot.Visible);
        Assert.Equal(origin, shot.Origin);
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        Assert.Equal(origin + velocity, shot.Origin);
        shot.Kill();

        Assert.True(pool.TryAllocate(5000, out var reused));
        Assert.Equal(0x1428, reused.Address);
        Assert.Equal(0x4616, pool.ReadRetainedWord(5000, 10));
        Assert.Equal(velocity.X.RawValue >> 8, (short)pool.ReadRetainedWord(5000, 26));
        Assert.Equal(-velocity.Y.RawValue >> 8, (short)pool.ReadRetainedWord(5000, 28));
        Assert.Equal(1, pool.ReadRetainedByte(5000, 0x27));
    }

    [Fact]
    public void IntroRescueShotUsesTheSourceSlotAndStoresSpeedWhileTheMuzzleIsStill()
    {
        PrepareEventSpawning();
        PrepareSupport();
        engine.UseOriginalObjectSlots = true;
        var enemies = RoadAttackerCarrier.EnemySlots(engine);
        var source = engine.Entities.Create<Zero>().Target;
        Assert.True(enemies.TryReserveUntilDeath(source, out var parent));
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
        var ram = new byte[8192];
        ram[0x1228 + 0x0B] = 0x23;
        ram[0x1228 + 0x1B] = 6;
        ram[0x1228 + 0x1D] = 1;
        pool.RestoreVacantRecords(ram);
        var armor = new IntroArmorCombat(new RoadAttackerArrival((7370, 414))) { Phase = 26 };
        var rescue = new IntroRescueMotion(armor, (7330, 417), 7203, Vector.NULL_VECTOR);
        for (int i = 0; i < 201; i++)
            rescue.Advance(armor, _ => 0);
        Assert.True(rescue.Fired);
        var shot = IntroRescueShot.Launch(rescue, source);
        Assert.NotNull(shot);
        var origin = shot.Origin;
        Assert.Equal(new Vector(6, -1), shot.Velocity);
        Assert.False(shot.Visible);
        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        rescue.Advance(armor, _ => 0);
        shot.Sync(rescue);
        Assert.True(shot.Visible);
        Assert.Equal(origin, shot.Origin);
        Assert.Equal(new Vector(5, 0), shot.Velocity);
        shot.Kill();
        Assert.True(pool.TryAllocate(5000, out var reused));
        Assert.Equal(0x1228, reused.Address);
        Assert.Equal(0x231C, pool.ReadRetainedWord(5000, 10));
        Assert.Equal(parent.Address, pool.ReadRetainedWord(5000, 12));
        Assert.Equal(0x500, pool.ReadRetainedWord(5000, 26));
        Assert.Equal(0, pool.ReadRetainedWord(5000, 28));
    }
}
