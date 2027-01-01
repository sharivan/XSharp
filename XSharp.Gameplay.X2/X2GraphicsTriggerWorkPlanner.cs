using System.Buffers.Binary;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

public readonly record struct X2TriggerView(byte Stage, ushort PlayerX, ushort PlayerY, ushort CameraX, ushort CameraY)
{
    public byte Checkpoint { get; init; }
}
[XSharp.Serialization.Serializable]
public readonly record struct X2GraphicsTrigger(byte Id, byte Packed, byte Routine, byte Side,
    ushort X, ushort Y, bool Linked, ushort PlacementAddress = 0, byte Slot = byte.MaxValue);
public readonly record struct X2GraphicsTriggerVisit(int IntrinsicMasterCycles, bool Retired, byte Side = 0,
    byte? LoadSet = null, byte? Palette = null, int BoundWrites = 0)
{
    /// <summary>A positive header skipped by the held trigger scan at $D089.</summary>
    public bool Held { get; init; }
    public byte? CheckpointWrite { get; init; }

    // The camera event aliases +4..+9 with a ROM pointer and two bounds.
    // Expose the three words even on retirement, before slot reuse.
    internal (ushort Pointer, ushort Far, ushort Near)? CameraScratch { get; init; }

    internal X2GraphicsTrigger Retain(X2GraphicsTrigger actor)
    {
        if (Retired) throw new InvalidOperationException("A retired trigger has no next visit.");
        if (Held) return actor;
        if (actor.Id == 0x0B) return actor with { Routine = 1, Side = Side };
        if (CameraScratch is not { } words)
            return actor with { Routine = 2, Side = Side };
        // The shared marker view reads integer positions at +5 and +8.
        ushort x = unchecked((ushort) ((words.Pointer >> 8) | words.Far << 8));
        return actor with { Routine = 2, X = x, Y = words.Near };
    }
}

/// <summary>
/// Optional X2 USA camera-lock and streamed graphics work. Input is the live
/// trigger before dispatch, plus the resolved camera and player position.
/// Hosts may consume the emitted commands directly or observe the equivalent
/// engine crossings. Applying both would register the same request twice.
/// </summary>
public static class X2GraphicsTriggerWorkPlanner
{
    // $CF2F..CF39 when $1F29 is clear, or $CF3C..CF46 when $1F2A is clear.
    public const int NormalPoolSelectionMasterCycles = 54;

    // $CF49..CF4E only when the three $0AE8..0B47 slots are empty.
    public const int EmptyAuxiliaryMasterCycles = 796;

    /// <summary>$CF46 JSR $D05E through arrival at $CF49. Includes all supplied Visit costs.</summary>
    public static int ScanNormal(ReadOnlySpan<X2GraphicsTriggerVisit> handlers)
    {
        if (handlers.Length > 16)
            throw new ArgumentOutOfRangeException(nameof(handlers));
        int clocks = 92 + 16 * 194 - 6 + 64;
        foreach (var handler in handlers)
        {
            if (handler.IntrinsicMasterCycles <= 0)
                throw new ArgumentOutOfRangeException(nameof(handlers));
            clocks = checked(clocks + 114 + 104 + handler.IntrinsicMasterCycles);
        }
        return clocks;
    }

    public static X2GraphicsTriggerVisit Visit(X2GraphicsTrigger actor, X2TriggerView view,
        ReadOnlySpan<byte> bank02, ReadOnlySpan<byte> bank06) => Visit(actor, view, bank02, bank06, null);

