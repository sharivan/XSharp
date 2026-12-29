using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(1, 38)]
    [InlineData(2, 40)]
    [InlineData(3, 42)]
    [InlineData(4, 42)]
    [InlineData(8, 42)]
    public void X1DashLemonReadsThePreviousPoseBeforeMoving(int elapsed, byte expected)
    {
        PrepareX2Boots("x1-strict");
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
        byte? muzzle = null;
        var requests = ObserveX1LemonRequests(p => muzzle = p.X1ArmGunPose);
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict, Keys.RIGHT);
        player.Direction = Direction.RIGHT;
        player.Walk(Direction.RIGHT);
        for (int n = 0; n < elapsed; n++)
        {
            player.Tick(Keys.RIGHT | Keys.DASH, true);
            Assert.True(player.Dashing);
        }
        player.Tick(Keys.RIGHT | Keys.DASH | Keys.SHOT, true);
        Assert.True(Assert.Single(requests));
        Assert.Equal(expected, muzzle);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(true, 31)]
    public void X1WallDustReservesBeforeJitterAndKeepsTheStationarySmokeClock(bool right, int free)
    {
        PrepareEventSpawning();
        _ = PrepareIglooGenerator();
        engine.UseOriginalObjectSlots = true;
        var player = engine.Player;
        player.Direction = Direction.RIGHT;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(X1WallSlideDust).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(X1WallSlideDust)) { Called = true };
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int n = 0; n < 31 - free; n++) Assert.True(pool.TryAllocate(1000 + n, out _));
        if (free > 0)
        {
            Assert.True(pool.TryAllocate(1200, out _));
            pool.Release(1200, new Vector(32.25, 17.5));
        }
        engine.RNG.UpdateSeed(0x34B0);
        X1WallSlideDust.Emit(player, (100.75, 130.125), right ? Direction.RIGHT : Direction.LEFT);
        var pieces = engine.Entities.OfType<X1WallSlideDust>();
        if (free == 0)
        {
            Assert.Empty(pieces);
            Assert.Equal(0x34B0, engine.RNG.Value);
            return;
        }
        var dust = Assert.Single(pieces);
        Assert.True(dust.Spawning);
        Assert.Equal(31 - free, dust.NativeSlot);
        Assert.Equal(free - 1, pool.FreeCount);
        Assert.Equal(0x9E4E, engine.RNG.Value);
        Assert.Equal(Direction.LEFT, dust.Direction);
        engine.spawnedEntities.Remove(dust);
        FinishSpawn(dust);
        var start = new Vector(right ? 114.25 : 90.25, 142.5);
        for (int age = 0; age <= 24; age++)
        {
            if (age != 0) TickTombotActor(dust);
            Assert.Equal(start, dust.Origin);
            Assert.Equal(age != 0, dust.Visible);
            int step = new[] { 6, 11, 16, 19, 22, 24 }.Count(n => age >= n);
            Assert.Equal(step < 5 ? 3 + step : 31, dust.Image);
            Assert.Equal(0xAE40 + 3 * step, dust.Cursor);
            Assert.Equal(new[] { 6, 11, 16, 19, 22, 24, 26 }[step] - age, dust.Remaining);
            Assert.Equal(age == 24 ? 128 : 0, dust.Flags);
        }
        TickTombotActor(dust);
        Assert.True(dust.MarkedToRemove);
        Assert.Equal(free, pool.FreeCount);
    }
}
