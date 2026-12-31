using System.Numerics;
using XSharp.Engine;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Existing progression at X2 USA $00:96D1. Gate is $1FD2, saved cursor
/// is a byte offset at $1FD5, variant is $1FAE and override is $1FB2.
/// </summary>
[XSharp.Serialization.Serializable]
public readonly record struct X2StageSelectRoute(byte Gate, byte SavedCursor = 0, byte WeaponMask = 0,
    byte Variant = 0, byte CheckpointOverride = 0, X2HunterPositions Hunters = default, byte PreviousStage = 0)
{
    // $00:A110 packs only bit 14 of the first eight words starting at $1FBA.
    public static byte PackWeapons(ReadOnlySpan<ushort> weapons)
    {
        if (weapons.Length < 8)
            throw new ArgumentException("Expected eight weapon records.", nameof(weapons));
        int mask = 0;
        for (int i = 0; i < 8; i++)
            if ((weapons[i] & 0x4000) != 0)
                mask |= 1 << i;
        return (byte) mask;
    }

    internal bool Owns(byte stage)
    {
        ReadOnlySpan<byte> masks = [0x04, 0x20, 0x02, 0x80, 0x40, 0x01, 0x10, 0x08]; // $06:8858
        return (WeaponMask & masks[stage - 1]) != 0;
    }
}

/// <summary>Mode four starts with this stage and checkpoint at $00:9785.</summary>
[XSharp.Serialization.Serializable]
public readonly record struct X2StageHandoff(byte Stage, byte Checkpoint, byte SavedCursor,
    bool BypassPresentation, X2HunterPositions Hunters)
{
    public byte Request => (byte) (Stage * 2 + 4);

    // $00:9FE9 restores a full word, including flags, and leaves slot 8 alone.
    public void RefillWeapons(Span<ushort> weapons)
    {
        if (weapons.Length < 11)
            throw new ArgumentException("Expected eleven weapon records.", nameof(weapons));
        for (int i = 0; i < 11; i++)
            if (i != 8 && (weapons[i] & 0x4000) != 0)
                weapons[i] = 0xDC00;
    }
}

public enum X2StageService : byte
{
    DisplayList, SetupCommand, ObjectGraphics, Palette
}

[XSharp.Serialization.Serializable]
public readonly record struct X2StageWork(X2StageService Service, byte Argument);

