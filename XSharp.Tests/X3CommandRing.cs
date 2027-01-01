using Xunit;

namespace XSharp.Tests;

// The return clock consumes the low byte of each pair at $7E:2409.
// An emitted command and the later external acknowledgement are distinct.
internal sealed class X3CommandRing
{
    private readonly byte[] entries = new byte[32];
    private byte write, read;

    public byte Cursor => write;
    public int Requests { get; private set; }
    public int Accepted { get; private set; }

    public X3CommandRing(ReadOnlySpan<byte> initial)
    {
        write = initial[0x9D3];
        read = initial[0x9D4];
        Assert.Equal(write, read);
        Assert.Equal(0, write & ~0x1E);
    }

    private static byte Next(int offset) => (byte)((offset + 2) & 31);

    public void Submit(byte command)
    {
        if (Next(write) == read) throw new InvalidOperationException("Command ring is full.");
        entries[write] = command;
        write = Next(write);
        Requests++;
    }

    public void Compare(int sample, ReadOnlySpan<byte> expected)
    {
        Assert.True((expected[0x9D3], expected[0x9D4]) == (write, read),
            $"Task {sample}. Expected command cursors {expected[0x9D3]},{expected[0x9D4]}, got {write},{read}.");
        for (int at = read; at != write; at = Next(at))
            Assert.True(expected[0x9A2 + at] == entries[at],
                $"Task {sample} slot {at}. Expected {expected[0x9A2 + at]:X2}, got {entries[at]:X2}.");
    }

    public void Publish(Span<byte> ram)
    {
        ram[0x9D3] = write;
        ram[0x9D4] = read;
        for (int at = read; at != write; at = Next(at))
            ram[0x9A2 + at] = entries[at];
    }

    public void Respond(bool? ready)
    {
        if (read == write) return;
        if (ready == null) throw new InvalidDataException("Expected a port response.");
        if (!ready.Value) return;
        read = Next(read);
        Accepted++;
    }
}
