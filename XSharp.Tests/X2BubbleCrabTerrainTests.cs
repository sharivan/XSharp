using System.Runtime.CompilerServices;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Bosses.X2.BubbleCrabControl;

namespace XSharp.Tests;

public sealed class X2BubbleCrabTerrainTests
{
    private sealed class Host(Func<int, int, CollisionData> map) : IHost
    {
        public byte NextRandom() => 0;
        public Terrain Resolve(int px, int py, int x, int y, short up, bool right) =>
            BubbleCrabTerrain.Resolve(px, py, x, y, up, right, false, map);
        public bool TouchPlayer(Receiver receiver) => false;
        public Hit? ReceiveWeapon(Receiver receiver) => null;
        public void Notify(Event signal) { }
        public bool TryLinkedShot() => false;
        public void RequestSpreadShot(short horizontal, short upward) { }
        public void RequestSummon(byte pattern, byte index) { }
    }

    [Theory]
    [InlineData(false, 3840, 512, 30, 687, 128)]
    [InlineData(true, 256, 1024, 24, 1199, 160)]
    public void RoomEntryUsesTheCameraPageAndLandsBeforeWaterAffectsGravity(bool rematch,
        ushort cameraX, ushort cameraY, int moves, int landing, int fraction)
    {
        var body = Start(rematch, fractionX: 128, fractionY: 32);
        var host = new Host(Arena(rematch));
        var water = BubbleCrabWater.Start(cameraY);
        var input = new Input(cameraX, cameraY, cameraX, water.SharedWaterline, 1);
        body.Advance(input, host);
        body.Advance(input, host);
        Assert.Equal(((cameraX + 208) << 8) + 128, body.X);
        Assert.Equal(((cameraY + (rematch ? 64 : 0)) << 8) + 32, body.Y);
        for (int n = 0; n < moves; n++)
        {
            Assert.Equal(Phase.Drop, body.State);
            body.Advance(input with { Waterline = water.SharedWaterline }, host);
            water.Advance(cameraY);
        }
        Assert.Equal(Phase.Landing, body.State);
        Assert.Equal((landing << 8) + fraction, body.Y);
        for (int n = 0; n < 380 && body.State != Phase.Battle; n++)
        {
            body.Advance(input with { Waterline = water.SharedWaterline }, host);
            water.Advance(cameraY);
        }
        Assert.Equal(Phase.Battle, body.State);
        Assert.Equal(96, body.Gravity);
        Assert.True(water.SharedWaterline < landing);
        foreach (int offset in new[] { -1, 0, 1 })
        {
            var copy = BossSnapshot.Restore(body);
            copy.Advance(input with { Waterline = (ushort)(landing + offset) }, host);
            Assert.Equal(offset < 0 ? 48 : 96, (int)copy.Gravity);
        }
    }

    [Theory]
    [InlineData(false, 3840, 512, 16, 0x3B, 0x3D)]
    [InlineData(true, 256, 1024, 48, 0x3F, 0x3B)]
    public void BodyMirrorsWallOffsetsAndStopsBelowTheRematchStrip(bool rematch,
        int cameraX, int cameraY, int ceiling, int roofMaterial, int doorMaterial)
    {
        var map = Arena(rematch);
        int x = cameraX + 128, y = cameraY + 144, top = cameraY + ceiling;
        Assert.Equal(roofMaterial, (int)map(x, top - 1));
        Assert.Equal(doorMaterial, (int)map(cameraX, y));
        Assert.Equal(CollisionData.NONE, map(x, top));
        foreach (bool right in new[] { false, true })
        {
            int Offset(int n) => (n << 8) + 79;
            Terrain Test(int px, int py, int dx, short up, bool flight = true) =>
                BubbleCrabTerrain.Resolve(Offset(px) - dx, Offset(py) + up, Offset(px), Offset(py),
                    up, right, flight, map);
            int left = cameraX + 32 - (right ? 2 : -2);
            int edge = cameraX + 223 - (right ? 2 : -2);
            Assert.Equal(new Terrain(Offset(left), Offset(y), 2), Test(left - 1, y, -512, 0));
            Assert.Equal(new Terrain(Offset(edge), Offset(y), 1), Test(edge + 1, y, 512, 0));
            Assert.Equal(new Terrain(Offset(x), Offset(top + 16), 8), Test(x, top + 15, 0, 512));
            Assert.Equal(0, Test(x, top + 16, 0, 512).Contacts);
            Assert.Equal(0, Test(x, cameraY + 172, 0, -32).Contacts);
            Assert.Equal(new Terrain(Offset(x), Offset(cameraY + 175), 4),
                Test(x, cameraY + 172, 0, -32, false));
            Assert.Equal(new Terrain(Offset(edge), Offset(cameraY + 175), 5),
                Test(edge + 1, cameraY + 176, 512, -256));
        }
    }

    [Fact]
    public void ChildCornerKeepsBothContactsAndFractions()
    {
        var hit = BubbleCrabTerrain.ResolveProjectile((95 << 8) + 9, (124 << 8) + 31,
            -512, -256, new Box(-4, -4, 8, 8), 2, true,
            (x, y) => x < 96 || y >= 128 ? CollisionData.SOLID : CollisionData.NONE);
        Assert.Equal(new Terrain((100 << 8) + 9, (123 << 8) + 31, 6), hit);
    }

    private static Func<int, int, CollisionData> Arena(bool rematch, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!, "..",
            "XSharp.LevelSandbox", "Assets", "Levels", "X2", rematch ? "12.xlevel" : "03.xlevel"));
        var data = LevelPackage.Read(stream).Entries;
        var layout = data["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = data["scenes/scenes.json"];
        var blocks = data["blocks/blocks.json"];
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        var placement = data["events/native.json"][rematch ? 7 : 155];
        Assert.Equal(0x1E, placement.GetProperty("id").GetInt32());
        Assert.Equal(rematch ? 384 : 3968, placement.GetProperty("x").GetInt32());
        Assert.Equal(rematch ? 1175 : 663, placement.GetProperty("y").GetInt32());
        return (x, y) =>
        {
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            return (CollisionData)maps[map].GetProperty("collision").GetByte();
        };
    }
}
