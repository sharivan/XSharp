using System;
using System.Buffers.Binary;
using System.IO;

namespace XSharp.Engine.Parity;

/// <summary>
/// CPU work from the fresh or restored slot to its next yield or retirement.
/// An accepted interrupt stops the shared clock before the vector. Remaining
/// counts exclude the handler, RTI and DRAM refresh.
/// </summary>
internal readonly record struct X3StagingSlice(int CpuMasterCycles, X3TaskInterrupt? Interrupt,
    int? ResumeToBit, int? ResumeToRetire)
{
    // $815A is directly reachable only if the final JMP did not vector.
    public long? RetiredAt { get; init; }

    // $8189..819E saves two word indexes, then the word stack pointer.
    // $81A0..8108 installs the scheduler stack and consumes the pending post.
    public int? ResumeToDispatch => ResumeToBit + 280 + 38 + 154;
}

/// <summary>
/// X3 USA $00:B730, final scheduler slot after $09CE has been cleared.
/// Count the staging work without producing or importing graphics. A fresh
/// request starts at $B730. The caller resumes an interrupted worker at
/// $8159 after restoring P, Y and X on the next admitted player pass.
/// </summary>
internal sealed class X3StagingWorker
{
    internal const int DirectoryCount = 221;
    private readonly byte[] compressed;
    private readonly int sourceOffset;
    private readonly bool matchingLength;
    private bool started, afterCopy;
    private byte control;
    private int tokens;

    public int ConsumedBytes { get; private set; }
    public int RemainingBytes { get; private set; }
    public int ProducedBytes { get; private set; }
    public bool Retired => RemainingBytes == 0;

    // $00:B740..B75B indexes one five-byte row at $06:F732. A long
    // copy can cross the end of a LoROM bank. The contiguous file data
    // spans both halves and the worker still pays the bank change cost.
    public static X3StagingWorker FromDirectory(ReadOnlySpan<byte> image, int request)
    {
        var (offset, length) = Lookup(image, request);
        return new(image[offset..], length, offset & 0x7FFF);
    }

    internal static (int Offset, int Length) Lookup(ReadOnlySpan<byte> image, int request)
    {
        const int start = 0x37732;
        if ((uint)request >= DirectoryCount)
            throw new ArgumentOutOfRangeException(nameof(request));
        if (image.Length < start + DirectoryCount * 5)
            throw new InvalidDataException("The staging directory is incomplete.");
        var entry = image.Slice(start + 5 * request, 5);
        int pointer = BinaryPrimitives.ReadUInt16LittleEndian(entry);
        int length = BinaryPrimitives.ReadUInt16LittleEndian(entry[3..]);
        int offset = (entry[2] & 127) * 0x8000 + (pointer & 0x7FFF);
        if (pointer < 0x8000 || offset >= image.Length || length is 0 or > 0x8000)
            throw new InvalidDataException("Invalid staging request.");
        return (offset, length);
    }

    public X3StagingWorker(ReadOnlySpan<byte> compressed, int length, int sourceOffset = 0,
        int validationWord = 0x2000)
    {
        if (length is <= 0 or > 0x8000)
            throw new ArgumentOutOfRangeException(nameof(length));
        if ((uint)sourceOffset >= 0x8000)
            throw new ArgumentOutOfRangeException(nameof(sourceOffset));
        if ((uint)validationWord > 0xFFFF)
            throw new ArgumentOutOfRangeException(nameof(validationWord));
        this.compressed = compressed[..System.Math.Min(compressed.Length, 2 * length + (length + 7) / 8)].ToArray();
        this.sourceOffset = sourceOffset;
        matchingLength = length == validationWord;
        RemainingBytes = length;
    }

    // The bounded source bytes never change. Keep speculative progress
    // private until the scheduler and post have also completed.
    internal X3StagingWorker CopyForAdvance() => (X3StagingWorker)MemberwiseClone();

