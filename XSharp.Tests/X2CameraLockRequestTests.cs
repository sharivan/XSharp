using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2CameraLockRequestTests
{
    private const int FirstCommand = 0x200 + 8;
    private const int Table = 0x7AE4;
    private static X2GraphicsTrigger Gate => new(0, 0, 2, 0, 0, 0, true);
    private static X2CameraLimits Initial => new(0, 512, 32, 256);
    private static void Put(byte[] data, int offset, ushort word) =>
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(offset), word);

    private static byte[] Stage()
    {
        byte[] data = new byte[0x8000];
        Put(data, 0x6BE9, 0x8100);
        Put(data, 0x100, 0x8200);
        Put(data, 0x200, 160);
        Put(data, 0x204, 160);
        data[FirstCommand] = 1;
        data[FirstCommand + 1] = 2;
        data[FirstCommand + 2] = 3;
        Put(data, Table, 0x1E6E);
        Put(data, Table + 2, 64);
        Put(data, Table + 4, 0x1E7E);
        Put(data, Table + 6, 224);
        Put(data, Table + 8, 0x1E6E);
        Put(data, Table + 10, 128);
        return data;
    }

    [Fact]
    public void TheGateRequestsBoundsInOrderAfterFollowingWithTheOldLimits()
    {
        var data = Stage();
        var inside = X2GraphicsTriggerWorkPlanner.Visit(Gate, new(0, 128, 96, 0, 32), data, []);
        Assert.Equal(3, inside.BoundWrites);
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(Initial, Initial);
        bounds.Request(X2GraphicsTriggerWorkPlanner.ReadCameraRequest(Gate, 0, data, bounds.Requested));
        Assert.Equal(Initial, bounds.Effective);
        Assert.Equal(new X2CameraLimits(128, 512, 32, 224), bounds.Requested);
        bounds.CompleteUpdate(0, 32, 128, 96, 128, 96);
        Assert.Equal(2, bounds.Effective.MinX);
        var outside = X2GraphicsTriggerWorkPlanner.Visit(Gate, new(0, 160, 96, 0, 32), data, []);
        Assert.Equal(0, outside.BoundWrites);
    }

    [Fact]
    public void TheOtherTwoLimitWordsAreIndependentAndUnknownWritesAreRejected()
    {
        var data = Stage();
        Put(data, Table, 0x1E70);
        Put(data, Table + 4, 0x1E78);
        data[FirstCommand + 2] = 0;
        Assert.Equal(new X2CameraLimits(0, 64, 224, 256),
            X2GraphicsTriggerWorkPlanner.ReadCameraRequest(Gate, 0, data, Initial));
        Put(data, Table, 0x1E64);
        Assert.Throws<NotSupportedException>(() =>
            X2GraphicsTriggerWorkPlanner.ReadCameraRequest(Gate, 0, data, Initial));
        Assert.Throws<ArgumentException>(() =>
            X2GraphicsTriggerWorkPlanner.ReadCameraRequest(Gate with { Id = 0x15 }, 0, data, Initial));
        Put(data, 0x100, 0xFFFF);
        Assert.Throws<InvalidDataException>(() =>
            X2GraphicsTriggerWorkPlanner.ReadCameraRequest(Gate, 0, data, Initial));
    }
}
