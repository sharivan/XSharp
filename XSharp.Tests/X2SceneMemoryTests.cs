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
        bytes[0x9DC] = 0xFE;
        bytes[0x9DD] = 0x12;
        bytes[0x9DE] = 0x34;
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
    [InlineData(0)]
    [InlineData(8191)]
    [InlineData(8193)]
    public void RejectsTruncatedOrOversizedRecords(int length)
    {
        Assert.Throws<ArgumentException>(() => X2SceneMemory.Decode(new byte[length]));
    }

    [Theory]
    [InlineData(1042, 2560, 1024, 1536)] // Stag Final Climb, source frame 0.
    [InlineData(1024, 1280, 512, 1040)] // Gator Capsule, restricted start at source frame 906.
    [InlineData(0, 0, 0, 0)] // A fixed camera is a valid interval.
    public void ReadsEffectiveTopLeftLimitsWithoutAddingAViewportOrUsingRequestedLimits(int x0, int x1, int y0, int y1)
    {
        var memory = new byte[X2SceneMemory.BytesPerFrame];
        int[] values = [x0, x1, y0, y1];
        for (int i = 0; i < values.Length; i++)
            BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x1E66 + 2 * i), (ushort) values[i]);
        memory[0x1E6E] = 255; // A requested bound must not replace an effective bound.
        Assert.Equal(new X2CameraLimits(x0, x1, y0, y1), X2SceneMemory.DecodeCameraLimits(memory));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8191)]
    [InlineData(8193)]
    public void CameraLimitsRequireOneCompleteSourceRecord(int length)
    {
        Assert.Throws<ArgumentException>(() => X2SceneMemory.DecodeCameraLimits(new byte[length]));
    }

    [Fact]
    public void RequestedCameraLimitsUseTheirNoncontiguousNativeWords()
    {
        var memory = new byte[X2SceneMemory.BytesPerFrame];
        int[] addresses = [0x1E6E, 0x1E70, 0x1E78, 0x1E7E];
        ushort[] values = [1042, 2560, 64, 1536];
        for (int i = 0; i < addresses.Length; i++)
            BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(addresses[i]), values[i]);
        Assert.Equal(new X2CameraLimits(1042, 2560, 64, 1536), X2SceneMemory.DecodeRequestedCameraLimits(memory));
        Assert.Equal(new X2CameraLimits(0, 0, 0, 0), X2SceneMemory.DecodeCameraLimits(memory));
    }

    [Theory]
    [InlineData(0x1E66)]
    [InlineData(0x1E6A)]
    public void InvertedCameraLimitsAreRejectedBeforeHostInitialization(int address)
    {
        var memory = new byte[X2SceneMemory.BytesPerFrame];
        memory[address] = 1;
        Assert.Throws<ArgumentException>(() => X2SceneMemory.DecodeCameraLimits(memory));
    }
}
