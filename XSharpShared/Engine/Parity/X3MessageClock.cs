using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

/// <summary>
/// The X3 USA capsule text task runs between the player yield and $812E.
/// Track only the state needed to predict its bus time and queue lengths.
/// No glyph tile, script byte or recorded transfer is stored here.
/// </summary>
internal sealed class X3MessageClock
{
    internal enum Phase { Start, Initialize, Run, Character, Page, Delay, Scroll, Row, Finished }

    internal struct Progress
    {
        internal Phase Phase;
        internal int Address, Index, Wait, Speed, Batch, Scroll, Rows;
    }

    private readonly X3DialogueWindow.Scan scan;
    private readonly byte[] state;
    private readonly ReadOnlyMemory<byte> image;
    private readonly bool advance, start;
    private Progress task;

    internal int Cpu { get; private set; }

    public X3MessageClock(X3DialogueWindow.Scan scan, byte[] state, ReadOnlyMemory<byte> image,
        ushort pad, Progress task)
    {
        this.scan = scan;
        this.state = state;
        this.image = image;
        this.task = task;
        start = (pad & 0x1000) != 0;
        advance = (pad & 0xF0F0) != 0;
    }

    private const int Bank = 0x39 * 0x8000;

    public static Progress Install(ReadOnlySpan<byte> state, ReadOnlySpan<byte> image)
    {
        int selector = state[0x1F46];
        if (state[0x60] != 1 || state[0x61] != 1 || state[0x62] != 0x24 || state[0x63] != 0xE6 ||
            state[0x66] != 255 || state[0x67] != 1 || selector >= 128 ||
            state[0x1F38] >= 64 || state[0x1F47] != 1 || state[0x1F48] != 2 || state[0x1F49] != 0 ||
            state[0x1F4B] != 0 || state[0x1FB3] != 0 || state[0x1F75] != 0 || state[0x1F76] != 0 ||
            image.Length < Bank + 0x8000)
            throw new NotSupportedException("Expected the ordinary capsule text task with a free font queue.");
        int pointer = BinaryPrimitives.ReadUInt16LittleEndian(image[(Bank + 0x41BC + 2 * selector)..]);
        if (pointer < 0x8000)
            throw new NotSupportedException("Expected a text program in bank $39.");
        return new() { Address = pointer, Wait = 1, Batch = 1, Speed = 1 };
    }

    private void Work(params ReadOnlySpan<int> clocks)
    {
        foreach (int value in clocks)
        {
            scan.Instruction(value);
            Cpu += value;
        }
    }

    private void Push()
    {
        scan.Instruction(22, stack: -1);
        Cpu += 22;
    }

    private void IndexedWord()
    {
        scan.Instruction(38, mode: X3DialogueWindow.Addressing.DirectIndexed);
        Cpu += 38;
    }

    private void Modify()
    {
        scan.Instruction(46, mode: X3DialogueWindow.Addressing.ModifyAbsolute);
        Cpu += 46;
    }

    private Progress Yield(Phase phase, int? delay = null)
    {
        Work(46); // JSR $8162 or $816E
        Push();
        Push();
        Push();
        if (delay.HasValue)
            Work(22, 20, 16, 22);
        else
            Work(22, 22, 24, 22);
        Work(24);
        IndexedWord();
        Work(14);
        IndexedWord();
        Work(22, 22);
        task.Wait = delay ?? 1;
        task.Phase = phase;
        return task;
    }

    // $E921 fetches with an eight-bit Y. The effective address crossing a
    // page adds an idle cycle immediately after the direct-page operand.
    private byte Fetch()
    {
        int address = task.Address + task.Index;
        if (address > 0xFFFF || task.Index > 255)
            throw new NotSupportedException("The message reader crossed its bank or wrapped Y.");
        Work(46, 40, 28);
        if ((address >> 8) == (task.Address >> 8))
            Work(40);
        else
        {
            scan.Instruction(46, mode: X3DialogueWindow.Addressing.IndirectIndexed);
            Cpu += 46;
        }
        Work(14, 28, 42);
        task.Index++;
        return image.Span[Bank + (address & 0x7FFF)];
    }

    private void Font()
    {
        // $813C sets S and enters $E624. $873B appends resource $0E.
        Work(24, 16, 30, 30, 20, 30, 14, 46);
        Work(22, 46, 32, 16, 22, 42, 32, 16, 16, 46);
        Work(22, 40, 32, 16, 24, 22, 48, 24, 16, 46);
        for (int i = 0; i < 3; i++)
            Work(32, 14, 14, 48);
        Work(32, 14, 32, 32, 22, 14, 42);
        Work(32, 46, 32, 46, 32, 46, 22, 24, 38, 16, 38, 22);
        Work(14, 16, 14, 22, 22, 48, 24, 22, 22, 24, 42);

        QueueFont(state);
    }

    internal static void QueueFont(Span<byte> state)
    {
        int cursor = state[0xA4];
        if (cursor > 247 || (cursor & 7) != 0)
            throw new NotSupportedException("No room for the font in the general queue.");
        BinaryPrimitives.WriteUInt16LittleEndian(state[(0x503 + cursor)..], 0x900);
        state[0xA4] += 8;
    }

    private void Inline(int length)
    {
        int cursor = state[0xA5];
        if (cursor + length + 4 > 255)
            throw new NotSupportedException("The message would wrap the inline queue.");
        state[0x603 + cursor] = (byte)length;
        state[0xA5] = (byte)(cursor + length + 4);
    }

