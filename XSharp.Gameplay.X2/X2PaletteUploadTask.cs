using System.Buffers.Binary;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

internal enum X2PaletteGate : byte { Open, NoHealth, BelowX, AboveX, BelowY, AboveY }

internal readonly record struct X2PaletteFrame(ushort Address, ushort Source, byte Duration,
    byte Destination, byte Colors, bool Loop);

public readonly record struct X2PaletteUploadWork(int IntrinsicMasterCycles, bool Posted = false);

/// <summary>
/// Optional X2 USA ID $33 actor after duplicate admission. Visits account for
/// $01:F1BB through RTL, excluding the small-pool scan and $00:F7D6 trampoline.
/// The optional video observer receives the same row as the $A1 request.
/// The task retains no colours and does not use an elapsed-field count.
/// </summary>
[Serializable]
public sealed class X2PaletteUploadTask
{
    public byte Selector { get; }
    public ushort Instruction { get; private set; }
    public byte Remaining { get; private set; }
    public byte DestinationOffset { get; private set; }
    public byte ColorCount { get; private set; }

    /// <summary>Routine 2 awaits its first write. Supply +14 and +13 to resume routine 4.</summary>
    public X2PaletteUploadTask(byte selector, ushort instruction = 0, byte remaining = 0)
    {
        if (instruction == 0 ? remaining != 0 : instruction < 0x8000 || remaining == 0)
            throw new ArgumentException("Expected a waiting or active X2 palette animation.");
        Selector = selector;
        Instruction = instruction;
        Remaining = remaining;
    }

    public X2PaletteUploadWork Visit(X2GraphicsTransferQueue queue, ReadOnlySpan<byte> bank05, ReadOnlySpan<byte> bank06,
        byte stage, ushort playerX, ushort playerY, byte health, bool animationPaused = false)
    {
        ArgumentNullException.ThrowIfNull(queue);
        if (bank05.Length != 0x8000 || bank06.Length != 0x8000)
            throw new ArgumentException("Expected complete X2 LoROM banks 05 and 06.");

        return Visit(queue, stage, Gate(bank06, Selector, playerX, playerY, health), animationPaused, bank05, null);
    }

    internal X2PaletteUploadWork Visit(X2GraphicsTransferQueue queue, X2EntryPalette entry,
        ushort x, ushort y, byte health)
    {
        if (queue.Video != null || entry.Task != this)
            throw new NotSupportedException("The X2 timing path requires its own palette task and no video sink.");
        return Visit(queue, 1, entry.Gate(x, y, health), false, [], entry);
    }

    private X2PaletteUploadWork Visit(X2GraphicsTransferQueue queue, byte stage, X2PaletteGate gate,
        bool animationPaused, ReadOnlySpan<byte> bank05, X2EntryPalette? entry)
    {
        bool initial = Instruction == 0;
        int clocks = 76; // $01:F1BB LDX and JMP.
        if (!initial)
        {
            if (stage == 8 && queue.UsedUnits != 0)
                return new(clocks + 162); // $F211..F21F.
            clocks += stage == 8 ? 112 : 70;
        }

        clocks += 46; // $F1FA or $F216 JSR $F224.
        int blocked = GateClocks(gate);
        if (blocked != 0)
            return new(clocks + blocked + (initial ? 60 : 66));
        clocks += 618 + (initial ? 130 : 48);

        if (!initial)
        {
            if (animationPaused)
                return new(clocks + 170); // $08:C92E checks $1F2C before DEC.
            if (Remaining > 1)
            {
                Remaining--;
                return new(clocks + 230);
            }
        }

        var frame = entry?.Next(Instruction) ?? Next(bank05);
        clocks += initial ? 668 : frame.Loop ? 662 : 442;

        // $C981..C9B7. Both indirect reads use 8-bit Y, with the extra
        // internal cycle when indexing carries into the next page.
        clocks += 484 + 234 * frame.Colors + 198;
        if ((frame.Address & 255) == 255)
            clocks += 6;
        for (int i = 0; i < frame.Colors; i++)
            if ((frame.Source & 255) + 2 * i > 255)
                clocks += 6;

        Instruction = frame.Address;
        Remaining = frame.Duration;
        DestinationOffset = frame.Destination;
        ColorCount = frame.Colors;
        queue.Video?.StageColors(frame.Source, DestinationOffset, ColorCount);
        queue.RequestPalette(); // $C9B2 INC $A1.
        return new(clocks, Posted: true);
    }

    private X2PaletteFrame Next(ReadOnlySpan<byte> bank05)
    {
        bool loop = false;
        int header = Word(bank05, Selector * 2) - 0x8000;
        if ((uint) header > bank05.Length - 2)
            throw new InvalidDataException("Palette header leaves bank 05.");
        int instruction;
        if (Instruction == 0)
        {
            instruction = header + 2;
        }
        else
        {
            instruction = Instruction - 0x8000 + 3;
            int duration = Word(bank05, instruction) & 255;
            if (duration == 0)
            {
                // $C94B increments to the signed offset before adding it.
                instruction++;
                instruction += unchecked((short) Word(bank05, instruction));
                loop = true;
            }
        }

        int source = Word(bank05, instruction + 1);
        int colors = bank05[header + 1];
        if (instruction < 0 || bank05[instruction] == 0 || colors == 0 || colors > 128 ||
            source < 0x8000 || source + 2 * colors > 0x10000)
            throw new InvalidDataException("Unsupported X2 animated palette entry.");

        return new((ushort)(instruction + 0x8000), (ushort)source, bank05[instruction], bank05[header], (byte)colors, loop);
    }

    internal static X2PaletteGate Gate(ReadOnlySpan<byte> bank06, byte selector, int x, int y, byte health)
    {
        if ((health & 127) == 0)
            return X2PaletteGate.NoHealth;
        int gate = 0x6E5B + 8 * selector;
        if (x < Word(bank06, gate)) return X2PaletteGate.BelowX;
        if (x >= Word(bank06, gate + 2)) return X2PaletteGate.AboveX;
        if (y < Word(bank06, gate + 4)) return X2PaletteGate.BelowY;
        if (y >= Word(bank06, gate + 6)) return X2PaletteGate.AboveY;
        return X2PaletteGate.Open;
    }

    internal static int GateClocks(X2PaletteGate gate) => gate switch
    {
        X2PaletteGate.Open => 0,
        X2PaletteGate.NoHealth => 178,
        X2PaletteGate.BelowX => 420,
        X2PaletteGate.AboveX => 482,
        X2PaletteGate.BelowY => 584,
        X2PaletteGate.AboveY => 646,
        _ => throw new ArgumentOutOfRangeException(nameof(gate))
    };

    private static ushort Word(ReadOnlySpan<byte> bank, int offset)
    {
        if ((uint) offset > bank.Length - 2)
            throw new InvalidDataException("Palette metadata leaves its ROM bank.");
        return BinaryPrimitives.ReadUInt16LittleEndian(bank[offset..]);
    }
}
