using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2TrackingCameraWorkPlannerTests
{
    [Theory]
    [InlineData(431, 431, 4641852796L, 1268, 18, true, 4641889042L, 4641889236L, 4641922426L)]
    [InlineData(405, 402, 4767285554L, 1290, 16, false, 4767321480L, 4767321714L, 4767354904L)]
    public void IdenticalCameraTravelWithDifferentPlayerHeightsMatchesBothMeasuredCpuPaths(
        int y, int previousY, long start, int horizontal, int line, bool odd, long tracked, long adjusted, long finished)
    {
        // The two $CF26..CF2F intervals in gap-graphics-workload-phases.csv.
        var clock = new SnesNtscCpuClock(start, horizontal, line, odd);
        var queue = new X2CameraTileQueue();
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(2560, 5376, 278, 280), new(2560, 5376, 256, 280));
        var main = X2TrackingCameraWorkPlanner.AppendForeground(queue, bounds, 5261, 280, 5392,
            (ushort) y, 5389, (ushort) previousY);
        Assert.Equal(5264, main.X);
        Assert.Equal(280, main.Y);
        Assert.Equal(5392, main.PlayerX);
        clock.AdvanceCpuWork(main.IntrinsicMasterCycles);
        Assert.Equal(tracked, clock.MasterCycles);
        clock.AdvanceCpuWork(X2TrackingCameraWorkPlanner.NoBackgroundAdjustmentMasterCycles);
        Assert.Equal(adjusted, clock.MasterCycles);
        var background = queue.AppendHalfSpeedBackground(2630, 140, main.X, main.Y);
        clock.AdvanceCpuWork(background.IntrinsicMasterCycles);
        Assert.Equal(finished, clock.MasterCycles);
        Assert.Equal(272, queue.QueueBytes);
    }

    [Fact]
    public void HorizontalClampCanMoveThePlayerAndAnUnsupportedFallDoesNotQueueTiles()
    {
        var queue = new X2CameraTileQueue();
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(100, 300, 0, 200), new(100, 300, 0, 200));
        var left = X2TrackingCameraWorkPlanner.AppendForeground(queue, bounds, 100, 200, 101, 300, 101, 300);
        Assert.Equal(108, left.PlayerX);
        var right = X2TrackingCameraWorkPlanner.AppendForeground(queue, bounds, 300, 200, 556, 300, 556, 300);
        Assert.Equal(548, right.PlayerX);
        Assert.Throws<NotSupportedException>(() =>
            X2TrackingCameraWorkPlanner.AppendForeground(queue, bounds, 200, 200, 350, 456, 344, 452));
        Assert.True(queue.Sizes.IsEmpty);
    }

    [SceneFact]
    public void PlayerCoordinatesAndStreamedBoundsReproduceBothCamerasAndAllTileQueueLengths()
    {
        using var stream = File.OpenRead(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")!);
        Assert.Equal("3DFE1ABA99C90586329A32C0422C949CD2B7FD7D45F0442892B4042B6F0936A8",
            Convert.ToHexString(SHA256.HashData(stream)));
        stream.Position = 0;
        byte[] memory = new byte[X2SceneMemory.BytesPerFrame];
        ushort Read(int address) => BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(address));
        stream.ReadExactly(memory);
        var bounds = new X2CameraBoundsControl();
        bounds.ImportInitialState(memory);
        var queue = new X2CameraTileQueue();
        ushort x = Read(0x1E5D), y = Read(0x1E60), bx = Read(0x1E9D), by = Read(0x1EA0);
        ushort previousX = Read(0x09DD), previousY = Read(0x09E0);
        int transitions = 0;
        while (stream.Position < stream.Length)
        {
            stream.ReadExactly(memory);
            ushort px = Read(0x09DD), py = Read(0x09E0);
            var main = X2TrackingCameraWorkPlanner.AppendForeground(queue, bounds, x, y, px, py, previousX, previousY);
            var background = queue.AppendHalfSpeedBackground(bx, by, main.X, main.Y);
            bounds.CompleteUpdate(main.X, main.Y, main.PlayerX, py, previousX, previousY);

            Assert.Equal((Read(0x1E5D), Read(0x1E60)), (main.X, main.Y));
            Assert.Equal((Read(0x1E9D), Read(0x1EA0)), (background.X, background.Y));
            Assert.Equal(X2SceneMemory.DecodeCameraLimits(memory), bounds.Effective);
            Assert.Equal(Read(0xA6), queue.QueueBytes);
            // The stage can request bounds after this camera pass, before
            // the next update. Do not import any subsequent camera positions.
            bounds.Request(X2SceneMemory.DecodeRequestedCameraLimits(memory));
            (x, y, bx, by) = (main.X, main.Y, background.X, background.Y);
            (previousX, previousY) = (main.PlayerX, py);
            queue.Clear();
            transitions++;
        }
        Assert.Equal(4186, transitions);
    }

    private sealed class SceneFactAttribute : FactAttribute
    {
        public SceneFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")))
                Skip = "Set XSHARP_TEST_X2_GAP_SCENE to the original Gap scene-memory.bin.";
        }
    }
}
