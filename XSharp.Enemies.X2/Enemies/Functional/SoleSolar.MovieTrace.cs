namespace XSharp.Enemies.X2;

public sealed partial class SoleSolar
{
    // Assembly $15. These addresses describe the active entry to the movie
    // audit. Animation selection and actor timing remain with the controller.
    internal object DescribeSolar()
    {
        int start = pose switch
        {
            Pose.Idle => 0xB066,
            Pose.Wake => 0xB06B,
            Pose.Open => 0xB079,
            Pose.Charge => 0xB09C,
            Pose.Close => 0xB0AA,
            Pose.Beam => 0xB0C4,
            Pose.OpenBurst => 0xB0E7,
            Pose.Burst => 0xB10D,
            Pose.CloseBurst => 0xB1AA,
            _ => throw new ArgumentOutOfRangeException()
        };
        var sequence = Poses[(int)pose];
        return new
        {
            routine = Broke || Phase == SoleSolarPhase.LeavingRange ? 4 : 2,
            HomingBurst,
            stemIndex = stem?.Target?.Index ?? -1,
            chargeIndex = spark?.Target?.Index ?? -1,
            releasedChargeAddress = defeatTicks == 0 ? 0 : chargeAddress,
            animationFrame = CurrentAnimation?.CurrentFrame,
            animationRemaining = poseTicks,
            animationFlags = (poseIndex + 1 == sequence.Length ? 0x80 : 0) | (sequence[poseIndex].Marker ? 1 : 0),
            animationScript = start + 3 * poseIndex
        };
    }
}

internal sealed partial class SoleSolarLink
{
    internal object DescribeSolarLink()
    {
        bool falling = detachedAt.HasValue && ticks > 0;
        int elapsed = detachedAt.HasValue ? finalPoseTicks : ticks;
        int index = (elapsed >> 2) & 7;
        return new
        {
            charge,
            animationFrame = CurrentAnimation?.CurrentFrame,
            animationRemaining = falling ? 1 : charge ? 4 - (elapsed & 3) : 8 - (elapsed & 7),
            animationFlags = charge && index != 7 ? 0 : 0x80,
            animationScript = falling ? 0xB187 : charge ? 0xB16D + 3 * index : 0xB168
        };
    }
}
