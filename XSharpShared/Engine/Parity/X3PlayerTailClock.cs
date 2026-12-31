namespace XSharp.Engine.Parity;

internal readonly record struct X3PlayerTailResult(
    byte Flags11, byte Flags7E, byte SavedPose, byte SavedTable, byte Copy66,
    byte Gate19, byte Contact2C, ushort Held9C, ushort Pressed9E);

/// <summary>
/// X3 USA player work at $04:8059..808F and $04:80A2..80BE. The ordinary
/// dry path has no bubble and no active ice displacement. Pose, table and
/// attributes are read after the independent display service at $04:80A2.
/// </summary>
internal readonly record struct X3PlayerTailClock(
    byte Action, byte Inhibit, byte Index65, byte Flags11, byte Flags7E,
    byte FlagsA2, byte Flags69, byte Pose, byte Table)
{
    public int BeforePose()
    {
        // +$6E short-circuits all three action tests. For ordinary motion
        // the four JSRs still run when both signed drift words are zero.
        int drift = Inhibit != 0 ? 52 : Action switch
        {
            0x6E => 114,
            0x70 => 146,
            0x72 => 178,
            _ => 172 + 192 + 400 + 322 + 374
        };
        // Crossing check, displacement, input reset, bubble and BIT/BVS.
        return 194 + drift + 210 + 162 + 48;
    }

    public int Return(out X3PlayerTailResult after)
    {
        // The caller masks the high bit even if no transfer was needed.
        // Save the pose at player +$A4, leaving the queue cursor at $00A4.
        after = new((byte)((Flags11 & 15) | FlagsA2 | Flags69), (byte)(Flags7E & 0xF7),
            (byte)(Pose & 127), Table, Index65, 0, 0, 0, 0);
        return 470;
    }
}
