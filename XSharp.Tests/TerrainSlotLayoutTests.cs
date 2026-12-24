using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void X3TerrainSlotLayoutTransferKeepsFourGameplayUpdatesBeforeReuse(bool breakFirst, bool menuScanner)
    {
        PrepareTerrainGroup(true, 0);
        var block = engine.Entities.Create<Breakable>(new
        {
            Origin = new Vector(160, 128),
            SpawnWithGroup = true,
            DestructionMask = 1,
            ReplaceMapOnBreak = false
        }).Target;
        block.Place(false);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var slots = CameraEventSpawner.X3EnemySlots.Pool;
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(block));
        block.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.Equal(0x0D18, block.CameraEventSlotAddress);
        Assert.Equal(14, slots.FreeCount);

        var menu = engine.Stage.CreateLayout("preview");
        menu.Active = true;
        if (menuScanner) menu.Add<CameraEventSpawner>();
        if (breakFirst) block.BreakInput();
        menu.Attach(block);
        if (!breakFirst) block.BreakInput();
        Assert.True(block.GroupBroken && block.MarkedToRemove);
        Assert.Equal(4, block.SlotUpdates);

        // Menu updates clean up the sprite but must not consume the gameplay
        // slot's remaining delay, even if this layout has its own scanner.
        for (int i = 0; i < 5; i++) menu.Advance(Keys.NONE);
        Assert.True(block.Dead);
        Assert.Equal(4, block.SlotUpdates);
        Assert.Same(block, Assert.Single(scanner.PendingTerrain));
        for (int remaining = 4; remaining > 0; remaining--)
        {
            Assert.Equal(remaining, block.SlotUpdates);
            Assert.Equal(14, slots.FreeCount);
            Assert.True(slots.TryGetOwnedSlot(block.Index, out var owned));
            Assert.Equal(0x0D18, owned.Address);
            TickTerrain(scanner);
        }
        Assert.Empty(scanner.PendingTerrain);
        Assert.Equal(0, block.SlotUpdates);
        Assert.Equal(0, block.CameraEventSlotAddress);
        Assert.False(slots.TryGetOwnedSlot(block.Index, out _));
        Assert.Equal(15, slots.FreeCount);
        Assert.True(slots.TryAllocate(5000, out var reused));
        Assert.Equal(0x0D18, reused.Address);
        TickTerrain(scanner);
        Assert.True(slots.TryGetOwnedSlot(5000, out _));
    }
}
