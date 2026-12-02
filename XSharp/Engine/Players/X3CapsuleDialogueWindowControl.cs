using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Ordinary capsule use of X3 actor2A,02:F9E3..FBDC. The body owns the
/// window mask and palette lifetime; the separate00:E624 task prints text.
/// Resource queue status and text-task status are explicit host inputs.</summary>
[Serializable]
public sealed class X3CapsuleDialogueWindowControl
{
    public enum Phase { WaitForFont, WaitForPaletteBackup, Initialize, Opening, WaitForText, Closing, Cleanup, Removed }
    [Serializable]
    public readonly record struct State(Phase Phase, byte HalfWidth, byte HalfHeight);
    public readonly record struct Input(bool ResourceBusy = false, bool ReuseOpenWindow = false,
        bool ContinuationPending = false, bool TextRunning = false, bool PreserveExistingPalette = false);
    [Serializable]
    public readonly record struct Geometry(byte CenterX, byte CenterY, byte HalfWidth, byte HalfHeight);
    public readonly record struct Update(bool RequestFont = false, bool BackupPalette = false,
        bool InitializeWindow = false, ushort? PaletteResource = null, Geometry? Mask = null,
        bool BeginText = false, bool FinishPrinting = false, bool ReleaseSceneLocks = false,
        bool ClearMask = false, bool RestorePreviousScene = false, bool? ReuseOpenWindow = null, bool Remove = false);

    public const byte CenterX = 0x80, CenterY = 0x50, TargetHalfWidth = 0x58, TargetHalfHeight = 0x30;
    public State Snapshot { get; private set; } = new(Phase.WaitForFont, 0, 0);
    public bool Active => Snapshot.Phase != Phase.Removed;
    private Geometry Mask => new(CenterX, CenterY, Snapshot.HalfWidth, Snapshot.HalfHeight);

    public Update Advance(Input input = default)
    {
        switch (Snapshot.Phase)
        {
            case Phase.WaitForFont:
                if (input.ResourceBusy) return default;
                Snapshot = Snapshot with { Phase = Phase.WaitForPaletteBackup };
                return new(RequestFont: true);
            case Phase.WaitForPaletteBackup:
                if (input.ResourceBusy) return default;
                Snapshot = Snapshot with { Phase = Phase.Initialize };
                return new(BackupPalette: true);
            case Phase.Initialize:
                Snapshot = new(Phase.Opening, input.ReuseOpenWindow ? TargetHalfWidth : (byte)0,
                    input.ReuseOpenWindow ? TargetHalfHeight : (byte)0);
                return new(InitializeWindow: true, PaletteResource: input.PreserveExistingPalette ? null : (ushort)0x11C, Mask: Mask);
            case Phase.Opening:
                bool changed = Snapshot.HalfWidth != TargetHalfWidth || Snapshot.HalfHeight != TargetHalfHeight;
                Snapshot = Snapshot with
                {
                    HalfWidth = (byte)System.Math.Min(TargetHalfWidth, Snapshot.HalfWidth + 1),
                    HalfHeight = (byte)System.Math.Min(TargetHalfHeight, Snapshot.HalfHeight + 1),
                    Phase = changed ? Phase.Opening : Phase.WaitForText
                };
                // FAF0 tests whether either old extent changed. The update which
                // reaches88 starts no task; the next update starts it and draws.
                return new(Mask: Mask, BeginText: !changed);
            case Phase.WaitForText:
                if (!input.TextRunning) Snapshot = Snapshot with { Phase = Phase.Closing };
                return default;
            case Phase.Closing:
                if (!input.ContinuationPending)
                {
                    int changedExtents = (Snapshot.HalfWidth != 0 ? 1 : 0) + (Snapshot.HalfHeight != 0 ? 1 : 0);
                    Snapshot = Snapshot with
                    {
                        HalfWidth = (byte)System.Math.Max(0, Snapshot.HalfWidth - 1),
                        HalfHeight = (byte)System.Math.Max(0, Snapshot.HalfHeight - 1)
                    };
                    // FB43 compares the number of changed extents with ONE.
                    // Waiting for both extents to become zero adds39 wrong updates.
                    if (changedExtents != 1) return new(Mask: Mask);
                }
                if (input.ResourceBusy) return default;
                Snapshot = Snapshot with { Phase = Phase.Cleanup };
                return new(FinishPrinting: true, ReleaseSceneLocks: true, ClearMask: !input.ContinuationPending);
            case Phase.Cleanup:
                Snapshot = Snapshot with { Phase = Phase.Removed };
                return new(RestorePreviousScene: !input.ContinuationPending,
                    ReuseOpenWindow: input.ContinuationPending, Remove: true);
            case Phase.Removed:
                return default;
            default:
                throw new InvalidOperationException("Invalid X3 capsule dialogue window phase.");
        }
    }

    public void Restore(State value)
    {
        bool openingGeometry = value.HalfHeight == System.Math.Min(value.HalfWidth, TargetHalfHeight);
        bool full = value.HalfWidth == TargetHalfWidth && value.HalfHeight == TargetHalfHeight;
        bool closingGeometry = value.HalfHeight == 0 ? value.HalfWidth <= TargetHalfWidth - TargetHalfHeight :
            value.HalfWidth - value.HalfHeight == TargetHalfWidth - TargetHalfHeight;
        bool valid = value.Phase switch
        {
            Phase.WaitForFont or Phase.WaitForPaletteBackup or Phase.Initialize => value.HalfWidth == 0 && value.HalfHeight == 0,
            Phase.Opening => openingGeometry,
            Phase.WaitForText => full,
            Phase.Closing => closingGeometry,
            Phase.Cleanup or Phase.Removed => openingGeometry || closingGeometry,
            _ => false
        };
        if (!Enum.IsDefined(value.Phase) || value.HalfWidth > TargetHalfWidth || value.HalfHeight > TargetHalfHeight || !valid)
            throw new ArgumentException("Invalid X3 capsule dialogue window state.", nameof(value));
        Snapshot = value;
    }
}
