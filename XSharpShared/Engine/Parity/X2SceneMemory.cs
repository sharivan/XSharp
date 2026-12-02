using System;
using System.Buffers.Binary;
using System.Collections.Generic;

namespace XSharp.Engine.Parity;

/// <summary>Revision-specific observation of the X2 USA low-WRAM actor dispatchers; independent of any host or device.</summary>
public static class X2SceneMemory
{
    public const int BytesPerFrame = 0x2000;
    public const int SeedAddress = 0x09D6;
    public const int PlayerAddress = 0x09D8;

    // Bounds/strides are the immediates in the $00:CF80..D20C dispatcher loops.
    // Pool addresses are identities within the source runtime, not XSharp entity IDs or enemy event IDs.
    public static IReadOnlyList<X2ObjectPool> Pools
    {
        get;
    } = Array.AsReadOnly(new[]
    {
        new X2ObjectPool(0x09D8, 0x0AE8, 0x110),
        new X2ObjectPool(0x0AE8, 0x0B48, 0x20),
        new X2ObjectPool(0x0B48, 0x0CC8, 0x20),
        new X2ObjectPool(0x0CC8, 0x0D18, 0x50),
        new X2ObjectPool(0x0D18, 0x10D8, 0x40),
        new X2ObjectPool(0x10D8, 0x1318, 0x40),
        new X2ObjectPool(0x1318, 0x1518, 0x40),
        new X2ObjectPool(0x1518, 0x1818, 0x30),
        new X2ObjectPool(0x1818, 0x1D18, 0x20),
        new X2ObjectPool(0x1D18, 0x1E18, 0x10)
    });

    public static X2SceneObservation Decode(ReadOnlySpan<byte> memory)
    {
        if (memory.Length != BytesPerFrame)
            throw new ArgumentException("Expected one complete $0000..$1FFF WRAM record.", nameof(memory));
        var slots = new List<X2ObjectObservation>();
        foreach (var pool in Pools)
            for (int address = pool.Start; address < pool.End; address += pool.Stride)
            {
                // The player is dispatched unconditionally, even with byte $00 == 0.
                if (address != PlayerAddress && memory[address] == 0)
                    continue;
                var raw = memory.Slice(address, pool.Stride);
                slots.Add(new X2ObjectObservation(pool.Start, address, raw[0], raw[0x0A], raw[1], raw[2], raw[3],
                    U24(raw.Slice(4)), U24(raw.Slice(7)), Convert.ToHexString(raw)));
            }
        return new X2SceneObservation(BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(SeedAddress)),
            BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(0x1E5D)),
            BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(0x1E60)), memory[0x09CC], slots.AsReadOnly());
    }

    /// <summary>
    /// Effective limits for the camera's top-left, in whole pixels. These are not world right/bottom
    /// edges: a host must add its viewport dimensions. Requested/interpolating limits are separate.
    /// </summary>
    public static X2CameraLimits DecodeCameraLimits(ReadOnlySpan<byte> memory)
    {
        if (memory.Length != BytesPerFrame)
            throw new ArgumentException("Expected one complete $0000..$1FFF WRAM record.", nameof(memory));
        var limits = new X2CameraLimits(
            BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(0x1E66)),
            BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(0x1E68)),
            BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(0x1E6A)),
            BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(0x1E6C)));
        if (limits.MinX > limits.MaxX || limits.MinY > limits.MaxY)
            throw new ArgumentException("Inverted native camera limits.", nameof(memory));
        return limits;
    }

    private static int U24(ReadOnlySpan<byte> bytes)
    {
        return bytes[0] | bytes[1] << 8 | bytes[2] << 16;
    }

    /// <summary>Requested top-left limits, which may differ from effective limits for many updates.</summary>
    public static X2CameraLimits DecodeRequestedCameraLimits(ReadOnlySpan<byte> memory)
    {
        if (memory.Length != BytesPerFrame)
            throw new ArgumentException("Expected one complete $0000..$1FFF WRAM record.", nameof(memory));
        var limits = new X2CameraLimits(
            BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(0x1E6E)),
            BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(0x1E70)),
            BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(0x1E78)),
            BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(0x1E7E)));
        if (limits.MinX > limits.MaxX || limits.MinY > limits.MaxY)
            throw new ArgumentException("Inverted requested native camera limits.", nameof(memory));
        return limits;
    }
}

public sealed record X2ObjectPool(int Start, int End, int Stride);

public sealed record X2CameraLimits(int MinX, int MaxX, int MinY, int MaxY);

/// <summary>Header observations plus every raw slot byte. Class-specific fields are deliberately left uninterpreted.</summary>
public sealed record X2ObjectObservation(int Pool, int Address, byte Flags, byte DispatchId,
    byte Routine, byte State, byte Substate, int X, int Y, string RawHex);

public sealed record X2SceneObservation(ushort RngSeed, int CameraX, int CameraY, byte LogicCounter,
    IReadOnlyList<X2ObjectObservation> Objects);
