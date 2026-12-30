using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SoleSolar SpawnSolarWithLinks(bool limited = true, int tile = 0)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = limited;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!
            .SetValue(engine, engine.CurrentResourceState with { ObjectTile = tile });
        Prepare(typeof(SoleSolar));
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        Target().Origin = (164, 36);
        return (SoleSolar) Spawn(typeof(SoleSolar));
    }

    private void RunSolarVisit(SoleSolar body)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        if (!body.MarkedToRemove)
            StepSoleSolar(body, 1);
        engine.AdvanceAfterCameraControllers(false);
    }

    [Fact]
    public void SoleSolarRetriesFullSmallSlotsAndRetainsTheirOwnFractions()
    {
        var body = SpawnSolarWithLinks();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++)
            Assert.True(pool.TryAllocate(4000 + i, out _));
        RunSolarVisit(body);
        Assert.Equal(SoleSolarPhase.Initializing, body.Phase);
        Assert.Empty(engine.Entities.OfType<SoleSolarLink>());

        var stemOffset = new Vector(FixedSingle.FromSubpixels(17), FixedSingle.FromSubpixels(233));
        pool.Release(4001, stemOffset);
        RunSolarVisit(body);
        var stem = Assert.Single(engine.Entities.OfType<SoleSolarLink>());
        Assert.True(pool.TryGetOwnedSlot(stem.Index, out var place));
        Assert.Equal(0x1838, place.Address);
        for (int n = 2; n <= 142; n++)
            RunSolarVisit(body);
        Assert.Equal(SoleSolarPhase.Open, body.Phase);
        Assert.Equal(new Vector(100, 68) + stemOffset, stem.Origin);
        var second = new Vector(FixedSingle.FromSubpixels(211), FixedSingle.FromSubpixels(7));
        pool.Release(4002, second);
        RunSolarVisit(body);
        var spark = Assert.Single(engine.Entities.OfType<SoleSolarLink>(), part => part != stem);
        Assert.Equal(SoleSolarPhase.Charging, body.Phase);
        Assert.True(pool.TryGetOwnedSlot(spark.Index, out place));
        Assert.Equal(0x1858, place.Address);
        Assert.False(spark.Visible);
        RunSolarVisit(body);
        Assert.Equal(new Vector(100, 36) + second, spark.Origin);
        Assert.True(spark.Visible);
        body.Kill();
        Assert.True(stem.MarkedToRemove);
        Assert.True(spark.MarkedToRemove);
        Assert.Equal(2, pool.FreeCount);
    }

    [Theory]
    [InlineData(0, 6)]
    [InlineData(1, 6)]
    [InlineData(5, 4)]
    public void SoleSolarFlashesOnlyTheBodyAndReleasesChargeAtCarry(int tile, int bank)
    {
        var body = SpawnSolarWithLinks(true, tile);
        for (int n = 1; n <= 186; n++)
        {
            RunSolarVisit(body);
            var links = engine.Entities.OfType<SoleSolarLink>().Where(x => !x.MarkedToRemove).ToArray();
            bool charging = n is >= 142 and < 185;
            Assert.Equal(charging ? 2 : 1, links.Length);
            bool flash = n is >= 143 and <= 185 && n % 2 != 0;
            Assert.Equal((byte?) (flash ? 0 : bank), body.OriginalObjectPalette);
            Assert.All(links, item => Assert.Equal((byte?) bank, item.OriginalObjectPalette));
            if (charging)
            {
                var spark = Assert.Single(links, link => link.ReleasedQueue == 0);
                Assert.Equal(36 + ((n - 142) / 4) % 8, spark.CurrentAnimation.CurrentFrame);
            }
        }

        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.Equal(39, pool.FreeCount);
        body.Kill();
        Assert.Equal(40, pool.FreeCount);
    }

    [Theory]
    [InlineData(-49, false, false)]
    [InlineData(-48, false, true)]
    [InlineData(-17, false, true)]
    [InlineData(-16, true, true)]
    [InlineData(207, true, true)]
    [InlineData(208, true, false)]
    [InlineData(239, true, false)]
    [InlineData(240, false, false)]
    public void SoleSolarClipsTheBodyAndStemIndependently(int y, bool bodyDraw, bool stemDraw)
    {
        var body = SpawnSolarWithLinks();
        body.Origin = engine.Camera.EventScroll + (120, y);
        RunSolarVisit(body);
        RunSolarVisit(body);
        var stem = Assert.Single(engine.Entities.OfType<SoleSolarLink>());
        Assert.Equal(bodyDraw, body.Visible);
        Assert.Equal(stemDraw, stem.Visible);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SoleSolarLethalHitPreservesBothCurrentRequestsAndLowersOnlyTheStem(bool limited)
    {
        var body = SpawnSolarWithLinks(limited);
        PrepareSlidameDestruction();
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        for (int n = 1; n <= 154; n++)
            RunSolarVisit(body);
        var stem = Assert.Single(engine.Entities.OfType<SoleSolarLink>(), item => item.ReleasedQueue == 4);
        var spark = Assert.Single(engine.Entities.OfType<SoleSolarLink>(), item => item.ReleasedQueue == 0);
        body.Break();
        Assert.True(body.Broke);
        Assert.False(spark.MarkedToRemove);
        Assert.Equal(39, spark.CurrentAnimation.CurrentFrame);
        Assert.Equal(35, stem.CurrentAnimation.CurrentFrame);
        var origin = stem.Origin;
        for (int n = 1; n <= 65; n++)
        {
            RunSolarVisit(body);
            Assert.False(stem.MarkedToRemove);
            Assert.True(spark.MarkedToRemove);
            Assert.Equal(44, stem.CurrentAnimation.CurrentFrame);
            Assert.Equal(origin + (0, System.Math.Max(0, n - 2)), stem.Origin);
        }

        RunSolarVisit(body);
        Assert.True(stem.MarkedToRemove);
    }
}
