using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // EntityFactory.Create invokes this test's precache action before creating
    // the actor. A competing allocation here exposes a check-then-reserve gap.
    private static void CompeteForTheLastX2ArmSlot()
    {
        BaseEngine.Engine.X2WeaponPool().Pool.TryAllocate(1000, out _);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2ArmSlotIsClaimedBeforeTheFactoryCanSpendTheLastRecord(bool second)
    {
        var owner = PrepareX2ArmSlotHost();
        var pool = ImportX2ArmSlots(engine.X2WeaponPool().Pool, 1);
        var type = second ? typeof(X2PurpleBuster) : typeof(X2StoredBuster);
        var competition = new PrecacheAction(type)
        {
            Method = typeof(CommonEnemyIntegrationTests).GetMethod(nameof(CompeteForTheLastX2ArmSlot),
                BindingFlags.Static | BindingFlags.NonPublic)!
        };
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = competition;

        Assert.True(engine.FireX2StoredArmShot(owner, second, 2, second ? (byte)132 : (byte)120));
        Assert.True(competition.Called);
        Assert.False(pool.TryGetOwnedSlot(1000, out _));
        var part = Assert.Single(engine.Entities.OfType<BusterWeapon>());
        Assert.True(pool.TryGetOwnedSlot(part.Index, out var slot));
        Assert.Equal(0x10D8, slot.Address);
        Assert.Equal(1, owner.shots);
        Assert.True(owner.shootingCharged);

        part.Kill();
        Assert.Equal(1, pool.FreeCount);
        Assert.Equal(0, owner.shots);
        Assert.False(owner.shootingCharged);
    }

    [Fact]
    public void X2ArmSlotFailedOwnershipTransferRollsBackTheUnspawnedActor()
    {
        var owner = PrepareX2ArmSlotHost();
        var pool = ImportX2ArmSlots(engine.X2WeaponPool().Pool, 2);
        // Simulate a stale owner using the index the factory will recycle.
        var old = engine.Entities.Create<X2StoredBuster>().Target;
        int recycled = old.Index;
        engine.Entities.Remove(old);
        Assert.True(pool.TryAllocate(recycled, out var existing));
        int count = engine.Entities.Count;

        Assert.False(engine.FireX2StoredArmShot(owner, false, 2, 120));
        Assert.Equal(count, engine.Entities.Count);
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());
        Assert.True(pool.TryGetOwnedSlot(recycled, out var retained));
        Assert.Equal(existing, retained);
        Assert.Equal(1, pool.FreeCount);
        Assert.Equal(0, owner.shots);
        Assert.False(owner.shootingCharged);

        pool.ReleaseController(recycled);
        var retry = QueueX2FirstStock(owner);
        Assert.True(pool.TryGetOwnedSlot(retry.Index, out var slot));
        Assert.Equal(existing, slot);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2ArmSlotExhaustionLeavesExistingShotOwnershipAndTheEntityListIntact(bool second)
    {
        var owner = PrepareX2ArmSlotHost();
        var pool = ImportX2ArmSlots(engine.X2WeaponPool().Pool, 1);
        var previous = QueueX2FirstStock(owner);
        int count = engine.Entities.Count;
        Assert.False(engine.FireX2StoredArmShot(owner, second, 2, second ? (byte)132 : (byte)120));
        Assert.Equal(count, engine.Entities.Count);
        Assert.Same(previous, Assert.Single(engine.Entities.OfType<BusterWeapon>()));
        Assert.True(pool.TryGetOwnedSlot(previous.Index, out _));
        Assert.Equal(1, owner.shots);
        Assert.True(owner.shootingCharged);
    }
}
