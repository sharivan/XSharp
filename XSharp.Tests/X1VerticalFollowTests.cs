using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static byte[] X1VerticalFollowMemory(ushort playerY, ushort effective, ushort request, byte pulse = 0)
    {
        byte[] ram = new byte[8192];
        void Word(int address, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), value);
        ram[0xBA9] = ram[0x1E49] = 2;
        Word(0xBB0, playerY);
        Word(0x1E52, 2);
        Word(0x1E54, 8);
        Word(0x1E56, 128);
        Word(0x1E58, 128);
        Word(0x1E5A, 192);
        Word(0x1E5C, effective);
        Word(0x1E5E, 128);
        Word(0x1E60, 128);
        Word(0x1E68, 192);
        Word(0x1E6A, 126);
        Word(0x1E6C, 192);
        Word(0x1E6E, request);
        Word(0x1E70, 96);
        Word(0x1E72, 128);
        if (pulse != 0)
        {
            ram[0x1E78] = 2;
            ram[0x1E7A] = pulse;
            ram[0x1E7F] = ram[0x1E81] = 1;
            ram[0x1E83] = 3;
        }
        return ram;
    }

    [Theory]
    [InlineData(18, 197, 448)] // A widening view.
    [InlineData(4, 192, 192)]  // A pinned view. The pulse exceeds its maximum.
    public void X1VerticalFollowKeepsThePreviousPulseAndAdvancesOnlyTheOpenLimit(
        byte remaining, ushort effective, ushort request)
    {
        // Translated Intro observations. The player is just above the upper
        // follow threshold, so the tracking origin stays at its minimum.
        var player = PinnedX1Player(240);
        player.Origin = (240, 287);
        var camera = engine.Camera;
        var ram = X1VerticalFollowMemory(287, effective, request, remaining);
        int anchor = engine.RestoreX1CameraState(ram, 128, 195, 240);
        camera.SetOrigin((256, anchor + 128), false);
        Assert.Equal(new Vector(126, 192), camera.PreviousScroll);
        Assert.Equal((FixedSingle)192, camera.FollowSnapshot.Top);
        Assert.Equal((FixedSingle)(effective + 224), camera.FollowSnapshot.Bottom);
        Assert.Equal((FixedSingle)(request + 224), camera.FollowSnapshot.RequestedBottom);

        var shake = (X1HeadImpactShakeControl)typeof(BaseEngine).GetField("headImpactShake",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        for (int tick = 1; tick <= remaining + 1; tick++)
        {
            var previous = engine.WorldCameraLeftTop;
            shake.Advance();
            camera.PostThink();
            int visible = tick < remaining && tick % 2 == 0 ? 195 : 192;
            Assert.Equal(previous, camera.PreviousScroll);
            Assert.Equal((FixedSingle)192, camera.Top);
            Assert.Equal(new Vector(128, visible), engine.WorldCameraLeftTop);
            Assert.Equal((FixedSingle)((effective == request ? request : visible + 2) + 224),
                camera.FollowSnapshot.Bottom);
            Assert.Equal((FixedSingle)(request + 224), camera.FollowSnapshot.RequestedBottom);
        }
    }

    [Theory]
    [InlineData(125, 0, 448, 194)]
    [InlineData(126, 0, 448, 448)]
    [InlineData(127, 0, 448, 448)]
    [InlineData(128, 0, 448, 448)]
    [InlineData(129, 0, 448, 194)]
    [InlineData(122, 4, 448, 198)]
    [InlineData(122, -4, 448, 194)]
    [InlineData(122, 4, 195, 195)]
    public void X1VerticalFollowUsesThePriorLimitThenTestsTheIntegerFocusBand(
        int screenY, int displacement, ushort requested, int next)
    {
        var player = PinnedX1Player(240);
        var camera = engine.Camera;
        int current = 192 + screenY;
        var ram = X1VerticalFollowMemory((ushort)(current - displacement), 192, requested);
        int top = engine.RestoreX1CameraState(ram, 128, 192, 240);
        camera.SetOrigin((256, top + 128), false);
        player.Origin = (240, current + FixedSingle.FromSubpixels(255));
        camera.PostThink();
        Assert.Equal((FixedSingle)192, camera.Top);
        Assert.Equal((FixedSingle)(next + 224), camera.FollowSnapshot.Bottom);
    }

    [Fact]
    public void X1VerticalFollowOpensANewRequestFromTheVisibleOrigin()
    {
        var player = PinnedX1Player(240);
        var camera = engine.Camera;
        player.Origin = (240, 337);
        var ram = X1VerticalFollowMemory(337, 192, 192);
        int top = engine.RestoreX1CameraState(ram, 128, 192, 240);
        camera.SetOrigin((256, top + 128), false);
        engine.CameraConstraintsBox = new(128, 192, 256, 480);
        foreach (int expected in new[] { 192, 194, 196, 198, 200, 202, 204, 206, 208, 209 })
        {
            camera.PostThink();
            Assert.Equal((FixedSingle)expected, camera.Top);
            Assert.Equal((FixedSingle)((expected == 209 ? 448 : expected + 2) + 224), camera.FollowSnapshot.Bottom);
        }
    }

    [Fact]
    public void X1VerticalFollowSavesOneCarriedRidePulseWithoutRepeatingIt()
    {
        var player = PinnedX1Player(240);
        var camera = engine.Camera;
        player.Origin = (240, 287);
        int top = engine.RestoreX1CameraState(X1VerticalFollowMemory(287, 192, 192), 128, 192, 240);
        camera.SetOrigin((256, top + 128), false);
        camera.CarryVerticalShake(2);
        camera.PostThink();
        Assert.Equal(new Vector(128, 194), camera.PreviousScroll);
        camera.PostThink();
        Assert.Equal(new Vector(128, 192), camera.PreviousScroll);
    }
}
