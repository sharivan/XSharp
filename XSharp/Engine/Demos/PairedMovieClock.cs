using System;
using System.Buffers.Binary;
using System.IO;
using XSharp.Engine.Content;

namespace XSharp.Engine.Demos;

/// <summary>Observed X2/X3 task dispatch from a paired low-WRAM stream. Only the
/// hold decisions survive validation. No game state is imported from later rows.</summary>
internal sealed class PairedMovieClock
{
    private const int SampleSize = 8192;
    private readonly bool[] held;
    internal bool IsHeld(int position) => position > 0 && held[position - 1];
    internal int HoldCount { get; private set; }
    internal int ScriptedInputs { get; private set; }

    private PairedMovieClock(int count) => held = new bool[count];

    internal static PairedMovieClock Read(DemoMovie movie, Stream capture, int? inputCount = null)
    {
        if (movie.Source != DemoSource.BizHawk || movie.Start != DemoStart.CoreState ||
            movie.BizHawk is not { Game: OriginalGame.X2 or OriginalGame.X3 } start)
            throw new InvalidDataException("A paired clock requires a BizHawk X2 or X3 starting state.");
        return Read(movie, start.LowRam.Span, capture, start.Game, inputCount);
    }

    internal static PairedMovieClock Read(DemoMovie movie, ReadOnlySpan<byte> start, Stream capture,
        OriginalGame game, int? inputCount = null)
    {
        int count = inputCount ?? movie.FrameCount;
        if (count <= 0 || count > movie.FrameCount)
            throw new InvalidDataException($"Expected between 1 and {movie.FrameCount} movie inputs.");
        if (capture.CanSeek && capture.Length - capture.Position != (movie.FrameCount + 1L) * SampleSize)
            throw new InvalidDataException($"Expected one {game} memory sample at startup and one per input.");
        var previous = new byte[SampleSize];
        var current = new byte[SampleSize];
        capture.ReadExactly(previous);
        if (!start.SequenceEqual(previous))
            throw new InvalidDataException($"The {game} clock starts from a different state.");
        var clock = new PairedMovieClock(count);
        for (int i = 0; i < movie.FrameCount; i++)
        {
            capture.ReadExactly(current);
            // Keep checking JOY1 and video continuity throughout the source
            // even when replay is explicitly bounded to a shorter prefix.
            if (game == OriginalGame.X2 && IsCapsuleScript(previous, current, i))
            {
                if (i < count)
                    clock.ScriptedInputs++;
            }
            else if (ReadButtons(current) != movie[i])
                throw new InvalidDataException($"The {game} controller sample differs at input {i}.");
            int tasks = (current[0x9CB] - previous[0x9CB]) & 255;
            if (((current[0x9CF] - previous[0x9CF]) & 255) != 1 || tasks > 1)
                throw new InvalidDataException($"Discontinuous {game} clock at input {i}.");

            // READY already counts video frames. After player dispatch, only
            // a repeated task counter can suppress a gameplay update. X2
            // can clear $09CE before the wait ($00:8125 / $00:812B).
            if (i < count && tasks == 0 && previous[0x9D9] == 2)
            {
                bool validPending = previous[0x9CE] == 255 || game == OriginalGame.X2 && previous[0x9CE] == 0;
                if (!validPending || game == OriginalGame.X3 && !X3RetainsScrollWork(previous, current) ||
                    !previous.AsSpan(0x9CB, 3).SequenceEqual(current.AsSpan(0x9CB, 3)) ||
                    !RetainsGameplayState(game, previous, current))
                    throw new InvalidDataException($"Incomplete {game} gameplay update at input {i} (sample {i + 1}).");
                clock.held[i] = true;
                clock.HoldCount++;
            }
            (previous, current) = (current, previous);
        }
        if (capture.ReadByte() != -1)
            throw new InvalidDataException("Unexpected samples after the last movie input.");
        return clock;
    }

