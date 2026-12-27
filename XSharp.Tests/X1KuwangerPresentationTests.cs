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
    public void X1KuwangerWallImportRestoresBothVerticalPairsBeforeTheFirstFollow()
    {
        // Warm-up leaves the camera tracking the checkpoint's limits.
        // A movie start can already be in a different vertical region.
        PinnedX1Player(240);
        using var scene = OpenWallScene();
        var ram = new byte[8192];
        scene.ReadExactly(ram);
        int Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));

        var camera = engine.Camera;
        Assert.Equal(2, ram[0x1E49]);
        Assert.NotEqual((FixedSingle)Word(0x1E5A), camera.FollowSnapshot.Top);
        var y = engine.RestoreX1CameraState(ram, Word(0x1E4D), Word(0x1E50), Word(0xBAD));
        Assert.Equal(Word(0x1E50), y);
        Assert.Equal((FixedSingle)Word(0x1E68), engine.CameraConstraintsBox.Top);
        Assert.Equal(Word(0x1E6E) + camera.Height, engine.CameraConstraintsBox.Bottom);

        // X1 $80:E134/E160 clamps against +$14/+$12. +$26/+$20
        // are the requested limits, independently saved and restored.
        var follow = camera.FollowSnapshot;
        Assert.Equal((FixedSingle)Word(0x1E5A), follow.Top);
        Assert.Equal(Word(0x1E5C) + camera.Height, follow.Bottom);
        Assert.Equal((FixedSingle)Word(0x1E68), follow.RequestedTop);
        Assert.Equal(Word(0x1E6E) + camera.Height, follow.RequestedBottom);
    }

    [Fact]
    public void X1KuwangerWallIdleAndRequestsFollowTheSavedBlinkClock()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/collision-regression.json")));
        var player = WallReplayPlayer(fixture.RootElement, 0);
        var rows = fixture.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        using var scene = OpenWallScene();
        var ram = new byte[8192];
        int idle = 0, requests = 0, dashExits = 0, dash = 0, preWalk = 0, walkRequests = 0;
        int dashControls = 0;
        bool wasIdle = false, wasStopping = false;
        for (int f = 0; f < rows.Length; f++)
        {
            scene.ReadExactly(ram);
            var slot = ram.AsSpan(0xBA8, 0x80);
            if (f == 0)
                player.RestoreX1StandPresentation(slot);
            else
                player.Tick((Keys)rows[f].GetProperty("input").GetInt32(), animate: true);

            var timers = player.X1MovementClocks;
            Assert.Equal((int)slot[0x4F], timers?.WalkingResume);
            Assert.Equal(slot[2] == 0x14 && slot[3] == 2 ? (int?)slot[0x52] : null, timers?.DashTimer);
            bool activeCountdown = slot[2] == 2 && slot[3] == 2 || slot[2] == 0x20 && slot[3] == 1;
            Assert.Equal(activeCountdown ? (int?)slot[0x4E] : null, timers?.ActionTimer);
            if (slot[2] is 0x14 or 0x20)
            {
                Assert.Equal((slot[0x11] & 64) != 0 ? Direction.RIGHT : Direction.LEFT, player.Direction);
                Assert.Equal(slot[0x6F] == 0, player.Shooting);
                dashControls++;
            }
            int cursor = BinaryPrimitives.ReadUInt16LittleEndian(slot[0x14..]);
            if (cursor is >= 0xA4BB and <= 0xA4CC)
            {
                var pose = player.HorizontalDashPresentation;
                Assert.True(pose?.Image == slot[0x17] && pose?.Ticks == slot[0x13],
                    $"Wall {f}: expected dash {slot[0x17]:X2}/{slot[0x13]}, saw {pose}.");
                dash++;
            }
            if (slot[2] == 2 && slot[3] == 2)
            {
                Assert.Equal(slot[0x13], player.X1PreWalkTicks);
                preWalk++;
            }
            if (slot[3] == 0 && slot[0x17] is 0x51 or >= 3 and <= 0x16)
            {
                Assert.True(player.X1RequestPresentation?.Image == slot[0x17] &&
                    player.X1MovementRequestTicks == slot[0x13],
                    $"Wall {f}: expected walk request {slot[0x17]:X2}/{slot[0x13]}, saw {player.X1RequestPresentation}/{player.X1MovementRequestTicks}.");
                walkRequests++;
            }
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
                Assert.Equal(slot[0x13], player.X1MovementRequestTicks);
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
        Assert.Equal(43, dash);
        Assert.Equal(39, dashControls);
        Assert.Equal(32, preWalk);
        Assert.Equal(17, walkRequests);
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
            AppContext.BaseDirectory, "Fixtures/X1/iceless-walking.json")));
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
            if (f == 0)
                player.RestoreX1LadderPresentation(slot);
            if (slot[2] == 0x2A || slot[2] == 0x26 && slot[3] == 0)
            {
                Assert.Equal("LadderMoving", player.CurrentAnimationName);
                Assert.False(player.CurrentAnimation.Animating);
                Assert.Equal(8 - slot[0x13], player.CurrentAnimation.CurrentFrame);
                Assert.Null(player.X1LadderClockOverride);
            }
            else if (slot[2] == 0x26 && slot[3] == 1)
            {
                Assert.True(player.TopLadderClimbing);
                Assert.Equal((int)slot[0x4E], player.X1MovementClocks?.ActionTimer);
                Assert.Equal("TopLadderClimbing", player.CurrentAnimationName);
                Assert.Equal(slot[0x17] == 0x48, player.CurrentAnimation.CurrentFrame < 4);
                Assert.Equal((int)slot[0x13], player.X1LadderClockOverride ?? 4 - player.CurrentAnimation.CurrentFrame % 4);
            }
            else if (slot[2] == 0 && slot[3] == 0)
            {
                Assert.True(player.Standing);
                Assert.False(checkedRequest);
                Assert.Equal(0x49, slot[0x17]);
                Assert.Equal(0xFF, slot[0x13]);
                Assert.Equal(new Player.X1RequestPose(slot[0x17], "TopLadderClimbing", 4), player.X1RequestPresentation);
                Assert.Null(player.X1StandPresentation);
                Assert.Equal(slot[0x13], player.X1MovementRequestTicks);
                checkedRequest = true;
            }
            else if (slot[3] == 0)
            {
                Assert.Equal(slot[0x17], player.X1RequestPresentation?.Image);
                Assert.Equal(slot[0x13], player.X1MovementRequestTicks);
            }
            else if (slot[2] == 2)
                Assert.Equal(slot[0x13], player.X1PreWalkTicks);
            else if (slot[2] == 4)
                Assert.Equal(slot[0x13], player.WalkingPresentationTicks);
            else if (checkedRequest)
            {
                Assert.Null(player.X1RequestPresentation);
                Assert.Equal(slot[0x17], player.X1StandPresentation?.Image);
                Assert.Equal(slot[0x13], player.X1StandPresentation?.Ticks);
            }
        }
        Assert.True(checkedRequest);
    }

    [Fact]
    public void X1KuwangerWalkingReleaseAndDirectResumeReturnBeforeTheOutgoingCellTicks()
    {
        // $AF:A3A7 -> $81:95D6 retains walking. Direct walk after six
        // idle updates exits with the full remaining $AF:A378 countdown.
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict, Keys.RIGHT);
        player.Walk(Direction.RIGHT);
        var slot = StandSlot(false);
        slot[2] = 4;
        slot[0x0F] = 3;
        slot[0x13] = 2;
        slot[0x6F] = 0x22;
        player.RestoreWalkingPresentation(slot);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(new Player.X1RequestPose(6, "Walking", 6), player.X1RequestPresentation);
        Assert.Equal((byte)2, player.X1MovementRequestTicks);
        for (int i = 0; i < 6; i++)
            player.Tick(Keys.NONE, animate: true);
        Assert.Equal((byte)74, player.X1StandPresentation?.Ticks);
        player.WalkingResumeUpdates = 3;
        player.Tick(Keys.RIGHT, animate: true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(new Player.X1RequestPose(0, "Stand", 0), player.X1RequestPresentation);
        Assert.Equal((byte)74, player.X1MovementRequestTicks);
        player.Tick(Keys.RIGHT, animate: true);
        Assert.Null(player.X1MovementRequestTicks);
    }

    [Theory]
    [InlineData(0xA329, 0x47, 6, 2)]
    [InlineData(0xA32C, 0x46, 3, 8)]
    [InlineData(0xA32F, 0x45, 1, 13)]
    [InlineData(0xA332, 0x44, 8, 14)]
    [InlineData(0xA335, 0x45, 1, 24)]
    [InlineData(0xA338, 0x46, 1, 27)]
    [InlineData(0xA329, 0x46, 6, -1)]
    [InlineData(0xA329, 0x47, 9, -1)]
    [InlineData(0xA32A, 0x47, 7, -1)]
    [InlineData(0xA338, 0x46, 0, -1)]
    public void X1KuwangerSavedLadderBindsOnlyAValidScriptCell(ushort cursor, byte image, byte ticks, int expected)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.ClingToLadder();
        var slot = new byte[128];
        slot[1] = 2;
        slot[2] = 0x2A;
        slot[3] = 1;
        slot[0x13] = ticks;
        BinaryPrimitives.WriteUInt16LittleEndian(slot.AsSpan(0x14), cursor);
        slot[0x17] = image;
        slot[0x6F] = 0x22;

        Assert.Equal(expected, Player.X1LadderFrame(slot));
        // The test sheet contains only four ladder frames.
        if (expected >= 4)
            return;
        player.RestoreX1LadderPresentation(slot);
        Assert.Equal(expected < 0, player.CurrentAnimation.Animating);
        Assert.Equal(System.Math.Max(0, expected), player.CurrentAnimation.CurrentFrame);
    }
}
