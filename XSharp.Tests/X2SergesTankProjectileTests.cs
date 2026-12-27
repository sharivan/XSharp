using XSharp.Bosses.X2;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SergesTankShot LaunchTankProbe(SergesTank tank, int variant)
    {
        Assert.True(SergesTankShot.Launch(tank, variant, (2872, 296)));
        engine.CompleteGameplaySpawns();
        return Assert.Single(engine.Entities.OfType<SergesTankShot>().Where(s => !s.MarkedToRemove && s.Variant == variant));
    }

    [Theory]
    [InlineData(0, 2871, 0, 296, 64)]
    [InlineData(2, 2864, 64, 293, 152)]
    [InlineData(6, 2850, 0, 296, 0)]
    public void SergesTankGunShotsPreserveTheDistinctAccelerationAndReleaseGates(
        int variant, int x, int fx, int y, int fy)
    {
        var tank = EnterSergesRoom(true);
        engine.Camera.LeftTop = (2688, 256);
        TickTank(tank);
        var shot = LaunchTankProbe(tank, variant);
        TickTank(tank);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(x * 256 + fx),
            FixedSingle.FromSubpixels(y * 256 + fy)), shot.Origin);
        switch (variant)
        {
            case 0:
                TickTank(tank, 33);
                Assert.Equal(new Vector(2838, 444.75), shot.Origin);
                Assert.Equal(new Vector(-1, -8), shot.Velocity);
                TickTank(tank);
                Assert.Equal(new Vector(2837, 437), shot.Origin);
                break;
            case 2:
                TickTank(tank, 31);
                Assert.Equal(new Vector(2748, 296.5), shot.Origin);
                Assert.Equal(0, shot.Velocity.X.Floor());
                TickTank(tank, 30);
                Assert.False(shot.MarkedToRemove);
                TickTank(tank);
                Assert.True(shot.MarkedToRemove);
                Assert.Equal(new Vector(2872, FixedSingle.FromSubpixels(294 * 256 + 144)), shot.Origin);
                break;
            case 6:
                TickTank(tank, 37);
                Assert.False(shot.MarkedToRemove);
                TickTank(tank);
                Assert.True(shot.MarkedToRemove);
                Assert.Equal(new Vector(2622, 296), shot.Origin);
                break;
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(7)]
    public void SergesTankSplitterHoldsItsSlotForAllFourAttemptsAndAdvancesParityOnFailure(int occupied)
    {
        var tank = EnterSergesRoom(true);
        engine.Camera.LeftTop = (2688, 256);
        TickTank(tank);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1318, 64, 8).Pool;
        for (int i = 0; i < occupied; i++) Assert.True(pool.TryAllocate(6000 + i, out _));
        for (int pass = 0; pass < 2; pass++)
        {
            var parent = LaunchTankProbe(tank, 8);
            TickTank(tank);
            Assert.Equal(new Vector(2854, 296), parent.Origin);
            for (int i = 0; i < 76 && !parent.MarkedToRemove; i++) TickTank(tank);
            Assert.True(parent.MarkedToRemove);
            int travel = (2856 - parent.PixelOrigin.X.Floor()) / 2;
            Assert.InRange(travel, 16, 47);
            Assert.Equal(travel + 28, parent.Age);
            var kids = engine.Entities.OfType<SergesTankShot>().Where(s => !s.MarkedToRemove).OrderBy(s => s.NativeSlot).ToArray();
            int count = pass == 0 ? System.Math.Min(4, 7 - occupied) : 4;
            Assert.Equal(count, kids.Length);
            Assert.Equal(Enumerable.Range(0, count).Select(i => (2 * i + 1 - pass) * 64), kids.Select(s => s.Heading));
            Assert.All(kids, s =>
            {
                Assert.Equal((10, parent.PixelOrigin), (s.Variant, s.PixelOrigin));
                Assert.NotEqual(parent.NativeSlot, s.NativeSlot);
            });
            TickTank(tank);
            Assert.All(kids, s =>
            {
                Assert.Equal(1, s.Age);
                Assert.NotEqual(parent.PixelOrigin, s.PixelOrigin);
                s.Kill();
            });
            if (pass == 0)
                for (int i = 0; i < occupied; i++) pool.ReleaseController(6000 + i);
            Assert.Equal(8, pool.FreeCount);
        }
    }

    [Fact]
    public void SergesTankSharesBothOccupiedBanksWithTheOptionalEnemyDispatcher()
    {
        var tank = EnterSergesRoom(true);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        engine.CompleteGameplaySpawns();
        var memory = new byte[0x2000];
        for (int i = 0; i < 6; i++) memory[0xD18 + i * 64] = 1;
        for (int i = 0; i < 7; i++) memory[0x1318 + i * 64] = 1;
        memory[0x0E98 + 4] = 200;
        memory[0x0E98 + 7] = 180;
        memory[0x1058 + 4] = 140;
        memory[0x1058 + 7] = 130;
        memory[0x14D8 + 4] = 128;
        memory[0x14D8 + 7] = 192;
        dispatcher.ImportInitialEnemyPool(memory);
        TickTank(tank);
        Assert.True(tank.Assembled);
        Assert.Equal(0x1058, tank.NativeSlot);
        Assert.False(dispatcher.HasFreeEnemySlot);
        engine.Camera.LeftTop = (2688, 256);
        TickTank(tank, 2);
        Assert.Equal(3040 * 256 + 72, tank.Control.HullX256);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(3032 * 256 + 140),
            FixedSingle.FromSubpixels(343 * 256 + 130)), tank.Origin);
        Assert.Equal(343 * 256 + 130, tank.Control.PilotY256);
        var hull = engine.Entities.OfType<SergesTankPart>().Single(p => p.Kind == SergesTankPartKind.Hull);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(3040 * 256 + 72),
            FixedSingle.FromSubpixels(352 * 256 + 180)), hull.Origin);
        var shot = LaunchTankProbe(tank, 6);
        Assert.Equal(0x14D8, shot.NativeSlot);
        Assert.Equal(new Vector(2872.5, 296.75), shot.Origin);
        Assert.False(SergesTankShot.Launch(tank, 0, (2872, 296)));
        Assert.False(((IX2ProjectileSlotSource)dispatcher).HasFreeProjectileSlot);
        tank.Kill();
        Assert.True(dispatcher.HasFreeEnemySlot);
        Assert.True(((IX2ProjectileSlotSource)dispatcher).HasFreeProjectileSlot);
    }
}
