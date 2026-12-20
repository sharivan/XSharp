using System.Runtime.CompilerServices;
using System.Text.Json;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X2.MorphMothControl;
using static XSharp.Bosses.X2.MorphMothTerrain;

namespace XSharp.Tests;

public sealed class X2MorphMothTerrainTests
{
    private sealed class Room
    {
        private readonly JsonElement layout, scenes, blocks, maps;
        private readonly Dictionary<(int X, int Y), int> edits = [];
        public readonly int X, Y;
        public int EditedCells => edits.Count;

        public Room(bool rematch, [CallerFilePath] string source = "")
        {
            using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!, "..",
                "XSharp.LevelSandbox", "Assets", "Levels", "X2", rematch ? "12.xlevel" : "01.xlevel"));
            var data = LevelPackage.Read(stream).Entries;
            layout = data["layouts/layouts.json"][0].GetProperty("scenes");
            scenes = data["scenes/scenes.json"];
            blocks = data["blocks/blocks.json"];
            maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
            var placement = data["events/native.json"][rematch ? 22 : 158];
            Assert.Equal(3, placement.GetProperty("type").GetInt32());
            Assert.Equal(0x3B, placement.GetProperty("id").GetInt32());
            X = placement.GetProperty("x").GetInt32();
            Y = placement.GetProperty("y").GetInt32();
            Assert.Equal(rematch ? (0x480, 0x510) : (0x1480, 0x710), (X, Y));
        }

        public void SetMap(int x, int y, int map)
        {
            Assert.Equal(8, x & 15);
            Assert.Equal(8, y & 15);
            edits.Add((x >> 4, y >> 4), map);
        }

        public int MapAt(int x, int y)
        {
            if (edits.TryGetValue((x >> 4, y >> 4), out int id))
                return id;
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            return blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
        }

        public CollisionData At(int x, int y) =>
            (CollisionData)maps[MapAt(x, y)].GetProperty("collision").GetByte();
    }

    [Theory]
    [InlineData(false, 0x600, 0x285, 0x2AF, 0x161, 0x162)]
    [InlineData(true, 0x410, 0x10D, 0x10E, 0x0EF, 0x10F)]
    public void EightPairsOpenOnlyTheFourteenInteriorColumns(bool rematch, int ceiling,
        int leftTop, int leftBottom, int rightTop, int rightBottom)
    {
        var room = new Room(rematch);
        int x = room.X - 128, y = room.Y - 16;
        Assert.Equal(CollisionData.SOLID, room.At(room.X, ceiling));
        Assert.Equal(CollisionData.NONE, room.At(room.X, ceiling + 16));
        Assert.Equal(CollisionData.SOLID, room.At(room.X, y + 192));
        for (int step = 0; step < 8; step++)
        {
            Assert.Equal(CollisionData.SOLID, room.At(room.X - 8 - 16 * step, y));
            Assert.Equal(CollisionData.SOLID, room.At(room.X + 8 + 16 * step, y));
            OpenRoofPair(rematch, step, room.SetMap);
            Assert.Equal((step + 1) * 4, room.EditedCells);
            for (int column = 0; column < 16; column++)
            {
                bool open = column is > 0 and < 15 && column >= 7 - step && column <= 8 + step;
                Assert.Equal(open ? CollisionData.NONE : CollisionData.SOLID, room.At(x + 16 * column, y));
            }
        }
        Assert.Equal((leftTop, leftBottom), (room.MapAt(x, y), room.MapAt(x, y + 16)));
        Assert.Equal((rightTop, rightBottom), (room.MapAt(x + 240, y), room.MapAt(x + 240, y + 16)));
        for (int column = 1; column < 15; column++)
        {
            int id = rematch ? 0 : column switch { 6 => 0x48, 7 => 0x49, _ => 0 };
            Assert.Equal(id, room.MapAt(x + column * 16, y));
            Assert.Equal(id, room.MapAt(x + column * 16, y + 16));
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => OpenRoofPair(rematch, -1, room.SetMap));
        Assert.Throws<ArgumentOutOfRangeException>(() => OpenRoofPair(rematch, 8, room.SetMap));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FallLiftSweepAndDeathUseTheEditedRoom(bool rematch)
    {
        var room = new Room(rematch);
        var body = new MorphMothControl();
        body.Initialize((ushort)room.X, (ushort)room.Y, rematch, false);
        int floor = room.Y + 176;
        int probes = 0;
        Inputs Terrain(MorphMothControl actor)
        {
            probes++;
            return Resolve(actor, room.At);
        }
        void SignalHandler(Signal s)
        {
            if (s.Kind == Event.RoofPair)
            {
                Assert.Equal(rematch ? 1 : 0, s.Detail);
                OpenRoofPair(rematch, s.Value, room.SetMap);
            }
        }
        var tick = new Inputs { ResolveTerrain = Terrain, Frame = 1, PlayerX = (ushort)(room.X + 100) };
        void Reach(Phase phase, int limit)
        {
            for (int i = 0; i < limit && body.State != phase; i++)
                body.Advance(tick, SignalHandler);
            Assert.Equal(phase, body.State);
        }
        Reach(Phase.StartSwing, 180);
        Assert.Equal(0x16, body.WeaponDamageRow);
        body.Advance(tick with { Damage = 21 });
        Assert.Equal(5, body.WeaponDamageRow);
        Reach(Phase.Fall, 2);
        Assert.Equal(0, body.WeaponDamageRow);
        Assert.False(body.Flight);
        Reach(Phase.WaitForLift, 25);
        Assert.Equal(25, probes);
        Assert.Equal(Contact.Ground, body.LastContact);
        Assert.Equal(((floor - 1) << 8) + 64, body.Y);
        body.Advance(tick with { ThreadLength = 13 });
        Reach(Phase.OpenRoof, 128);
        Assert.Equal(25, probes);
        Reach(Phase.Split, 29);
        Assert.Equal(32, room.EditedCells);
        Reach(Phase.Flight, 125);
        Assert.True(body.Adult);
        Assert.True(body.Flight);
        Assert.Equal(0x16, body.WeaponDamageRow);
        Assert.Equal(0, body.Shape);
        body.Advance(tick with { PlayerY = (ushort)((body.Y >> 8) + 128) });
        Reach(Phase.Fold, 1);
        Assert.Equal(1, body.Shape);
        body.Advance(tick with { ScriptEnded = true });
        Assert.Equal(Phase.Dive, body.State);
        Assert.Equal(2, body.Shape);
        body.Advance(tick with { ScriptEnded = true });
        Assert.Equal(Phase.Sweep, body.State);

        var samples = new List<(int, int)>();
        tick = tick with
        {
            OnScreen = true,
            ResolveTerrain = b => Resolve(b, (x, y) =>
            {
                samples.Add((x, y));
                return room.At(x, y);
            })
        };
        Reach(Phase.StartBeam, 50);
        Assert.Equal(Contact.Right, body.LastContact);
        Assert.Equal(room.X + 112 - 27, body.X >> 8);
        Assert.Equal((body.X >> 8, (body.Y >> 8) + 48), samples[^1]);
        Reach(Phase.Unfold, 1);
        Assert.Equal(1, body.Shape);
        body.Advance(tick with { ScriptEnded = true });
        Assert.Equal(Phase.Traverse, body.State);
        Assert.Equal(0, body.Shape);
        body.Advance(tick with { Damage = 127 });
        Reach(Phase.DeathFall, 2);
        Assert.Equal(3, body.Shape);
        tick = tick with { DeathMotionEnabled = true, ResolveTerrain = Terrain };
        Reach(Phase.DeathWait, 160);
        Assert.Equal(floor - 34, body.Y >> 8);
        Assert.False(body.Flight);
    }

    [SourceFact]
    public void EveryRoofEditMatchesStageCommandPointersAndTheirMapPayloads()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        foreach (int stage in new[] { 1, 12 })
        {
            bool rematch = stage == 12;
            int commands = 0x04DE24 + rom.Number(0x04DE24 + 2 * stage, 2);
            for (int step = 0; step < 8; step++)
            {
                var expected = new List<(int, int, int)>();
                for (int side = 0; side < 2; side++)
                {
                    int point = 0x06D380 + (rematch ? 8 : 0) + side * 4;
                    int x = rom.Number(point, 2) + (side == 0 ? -16 : 16) * step;
                    int y = rom.Number(point + 2, 2);
                    int selector = rom.Number(0x06D360 + (rematch ? 16 : 0) + side * 8 + step);
                    int command = 0x040000 + rom.Number(commands + selector * 2, 2);
                    Assert.Equal(0x8501, rom.Number(command, 2));
                    int maps = command + rom.Number(command + 6, 2);
                    expected.Add((x, y, rom.Number(maps, 2)));
                    expected.Add((x, y + 16, rom.Number(maps + 2, 2)));
                }
                var actual = new List<(int, int, int)>();
                OpenRoofPair(rematch, step, (x, y, id) => actual.Add((x, y, id)));
                Assert.Equal(expected, actual);
            }
        }
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the supplied X2 image.";
        }
    }
}
