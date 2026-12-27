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
    public void X1KuwangerWallIdleAndRequestsFollowTheSavedBlinkClock()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/collision-regression.json")));
        var player = WallReplayPlayer(fixture.RootElement, 0);
        var rows = fixture.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        using var scene = OpenWallScene();
        var ram = new byte[8192];
        int idle = 0, requests = 0, dashExits = 0;
        bool wasIdle = false, wasStopping = false;
        for (int f = 0; f < rows.Length; f++)
        {
            scene.ReadExactly(ram);
            var slot = ram.AsSpan(0xBA8, 0x80);
            if (f == 0)
                player.RestoreX1StandPresentation(slot);
            else
                player.Tick((Keys)rows[f].GetProperty("input").GetInt32(), animate: true);

            if (slot[2] == 0 && slot[3] == 2)
            {
                var pose = player.X1StandPresentation;
                Assert.True(pose?.Image == slot[0x17] && pose?.Ticks == slot[0x13] &&
                    pose?.Cursor == BinaryPrimitives.ReadUInt16LittleEndian(slot[0x14..]),
                    $"Wall {f}: expected idle image {slot[0x17]:X2}, ticks {slot[0x13]}, saw {pose}.");
                idle++;
            }
            else if (wasStopping && slot[2] == 0 && slot[3] == 0)
            {
                Assert.True(player.Standing);
                Assert.Equal(slot[0x17], player.HorizontalDashPresentation?.Image);
                Assert.Null(player.X1StandPresentation);
                dashExits++;
            }
            else if (wasIdle && slot[3] == 0 && slot[2] is 2 or 4 or 6)
            {
                var pose = player.X1RequestPresentation;
                Assert.True(pose?.Image == slot[0x17],
                    $"Wall {f}: expected outgoing idle image {slot[0x17]:X2}, saw {pose}.");
                Assert.Equal("Stand", pose.Value.Sequence);
                Assert.Equal(slot[0x17] switch { 0 => 0, 1 => 80, _ => 84 }, pose.Value.Index);
                requests++;
            }
            wasIdle = slot[2] == 0 && slot[3] == 2;
            wasStopping = slot[2] == 0x20 && slot[3] == 1;
        }
        Assert.Equal(563, idle);
        Assert.Equal(10, requests);
        Assert.Equal(2, dashExits);
    }

    [Theory]
    [InlineData(0x78, 0, 1, 0, false, 1)] // First blink.
    [InlineData(0x96, 2, 1, 0, false, 1)] // Last half-closed cell.
    [InlineData(0x96, 2, 2, 0, false, 2)]
    [InlineData(0x99, 1, 1, 0, false, 0)] // Wrap to neutral.
    [InlineData(0x96, 2, 1, 3, false, 2)] // Resume the walk directly.
    [InlineData(0x96, 2, 1, 0, true, 2)]  // A prepared jump also returns early.
    public void X1KuwangerOnlyThePreWalkRequestTicksTheOutgoingIdleScript(
        byte cursorLow, byte image, byte ticks, int resume, bool jump, byte expected)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        var slot = StandSlot(false);
        slot[0x14] = cursorLow;
        slot[0x17] = image;
        slot[0x13] = ticks;
        player.RestoreX1StandPresentation(slot);
        Assert.Equal(image, player.X1StandPresentation?.Image);
        player.WalkingResumeUpdates = resume;
        player.Tick(jump ? Keys.JUMP : Keys.LEFT, animate: true);
        Assert.True(jump ? player.NormalJumping : resume > 0 ? player.WalkingOnly : player.PreWalking);
        Assert.Equal(expected, player.X1RequestPresentation?.Image);
        player.Tick(jump ? Keys.JUMP : Keys.LEFT, animate: true);
        Assert.Null(player.X1RequestPresentation);
    }

    [Fact]
    public void X1KuwangerClimbKeepsItsLastCellUntilIdleInitializes()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/iceless-ladder.json")));
        using var scene = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs/parity/iceless/native/scene.bin.gz")), CompressionMode.Decompress);
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData)cell[2].GetInt32());
        var rows = fixture.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Direction = Direction.LEFT;
        player.Origin = (FixedSingle.FromSubpixels(rows[0].GetProperty("x").GetInt32()),
            FixedSingle.FromSubpixels(rows[0].GetProperty("y").GetInt32()));
        player.ClingToLadder();

        var ram = new byte[8192];
        bool checkedRequest = false;
        for (int f = 0; f < rows.Length; f++)
        {
            scene.ReadExactly(ram);
            if (f > 0)
                player.Tick((Keys)rows[f].GetProperty("input").GetInt32(), animate: true);
            var slot = ram.AsSpan(0xBA8, 0x80);
            if (slot[2] == 0x26 && slot[3] == 1)
            {
                Assert.True(player.TopLadderClimbing);
                Assert.Equal("TopLadderClimbing", player.CurrentAnimationName);
                Assert.Equal(slot[0x17] == 0x48, player.CurrentAnimation.CurrentFrame < 4);
            }
            else if (slot[2] == 0 && slot[3] == 0)
            {
                Assert.True(player.Standing);
                Assert.False(checkedRequest);
                Assert.Equal(0x49, slot[0x17]);
                Assert.Equal(0xFF, slot[0x13]);
                Assert.Equal(new Player.X1RequestPose(slot[0x17], "TopLadderClimbing", 4), player.X1RequestPresentation);
                Assert.Null(player.X1StandPresentation);
                checkedRequest = true;
            }
            else if (checkedRequest)
            {
                Assert.Null(player.X1RequestPresentation);
                Assert.Equal(slot[0x17], player.X1StandPresentation?.Image);
                Assert.Equal(slot[0x13], player.X1StandPresentation?.Ticks);
            }
        }
        Assert.True(checkedRequest);
    }
}
