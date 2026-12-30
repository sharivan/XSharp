using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using CragMan = XSharp.Enemies.X1.CragMan;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void TickCragManActor(ContentEnemy actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    [Theory]
    [InlineData(0, 20, 192, 21)]
    [InlineData(192, 180, 0, 179)]
    public void CragManReviewTriggerComparesEachIntegerCoordinateBeforeTakingDistance(
        int bodyFraction, int outsideX, int outsideFraction, int insideX)
    {
        Prepare(typeof(CragMan));
        Floor();
        var player = Target();
        var crag = (CragMan) Spawn(typeof(CragMan));
        crag.KillOnOffscreen = false;
        crag.Origin += new Vector(FixedSingle.FromSubpixels(bodyFraction), 0);
        var start = crag.Origin;

        // The fractional gap is 79.25, but the two integer positions differ by 80.
        player.Origin = (outsideX + FixedSingle.FromSubpixels(outsideFraction), 100);
        TickCragManActor(crag);
        TickCragManActor(crag);
        Assert.Equal(start, crag.Origin);
        Assert.Equal(Vector.NULL_VECTOR, crag.Velocity);

        player.Origin = (insideX, 100);
        TickCragManActor(crag);
        Assert.Equal(start, crag.Origin);
        TickCragManActor(crag);
        Assert.Equal("Original", crag.CurrentAnimationName);
        Assert.Equal(0, crag.CurrentAnimation.CurrentFrame);
        Assert.Equal(((ushort) 0xA94E, (byte) 2), crag.ScriptClock);
        Assert.True(crag.Origin.Y > start.Y);
        Assert.True(crag.Velocity.Y > 0);
    }

    [Fact]
    public void CragManReviewTracksThePlayerDuringBothRockPhasesAndLaunchesAtIntegerCoordinates()
    {
        Prepare(typeof(CragMan));
        Floor();
        var player = Target();
        var rockType = typeof(CragMan).Assembly.GetType("XSharp.Enemies.X1.CragManRock")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[rockType.AssemblyQualifiedName!] =
            new PrecacheAction(rockType) { Called = true };
        var crag = (CragMan) Spawn(typeof(CragMan));
        crag.KillOnOffscreen = false;
        for (int i = 0; i < 80 && !crag.Landed; i++)
            TickCragManActor(crag);
        Assert.True(crag.Landed);
        while (crag.ControllerAge < 123)
            TickCragManActor(crag);
        Assert.Equal(30, crag.ReloadRemaining);
        engine.RNG.UpdateSeed(0x0109);
        for (int i = 0; i < 30; i++)
            TickCragManActor(crag);
        var incoming = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != crag);
        incoming.NotifySpawn();
        incoming.PostSpawn();
        incoming.KillOnOffscreen = false;
        Assert.Equal(Direction.RIGHT, crag.Direction);

        player.Origin = crag.Origin + (-40, 0);
        TickCragManActor(crag);
        Assert.Equal(Direction.LEFT, crag.Direction);
        crag.Origin += new Vector(FixedSingle.FromSubpixels(192), 0);
        player.Origin = (crag.Origin.X.Floor(), crag.Origin.Y);
        TickCragManActor(crag);
        Assert.Equal(Direction.RIGHT, crag.Direction);

        for (int i = 0; i < 80 && !incoming.MarkedToRemove; i++)
        {
            TickCragManActor(crag);
            TickCragManActor(incoming);
        }
        Assert.True(incoming.MarkedToRemove);
        player.Origin = crag.Origin + (-40, 0);
        TickCragManActor(crag);
        Assert.Equal(Direction.LEFT, crag.Direction);
        for (int i = 1; i < 61; i++)
            TickCragManActor(crag);
        Assert.DoesNotContain(engine.Entities.OfType<ContentEnemy>(), e => e.Subtype == 0x17);
        TickCragManActor(crag);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e.Subtype == 0x17);
        Assert.Equal(new Vector(crag.Origin.X.Floor() - 22, crag.Origin.Y.Floor() - 8), shot.Origin);

        player.Origin = crag.Origin + (40, 0);
        TickCragManActor(crag);
        Assert.Equal(Direction.RIGHT, crag.Direction);
        Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e.Subtype == 0x17);
    }

    [Fact]
    public void CragManReviewLosingSupportAfterTheReboundArmsGravityWithoutRepeatingTheLanding()
    {
        Prepare(typeof(CragMan));
        Floor();
        Target();
        var crag = (CragMan) Spawn(typeof(CragMan));
        crag.KillOnOffscreen = false;
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        for (int i = 0; i < 80 && !crag.Landed; i++)
            TickCragManActor(crag);
        Assert.True(crag.Landed);
        Assert.Single(sounds);
        var ground = crag.Origin;

        // Place the settled body above the same floor to exercise the unsupported probe.
        var ledge = ground + (0, -8);
        crag.Origin = ledge;
        TickCragManActor(crag);
        Assert.Equal(ledge, crag.Origin);
        Assert.Equal(Vector.NULL_VECTOR, crag.Velocity);
        TickCragManActor(crag);
        Assert.Equal(FixedSingle.FromSubpixels(0x40), crag.Velocity.Y);
        Assert.Equal(ledge.Y + crag.Velocity.Y, crag.Origin.Y);
        for (int i = 0; i < 15 && !crag.Landed; i++)
            TickCragManActor(crag);
        Assert.True(crag.Landed);
        Assert.Equal(ground, crag.Origin);
        Assert.Equal(Vector.NULL_VECTOR, crag.Velocity);
        Assert.Equal(FixedSingle.ZERO, crag.GetGravity());
        Assert.Equal("Original", crag.CurrentAnimationName);
        Assert.Single(sounds);
    }
}
