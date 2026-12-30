using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X2ActorDispatcher PrepareSeedSlots(int occupied)
    {
        PrepareX2CameraPool(true);
        PrepareFamily(typeof(SkyFarmer), []);
        Floor();
        Target().Origin = (160, 100);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        FinishSpawn(dispatcher);
        for (int index = 0; index < occupied; ++index)
            Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 80 + index }, out _));
        return dispatcher;
    }

    private static Vector SeedFootprint(int x, int y) =>
        (FixedSingle.FromPixelsAndSubPixels(x, 36), FixedSingle.FromPixelsAndSubPixels(y, 130));

    private static void RecycleSeedSlot(X2ActorDispatcher dispatcher)
    {
        var occupant = new Scriver { Index = 99, Origin = SeedFootprint(107, 129) };
        Assert.True(dispatcher.AllocateLinkedEnemy(occupant, out _));
        dispatcher.ReleaseEnemySlot(occupant);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(0, false)]
    [InlineData(13, true)]
    [InlineData(13, false)]
    [InlineData(14, true)]
    [InlineData(14, false)]
    public void WeatherChildrenCarrierReservesBeforeFirstAnchorAndReturnsTheSlotOnDeath(int occupied, bool rain)
    {
        var dispatcher = PrepareSeedSlots(occupied);
        var farmer = engine.Entities.Create<SkyFarmer>(new { Origin = new Vector(100, 100) }).Target;
        Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, farmer));
        if (occupied < 14)
            RecycleSeedSlot(dispatcher);
        farmer.Rainy = rain;
        farmer.Spawn();
        FinishSpawn(farmer);
        if (occupied == 14)
        {
            Assert.Empty(engine.Entities.OfType<WeatherSeed>());
            Assert.False(dispatcher.HasFreeEnemySlot);
            return;
        }
        var seed = Assert.Single(engine.Entities.OfType<WeatherSeed>());
        Assert.Equal(101 + occupied, dispatcher.LinkedEnemyPriority(seed));
        Assert.True(seed.Carried);
        Assert.Equal(rain, seed.Rainy);
        Assert.Equal(SeedFootprint(107, 129), seed.Origin);
        FinishSpawn(seed);
        Assert.Equal(SeedFootprint(107, 129), seed.Origin);

        farmer.CheckTouchingEntities = false;
        farmer.KillOnOffscreen = false;
        farmer.PreThink();
        farmer.DoFrame();
        farmer.PostThink();
        Assert.Equal(SeedFootprint(100, 116), seed.Origin);
        seed.Kill();
        FinishRemoval(seed);
        Assert.Equal(0, dispatcher.LinkedEnemyPriority(seed));
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 99 }, out var slot));
        Assert.Equal(0xD58 + 64 * occupied, slot.Address);
        Assert.Equal(seed.Origin, slot.ApplyFractions((100, 116)));
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(0, 0, false)]
    [InlineData(13, 3, true)]
    [InlineData(13, 3, false)]
    [InlineData(13, 4, true)]
    [InlineData(13, 4, false)]
    [InlineData(13, 5, true)]
    [InlineData(13, 5, false)]
    [InlineData(14, 0, true)]
    [InlineData(14, 0, false)]
    public void WeatherChildrenImpactTestsTheExactCountBeforeReservingTheHatchling(int occupied, int count, bool rain)
    {
        var dispatcher = PrepareSeedSlots(occupied);
        var seed = (WeatherSeed)Spawn(typeof(WeatherSeed));
        seed.Rainy = rain;
        seed.Origin = (100, 180);
        Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, seed));
        if (occupied < 14)
            RecycleSeedSlot(dispatcher);
        for (int i = 0; i < count; ++i)
            engine.Entities.Create(i % 2 == 0 ? typeof(Rightod) : typeof(Sabottein), new { Origin = new Vector(100, 100) }).Target.Spawn();
        var prior = engine.Entities.OfType<ContentEnemy>().ToArray();
        int sounds = 0;
        engine.NativeSoundRequested += request =>
        {
            if (request.Command == 0x2C)
            {
                ++sounds;
                Assert.Equal(prior.Length, engine.Entities.OfType<ContentEnemy>().Count());
            }
        };
        TickWeatherSeed(seed);
        Assert.Equal(1, sounds);
        Assert.True(seed.MarkedToRemove);
        var children = engine.Entities.OfType<ContentEnemy>().Except(prior).ToList();
        if (occupied == 14 || count == 4)
        {
            Assert.Empty(children);
            return;
        }
        var child = Assert.Single(children);
        Assert.Equal(rain ? typeof(Rightod) : typeof(Sabottein), child.GetType());
        Assert.True(child.Spawning);
        Assert.Equal(101 + occupied, dispatcher.LinkedEnemyPriority(child));
        Assert.Equal(SeedFootprint(100, 182), child.Origin);
        FinishSpawn(child);
        Assert.Equal(SeedFootprint(100, rain ? 179 : 173), child.Origin);
        child.Kill();
        FinishRemoval(child);
        Assert.Equal(0, dispatcher.LinkedEnemyPriority(child));
    }
}
