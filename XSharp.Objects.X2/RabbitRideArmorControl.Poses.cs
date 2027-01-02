namespace XSharp.Objects.X2;

public sealed partial class RabbitRideArmorControl
{
    // $08:C690 selects immediately. Only an explicit $08:C673 advance
    // spends one update. Vehicle $1E and rider sheets $6A/$6B share these
    // timing and contact markers. Image indices refer to the existing art.
    private enum Pose : byte
    {
        Stand, Walk, Punch, Air, Land, AirPunch, Dash, Brake, DashPunch, Board,
        Settle, Charge, ChargeDash, Recover = 14, Release, ReleaseFromDash
    }

    private enum Strike { None, Near, Middle, Extended, Spin, Boosted }
    private readonly record struct PoseFrame(int Image, int Duration, Strike Reach = Strike.None, byte Command = 0);
    private sealed record Clip(int Loop, PoseFrame[] Frames);

    private static Clip PunchClip(int first, int rest) => new(5,
    [
        new(first, 3, Strike.Near), new(first + 1, 3, Strike.Middle), new(first + 2, 6, Strike.Extended),
        new(first + 1, 3), new(first, 3), new(rest, rest == 20 ? 16 : 48)
    ]);

    private static readonly Dictionary<Pose, Clip> Clips = new()
    {
        [Pose.Stand] = new(0, [new(0, 16)]),
        [Pose.Walk] = new(0,
        [
            new(1, 6), new(2, 6), new(3, 1, Command: 0x32), new(3, 6), new(4, 6),
            new(5, 6), new(6, 6), new(7, 1, Command: 0x33), new(7, 6), new(8, 6)
        ]),
        [Pose.Punch] = PunchClip(9, 0),
        [Pose.Air] = new(0, [new(12, 16)]),
        [Pose.Land] = new(4, [new(13, 3), new(0, 3), new(14, 4), new(15, 4), new(0, 32)]),
        [Pose.AirPunch] = PunchClip(16, 12),
        [Pose.Dash] = new(2, [new(0, 8), new(19, 8), new(20, 48)]),
        [Pose.Brake] = new(2, [new(20, 16), new(19, 4), new(0, 48)]),
        [Pose.DashPunch] = PunchClip(21, 20),
        [Pose.Board] = new(4, [new(26, 8), new(25, 8), new(24, 12), new(0, 1), new(0, 48)]),
        [Pose.Settle] = new(2, [new(24, 8), new(25, 8), new(26, 8)]),
        [Pose.Charge] = new(0, [new(20, 1, Strike.Spin), new(27, 1, Strike.Spin), new(28, 2, Strike.Spin)]),
        [Pose.ChargeDash] = new(0, [new(28, 1, Strike.Spin), new(29, 1, Strike.Spin), new(30, 1, Strike.Spin)]),
        [Pose.Recover] = new(1, [new(21, 3), new(30, 3)]),
        [Pose.Release] = new(2,
        [
            new(30, 3, Strike.Spin), new(21, 3, Strike.Near), new(22, 1, Strike.Extended),
            new(31, 1, Strike.Extended), new(32, 1, Strike.Extended)
        ]),
        [Pose.ReleaseFromDash] = new(2,
        [
            new(30, 3, Strike.Spin), new(21, 3, Strike.Near), new(33, 1, Strike.Boosted),
            new(34, 1, Strike.Boosted), new(35, 1, Strike.Boosted)
        ])
    };

    private Pose pose;
    private int poseIndex, poseRemaining;
    private PoseFrame CurrentFrame => Clips[pose].Frames[poseIndex];
    private bool PoseComplete => poseIndex == Clips[pose].Frames.Length - 1;
    public int Image => CurrentFrame.Image;
    // $03:84EF requests the stationary effect on the final board marker,
    // before the next visit queues standing.
    internal bool BoardingEffectThisFrame => State == RabbitRideArmorState.Mounting && PoseComplete;
    public byte RiderPose { get; private set; }

    private void SelectPose(Pose next)
    {
        pose = next;
        poseIndex = 0;
        poseRemaining = CurrentFrame.Duration;
        if (Mounted)
            RiderPose = (byte)next;
    }

    private void AdvancePose()
    {
        if (--poseRemaining > 0)
            return;
        poseIndex = PoseComplete ? Clips[pose].Loop : poseIndex + 1;
        poseRemaining = CurrentFrame.Duration;
    }

    // $01:A8FA..A91E. The host owns the weapon pool. A failed request
    // must suppress hits for the entire stroke, without stopping its clock.
    public bool PunchActive => Mounted && CurrentFrame.Reach != Strike.None;
    public byte PunchKind => CurrentFrame.Reach == Strike.Boosted ? (byte)0x1A : (byte)0x19;
    // Row 3 is the default. Receivers with a native response row use PunchKind.
    public int PunchDamage => PunchKind == 0x1A ? 32 : 16;
    public int PunchStage => !PunchActive ? -1 : CurrentFrame.Reach switch
    {
        Strike.Near => 0,
        Strike.Middle => 1,
        Strike.Extended or Strike.Boosted => 2,
        Strike.Spin => 3,
        _ => -1
    };

    // Signed center from the armor's integer origin and unsigned half extents
    // of the four records at $06:BA3D. Only the X offset is mirrored.
    private (int X, int Y, int Rx, int Ry) PunchBox => PunchStage switch
    {
        0 => (7, 7, 21, 15),
        1 => (32, 2, 21, 15),
        2 => (40, 4, 21, 19),
        3 => (11, 8, 27, 16),
        _ => default
    };
    public int PunchX => Facing * PunchBox.X;
    public int PunchY => PunchBox.Y;
    public int PunchHalfWidth => PunchBox.Rx;
    public int PunchHalfHeight => PunchBox.Ry;
}
