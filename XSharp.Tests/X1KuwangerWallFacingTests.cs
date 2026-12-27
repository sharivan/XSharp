using System.Buffers.Binary;
using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1KuwangerWallKicksKeepTheSlideSideAndSteerOnTheFirstFreeRiseUpdate()
    {
        // The ceiling fixture contains every wall cell plus the tiles above
        // it. Run continuously from the earlier clip through the next kicks.
        using var wall = JsonDocument.Parse(File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/iceless-wall.json")));
        using var ceiling = JsonDocument.Parse(File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/iceless-ceiling.json")));
        foreach (var cell in ceiling.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData)cell[2].GetInt32());

        int start = wall.RootElement.GetProperty("frames")[0].GetProperty("frame").GetInt32();
        var endRows = ceiling.RootElement.GetProperty("frames");
        int end = endRows[endRows.GetArrayLength() - 1].GetProperty("frame").GetInt32();
        var shift = ceiling.RootElement.GetProperty("translation");
        using var scene = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs/parity/iceless/native/scene.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i <= start; i++)
            scene.ReadExactly(ram);

        FixedSingle Coordinate(int address, int axis) => FixedSingle.FromSubpixels(
            (BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 1)) - shift[axis].GetInt32()) * 256 + ram[address]);
        FixedSingle Speed(int address) => FixedSingle.FromSubpixels(BinaryPrimitives.ReadInt16LittleEndian(ram.AsSpan(address)));
        Direction Facing(int address) => (ram[address] & 0x40) != 0 ? Direction.RIGHT : Direction.LEFT;
        Keys Held() => ((ram[0xBDF] & 2) != 0 ? Keys.LEFT : Keys.NONE) |
            ((ram[0xBDF] & 1) != 0 ? Keys.RIGHT : Keys.NONE) |
            ((ram[0xBDF] & 128) != 0 ? Keys.JUMP : Keys.NONE) |
            ((ram[0xBDE] & 128) != 0 ? Keys.DASH : Keys.NONE);

        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (Coordinate(0xBAC, 0), Coordinate(0xBAF, 1));
        player.AscendingJump(9);
        player.Direction = Facing(0xBB9);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Velocity = (Speed(0xBC2), -Speed(0xBC4));
        player.PushKeys(Held());
        player.PushKeys(Held());

        int slides = 0, kicks = 0;
        for (int frame = start + 1; frame <= end; frame++)
        {
            scene.ReadExactly(ram);
            player.Tick(Held());
            Assert.Equal((frame, Coordinate(0xBAC, 0), Coordinate(0xBAF, 1)), (frame, player.Origin.X, player.Origin.Y));
            Assert.Equal((frame, Speed(0xBC2), -Speed(0xBC4)), (frame, player.ControllerVelocity.X, player.ControllerVelocity.Y));
            Assert.Equal((frame, Facing(0xBB9)), (frame, player.X1WallFacing ?? player.Direction));
            Assert.Equal(ram[0xC17] == 0, player.Shooting);
            if (ram[0xBAA] == 0x10 && ram[0xBAB] == 0)
                kicks++;
            if (ram[0xBAA] == 0x12 && ram[0xBAB] == 2 || ram[0xBAA] == 0x10 && ram[0xBAB] == 0 && ram[0xBBF] == 0x28)
            {
                Assert.NotNull(player.X1WallFacing);
                Assert.Equal(Facing(ram[0xBAA] == 0x10 ? 0xBF7 : 0xBF6), player.WallSlideDirection);
                slides++;
            }
            else
                Assert.Null(player.X1WallFacing);
        }
        Assert.Equal(6, slides);
        Assert.Equal(4, kicks);
    }
}
