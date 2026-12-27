using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // X3 USA b226f7ec59283b05c1e276e2f433893f45027cac, stage 02.
    // Source: 21134b24, docs/parity/native-ice-handoff/native.csv.
    // $00:D957 visits, with or without a prior $00:D9F7 floor sample.
    // Only the local foreground and standing controller are under test.
    [Theory]
    [InlineData(1, false)]
    [InlineData(1, true)]
    [InlineData(-1, false)]
    [InlineData(-1, true)]
    public void X3IceSlopeTransfersToLevelIceAfterIntegratingStoredDrift(int direction, bool sampled)
    {
        bool right = direction > 0;
        int x0 = right ? 872 : 3288;
        int bottom0 = right ? 682 : 1530;
        int offsetX = right ? 640 : 3072;
        int offsetY = right ? 416 : 1264;
        var layout = engine.World.ForegroundLayout;
        for (int column = 0; column < 4; column++)
        {
            int x = (right ? 832 : 3264) - offsetX + 16 * column;
            layout.AddMap((x, 256), (CollisionData)(right ? 0x8C - column : 0x85 + column));
            layout.AddMap((x, 272), right ? CollisionData.SLIPPERY_SLOPE_BASE : CollisionData.SLIPPERY_UP_SLOPE_BASE);
        }
        for (int x = right ? 896 : 3184; x < (right ? 960 : 3264); x += 16)
            layout.AddMap((x - offsetX, 272), CollisionData.SLIPPERY_BORDER_FLOOR);

        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX3);
        player.Origin = (x0 - offsetX + 0.25, bottom0 - offsetY - 17);
        var top = Functions.GetMapBoundingBoxFromPos((x0 - offsetX, 256)).Top;
        player.Origin += (0, top + (bottom0 - offsetY - 256) + FixedSingle.HALF - player.CollisionBox.Bottom);
        player.ConfirmFloorContact();

        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var slope = typeof(Player).GetField("iceSlopeSpeed", flags)!;
        var flat = typeof(Player).GetField("iceFloorSpeed", flags)!;
        var material = typeof(Player).GetMethod("FootMaterial", flags)!;
        if (sampled) slope.SetValue(player, direction * 1024);

        string name = $"ice-{direction}-{(sampled ? 1 : 0)}";
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/X3/native-ice-handoff.csv"))
            .Where(line => line.StartsWith(name + ",", StringComparison.Ordinal))
            .Select(line => line.Split(',').Skip(1).Select(int.Parse).ToArray()).ToArray();
        Assert.Equal(14, rows.Length);
        for (int visit = 0; visit < rows.Length; visit++)
        {
            var row = rows[visit];
            Assert.Equal(visit, row[0]);
            var start = player.Origin;
            if (visit != 0) player.Tick(Keys.NONE);
            Assert.Equal(FixedSingle.FromSubpixels(row[1]), player.Origin.X + offsetX);
            Assert.Equal(FixedSingle.FromSubpixels(row[3]), player.CollisionBox.Bottom - top + (offsetY + 256));
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[4]), FixedSingle.FromSubpixels(row[5])), player.Origin - start);
            Assert.Equal(row[6], (int)slope.GetValue(player)!);
            Assert.Equal(row[7], (int)flat.GetValue(player)!);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[8]), FixedSingle.FromSubpixels(row[9])), player.Velocity);
            Assert.True(player.Standing);
            Assert.Equal("Stand", player.CurrentAnimation?.Name);
            // At an unarmed visit zero the CPU has not looked up the material yet.
            if (visit != 0 || sampled)
                Assert.Equal((CollisionData)row[13], (CollisionData)material.Invoke(player, [false])!);
        }
    }

    [Theory]
    [InlineData("x3", -18, -1)]
    [InlineData("x3", -17, 0)]
    [InlineData("x3", -16, 0)]
    [InlineData("x3", 14, 0)]
    [InlineData("x3", 15, 0)]
    [InlineData("x3", 16, 1)]
    [InlineData("x1-strict", -18, -2)]
    [InlineData("x2", -18, -2)]
    public void SurfaceIceClampsStoredDriftAtRest(string profile, int drift, int expected)
    {
        var player = SurfacePlayer(CollisionData.SLIPPERY_BORDER_FLOOR, profile);
        var flat = typeof(Player).GetField("iceFloorSpeed", BindingFlags.NonPublic | BindingFlags.Instance)!;
        flat.SetValue(player, drift);
        var start = player.Origin;
        player.Tick(Keys.NONE);
        Assert.Equal(expected, (int)flat.GetValue(player)!);
        Assert.Equal(start.X + FixedSingle.FromSubpixels(expected), player.Origin.X);
        player.Tick(Keys.NONE);
        Assert.Equal(0, (int)flat.GetValue(player)!);
        Assert.Equal(start.X + FixedSingle.FromSubpixels(expected), player.Origin.X);
    }
}
