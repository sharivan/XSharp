using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal readonly record struct X1VictoryCell(byte Image, byte Ticks, string Sequence, int Index, ushort Cursor);

    private bool UsesX1ExitScript => UsesX1VictoryCrystal && !introExitCenter.HasValue &&
        Engine.PlayerProfile.UsesLegacyVisualProjection;

    // $AF:A361. The atlas runs the entrance in reverse with a longer
    // first image. The terminal marker still shows $3D before beam setup.
    private const int X1DepartureVisits = 8;
    private static readonly (byte Duration, byte Image, int Index)[] X1DepartureCells =
    [
        (1, 0x3E, 0), (1, 0x3F, 3), (1, 0x40, 4), (1, 0x41, 5),
        (1, 0x42, 6), (2, 0x3D, 7), (255, 0x3D, 7)
    ];

    // Read the same cell for drawing and tracing. $81:8C8B and $81:8CAA
    // advance the cue and wait without calling the animation routine.
    internal X1VictoryCell? X1VictoryPresentation
    {
        get
        {
            if (!X1VictoryActive || !UsesX1ExitScript || IsCaptured || EncounterHeld || ScriptedWalking)
                return null;
            switch (victoryPhase)
            {
                case X1VictoryPhase.Request:
                case X1VictoryPhase.Initialize:
                    // $81:96DC only requests $1A. Retain an observed wait
                    // cursor, never synthesize one for an airborne handoff.
                    if (!Standing || !x1StandHeld || x1StandScript != StandScript.Idle || x1StandRemaining == 0)
                        return null;
                    var idle = X1CapsulePlayerData.Ground[x1StandEntry];
                    if (RequestPose(idle.Image) is not { } held)
                        return null;
                    return new(idle.Image, x1StandRemaining, held.Sequence, held.Index,
                        (ushort)(0xA378 + x1StandEntry * 3));
                case X1VictoryPhase.Walk when WalkingPresentationTicks is byte ticks:
                    return new((byte)(3 + x1WalkGunFrame), ticks, "Walking", WalkAtlasFrames[x1WalkGunFrame],
                        (ushort)(0xA39E + x1WalkGunFrame * 3));
                case X1VictoryPhase.Centered when Standing:
                case X1VictoryPhase.Wait when Standing:
                    var first = X1CapsulePlayerData.Ground[0];
                    return new(first.Image, first.Duration, "Stand", 0, 0xA378);
                case X1VictoryPhase.Pose when VictoryPosing && victoryTimer > 0 && victoryTimer <= X1VictoryPose.Duration:
                    // $AF:A2C5 has four cells with the same body. The
                    // forehead glint already runs as a separate actor.
                    int elapsed = X1VictoryPose.Duration - victoryTimer;
                    for (int i = 0; i < X1CapsulePlayerData.Celebration.Length; i++)
                    {
                        var cell = X1CapsulePlayerData.Celebration[i];
                        if (elapsed < cell.Duration)
                            return new(cell.Image, (byte)(cell.Duration - elapsed), "Victory", 0, (ushort)(0xA2C5 + i * 3));
                        elapsed -= cell.Duration;
                    }
                    return null;
                case X1VictoryPhase.Depart when state == PlayerState.PRE_TELEPORTING &&
                    victoryTimer is > 0 and <= X1DepartureVisits:
                    int age = X1DepartureVisits - victoryTimer;
                    for (int i = 0; i < X1DepartureCells.Length; i++)
                    {
                        var cell = X1DepartureCells[i];
                        if (age < cell.Duration)
                            return new(cell.Image, (byte)(cell.Duration - age), "PreTeleporting", cell.Index,
                                (ushort)(0xA361 + i * 3));
                        age -= cell.Duration;
                    }
                    return null;
                case X1VictoryPhase.Rise when state == PlayerState.TELEPORTING:
                    // $81:8D12 advances the beam once. $81:8D17 only moves it.
                    return new(0x3C, 254, "Spawn", 0, 0xA345);
                default:
                    return null;
            }
        }
    }
}
