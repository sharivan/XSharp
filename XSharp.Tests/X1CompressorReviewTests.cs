using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1CompressorReviewTests
{
    [Theory]
    [InlineData(0, 65535, false, 2)]
    [InlineData(-1, 0, false, 2)]
    [InlineData(-1, 65504, false, 4)]
    [InlineData(-1, 65503, false, 2)]
    [InlineData(0, 65535, true, 4)]
    public void WaitComparesUnsignedWorldCoordinatesWithoutWrapping(int home, ushort x, bool pressure, int expected)
    {
        var body = new CompressorMotion((home, 100));
        body.Advance(x, 83, pressure, _ => throw new InvalidOperationException(), () => { });
        Assert.Equal(expected, body.Mode);
        Assert.Equal(20, body.ShakeClock);
        Assert.Equal(-512, body.Upward);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, -1, 0, 0)]
    [InlineData(false, 0, 0, 1)]
    [InlineData(false, 1, 0, 2)]
    [InlineData(false, 2, 0, 3)]
    [InlineData(false, 6, 0, 3)]
    [InlineData(true, 1, 0, 0)]
    [InlineData(true, 6, 0, 0)]
    [InlineData(true, 7, 6, 0)]
    public void X1CompressorUndersideCancelsPushOnlyOnDescentUpdates(bool descending, int depth, int dx, int dy)
    {
        Prepare(typeof(Compressor));
        var player = Target();
        player.NoClip = false;
        player.Origin = (100, 300);
        var actor = (Compressor) Spawn(typeof(Compressor));
        actor.KillOnOffscreen = false;
        for (int tick = 0; tick < (descending ? 21 : 20); tick++)
            Step();

        Assert.Equal(descending ? 6 : 4, actor.Motion.Mode);
        player.Origin = (actor.Origin.X + 15, 200);
        player.Origin += (0, actor.Origin.Y + 64 - depth - player.Hitbox.Top);
        Vector before = player.Origin;
        Step();
        Assert.Equal(before + (dx, dy), player.Origin);
        Assert.Equal(6, actor.Motion.Mode);
        Assert.Equal(descending ? -592 : -512, actor.Motion.Upward);

        void Step()
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(6, 2)]
    public void X1CompressorColumnPushAboveUsesInclusiveDepthAndLeavesOnePixel(int depth, int lift)
    {
        Prepare(typeof(Compressor));
        var player = Target();
        player.NoClip = false;
        var actor = (Compressor) Spawn(typeof(Compressor));
        player.Origin = (actor.Origin.X, 0);
        player.Origin += (0, actor.Origin.Y - 74 + depth - player.Hitbox.Bottom);
        Vector before = player.Origin;
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        Assert.Equal(before - (0, lift), player.Origin);
    }
}
