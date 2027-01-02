using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Capsule use of X1 small-pool actor2A,83:F51A..F749. The scene
/// adapter owns HDMA/masks and the separate80:E6xx task prints text. Native
/// resource-queue and text-task status are explicit renderer-independent inputs.</summary>
[Serializable]
public sealed class X1CapsuleDialogueWindowControl
{
    public enum Phase { WaitForResources, Initialize, Opening, WaitForText, Closing, Cleanup, Removed }
    [Serializable]
    public readonly record struct State(int Stage, Phase Phase, byte HalfWidth, byte HalfHeight)
    {
        public bool IntroFarewell { get; init; }
        internal bool ShortWindow => Stage == 0 && !IntroFarewell;
    }
    public readonly record struct Input(bool ResourceBusy = false, bool TextRunning = false);
    [Serializable]
    public readonly record struct Geometry(byte CenterX, byte CenterY, byte HalfWidth, byte HalfHeight);
    public readonly record struct Update(bool RequestTextMapClear = false, bool InitializeWindow = false,
        byte? PaletteTransfer = null, Geometry? Mask = null, bool BeginText = false,
        bool FinishPrinting = false, bool ReleaseSceneLocks = false, bool ClearMask = false,
        byte? RestorePaletteTransfer = null, bool RestorePreviousScene = false, bool Remove = false);

    public const byte CenterX = 128, CenterY = 80, TargetHalfWidth = 88, TargetHalfHeight = 48;
    public State Snapshot { get; private set; }
    public bool Active => Snapshot.Phase != Phase.Removed;
    // $83:D4D4 requests a short window for the warning. $88:96E3
    // requests the standard height for the farewell in the same stage.
    public static X1CapsuleDialogueWindowControl CreateIntroFarewell() => new(0, true);

    internal static Geometry BoundsFor(int stage, bool farewell = false) =>
        stage == 0 && !farewell ? new(CenterX, 72, TargetHalfWidth, 40)
            : new(CenterX, CenterY, TargetHalfWidth, TargetHalfHeight);
    private static byte HeightFor(State state) => BoundsFor(state.Stage, state.IntroFarewell).HalfHeight;
    private Geometry Mask => BoundsFor(Snapshot.Stage, Snapshot.IntroFarewell) with
        { HalfWidth = Snapshot.HalfWidth, HalfHeight = Snapshot.HalfHeight };

    public X1CapsuleDialogueWindowControl(int stage) : this(stage, false) { }

    private X1CapsuleDialogueWindowControl(int stage, bool introFarewell)
    {
        if (stage is not (0 or 9 or 12)) _ = X1CapsuleHologramData.Message(stage);
        Snapshot = new(stage, Phase.WaitForResources, 0, 0) { IntroFarewell = introFarewell };
    }

    public Update Advance(Input input = default)
    {
        switch (Snapshot.Phase)
        {
            case Phase.WaitForResources:
                if (input.ResourceBusy) return default;
                Snapshot = Snapshot with { Phase = Phase.Initialize };
                return new(RequestTextMapClear: true);
            case Phase.Initialize:
                // F532 follows the request on its next scheduled update. It
                // does not have X3's second resource/palette-backup wait.
                Snapshot = Snapshot with { Phase = Phase.Opening };
                return new(InitializeWindow: true, PaletteTransfer: Snapshot.Stage == 5 ? null : (byte)0x12, Mask: Mask);
            case Phase.Opening:
                byte height = HeightFor(Snapshot);
                bool changed = Snapshot.HalfWidth != TargetHalfWidth || Snapshot.HalfHeight != height;
                Snapshot = Snapshot with
                {
                    HalfWidth = (byte)System.Math.Min(TargetHalfWidth, Snapshot.HalfWidth + 1),
                    HalfHeight = (byte)System.Math.Min(height, Snapshot.HalfHeight + 1),
                    Phase = changed ? Phase.Opening : Phase.WaitForText
                };
                return new(Mask: Mask, BeginText: !changed);
            case Phase.WaitForText:
                // Native0060 is the task handle, not the1F2C printing flag.
                if (!input.TextRunning) Snapshot = Snapshot with { Phase = Phase.Closing };
                return default;
            case Phase.Closing:
                bool shrank = Snapshot.HalfWidth != 0 || Snapshot.HalfHeight != 0;
                Snapshot = Snapshot with
                {
                    HalfWidth = (byte)System.Math.Max(0, Snapshot.HalfWidth - 1),
                    HalfHeight = (byte)System.Math.Max(0, Snapshot.HalfHeight - 1)
                };
                // X1 tests that NEITHER old extent changed. X3 instead tests
                // for exactly one changed extent; sharing that rule truncates X1.
                if (shrank) return new(Mask: Mask);
                if (input.ResourceBusy) return default;
                Snapshot = Snapshot with { Phase = Phase.Cleanup };
                return new(FinishPrinting: true, ReleaseSceneLocks: true, ClearMask: true);
            case Phase.Cleanup:
                Snapshot = Snapshot with { Phase = Phase.Removed };
                return new(RestorePaletteTransfer: (byte)(0x60 + Snapshot.Stage * 2), RestorePreviousScene: true, Remove: true);
            case Phase.Removed:
                return default;
            default:
                throw new InvalidOperationException("Invalid X1 capsule window phase.");
        }
    }

    public void Restore(State value)
    {
        if (value.Stage is not (0 or 9 or 12)) _ = X1CapsuleHologramData.Message(value.Stage);
        if (value.IntroFarewell && value.Stage != 0) throw new ArgumentException("Invalid Intro window stage.", nameof(value));
        byte height = HeightFor(value);
        bool opening = value.HalfHeight == System.Math.Min(value.HalfWidth, height);
        bool full = value.HalfWidth == TargetHalfWidth && value.HalfHeight == height;
        bool closing = value.HalfHeight == 0 ? value.HalfWidth <= TargetHalfWidth - height :
            value.HalfWidth - value.HalfHeight == TargetHalfWidth - height;
        bool valid = value.Phase switch
        {
            Phase.WaitForResources or Phase.Initialize or Phase.Cleanup or Phase.Removed => value.HalfWidth == 0 && value.HalfHeight == 0,
            Phase.Opening => opening,
            Phase.WaitForText => full,
            Phase.Closing => closing,
            _ => false
        };
        if (!valid || value.HalfWidth > TargetHalfWidth || value.HalfHeight > height)
            throw new ArgumentException("Invalid X1 capsule window state.", nameof(value));
        Snapshot = value;
    }
}
