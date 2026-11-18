using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(96, 0)]
    [InlineData(-96, 0)]
    [InlineData(0, 64)]
    [InlineData(0, -64)]
    public void SlidameWaitsAtTheExcludedEdgeOfItsProximityWindow(int dx, int dy)
    {
        var body = SpawnSlidame(0);
        var player = Target();
        Vector start = body.Origin;
        player.Origin = start + (dx, dy);

        TickSlidame(body);
        TickSlidame(body);
        Assert.Equal(start, body.Origin);
        Assert.Equal("Idle", body.CurrentAnimationName);

        player.Origin = start + (dx - System.Math.Sign(dx), dy - System.Math.Sign(dy));
        TickSlidame(body);
        Assert.Equal(start, body.Origin);
        TickSlidame(body);
        Assert.Equal(start + (0, -FixedSingle.FromSubpixels(0x02A0)), body.Origin);
    }

    [Theory]
    [InlineData(0, 422, 105)]
    [InlineData(1, 294, 154)]
    [InlineData(2, 238, 175)]
    [InlineData(3, 238, 175)]
    [InlineData(4, 142, 212)]
    public void SlidameReachesItsSubtypeAnchorOnTheOriginalMovementUpdate(int subtype, int targetY, int updates)
    {
        var body = SpawnSlidame((ushort)subtype);
        var player = Target();
        player.Origin = body.Origin + (95, 63);
        var cues = new List<int>();
        engine.NativeSoundRequested += cue => cues.Add(cue.Command);

        TickSlidame(body);
        Assert.Equal(new Vector(100, 700), body.Origin);
        player.Origin = (0, 0);

        FixedSingle step = FixedSingle.FromSubpixels(0x02A0);
        for (int i = 1; i < updates; i++)
        {
            TickSlidame(body);
            Assert.Equal(new Vector(100, 700 - step * i), body.Origin);
            Assert.Equal(new Vector(0, -step), body.Velocity);
        }

        TickSlidame(body);
        Assert.Equal(new Vector(100, targetY), body.Origin);
        for (int frame = 0; frame < 3; frame++)
        {
            Assert.Equal(new Vector(0, -step), body.Velocity);
            TickSlidame(body);
            Assert.Equal(new Vector(100, targetY), body.Origin);
        }
        Assert.Empty(cues);
    }

    private Slidame SpawnSlidame(ushort subtype)
    {
        Prepare(typeof(Slidame));
        Slidame body = engine.Entities.Create<Slidame>(new
        {
            Origin = new Vector(100.5, 700.5), Subtype = subtype,
        });
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = false;
        return body;
    }

    private static void TickSlidame(Slidame body)
    {
        body.PreThink();
        body.DoFrame();
        body.PostThink();
    }
}