    internal static X2GraphicsTriggerVisit Visit(X2GraphicsTrigger actor, X2TriggerView view,
        ReadOnlySpan<byte> bank02, ReadOnlySpan<byte> bank06, X2GraphicsTransferQueue? queue,
        ReadOnlySpan<byte> colors = default, Span<byte> memory = default)
    {
        if (actor.Id == 0x0B) return Checkpoint(actor, view);
        if (actor.Routine is not (0 or 2))
            throw new NotSupportedException("Unknown X2 trigger routine.");
        if (actor.Id == 0)
            return CameraLock(actor, view, bank02);
        if (actor.Id is not (0x15 or 0x18 or 0x17 or 0x1A) || actor.Side is not (0 or 2))
            throw new NotSupportedException("Expected an X2 object or palette splitter.");

        // $01:FD77 selects the coordinate via $06:F1B8. CMP uses the
        // sign bit, with equality belonging to the positive side.
        bool acrossX = actor.Id is 0x15 or 0x17;
        bool negative = acrossX ? Negative(view.PlayerX, actor.X) : Negative(view.PlayerY, actor.Y);
        byte side = negative ? (byte) 2 : (byte) 0;
        int clocks = 234 + 270;
        byte? load = null, palette = null;
        if (actor.Routine == 0 || actor.Side == side)
        {
            // $FD39 makes an extra side test before entering the normal handler.
            if (actor.Routine == 0)
                clocks += negative ? 424 : 384;
            clocks += 110;
        }
        else
        {
            byte selector = (byte) (negative ? actor.Packed >> 4 : actor.Packed & 15);
            clocks += negative ? 316 + 370 : 308 + 204;
            if (actor.Id is 0x15 or 0x18)
            {
                load = selector;
                clocks += 762; // $00:AD18 through RTL. The later $AD38 visit is separate.
            }
            else
            {
                palette = selector;
                clocks += PaletteCommand(bank06, view.Stage, selector, queue, colors, memory);
            }
        }

        // $D813 checks lifetime after the command, even on a crossing.
        bool outsideX = unchecked((ushort) (actor.X - view.CameraX + 64)) >= 384;
        bool retired = outsideX || unchecked((ushort) (actor.Y - view.CameraY + 64)) >= 352;
        clocks += outsideX ? 420 : 568;
        if (retired) clocks += 56 + Clear(actor.Linked);
        return new(clocks, retired, side, load, palette);
    }

    // $01:FC64 keeps the axis in +02 after its first visit. The
    // checkpoint filter runs once. $FC91 tests the unsigned carry,
    // so equality belongs to the reverse crossing.
    private static X2GraphicsTriggerVisit Checkpoint(X2GraphicsTrigger actor, X2TriggerView view)
    {
        if (actor.Routine > 1 || (actor.Routine == 1 && actor.Side is not (0 or 64)))
            throw new NotSupportedException("Unexpected X2 checkpoint state.");
        byte target = (byte)(actor.Packed & 63);
        byte axis = actor.Side;
        int clocks = 0;
        if (actor.Routine == 0)
        {
            if (target <= view.Checkpoint)
                return new((target == view.Checkpoint ? 222 : 232) + Clear(actor.Linked), true);
            axis = (byte)(actor.Packed & 64);
            clocks += 230;
        }
        bool positive = axis == 0 ? view.PlayerX > actor.X : view.PlayerY > actor.Y;
        clocks += axis == 0 ? 444 : 428;
        if (positive == ((actor.Packed & 128) == 0))
            return new(clocks + Clear(actor.Linked), true) { CheckpointWrite = target };

        bool outsideX = unchecked((ushort)(actor.X - view.CameraX + 64)) >= 384;
        bool expired = outsideX || unchecked((ushort)(actor.Y - view.CameraY + 64)) >= 352;
        clocks += outsideX ? 270 : 418;
        return expired ? new(clocks + Clear(actor.Linked), true) : new(clocks + 18, false, axis);
    }

    internal static int PaletteCommand(ReadOnlySpan<byte> bank, int stage, int selector,
        X2GraphicsTransferQueue? queue, ReadOnlySpan<byte> colors = default, Span<byte> memory = default)
    {
        // $00:B1A8 uses DB=$06 and jumps past the alternate-stage selection.
        // Every three-byte descriptor copies 16 colours. The terminator
        // requests CGRAM even if no rows precede it.
        const int table = 0x1DD1;
        int list = Word(bank, table + 2 * stage);
        int offset = table + Word(bank, table + list + 2 * selector);
        int clocks = 744 + 224;
        while (true)
        {
            ushort source = Word(bank, offset);
            if (source == 0xFFFF) break;
            // $B21D..B22D copies a row from bank $05 into the $0300
            // shadow. $B236 only requests the upload at the next NMI.
            int index = Word(bank, offset + 2) & 0xFF;
            queue?.Video?.StageColors(source, 2 * index, 16);
            if (!memory.IsEmpty)
            {
                colors.Slice(source - 0x8000, 32).CopyTo(memory.Slice(0x300, 512).Slice(2 * index));
                BinaryPrimitives.WriteUInt16LittleEndian(memory[0x10..], source);
                BinaryPrimitives.WriteUInt16LittleEndian(memory[0x12..], 5);
            }
            clocks += 4284;
            offset += 3;
        }
        queue?.RequestPalette();
        if (!memory.IsEmpty)
        {
            memory[0x1F1A] = (byte)selector;
            memory[0xA1]++;
        }
        return clocks;
    }

    private static X2GraphicsTriggerVisit CameraLock(X2GraphicsTrigger actor, X2TriggerView view, ReadOnlySpan<byte> bank)
    {
        // $02:EB1C. The static gate is cached by the actor on initialization.
        // Re-read its metadata without charging initialization on later visits.
        int gate = Gate(actor, view.Stage, bank);
        int right = Word(bank, gate), left = Word(bank, gate + 2);
        int bottom = Word(bank, gate + 4), top = Word(bank, gate + 6);
        return CameraLock(actor, view, (ushort)(0x8000 + gate), left, top, right, bottom, null, bank);
    }

