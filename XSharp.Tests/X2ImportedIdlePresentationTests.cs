using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0xA4D1, 0, 2, 78)]
    [InlineData(0xA4D7, 2, 5, 87)]
    public void X2ImportedIdleReplacesTheBootstrapTeleportRequest(ushort cursor, byte image, byte ticks, int frame)
    {
        using var sheet = X2LadderSheet();
        var player = BeginSpongeTeleport();
        for (int step = 0; step < 31; step++)
            player.Tick(Keys.NONE, true);

        // WaitForStand returns on the request itself, before the first
        // idle update. A normal teleport must still display its marker.
        Assert.True(player.Standing);
        Assert.Equal(new Player.X1RequestPose(62, "SpawnEnd", 7), player.MovementRequestPresentation);
        Assert.Equal((byte)255, player.X2MovementRequestTicks);

        byte[] ram = new byte[8192];
        var slot = ram.AsSpan(0x9D8);
        slot[1] = slot[3] = 2;
        slot[0x11] = 0x40;
        slot[0x13] = ticks;
        BinaryPrimitives.WriteUInt16LittleEndian(slot[0x14..], cursor);
        slot[0x17] = image;
        slot[0x27] = ram[0x1FD1] = 16;
        slot[0x6F] = 0x49;
        var movie = DemoMovieTests.SavedMovie(1, "|..|............|", ram, cx4Game: OriginalGame.X2);
        player.ApplyBizHawkPlayer(movie.BizHawk!, player.Origin);

        // The imported idle script is already live. The first input
        // spends one tick of that cell instead of restarting at $A4D1.
        for (int elapsed = 0; elapsed <= 23; elapsed++)
        {
            if (elapsed != 0)
                player.Tick(Keys.NONE, true);
            Assert.True(player.Standing);
            Assert.Null(player.MovementRequestPresentation);
            Assert.Null(player.X2MovementRequestTicks);
            Assert.Equal(frame + elapsed, player.CurrentAnimation.CurrentFrame);
            CheckX2StandingCell(player, sheet, "Stand", frame + elapsed);
        }
    }
}
