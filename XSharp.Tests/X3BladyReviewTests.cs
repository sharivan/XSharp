using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void StepBladyEntity(Sprite sprite)
    {
        sprite.PreThink();
        sprite.DoFrame();
        sprite.PostThink();
    }

    private IEnumerable<Sprite> BladyHelpers(Blady body) => engine.Entities.OfType<Sprite>()
        .Where(s => s != body && s.SpriteSheetName == Blady.Data.Key);

    private (Blady Body, Sprite Dust) OpenBladyBlades(int sign)
    {
        Prepare(typeof(Blady));
        Floor();
        Target().Origin = (100 + sign * 80, 100);
        var body = (Blady) Spawn(typeof(Blady));
        body.KillOnOffscreen = false;
        typeof(Blady).GetMethod("OnTakeDamagePost", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(body, [new BusterLemon(), (FixedSingle) 1]);

        for (int i = 0; i < 120 && !body.NativeState.Deployed; i++)
        {
            Assert.Empty(BladyHelpers(body));
            StepBladyEntity(body);
        }
        Assert.True(body.NativeState.Deployed);
        Assert.Equal((short) 0, body.NativeState.VelocityX);
        var dust = Assert.Single(BladyHelpers(body));
        dust.CreateResources();
        dust.NotifySpawn();
        dust.PostSpawn();
        Assert.False(dust.Visible);
        return (body, dust);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void BladyEmitsOneStationaryDustHelperOnlyWhenTheBladesFinishOpening(int sign)
    {
        var (body, dust) = OpenBladyBlades(sign);
        var first = new Vector(body.Origin.X.Floor(), body.Origin.Y.Floor() + 18);
        Assert.Equal(first, dust.Origin);
        Assert.Equal(body.Direction, dust.Direction);
        Assert.False(dust.CheckTouchingEntities);
        Assert.Equal(8, dust.CurrentAnimation.CurrentFrame);

        void Tick()
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            StepBladyEntity(body);
            StepBladyEntity(dust);
        }

        // The moving owner does not carry the puff. End flag on frame 9
        // returns the same helper to its waiting state on the next update.
        foreach (int frame in new[] { 8, 8, 9 })
        {
            Tick();
            Assert.Equal(first, dust.Origin);
            Assert.True(dust.Visible);
            Assert.Equal(frame, dust.CurrentAnimation.CurrentFrame);
        }
        Tick();
        Assert.False(dust.Visible);
        Assert.False(dust.MarkedToRemove);
        Tick();
        Assert.False(dust.Visible);
        Assert.Equal(8, dust.CurrentAnimation.CurrentFrame);
        Assert.NotEqual(first, dust.Origin);
        Assert.Equal(new Vector(body.Origin.X.Floor(), body.Origin.Y.Floor() + 18), dust.Origin);

        // Let this puff finish above a gap. A fresh puff waits for landing.
        body.Origin -= (0, 16);
        for (int i = 0; i < 5; i++) Tick();
        Assert.False(dust.Visible);
        Assert.False(dust.MarkedToRemove);
        var previous = dust.Origin;
        for (int i = 0; i < 30 && previous == dust.Origin; i++) Tick();
        Assert.NotEqual(previous, dust.Origin);
        Assert.Equal(new Vector(body.Origin.X.Floor(), body.Origin.Y.Floor() + 18), dust.Origin);
        Tick();
        Assert.True(dust.Visible);
        Assert.Equal(8, dust.CurrentAnimation.CurrentFrame);
        Assert.Same(dust, Assert.Single(BladyHelpers(body)));
        Assert.Empty(engine.Entities.OfType<EnemyShot>());

        body.Kill();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        StepBladyEntity(dust);
        Assert.True(dust.MarkedToRemove);
    }

    [Theory]
    [InlineData(-65, 100, false, true)]
    [InlineData(-64, 100, false, false)]
    [InlineData(-33, 100, false, false)]
    [InlineData(-32, 100, true, false)]
    [InlineData(287, 255, true, false)]
    [InlineData(288, 255, false, false)]
    [InlineData(287, 256, false, false)]
    [InlineData(319, 287, false, false)]
    [InlineData(320, 287, false, true)]
    [InlineData(319, 288, false, true)]
    public void BladyDustDistinguishesDrawFromRetirementBounds(int x, int y, bool visible, bool retired)
    {
        var (_, dust) = OpenBladyBlades(1);
        dust.Origin = (engine.Camera.Left.Floor() + x, engine.Camera.Top.Floor() + y);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        StepBladyEntity(dust);
        Assert.Equal(retired, dust.MarkedToRemove);
        Assert.Equal(visible, dust.Visible);
    }
}
