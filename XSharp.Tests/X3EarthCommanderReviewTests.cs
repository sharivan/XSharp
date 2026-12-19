using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void TickEarthCommander(Sprite actor, int count = 1)
    {
        for (int tick = 0; tick < count; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Fact]
    public void EarthCommanderLiftsItsRotorAndProjectsOneMirroredPairEveryTwentyFourTicks()
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        var actor = (EarthCommander) Spawn(typeof(EarthCommander));
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        rotor.NotifySpawn();
        rotor.PostSpawn();
        Assert.Equal(12, (int) rotor.Health);
        Assert.Equal(0, (int) rotor.ContactDamage);
        Assert.Equal(4, rotor.CurrentAnimation.CurrentFrame);
        Assert.False(actor.UsesGenericController);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;

        TickEarthCommander(actor, 5);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        TickEarthCommander(actor);
        Assert.Equal(1, actor.CurrentAnimation.CurrentFrame);
        TickEarthCommander(actor, 2);
        TickEarthCommander(rotor, 2);
        Assert.Equal(5, rotor.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100, 93.5), actor.Origin);
        Assert.Equal(actor.Origin, rotor.Origin);
        Assert.Equal(new Vector(0, -0.8125), actor.Velocity);
        Assert.Empty(engine.Entities.OfType<EarthCommanderArc>());
        Assert.Empty(sounds);

        TickEarthCommander(actor);
        Assert.Equal(0x13, Assert.Single(sounds).Command);
        var arcs = engine.Entities.OfType<EarthCommanderArc>().ToArray();
        Assert.Equal(2, arcs.Length);
        foreach (var arc in arcs)
        {
            arc.NotifySpawn();
            arc.PostSpawn();
            Assert.Same(actor, arc.Owner.Target);
            Assert.Equal(13, arc.CurrentAnimation.CurrentFrame);
            Assert.Equal(3, (int) arc.ContactDamage);
        }
        Assert.NotEqual(arcs[0].Direction, arcs[1].Direction);
        for (int age = 1; age <= 7; age++)
        {
            TickEarthCommander(actor);
            foreach (var arc in arcs)
            {
                TickEarthCommander(arc);
                Assert.Equal(age == 7, arc.MarkedToRemove);
                if (age == 7) continue;
                Assert.Equal(actor.Origin + actor.Velocity, arc.Origin);
                Assert.Equal(13 + age / 2, arc.CurrentAnimation.CurrentFrame);
            }
        }
        TickEarthCommander(actor, 16);
        Assert.Single(sounds);
        TickEarthCommander(actor);
        Assert.Equal(2, sounds.Count);
    }

    [Theory]
    [InlineData(-65, 0)]
    [InlineData(-64, -2)]
    [InlineData(63, 2)]
    [InlineData(64, 0)]
    public void EarthCommanderMatchesAsymmetricTurnAndSweepGates(int distance, int speed)
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        Target().Origin = (100 + distance, 100);
        var actor = (EarthCommander) Spawn(typeof(EarthCommander));
        // $07:9C9D subtracts the integer Y after movement. Starting at 100
        // with a step of 208/256, tick 58 already reaches integer Y = 52.
        TickEarthCommander(actor, 57);
        Assert.Equal(new Vector(100, 53.6875), actor.Origin);
        Assert.Equal(new Vector(0, -0.8125), actor.Velocity);
        TickEarthCommander(actor);
        Assert.Equal(new Vector(100, 52.875), actor.Origin);
        Assert.Equal(new Vector(0, 0.8125), actor.Velocity);
        // The opposite edge includes -48. Reverse at integer Y = 149.
        TickEarthCommander(actor, 118);
        Assert.Equal(new Vector(100, 148.75), actor.Origin);
        Assert.Equal(new Vector(0, 0.8125), actor.Velocity);
        TickEarthCommander(actor);
        Assert.Equal(new Vector(100, 149.5625), actor.Origin);
        Assert.Equal(new Vector(0, -0.8125), actor.Velocity);
        TickEarthCommander(actor);
        Assert.Equal(new Vector(100, 148.75), actor.Origin);
        Assert.Equal(new Vector(speed, speed == 0 ? -0.8125 : 0), actor.Velocity);
        TickEarthCommander(actor, 7);
        Assert.Equal((FixedSingle) (100 + 7 * speed), actor.Origin.X);
        if (speed != 0)
        {
            Assert.Equal(FixedSingle.FromSubpixels(System.Math.Sign(speed) * 501), actor.Velocity.X);
            Assert.Equal(FixedSingle.FromSubpixels(99), actor.Velocity.Y);
        }
    }

    [Fact]
    public void EarthCommanderRotorLossEnablesTheFallingSparkPairAndCancelsFlightArcs()
    {
        Prepare(typeof(EarthCommander));
        Floor();
        PrepareEnemyExplosion();
        Target();
        var actor = (EarthCommander) Spawn(typeof(EarthCommander));
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        rotor.NotifySpawn();
        rotor.PostSpawn();
        TickEarthCommander(actor, 9);
        var first = engine.Entities.OfType<EarthCommanderArc>().ToArray();
        Assert.Equal(2, first.Length);
        foreach (var arc in first)
        {
            arc.NotifySpawn();
            arc.PostSpawn();
        }
        actor.SmallHealthDropOdd = actor.SmallAmmoDropOdd = 0;
        actor.NothingDropOdd = 100;
        rotor.Break();
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        TickEarthCommander(actor);
        Assert.Equal(3, (int) actor.ContactDamage);
        Assert.Equal(9, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(0x13, Assert.Single(sounds).Command);
        foreach (var arc in first)
        {
            TickEarthCommander(arc);
            Assert.True(arc.MarkedToRemove);
        }
        var sparks = engine.Entities.OfType<EarthCommanderArc>().Where(arc => arc.Rotating).ToArray();
        Assert.Equal(2, sparks.Length);
        foreach (var spark in sparks)
        {
            spark.NotifySpawn();
            spark.PostSpawn();
            Assert.Equal(21, spark.CurrentAnimation.CurrentFrame);
            TickEarthCommander(spark, 5);
            Assert.Equal(28, spark.CurrentAnimation.CurrentFrame);
        }
        Assert.NotEqual(sparks[0].UpsideDown, sparks[1].UpsideDown);
        TickEarthCommander(actor);
        Assert.Equal(new Vector(0, -0.5625), actor.Velocity);
        for (int tick = 0; tick < 50 && actor.Velocity.X == 0; tick++)
            TickEarthCommander(actor);
        Assert.Equal((FixedSingle) 0.125, actor.Velocity.X);
        TickEarthCommander(actor, 79);
        Assert.False(actor.MarkedToRemove);
        TickEarthCommander(actor);
        Assert.True(actor.MarkedToRemove);
        foreach (var spark in sparks)
        {
            TickEarthCommander(spark);
            Assert.True(spark.MarkedToRemove);
        }
    }
}
