using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PenguinSpawnEndRetainsItsTerminalImageUntilTheFirstIdleDispatch(bool restore)
    {
        using var trace = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-begin", "native", "scene.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int frame = 0; frame <= 157; frame++)
            trace.ReadExactly(ram);
        Assert.Equal((0x22, 4, 0x3E), ((int)ram[0xBAA], (int)ram[0xBAB], (int)ram[0xBBF]));
        trace.ReadExactly(ram);
        Assert.Equal((0, 0, 0x3E), ((int)ram[0xBAA], (int)ram[0xBAB], (int)ram[0xBBF]));

        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.WalkingResumeUpdates = 0;
        if (restore)
        {
            player.Tick(Keys.NONE, true);
            player.RestoreX1StandPresentation(ram.AsSpan(0xBA8, 0x80));
        }
        else
        {
            player.SetFiringPose(PlayerState.SPAWN_END, Direction.RIGHT, 0);
            player.SetStandState(Direction.RIGHT);
        }
        Assert.Null(player.X1StandPresentation);
        Assert.Equal(new Player.X1RequestPose(ram[0xBBF], "SpawnEnd", 7), player.X1RequestPresentation);

        trace.ReadExactly(ram);
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        Assert.Equal(new Player.X1RequestPose(ram[0xBBF], "Stand", 0), player.X1RequestPresentation);
    }
}
