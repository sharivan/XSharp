using System;

namespace XSharp.Engine.Menus;

public enum NativePauseMenuPhase
{
    Gameplay, Opening, Active, Closing, Exiting, ExitReady
}

/// <summary>Revision-pinned native NMI schedule, with Zero unavailable in X3.
/// ExitReadyAt ends the captured black-screen cleanup; destination loading belongs to the host.</summary>
public sealed record NativePauseMenuTiming(int OpeningFadeInFirst, int ActiveAt, int ClosingFadeInFirst, int GameplayAt,
    int ExitReadyAt = 0, int OpeningLoadInputAt = 11, int ExitLoadInputAt = 0, int SceneBrightness = 15)
{
    public static NativePauseMenuTiming X1 { get; } = new(25, 33, 41, 50, 185, 10);
    public static NativePauseMenuTiming X2 { get; } = new(32, 40, 42, 51, 187);
    public static NativePauseMenuTiming X3 { get; } = new(37, 45, 57, 66, 202);
    // The native mapped-input update immediately precedes the blocked brightness ramp.
    public int ExitSceneWaitFirst => ExitLoadInputAt != 0 ? ExitLoadInputAt : ClosingFadeInFirst + 82;
    public int LastClosingInputSample => ClosingFadeInFirst;
    /// <summary>Normal close uses the selected stage-resource workload. Escape has a separate
    /// confirmation/restore transaction and retains its measured schedule until reviewed.</summary>
    public NativePauseMenuTiming WithNormalRestore(int restoredAt)
    {
        if (restoredAt is < 10 or > 254)
            throw new ArgumentOutOfRangeException(nameof(restoredAt));
        return this with
        {
            ClosingFadeInFirst = restoredAt + 1,
            GameplayAt = restoredAt + (SceneBrightness + 1) / 2 + 2,
            ExitLoadInputAt = ExitSceneWaitFirst
        };
    }
    /// <summary>The native normal/Escape close branches rejoin the same restore routine.
    /// Measured Escape values take priority: native scheduling can differ by one NMI
    /// from the normal-close estimate. Older/custom packages retain the offset fallback.</summary>
    public NativePauseMenuTiming WithResourceRestore(int restoredAt, int exitLoadInputAt = 0, int exitReadyAt = 0)
    {
        if ((exitLoadInputAt == 0) != (exitReadyAt == 0) || exitLoadInputAt != 0 &&
            (exitLoadInputAt is < 62 or > 1024 || exitReadyAt <= exitLoadInputAt || exitReadyAt > 1024))
            throw new ArgumentOutOfRangeException(nameof(exitLoadInputAt));
        var result = WithNormalRestore(restoredAt);
        int delta = result.ClosingFadeInFirst - ClosingFadeInFirst;
        return result with
        {
            ExitLoadInputAt = exitLoadInputAt != 0 ? exitLoadInputAt : ExitSceneWaitFirst + delta,
            ExitReadyAt = exitReadyAt != 0 ? exitReadyAt : ExitReadyAt == 0 ? 0 : ExitReadyAt + delta
        };
    }
    /// <summary>X3 $00:A32A saves the scene brightness; $00:A5A6 restores it.
    /// Opening fades the scene out, but equipment and Escape always use full brightness.</summary>
    public NativePauseMenuTiming WithSceneBrightness(int brightness)
    {
        if ((uint) brightness > 15)
            throw new ArgumentOutOfRangeException(nameof(brightness));
        int delta = (brightness + 1) / 2 - (SceneBrightness + 1) / 2;
        return this with
        {
            SceneBrightness = brightness,
            OpeningFadeInFirst = OpeningFadeInFirst + delta,
            ActiveAt = ActiveAt + delta,
            OpeningLoadInputAt = OpeningLoadInputAt + delta,
            GameplayAt = ClosingFadeInFirst + (brightness + 1) / 2 + 1
        };
    }
}

/// <summary>Portable pause transition clock; no IO, game simulation, audio or graphics device.
/// Frame zero is the accepted Start frame, for both opening and closing.</summary>
public sealed class NativePauseMenuClock
{
    public readonly record struct State(NativePauseMenuPhase Phase, int Frame);

