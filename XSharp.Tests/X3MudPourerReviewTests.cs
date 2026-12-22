using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private MudPourer SpawnMudPourer()
    {
        Floor();
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(MudPourerEffect).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(MudPourerEffect)) { Called = true };
        Prepare(typeof(MudPourer));
        return (MudPourer) Spawn(typeof(MudPourer));
    }

    private void AdvanceMudPourer(Sprite actor, int ticks = 1)
    {
        for (int i = 0; i < ticks; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(0, 36)]
    [InlineData(1, 36)]
    [InlineData(2, 36)]
    [InlineData(3, 28)]
    [InlineData(4, 56)]
    [InlineData(5, 48)]
    [InlineData(6, 44)]
    public void MudPourerPlacementSelectsWarningLifetime(int placement, int lifetime)
    {
        var definition = Prepare(typeof(MudPourer));
        var actor = (MudPourer) ContentEnemyRegistration.Create(engine, definition, (ushort) placement, (100, 100));
        Assert.Equal(lifetime, actor.DripLifetime);
        Assert.Equal((ushort) 0, actor.Subtype);
    }

    [Theory]
    [InlineData(-32, false)]
    [InlineData(-33, true)]
    [InlineData(287, false)]
    [InlineData(288, true)]
    public void MudPourerHorizontalDrawWindowControlsRetirement(int relativeX, bool outside)
    {
        var body = SpawnMudPourer();
        body.Origin = (engine.Camera.Left + relativeX, body.Origin.Y);
        AdvanceMudPourer(body);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(!outside, body.Visible);
        AdvanceMudPourer(body);
        Assert.Equal(outside, body.MarkedToRemove);
        Assert.Equal(outside, body.KilledOnOffscreen);
        Assert.Equal(outside ? 0 : 1, engine.Entities.OfType<MudPourerEffect>().Count());
    }

    [Fact]
    public void MudPourerUsesViewportWidthAndRespectsOffscreenOverride()
    {
        var body = SpawnMudPourer();
        engine.Camera.Width = 384;
        body.Origin = (engine.Camera.Left + 320, body.Origin.Y);
        AdvanceMudPourer(body);
        Assert.True(body.Visible);
        body.KillOnOffscreen = false;
        body.Origin = (engine.Camera.Left + 416, body.Origin.Y);
        AdvanceMudPourer(body, 2);
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);
        body.Origin = (engine.Camera.Left + 100, body.Origin.Y);
        AdvanceMudPourer(body);
        Assert.True(body.Visible);
    }

    [Fact]
    public void MudPourerWarnsSixTimesThenFallsOnTheUpdateAfterGrowth()
    {
        var body = SpawnMudPourer();
        Assert.False(body.UsesGenericController);
        Assert.Equal(16, body.Health.Floor());
        Assert.Equal(0, body.ContactDamage.Floor());
        Assert.True(body.IgnoreShots);
        Assert.Equal("Original", body.CurrentAnimationName);
        var start = body.Origin;
        for (int tick = 1; tick <= 67; tick++)
        {
            AdvanceMudPourer(body);
            Assert.Equal(start, body.Origin);
            Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
            Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
            var drips = engine.Entities.OfType<MudPourerEffect>().ToArray();
            Assert.Equal((tick + 9) / 11, drips.Length);
            if (tick % 11 == 2)
            {
                int offset = drips.Length % 2 == 1 ? -8 : 8;
                Assert.Equal(start + (offset, offset - 32), drips[^1].Origin);
            }
        }

        AdvanceMudPourer(body); // Update 68 sets selector 1.
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        AdvanceMudPourer(body, 25);
        Assert.Equal(12, body.CurrentAnimation.CurrentFrame);
        AdvanceMudPourer(body);
        Assert.Equal(12, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(start, body.Origin);
        AdvanceMudPourer(body);
        Assert.Equal(start + (0, 4), body.Origin);
        Assert.Equal(new Vector(0, 4), body.Velocity);
        Assert.Equal(12, body.CurrentAnimation.CurrentFrame);
        AdvanceMudPourer(body);
        Assert.Equal(start + (0, 8), body.Origin);
        Assert.Equal(13, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void MudPourerCarriesAnOverlappingPlayerAndRestoresTheSourceAfterSpreading()
    {
        var body = SpawnMudPourer();
        var start = body.Origin;
        AdvanceMudPourer(body, 94);
        var player = Target();
        player.Origin = start + (5, 0);
        AdvanceMudPourer(body);
        Assert.Equal(start + (0, 4), player.Origin);
        Assert.Equal(32, player.Health.Floor());
        for (int i = 0; i < 50 && body.CurrentAnimation.CurrentFrame != 14; i++)
            AdvanceMudPourer(body);
        Assert.Equal(14, body.CurrentAnimation.CurrentFrame);
        var impact = body.Origin;
        Assert.True(impact.Y > start.Y);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Assert.Equal(7, engine.Entities.OfType<MudPourerEffect>().Count());
        var puddle = engine.Entities.OfType<MudPourerEffect>().Last();
        puddle.CreateResources();
        puddle.NotifySpawn();
        puddle.PostSpawn();
        AdvanceMudPourer(puddle);
        Assert.Equal(36, puddle.CurrentAnimation.CurrentFrame);
        Assert.Equal(impact, puddle.Origin);
        player.Origin = impact + (3, 24);
        AdvanceMudPourer(body);
        Assert.Equal(impact + (3, 20), player.Origin);
        AdvanceMudPourer(body, 5);
        Assert.Equal(7, engine.Entities.OfType<MudPourerEffect>().Count());
        AdvanceMudPourer(body);
        Assert.Equal(9, engine.Entities.OfType<MudPourerEffect>().Count());
        var splashes = engine.Entities.OfType<MudPourerEffect>().TakeLast(2).ToArray();
        for (int index = 0; index < splashes.Length; index++)
        {
            var splash = splashes[index];
            splash.CreateResources();
            splash.NotifySpawn();
            splash.PostSpawn();
            Assert.Equal(37 + index, splash.CurrentAnimation.CurrentFrame);
            Assert.Equal(impact + (0, 32), splash.Origin);
            AdvanceMudPourer(splash);
            Assert.True(splash.Velocity.Y < 0);
            Assert.Equal(impact + (0, 32) + splash.Velocity, splash.Origin);
        }
        AdvanceMudPourer(body, 34);
        Assert.Equal(34, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(impact, body.Origin);
        Assert.Equal(13, engine.Entities.OfType<MudPourerEffect>().Count());
        AdvanceMudPourer(body);
        Assert.Equal(start, body.Origin);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        AdvanceMudPourer(puddle);
        Assert.True(puddle.MarkedToRemove);
        AdvanceMudPourer(body, 98); // 96 recovery, then initialize and arm.
        Assert.Equal(13, engine.Entities.OfType<MudPourerEffect>().Count());
        AdvanceMudPourer(body);
        Assert.Equal(14, engine.Entities.OfType<MudPourerEffect>().Count());
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void MudPourerUsesIntegerContactWordsAndKeepsPlayerFractions()
    {
        var body = SpawnMudPourer();
        AdvanceMudPourer(body, 94);
        var player = Target();
        player.Origin = (104.75, 104.5);
        AdvanceMudPourer(body);
        Assert.Equal(new Vector(100.75, 108.5), player.Origin);
        player.GodMode = true;
        AdvanceMudPourer(body);
        Assert.Equal(new Vector(100.75, 108.5), player.Origin);
        player.GodMode = false;
        player.NoClip = true;
        AdvanceMudPourer(body);
        Assert.Equal(new Vector(100.75, 108.5), player.Origin);
    }

    [Fact]
    public void MudPourerFloorProbeChecksFourPixelsAheadAndSwitchesBoxesBeforeCarry()
    {
        var body = SpawnMudPourer();
        AdvanceMudPourer(body, 94);
        body.Origin = (100, 146);
        AdvanceMudPourer(body);
        Assert.Equal(new Vector(100, 150), body.Origin);
        Assert.Equal(12, body.CurrentAnimation.CurrentFrame);
        var player = Target();
        player.Origin = (104.5, 177.75);
        AdvanceMudPourer(body);
        Assert.Equal(new Vector(100, 157), body.Origin);
        Assert.Equal(14, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100.5, 184.75), player.Origin);
        AdvanceMudPourer(body);
        Assert.Equal(new Vector(100.5, 177.75), player.Origin);
    }

    [Fact]
    public void MudPourerSlopeSampleUsesTheShapeCenterOnePixelRightOfTheBody()
    {
        var body = SpawnMudPourer();
        engine.World.ForegroundLayout.AddMap((96, 176), CollisionData.SLOPE_0_8);
        AdvanceMudPourer(body, 94);
        body.Origin = (100, 136);
        AdvanceMudPourer(body);
        // X=100 would reach the slope at Y=178. The actual sample at X=101 needs Y=179.
        Assert.Equal(new Vector(100, 140), body.Origin);
        Assert.Equal(12, body.CurrentAnimation.CurrentFrame);
        AdvanceMudPourer(body);
        Assert.Equal(new Vector(100, 144), body.Origin);
        Assert.Equal(14, body.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void MudPourerDripWaitsForItsFirstUpdateAndBlinksBeforeRelease()
    {
        var body = SpawnMudPourer();
        body.DripLifetime = 3;
        AdvanceMudPourer(body, 2);
        CompleteSpawns();
        var drip = Assert.Single(engine.Entities.OfType<MudPourerEffect>());
        var start = drip.Origin;
        drip.PreThink();
        drip.DoFrame();
        drip.PostThink();
        Assert.Equal(start, drip.Origin);
        Assert.False(drip.Visible);
        AdvanceMudPourer(drip);
        Assert.True(drip.Visible);
        Assert.Equal(start + (0, 0.25), drip.Origin);
        AdvanceMudPourer(drip);
        Assert.False(drip.Visible);
        AdvanceMudPourer(drip);
        Assert.True(drip.MarkedToRemove);
    }

    [Fact]
    public void MudPourerWarningsSkipFullPoolAndRetainExpiredRecordOnePass()
    {
        EnableX3ProjectileSlots();
        var body = SpawnMudPourer();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        body.DripLifetime = 2;
        AdvanceMudPourer(body, 12);
        Assert.Empty(engine.Entities.OfType<MudPourerEffect>());
        pool.Release(3000, (0.25, 0.75));
        AdvanceMudPourer(body);
        CompleteSpawns();
        var drip = Assert.Single(engine.Entities.OfType<MudPourerEffect>());
        Assert.Equal(new Vector(108.25, 76.75), drip.Origin);
        AdvanceMudPourer(drip, 2);
        Assert.False(drip.MarkedToRemove);
        Assert.False(drip.Visible);
        Assert.False(pool.HasFree);
        AdvanceMudPourer(drip);
        Assert.True(drip.MarkedToRemove);
    }

    [Fact]
    public void MudPourerWarningStopsAtTheLastTickOfThePlacementLifetime()
    {
        var body = SpawnMudPourer();
        body.DripLifetime = 28;
        AdvanceMudPourer(body, 2);
        var drip = Assert.Single(engine.Entities.OfType<MudPourerEffect>());
        drip.CreateResources();
        drip.NotifySpawn();
        drip.PostSpawn();
        AdvanceMudPourer(drip, 27);
        Assert.False(drip.MarkedToRemove);
        var last = drip.Origin;
        AdvanceMudPourer(drip);
        Assert.True(drip.MarkedToRemove);
        Assert.Equal(last, drip.Origin);
    }

    [Fact]
    public void MudPourerWarningFallsUntilTheOwnerIsRemoved()
    {
        var body = SpawnMudPourer();
        AdvanceMudPourer(body, 2);
        var drip = Assert.Single(engine.Entities.OfType<MudPourerEffect>());
        drip.CreateResources();
        drip.NotifySpawn();
        drip.PostSpawn();
        var start = drip.Origin;
        Assert.Equal(37, drip.CurrentAnimation.CurrentFrame);
        AdvanceMudPourer(drip);
        Assert.Equal(start + (0, 0.25), drip.Origin);
        Assert.Equal(new Vector(0, 0.25), drip.Velocity);
        AdvanceMudPourer(drip);
        Assert.Equal(start + (0, 0.75), drip.Origin);
        Assert.Equal(new Vector(0, 0.5), drip.Velocity);
        body.Kill();
        AdvanceMudPourer(drip);
        Assert.True(drip.MarkedToRemove);
    }
}
