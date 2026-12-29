using XSharp.Engine.Entities;
using XSharp.Serialization;

namespace XSharp.Objects.X2;

public sealed partial class RideChaser : IPlayerPoseEffect, IX2PilotPresentation
{
    // $02:A431 selects X's own animation. $08:B3A4 consumes one visit
    // immediately. All four scripts loop their final cell.
    private enum PilotAction { Level, Lean, Recover, Turn }
    private static readonly (byte Image, byte Length)[][] PilotRows =
    [
        [(104, 8)],                                                     // $7E
        [(104, 8), (106, 8), (105, 8)],                                 // $7B
        [(105, 8), (106, 8), (104, 8)],                                 // $7F
        [(104, 7), (107, 8), (108, 9), (108, 6), (107, 8), (104, 9), (104, 9)] // $80
    ];

    [NamedSnapshotOnly] private PilotAction pilotAction;
    [NamedSnapshotOnly] private byte pilotCell, pilotTicks;
    [NamedSnapshotOnly] private bool pilotRebound;

    private void SelectPilot(PilotAction action)
    {
        if (Rider == null) return;
        pilotAction = action;
        pilotCell = 0;
        pilotTicks = PilotRows[(int)action][0].Length;
        pilotRebound = true;
    }

    private void AdvancePilot()
    {
        if (Rider == null) return;
        if (pilotTicks == 0) SelectPilot(PilotAction.Level);
        if (--pilotTicks != 0) return;
        var row = PilotRows[(int)pilotAction];
        if (pilotCell + 1 < row.Length) pilotCell++;
        pilotTicks = row[pilotCell].Length;
        pilotRebound = true;
    }

    private byte PilotImage => PilotRows[(int)pilotAction][pilotCell].Image;

    (byte Image, byte Ticks, bool Rebind)? IX2PilotPresentation.GetPilotPose(Player player) =>
        player == Rider && pilotTicks != 0 ? (PilotImage, pilotTicks, pilotRebound) : null;

    public PlayerPoseOverlay? GetPlayerPose(Player player) =>
        player == Rider && player.MountedVehicle == this ? RideChaserPilot.Select(Engine, PilotImage) : null;
}
