using System.Runtime.CompilerServices;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X2.MagnaCentipedeContact;

namespace XSharp.Tests;

public sealed class X2MagnaCentipedeContactTests
{
    [Theory]
    [InlineData(false, 7424, 1328, 1488, 0x3D)]
    [InlineData(true, 512, 1040, 1232, 0x3B)]
    public void ArenaEdgesIncludeDoorCeilingAndFloorProbe(bool rematch, int left, int roof, int floor, int door)
    {
        var arena = Arena(rematch);
        Assert.Equal(door, (int)arena(left, floor - 32));
        Result Probe(int x, int y, int dx, int dy, bool flight = false)
        {
            var body = new MagnaCentipedeControl();
            body.Begin(left + x, y, rematch ? 12 : 5, false);
            return Resolve(body, body.X256 - dx * 256, body.Y256 - dy * 256, arena, flight);
        }
        Assert.Equal((left + 51) << 8, Probe(50, floor - 32, -1, 0).X256);
        Assert.Equal((left + 204) << 8, Probe(205, floor - 32, 1, 0).X256);
        var ceiling = Probe(128, roof + 19, 0, -1);
        Assert.True(ceiling.Ceiling);
        Assert.Equal((roof + 20) << 8, ceiling.Y256);
        Assert.False(Probe(128, roof + 20, 0, -1).Ceiling);
        Assert.False(Probe(128, floor - 25, 0, 1).Ground);
        Assert.False(Probe(128, floor - 24, 0, 1, true).Ground);
        var ground = Probe(128, floor - 24, 0, 1);
        Assert.True(ground.Ground);
        Assert.Equal((floor - 21) << 8, ground.Y256);
    }

    [Fact]
    public void HurtStillAcceptsTwoWeaponsAndReflectsOne()
    {
        for (int column = 0; column < ColumnCount; column++)
            Assert.Equal(column switch { 4 => 8, 7 => Reflect, 29 => 1, _ => 0 }, (int)Response(5, column));
        Assert.Equal(2, Response(6, 0x1B));
        Assert.Equal(4, Response(6, 0x20));
        Assert.Equal(0, Response(6, -1));
        Assert.Equal(0, Response(6, ColumnCount));
    }

    [SourceFact]
    public void ReceiverRowsBodyAndProjectileDescriptorsAndFanMatchUsaSource()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        foreach (int row in new[] { 5, 6 })
        {
            int table = 0x06F3A4 + rom.Number(0x06F3A4 + 2 * row, 2);
            for (int i = 0; i < ColumnCount; i++)
                Assert.Equal(rom.Number(table + i), (int)Response(row, i));
        }
        Assert.Equal(rom.Number(0x06CECA) * 2, Hitbox.Width.Floor());
        Assert.Equal(rom.Number(0x06CECB) * 2, Hitbox.Height.Floor());
        Assert.Equal(rom.Number(0x06CECF) * 2, CollisionBox.Width.Floor());
        Assert.Equal(rom.Number(0x06CED0) * 2, CollisionBox.Height.Floor());
        Assert.Equal(5, rom.Number(0x06CED1));
        Assert.Equal(0x0404, rom.Number(0x06E04B, 2));
        for (int flips = 0; flips < 4; flips++)
            for (int role = 0; role < 3; role++)
            {
                bool right = (flips & 1) != 0, inverted = (flips & 2) != 0;
                var shot = MagnaCentipedeProjectile.Create(128, 128, role, right, inverted);
                int dx = unchecked((sbyte)rom.Number(0x06E04D + 2 * role));
                int dy = unchecked((sbyte)rom.Number(0x06E04E + 2 * role));
                Assert.Equal(128 + (right ? -dx : dx), shot.X256 >> 8);
                Assert.Equal(128 + (inverted ? -dy : dy), shot.Y256 >> 8);
                Assert.Equal(rom.Number(0x06E053 + flips * 6 + 2 * role, 2), shot.Angle);
            }
    }

    private static Func<int, int, CollisionData> Arena(bool rematch, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!, "..",
            "XSharp.LevelSandbox", "Assets", "Levels", "X2", rematch ? "12.xlevel" : "05.xlevel"));
        var data = LevelPackage.Read(stream).Entries;
        var layout = data["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = data["scenes/scenes.json"];
        var blocks = data["blocks/blocks.json"];
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        var placement = data["events/native.json"][rematch ? 18 : 118];
        Assert.Equal(0x34, placement.GetProperty("id").GetInt32());
        Assert.Equal(rematch ? 704 : 7616, placement.GetProperty("x").GetInt32());
        Assert.Equal(rematch ? 1210 : 1466, placement.GetProperty("y").GetInt32());
        return (x, y) =>
        {
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            return (CollisionData)maps[map].GetProperty("collision").GetByte();
        };
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 image.";
        }
    }
}
