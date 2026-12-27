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
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1KuwangerLandingUsesTheNativeCountdownWithOrWithoutAtlasTicks(bool animate)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/iceless-landing.json")));
        using var scene = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs/parity/iceless/native/scene.bin.gz")), CompressionMode.Decompress);
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData)cell[2].GetInt32());
        var rows = fixture.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        FixedSingle Initial(string axis) => FixedSingle.FromSubpixels(rows[0].GetProperty(axis).GetInt32());
        player.Origin = (Initial("x"), Initial("y"));
        player.Fall();
        player.Velocity = (Initial("vx"), -Initial("vy"));
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        var ram = new byte[8192];
        for (int i = 0; i < rows[0].GetProperty("frame").GetInt32(); ++i)
            scene.ReadExactly(ram);

        int landings = 0;
        for (int i = 0; i < rows.Length; ++i)
        {
            scene.ReadExactly(ram);
            if (i > 0)
                player.Tick((Keys)rows[i].GetProperty("input").GetInt32(), animate);
            var slot = ram.AsSpan(0xBA8, 0x80);
            if (slot[2] == 0x0A)
            {
                Assert.True(player.Landing);
                Assert.Equal(slot[0x4E], player.LandingUpdatesRemaining);
                Assert.Equal((int)slot[0x4E], player.X1MovementClocks?.ActionTimer);
                var expected = new Player.X1LandingPose(slot[0x17], slot[0x13], "Landing",
                    slot[0x17] == 0x1C ? 0 : 2, BinaryPrimitives.ReadUInt16LittleEndian(slot[0x14..]));
                Assert.Equal(expected, player.X1LandingPresentation);
                landings++;
            }
            else
            {
                Assert.Null(player.X1LandingPresentation);
                if (slot[2] == 0 && slot[3] == 0)
                {
                    Assert.Equal(new Player.X1RequestPose(slot[0x17], "Landing", 2), player.X1RequestPresentation);
                    Assert.Equal(slot[0x13], player.X1MovementRequestTicks);
                }
            }
        }
        Assert.Equal(3, landings);
    }

    [Fact]
    public void X1KuwangerLandingProjectionLeavesTheOtherPhysicsProfilesAlone()
    {
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX2);
        Assert.Null(player.X1LandingPresentation);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        Assert.Null(player.X1LandingPresentation);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX);
        Assert.Null(player.X1LandingPresentation);
    }
}
