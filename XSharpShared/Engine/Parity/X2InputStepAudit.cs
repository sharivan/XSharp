using System;
using System.Collections.Generic;

namespace XSharp.Engine.Parity;

/// <summary>Raw X2 USA observations bracketing a display update. A held counter does
/// not imply that the NMI, graphics task or every dispatched slot was unchanged.</summary>
public readonly record struct X2StepBoundary(byte LogicCounter, byte PendingSignal, byte GraphicsTaskPending,
    byte GraphicsJob, byte GraphicsLoadSet, byte PlayerHealthByte)
{
    internal static X2StepBoundary Read(ReadOnlySpan<byte> memory)
    {
        if (memory.Length != X2SceneMemory.BytesPerFrame)
            throw new ArgumentException("Expected a complete X2 low-WRAM record.", nameof(memory));
        return new(memory[0x09CC], memory[0x09CE], memory[0x00F5], memory[0x0098], memory[0x1F18], memory[0x09FF]);
    }
}

public sealed record X2InputStep(int Frame, int InputRow, int JoypadLag, int NativeUpdates, int EngineUpdates,
    X2StepBoundary Before, X2StepBoundary After, IReadOnlyList<int> ChangedNativeSlots);

/// <summary>Post-update comparison only. The engine advances independently before observation.
/// Frame n follows input row n-1, even when one or both sides held their update.</summary>
public sealed class X2InputStepAudit
{
    private readonly List<X2InputStep> nonUnitSteps = [];
    private int lastFrame;
    private long? previousEngineEnd;
    private X2StepBoundary? previousNativeEnd;

    public int InputRows { get; private set; }
    public int NativeUpdates { get; private set; }
    public int EngineUpdates { get; private set; }
    public int? FirstDifference { get; private set; }
    public IReadOnlyList<X2InputStep> NonUnitSteps => nonUnitSteps;

    public X2InputStepAudit(int firstComparedFrame)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(firstComparedFrame);
        lastFrame = firstComparedFrame;
    }

    public void Observe(int frame, int joypadLag, long engineBefore, long engineAfter,
        ReadOnlySpan<byte> before, ReadOnlySpan<byte> after)
    {
        if (frame != lastFrame + 1)
            throw new ArgumentOutOfRangeException(nameof(frame), "Every input row must be observed exactly once in order.");
        var start = X2StepBoundary.Read(before);
        var end = X2StepBoundary.Read(after);
        if (previousEngineEnd.HasValue && (engineBefore != previousEngineEnd || start != previousNativeEnd))
            throw new ArgumentException("Update boundary does not match the preceding observation.");
        int native = (end.LogicCounter - start.LogicCounter) & 255;
        long engine = engineAfter - engineBefore;
        if (native > 1 || engine is < 0 or > 1)
            throw new ArgumentException("Unsupported game-update counter discontinuity.");

        if (native == 0 || engine == 0)
        {
            var changed = new List<int>();
            foreach (var pool in X2SceneMemory.Pools)
                for (int address = pool.Start; address < pool.End; address += pool.Stride)
                {
                    if (address != X2SceneMemory.PlayerAddress && before[address] == 0 && after[address] == 0)
                        continue;
                    if (!before.Slice(address, pool.Stride).SequenceEqual(after.Slice(address, pool.Stride)))
                        changed.Add(address);
                }
            nonUnitSteps.Add(new(frame, frame - 1, joypadLag, native, (int) engine, start, end, changed.AsReadOnly()));
        }
        if (native != engine)
            FirstDifference ??= frame;
        lastFrame = frame;
        previousEngineEnd = engineAfter;
        previousNativeEnd = end;
        InputRows++;
        NativeUpdates += native;
        EngineUpdates += (int) engine;
    }
}
