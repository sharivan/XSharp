using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static void ImportX3Idle(Probe player, ushort cursor, byte image, byte ticks, byte firingTimer)
    {
        byte[] ram = new byte[8192];
        var slot = ram.AsSpan(0x9D8);
        slot[1] = slot[3] = 2;
        slot[0x11] = 0x40;
        slot[0x13] = ticks;
        BinaryPrimitives.WriteUInt16LittleEndian(slot[0x14..], cursor);
        slot[0x17] = image;
        slot[0x27] = ram[0x1FD2] = 16;
        slot[0x50] = firingTimer;
        slot[0x6F] = 0x50;
        var movie = DemoMovieTests.SavedMovie(5, "|..|............|", ram, cx4Game: OriginalGame.X3);
        player.ApplyBizHawkPlayer(movie.BizHawk!, player.Origin);
    }

    // The five supplied X3 starts already in $00/02. Advance neutral
    // input across the next blink independently of their real inputs.
    [Theory]
    [InlineData(0xCEBD, 0, 34, 46)]
    [InlineData(0xCEBD, 0, 8, 72)]
    [InlineData(0xCEC3, 2, 5, 87)]
    [InlineData(0xCEC9, 0, 6, 138)]
    [InlineData(0xCEC9, 0, 35, 109)]
    public void X3ImportedIdleReplacesTheBootstrapTeleportRequest(ushort cursor, byte image, byte ticks, int frame)
    {
        using var sheet = X2LadderSheet();
        var player = BeginX3Beam();
        for (int step = 0; step < 31; step++)
            player.Tick(Keys.NONE, true);
        Assert.True(player.Standing);
        Assert.Equal((byte)255, player.X3MovementRequestTicks);

        var origin = player.Origin;
        ImportX3Idle(player, cursor, image, ticks, 0xFF);
        for (int elapsed = 0; elapsed <= ticks + 1; elapsed++)
        {
            if (elapsed != 0)
                player.Tick(Keys.NONE, true);
            Assert.True(player.Standing);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
            Assert.Null(player.MovementRequestPresentation);
            Assert.Null(player.X3MovementRequestTicks);
            Assert.Equal(frame + elapsed, player.CurrentAnimation.CurrentFrame);
            CheckX2StandingCell(player, sheet, "Stand", frame + elapsed);
        }
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(255, 1)]
    public void X3ImportedIdleTakesTheFiringCounterFromTheImportedSlot(byte firingTimer, int firstFrame)
    {
        using var sheet = X2LadderSheet();
        var player = BeginX3Beam();
        // Stop after idle setup, with the bootstrap's own underflow pending.
        for (int step = 0; step < 32; step++)
            player.Tick(Keys.NONE, true);
        ImportX3Idle(player, 0xCEBD, 0, 80, firingTimer);
        player.Tick(Keys.NONE, true);
        Assert.Equal(firstFrame, player.CurrentAnimation.CurrentFrame);
        player.Tick(Keys.NONE, true);
        Assert.Equal(firstFrame + 1, player.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void X3ImportedIdleLoopsAndCarriesTheLiveCellIntoPreWalk()
    {
        using var sheet = X2LadderSheet();
        var player = BeginX3Beam();
        for (int step = 0; step < 31; step++)
            player.Tick(Keys.NONE, true);
        // Tornado Fang, first direction at 181 after a full blink at 126.
        ImportX3Idle(player, 0xCEBD, 0, 34, 0xFF);
        for (int elapsed = 1; elapsed <= 180; elapsed++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Equal((46 + elapsed) % 172, player.CurrentAnimation.CurrentFrame);
        }
        var origin = player.Origin;
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new Player.X1RequestPose(0, "Stand", 0), player.MovementRequestPresentation);
        Assert.Equal((byte)25, player.X3MovementRequestTicks);
    }
}
