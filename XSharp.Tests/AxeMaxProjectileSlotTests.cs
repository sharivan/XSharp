using System.Reflection;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private AxeMax StartAxeMaxProjectilePile()
    {
        var actor = PrepareAxeMaxAudioActor(2);
        actor.SpawnOnCameraColumn = true;
        InitializePendingAxeMaxSprites();
        Assert.True(actor.DeferPile);
        actor.Origin = (100.5, 100.25);
        actor.TrunkBase.Origin = actor.Origin;
        typeof(AxeMax).GetMethod("OnThink", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, null);
        return actor;
    }

    [Fact]
    public void AxeMaxProjectileSlotsKeepAnEarlierBombOutOfTheNextBombsRecord()
    {
        var bee = PrepareBombCarrier();
        engine.UseOriginalObjectSlots = true;
        var actor = StartAxeMaxProjectilePile();
        InitializePendingAxeMaxSprites();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        BombBeenBomb Drop()
        {
            typeof(BombBeen).GetMethod("DropBomb", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(bee, [FixedSingle.FromSubpixels(128)]);
            return Assert.Single(engine.Entities.OfType<BombBeenBomb>(), bomb => bomb.Spawning && !bomb.MarkedToRemove);
        }

        var first = Drop();
        FinishSpawn(first);
        first.Origin = (110, 120.5);
        first.Velocity = (0.5, 7);
        first.Kill();
        actor.Kill();

        var next = Drop();
        Assert.Equal(0, next.OriginalPhase);
        Assert.Equal(new Vector(bee.Origin.X.Floor(), bee.Origin.Y.Floor() + 10), next.Origin);
        Assert.Equal(Vector.NULL_VECTOR, next.Velocity);
        Assert.True(pool.TryGetOwnedSlot(next.Index, out var slot));
        Assert.Equal(0x1428, slot.Address);
        Assert.Equal(128, pool.VacantRecord(3)[7]);
        FinishSpawn(next);
        TickBomb(next);
        Assert.Equal(2, next.OriginalPhase);
        Assert.Equal(new Vector(0.5, 0), next.Velocity);
    }

    [Fact]
    public void AxeMaxProjectileSlotsAreReservedBeforeInitializationAndReleasedByTheirOwners()
    {
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var actor = StartAxeMaxProjectilePile();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        var pile = actor.TrunkBase;
        Assert.True(pile.Spawning);
        Assert.True(pool.TryGetOwnedSlot(pile.Index, out var bottom));
        Assert.Equal(0x1428, bottom.Address);
        Assert.Equal(2, pile.TrunkPile.Count);
        for (int i = 0; i < 2; i++)
        {
            var trunk = pile.TrunkPile[i].Target;
            Assert.True(trunk.Spawning);
            Assert.True(pool.TryGetOwnedSlot(trunk.Index, out var slot));
            Assert.Equal(0x1468 + 64 * i, slot.Address);
        }
        InitializePendingAxeMaxSprites();
        Assert.True(pool.IsVacant(3));
        pile.TrunkPile[0].Target.Kill();
        Assert.False(pool.IsVacant(0));
        Assert.True(pool.IsVacant(1));
        Assert.False(pool.IsVacant(2));
        actor.Kill();
        Assert.True(pool.IsVacant(0));
        Assert.True(pool.IsVacant(2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void AxeMaxProjectileSlotsRequireTheBaseButAllowMissingLogs(int free)
    {
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        for (int i = 0; i < 8 - free; i++)
            Assert.True(pool.TryAllocate(5000 + i, out _));

        var actor = StartAxeMaxProjectilePile();
        Assert.Equal(free == 0, actor.MarkedToRemove);
        Assert.Equal(free > 0, actor.TrunkBase.Spawning);
        Assert.Equal(System.Math.Max(0, free - 1), actor.TrunkBase.TrunkPile.Count);
        Assert.False(pool.HasFree);
    }

    [Fact]
    public void AxeMaxProjectileSlotsRetainTheirOwnFractionsAndClearOldSpeedsOnInitialization()
    {
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        var ram = new byte[8192];
        ram[0x1428 + 7] = 0xC0;
        ram[0x1468 + 4] = 0x40;
        ram[0x1428 + 26] = ram[0x1468 + 26] = 0x80;
        ram[0x1428 + 29] = ram[0x1468 + 29] = 0xF9;
        pool.RestoreVacantRecords(ram);
        var actor = StartAxeMaxProjectilePile();
        var pile = actor.TrunkBase;
        var first = pile.TrunkPile[0].Target;
        Assert.Equal(new Vector(100, 100.75), pile.Origin);
        Assert.Equal(new Vector(100.25, 84), first.Origin);
        Assert.Equal(new Vector(0.5, 7), pile.Velocity);
        Assert.Equal(pile.Velocity, first.Velocity);
        InitializePendingAxeMaxSprites();
        Assert.Equal(Vector.NULL_VECTOR, first.Velocity);
        Assert.Equal(Vector.NULL_VECTOR, pile.Velocity);
        actor.Kill();
        Assert.Equal(0xC0, pool.VacantRecord(0)[7]);
        Assert.Equal(0x40, pool.VacantRecord(1)[4]);
        for (int i = 0; i < 2; i++)
            Assert.Equal(0, BitConverter.ToInt32(pool.VacantRecord(i)[26..]));
    }
}
