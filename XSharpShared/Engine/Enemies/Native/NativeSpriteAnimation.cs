using System;
namespace XSharp.Enemies.Common.Native;

/// <summary>Native three-byte duration/flags/frame scripts, including relative end-marker loops.
/// The caller supplies revision-pinned metadata; no ROM, renderer or audio device is retained.</summary>
[XSharp.Serialization.Serializable]
public sealed class NativeSpriteAnimation
{
    public ushort ScriptAddress
    {
        get; private set;
    }
    public byte Remaining
    {
        get; private set;
    }
    public byte Flags
    {
        get; private set;
    }
    public byte Frame
    {
        get; private set;
    }

    /// <summary>Consume controller-owned event bits without clearing the script loop/end marker.</summary>
    public byte ConsumeEventFlags(byte mask = 0x7F)
    {
        byte consumed = (byte) (Flags & mask & 0x7F);
        Flags = (byte) (Flags & ~consumed);
        return consumed;
    }

    public void Set(int tableAddress, int selector, Func<int, bool, int> read)
    {
        ushort pointer = (ushort) (tableAddress + read(tableAddress + selector * 2, false));
        ReadFrame(tableAddress & 0xFF0000, pointer, read);
    }

    /// <summary>Replace the row and frame while preserving the live +$13 countdown.</summary>
    public void Rebind(int tableAddress, int selector, Func<int, bool, int> read)
    {
        byte ticks = Remaining;
        Set(tableAddress, selector, read);
        Remaining = ticks;
    }

    public void Advance(int bank, Func<int, bool, int> read)
    {
        Remaining--;
        if (Remaining != 0)
            return;
        ushort pointer = (ushort) (ScriptAddress + 3);
        if ((Flags & 128) != 0)
            pointer = (ushort) (pointer + (short) read(bank | pointer, false));
        ReadFrame(bank, pointer, read);
    }

    private void ReadFrame(int bank, ushort pointer, Func<int, bool, int> read)
    {
        ScriptAddress = pointer;
        Remaining = (byte) read(bank | pointer, true);
        Flags = (byte) read(bank | (ushort) (pointer + 1), true);
        Frame = (byte) (read(bank | (ushort) (pointer + 2), true) & 127);
    }
}
