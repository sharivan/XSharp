using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Capsule subset of the X3 text task00:E624..E97A. Emits ordered BG3
/// tilemap operations, without a renderer, device, ROM or implicit input polling.
/// The enclosing actor2A owns window masks and the longer1F3F printing lifetime.</summary>
[Serializable]
public sealed class X3CapsuleDialogueTextControl
{
    public enum Phase { Start, StartupWait, Run, CharacterWait, PageWait, DelayFirstWait, DelayWait, Scroll, ScrollAfterRow, ScrollTailWait, Finished }
    public enum CommandKind { WriteTile, ClearRow, Scroll }
    [Serializable]
    public readonly record struct Command(CommandKind Kind, ushort Address, ushort Value);
    public readonly record struct Input(bool AdvanceRequested = false, bool StartHeld = false,
        bool SuppressSoundAndTailWait = false, bool SlowScroll = false, byte Frame = 0,
        bool HighPriorityGlyphs = false, bool ResourceQueueBlocked = false, bool PreserveScrollState = false);
    public readonly record struct Update(IReadOnlyList<Command> Commands, byte? SoundCommand = null, bool RequestFont = false, bool Finished = false);
    [Serializable]
    public readonly record struct State(string ProgramSha256, int Position, Phase Phase, ushort WaitRemaining,
        byte CharacterDelay, byte BatchRemaining, ushort CursorBase, ushort Column, byte Attributes,
        ushort ScrollOffset, ushort LastRenderedScroll, ushort ScrollRows, byte Mouth, byte Visible);

    private readonly byte[] program;
    public State Snapshot { get; private set; }
    public bool Active => Snapshot.Phase != Phase.Finished;
    private static readonly Update Empty = new(Array.Empty<Command>());

    public X3CapsuleDialogueTextControl(ReadOnlySpan<byte> program, ushort initialScrollOffset = 0, ushort lastRenderedScroll = 0,
        byte initialMouth = 0, byte initialVisible = 0)
    {
        ValidateProgram(program);
        this.program = program.ToArray();
        Snapshot = new(Convert.ToHexString(SHA256.HashData(program)), 0, Phase.Start, 0, 1, 1,
            0, 0, 0, initialScrollOffset, lastRenderedScroll, 0, initialMouth, initialVisible);
    }