    public X3StagingSlice Advance(SnesNtscCpuClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (Retired) throw new InvalidOperationException("The staging worker has already retired.");
        var pass = new Pass(clock, started ? 0x2BA : 0x2BF);
        bool restored = started;
        if (!started)
        {
            pass.Start();
            started = true;
        }

        for (;;)
        {
            if (!restored && pass.Suspend(afterCopy, out var suspension))
                return suspension;
            pass.Return(afterCopy);
            restored = false;

            if (afterCopy)
            {
                afterCopy = false;
                pass.Step(0xB7E4, 38);
                if (--tokens == 0)
                {
                    pass.Step(0xB7E6, 16);
                    pass.Step(0xB75D, 24);
                    continue;
                }
                pass.Idle(0xB779, 22);
            }
            else
            {
                tokens = 8;
                pass.Idle(0xB769, 22);
                pass.Step(0xB76B, 16);
                pass.Step(0xB76D, 24);
                pass.Step(0xB76F, 48);
                control = Read();
                pass.Step(0xB771, 24);
                pass.Increment(0xB771, Wrapped);
            }

            while (tokens > 0)
            {
                bool copy = (control & 128) != 0;
                control <<= 1;
                pass.Step(0xB77B, 38);
                if (copy)
                {
                    Copy(ref pass);
                    if (Retired) return pass.Retire();
                    // The copy poll precedes DEC $FE. An eighth copy has
                    // a second, independent poll before the next group.
                    afterCopy = true;
                    break;
                }
                Literal(ref pass);
                if (Retired) return pass.Retire();
                pass.Step(0xB804, 38);
                if (--tokens == 0)
                {
                    pass.Idle(0xB809, 22);
                    pass.Step(0xB75D, 24);
                }
                else
                {
                    pass.Step(0xB806, 16);
                    pass.Step(0xB779, 24);
                }
            }
        }
    }

    private byte Read() => ConsumedBytes < compressed.Length
        ? compressed[ConsumedBytes++]
        : throw new InvalidDataException("Truncated graphics input.");

    private bool Wrapped => ((sourceOffset + ConsumedBytes) & 0x7FFF) == 0;

    private void Literal(ref Pass pass)
    {
        Read();
        pass.Idle(0xB7E9, 22);
        pass.Step(0xB7EB, 48);
        pass.Step(0xB7EE, 38);
        pass.Implied(0xB7EF);
        pass.Increment(0xB7EF, Wrapped);
        pass.Idle(0xB7F9, 22);
        pass.Step(0xB7FB, 54);
        RemainingBytes--;
        ProducedBytes++;
        pass.Idle(0xB7FD, 22);
        pass.EndTest(Retired, 0xB7FF);
    }

    private void Copy(ref Pass pass)
    {
        pass.Step(0xB77D, 16);
        int first = Read(), length = first >> 2;
        pass.Step(0xB77F, 48);
        pass.Implied(0xB780);
        pass.Implied(0xB781);
        pass.Step(0xB783, 24);
        pass.Step(0xB785, 24);
        pass.Step(0xB787, 48);
        pass.Step(0xB789, 16);
        pass.Step(0xB78B, 24);
        pass.Increment(0xB78B, Wrapped);
        int distance = (first & 3) * 256 + Read();
        if (length == 0 || length > RemainingBytes || distance == 0 || distance > ProducedBytes)
            throw new InvalidDataException("Invalid graphics back-reference.");
        pass.Step(0xB795, 48);
        pass.Step(0xB797, 24);
        pass.Increment(0xB797, Wrapped);
        pass.Step(0xB7A0, 30, stack: -2);
        pass.Idle(0xB7A2, 22);
        pass.Implied(0xB7A3);
        pass.Implied(0xB7A4);
        pass.Step(0xB7A6, 32);
        pass.Implied(0xB7A7);
        pass.Idle(0xB7A9, 22);
        for (int i = 0; i < length; i++)
        {
            pass.Step(0xB7AC, 38);
            pass.Step(0xB7AF, 38);
            pass.Implied(0xB7B0);
            pass.Implied(0xB7B1);
            pass.Step(0xB7B3, 38);
            if (i + 1 < length) pass.Idle(0xB7A9, 22);
            else pass.Step(0xB7B5, 16);
        }
        ProducedBytes += length;
        RemainingBytes -= length;
        pass.Step(0xB7B6, 36, stack: 2);
        pass.Step(0xB7B8, 24);
        pass.Idle(0xB7BA, 22);
        pass.Step(0xB7BC, 32);
        pass.Implied(0xB7BD);
        pass.Step(0xB7BF, 32);
        pass.Step(0xB7C1, 32);
        pass.Step(0xB7C2, 30, stack: -2);
        pass.Implied(0xB7C3);
        pass.Implied(0xB7C4);
        pass.Step(0xB7C6, 32);
        pass.Implied(0xB7C7);
        pass.Step(0xB7C9, 32);
        pass.Step(0xB7CD, 48);
        if (matchingLength) pass.Idle(0xB7D0, 22);
        else
        {
            pass.Step(0xB7CF, 16);
            pass.Implied(0xB7D0);
        }
        pass.Step(0xB7D1, 36, stack: 2);
        pass.Idle(0xB7D3, 22);
        pass.EndTest(Retired, 0xB7D5);
    }

