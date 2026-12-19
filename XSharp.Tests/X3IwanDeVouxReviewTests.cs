using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private IwanDeVoux PlaceIwanDeVoux(ushort placement)
    {
        Prepare(typeof(IwanDeVoux));
        Floor();
        Target();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) 6);
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x29, engine, placement, (128, 100), out var actor));
        var iwan = Assert.IsType<IwanDeVoux>(actor);
        iwan.Spawn();
        iwan.CreateResources();
        iwan.NotifySpawn();
        iwan.PostSpawn();
        iwan.KillOnOffscreen = false;
        Assert.False(iwan.UsesGenericController);
        Assert.Same(IwanDeVoux.Data, iwan.Definition);
        Assert.Equal(IwanDeVoux.Data.Key, iwan.SpriteSheetName);
        Assert.Equal((ushort) 0, iwan.Subtype);
        return iwan;
    }

    private static void StepIwanDeVoux(IwanDeVoux iwan)
    {
        iwan.PreThink();
        iwan.DoFrame();
        iwan.PostThink();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void IwanDeVouxTriggersInside128PixelsAndRestoresHeightOnTheLastShake(int side)
    {
        var iwan = PlaceIwanDeVoux(0x7F);
        Assert.False(iwan.StartFalling);
        var start = iwan.Origin;
        engine.Player.Origin = start + (side * 128, 64);
        StepIwanDeVoux(iwan);
        Assert.Equal(DeVouxState.Hanging, iwan.State);
        Assert.Equal(start, iwan.Origin);
        Assert.Equal(Vector.NULL_VECTOR, iwan.Velocity);

        engine.Player.Origin = start + (side * 127, 64);
        StepIwanDeVoux(iwan);
        Assert.Equal(DeVouxState.Shaking, iwan.State);
        Assert.Equal(30, iwan.Timer);
        Assert.Equal(start, iwan.Origin);

        // Once triggered, the countdown continues even after the player retreats.
        engine.Player.Origin = start + (side * 128, 64);
        for (int tick = 1; tick < 30; ++tick)
        {
            StepIwanDeVoux(iwan);
            Assert.Equal(DeVouxState.Shaking, iwan.State);
            Assert.Equal(30 - tick, iwan.Timer);
            Assert.Equal(start + (0, (tick & 1) * 2), iwan.Origin);
            Assert.Equal("Idle", iwan.CurrentAnimationName);
        }
        StepIwanDeVoux(iwan);
        Assert.Equal(DeVouxState.Falling, iwan.State);
        Assert.Equal("Move", iwan.CurrentAnimationName);
        Assert.Equal(start, iwan.Origin);
        Assert.Equal(Vector.NULL_VECTOR, iwan.Velocity);

        StepIwanDeVoux(iwan);
        Assert.Equal(start + (0, 0.25), iwan.Origin);
        Assert.Equal(new Vector(0, 0.25), iwan.Velocity);
    }

    [Fact]
    public void IwanDeVouxFallingPlacementBypassesTheHangingTrigger()
    {
        var iwan = PlaceIwanDeVoux(0x80);
        Assert.True(iwan.StartFalling);
        Assert.Equal(DeVouxState.Falling, iwan.State);
        Assert.Equal("Move", iwan.CurrentAnimationName);
        var start = iwan.Origin;
        engine.Player.Origin = start + (128, 64);
        StepIwanDeVoux(iwan);
        Assert.Equal(DeVouxState.Falling, iwan.State);
        // The native speed check is strict and runs before acceleration.
        Assert.Equal(start + (0, 4.125), iwan.Origin);
        Assert.Equal(new Vector(0, 4.125), iwan.Velocity);
        StepIwanDeVoux(iwan);
        Assert.Equal(start + (0, 8.125), iwan.Origin);
        Assert.Equal(new Vector(0, 4), iwan.Velocity);
    }
}