    /// <summary>Execute until the next cooperative scheduler yield. A native
    /// zero delay passed to816E represents256 updates, while character speed0
    /// bypasses the yield entirely. AdvanceRequested maps E972's input predicate.</summary>
    public Update Advance(Input input = default)
    {
        if (!Active) return Empty;
        bool advance = input.AdvanceRequested || input.StartHeld; // E972 also includes the Start bit.
        List<Command> commands = null;
        byte? sound = null;
        void Emit(CommandKind kind, ushort address, ushort value) => (commands ??= []).Add(new(kind, address, value));
        Update Result(bool font = false, bool finished = false) => new(commands ?? (IReadOnlyList<Command>)Array.Empty<Command>(), sound, font, finished);
        if (Snapshot.WaitRemaining != 0)
        {
            Snapshot = Snapshot with { WaitRemaining = (ushort)(Snapshot.WaitRemaining - 1) };
            if (Snapshot.WaitRemaining != 0) return Empty;
        }
        for (int budget = 0; budget <= program.Length * 2 + 8; budget++)
        {
            switch (Snapshot.Phase)
            {
                case Phase.Start:
                    if (input.ResourceQueueBlocked) return Empty;
                    Yield(Phase.StartupWait, 1);
                    return Result(font: true);
                case Phase.StartupWait:
                    Snapshot = Snapshot with { Phase = Phase.Run, Visible = 0, Mouth = 0 };
                    if (!input.PreserveScrollState)
                    {
                        Snapshot = Snapshot with { ScrollOffset = 0, LastRenderedScroll = 0 };
                        Emit(CommandKind.Scroll, 0, 0);
                    }
                    break;
                case Phase.CharacterWait:
                    Snapshot = Snapshot with { Phase = Phase.Run, BatchRemaining = input.StartHeld ? (byte)8 : (byte)1 };
                    break;
                case Phase.PageWait:
                    if (!advance)
                    {
                        Emit(CommandKind.WriteTile, GlyphAddress, (input.Frame & 16) != 0 ? (ushort)0x2025 : (ushort)0x2000);
                        Yield(Phase.PageWait, 1);
                        return Result();
                    }
                    Snapshot = Snapshot with { Phase = Phase.Run, Mouth = 0 };
                    Emit(CommandKind.WriteTile, GlyphAddress, 0x2000);
                    break;
                case Phase.DelayFirstWait:
                    byte delay = Fetch();
                    if (!advance)
                    {
                        Yield(Phase.DelayWait, delay == 0 ? 256 : delay);
                        return Result();
                    }
                    goto case Phase.DelayWait;
                case Phase.DelayWait:
                    // E8D6 resets from1F47, unlike the post-character Start override.
                    Snapshot = Snapshot with { Phase = Phase.Run, Mouth = 0, BatchRemaining = 1 };
                    break;
                case Phase.ScrollAfterRow:
                    Snapshot = Snapshot with { ScrollRows = (ushort)(Snapshot.ScrollRows - 1) };
                    if (Snapshot.ScrollRows == 0)
                    {
                        Snapshot = Snapshot with { Mouth = 0 };
                        if (!input.SuppressSoundAndTailWait)
                        {
                            Yield(Phase.ScrollTailWait, 1);
                            return Result();
                        }
                        Snapshot = Snapshot with { Phase = Phase.Run };
                    }
                    else Snapshot = Snapshot with { Phase = Phase.Scroll };
                    break;
                case Phase.ScrollTailWait:
                    Snapshot = Snapshot with { Phase = Phase.Run };
                    break;
                case Phase.Scroll:
                    if (input.SlowScroll && (input.Frame & 7) != 0)
                    {
                        Yield(Phase.Scroll, 1);
                        return Result();
                    }
                    ushort scroll = unchecked((ushort)(Snapshot.ScrollOffset + 2));
                    Snapshot = Snapshot with { ScrollOffset = scroll };
                    Emit(CommandKind.Scroll, 0, scroll);
                    if ((scroll & 0xFFF8) != (Snapshot.LastRenderedScroll & 0xFFF8))
                    {
                        Snapshot = Snapshot with { LastRenderedScroll = scroll };
                        Emit(CommandKind.ClearRow, (ushort)((((scroll + 0xE0) & 0xFFF8) * 4 & 0x7FF) | 0x800), 0);
                        Yield(Phase.ScrollAfterRow, 1);
                    }
                    else Yield(Phase.Scroll, 1);
                    return Result();
                case Phase.Run:
                    byte opcode = Fetch();
                    if (opcode < 128)
                    {
                        Emit(CommandKind.WriteTile, GlyphAddress, (ushort)(opcode | Snapshot.Attributes << 8));
                        byte oldBatch = Snapshot.BatchRemaining;
                        Snapshot = Snapshot with { Column = unchecked((ushort)(Snapshot.Column + 1)),
                            BatchRemaining = (oldBatch & 128) == 0 ? unchecked((byte)(oldBatch - 1)) : oldBatch };
                        if ((oldBatch & 128) == 0 && Snapshot.BatchRemaining != 0) break;
                        if (Snapshot.CharacterDelay == 0)
                        {
                            Snapshot = Snapshot with { BatchRemaining = input.StartHeld ? (byte)8 : (byte)1 };
                            break;
                        }
                        if (Snapshot.CharacterDelay != 1 && !input.SuppressSoundAndTailWait) sound = 0x1E;
                        Yield(Phase.CharacterWait, advance ? 1 : Snapshot.CharacterDelay);
                        return Result();
                    }
                    if (opcode >= 192)
                    {
                        Snapshot = Snapshot with { Attributes = (byte)(((opcode & 15) * 4 & 0x1C) | (input.HighPriorityGlyphs ? 0x20 : 0)) };
                        break;
                    }
                    switch (opcode)
                    {
                        case 0x80:
                            Snapshot = Snapshot with { CursorBase = (ushort)(((Snapshot.CursorBase + 32) & 0x7FF) | 0x800), Column = 0 };
                            break;
                        case 0x81:
                            Snapshot = Snapshot with { Mouth = unchecked((byte)(Snapshot.Mouth + 1)) };
                            Yield(Phase.PageWait, 1);
                            return Result();
                        case 0x82:
                            Snapshot = Snapshot with { Phase = Phase.Finished, Visible = 0, Mouth = 1 };
                            return Result(finished: true);
                        case 0x86:
                            byte rows = Fetch();
                            Snapshot = Snapshot with { Phase = Phase.Scroll, ScrollRows = rows == 0 ? (ushort)256 : rows,
                                Mouth = unchecked((byte)(Snapshot.Mouth + 1)) };
                            break;
                        case 0x87:
                            Snapshot = Snapshot with { Mouth = unchecked((byte)(Snapshot.Mouth + 1)) };
                            Yield(Phase.DelayFirstWait, 1);
                            return Result();
                        case 0x88:
                            byte speed = Fetch();
                            Snapshot = Snapshot with { CharacterDelay = speed };
                            break;
                        case 0x89:
                            int cursor = Fetch() | Fetch() << 8;
                            Snapshot = Snapshot with { CursorBase = unchecked((ushort)(cursor + (Snapshot.ScrollOffset & 0x1F8) * 4)), Column = 0 };
                            break;
                        case 0x8B:
                            // $00:E90F consumes a byte and yields once,
                            // independently of the previous visibility.
                            byte visibility = Fetch();
                            Snapshot = Snapshot with { Visible = visibility };
                            Yield(Phase.Run, 1);
                            return Result();
                        case 0x8A:
                            Snapshot = Snapshot with { Visible = unchecked((byte)(Snapshot.Visible + 1)) };
                            Yield(Phase.Run, 1);
                            return Result();
                        default:
                            throw new InvalidDataException("Unsupported capsule text opcode.");
                    }
                    break;
                default:
                    throw new InvalidOperationException("Invalid X3 capsule text phase.");
            }
        }
        throw new InvalidDataException("Capsule text task failed to yield within its straight-line program.");
    }