    private static bool RetainsGameplayState(OriginalGame game, ReadOnlySpan<byte> previous, ReadOnlySpan<byte> current)
    {
        const int life = 0x9FF;
        if (!previous[0x9D0..life].SequenceEqual(current[0x9D0..life]) ||
            !previous[(life + 1)..0x1E62].SequenceEqual(current[(life + 1)..0x1E62]))
            return false;
        if (previous[life] == current[life])
            return true;

        // X2 $00:D4C7 sets the HUD redraw bit. $D520 or $D566 can clear
        // it while slot zero finishes the same pass. Require unchanged
        // life, the HUD reservation and its release ($D2FC), and the
        // one-pass yield ($8166..8177). A pending NMI alone is insufficient.
        return game == OriginalGame.X2 && previous[0x9CE] == 0xFF && current[0x9CE] == 0 &&
            previous[0xA0] == 0 && previous[0x30] == 3 && previous[0x31] == 0 &&
            current[0x30] == 2 && current[0x31] == 1 &&
            previous[0x1F22] is 0 or 2 && previous[0x1F22] == current[0x1F22] &&
            previous[0xE4] == 16 && previous[0xE5] == 0 && previous[0xE6] == 4 &&
            current[0xE4] == 0 && current[0xE5] == 0 &&
            previous[0x1FD1] == current[0x1FD1] && current[life] <= current[0x1FD1] &&
            current[life] == (previous[life] & 0x7F);
    }

    private static bool X3RetainsScrollWork(ReadOnlySpan<byte> previous, ReadOnlySpan<byte> current)
    {
        // $00:BC9E/$BCD5 use both current and preceding scrolls when
        // building map transfers. The main comparison ends at foreground Y.
        if (!previous.Slice(0x1E7A, 4).SequenceEqual(current.Slice(0x1E7A, 4)) ||
            !previous.Slice(0x1E9C, 6).SequenceEqual(current.Slice(0x1E9C, 6)) ||
            !previous.Slice(0x1EBA, 4).SequenceEqual(current.Slice(0x1EBA, 4)))
            return false;

        // On an observed repeat with $09CE pending, $08:8303 bypasses the
        // ordinary transfer service that would drain $A6. Display path 4
        // bypasses this gate. A pending flag alone never schedules a hold.
        return previous[0x9D5] != 0 || previous[0x9D1] is not (0 or 2) ||
            previous.Slice(0xA6, 2).SequenceEqual(current.Slice(0xA6, 2));
    }

    // X2 $08:85A1..85C2 skips JOY1 while the game owns the pad. During
    // capsule script $14, A8/AA/AC are synthetic held/previous/pressed.
    // Check their internal consistency, never copy them to playback.
    private static bool IsCapsuleScript(ReadOnlySpan<byte> previous, ReadOnlySpan<byte> current, int index)
    {
        byte before = previous[0x1F63], after = current[0x1F63];
        if (before is not (0 or 0x14) || after is not (0 or 0x14) || before == 0 && after == 0)
            return false;
        int held = BinaryPrimitives.ReadUInt16LittleEndian(current[0xA8..]);
        int old = before == 0 ? 0 : BinaryPrimitives.ReadUInt16LittleEndian(previous[0xA8..]);
        if (before != after && held != 0 || (held & 15) != 0 ||
            BinaryPrimitives.ReadUInt16LittleEndian(current[0xAA..]) != old ||
            BinaryPrimitives.ReadUInt16LittleEndian(current[0xAC..]) != (held & ~old))
            throw new InvalidDataException($"Inconsistent X2 scripted buttons at input {index}.");
        return true;
    }

    private static Keys ReadButtons(ReadOnlySpan<byte> ram)
    {
        ReadOnlySpan<Keys> buttons = [Keys.RWS, Keys.LWS, Keys.WEAPON, Keys.DASH,
            Keys.RIGHT, Keys.LEFT, Keys.DOWN, Keys.UP, Keys.START, Keys.SELECT, Keys.SHOT, Keys.JUMP];
        int pad = BinaryPrimitives.ReadUInt16LittleEndian(ram[0xA8..]);
        Keys keys = Keys.NONE;
        for (int i = 0; i < buttons.Length; i++)
            if ((pad & (0x10 << i)) != 0)
                keys |= buttons[i];
        return keys;
    }
}