/// <summary>
/// X2 USA normal stage selection after the route gate. The host polls
/// X2OpeningPad independently. External setup work, including the associated
/// scheduler waits, must finish before another visit can consume input.
/// No rendering, global task scheduling, or automatic level load.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed partial class X2StageSelectControl
{
    private static ReadOnlySpan<byte> SelectorLists => [0x2E, 0x72, 0x40, 0x20, 0x44, 0x42, 0x7A, 0x80];
    private static ReadOnlySpan<byte> PresentationLists => [0x34, 0x36, 0x38, 0x20];
    private const byte LowerCenter = 0x3F;

    private readonly X2StageSelectRoute route;
    private int listIndex;
    public X2StageWork? PendingWork { get; private set; }
    public X2StageHandoff? Handoff { get; private set; }
    public byte Mode { get; private set; }
    public byte Submode { get; private set; }
    public byte Stage { get; private set; }
    public byte SavedCursor { get; private set; }
    public bool BypassPresentation { get; private set; }

    public byte Phase { get; private set; }
    public byte Step { get; private set; }
    public byte Delay { get; private set; }
    public byte Ordinal { get; private set; }
    public byte NextBrightness { get; private set; }
    public byte Brightness { get; private set; } = 0x80;
    public byte Flash { get; private set; } = 0xE0;
    public byte Cursor { get; private set; }
    public byte PreviousCursor { get; private set; }
    public byte Toggle { get; private set; }
    public byte WeaponCount { get; private set; }
    public X2StageSelectMap Map { get; private set; } = new();

    public X2StageSelectControl(X2StageSelectRoute route)
    {
        this.route = route;
        SavedCursor = route.SavedCursor;
        Hunters = route.Hunters;
        if (route.Gate == 0)
        {
            // $96D6 bypasses the entire selector on a fresh route.
            Mode = 2;
            return;
        }

        if (SavedCursor >= 90 || SavedCursor % 9 != 0)
            throw new ArgumentOutOfRangeException(nameof(route), "Expected a nine-byte grid record offset.");
        Stage = route.PreviousStage;
        Submode = 1;
        PendingWork = new X2StageWork(X2StageService.DisplayList, SelectorLists[0]);
    }

    /// <summary>
    /// Resume after the indicated helper and any following $815F yield.
    /// DisplayList uses $AFB6's Y. SetupCommand uses $8457's A. Palette
    /// uses $018011's Y. ObjectGraphics uses $AD1C for stage $0D, set $1F18.
    /// Services do not process input or advance the selector's timers.
    /// </summary>
    public void CompleteWork(X2StageWork completed)
    {
        if (PendingWork != completed)
            throw new InvalidOperationException("Unexpected stage setup completion.");
        PendingWork = null;
        if (Mode == 0)
        {
            if (completed.Service == X2StageService.SetupCommand)
            {
                PreviousCursor = 0xFF;
                Hunters = Hunters.Tag(route);
                Phase = 2;
            }
            else if (++listIndex < SelectorLists.Length)
                PendingWork = new X2StageWork(X2StageService.DisplayList, SelectorLists[listIndex]);
            else
            {
                // $BC9C..BD3D, after the eight display list calls.
                WeaponCount = (byte) BitOperations.PopCount((uint) route.WeaponMask);
                Cursor = WeaponCount == 8 ? LowerCenter : SavedCursor;
                PendingWork = new X2StageWork(X2StageService.SetupCommand, (byte) (WeaponCount == 8 ? 0x23 : 0x1D));
            }
        }
        else if (Submode == 2)
            CompletePresentationWork(completed);
        else if (completed.Service == X2StageService.Palette)
            PendingWork = new X2StageWork(X2StageService.DisplayList, 0x20);
        else if (listIndex++ == 0)
            PendingWork = new X2StageWork(X2StageService.DisplayList, (byte) (Stage * 2 + 4));
        else
        {
            // $976C..9784. A nonzero override is a boolean, not a checkpoint.
            Handoff = new X2StageHandoff(Stage, (byte) (route.CheckpointOverride == 0 ? 0 : 3),
                SavedCursor, BypassPresentation, Hunters);
            Mode = 4;
            Submode = 0;
        }
    }

    /// <summary>One admitted control visit with rising edges from the last enabled pad poll.</summary>
    public void Advance(Keys pressed)
    {
        if (PendingWork.HasValue || Handoff.HasValue)
            throw new InvalidOperationException("No stage selection visit is pending.");

        if (Mode == 2)
        {
            if (Submode == 0)
            {
                // $9700..9726. The replay gate uses stage order, not grid order.
                BypassPresentation = Stage is 0 or > 8 || route.Owns(Stage);
                Submode = (byte) (BypassPresentation ? 4 : 2);
            }
            else if (Submode == 2 && PresentationPhase != 0)
                AdvancePresentation();
            else
            {
                // Both $BA01 and $972A clear the local selector records.
                Phase = Step = Delay = Ordinal = NextBrightness = Cursor = PreviousCursor = Toggle = WeaponCount = 0;
                Map = new();
                Array.Clear(markerFlags);
                listIndex = 0;
                if (Submode == 2)
                    PendingWork = new X2StageWork(X2StageService.DisplayList, PresentationLists[0]);
                else
                {
                    Brightness = PresentationStage = 0;
                    PendingWork = new X2StageWork(X2StageService.Palette, 0x12);
                }
            }
            return;
        }

        if (Phase < 10)
            AdvanceSetup();
        else
        {
            // $BF11 and $BFE4 both update markers and travel before dispatch.
            Map.Advance(Cursor, WeaponCount == 8);
            if (Phase == 10)
                ReadInput(pressed);
            else
                AdvanceExit();
        }
    }

    private void ReadInput(Keys pressed)
    {
        // $2A:AB3F checks $AD & $D0 before any movement. With two rows,
        // Up and Down have the same result. Left precedes Right.
        if ((pressed & (Keys.JUMP | Keys.SHOT | Keys.START)) != 0)
        {
            if (WeaponCount != 8 || Map.Latch != 0)
            {
                Confirm();
                return;
            }
            Map.Stop(Cursor == LowerCenter);
        }
        else
        {
            int index = Cursor / 9;
            if (pressed.HasUp() || pressed.HasDown())
                index = (index + 5) % 10;
            else if (pressed.HasLeft())
                index += index % 5 == 0 ? 4 : -1;
            else if (pressed.HasRight())
                index += index % 5 == 4 ? -4 : 1;
            Cursor = (byte) (index * 9);
            if (Cursor == PreviousCursor)
                return;
            if (WeaponCount == 8)
                Map.Travel(Cursor == LowerCenter);
            else if (Cursor == LowerCenter)
            {
                // $BF43 compares offsets even after a vertical move.
                Cursor = (byte) (Cursor < PreviousCursor ? 0x36 : 0x48);
            }
        }
        Delay = 0;
        PreviousCursor = Cursor;
    }

    private void Confirm()
    {
        // $BF91..BFD3, byte +8 of each record at $06:990D.
        ReadOnlySpan<byte> selectors = [2, 1, 0x80, 4, 5, 7, 3, 0xFF, 8, 6];
        byte selector = selectors[Cursor / 9];
        if (selector == 0x80)
        {
            Toggle ^= 0xFF;
            return;
        }
        Stage = selector == 0xFF ? (byte) (route.Variant < 4 ? route.Variant + 9 : 5) : selector;
        Map.Stop(selector == 0xFF);
        SavedCursor = Cursor;
        Phase = 12;
        Step = 0;
    }

    // $C005..C09E. Eight flash pairs precede fifteen writes, two visits
    // apart. The last write publishes zero before the local byte wraps.
    private void AdvanceExit()
    {
        switch (Step)
        {
            case 0:
                Delay = 2;
                NextBrightness = 14;
                Ordinal = 8;
                Step = 2;
                break;
            case 2:
                Flash = 0x1F;
                Step = 4;
                break;
            case 4:
                Flash = 0;
                Step = (byte) (--Ordinal == 0 ? 6 : 2);
                break;
            case 6 when --Delay == 0:
                Delay = 2;
                Brightness = NextBrightness;
                NextBrightness = unchecked((byte) (NextBrightness - 1));
                if (NextBrightness == 0xFF)
                {
                    Mode = 2;
                    Submode = 0;
                }
                break;
        }
    }
}
