using XSharp.Bosses.X1;
using XSharp.Enemies.X1;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private BeeBlader PrepareBeeOwner()
    {
        PrepareEventSpawning();
        PrepareFacingSprite<BeeBlader>(BeeBlader.Data.Key, "Original", 19);
        Get<Dictionary<string, int>>("precachedPalettesByName")[BeeBlader.Data.Key] = 0;
        engine.UseOriginalObjectSlots = true;
        var ship = engine.Entities.Create<BeeBlader>().Target;
        ship.Alive = true;
        return ship;
    }

    [Theory]
    [InlineData(2160, 333, 116, 605, 2, 2672, 392)]
    [InlineData(2672, 616, 212, 1280, 1, 3312, 424)]
    [InlineData(-20, -100, 128, -512, 0, 100, 200)]
    public void IntroBeeDeckKeepsTheFormerOccupantUntilTheStageDispatcherRuns(
        int x, int y, int fraction, int speed, int health, int centerX, int centerY)
    {
        var ship = PrepareBeeOwner();
        PrepareFacingSprite<BeeBladerDeck>(BeeBladerDeck.Data.Key, "Original", 1);
        Get<Dictionary<string, int>>("precachedPalettesByName")[BeeBladerDeck.Data.Key] = 0;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16).Pool;
        Assert.True(pool.TryAllocate(5000, out _));
        // The first deck follows a recovery item. The next follows the
        // landed deck. Also exercise a vacant record with zero health.
        var prior = new Vector(x, y + FixedSingle.FromSubpixels(fraction));
        pool.WriteRetainedWord(5000, 0x1C, unchecked((ushort)-speed));
        pool.WriteRetainedByte(5000, 0x27, (byte)health);
        pool.Release(5000, prior);

        var deck = engine.Entities.Create<BeeBladerDeck>().Target;
        deck.Launch(ship, (centerX, centerY));
        Assert.True(deck.Spawning);
        Assert.False(deck.MarkedToRemove || deck.Visible);
        Assert.Equal(prior, deck.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(speed)), deck.Velocity);
        Assert.Equal(health, deck.Health.Floor());

        engine.spawnedEntities.Remove(deck);
        FinishSpawn(deck);
        Assert.False(deck.Visible);
        Assert.Equal(new Vector(centerX, centerY + FixedSingle.FromSubpixels(fraction)), deck.Origin);
        Assert.Equal(Vector.NULL_VECTOR, deck.Velocity);
        Assert.Equal(1, deck.Health.Floor());
        Assert.Equal(1, pool.ReadRetainedByte(deck.Index, 0x27));
        deck.Kill();
        Assert.True(pool.TryAllocate(5001, out var next));
        Assert.Equal(0x1628, next.Address);
        Assert.Equal(1, pool.ReadRetainedByte(5001, 0x27));
    }

    [Theory]
    [InlineData(false, 7)]
    [InlineData(true, 4)]
    public void IntroCrusherHeadLeavesHealthOnlyAfterItsFirstDispatch(bool initialize, int expected)
    {
        engine.UseOriginalObjectSlots = true;
        PrepareCrusher();
        var head = Assert.Single(engine.Entities.OfType<CrusherHead>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        pool.WriteRetainedByte(head.Index, 0x27, 7);
        if (initialize)
            StepCrusher(1);
        Assert.Equal(initialize, head.Motion.HeadInitialized);
        head.Kill();
        Assert.Equal(expected, pool.VacantRecord(0)[0x27]);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(0)]
    [InlineData(1)]
    public void IntroBeeRoundWritesOnlyTheIntegerMuzzleAtReservation(int previousHealth)
    {
        var ship = PrepareBeeOwner();
        var type = typeof(BeeBladerShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        Assert.True(pool.TryAllocate(5000, out _));
        pool.WriteRetainedByte(5000, 0x27, (byte)previousHealth);
        pool.Release(5000, (123.25, 456.75));

        BeeBladerShot.Fire(ship, (200, 111), false);
        var shot = Assert.Single(engine.Entities.OfType<BeeBladerShot>());
        Assert.True(shot.Spawning);
        Assert.False(shot.MarkedToRemove || shot.Visible);
        Assert.Equal(new Vector(200.25, 111.75), shot.Origin);
        Assert.Equal(previousHealth, shot.Health.Floor());
        Assert.Equal((byte?)0, shot.RoundPhase);

        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        Assert.True(shot.Visible);
        Assert.Equal((byte?)2, shot.RoundPhase);
        Assert.Equal(1, shot.Health.Floor());
        Assert.Equal(1, pool.ReadRetainedByte(shot.Index, 0x27));
    }
}
