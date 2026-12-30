using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using Xunit;
using Phase = XSharp.Bosses.X2.X2NeoSigmaControl.Phase;
using Body = XSharp.Bosses.X2.X2NeoSigmaControl;

namespace XSharp.Tests;

public sealed class X2NeoSigmaControlTests
{
    private static X2HunterAnimation? Original()
    {
        using var source = typeof(X2NeoSigmaControlTests).Assembly.GetManifestResourceStream("Objects/X2/X2NeoSigma.bin");
        if (source == null && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return null;
        Assert.NotNull(source);
        source.Seek(-259, SeekOrigin.End);
        var bytes = new byte[259];
        source.ReadExactly(bytes);
        return new(bytes, 18, 36);
    }

    private static CollisionData Arena(int x, int y) =>
        x is < 3600 or >= 3824 || y >= 3520 ? (CollisionData)0x3F : CollisionData.NONE;

    private static readonly Body.Input Arrival = new(3712, 3488, true, Arena);

    [Fact]
    public void GraphicsAndBothGroundChecksCanWaitWithoutSkippingTheNextOperation()
    {
        var bank = Original();
        if (bank == null) return;
        var body = new Body();
        var falling = Arrival with { Grounded = false };
        Assert.True(body.Advance(falling, bank).Load);
        for (int i = 0; i < 10; i++) body.Advance(falling with { GraphicsBusy = true }, bank);
        Assert.Equal(Phase.Load, body.State);
        body.Advance(falling, bank);
        Assert.Equal(0, body.Advance(falling, bank).ColorStep);
        for (int i = 0; i < 60; i++) Assert.False(body.Advance(falling, bank).Seal);
        Assert.Equal(2048, body.Y);
        Assert.True(body.Advance(Arrival, bank).Seal);
        Assert.Equal((3776, 3487), (body.X, body.Y));
        for (int i = 0; i < 30; i++) Assert.False(body.Advance(Arrival, bank).Align);
        Assert.False(body.Advance(falling, bank).Align);
        Assert.True(body.Advance(Arrival, bank).Align);
        Assert.Equal(Phase.Walk, body.State);
        for (int i = 0; i < 100; i++) body.Advance(Arrival, bank);
        Assert.Equal(Phase.Walk, body.State);
    }

    // test_x2_bank2a_neo.py runs $00:CE8C and the small-effect pass in
    // order, with the loader acknowledged between visits.
    [Fact]
    public void DialogWaitsForBothProjectionsAndHealthWaitsForTheClaws()
    {
        var bank = Original();
        if (bank == null) return;
        var body = new Body();
        int[] posts = [199, 219, 238, 255, 271, 286, 300, 314, 327, 339, 351, 362, 373];
        int[] arrivals = [218, 237, 254, 270, 285, 299, 313, 326, 338, 350, 361, 372, 383];
        int[] palette = [137, 152, 167, 182, 197];
        for (int t = 1; t <= 782; t++)
        {
            if (arrivals.Contains(t))
            {
                Assert.Equal(2, body.Pending);
                body.Arrive();
                Assert.Equal(1, body.Pending);
                body.Arrive();
            }
            if (t == 688) body.ClawsExtended();
            var output = body.Advance(Arrival with
            {
                PlayerReady = t >= 92, MessageOpen = t is > 384 and < 610
            }, bank);
            Assert.Equal(t == 1, output.Load);
            Assert.Equal(t == 4, output.Seal);
            Assert.Equal(t == 35, output.Align);
            Assert.Equal<int?>(t == 3 ? 0 : palette.Contains(t) ? Array.IndexOf(palette, t) : null, output.ColorStep);
            Assert.Equal<int?>(posts.Contains(t) ? Array.IndexOf(posts, t) : null, output.Pair);
            Assert.Equal<byte?>(t == 198 ? (byte)0x2D : null, output.Music);
            Assert.Equal<byte?>(t == 384 ? (byte)0x35 : null, output.Message);
            Assert.Equal(t == 679, output.DrawClaws);
            Assert.Equal(t == 782, output.Release);
            Assert.Equal(t < 718 ? 0 : System.Math.Min(32, (t - 718) / 2 + 1), body.Health);
            if (t == 383) Assert.Equal(Phase.Speak, body.State);
            if (t == 610) Assert.Equal((Phase.Laugh, (byte)7), (body.State, body.Cursor.Pose));
            if (t == 671) Assert.Equal((byte)3, body.Cursor.Pose);
            if (t == 679) Assert.Equal((byte)2, body.Cursor.Pose);
        }
        Assert.Equal(Phase.Fight, body.State);
    }
}
