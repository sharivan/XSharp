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
    // $02:FCB1 opens the ordinary window. $03:AFBA supplies its
    // own centre and extents to the common allocation at $02:FCC8.
    private static Geometry Target(bool upperWindow) => upperWindow ? new(0x80, 0x30, 0x60, 0x20)
        : new(CenterX, CenterY, TargetHalfWidth, TargetHalfHeight);
    public State Snapshot { get; private set; } = new(Phase.WaitForFont, 0, 0);
    public bool Active => Snapshot.Phase != Phase.Removed;
    private Geometry Mask(Geometry target) => new(target.CenterX, target.CenterY, Snapshot.HalfWidth, Snapshot.HalfHeight);

    public Update Advance(Input input = default) => Advance(input, upperWindow: false);

    public Update Advance(Input input, bool upperWindow)
    {
        var target = Target(upperWindow);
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
                Snapshot = new(Phase.Opening, input.ReuseOpenWindow ? target.HalfWidth : (byte)0,
                    input.ReuseOpenWindow ? target.HalfHeight : (byte)0);
                return new(InitializeWindow: true, PaletteResource: input.PreserveExistingPalette ? null : (ushort)0x11C, Mask: Mask(target));
            case Phase.Opening:
                bool changed = Snapshot.HalfWidth != target.HalfWidth || Snapshot.HalfHeight != target.HalfHeight;
                Snapshot = Snapshot with
                {
                    HalfWidth = (byte)System.Math.Min(target.HalfWidth, Snapshot.HalfWidth + 1),
                    HalfHeight = (byte)System.Math.Min(target.HalfHeight, Snapshot.HalfHeight + 1),
                    Phase = changed ? Phase.Opening : Phase.WaitForText
                };
                // FAF0 tests whether either old extent changed. The update which
                // reaches the target starts no task; the next update starts it and draws.
                return new(Mask: Mask(target), BeginText: !changed);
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
                    // The first single-axis decrement releases the mask.
                    if (changedExtents != 1) return new(Mask: Mask(target));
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

    public void Restore(State value) => Restore(value, upperWindow: false);

    public void Restore(State value, bool upperWindow)
    {
        var target = Target(upperWindow);
        bool openingGeometry = value.HalfHeight == System.Math.Min(value.HalfWidth, target.HalfHeight);
        bool full = value.HalfWidth == target.HalfWidth && value.HalfHeight == target.HalfHeight;
        bool closingGeometry = value.HalfHeight == 0 ? value.HalfWidth <= target.HalfWidth - target.HalfHeight :
            value.HalfWidth - value.HalfHeight == target.HalfWidth - target.HalfHeight;
        bool valid = value.Phase switch
        {
            Phase.WaitForFont or Phase.WaitForPaletteBackup or Phase.Initialize => value.HalfWidth == 0 && value.HalfHeight == 0,
            Phase.Opening => openingGeometry,
            Phase.WaitForText => full,
            Phase.Closing => closingGeometry,
            Phase.Cleanup or Phase.Removed => openingGeometry || closingGeometry,
            _ => false
        };
        if (!Enum.IsDefined(value.Phase) || value.HalfWidth > target.HalfWidth || value.HalfHeight > target.HalfHeight || !valid)
            throw new ArgumentException("Invalid X3 capsule dialogue window state.", nameof(value));
        Snapshot = value;
    }
}