    public NativePauseMenuTiming Timing
    {
        get;
    }
    public State Snapshot
    {
        get; private set;
    }
    public NativePauseMenuPhase Phase => Snapshot.Phase;
    // Active frame zero is the return from the blocking fade. The dispatcher
    // starts processing menu commands on the following frame, not on that return.
    public bool AcceptsMenuInput => Phase == NativePauseMenuPhase.Active && Snapshot.Frame != 0;
    public bool SamplesMappedInput => Phase switch
    {
        NativePauseMenuPhase.Opening => Snapshot.Frame == 0 || Snapshot.Frame == Timing.OpeningLoadInputAt || Snapshot.Frame == Timing.OpeningFadeInFirst,
        NativePauseMenuPhase.Active => Snapshot.Frame != 0,
        NativePauseMenuPhase.Exiting => Snapshot.Frame == 61 || Snapshot.Frame == Timing.ExitSceneWaitFirst,
        NativePauseMenuPhase.ExitReady => false,
        NativePauseMenuPhase.Closing => Snapshot.Frame <= 1 || Snapshot.Frame == Timing.LastClosingInputSample,
        _ => true
    };
    public bool ShowsEquipment => Phase == NativePauseMenuPhase.Active ||
        Phase == NativePauseMenuPhase.Opening && Snapshot.Frame >= Timing.OpeningFadeInFirst ||
        Phase == NativePauseMenuPhase.Closing && Snapshot.Frame <= 8 ||
        Phase == NativePauseMenuPhase.Exiting && Snapshot.Frame <= 90;
    public int Brightness => Phase switch
    {
        NativePauseMenuPhase.Gameplay => Timing.SceneBrightness,
        NativePauseMenuPhase.Exiting => Snapshot.Frame <= 60 ? 15 : Snapshot.Frame <= 90 ? System.Math.Max(0, 15 - (Snapshot.Frame - 59) / 2) : 0,
        NativePauseMenuPhase.ExitReady => 0,
        NativePauseMenuPhase.Opening => Snapshot.Frame < (Timing.SceneBrightness + 1) / 2 ? System.Math.Max(0, Timing.SceneBrightness - 2 - 2 * Snapshot.Frame) :
            Snapshot.Frame < Timing.OpeningFadeInFirst ? 0 : System.Math.Min(15, 2 * (Snapshot.Frame - Timing.OpeningFadeInFirst + 1)),
        NativePauseMenuPhase.Closing => Snapshot.Frame <= 8 ? System.Math.Max(0, 15 - 2 * Snapshot.Frame) :
            Snapshot.Frame < Timing.ClosingFadeInFirst ? 0 : System.Math.Min(Timing.SceneBrightness, 2 * (Snapshot.Frame - Timing.ClosingFadeInFirst + 1)),
        _ => 15
    };
    public NativePauseMenuClock(NativePauseMenuTiming timing)
    {
        ArgumentNullException.ThrowIfNull(timing);
        if (timing.OpeningFadeInFirst < 9 || timing.ActiveAt != timing.OpeningFadeInFirst + 8 ||
            (uint) timing.SceneBrightness > 15 || timing.ClosingFadeInFirst < 10 || timing.GameplayAt != timing.ClosingFadeInFirst + (timing.SceneBrightness + 1) / 2 + 1 ||
            timing.OpeningLoadInputAt < 0 || timing.OpeningLoadInputAt >= timing.OpeningFadeInFirst ||
            timing.ExitLoadInputAt < 0 || timing.ExitLoadInputAt > 1024 ||
            timing.ExitReadyAt != 0 && timing.ExitReadyAt <= timing.ExitSceneWaitFirst)
            throw new ArgumentException("Invalid native pause transition schedule.");
        Timing = timing;
    }
    public void Open()
    {
        Snapshot = new(NativePauseMenuPhase.Opening, 0);
    }

    public void Close(bool exitStage = false)
    {
        if (Phase != NativePauseMenuPhase.Active)
            throw new InvalidOperationException("Only an active equipment menu can close.");
        if (exitStage && Timing.ExitReadyAt <= Timing.ExitSceneWaitFirst)
            throw new InvalidOperationException("No native exit schedule was supplied.");
        Snapshot = new(exitStage ? NativePauseMenuPhase.Exiting : NativePauseMenuPhase.Closing, 0);
    }
    public void Advance()
    {
        int next = Snapshot.Frame + 1;
        Snapshot = Phase switch
        {
            NativePauseMenuPhase.Exiting when next >= Timing.ExitReadyAt => new(NativePauseMenuPhase.ExitReady, 0),
            NativePauseMenuPhase.Opening when next >= Timing.ActiveAt => new(NativePauseMenuPhase.Active, 0),
            NativePauseMenuPhase.Active => new(NativePauseMenuPhase.Active, 1),
            NativePauseMenuPhase.Closing when next >= Timing.GameplayAt => new(NativePauseMenuPhase.Gameplay, 0),
            NativePauseMenuPhase.Opening or NativePauseMenuPhase.Closing or NativePauseMenuPhase.Exiting => Snapshot with { Frame = next },
            _ => Snapshot
        };
    }
    public void Restore(State state)
    {
        int maximum = state.Phase switch
        {
            NativePauseMenuPhase.Gameplay => 0,
            NativePauseMenuPhase.Active => 1,
            NativePauseMenuPhase.ExitReady => Timing.ExitReadyAt == 0 ? -1 : 0,
            NativePauseMenuPhase.Exiting => Timing.ExitReadyAt - 1,
            NativePauseMenuPhase.Opening => Timing.ActiveAt - 1,
            NativePauseMenuPhase.Closing => Timing.GameplayAt - 1,
            _ => -1
        };
        if (state.Frame < 0 || state.Frame > maximum)
            throw new ArgumentException("Invalid native menu clock state.");
        Snapshot = state;
    }
}
