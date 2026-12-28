using System;
using System.Collections.Generic;

namespace XSharp.Engine.Parity;

/// <summary>Unsuccessful reads of $7F5E before each ready response, supplied by the device.</summary>
internal readonly record struct X3Cx4BusyReads(int BeforeMask, int BeforeTrigger, int AfterTrigger);

internal readonly record struct X3SpriteCall(int CallerReturn, int EmitReturn, int Slot, byte Event);

internal sealed record X3SpriteTaskResume(int CpuToFinalPoll, IReadOnlyList<X3SpriteCall> Records,
    int? InterruptedRecord, X3TaskResume Task);

internal ref partial struct X3TaskReturnClock
{
    /// <summary>
    /// X3 USA $03:8DAE. The three setup calls have returned. The caller supplies
    /// the actual six pointer lists, the current flags, and independent CX4
    /// waits. Time the CPU through the next $00:9987 fetch. This does not
    /// estimate the device's execution speed or draw anything.
    /// </summary>
    public static X3SpriteTaskResume ResumeFromSpriteLists(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<byte> tilePayloads, X3PadSample admitted, X3PadSample discarded = default,
        X3Cx4BusyReads waits = default, bool? portReady = null)
    {
        var path = new X3TaskReturnClock(clock, memory, discarded.First, discarded.Second, Entry.SpriteLists, 0x135);
        var transfers = path.PlanNormal(tilePayloads, admitted, portReady);
        return path.SubmitSprites(path.ValidateLists(waits), waits, transfers, admitted);
    }

    private X3SpriteTaskResume SubmitSprites(int records, X3Cx4BusyReads waits, NormalWork transfers, X3PadSample admitted)
    {
        var calls = new List<X3SpriteCall>(records);
        int? interrupted = null;
        SpriteHeader();
        ListGroup(0, 0x038EB3, 0x038DDA, calls, ref interrupted);
        FixedSlots(calls, ref interrupted);
        ListGroup(3, 0x038EF9, 0x038DE3, calls, ref interrupted);
        CommandStart(waits);
        int prefix = cpu;
        CommandTail();
        return new(prefix, calls.AsReadOnly(), interrupted, Resume(transfers, admitted));
    }

    private int ValidateLists(X3Cx4BusyReads waits)
    {
        // Keep both the complete submission and the masked interval within
        // the single-edge model. In particular an edge during the mask must
        // still be in VBlank when $4200 is restored.
        if (waits.BeforeMask is < 0 or > 512 || waits.BeforeTrigger < 0 || waits.AfterTrigger < 0 ||
            (long)waits.BeforeTrigger + waits.AfterTrigger > 512)
            throw new ArgumentOutOfRangeException(nameof(waits));
        int records = memory[0x9E6] == 0 ? 0 : 1;
        for (int i = 0; i < 3; i++)
        {
            int slot = ArmorSlot(i);
            if (memory[slot] != 0 && memory[slot + 14] != 0) records++;
        }
        for (int group = 0; group < 6; group++)
        {
            int count = memory[0xE8 + group];
            if (count > 32)
                throw new NotSupportedException("A sprite list exceeds its 32 word pointers.");
            for (int n = 0; n < count; n++)
                if (ListPointer(group, n) is < 0x9D8 or > 0x1FE7)
                    throw new NotSupportedException("The submitted actor must fit in low WRAM.");
            records += count;
        }
        // $6220 + 64 * 16 is the count byte itself.
        if (records > 64)
            throw new NotSupportedException("CX4 output records overlap the sprite header.");
        return records;
    }

    private int ListPointer(int group, int n) => Word(0x700 + group * 64 + 2 * n);

    private static int ArmorSlot(int index) => index switch { 0 => 0xB08, 1 => 0xB28, _ => 0xAE8 };

    private void SpriteHeader()
    {
        Step(0x038DB1, 40); // Camera X, Y and reservation.
        Step(0x038DB4, 40);
        Step(0x038DB7, 40);
        Step(0x038DBA, 40);
        Step(0x038DBC, 24);
        Step(0x038DBF, 32);
        Step(0x038DC1, 24);
        Step(0x038DC4, 32);
        Step(0x038DC6, 22, 6);
        Step(0x038DC8, 32);
        Step(0x038DC9, 14, 6, implied: true);
        Step(0x038DCA, 14, 6, implied: true);
        Step(0x038DCD, 40);
        Step(0x038DCF, 22, 6);
        Step(0x038DD1, 24);
        Step(0x038DD4, 32);
        Step(0x038DD7, 32); // STZ $6620
    }

    private void ListGroup(int group, int start, int resume, List<X3SpriteCall> calls, ref int? interrupted)
    {
        Step(start, 46, stackDelta: -2);
        for (int i = 0; i < 3; i++)
        {
            int pc = start + i * 0x17;
            Step(pc + 2, 24); // Clear the current list index.
            for (int n = 0; ; n++)
            {
                Step(pc + 4, 16);
                Step(pc + 5, 20, 6); // XBA
                Step(pc + 7, 24);
                Step(pc + 9, 24);
                if (n == memory[0xE8 + group + i])
                {
                    Step(pc + 0x17, 22, 6);
                    break;
                }
                Step(pc + 11, 16);
                Step(pc + 12, 14, 6, implied: true);
                Step(pc + 13, 14, 6, implied: true);
                Step(pc + 16, 46); // LDX list,Y. No second draw test.
                SpriteRecord(resume, pc + 19, ListPointer(group + i, n), calls, ref interrupted);
                Step(pc + 21, 38);
                Step(pc + 2, 22, 6);
            }
        }
        Step(resume, 42, 6, stackDelta: 2);
    }

    private void FixedSlots(List<X3SpriteCall> calls, ref int? interrupted)
    {
        Step(0x038F3F, 46, stackDelta: -2);
        for (int i = 0; i < 3; i++)
        {
            int pc = 0x038F3F + i * 16;
            int slot = ArmorSlot(i);
            Step(pc + 3, 32);
            if (memory[slot] == 0)
            {
                Step(pc + 16, 22, 6);
                continue;
            }
            Step(pc + 5, 16);
            Step(pc + 8, 32);
            if (memory[slot + 14] == 0)
            {
                Step(pc + 16, 22, 6);
                continue;
            }
            Step(pc + 10, 16);
            Step(pc + 13, 24);
            SpriteRecord(0x038DDD, pc + 16, slot, calls, ref interrupted);
        }
        Step(0x038DDD, 42, 6, stackDelta: 2);

        Step(0x038FE2, 46, stackDelta: -2);
        Step(0x038FE5, 24);
        Step(0x038FE7, 30);
        if (memory[0x9E6] == 0)
            Step(0x038FEC, 22, 6);
        else
        {
            Step(0x038FE9, 16);
            SpriteRecord(0x038DE0, 0x038FEC, 0x09D8, calls, ref interrupted);
        }
        Step(0x038DE0, 42, 6, stackDelta: 2);
    }

    private void SpriteRecord(int caller, int resume, int slot, List<X3SpriteCall> calls, ref int? interrupted)
    {
        bool pending = !interrupt.HasValue;
        // $03:8F70 builds a 16-byte record. Each Step describes the next PC
        // and the instruction just completed. Track both nested stack saves.
        Step(0x038F70, 46, stackDelta: -2);
        Step(0x038F72, 16);
        Step(0x038F73, 20, 6);
        Step(0x038F76, 32);
        Step(0x038F79, 46);
        Step(0x038F7B, 22, 6);
        Step(0x038F7E, 24);
        for (int pc = 0x038F7F; pc <= 0x038F83; pc++)
            Step(pc, 14, 6, implied: true); // Four shifts and TAY.
        Step(0x038F85, 22, 6);
        Step(0x038F87, 30);
        Step(0x038F89, 16);
        Step(0x038F8C, 38);
        Step(0x038F8E, 30);
        Step(0x038F90, 16);
        Step(0x038F93, 38);
        Step(0x038F95, 30);
        Step(0x038F98, 38);
        Step(0x038F9A, 22, 6);
        Step(0x038F9C, 38);
        Step(0x038F9F, 46);
        Step(0x038FA1, 38);
        Step(0x038FA4, 46);
        Step(0x038FA5, 30, stackDelta: -2); // PHX
        SpriteIndex(0x038FA5);
        Step(0x038FB5, 48); // Directory in bank $0D.
        Step(0x038FB7, 32);
        Step(0x038FBB, 48);
        Step(0x038FBD, 32);
        Step(0x038FBE, 36, stackDelta: 2); // PLX
        Step(0x038FBF, 30, stackDelta: -2); // PHY
        SpriteIndex(0x038FBF);
        Step(0x038FCD, 56); // LDA [$1C],Y
        Step(0x038FCF, 32);
        Step(0x038FD0, 14, 6, implied: true);
        Step(0x038FD2, 56);
        Step(0x038FD4, 32);
        Step(0x038FD5, 36, stackDelta: 2); // PLY
        Step(0x038FD7, 32);
        Step(0x038FDA, 46);
        Step(0x038FDC, 32);
        Step(0x038FDF, 46);
        Step(0x038FE1, 22, 6);
        Step(resume, 42, 6, stackDelta: 2);
        if (pending && interrupt.HasValue)
            interrupted = calls.Count;
        calls.Add(new((caller - 1) & 0xFFFF, (resume - 1) & 0xFFFF, slot, memory[slot + 10]));
    }

    private void SpriteIndex(int pc)
    {
        Step(pc + 2, 38);
        Step(pc + 5, 24);
        Step(pc + 7, 32);
        Step(pc + 8, 14, 6, implied: true);
        Step(pc + 9, 14, 6, implied: true);
        Step(pc + 11, 32);
        Step(pc + 12, 14, 6, implied: true);
    }

    private void CommandStart(X3Cx4BusyReads waits)
    {
        Step(0x038DE4, 22, stackDelta: -1);
        Step(0x038DE6, 22, 6);
        Step(0x038DE8, 16);
        Step(0x038DEA, 16);
        Step(0x038DEC, 16);
        Step(0x7E26A0, 62, stackDelta: -3);
        Step(0x7E26B5, 30, 6); // BRL
        Step(0x7E26B6, 22, stackDelta: -1);
        for (int i = 0; ; i++)
        {
            Step(0x7E26BA, 40);
            Step(0x7E26BC, 16);
            if (i == waits.BeforeMask)
            {
                Step(0x7E26BE, 16);
                break;
            }
            Step(0x7E26B6, 22, 6);
        }
        Step(0x7E26C2, 40);
        Step(0x7E26C4, 16);
        Step(0x7E26C8, 38, 6); // STA $004200

        // NMI disabled. PLA, payload, selector, second poll, trigger,
        // unsuccessful completion polls. CommandTail owns the final read.
        stack++;
        int masked = 28 + 40 + 16 + 40 + 14 + 40 + 72 + 14 + 40 +
            78 * (waits.BeforeTrigger + waits.AfterTrigger);
        cpu += masked;
        clock.AdvanceCpuWork(masked);
    }
}
