using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, 2)]
    [InlineData(false, 8)]
    public void X1SlotCollectionKeepsTheImmediateAmmoCredit(bool small, int credit)
    {
        PrepareEventSpawning();
        Floor();
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = Target();
        player.Origin = (20, 160);
        Assert.Null(engine.SelectedSpecialWeapon);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16);
        if (small)
            PrepareFacingSprite<SmallAmmoRecover>("X Weapons", "SmallAmmoRecover", 8);
        else
            PrepareFacingSprite<BigAmmoRecover>("X Weapons", "BigAmmoRecover", 8);
        Item drop = small ? engine.DropSmallAmmoRecover((151, 103), 240) : engine.DropBigAmmoRecover((151, 103), 240);
        drop.UseX1RecoveryMotion = true;
        Assert.True(slots.TryReserveUntilDeath(drop, out _));
        slots.Pool.WriteRetainedByte(drop.Index, 0x27, 0xDA);
        engine.spawnedEntities.Remove(drop);
        FinishSpawn(drop);
        TickRecoveryActor(drop);
        TickRecoveryActor(drop);
        Assert.Equal(0xDA, slots.Pool.ReadRetainedByte(drop.Index, 0x27));
        player.Origin = drop.Origin;
        TickRecoveryActor(drop);
        Assert.True(drop.Collected);
        Assert.Equal(credit, slots.Pool.ReadRetainedByte(drop.Index, 0x27));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(drop);
        Assert.True(slots.Pool.IsVacant(0));
        Assert.Equal(credit, slots.Pool.VacantRecord(0)[0x27]);
    }

    [Fact]
    public void X1SlotCollectionResumesTheImportedBlinkByteThroughExpiration()
    {
        var slots = PrepareImportedAmmo(out var ram);
        X1DropImport.Restore(engine, ram, SpawnImportedActor);
        var drop = Assert.Single(engine.Entities.OfType<BigAmmoRecover>());
        Assert.Equal(0xD8, slots.Pool.ReadRetainedByte(drop.Index, 0x27));
        for (int i = 1; i <= 19; ++i)
        {
            TickRecoveryActor(drop);
            Assert.Equal(0xD8 - i, slots.Pool.ReadRetainedByte(drop.Index, 0x27));
        }
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(drop);
        Assert.Equal(0xC5, slots.Pool.VacantRecord(0)[0x27]);
    }

    [Fact]
    public void X1SlotCollectionBeginsBlinkingOnlyBelowSixtyRemaining()
    {
        var drop = DropIntroAmmo(true, out _, out var slots);
        slots.Pool.WriteRetainedByte(drop.Index, 0x27, 0xA0);
        engine.spawnedEntities.Remove(drop);
        FinishSpawn(drop);
        for (int tick = 0; tick < 67; ++tick)
            TickRecoveryActor(drop);
        Assert.True(drop.DurationFrameCounter >= 2);
        Assert.Equal(0, slots.Pool.ReadRetainedByte(drop.Index, 0x27));
        drop.DurationFrameCounter = drop.DurationFrames - 60 + 2;
        TickRecoveryActor(drop);
        Assert.Equal(0, slots.Pool.ReadRetainedByte(drop.Index, 0x27));
        TickRecoveryActor(drop);
        Assert.Equal(0xFF, slots.Pool.ReadRetainedByte(drop.Index, 0x27));
    }
}
