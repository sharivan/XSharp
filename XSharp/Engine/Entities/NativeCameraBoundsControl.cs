using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Entities;

/// <summary>
/// X2 USA $00:E166..E26C and X3 USA $00:E379..E47F: advance requested camera limits after following and
/// clamping with the old effective limits. The model owns no host or devices.
/// </summary>
[Serializable]
public class NativeCameraBoundsControl
{
    private int minX, maxX, minY, maxY;
    private int requestedMinX, requestedMaxX, requestedMinY, requestedMaxY;
    public int TransitionStep { get; private set; } = 2;
    public int FollowSpeed { get; private set; } = 8;
    public int LeftTarget { get; private set; } = 128;
    public int RightTarget { get; private set; } = 128;
    public int TopTarget { get; private set; } = 96;
    public int BottomTarget { get; private set; } = 128;
    public X2CameraLimits Effective => new(minX, maxX, minY, maxY);
    public X2CameraLimits Requested => new(requestedMinX, requestedMaxX, requestedMinY, requestedMaxY);

    public void Initialize(X2CameraLimits effective, X2CameraLimits requested)
    {
        Validate(effective);
        Validate(requested);
        (minX, maxX, minY, maxY) = (effective.MinX, effective.MaxX, effective.MinY, effective.MaxY);
        Request(requested);
    }

    internal void SetHorizontalTargets(int left, int right)
    {
        LeftTarget = left;
        RightTarget = right;
    }

    public void Request(X2CameraLimits limits) => Request(limits, allowCrossedX: false);

    // A native lock may update the two horizontal scroll words independently.
    // Whole rectangles and external initial states still require ordered bounds.
    internal void Request(X2CameraLimits limits, bool allowCrossedX)
    {
        Validate(limits, allowCrossedX);
        (requestedMinX, requestedMaxX, requestedMinY, requestedMaxY) =
            (limits.MinX, limits.MaxX, limits.MinY, limits.MaxY);
    }

    /// <summary>One explicit initial alignment, never a per-update reference correction.</summary>
    public void ImportInitialState(ReadOnlySpan<byte> memory)
    {
        if (memory.Length != X2SceneMemory.BytesPerFrame)
            throw new ArgumentException("Expected one complete low-WRAM record.", nameof(memory));
        Initialize(X2SceneMemory.DecodeCameraLimits(memory), X2SceneMemory.DecodeRequestedCameraLimits(memory));
        TransitionStep = Read(memory, 0x1E62);
        FollowSpeed = Read(memory, 0x1E64);
        TopTarget = Read(memory, 0x1E80);
        BottomTarget = Read(memory, 0x1E82);
        LeftTarget = Read(memory, 0x1E84);
        RightTarget = Read(memory, 0x1E86);
    }

    public (int X, int Y) Clamp(int x, int y)
    {
        // X2 $00:E08F checks the right limit first. $00:E0B3 then checks
        // the left limit even if the two effective words have crossed.
        return (System.Math.Max(minX, System.Math.Min(x, maxX)), System.Math.Clamp(y, minY, maxY));
    }

    /// <summary>Consume this update's completed/clamped camera and integer player motion.</summary>
    public void CompleteUpdate(int cameraX, int cameraY, int playerX, int playerY, int previousPlayerX, int previousPlayerY)
    {
        CompleteHorizontalUpdate(cameraX, playerX, previousPlayerX);
        CompleteVerticalUpdate(cameraY, playerY, previousPlayerY);
    }

    internal void CompleteHorizontalUpdate(int cameraX, int playerX, int previousPlayerX)
    {
        minX = AdvanceMinimum(minX, requestedMinX, cameraX, playerX, previousPlayerX, LeftTarget);
        maxX = AdvanceMaximum(maxX, requestedMaxX, cameraX, playerX, previousPlayerX, RightTarget);
    }

    internal void PinDoorAxis(bool horizontal, int edge)
    {
        if ((uint)edge > ushort.MaxValue) throw new ArgumentOutOfRangeException(nameof(edge));
        if (horizontal) minX = maxX = requestedMinX = requestedMaxX = edge;
        else minY = maxY = requestedMinY = requestedMaxY = edge;
    }

    internal void CompleteVerticalUpdate(int cameraY, int playerY, int previousPlayerY)
    {
        minY = AdvanceMinimum(minY, requestedMinY, cameraY, playerY, previousPlayerY, TopTarget);
        maxY = AdvanceMaximum(maxY, requestedMaxY, cameraY, playerY, previousPlayerY, BottomTarget);
    }

    private int AdvanceMinimum(int effective, int requested, int camera, int player, int previous, int target)
    {
        if (effective == requested)
            return effective;
        int candidate;
        if (Difference(requested, camera) >= 0)
        {
            candidate = Word(camera + TransitionStep);
            return Difference(candidate, requested) < 0 ? candidate : requested;
        }
        else
        {
            if (NearTarget(player, camera, target))
                return requested;
            candidate = Word(camera + System.Math.Min(Difference(player, previous), 0) - TransitionStep);
        }
        return Difference(candidate, requested) >= 0 ? candidate : requested;
    }

    private int AdvanceMaximum(int effective, int requested, int camera, int player, int previous, int target)
    {
        if (effective == requested)
            return effective;
        int candidate;
        if (Difference(requested, camera) < 0)
        {
            candidate = Word(camera - TransitionStep);
            return Difference(candidate, requested) >= 0 ? candidate : requested;
        }
        else
        {
            if (NearTarget(player, camera, target))
                return requested;
            candidate = Word(camera + System.Math.Max(Difference(player, previous), 0) + TransitionStep);
        }
        return Difference(candidate, requested) < 0 ? candidate : requested;
    }

    private static bool NearTarget(int player, int camera, int target)
    {
        // SEC; SBC camera; SEC; SBC target; ADC #0002; CMP #0004.
        // The second subtraction's carry survives into ADC: at/above target
        // the adjustment is three, not two. Preserve 16-bit wrapping as well.
        int screen = Word(player - camera);
        int difference = Word(screen - target);
        int carry = screen >= target ? 1 : 0;
        return Word(difference + 2 + carry) < 4;
    }

    private static int Word(int value)
    {
        return unchecked((ushort) value);
    }

    private static int Read(ReadOnlySpan<byte> memory, int address)
    {
        return BinaryPrimitives.ReadUInt16LittleEndian(memory.Slice(address, 2));
    }

    private static int Difference(int left, int right)
    {
        return unchecked((short) (left - right));
    }

    private static void Validate(X2CameraLimits limits, bool allowCrossedX = false)
    {
        foreach (int value in new[] { limits.MinX, limits.MaxX, limits.MinY, limits.MaxY })
            if ((uint) value > ushort.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(limits));
        if ((!allowCrossedX && limits.MinX > limits.MaxX) || limits.MinY > limits.MaxY)
            throw new ArgumentException("Inverted camera limits.", nameof(limits));
    }
}
