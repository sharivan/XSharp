using System;
using System.Buffers.Binary;
using System.IO;
using XSharp.Engine.Content;

namespace XSharp.Engine.Demos;

/// <summary>Observed X3 task dispatch from a paired low-WRAM stream. Only the
/// hold decisions survive validation. No game state is imported from later rows.</summary>
internal sealed class X3MovieClock
{
    private const int SampleSize = 8192;
    private readonly bool[] held;
    internal bool IsHeld(int position) => position > 0 && held[position - 1];
    internal int HoldCount { get; private set; }

    private X3MovieClock(int count) => held = new bool[count];

    internal static X3MovieClock Read(DemoMovie movie, Stream capture)
    {
        if (movie.Source != DemoSource.BizHawk || movie.BizHawk is not { Game: OriginalGame.X3 } start)
            throw new InvalidDataException("A captured X3 clock requires a BizHawk X3 starting state.");
        return Read(movie, start.LowRam.Span, capture);
    }

    internal static X3MovieClock Read(DemoMovie movie, ReadOnlySpan<byte> start, Stream capture)
    {
        if (capture.CanSeek && capture.Length - capture.Position != (movie.FrameCount + 1L) * SampleSize)
            throw new InvalidDataException("Expected one X3 memory sample at startup and one per input.");
        var previous = new byte[SampleSize];
        var current = new byte[SampleSize];
        capture.ReadExactly(previous);
        if (!start.SequenceEqual(previous))
            throw new InvalidDataException("The X3 clock starts from a different state.");
        var clock = new X3MovieClock(movie.FrameCount);
        for (int i = 0; i < movie.FrameCount; i++)
        {
            capture.ReadExactly(current);
            // $7E:25DC reads JOY1 on every NMI, even if the task is still busy.
            if (ReadButtons(current) != movie[i])
                throw new InvalidDataException($"The X3 controller sample differs at input {i}.");
            int tasks = (current[0x9CB] - previous[0x9CB]) & 255;
            if (((current[0x9CF] - previous[0x9CF]) & 255) != 1 || tasks > 1)
                throw new InvalidDataException($"Discontinuous X3 clock at input {i}.");

            // READY already counts video frames. After player dispatch, only
            // a repeated task counter can suppress a gameplay update. FF at
            // $09CE alone is insufficient when the task yields before NMI.
            if (tasks == 0 && previous[0x9D9] == 2)
            {
                if (previous[0x9CE] != 255 ||
                    !previous.AsSpan(0x9CB, 3).SequenceEqual(current.AsSpan(0x9CB, 3)) ||
                    !previous.AsSpan(0x9D0, 0x1E62 - 0x9D0).SequenceEqual(current.AsSpan(0x9D0, 0x1E62 - 0x9D0)))
                    throw new InvalidDataException($"Incomplete X3 gameplay update at input {i}.");
                clock.held[i] = true;
                clock.HoldCount++;
            }
            (previous, current) = (current, previous);
        }
        if (capture.ReadByte() != -1)
            throw new InvalidDataException("Unexpected samples after the last movie input.");
        return clock;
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