    private ref struct Pass(SnesNtscCpuClock clock, int initialStack)
    {
        private int stackPointer = initialStack;
        private bool disarmed = clock.Scanline > 225 ||
            clock.Scanline == 225 && clock.HorizontalMasterCycles > 6;
        private X3TaskInterrupt? interrupt;
        private int cpu, deferred;

        public void Step(int next, int cycles, int last = 8, int stack = 0, bool implied = false)
        {
            stackPointer += stack;
            cpu += cycles;
            if (interrupt.HasValue)
            {
                deferred += cycles;
                return;
            }
            clock.AdvanceCpuWork(cycles - last);
            if (clock.Scanline < 225) disarmed = false;
            bool take = !disarmed && (clock.Scanline > 225 ||
                clock.Scanline == 225 && clock.HorizontalMasterCycles >= 6);
            clock.AdvanceCpuWork(take && implied ? 8 : last);
            if (!take) return;
            interrupt = new(next, stackPointer, clock.MasterCycles, implied, null);
        }

        public void Idle(int next, int cycles) => Step(next, cycles, 6);
        public void Implied(int next) => Step(next, 14, 6, implied: true);

        public void Start()
        {
            // $B730..B75D. Direct page zero, DBR $06. The indexed word
            // loads of the five-byte directory entry each add an idle.
            Idle(0xB732, 22);
            Step(0xB735, 24);
            Implied(0xB736);
            Step(0xB738, 32);
            Step(0xB73B, 24);
            Step(0xB73D, 32);
            Implied(0xB73E);
            Implied(0xB73F);
            Implied(0xB740);
            Step(0xB742, 32);
            Implied(0xB743);
            Step(0xB745, 32);
            Step(0xB749, 48);
            Implied(0xB74A);
            Step(0xB74D, 46);
            Implied(0xB74E);
            Step(0xB751, 46);
            Step(0xB753, 32);
            Step(0xB755, 32);
            Step(0xB758, 46);
            Step(0xB75A, 32);
            Step(0xB75B, 22, stack: -1);
            Step(0xB75D, 32);
        }

        public bool Suspend(bool copy, out X3StagingSlice result)
        {
            int poll = copy ? 0xB7D8 : 0xB75D;
            Step(poll + 3, 40, stack: -2);
            Step(poll + 4, 28, stack: 1);
            Step(poll + 5, 22, stack: -1);
            Step(0x8187, 46, stack: -2);
            Idle(0x8189, 22);
            // The actual BIT observes the pre-interrupt post. An NMI
            // accepted on BIT or BMI cannot change that branch result.
            if (interrupt.HasValue)
            {
                result = new(cpu + 472, interrupt, deferred, null);
                return true;
            }
            Step(0x818C, 32);
            Step(0x818E, 16);
            result = default;
            return false;
        }

        public void Return(bool copy)
        {
            // RTS at $8159 after a suspension or $818E after an open poll.
            int pc = copy ? 0xB7E0 : 0xB765;
            Step(pc, 42, 6, stack: 2);
            Step(pc + 1, 28, stack: 1);
            Step(pc + 2, 28, stack: 1);
        }

        public void Increment(int pc, bool wrapped)
        {
            Implied(pc + 1);
            if (!wrapped)
            {
                Idle(pc + 8, 22);
                return;
            }
            Step(pc + 3, 16);
            Step(pc + 6, 24);
            Step(pc + 8, 38);
        }

        public void EndTest(bool last, int positive)
        {
            if (last) Idle(0xB80C, 22);
            else
            {
                Step(positive, 16);
                Idle(positive + 3, 22);
            }
        }

        public X3StagingSlice Retire()
        {
            Step(0xB80D, 28, stack: 1);
            Step(0xB810, 24);
            Step(0xB812, 16);
            Step(0xB814, 32);
            Step(0xB816, 24);
            Step(0x815A, 24);
            return new(cpu, interrupt, null, interrupt.HasValue ? deferred : null)
            {
                RetiredAt = interrupt.HasValue ? null : clock.MasterCycles
            };
        }
    }
}
