using XSharp.Enemies.Common;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using CragMan = XSharp.Enemies.X1.CragMan;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(8)]
    public void CragManUsesBothProjectileSearchesInOrderAndNeverRetriesALatchedThrow(int free)
    {
        Prepare(typeof(CragMan));
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        Floor();
        var player = Target();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        for (int k = 0; k < 8 - free; k++)
            Assert.True(pool.TryAllocate(1000 + k, out _));
        if (free > 0)
        {
            Assert.True(pool.TryAllocate(1200, out _));
            pool.Release(1200, new Vector(11.5, 93.25));
        }
        var rockType = typeof(CragMan).Assembly.GetType("XSharp.Enemies.X1.CragManRock")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[rockType.AssemblyQualifiedName!] =
            new PrecacheAction(rockType) { Called = true };
        var crag = (CragMan)Spawn(typeof(CragMan));
        crag.KillOnOffscreen = false;
        for (int i = 0; i < 123; i++)
            TickCragManActor(crag);
        Assert.Equal(30, crag.ReloadRemaining);
        engine.RNG.UpdateSeed(0x0109);
        for (int i = 0; i < 29; i++)
            TickCragManActor(crag);
        Assert.Equal(1, crag.ReloadRemaining);
        Assert.Equal(0x109, engine.RNG.Value);
        TickCragManActor(crag);
        Assert.Equal(0x30C, engine.RNG.Value);
        Assert.Equal(30, crag.ReloadRemaining);
        var rocks = engine.Entities.OfType<ContentEnemy>().Where(e => rockType.IsInstanceOfType(e) && !e.MarkedToRemove);
        if (free == 0)
        {
            Assert.Empty(rocks);
            Assert.Equal(0, pool.FreeCount);
            TickCragManActor(crag);
            Assert.Equal(29, crag.ReloadRemaining);
            return;
        }

        var incoming = Assert.Single(rocks);
        Assert.True(pool.TryGetOwnedSlot(incoming.Index, out var assigned));
        Assert.Equal(0x1628 - 64 * free, assigned.Address);
        Assert.Equal(new Vector(crag.Origin.X.Floor() + 0.5, engine.Camera.Top.Floor() + 8.25), incoming.Origin);
        incoming.NotifySpawn();
        incoming.PostSpawn();
        incoming.KillOnOffscreen = false;
        Assert.Equal(free - 1, pool.FreeCount);
        for (int i = 0; i < 80 && !incoming.MarkedToRemove; i++)
        {
            TickCragManActor(incoming);
            TickCragManActor(crag);
        }
        Assert.True(incoming.MarkedToRemove);
        Assert.Equal(free, pool.FreeCount);
        Assert.True(pool.TryAllocate(1201, out var reused));
        Assert.Equal(assigned.Address, reused.Address);
        if (free > 1)
            pool.Release(1201, new Vector(8.25, 40.75));

        player.Origin = crag.Origin + (-40, 0);
        for (int i = 0; i < 60; i++)
            TickCragManActor(crag);
        Assert.Empty(rocks);
        TickCragManActor(crag);
        if (free == 1)
        {
            Assert.Empty(rocks);
            pool.Release(1201, Vector.NULL_VECTOR);
            for (int i = 0; i < 25; i++)
            {
                TickCragManActor(crag);
                Assert.Empty(rocks);
            }
            Assert.Equal(30, crag.ReloadRemaining);
        }
        else
        {
            var thrown = Assert.Single(rocks);
            Assert.Equal(0x17, thrown.Subtype);
            Assert.True(pool.TryGetOwnedSlot(thrown.Index, out var assignedThrow));
            Assert.Equal(assigned.Address, assignedThrow.Address);
            Assert.Equal(new Vector(crag.Origin.X.Floor() - 22 + 0.25, crag.Origin.Y.Floor() - 8 + 0.75), thrown.Origin);
            thrown.Kill();
        }
        Assert.Equal(free, pool.FreeCount);
        Assert.Equal(0x30C, engine.RNG.Value);
    }
}
