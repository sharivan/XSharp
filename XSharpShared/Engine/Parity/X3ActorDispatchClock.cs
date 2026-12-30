using XSharp.Gameplay;

namespace XSharp.Engine.Parity;

/// <summary>$04:8090 up to $80A2. Include the JSL but leave the
/// transfer body to X3PoseTransfer. Only the low table byte is tested.</summary>
internal readonly record struct X3PlayerPoseGate(byte Table, byte SavedTable, byte Pose, byte SavedPose)
{
    public bool Requested => Table != SavedTable || (Pose & 0x7F) != SavedPose;

    public int CpuMasterCycles => Table != SavedTable ? 144 : Requested ? 230 : 174;
}

/// <summary>$01:A7BF through the last steering instruction, before the animation call.</summary>
internal readonly record struct X3FrostFlightClock(ushort Page, byte Timer, short Speed, byte Pad)
{
    public (byte Timer, short Speed) Advance(out int clocks)
    {
        byte timer = Timer;
        short speed = Speed;
        var pulse = X3FrostSteering.Advance(ref timer, ref speed, Pad);
        int penalty = (Page & 255) == 0 ? 0 : 6;
        clocks = pulse switch
        {
            X3SteeringPulse.Waiting => 146 + 3 * penalty,
            X3SteeringPulse.Up => 248 + 4 * penalty,
            X3SteeringPulse.Down => 258 + 4 * penalty,
            _ => 260 + 4 * penalty
        };
        return (timer, speed);
    }
}

/// <summary>$02:FDE1. The counter was incremented before movement.
/// Include the final RTL or JML, excluding the $02:D636 visibility pass.</summary>
internal readonly record struct X3EffectDisplayGate(ushort Page, byte Alternate, byte Counter)
{
    public bool Submitted => (Alternate != 0) == ((Counter & 1) == 0);

    public int CpuMasterCycles
    {
        get
        {
            int reads = (Page & 255) == 0 ? 62 : 74;
            if (Alternate == 0) return reads + 22 + (Submitted ? 16 + 32 : 22 + 44);
            return reads + 16 + (Submitted ? 16 + 22 + 32 : 22 + 44);
        }
    }
}
