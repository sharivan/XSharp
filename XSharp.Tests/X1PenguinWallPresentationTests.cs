using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(1022, 1028, 2560, 1024, true)]
    [InlineData(1489, 1494, 2432, 736, false)]
    public void PenguinCaveFallSlideAndKickUseTheRecordedImagesWithoutMovingTheImpulse(
        int start, int kick, int left, int top, bool slide)
    {
        // X1/08 foreground corners at (2704,1248) and (2576,960), translated by whole tiles.
        // The first release steers left into a slide. The second falls straight
        // down, then requests a kick without changing the incoming fall cell.
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((144, 224), CollisionData.SLOPE_12_16);
        layout.AddMap((144, 240), CollisionData.DOWN_SLOPE_BASE);
        using var trace = new GZipStream(File.OpenRead(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/X1/penguin-cave.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int frame = 0; frame <= start; frame++)
            trace.ReadExactly(ram);

        FixedSingle Position(int offset, int translation) => FixedSingle.FromSubpixels(
            (BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(offset + 1)) - translation) * 256 + ram[offset]);
        FixedSingle Speed(int offset) => FixedSingle.FromSubpixels(BinaryPrimitives.ReadInt16LittleEndian(ram.AsSpan(offset)));
        // Both openings already hold the shot button in phase 4. Reuse the
        // headless charge sheets, then restore the original X1 weapon clock.
        var player = PrepareNativeChargeHost();
        engine.PlayerBuster = BusterProfile.X1Strict;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManXStrict);
        Assert.Equal(4, ram[0xC00]);
        player.RestoreX1BusterCharge(new(ram[0xBFF], ram[0xC00], ram[0xC03], ram[0xC02], ram[0xC2A], true),
            Player.MovieChargePalette(OriginalGame.X1, ram));
        player.AscendingJump(20);
        player.Direction = slide ? Direction.LEFT : Direction.RIGHT;
        player.ClearFloorContact();
        player.Origin = (Position(0xBAC, left), Position(0xBAF, top));
        player.SetAirSpeed(player.Physics.WalkingSpeed);
        player.Velocity = (Speed(0xBC2), -Speed(0xBC4));
        var held = slide ? Keys.LEFT | Keys.SHOT : Keys.SHOT;
        player.PushKeys(held | Keys.JUMP);
        player.PushKeys(held | Keys.JUMP);

        for (int frame = start + 1; frame <= kick + 12; frame++)
        {
            trace.ReadExactly(ram);
            if (!slide && frame == kick + 6)
                held |= Keys.LEFT;
            player.Tick(frame < kick ? held : held | Keys.JUMP, animate: true);
            Assert.Equal(ram[0xBFF], player.X1BusterChargeState.Countdown);
            Assert.Equal(ram[0xC00], player.X1BusterChargeState.Phase);
            Assert.Equal((frame, Position(0xBAC, left), Position(0xBAF, top)),
                (frame, player.Origin.X, player.Origin.Y));
            Assert.Equal((frame, Speed(0xBC2), -Speed(0xBC4)),
                (frame, player.Velocity.X, player.Velocity.Y));
            Assert.Equal((ram[0xBB9] & 0x40) != 0 ? Direction.RIGHT : Direction.LEFT, player.Direction);
            if (frame >= kick)
                Assert.Equal((int)ram[0xBF7], player.WalkingResumeUpdatesRemaining);
            Assert.Equal(ram[0xBAA] == 0x10, player.WallJumping);
            Assert.Equal(ram[0xBAA] == 0x10, player.State == PlayerState.WALL_JUMP);
            Assert.Equal(ram[0xBAA] == 0x10 ? (byte?)ram[0xBAB] : null, player.X1WallKickSubstate);
            Assert.Equal(ram[0xBAA] == 0x12, player.WallSliding);
            Assert.Equal(ram[0xBAA] == 0x08, player.Falling);
            var request = player.X1RequestPresentation ?? player.X1WallSlidePresentation;
            var air = player.X1AirPresentation;
            Assert.Equal((byte?)(ram[0xBBF] & 127), request?.Image ?? air?.Image);
            if (ram[0xBAA] == 0x08 || ram[0xBAA] == 0x10 && (!slide || ram[0xBAB] != 0))
                Assert.Equal((byte?)ram[0xBBB], air?.Ticks);
        }
    }

    [Theory]
    [InlineData("cave", 6, 1)]
    [InlineData("post-capsule", 1, 0)]
    [InlineData("ride-armor", 1, 0)]
    public void PenguinWallKickCellsFollowTheNativeAnimationCursor(string clip, int kicks, int firingCells)
    {
        using var trace = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-" + clip, "native", "scene.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        int previous = -1, age = 0, requests = 0, cells = 0, firing = 0;
        while (trace.Read(ram, 0, 1) == 1)
        {
            trace.ReadExactly(ram.AsSpan(1));
            if (previous == ram[0xB9C])
                continue;
            previous = ram[0xB9C];
            if (ram[0xBAA] != 0x10)
            {
                age = 0;
                continue;
            }
            if (ram[0xBAB] == 0)
            {
                requests++;
                age = 1;
                continue;
            }
            Assert.InRange(++age, 2, 13);
            Assert.Equal(age < 6 ? 2 : 4, ram[0xBAB]);
            int cursor = BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBBC));
            // Firing can start during the motion window, keeping the current timer.
            bool shooting = cursor is 0xA4A8 or 0xA4AB;
            Assert.Equal((shooting ? 0xA4A8 : 0xA495) + (age >= 5 ? 3 : 0), cursor);
            var pose = Player.WallKickPose(age, shooting);
            Assert.Equal(ram[0xBBF] & 127, pose.Image);
            Assert.Equal(ram[0xBBB], pose.Ticks);
            if (shooting)
                firing++;
            cells++;
        }
        Assert.Equal((kicks, 12 * kicks, firingCells), (requests, cells, firing));
    }
}
