using System.Runtime.CompilerServices;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X2.WheelGatorContact;
using static XSharp.Bosses.X2.WheelGatorControl;
using static XSharp.Bosses.X2.WheelGatorTerrain;
using Shape = XSharp.Bosses.X2.WheelGatorShape;

namespace XSharp.Tests;

public sealed class X2WheelGatorContactTests
{
    private static readonly Input Room = new(0, 0, 128, 120, RoomReady: true);

    [Fact]
    public void ChainAndFlashCanOverrideTheGuardReceiver()
    {
        Assert.Equal(3, Response(15, 0x0C));
        Assert.Equal(5, Response(16, 0x0C));
        Assert.Equal(5, Response(15, 0x15));
        Assert.Equal(5, Response(16, 0x15));
        Assert.Equal(1, Response(15, 1));
        Assert.Equal(Reflect, Response(16, 1));
        Assert.Equal(0, Response(5, 1));
        Assert.Equal(8, Response(5, 4));
        Assert.Equal(1, Response(5, 29));
        Assert.Equal(Reflect, Response(5, 7));
        Assert.Equal(0, Response(15, -1));
        Assert.Equal(0, Response(16, ColumnCount));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void InterceptionChecksTheNewFacingAndDelaysTheDigestBox(int sign)
    {
        var body = new WheelGatorControl();
        for (int i = 0; i < 500 && body.Current != Phase.Decide; i++)
            body.Advance(Room, () => 0);
        Assert.Equal(Phase.Decide, body.Current);
        Assert.Equal(Shape.Jump, body.Shape); // Landing has not reset +$20 yet.
        var toward = Room with { PlayerX = body.X + sign * 40, ForceGuard = true };
        body.Advance(toward, () => 0);
        Assert.Equal(Phase.Guard, body.Current);
        for (int i = 0; i < 54; i++) body.Advance(toward, () => 0);
        Assert.Equal((Phase.Intercept, Shape.Normal), (body.Current, body.Shape));
        body.Advance(toward, () => 0);
        Assert.Equal(Shape.Guard, body.Shape);
        Box Shot(int dx) => UnitAt(body.X + sign * dx, body.Y);
        Assert.True(CanIntercept(body, Shot(44)));
        Assert.False(CanIntercept(body, Shot(45)));
        Assert.False(CanIntercept(body, Shot(-38)));
        Assert.False(CanIntercept(body, Box.EMPTY_BOX));

        body.Advance(toward with { InterceptedWeapon = 0 }, () => 0);
        Assert.Equal((Phase.Swallow, Shape.Guard), (body.Current, body.Shape));
        var restored = BossSnapshot.Restore(body);
        restored.Advance(toward, () => 0);
        Assert.Equal(Shape.Digest, restored.Shape);
        restored.Advance(toward with { ResolvedHit = new Hit(12, 5, true) }, () => 0);
        Assert.Equal((Phase.Recoil, Shape.Digest), (restored.Current, restored.Shape));
    }

    [Fact]
    public void CaptureIsATemporaryProbeAboveTheBodyAndIncludesExactEdgeContact()
    {
        var body = new WheelGatorControl();
        for (int i = 0; i < 500 && body.Current != Phase.Rise; i++)
            body.Advance(Room, () => 0);
        Assert.Equal(Phase.Rise, body.Current);
        Assert.True(CanCapture(body, UnitAt(body.X - 11, body.Y - 33)));
        Assert.False(CanCapture(body, UnitAt(body.X - 12, body.Y - 33)));
        Assert.False(CanCapture(body, UnitAt(body.X - 11, body.Y - 34)));
        Assert.False(CanCapture(body, UnitAt(body.X, body.Y)));
        Assert.Equal(Shape.Jump, body.Shape);
        Assert.Equal(new Vector(0, 14), Hitbox(body).Center);
        Assert.Equal(2, CollisionBox(body).Width.Floor());
    }

    private static Box UnitAt(int x, int y) => new(new Vector(x, y), new Vector(-1, -1), new Vector(1, 1));

    [Theory]
    [InlineData(false, 3840, 0x3D)]
    [InlineData(true, 768, 0x3B)]
    public void BothRoomsHaveAnOpenBottomAndDrillSensesTheWallAtThirtySevenPixels(bool rematch, int left, int door)
    {
        var materialAt = RoomTiles(rematch);
        Assert.Equal(0, DrillTile(left + 53, 1384, false, materialAt));
        Assert.Equal(door, (int)DrillTile(left + 52, 1384, false, materialAt));
        Assert.Equal(0, DrillTile(left + 202, 1384, true, materialAt));
        Assert.Equal(0x3B, DrillTile(left + 203, 1384, true, materialAt));
        Assert.Equal(0x3E, DrillTile(left + 203, 1384, true, (_, _) => (CollisionData)0x3E));
        Assert.Equal(0x3B, DrillTile(left + 52, 1408, false, materialAt));

        WheelGatorTerrain.Result Probe(Shape shape, int x, int y, int dx = 0) =>
            Resolve(shape, ((left + x) << 8) + 17, (y << 8) + 31, dx << 8, -256, materialAt);
        var wall = Probe(Shape.Normal, 37, 1384, -1);
        Assert.True(wall.Wall);
        Assert.Equal(((left + 38) << 8) + 17, wall.X256);
        Assert.False(Probe(Shape.Jump, 37, 1384, -1).Wall);
        Assert.Equal(((left + 17) << 8) + 17, Probe(Shape.Jump, 16, 1384, -1).X256);
        Assert.Equal(((left + 217) << 8) + 17, Probe(Shape.Drill, 218, 1384, 1).X256);
        Assert.False(Probe(Shape.Normal, 184, 1465).Ground);
        var floor = Resolve(Shape.Normal, 128 << 8, (150 << 8) + 31, 0, -256,
            (_, y) => y >= 176 ? (CollisionData)0x3B : CollisionData.NONE);
        Assert.True(floor.Ground);
        Assert.Equal((153 << 8) + 31, floor.Y256);
    }

    [SourceFact]
    public void AllDamageColumnsAndCollisionDescriptorsMatchTheSuppliedUsaImage()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        foreach (int row in new[] { 5, 15, 16 })
        {
            int table = 0x06F3A4 + rom.Number(0x06F3A4 + 2 * row, 2);
            for (int column = 0; column < ColumnCount; column++)
                Assert.Equal(rom.Number(table + column), (int)Response(row, column));
        }

        Verify(0x06D390, Shape.Normal);
        Verify(0x06D39A, Shape.Jump, Capture);
        Verify(0x06D3A4, Shape.Jump);
        Verify(0x06D3AE, Shape.Drill);
        Verify(0x06D3B8, Shape.Guard);
        Verify(0x06D3C2, Shape.Digest);

        void Verify(int address, Shape shape, Box? temporary = null)
        {
            var box = temporary ?? Hitbox(shape);
            Assert.Equal(unchecked((sbyte)rom.Number(address)), box.Center.X.Floor());
            Assert.Equal(unchecked((sbyte)rom.Number(address + 1)), box.Center.Y.Floor());
            Assert.Equal(2 * rom.Number(address + 2), box.Width.Floor());
            Assert.Equal(2 * rom.Number(address + 3), box.Height.Floor());
            Assert.Equal(0, rom.Number(address + 5, 2));
            Assert.Equal(rom.Number(address + 7), RadiusX(shape));
            Assert.Equal(RadiusY, rom.Number(address + 8));
            Assert.Equal(rom.Number(address + 9), Inset(shape));
        }
    }

    private static Func<int, int, CollisionData> RoomTiles(bool rematch, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!, "..",
            "XSharp.LevelSandbox", "Assets", "Levels", "X2", rematch ? "12.xlevel" : "08.xlevel"));
        var data = LevelPackage.Read(stream).Entries;
        var layout = data["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = data["scenes/scenes.json"];
        var blocks = data["blocks/blocks.json"];
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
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
