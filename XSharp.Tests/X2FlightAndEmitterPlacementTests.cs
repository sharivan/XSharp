using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(0x3F, false)]
    [InlineData(0x40, true)]
    [InlineData(0x80, false)]
    [InlineData(0xC0, true)]
    [InlineData(0xFF, true)]
    public void PararoidV1ImportsOnlyBitSixForItsFirstFlightDirection(int source, bool right)
    {
        var definition = Prepare(typeof(PararoidV1));
        var origin = new Vector(101, 123);
        var body = (PararoidV1) ContentEnemyRegistration.Create(engine, definition, (ushort) source, origin);
        Assert.Equal(origin, body.Origin);
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(right, body.StartFacingRight);

        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        var control = Assert.Single(engine.Entities.OfType<PararoidV1Control>());
        Assert.Same(body, control.Body.Target);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, control.Motion.Facing);
        Assert.Equal(new Vector(right ? 0.5 : -0.5, 2.5), control.Motion.Velocity);
        Assert.Equal(40, control.Motion.Animation.Frame);
    }

    [Theory]
    [InlineData(0, false, false, RefleczerAim.Upward)]
    [InlineData(1, true, false, RefleczerAim.Upward)]
    [InlineData(2, false, true, RefleczerAim.Upward)]
    [InlineData(3, true, true, RefleczerAim.Upward)]
    [InlineData(4, false, false, RefleczerAim.Downward)]
    [InlineData(5, true, false, RefleczerAim.Downward)]
    [InlineData(6, false, true, RefleczerAim.Downward)]
    [InlineData(7, true, true, RefleczerAim.Downward)]
    public void RefleczerPlacementSeparatesFacingFlipAndBaseAim(
        int source, bool right, bool flipped, RefleczerAim baseAim)
    {
        var definition = Prepare(typeof(Refleczer));
        var origin = new Vector(111, 93);
        var emitter = (Refleczer) ContentEnemyRegistration.Create(engine, definition, (ushort) source, origin);
        Assert.Equal(origin, emitter.Origin);
        Assert.Equal((ushort) 0, emitter.Subtype);
        Assert.Equal(right, emitter.StartFacingRight);
        Assert.Equal(flipped, emitter.MountedUpsideDown);
        Assert.Equal(baseAim, emitter.BaseAim);

        emitter.Spawn();
        emitter.CreateResources();
        emitter.NotifySpawn();
        emitter.PostSpawn();
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, emitter.Direction);
        Assert.Equal(flipped, emitter.UpsideDown);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(0x40)]
    [InlineData(0x100)]
    public void RefleczerRejectsUndefinedMountsWhenActivated(int source)
    {
        var definition = Prepare(typeof(Refleczer));
        var emitter = (Refleczer) ContentEnemyRegistration.Create(engine, definition, (ushort) source, (100, 100));
        Assert.Equal(RefleczerAim.Unsupported, emitter.BaseAim);
        Assert.Equal((ushort) 0, emitter.Subtype);
        emitter.Spawn();
        emitter.CreateResources();
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => emitter.NotifySpawn());
        Assert.Equal(nameof(Refleczer.BaseAim), error.ParamName);
    }
}
