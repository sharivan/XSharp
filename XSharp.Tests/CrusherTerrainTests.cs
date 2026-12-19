using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class CrusherTerrainTests
{
    [Fact]
    public void SecondLayerAlsoRetilesTheEdgesOfTheFirstHole()
    {
        // X1 Intro geometry at the two attached-head impacts near X=1808.
        // Map IDs are derived from the native replacement table, not a VRAM capture.
        var maps = new Dictionary<(int X, int Y), int>();
        byte Tile(Vector point)
        {
            int x = point.X.Floor() & ~15, y = point.Y.Floor() & ~15;
            if (maps.TryGetValue((x, y), out int map))
                return map < 0x306 ? (byte)0x10 : (byte)0x0F;
            if (y == 368)
                return x == 1776 ? (byte)0x34 : (byte)0x35;
            return y is 384 or 400 ? (byte)0x3B : (byte)0;
        }
        void Set(Vector point, int map) => maps[(point.X.Floor() & ~15, point.Y.Floor() & ~15)] = map;

        Assert.Equal((2, 1), CrusherTerrain.BreakGround((1808, 351.5), Tile, Set));
        Assert.Equal(2, maps.Count);
        Assert.Equal(0x300, maps[(1792, 368)]);
        Assert.Equal(0x302, maps[(1808, 368)]);

        Assert.Equal((2, 3), CrusherTerrain.BreakGround((1808, 367), Tile, Set));
        Assert.Equal(4, maps.Count);
        Assert.Equal(0x303, maps[(1792, 368)]);
        Assert.Equal(0x305, maps[(1808, 368)]);
        Assert.Equal(0x309, maps[(1792, 384)]);
        Assert.Equal(0x30B, maps[(1808, 384)]);
    }

    [Fact]
    public void AlreadyBrokenNeighborsAreRefreshedOnceInNativeProbeOrder()
    {
        // Only the right column is intact. The southwest corner is already
        // broken and must not be visited recursively from the west or south.
        var cells = new Dictionary<(int X, int Y), byte>
        {
            [(64, 64)] = 0x34,
            [(80, 64)] = 0x10, [(48, 64)] = 0x0F, [(64, 80)] = 0x0F, [(64, 48)] = 0x10,
            [(96, 64)] = 0x34, [(32, 64)] = 0x34, [(64, 96)] = 0x34,
            [(80, 80)] = 0x34, [(48, 80)] = 0x10, [(80, 48)] = 0x34, [(48, 48)] = 0x34
        };
        var writes = new List<(int X, int Y, int Map)>();
        byte Tile(Vector p) => cells.GetValueOrDefault((p.X.Floor(), p.Y.Floor()));
        void Set(Vector p, int map)
        {
            var key = (p.X.Floor(), p.Y.Floor());
            cells[key] = map < 0x306 ? (byte)0x10 : (byte)0x0F;
            writes.Add((key.Item1, key.Item2, map));
        }

        Assert.Equal((1, 4), CrusherTerrain.BreakGround((56.75, 40.75), Tile, Set));
        Assert.Equal(new[]
        {
            (64, 64, 0x307),
            (80, 64, 0x302), (48, 64, 0x306), (64, 80, 0x30B), (64, 48, 0x304),
            (64, 64, 0x307)
        }, writes);
    }
}
