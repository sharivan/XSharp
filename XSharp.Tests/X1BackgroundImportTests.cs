using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static byte[] X1BackgroundState(byte mode, short offsetX = 0, short offsetY = 0)
    {
        var ram = new byte[8192];
        ram[0xBA9] = 2;
        ram[0x1E49] = 2;
        ram[0x1E89] = mode;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1E8D), 1536);
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1E90), 991);
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(0x1E92), offsetX);
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(0x1E94), offsetY);
        return ram;
    }

    [Fact]
    public void X1BackgroundImportReplacesTheOldCheckpointYBeforeTheFirstCameraTick()
    {
        PrepareEventSpawning();
        var follow = SpawnTestController<BackgroundFollow>();
        engine.Camera.SetOrigin(1536 + 128, 991 + 128, false);
        var old = new Vector(1536, 2560);
        follow.ApplyCameraAnchor(old - engine.Camera.LeftTop.RoundToFloor());
        Assert.Equal(old, follow.BackgroundCameraPosition);
        var before = follow.FrameCounter;

        engine.RestoreX1CameraState(X1BackgroundState(4), 1536, 991, 1600);

        Assert.Equal(BackgroundFollowMode.Full, follow.Mode);
        Assert.Equal(new Vector(1536, 991), follow.BackgroundCameraPosition);
        Assert.Equal(before, follow.FrameCounter);
        follow.PreThink();
        follow.DoFrame();
        Assert.Equal(engine.Camera.LeftTop.RoundToFloor(), follow.BackgroundCameraPosition);
    }

    [Theory]
    [InlineData(2, BackgroundFollowMode.Half)]
    [InlineData(4, BackgroundFollowMode.Full)]
    [InlineData(12, BackgroundFollowMode.Hold)]
    [InlineData(14, BackgroundFollowMode.HalfX)]
    public void X1BackgroundImportPreservesSignedOffsetsAndTheReviewedMode(byte mode, BackgroundFollowMode expected)
    {
        PrepareEventSpawning();
        var follow = SpawnTestController<BackgroundFollow>();
        follow.Hide();

        engine.RestoreX1CameraState(X1BackgroundState(mode, -128, 32), 1536, 991, 1600);

        Assert.Equal(expected, follow.Mode);
        Assert.Equal(new Vector(-128, 32), follow.Offset);
        Assert.Equal(new Vector(1536, 991), follow.BackgroundCameraPosition);
        Assert.False(follow.BackgroundVisible);
    }

    [Theory]
    [InlineData(0, 2, 4)]
    [InlineData(2, 0, 4)]
    [InlineData(2, 2, 6)]
    [InlineData(2, 2, 255)]
    public void X1BackgroundImportSkipsUninitializedAndUnsupportedPasses(byte player, byte camera, byte mode)
    {
        PrepareEventSpawning();
        var follow = SpawnTestController<BackgroundFollow>();
        follow.Change((-64, 10), BackgroundFollowMode.HalfX);
        var before = follow.BackgroundCameraPosition;
        var ram = X1BackgroundState(mode);
        ram[0xBA9] = player;
        ram[0x1E49] = camera;

        engine.RestoreX1CameraState(ram, 1536, 991, 1600);

        Assert.Equal(before, follow.BackgroundCameraPosition);
        Assert.Equal(BackgroundFollowMode.HalfX, follow.Mode);
        Assert.Equal(new Vector(-64, 10), follow.Offset);
    }

    private void FinishX1PickupFrame()
    {
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.HealthCapacity = 16;
        Target().Health = 11;
        engine.StartHeartTankAcquiring();
        Assert.True(engine.AcquiringX1HeartTank);
        var complete = typeof(BaseEngine).GetMethod("CompleteLogicalFrame", BindingFlags.Instance | BindingFlags.NonPublic)!;
        complete.Invoke(engine, [true]);
        // The following frozen update has no completed gameplay frame.
        complete.Invoke(engine, [false]);
    }

    [Theory]
    [InlineData(4, 1, 0, 0)]
    [InlineData(48, -40, 32, -24)]
    public void X1TankAdmissionKeepsExactlyOneFinalScrollWithoutAdvancingTheController(
        int previousX, int previousY, int expectedX, int expectedY)
    {
        PrepareEventSpawning();
        var follow = SpawnTestController<BackgroundFollow>();
        follow.Change(default, BackgroundFollowMode.Full);
        follow.ApplyCameraAnchor((previousX, previousY));
        var target = engine.Camera.LeftTop.RoundToFloor();
        var before = follow.FrameCounter;

        FinishX1PickupFrame();

        Assert.Equal(target + new Vector(expectedX, expectedY), follow.BackgroundCameraPosition);
        Assert.Equal(before, follow.FrameCounter);
    }

    [Fact]
    public void X1TankAdmissionLeavesAnInProgressRiseUntouched()
    {
        PrepareEventSpawning();
        var follow = SpawnTestController<BackgroundFollow>();
        var page = new Vector(1024, 128);
        follow.RiseTo(page, 256, 16);

        FinishX1PickupFrame();

        Assert.True(follow.Rising);
        Assert.Equal(page, follow.BackgroundCameraPosition);
        follow.PreThink();
        follow.DoFrame();
        Assert.Equal(page + new Vector(0, 256), follow.BackgroundCameraPosition);
    }
}
