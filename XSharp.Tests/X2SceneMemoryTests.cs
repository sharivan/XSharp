using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SceneMemoryTests
{
    [Fact]
    public void ReadsGlobalsAndIncludesUnconditionallyDispatchedPlayerWithZeroFlag()
    {
        var bytes = new byte[X2SceneMemory.BytesPerFrame];
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(0x9D6), 0x5F81);
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(0x1E5D), 5289);
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(0x1E60), 280);
        bytes[0x09CC] = 255;
        bytes[0x9DC] = 0xFE; bytes[0x9DD] = 0x12; bytes[0x9DE] = 0x34;
        var scene = X2SceneMemory.Decode(bytes);
        Assert.Equal(0x5F81, scene.RngSeed);
        Assert.Equal((5289, 280), (scene.CameraX, scene.CameraY));
        Assert.Equal(255, scene.LogicCounter);
        var player = Assert.Single(scene.Objects);
        Assert.Equal(X2SceneMemory.PlayerAddress, player.Address);
        Assert.Equal(0x3412FE, player.X);
        Assert.Equal(0x110 * 2, player.RawHex.Length);
    }

    [Fact]
    public void RetainsEveryPoolBoundaryAndSmallSlotWithoutReadingAnotherSlotAsVelocity()
    {
        var bytes = new byte[X2SceneMemory.BytesPerFrame];
        foreach (var pool in X2SceneMemory.Pools)
            bytes[pool.End - pool.Stride] = 0x81;
        var scene = X2SceneMemory.Decode(bytes);
        Assert.Equal(X2SceneMemory.Pools.Count, scene.Objects.Count);
        Assert.Equal(0x1E08, scene.Objects[^1].Address);
        Assert.Equal(32, scene.Objects[^1].RawHex.Length);
        bytes[0x1E08] = 0;
        Assert.Equal(0x81, scene.Objects[^1].Flags);
        Assert.Equal(X2SceneMemory.Pools.Count - 1, X2SceneMemory.Decode(bytes).Objects.Count);
    }

    [Theory]
    [InlineData(0)] [InlineData(8191)] [InlineData(8193)]
    public void RejectsTruncatedOrOversizedRecords(int length) =>
        Assert.Throws<ArgumentException>(() => X2SceneMemory.Decode(new byte[length]));
}
