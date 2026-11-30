using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverTrailMotionTests
{
    [Fact]
    public void InitializationPreservesItsOwnOriginAndDoesNotRequestADraw()
    {
        var effect = new CannonDriverTrailMotion((100.5, 200.25));
        Assert.Equal(new Vector(100.5, 200.25), effect.Origin);
        Assert.Equal(2, effect.Routine);
        Assert.Equal(3, effect.Animation.Frame);
        Assert.Equal(6, effect.Animation.Remaining);
        Assert.False(effect.RequestsDraw);
    }

    [Fact]
    public void EffectDrawsTheNewEndFrameBeforeEnteringTheSeparateRemovalRoutine()
    {
        var effect = new CannonDriverTrailMotion((100.5, 200.25));
        var transitions = new List<(int, int)>();
        int previous = 3;
        for (int tick = 1; tick <= 21; tick++)
        {
            effect.Advance();
            Assert.True(effect.RequestsDraw);
            Assert.Equal(2, effect.Routine);
            if (previous != effect.Animation.Frame)
                transitions.Add((tick, effect.Animation.Frame));
            previous = effect.Animation.Frame;
            Assert.Equal(new Vector(100.5, 200.25), effect.Origin);
        }
        Assert.Equal(new[] { (6, 4), (12, 5), (17, 6), (21, 7) }, transitions);
        Assert.Equal(128, effect.Animation.Flags);
        Assert.Equal(2, effect.Animation.Remaining);
        effect.Advance();
        Assert.Equal(4, effect.Routine);
        Assert.False(effect.Finished);
        Assert.False(effect.RequestsDraw);
        effect.Advance();
        Assert.True(effect.Finished);
        Assert.False(effect.RequestsDraw);
    }

    [Fact]
    public void DrawWindowUsesUnsignedWrapAndDoesNotChangeTheLifetime()
    {
        Assert.True(X2ActorCulling.IsInsideDrawWindow(-32, -16, 0, 0));
        Assert.True(X2ActorCulling.IsInsideDrawWindow(287, 239, 0, 0));
        Assert.False(X2ActorCulling.IsInsideDrawWindow(-33, 0, 0, 0));
        Assert.False(X2ActorCulling.IsInsideDrawWindow(288, 0, 0, 0));
        Assert.False(X2ActorCulling.IsInsideDrawWindow(0, 240, 0, 0));
        var effect = new CannonDriverTrailMotion((5000, 5000));
        for (int i = 0; i < 22; i++)
            effect.Advance();
        Assert.False(effect.Finished);
        effect.Advance();
        Assert.True(effect.Finished);
    }
}
