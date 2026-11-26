using System;

namespace XSharp.Engine.Menus;

public enum NativePauseMenuPhase { Gameplay, Opening, Active, Closing }

/// <summary>Revision-pinned native NMI schedule. These timings describe the captured normal
/// resume path, with Zero unavailable in X3. Host extensions and stage exits have separate policy.</summary>
public sealed record NativePauseMenuTiming(int OpeningFadeInFirst, int ActiveAt, int ClosingFadeInFirst, int GameplayAt)
{
    public static NativePauseMenuTiming X1 { get; } = new(25, 33, 41, 50);
    public static NativePauseMenuTiming X2 { get; } = new(32, 40, 42, 51);
    public static NativePauseMenuTiming X3 { get; } = new(37, 45, 57, 66);
    // The native mapped-input update immediately precedes the blocked brightness ramp.
    public int LastClosingInputSample => ClosingFadeInFirst;
}

/// <summary>Portable pause transition clock; no IO, game simulation, audio or graphics device.
/// Frame zero is the accepted Start frame, for both opening and closing.</summary>
public sealed class NativePauseMenuClock
{
    public readonly record struct State(NativePauseMenuPhase Phase, int Frame);
    private readonly NativePauseMenuTiming timing;
    public State Snapshot { get; private set; }
    public NativePauseMenuPhase Phase => Snapshot.Phase;
    public bool AcceptsMenuInput => Phase == NativePauseMenuPhase.Active;
    public bool SamplesMappedInput => Phase != NativePauseMenuPhase.Closing || Snapshot.Frame <= timing.LastClosingInputSample;
    public bool ShowsEquipment => Phase == NativePauseMenuPhase.Active ||
        Phase == NativePauseMenuPhase.Opening && Snapshot.Frame >= timing.OpeningFadeInFirst ||
        Phase == NativePauseMenuPhase.Closing && Snapshot.Frame <= 8;
    public int Brightness => Phase switch
    {
        NativePauseMenuPhase.Opening => Snapshot.Frame < 8 ? System.Math.Max(0, 13 - 2 * Snapshot.Frame) :
            Snapshot.Frame < timing.OpeningFadeInFirst ? 0 : System.Math.Min(15, 2 * (Snapshot.Frame - timing.OpeningFadeInFirst + 1)),
        NativePauseMenuPhase.Closing => Snapshot.Frame <= 8 ? System.Math.Max(0, 15 - 2 * Snapshot.Frame) :
            Snapshot.Frame < timing.ClosingFadeInFirst ? 0 : System.Math.Min(15, 2 * (Snapshot.Frame - timing.ClosingFadeInFirst + 1)),
        _ => 15
    };
    public NativePauseMenuClock(NativePauseMenuTiming timing)
    {
        ArgumentNullException.ThrowIfNull(timing);
        if (timing.OpeningFadeInFirst < 9 || timing.ActiveAt != timing.OpeningFadeInFirst + 8 ||
            timing.ClosingFadeInFirst < 10 || timing.GameplayAt != timing.ClosingFadeInFirst + 9)
            throw new ArgumentException("Invalid native pause transition schedule.");
        this.timing = timing;
    }
    public void Open() => Snapshot = new(NativePauseMenuPhase.Opening, 0);
    public void Close()
    {
        if (!AcceptsMenuInput) throw new InvalidOperationException("Only an active equipment menu can close.");
        Snapshot = new(NativePauseMenuPhase.Closing, 0);
    }
    public void Advance()
    {
        int next = Snapshot.Frame + 1;
        Snapshot = Phase switch
        {
            NativePauseMenuPhase.Opening when next >= timing.ActiveAt => new(NativePauseMenuPhase.Active, 0),
            NativePauseMenuPhase.Closing when next >= timing.GameplayAt => new(NativePauseMenuPhase.Gameplay, 0),
            NativePauseMenuPhase.Opening or NativePauseMenuPhase.Closing => Snapshot with { Frame = next },
            _ => Snapshot
        };
    }
    public void Restore(State state)
    {
        int maximum = state.Phase switch
        {
            NativePauseMenuPhase.Gameplay or NativePauseMenuPhase.Active => 0,
            NativePauseMenuPhase.Opening => timing.ActiveAt - 1,
            NativePauseMenuPhase.Closing => timing.GameplayAt - 1,
            _ => -1
        };
        if (state.Frame < 0 || state.Frame > maximum) throw new ArgumentException("Invalid native menu clock state.");
        Snapshot = state;
    }
}
