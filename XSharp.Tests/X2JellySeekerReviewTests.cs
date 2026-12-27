using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2JellySeekerReviewTests
{
    private static JellySeekerControl Ready()
    {
        var control = new JellySeekerControl();
        var data = JellySeeker.Data.Art.OriginalAnimation;
        control.Initialize((100, 100), data.Table, data.Read);
        return control;
    }

    private static byte? Step(JellySeekerControl control, ushort random = 0)
    {
        var data = JellySeeker.Data.Art.OriginalAnimation;
        return control.Step((300, 100), () => random, data.Table, data.Read);
    }

    [Fact]
    public void FirstSwimStartsSelectorThreeAndConsecutiveSwimsAdvanceItAcrossDecisions()
    {
        var control = Ready();
        Assert.Null(Step(control));
        Assert.Equal(JellySeekerPhase.Moving, control.Phase);
        Assert.Equal(new Vector(1, 0), control.Velocity);
        Assert.Equal(6, control.Animation.Frame);
        Assert.Equal(15, control.Animation.Remaining);

        // Selector 3 lasts 15 + 15 + 12 updates. Decisions advance it without moving.
        for (int tick = 1; tick <= 42; tick++)
        {
            Assert.Null(Step(control));
            int elapsed = tick % 42;
            Assert.Equal(elapsed < 15 ? 6 : elapsed < 30 ? 7 : 8, (int) control.Animation.Frame);
            Assert.Equal(elapsed >= 30 ? 0x80 : 0, (int) control.Animation.Flags);
            Assert.Equal(tick % 21 == 20 ? JellySeekerPhase.Choosing : JellySeekerPhase.Moving, control.Phase);
            Assert.Equal(new Vector(100 + tick - tick / 21, 100), control.Origin);
        }
        Assert.Equal(15, control.Animation.Remaining);
        Assert.Equal(20, control.Remaining);
    }

    [Fact]
    public void LastDischargeAdvanceKeepsSelectorTwoUntilTheNextSwim()
    {
        var control = Ready();
        Assert.Null(Step(control, 15));
        for (int tick = 1; tick <= 19; tick++)
            Assert.Null(Step(control));
        Assert.Equal(JellySeekerPhase.Discharging, control.Phase);
        for (int tick = 1; tick <= 178; tick++)
            Step(control);
        Assert.Equal((byte?) 0x74, Step(control));
        Assert.Equal(5, control.Animation.Frame);
        Assert.Equal(0x80, control.Animation.Flags);
        Assert.Equal(1, control.Remaining);

        Assert.Null(Step(control));
        Assert.Equal(JellySeekerPhase.Choosing, control.Phase);
        Assert.Equal(4, control.Animation.Frame);
        Assert.Equal(2, control.Animation.Remaining);
        Assert.Equal(0, control.Animation.Flags);
        Assert.Equal(new Vector(100, 100), control.Origin);

        Assert.Null(Step(control));
        Assert.Equal(JellySeekerPhase.Moving, control.Phase);
        Assert.Equal(6, control.Animation.Frame);
        Assert.Equal(15, control.Animation.Remaining);
        Assert.Equal(new Vector(100, 100), control.Origin);
        Assert.Equal(new Vector(1, 0), control.Velocity);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    public void X2JellySeekerDeathBubbleUsesTheShortPoolOnlyOnDestruction(bool destroy, bool full, bool emitted)
    {
        Floor();
        PrepareX2CameraPool(true);
        Prepare(typeof(JellySeeker));
        PrepareEnemyExplosion();
        var type = typeof(X3WaterSplash);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.World.ForegroundLayout.AddMap((96, 96), CollisionData.WATER);
        var body = (JellySeeker)Spawn(typeof(JellySeeker));
        body.Origin = (100.75, 104.125);
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = body.BigHealthDropOdd = body.BigAmmoDropOdd = body.LifeUpDropOdd = 0;
        body.NothingDropOdd = 100;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        if (!full) pool.Release(3000, new Vector(0.25, 0.5));
        var seed = engine.RNG.Value;

        if (destroy) body.Break();
        else body.Kill();

        Assert.True(body.MarkedToRemove);
        Assert.Equal(destroy, engine.Entities.OfType<ExplosionEffect>().Any());
        Assert.Equal(seed, engine.RNG.Value);
        var bubbles = engine.Entities.OfType<X3WaterSplash>();
        if (!emitted)
        {
            Assert.Empty(bubbles);
            Assert.Equal(!full, pool.HasFree);
            return;
        }
        var bubble = Assert.Single(bubbles);
        Assert.Equal(3, bubble.Selector);
        Assert.Equal(body.Layer, bubble.Layer);
        Assert.Equal(new Vector(100.25, 104.5), bubble.Origin);
        Assert.False(pool.HasFree);
        FinishSpawn(bubble);
        Assert.False(bubble.MarkedToRemove);
        Assert.Equal(new Vector(100.25, 103.25), bubble.Origin);
        bubble.Kill();
        FinishRemoval(bubble);
        Assert.True(pool.IsVacant(0));
    }
}
