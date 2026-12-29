using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (EarthCommander Body, EarthCommanderArc[] Pair, ContentObjectSlotPool Pool) StartEarthPair(int playerSide, bool rotating)
    {
        Prepare(typeof(EarthCommander));
        PrepareVictoroidEffects();
        engine.Camera.SetOrigin((128, 112), false);
        var pool = EnableX3ProjectileSlots();
        Target().Origin = (100 + playerSide * 60, 100);
        EarthCommander body = engine.Entities.Create<EarthCommander>(new { Origin = new Vector(100, 100) });
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        CompleteSpawns();
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        TickEarthCommander(rotor, 2);
        if (rotating)
        {
            rotor.Break();
            TickEarthCommander(body);
        }
        else
            TickEarthCommander(body, 9);
        CompleteSpawns();
        var pair = engine.Entities.OfType<EarthCommanderArc>().OrderBy(a => a.CameraEventSlotAddress).ToArray();
        Assert.Equal(2, pair.Length);
        Assert.All(pair, arc =>
        {
            Assert.Equal(rotating, arc.Rotating);
            TickEarthCommander(arc);
        });
        return (body, pair, pool);
    }

    private static int EarthArcTimer(EarthCommanderArc arc) =>
        (int)typeof(EarthCommanderArc).GetField("remaining", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(arc)!;

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1, 0)]
    public void EarthCommanderArcAddsTheFacingComparisonToHorizontalMotion(int playerSide, int firstCarry)
    {
        var (body, pair, _) = StartEarthPair(playerSide, true);
        Assert.Equal(firstCarry == 1 ? Direction.RIGHT : Direction.LEFT, body.Direction);
        for (int visit = 0; visit < 4; visit++)
        {
            if (visit == 2) body.Direction = body.Direction.Oposite();
            int carry = visit switch { 0 => firstCarry, 2 => 1 - firstCarry, _ => 1 };
            foreach (var arc in pair)
            {
                TickEarthCommander(arc);
                Assert.Equal(body.Origin + body.Velocity + (FixedSingle.FromSubpixels(carry), 0), arc.Origin);
                Assert.Equal(arc.Mirrored, arc.Direction == body.Direction);
                Assert.Equal(4 - visit, EarthArcTimer(arc));
            }
        }
    }

    private sealed class EarthBodyStrike : Sprite
    {
        protected override Box GetHitbox() => new(-1, -1, 2, 2);
    }

    [Theory]
    [InlineData(-1, 257, 1)]
    [InlineData(1, 257, 0)]
    [InlineData(-1, -257, 1)]
    [InlineData(1, -257, 0)]
    public void EarthCommanderRetiringArcsLeaveTheirLastProjectionInBothSlots(int playerSide, int speed, int carry)
    {
        var (body, pair, pool) = StartEarthPair(playerSide, true);
        body.Origin = new Vector(100 + FixedSingle.FromSubpixels(231), 100 + FixedSingle.FromSubpixels(7));
        body.Velocity = (FixedSingle.FromSubpixels(speed), FixedSingle.FromSubpixels(-speed));
        var strike = new EarthBodyStrike { Origin = body.Origin, Alive = true };
        strike.Hurt(body, 5);
        Assert.Equal(0, body.Health.Floor());
        Assert.False(body.MarkedToRemove);
        foreach (var arc in pair)
        {
            int slot = (arc.CameraEventSlotAddress - 0x1318) / 64;
            TickEarthCommander(arc);
            Assert.False(arc.Visible);
            Assert.False(arc.MarkedToRemove);
            Assert.Equal(4, EarthArcTimer(arc));
            Assert.Equal(body.Origin + body.Velocity + (FixedSingle.FromSubpixels(carry), 0), arc.Origin);
            TickEarthCommander(arc);
            Assert.True(arc.MarkedToRemove);
            Assert.Equal(unchecked((byte)(231 + speed + carry)), pool.VacantRecord(slot)[4]);
            Assert.Equal(unchecked((byte)(7 - speed)), pool.VacantRecord(slot)[7]);
        }
    }

    [Fact]
    public void EarthCommanderRegularArcsDecrementBeforeRetiringOnRotorLoss()
    {
        var (body, pair, _) = StartEarthPair(-1, false);
        Assert.Single(engine.Entities.OfType<EarthCommanderRotor>()).Break();
        TickEarthCommander(body);
        foreach (var arc in pair)
        {
            TickEarthCommander(arc);
            Assert.Equal(6, EarthArcTimer(arc));
            Assert.Equal(body.Origin + body.Velocity, arc.Origin);
            Assert.False(arc.MarkedToRemove);
            TickEarthCommander(arc);
            Assert.True(arc.MarkedToRemove);
        }
    }
}
