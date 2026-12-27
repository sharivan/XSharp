using System;

namespace XSharp.Engine.Menus;

/// <summary>X1 USA Rev 1, $80:EFBE. Display the normal Intro completion with no
/// upgrades or defeated Mavericks. The password entry screen has different rules.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1PasswordScreen
{
    public const int Count = 12;

    // $80:EFF8..F04C. Initial setup, music transfer, then the four graphics pages.
    private const int SetupTicks = 3;
    private const int MusicTicks = 8;
    private const int SmallPageTicks = 3;
    private const int GraphicsTicks = 8 + 3 * SmallPageTicks;
    private const int FirstDraw = SetupTicks + MusicTicks + GraphicsTicks + 1;
    private const int FadeTicks = 15 * 2;

    private byte[] choices = new byte[Count];
    private byte[] animationTicks = new byte[Count];
    private ushort flips;
    private int exitTicks;

    [field: XSharp.Serialization.NamedSnapshotOnly]
    public ushort? StageCheckpoint { get; private set; }
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public byte? StageClock { get; private set; }

    public void RetainStage(ushort? checkpoint, byte clock)
    {
        if (Age != 0 || StageClock.HasValue)
            throw new InvalidOperationException("Capture the departing stage only when the screen is created.");
        StageCheckpoint = checkpoint;
        StageClock = clock;
    }

    public int Age { get; private set; }
    public byte Phase { get; private set; }
    public byte Brightness { get; private set; }
    public bool ForcedBlank { get; private set; } = true;
    public bool Finished { get; private set; }

    /// <summary>Slots exist one tick before the first nonblank frame.</summary>
    public bool Ready => Age >= FirstDraw && !Finished;
    public bool AcceptsInput => Phase == 4;
    public bool MusicRequested => Age == SetupTicks + 1;

    // Before the next video interval, does $80:80A6 resume the current
    // scan? Setup resumes once during the clear and again into the music
    // call, through its return. The $54 and $4C uploads each resume once.
    public bool ContinuesTask => Age == 1 || Age >= SetupTicks && Age <= SetupTicks + MusicTicks ||
        Age == FirstDraw - 2 * SmallPageTicks || Age == FirstDraw - SmallPageTicks;

    /// <summary>Advance one video interval after the gameplay scene has been cleared.
    /// Confirm is the current level of B, Y, Start, A or X, including held buttons.</summary>
    public void Advance(bool confirm, Func<ushort> nextRandom)
    {
        if (Finished)
            return;

        Age++;
        if (Phase == 6)
        {
            AdvanceExit();
            return;
        }

        if (MusicRequested)
        {
            Phase = 2;
            GenerateIntroChoices(nextRandom());
        }

        if (!Ready)
            return;

        if (Age == FirstDraw)
        {
            // $87:813B assigns logical positions in descending order.
            for (int i = Count - 1; i >= 0; i--)
                if ((nextRandom() & 0x40) != 0)
                    flips |= (ushort)(1 << i);
            return;
        }

        int fadeTick = Age - FirstDraw;
        if (fadeTick <= FadeTicks)
        {
            ForcedBlank = false;
            Brightness = (byte)((fadeTick + 1) / 2);
            return;
        }

        // $80:F04D returns into the figure loop before $F05E can sample input.
        // The same loop runs on the update that accepts confirmation.
        if (Phase == 2)
            Phase = 4;
        else if (confirm)
            Phase = 6;

        for (int i = Count - 1; i >= 0; i--)
        {
            // The output cursor is outside the grid. Only idle figures roll.
            if (animationTicks[i] != 0)
            {
                if (++animationTicks[i] > 39)
                    animationTicks[i] = 0;
            }
            else if ((nextRandom() & 0xFF) == 0x3A && (nextRandom() & 3) == 0)
            {
                animationTicks[i] = 1;
            }
        }
    }

    private void AdvanceExit()
    {
        // $80:8995 holds each step twice, then $89B6 and $F083 each yield.
        if (exitTicks < FadeTicks)
            Brightness = (byte)(14 - exitTicks / 2);
        else if (exitTicks < FadeTicks + 2)
            ForcedBlank = true;
        else
        {
            Phase = 0;
            Finished = true;
        }
        exitTicks++;
    }

    // $86:BD24. Each column selects three bits in field order at $80:F104.
    private static ReadOnlySpan<byte> Masks =>
    [
        0x20, 0x01, 0x80, 0, 0x04, 0, 0x02, 0, 0x08, 0x10, 0x40, 0,
        0x01, 0, 0x10, 0x04, 0, 0x20, 0, 0x08, 0x02, 0, 0x80, 0x40,
        0, 0x08, 0, 0x10, 0x01, 0x40, 0x04, 0x20, 0, 0x02, 0, 0x80,
        0, 0x04, 0x20, 0x80, 0, 0x08, 0, 0x10, 0, 0x40, 0x02, 0x01,
        0x08, 0, 0, 0, 0x02, 0, 0x01, 0, 0x04, 0, 0, 0
    ];

    private void GenerateIntroChoices(ushort random)
    {
        // $80:F090. With empty inventory the first three fields are identical.
        byte marker = (byte)((random & 0xE0) | 0x10);
        byte upper = (byte)(marker >> 4);
        byte repeated = (byte)(marker | upper);
        ReadOnlySpan<byte> fields = [repeated, repeated, repeated, marker, upper];
        for (int i = 0; i < Count; i++)
        {
            int choice = 0;
            for (int field = 0; field < fields.Length; field++)
            {
                int mask = Masks[field * Count + i];
                if (mask != 0)
                    choice = (choice << 1) | ((fields[field] & mask) != 0 ? 1 : 0);
            }
            choices[i] = (byte)choice;
        }
    }

    // $86:BD6F maps each position's choice to an image in object $55.
    private static ReadOnlySpan<byte> DigitImages =>
    [
        6, 1, 0, 3, 7, 2, 5, 4,
        5, 4, 3, 0, 6, 7, 2, 1,
        6, 4, 5, 0, 3, 2, 1, 7,
        0, 2, 7, 4, 6, 5, 3, 1,
        1, 2, 4, 6, 3, 5, 0, 7,
        7, 1, 3, 6, 0, 2, 5, 4,
        3, 4, 0, 7, 6, 2, 1, 5,
        3, 7, 4, 6, 0, 1, 2, 5,
        2, 6, 4, 1, 0, 7, 5, 3,
        1, 4, 0, 3, 7, 6, 2, 5,
        7, 6, 1, 5, 3, 0, 4, 2,
        3, 6, 0, 2, 7, 1, 5, 4
    ];

    public byte Choice(int i) => choices[i];
    public byte Digit(int i) => DigitImages[i * 8 + Choice(i)];
    public byte DigitPalette(int i) => Digit(i) is 0 or 4 or 5 or 7 ? (byte)1 : (byte)0;

    /// <summary>Image in object $4D. The two animations at $AF:C534 and
    /// $AF:C55C change selector immediately on reaching their end markers.</summary>
    public byte Figure(int i) => animationTicks[i] switch
    {
        <= 4 => 0,
        <= 7 => 1,
        <= 10 => 2,
        <= 13 => 3,
        <= 16 => 2,
        <= 19 => 3,
        <= 32 => 2,
        <= 35 => 1,
        <= 37 => 0,
        _ => 1
    };

    public bool Flipped(int i) => (flips & (1 << CheckedIndex(i))) != 0;
    public (int X, int Y) DigitPosition(int i) => (53 + 48 * (CheckedIndex(i) % 4), 34 + 48 * (i / 4));
    public (int X, int Y) FigurePosition(int i) => (60 + 48 * (CheckedIndex(i) % 4), 55 + 48 * (i / 4));

    private static int CheckedIndex(int i) =>
        (uint)i < Count ? i : throw new ArgumentOutOfRangeException(nameof(i));
}