    internal static X2GraphicsTriggerVisit CameraLock(X2GraphicsTrigger actor, X2TriggerView view,
        ushort pointer, int left, int top, int right, int bottom, int? commandCount, ReadOnlySpan<byte> bank = default)
    {
        int clocks = 298 + (actor.Routine == 0 ? 474 : 0);
        int writes = 0;
        if (view.PlayerX >= right) clocks += 232;
        else if (view.PlayerX < left) clocks += 294;
        else if (view.PlayerY >= bottom) clocks += 396;
        else if (view.PlayerY < top) clocks += 458;
        else
        {
            writes = commandCount ?? Commands(bank, pointer - 0x8000).Length;
            clocks += 598 + 432 * writes; // $EB77..EB94.
        }

        // $EB99 tests the rectangle against each expanded camera axis.
        clocks += 252;
        bool retired = Outside(view.CameraX, left, right, ref clocks);
        // $EBA2/$EBA8 always write the expanded X limits. $EBC5/$EBCB
        // replace both only when the horizontal test reaches the Y axis.
        int axis = retired ? view.CameraX : view.CameraY;
        if (!retired)
        {
            clocks += 192;
            retired = Outside(view.CameraY, top, bottom, ref clocks);
        }
        clocks += retired ? 126 + Clear(actor.Linked) : 64;
        return new(clocks, retired, BoundWrites: writes)
        {
            CameraScratch = (pointer, unchecked((ushort) (axis + 320)),
                unchecked((ushort) (axis - 64)))
        };
    }

    private static int Gate(X2GraphicsTrigger actor, byte stage, ReadOnlySpan<byte> bank)
    {
        int list = Word(bank, 0x6BE9 + 2 * stage) - 0x8000;
        int gate = Word(bank, list + 2 * actor.Packed) - 0x8000;
        if ((uint) gate > bank.Length - 9)
            throw new InvalidDataException("Invalid X2 camera lock.");
        return gate;
    }

    private static ReadOnlySpan<byte> Commands(ReadOnlySpan<byte> bank, int gate)
    {
        ReadOnlySpan<byte> commands = bank[(gate + 8)..];
        int length = commands.IndexOf((byte) 0);
        if (length < 0)
            throw new InvalidDataException("Unterminated X2 camera lock.");
        return commands[..length];
    }

    /// <summary>
    /// Apply a lock's $02:EB77 command list to the pending limits, after
    /// tracking this visit. Only use for an active gate. Visit already
    /// counted the work. $EB71 also sets the normal transition step to two.
    /// </summary>
    public static X2CameraLimits ReadCameraRequest(X2GraphicsTrigger actor, byte stage, ReadOnlySpan<byte> bank02,
        X2CameraLimits previous)
    {
        ArgumentNullException.ThrowIfNull(previous);
        if (actor.Id != 0)
            throw new ArgumentException("Expected an X2 camera lock.", nameof(actor));
        var limits = previous;
        foreach (byte command in Commands(bank02, Gate(actor, stage, bank02)))
        {
            int entry = 0x7AE4 + 4 * (command - 1);
            int value = Word(bank02, entry + 2);
            limits = Word(bank02, entry) switch
            {
                0x1E6E => limits with { MinX = value },
                0x1E70 => limits with { MaxX = value },
                0x1E78 => limits with { MinY = value },
                0x1E7E => limits with { MaxY = value },
                _ => throw new NotSupportedException("The X2 camera lock changed a non-limit field.")
            };
        }
        return limits;
    }

    private static bool Outside(int camera, int low, int high, ref int clocks)
    {
        if (Negative(high, camera - 64))
        {
            clocks += 106;
            return true;
        }
        if (Negative(high, camera + 320))
        {
            clocks += 160;
            return false;
        }
        bool past = !Negative(low, camera + 320);
        clocks += past ? 260 : 254;
        return past;
    }

    private static bool Negative(int a, int b) => unchecked((short) (a - b)) < 0;
    private static int Clear(bool linked) => linked ? 454 : 306; // $00:DB4B.

    private static ushort Word(ReadOnlySpan<byte> bank, int offset)
    {
        if (bank.Length != 0x8000 || (uint) offset > bank.Length - 2)
            throw new InvalidDataException("X2 trigger metadata leaves its bank.");
        return BinaryPrimitives.ReadUInt16LittleEndian(bank[offset..]);
    }
}
