using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

// Low byte of slot six at $0090. The high byte remains one on this path.
public enum X2GraphicsSlotState : byte
{
    Inactive, Registered, Suspended, Running
}

public enum X2GraphicsDispatchBoundary : byte
{
    BetweenPasses, DecoderEntry, Poll, ReadSignal, Resume, Release, ClearSignal
}

/// <summary>Intrinsic CPU work only. Decode describes work already included in that total.</summary>
public readonly record struct X2GraphicsDispatchWork(int IntrinsicMasterCycles, X2GraphicsDecodeWork Decode = default,
    bool DiscardedDisplaySignal = false);

/// <summary>
/// Optional X2 USA slot-six dispatcher, from $00:812B to the jump back to $80F8.
/// A timing host posts a normal NMI signal at the boundary following its service.
/// The host owns interrupt delivery, refresh, DMA and all preceding tasks. This
/// component never runs the main update or changes the default gameplay clock.
/// </summary>
[Serializable]
public sealed class X2GraphicsDecodeDispatcher
{
    private const int PreparePollMasterCycles = 22; // $8184 SEP #$20.
    private X2GraphicsDecodeCpuTask? task;

    public X2GraphicsSlotState State { get; private set; }
    public X2GraphicsDispatchBoundary Boundary { get; private set; }
    public bool DisplaySignalPending { get; private set; }
    public int ConsumedBytes => task?.ConsumedBytes ?? 0;
    internal int ProducedBytes => task?.ProducedBytes ?? 0;
    public int RemainingBytes => task?.RemainingBytes ?? 0;
    internal int SourceAddress => task?.SourceAddress ?? 0;
    internal bool MatchingValidationWord => task?.MatchingValidationWord ?? false;
    public ReadOnlySpan<byte> Output => task == null ? ReadOnlySpan<byte>.Empty : task.Output;

    /// <summary>$B23F / $81A0 register a fresh task, replacing any saved context in this slot.</summary>
    public void Register(X2CompressedGraphicsResource resource, ReadOnlySpan<byte> compressed,
        ushort destinationBase = 0, ushort validationWord = 0) =>
        Register(resource, compressed, destinationBase, validationWord, false);

    internal void Register(X2CompressedGraphicsResource resource, ReadOnlySpan<byte> compressed,
        ushort destinationBase, ushort validationWord, bool lengthsOnly)
    {
        if (Boundary != X2GraphicsDispatchBoundary.BetweenPasses)
            throw new InvalidOperationException("Cannot replace a running graphics task.");
        task = new(compressed, resource.OutputSize, resource.SourceAddress, destinationBase, validationWord, lengthsOnly);
        State = X2GraphicsSlotState.Registered;
    }

    /// <summary>Latch the normal NMI's $09CE = $FF. Multiple posts do not accumulate a queue.</summary>
    public void PostDisplaySignal() => DisplaySignalPending = true;

    /// <summary>Enter $812B after the ordinary tasks of an admitted scheduler pass.</summary>
    public X2GraphicsDispatchWork Dispatch()
    {
        if (Boundary != X2GraphicsDispatchBoundary.BetweenPasses || !DisplaySignalPending)
            throw new InvalidOperationException("Expected an admitted pass at graphics dispatch.");
        DisplaySignalPending = false; // $812B acknowledges this pass even when slot six is empty.
        if (State == X2GraphicsSlotState.Inactive)
            return new(134); // $8136 JMP $80F8, bypassing the final clear.

        bool resume = State == X2GraphicsSlotState.Suspended;
        State = X2GraphicsSlotState.Running;
        // $8134 resumes immediately, without the ordinary-slot delay decrement.
        // Stop before $8156 RTS. The decoder includes that return in its work.
        Boundary = resume ? X2GraphicsDispatchBoundary.Resume : X2GraphicsDispatchBoundary.DecoderEntry;
        return new(resume ? 360 : 310);
    }

    /// <summary>
    /// Execute to the next signal access or task boundary. Apply the returned CPU
    /// work once, interleaving hardware service before calling Advance again.
    /// BetweenPasses returns control to the host even if the signal remains set.
    /// </summary>
    public X2GraphicsDispatchWork Advance()
    {
        switch (Boundary)
        {
            case X2GraphicsDispatchBoundary.DecoderEntry:
                Boundary = X2GraphicsDispatchBoundary.Poll;
                return new(X2GraphicsDecodeCpuTask.StartupMasterCycles);
            case X2GraphicsDispatchBoundary.Poll:
                // An interrupt after SEP can still change the following BIT.
                Boundary = X2GraphicsDispatchBoundary.ReadSignal;
                return new(PreparePollMasterCycles);
            case X2GraphicsDispatchBoundary.ReadSignal:
                if (!DisplaySignalPending)
                    return Decode(resume: false);

                // $8186 BIT / BMI taken, $818C..819D push X16/Y16 and status,
                // save state $0102 and S, then jump straight to $80F8. The
                // signal survives to admit the next ordinary scheduler pass.
                State = X2GraphicsSlotState.Suspended;
                Boundary = X2GraphicsDispatchBoundary.BetweenPasses;
                return new(364 - PreparePollMasterCycles);
            case X2GraphicsDispatchBoundary.Resume:
                return Decode(resume: true);
            case X2GraphicsDispatchBoundary.Release:
                // $B342 clears $F5. $8157 releases the task and $8118 advances
                // beyond the last record. Stop before the second STZ $09CE.
                State = X2GraphicsSlotState.Inactive;
                Boundary = X2GraphicsDispatchBoundary.ClearSignal;
                return new(268);
            case X2GraphicsDispatchBoundary.ClearSignal:
                // $8125..8128. A signal posted after the last BIT was never
                // sampled by another checkpoint, so this clear consumes it.
                bool discarded = DisplaySignalPending;
                DisplaySignalPending = false;
                Boundary = X2GraphicsDispatchBoundary.BetweenPasses;
                return new(56, DiscardedDisplaySignal: discarded);
            default:
                throw new InvalidOperationException("Dispatch slot six before continuing its graphics task.");
        }
    }

    private X2GraphicsDispatchWork Decode(bool resume)
    {
        var step = task!.Resume(returningFromScheduler: resume);
        Boundary = task.Completed ? X2GraphicsDispatchBoundary.Release : X2GraphicsDispatchBoundary.Poll;
        // A normal step includes SEP / BIT / BMI. Only SEP has already run.
        // The resumed path starts at RTS and already excludes the entire poll.
        return new(step.IntrinsicMasterCycles - (resume ? 0 : PreparePollMasterCycles), step.Work);
    }
}
