using XSharp.Enemies.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private HangingRock PrepareHangingRock()
    {
        const string sheet = nameof(GansekiCarrierRock);
        PrepareFacingSprite<GansekiCarrierRock>(sheet, "Rock", 1);
        Get<Dictionary<string, int>>("precachedPalettesByName")[sheet] = 0;
        foreach (var t in new[] { typeof(HangingRock), typeof(FallingRock) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[t.AssemblyQualifiedName!] = new(t) { Called = true };
        Floor();
        var receiver = engine.Entities.Create<HangingRock>(new { Origin = new XSharp.Math.Fixed.Geometry.Vector(100, 96) }).Target;
        receiver.Spawn();
        receiver.NotifySpawn();
        receiver.PostSpawn();
        return receiver;
    }

    [Fact]
    public void HangingRockAcceptsOnlyTheX3FieldAndDoesNotRearm()
    {
        var receiver = PrepareHangingRock();
        for (byte i = 0; i < 38; i++)
        {
            if (i == 0x12) continue;
            var hit = new GansekiMineAttack(OriginalGame.X3, i) { Alive = true };
            hit.Hurt(receiver, 9);
            Assert.Equal(i is not (8 or 12 or 17 or 21 or 30), hit.Reflected);
            Assert.Equal((FixedSingle) 5, receiver.Health);
        }
        new GansekiMineAttack(OriginalGame.X2, 0x12) { Alive = true }.Hurt(receiver, 9);
        Assert.Equal((FixedSingle) 5, receiver.Health);
        for (int i = 0; i < 2; i++)
            new GansekiMineAttack(OriginalGame.X3, 0x12) { Alive = true }.Hurt(receiver, 9);
        Assert.Equal((FixedSingle) 4, receiver.Health);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void HangingRockAttemptsExactlyOneAllocationOnTheSeventhUpdate(int free)
    {
        var receiver = PrepareHangingRock();
        PrepareEnemyExplosion();
        var pool = EnableX3ProjectileSlots(free);
        ReserveCarrierRecords(0, effects: true);
        new GansekiMineAttack(OriginalGame.X3, 0x12) { Alive = true }.Hurt(receiver, 1);
        StepGansekiCarrier(receiver, 6);
        Assert.Empty(engine.Entities.OfType<FallingRock>());
        StepGansekiCarrier(receiver);
        Assert.Equal(0, pool.FreeCount);
        Assert.Equal(free, engine.Entities.OfType<FallingRock>().Count());
        pool.Release(2000, (0, 0));
        StepGansekiCarrier(receiver, 57);
        Assert.False(receiver.MarkedToRemove);
        StepGansekiCarrier(receiver);
        Assert.True(receiver.MarkedToRemove);
        Assert.False(receiver.Respawnable);
        Assert.Equal(free, engine.Entities.OfType<FallingRock>().Count());
    }
}
