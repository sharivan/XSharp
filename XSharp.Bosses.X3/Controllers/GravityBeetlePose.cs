namespace XSharp.Bosses.X3;

/// <summary>Presentation of the body after GravityBeetleControl.Tick.</summary>
public static class GravityBeetlePose
{
    /// <summary>Returns the assembly $5B image index, or -1 before the first draw.</summary>
    public static int BodyFrame(GravityBeetleControl body)
    {
        ArgumentNullException.ThrowIfNull(body);
        // $13:F342 selects script 4 and returns. The next dispatch at $13:F346
        // queues the first draw and decrements the initial 255-tick pose.
        return body.State switch
        {
            GravityBeetleControl.Phase.Waiting => -1,
            GravityBeetleControl.Phase.EntryDelay when body.FrameTicks == 255 => -1,
            _ => body.Pose
        };
    }
}
