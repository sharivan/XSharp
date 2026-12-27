using System.Buffers.Binary;
using XSharp.Bosses.X1;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (BeeBlader Ship, BeeBladerDeck Deck, ContentObjectSlotPool Pool) ReserveIntroDeck(int offset)
    {
        var ship = PrepareBeeOwner();
        // Use an authored anchor, then move the ship before it detaches
        // the deck. Neither the current ship position nor an absolute
        // level coordinate identifies the placement.
        ship.ApplyLevelProperty(nameof(Entity.Origin), new Vector(500, 200));
        ship.DeckCenterX = 368;
        ship.DeckSurfaceY = 200 + offset;
        ship.Origin = (410, 300);
        PrepareFacingSprite<BeeBladerDeck>(BeeBladerDeck.Data.Key, "Original", 1);
        Get<Dictionary<string, int>>("precachedPalettesByName")[BeeBladerDeck.Data.Key] = 0;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16).Pool;
        Assert.True(pool.TryAllocate(5000, out _));
        pool.WriteRetainedWord(5000, 0x0A, 0x7301);
        pool.WriteRetainedWord(5000, 0x0C, 0xFA51);
        pool.WriteRetainedByte(5000, 0x10, 0x6D);
        pool.WriteRetainedWord(5000, 0x14, 0xA830);
        pool.WriteRetainedByte(5000, 0x19, 0x5A);
        pool.WriteRetainedByte(5000, 0x1F, 0x68);
        pool.WriteRetainedWord(5000, 0x26, 0x02FF);
        pool.Release(5000, (111.25, 222.75));
        var deck = engine.Entities.Create<BeeBladerDeck>().Target;
        deck.Launch(ship, (ship.DeckCenterX, ship.DeckSurfaceY + 24));
        return (ship, deck, pool);
    }

    [Theory]
    [InlineData(48, 0)]
    [InlineData(80, 2)]
    [InlineData(64, 0x73)]
    public void IntroBeeDeckReservationLeavesTheOldPoseUntilDispatch(int offset, int parameter)
    {
        var (_, deck, pool) = ReserveIntroDeck(offset);
        Assert.Equal(8, pool.ReadRetainedByte(deck.Index, 10));
        Assert.Equal(parameter, pool.ReadRetainedByte(deck.Index, 11));
        deck.Kill();
        var record = pool.VacantRecord(0);
        Assert.Equal(0, record[0]);
        Assert.Equal(parameter, record[11]);
        Assert.Equal(0xA830, BinaryPrimitives.ReadUInt16LittleEndian(record[0x14..]));
        Assert.Equal(0x02FF, BinaryPrimitives.ReadUInt16LittleEndian(record[0x26..]));
    }

    [Fact]
    public void IntroBeeDeckRetainsItsStaticScriptAndLastDisplacementWhenReleased()
    {
        var (_, deck, pool) = ReserveIntroDeck(80);
        engine.spawnedEntities.Remove(deck);
        FinishSpawn(deck);
        Assert.Equal(111, pool.ReadRetainedWord(deck.Index, 0x22));
        Assert.Equal(222, pool.ReadRetainedWord(deck.Index, 0x24));
        Assert.Equal(0x18, pool.ReadRetainedByte(deck.Index, 0x28));
        Assert.Equal(0x68, pool.ReadRetainedByte(deck.Index, 0x1F));
        for (int i = 0; i < 28; i++)
        {
            deck.PreThink();
            deck.DoFrame();
            deck.PostThink();
        }
        var previous = deck.LastOrigin;
        Assert.Equal(5, (deck.Origin.Y - previous.Y).Floor());
        deck.Kill();
        Assert.True(pool.TryAllocate(5001, out var next));
        Assert.Equal(0x1628, next.Address);
        Assert.Equal(deck.Origin, next.ApplyFractions(deck.Origin));
        Assert.Equal(0x0208, pool.ReadRetainedWord(5001, 10));
        Assert.Equal(0xFA51, pool.ReadRetainedWord(5001, 12));
        Assert.Equal(0x6D, pool.ReadRetainedByte(5001, 0x10));
        Assert.Equal(0x2C, pool.ReadRetainedByte(5001, 0x11));
        Assert.Equal(4, pool.ReadRetainedByte(5001, 0x12));
        Assert.Equal(8, pool.ReadRetainedByte(5001, 0x13));
        Assert.Equal(0xB72D, pool.ReadRetainedWord(5001, 0x14));
        Assert.Equal(0x8027, pool.ReadRetainedWord(5001, 0x16));
        Assert.Equal(0x5A00, pool.ReadRetainedWord(5001, 0x18));
        Assert.Equal(0xFB00, pool.ReadRetainedWord(5001, 0x1C));
        Assert.Equal(0, pool.ReadRetainedWord(5001, 0x1E));
        Assert.Equal(0xDA27, pool.ReadRetainedWord(5001, 0x20));
        Assert.Equal(previous.X.Floor(), pool.ReadRetainedWord(5001, 0x22));
        Assert.Equal(previous.Y.Floor(), pool.ReadRetainedWord(5001, 0x24));
        Assert.Equal(0x017F, pool.ReadRetainedWord(5001, 0x26));
        Assert.Equal(0x17, pool.ReadRetainedByte(5001, 0x28));
    }
}