    private void Glyph()
    {
        // $E679 emits one two-byte tile, then checks the remaining batch.
        Work(24, 38, 24, 38, 16, 38, 22, 32, 32, 14, 24, 24, 24, 46, 54);
        Work(22, 16, 38, 14, 14, 16, 24, 32, 22, 32, 16);
        Inline(2);
        Modify();
    }

    private void Signal()
    {
        // $8579 queues the ordinary message command. The handler observes
        // only the low command class and the two ring cursors.
        Work(24, 16, 16, 16, 32, 16);
        Push();
        Work(32, 22, 16, 46, 22, 16, 32, 38, 14, 38, 14, 14, 14, 16, 32, 42, 28, 24);
        int write = state[0x9D3];
        if ((write & ~0x1E) != 0)
            throw new NotSupportedException("Invalid command ring cursor.");
        state[0x9A2 + write] = 0x1E;
        state[0x9D3] = (byte)((write + 2) & 0x1E);
    }

    private void Poll() => Work(46, 32, 32, 16, 42); // $E972

    private Progress Scroll()
    {
        Work(22, 32, 22, 40, 24, 32, 32, 24, 32, 40, 24, 32);
        task.Scroll += 2;
        if ((task.Scroll & 7) != 0)
        {
            Work(16);
            return Yield(Phase.Scroll);
        }

        // $E866 clears one complete 32-tile row on every fourth step.
        Work(22, 32, 40, 24, 14, 24, 24, 14, 14, 24, 24, 46, 22, 16, 38, 16, 38);
        Push();
        Work(22, 24, 32);
        for (int tile = 0; tile < 32; tile++)
            Work(24, 46, 14, 14, 54, tile == 31 ? 16 : 22);
        Work(22, 28, 14, 16, 24);
        Inline(64);
        return Yield(Phase.Row);
    }

    public Progress Advance()
    {
        if (task.Wait != 1 || task.Phase == Phase.Finished)
            throw new InvalidOperationException("Expected a dispatched message task.");
        if (task.Phase == Phase.Start)
        {
            Font();
            return Yield(Phase.Initialize);
        }

        // $814B restores the saved byte-width indices and returns into the script.
        Work(24, 16, 30, 22);
        IndexedWord();
        Work(14, 28, 28, 28, 42);
        switch (task.Phase)
        {
            case Phase.Initialize:
                Work(16, 38, 16, 24, 32, 16, 14, 14, 22, 48, 32, 32, 32, 40, 16);
                Work(32, 32, 40, 22, 32, 32, 38, 16, 32, 32);
                break;
            case Phase.Character:
                Work(32, 32, 16);
                if (start) Work(16, 16);
                else Work(22);
                Work(32, 24);
                task.Batch = start ? 8 : 1;
                break;
            case Phase.Page:
                Poll();
                if (!advance)
                    throw new NotSupportedException("An unacknowledged page needs a blinking prompt.");
                Work(22, 32, 46, 16, 24, 22, 16, 24, 24, 16, 38, 16, 38);
                Work(22, 32, 32, 14, 24, 24, 24, 46, 32, 46, 22, 14, 14, 16, 24, 42, 24);
                Inline(2);
                break;
            case Phase.Delay:
                Poll();
                if (!advance)
                    throw new NotSupportedException("A delayed page needs a counted wait.");
                Work(16);
                Fetch();
                Work(22, 32, 32, 32, 24);
                task.Batch = 1;
                break;
            case Phase.Scroll:
                Work(22);
                return Scroll();
            case Phase.Row:
                Modify();
                if (--task.Rows != 0)
                {
                    Work(22);
                    return Scroll();
                }
                Work(16, 32, 32, 16);
                return Yield(Phase.Run);
            case Phase.Run:
                Work(24);
                break;
        }

        while (true)
        {
            byte op = Fetch();
            Work(16);
            if (op < 128)
            {
                Work(22);
                Glyph();
                if (--task.Batch > 0)
                {
                    Work(16, 24);
                    continue;
                }
                Work(22);
                if (task.Speed < 2)
                    throw new NotSupportedException("Expected a paced capsule glyph.");
                Signal();
                Poll();
                if (advance) Work(16, 16);
                else Work(22);
                Work(14);
                return Yield(Phase.Character, advance ? 1 : task.Speed);
            }

            Work(16, 24, 16);
            if (op >= 192)
            {
                Work(22, 16, 14, 14, 16, 24, 32, 16, 14, 38, 24);
                continue;
            }
            Work(16, 16, 14, 14, 46);
            switch (op)
            {
                case 0x80: // Rebase Y on the next line.
                    Work(22, 32, 24, 24, 24, 32, 32, 14, 32, 32, 22, 16, 24);
                    task.Address += task.Index;
                    task.Index = 0;
                    break;
                case 0x81:
                    Modify();
                    return Yield(Phase.Page);
                case 0x82:
                    Work(32, 32, 16, 32, 32, 24, 22, 24, 30, 22);
                    task.Phase = Phase.Finished;
                    task.Wait = 0;
                    return task;
                case 0x86:
                    Modify();
                    task.Rows = Fetch();
                    if (task.Rows == 0) task.Rows = 256;
                    Work(32);
                    return Scroll();
                case 0x87:
                    Modify();
                    return Yield(Phase.Delay);
                case 0x88:
                    task.Speed = Fetch();
                    Work(24, 24);
                    break;
                case 0x89:
                    Fetch();
                    Work(24);
                    Fetch();
                    Work(24, 22, 32, 24, 14, 14, 14, 32, 32, 32, 22, 24);
                    break;
                case 0x8A:
                    Modify();
                    return Yield(Phase.Run);
                default:
                    throw new NotSupportedException("Unknown capsule message command.");
            }
        }
    }
}
