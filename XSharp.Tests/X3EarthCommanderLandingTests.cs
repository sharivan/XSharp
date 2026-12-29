using XSharp.Enemies.X3;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void VisitEarthGroup(EarthCommander body)
    {
        foreach (var part in engine.Entities.OfType<EarthCommanderSprite>()
                     .Where(p => p is EarthCommanderArc or EarthCommanderRotor)
                     .OrderBy(p => p.CameraEventSlotAddress))
        {
            if (part.MarkedToRemove) continue;
            if (part.Spawning)
            {
                part.NotifySpawn();
                part.PostSpawn();
            }
            if (part.Alive) TickEarthCommander(part);
        }
        TickEarthCommander(body);
    }

    private EarthCommander StartCommanderFall()
    {
        Floor();
        Prepare(typeof(EarthCommander));
        PrepareVictoroidEffects();
        EnableX3ProjectileSlots();
        var player = Target();
        player.Origin = (140, 216);
        // This hover, sweep and brake reach the Frost witness position
        // translated by (544, 96), with both action speeds at rest.
        EarthCommander body = engine.Entities.Create<EarthCommander>(new
        {
            Origin = new Vector(FixedSingle.FromSubpixels(33468), FixedSingle.FromSubpixels(28846)),
            SpawnOnCameraColumn = true
        });
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        for (int visit = 0; visit < 154; visit++) VisitEarthGroup(body);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        player.Origin = (60, 216);
        Assert.Single(engine.Entities.OfType<EarthCommanderRotor>()).Break();
        TickEarthCommander(body);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(192675 - 544 * 256), FixedSingle.FromSubpixels(68725 - 96 * 256)), body.Origin);
        return body;
    }

    [Fact]
    public void EarthCommanderLandsBeforeStartingItsEightyVisitRunAndRetiresWithBothArcs()
    {
        var body = StartCommanderFall();
        VisitEarthGroup(body);
        var arcs = engine.Entities.OfType<EarthCommanderArc>().Where(p => p.Rotating).ToArray();
        Assert.Equal(2, arcs.Length);
        for (int t = 4377; t <= 4467; t++)
        {
            VisitEarthGroup(body);
            int age = t - 4375;
            int y = t < 4385 ? 68725 + 32 * age * (age + 1) : 71477;
            Assert.Equal(FixedSingle.FromSubpixels(y - 96 * 256), body.Origin.Y);
            if (t <= 4385)
            {
                Assert.Equal(FixedSingle.FromSubpixels(t < 4385 ? 64 * age : 0), body.Velocity.Y);
                Assert.Equal(FixedSingle.FromSubpixels(t < 4385 ? 0 : -32), body.Velocity.X);
                Assert.Equal(t < 4385, body.IgnoresTriadThunderField);
            }
            if (t >= 4464) Assert.Equal(FixedSingle.FromSubpixels(155587 - 544 * 256), body.Origin.X);
            Assert.Equal(t >= 4467, body.MarkedToRemove);
            Assert.All(arcs, arc => Assert.Equal(t >= 4467, arc.MarkedToRemove));
        }
    }

    [Theory]
    [InlineData(71423)]
    [InlineData(71424)]
    [InlineData(71605)]
    [InlineData(71679)]
    [InlineData(71680)]
    public void EarthCommanderNeedsItsBottomProbeToReachTheFloorCell(int integrated)
    {
        var body = StartCommanderFall();
        for (int i = 0; i < 8; i++) VisitEarthGroup(body);
        body.Origin = (body.Origin.X, FixedSingle.FromSubpixels(integrated - 96 * 256 - 576));
        VisitEarthGroup(body);
        bool landed = integrated >= 71680;
        Assert.Equal(FixedSingle.FromSubpixels(integrated - 96 * 256 - (landed ? 256 : 0)), body.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(landed ? -32 : 0), body.Velocity.X);
        Assert.Equal(FixedSingle.FromSubpixels(landed ? 0 : 576), body.Velocity.Y);
        Assert.Equal(!landed, body.IgnoresTriadThunderField);
    }
}
