using System.Runtime.CompilerServices;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using Xunit;
using static XSharp.Bosses.X2.CrystalSnailControl;
using Result = XSharp.Bosses.X2.CrystalSnailTerrain.Result;

namespace XSharp.Tests;

public sealed class X2CrystalSnailTerrainTests
{
    [Theory]
    [InlineData(false, 5376, 512, 16, 0x3D)]
    [InlineData(true, 0, 1024, 32, 0x3B)]
    public void BothRoomsKeepTheFiveReboundSpeedsAndChangeHeightOnEmergence(
        bool rematch, int left, int top, int roof, int door)
    {
        var arena = Arena(rematch);
        var body = new CrystalSnailControl();
        var hits = new List<(int Tick, int Upward, int Fraction)>();
        var sweep = default(Result);
        int first = -1;
        for (int tick = 0; tick < 900 && body.State != Phase.Idle; tick++)
        {
            var before = body.State;
            var previous = first < 0 ? body.Position : sweep.Corrected;
            var input = new Input(0, 0, (byte)tick, Grounded: sweep.Grounded, Wall: sweep.Wall,
                Ceiling: sweep.Ceiling, Corrected: previous, Rematch: rematch,
                CameraX: (ushort)left, CameraY: (ushort)top);
            var output = body.Advance(input, () => throw new InvalidOperationException("Unexpected draw."));
            if (output.Cue == 0x73)
            {
                Assert.True(sweep.Grounded);
                Assert.Equal(top + 174, previous.Y >> 8);
                hits.Add((tick, previous.Upward, previous.Y & 255));
            }
            if ((output.Requests & Request.SweepTerrain) == 0) continue;
            if (first < 0) first = tick;
            sweep = CrystalSnailTerrain.Resolve(body, previous, arena, sweep.Flight, before);
            Assert.False(sweep.Wall);
            Assert.False(sweep.Ceiling);
            if (tick is >= 370 and <= 503)
            {
                Assert.Equal(504, body.Angle);
                Assert.Equal(0, body.PublishedAngle);
            }
            if (tick is 503 or 504)
            {
                int height = tick == 503 ? 17 : 22;
                Assert.Equal(height * 2, CrystalSnailContact.CollisionBox(body).Height.Floor());
                Assert.Equal(top + 191, (sweep.Corrected.Y >> 8) + height);
                Assert.Equal(76, sweep.Corrected.Y & 255);
            }
            if (tick == first)
            {
                Assert.True(sweep.Flight);
                Assert.Equal((left + 208) << 8, sweep.Corrected.X);
                Assert.Equal(((top + 113) << 8) + 10, sweep.Corrected.Y);
            }
        }

        Assert.Equal(32, first);
        Assert.Equal(new[] { (386, -960, 188), (414, -835, 144), (438, -704, 144),
            (458, -579, 76), (474, -448, 76) }, hits);
        Assert.Equal(Phase.Idle, body.State);
        Assert.True(sweep.Grounded);
        Assert.False(sweep.Flight);
        Assert.Equal(((top + 169) << 8) + 76, sweep.Corrected.Y);

        Assert.Equal(door, (int)arena(left, top + 160));
        Assert.Equal(CollisionData.NONE, arena(left + 128, top + roof));
        int Raw(int pixel) => (pixel << 8) + 91;
        Result Probe(int x, int y, short dx, short up, bool flight = false)
        {
            var moved = new Motion(Raw(left + x), Raw(top + y), dx, up);
            var previous = moved with { X = moved.X - dx, Y = moved.Y + up };
            var copy = BossSnapshot.Restore(body);
            copy.Advance(new Input(0, 0, 0, Corrected: moved), () => 0);
            return CrystalSnailTerrain.Resolve(copy, previous, arena, flight);
        }
        var west = Probe(33, 160, -512, 0);
        Assert.True(west.Wall);
        Assert.Equal(Raw(left + 34), west.Corrected.X);
        var corner = Probe(222, 170, 512, -256, true);
        Assert.True(corner.Wall && corner.Grounded);
        Assert.Equal(new Motion(Raw(left + 221), Raw(top + 169), 512, -256), corner.Corrected);
        var ceiling = Probe(128, roof + 21, 0, 512);
        Assert.True(ceiling.Ceiling);
        Assert.Equal(Raw(top + roof + 22), ceiling.Corrected.Y);
        Assert.False(Probe(128, roof + 22, 0, 512).Ceiling);
        Assert.True(Probe(128, 166, 0, -32).Grounded);
        Assert.False(Probe(128, 166, 0, -32, true).Grounded);
    }

    private static Func<int, int, CollisionData> Arena(bool rematch, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!, "..",
            "XSharp.LevelSandbox", "Assets", "Levels", "X2", rematch ? "12.xlevel" : "06.xlevel"));
        var data = LevelPackage.Read(stream).Entries;
        var layout = data["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = data["scenes/scenes.json"];
        var blocks = data["blocks/blocks.json"];
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        var placement = data["events/native.json"][rematch ? 2 : 125];
        Assert.Equal(0x1D, placement.GetProperty("id").GetInt32());
        Assert.Equal(rematch ? 208 : 5584, placement.GetProperty("x").GetInt32());
        Assert.Equal(rematch ? 1056 : 512, placement.GetProperty("y").GetInt32());
        return (x, y) =>
        {
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            return (CollisionData)maps[map].GetProperty("collision").GetByte();
        };
    }
}
