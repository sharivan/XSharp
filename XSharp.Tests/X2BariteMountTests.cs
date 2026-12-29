using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // First free step, contact, and two subsequent visits. Include mounts
    // starting inside terrain and others crossing several unobstructed cells.
    [Theory]
    [InlineData(9, 75, 1832, 1312, 2, 1831, 0)]
    [InlineData(9, 75, 1832, 1312, 2, 1831, 255)]
    [InlineData(9, 70, 1784, 904, 1, 1784, 0)]
    [InlineData(3, 127, 3291, 904, 1, 3288, 0)]
    [InlineData(3, 133, 3366, 864, 1, 3367, 255)]
    [InlineData(3, 137, 3446, 762, 3, 3448, 0)]
    [InlineData(5, 57, 3901, 1179, 7, 3895, 0)]
    [InlineData(5, 75, 4029, 1372, 12, 4040, 255)]
    public void BariteLaserMountsTheWallWithTheTerrainHalfOfTheDescriptor(
        int stage, int index, int x, int y, int contact, int anchor, byte fraction)
    {
        PrepareEventSpawning();
        var package = X2EncounterTerrain($"{stage:00}", new Box((x & ~15) - 64, (y & ~15) - 64, 128, 128));
        var marker = package.Entries["events/native.json"][index];
        Assert.Equal(0x2D, marker.GetProperty("id").GetInt32());
        Assert.Equal(x, marker.GetProperty("x").GetInt32());
        Assert.Equal(y, marker.GetProperty("y").GetInt32());
        ushort subtype = marker.GetProperty("subtype").GetUInt16();
        engine.Camera.SetOrigin((x, y), false);
        Target().Origin = (x + 56, y + 6);
        var data = Prepare(typeof(BariteLaser));
        var initial = new Vector(FixedSingle.FromPixelsAndSubPixels(x, fraction), y);
        var body = Assert.IsType<BariteLaser>(ContentEnemyRegistration.Create(engine, data, subtype, initial));
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        int step = (subtype & 64) == 0 ? 1 : -1;
        for (int i = 1; i <= contact + 2; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
            int expected = i < contact ? x + step * i : anchor;
            Assert.Equal(FixedSingle.FromPixelsAndSubPixels(expected, fraction), body.Origin.X);
            Assert.Equal(y, body.Origin.Y.Floor());
        }
    }
}
