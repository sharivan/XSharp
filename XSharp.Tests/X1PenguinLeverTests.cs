using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(Direction.LEFT, 0)]
    [InlineData(Direction.RIGHT, 4)]
    public void X1PenguinLeverKeepsTheItemRecordUntilTheLastLiftVisit(Direction facing, byte queue)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        engine.PlayerProfile = PlayerProfile.X1Strict;
        PrepareFacingSprite<PenguinLever>("ChillPenguin", "Lever", 1);
        var lever = engine.Entities.Create<PenguinLever>().Target;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16).Pool;
        for (int i = 0; i < 16; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        lever.SpawnForBoss(0xEA8, (200, 200));
        Assert.False(lever.Alive || lever.Spawning);
        Vector retained = (FixedSingle.FromPixelsAndSubPixels(333, 167), FixedSingle.FromPixelsAndSubPixels(98, 23));
        pool.WriteRetainedByte(1001, 0x12, queue);
        pool.Release(1001, retained);
        lever.SpawnForBoss(0xEA8, (200, 200));
        Assert.Equal(0x1658, lever.CameraEventSlotAddress);
        Assert.Equal(retained, lever.Origin);
        Assert.False(lever.Visible);
        Assert.True(lever.Spawning);
        Assert.Equal(0, lever.ItemPhase);
        Assert.Equal(0x12, pool.ReadRetainedByte(lever.Index, 10));
        Assert.Equal(0xEA8, pool.ReadRetainedWord(lever.Index, 12));
        engine.CompleteGameplaySpawns();
        TickRecoveryActor(lever);
        var camera = engine.WorldCameraLeftTop.RoundToFloor();
        Vector origin = camera + (FixedSingle.FromPixelsAndSubPixels(128, 167), FixedSingle.FromPixelsAndSubPixels(12, 23));
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        void Tick()
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            TickRecoveryActor(lever);
        }
        for (int i = 0; i < 16; i++)
        {
            Assert.Equal(2, lever.ItemPhase);
            Assert.Equal(16 - i, lever.TravelTicks);
            Assert.Equal(origin + (0, i), lever.Origin);
            Tick();
        }
        Assert.Equal(4, lever.ItemPhase);
        Assert.Equal(queue, lever.ReleasedQueue);
        lever.RequestPull(facing);
        Assert.True(lever.PullRequested);
        Assert.Equal(0, lever.StormTicks);
        for (int i = 120; i > 0; i--)
        {
            Tick();
            Assert.False(lever.PullRequested);
            Assert.Equal(6, lever.ItemPhase);
            Assert.Equal(facing, lever.Direction);
            Assert.Equal(i, lever.StormTicks);
        }
        Tick();
        Assert.Equal(4, lever.ItemPhase);
        Assert.Equal(0, lever.StormTicks);
        if (facing == Direction.RIGHT)
        {
            lever.RequestPull(facing);
            Tick();
            Assert.Equal(120, lever.StormTicks);
        }
        lever.ObserveDefeat();
        int retainedStorm = facing == Direction.RIGHT ? 119 : 0;
        for (int i = 0; i < 32; i++)
        {
            lever.ObserveDefeat();
            Assert.Equal(retainedStorm, lever.StormTicks);
            Assert.Equal(8, lever.ItemPhase);
            Assert.Equal(32 - i, lever.TravelTicks);
            Assert.Equal(origin + (0, 16 - i), lever.Origin);
            Assert.False(pool.HasFree);
            Tick();
        }
        Assert.True(lever.MarkedToRemove);
        Assert.Equal(0, lever.StormTicks);
        Assert.True(pool.HasFree);
        Assert.Equal(0, lever.CameraEventSlotAddress);
        Assert.Equal(23, pool.VacantRecord(1)[7]);
        Assert.Equal(queue, pool.VacantRecord(1)[0x12]);
    }
}
