using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private T PlaceX2ReviewedEnemy<T>(ushort eventId, ushort source, Vector origin) where T : ContentEnemy
    {
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, eventId, engine, source, origin, out var placed));
        var actor = Assert.IsType<T>(placed);
        Assert.True(actor.SpawnOnNear);
        Assert.Equal(origin, actor.Origin);
        Assert.Equal((ushort) 0, actor.Subtype);
        actor.Spawn();
        actor.NotifySpawn();
        actor.PostSpawn();
        return actor;
    }

    [Theory]
    [InlineData(0x00, false, false, false)]
    [InlineData(0x01, false, true, false)]
    [InlineData(0x40, true, false, false)]
    [InlineData(0x41, true, true, false)]
    [InlineData(0x80, false, false, true)]
    [InlineData(0xC0, true, false, true)]
    public void X2PlacementBariteLaserSeparatesAttachmentFacingAndFiringMode(
        ushort source, bool right, bool fixedHeight, bool mounted)
    {
        Prepare(typeof(BariteLaser));
        engine.Content.RegisterModule(new X2EnemiesModule());
        Vector origin = (100, 100);
        var laser = PlaceX2ReviewedEnemy<BariteLaser>(0x2D, source, origin);
        Assert.Equal(right, laser.StartsRight);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, laser.Direction);
        Assert.Equal(fixedHeight, laser.FixedHeight);
        Assert.Equal(mounted, laser.CarrierMounted);

        laser.PreThink();
        laser.DoFrame();
        laser.PostThink();
        // Mounted lasers require a live carrier. Wall lasers search the opposite side.
        Assert.Equal(mounted, laser.MarkedToRemove);
        Assert.Equal(mounted ? origin : origin + (right ? -1 : 1, 0), laser.Origin);
    }

    [Theory]
    [InlineData(0x00, false, false)]
    [InlineData(0x40, true, false)]
    [InlineData(0x80, false, true)]
    [InlineData(0xC0, true, true)]
    public void X2PlacementGasPipeAppliesBothOrientationFlags(ushort source, bool right, bool flipped)
    {
        Prepare(typeof(GasPipe));
        engine.Content.RegisterModule(new X2EnemiesModule());
        var pipe = PlaceX2ReviewedEnemy<GasPipe>(0x30, source, (100, 100));
        Assert.Equal(right, pipe.StartsRight);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, pipe.Direction);
        Assert.Equal(flipped, pipe.FlippedVertically);
        Assert.Equal(flipped, pipe.UpsideDown);
        Assert.False(pipe.Visible);
        Assert.Equal((FixedSingle) 0, pipe.ContactDamage);
    }

    [Theory]
    [InlineData(0x00, -1)]
    [InlineData(0x40, 1)]
    public void X2PlacementMorgunUsesTheImportedFacingForItsFirstStep(ushort source, int sign)
    {
        Prepare(typeof(Morgun));
        engine.Content.RegisterModule(new X2EnemiesModule());
        Vector origin = (100, 100);
        var morgun = PlaceX2ReviewedEnemy<Morgun>(0x1F, source, origin);
        Assert.Equal(sign > 0, morgun.StartsRight);
        Assert.Equal(sign > 0 ? Direction.RIGHT : Direction.LEFT, morgun.Direction);
        StepMorgun(morgun);
        Assert.Equal(1, morgun.ControllerAge);
        Assert.Equal(origin, morgun.Origin);
        // $02:B976 returns after setup. $02:BC0F draws the action before
        // the first walk step, including when the facing came from the map.
        StepMorgun(morgun);
        Assert.Equal(2, morgun.ControllerAge);
        Assert.Equal(origin, morgun.Origin);
        Assert.Equal(Vector.NULL_VECTOR, morgun.Velocity);
        StepMorgun(morgun);
        Assert.Equal(3, morgun.ControllerAge);
        Vector velocity = (FixedSingle.FromSubpixels(sign * 144), FixedSingle.FromSubpixels(504));
        Assert.Equal(velocity, morgun.Velocity);
        Assert.Equal(origin + velocity, morgun.Origin);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void X2PlacementTubamailGeneratorIgnoresUnusedInputAndAlwaysReleasesAnAscendingChild(ushort source)
    {
        PrepareTubamailChild();
        engine.Content.RegisterModule(new X2EnemiesModule());
        var generator = PlaceX2ReviewedEnemy<TubamailS>(0x57, source, (100, 104));
        TickTubamail(generator, 55);
        var child = Assert.Single(engine.Entities.OfType<Tubamail>());
        Assert.False(child.Descends);
        Assert.Equal((ushort) 0, child.Subtype);
        child.CreateResources();
        child.NotifySpawn();
        child.PostSpawn();
        TickTubamail(child);
        Assert.Equal(new Vector(100, 100), child.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-0x1C0)), child.Velocity);
    }

    [Fact]
    public void X2PlacementTubamailDescendsTowardXAndDoesNotConsumeTheGeneratorLimit()
    {
        PrepareTubamailChild();
        engine.Content.RegisterModule(new X2EnemiesModule());
        // Level 08 places 58/01 directly. Only the generator creates 58/00.
        Assert.False(engine.Content.TryCreate(OriginalGame.X2, 0x58, engine, 0, (100, 100), out _));
        Target().Origin = (180, 104);
        var child = PlaceX2ReviewedEnemy<Tubamail>(0x58, 1, (100, 100));
        Assert.True(child.Descends);
        TickTubamail(child);
        Assert.Equal(new Vector(100, 100), child.Origin);
        Assert.Equal(new Vector(0, 2), child.Velocity);
        TickTubamail(child, 2);
        Assert.Equal(new Vector(100, 104), child.Origin);
        TickTubamail(child);
        Assert.Equal(new Vector(100, 104), child.Origin);
        Assert.Equal(new Vector(1.75, 0), child.Velocity);

        PlaceX2ReviewedEnemy<Tubamail>(0x58, 1, (120, 100));
        PlaceX2ReviewedEnemy<Tubamail>(0x58, 1, (140, 100));
        var generator = PlaceX2ReviewedEnemy<TubamailS>(0x57, 0, (100, 140));
        TickTubamail(generator, 55);
        var rising = Assert.Single(engine.Entities.OfType<Tubamail>(), enemy => !enemy.Descends);
        Assert.Equal(new Vector(100, 136), rising.Origin);
    }
}