    private ushort GlyphAddress => (ushort)(((Snapshot.CursorBase + Snapshot.Column + 32) & 0x7FF) | 0x800);
    private byte Fetch()
    {
        byte value = program[Snapshot.Position];
        Snapshot = Snapshot with { Position = Snapshot.Position + 1 };
        return value;
    }
    private void Yield(Phase next, int count) => Snapshot = Snapshot with { Phase = next, WaitRemaining = (ushort)count };

    private static int ArgumentCount(byte opcode) => opcode switch
    {
        < 128 or >= 192 or 0x80 or 0x81 or 0x82 or 0x8A => 0,
        0x86 or 0x87 or 0x88 or 0x8B => 1,
        0x89 => 2,
        _ => throw new InvalidDataException($"Unreviewed capsule text opcode {opcode:X2}.")
    };
    internal static void ValidateProgram(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length is < 1 or > 1024) throw new InvalidDataException("Invalid capsule text program size.");
        for (int pc = 0; pc < bytes.Length;)
        {
            byte opcode = bytes[pc++];
            pc += ArgumentCount(opcode);
            if (pc > bytes.Length) throw new InvalidDataException("Truncated capsule text command.");
            if (opcode == 0x82)
            {
                if (pc != bytes.Length) throw new InvalidDataException("Capsule text has bytes after its terminator.");
                return;
            }
        }
        throw new InvalidDataException("Capsule text has no terminator.");
    }

    public void Restore(State value)
    {
        bool boundary = value.Position == program.Length;
        for (int pc = 0; pc < program.Length;)
        {
            byte opcode = program[pc];
            if (value.Position == pc || value.Phase == Phase.DelayFirstWait && opcode == 0x87 && value.Position == pc + 1) boundary = true;
            pc += 1 + ArgumentCount(opcode);
        }
        bool scrolling = value.Phase is Phase.Scroll or Phase.ScrollAfterRow;
        bool validPhase = value.Phase switch
        {
            Phase.Start or Phase.StartupWait => value.Position == 0,
            Phase.Finished => value.Position == program.Length && value.Mouth == 1 && value.Visible == 0 && value.WaitRemaining == 0,
            _ => value.Position < program.Length
        };
        if (!Enum.IsDefined(value.Phase) || value.ProgramSha256 != Snapshot.ProgramSha256 || !boundary || !validPhase ||
            value.WaitRemaining > 256 || value.ScrollRows > 256 || scrolling && value.ScrollRows == 0)
            throw new ArgumentException("Invalid X3 capsule text snapshot.", nameof(value));
        Snapshot = value;
    }
}
