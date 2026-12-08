namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly Timing.FixedRateClock simulationClock = new(System.Diagnostics.Stopwatch.Frequency, Consts.TICKRATE);
    private bool presentationOnly;
    private Timing.FrameWaiter frameWaiter;

    /// <summary>Present every admitted simulation update. Slow presentation slows
    /// gameplay rather than skipping its intermediate images. Faster displays
    /// repeat without polling input, consuming a movie row or advancing RNG.</summary>
    private void RenderVideoFrame(long timestamp)
    {
        int ticks = simulationClock.Consume(timestamp);
        try
        {
            presentationOnly = ticks == 0;
            if (presentationOnly) RenderSingleFrame();
            else RenderConsoleTimedFrame();
        }
        finally { presentationOnly = false; }
    }

    /// <summary>Presentation preference, applied by the renderer at the next
    /// safe frame boundary. Simulation and manual frame advance keep their own clock.</summary>
    public bool VerticalSync { get; set; } = Consts.VSYNC;
    public virtual bool? ActiveVerticalSync => null;

    /// <summary>Apply device settings before input/AI starts, so a device reset
    /// cannot discard the physics half of an already-started simulation update.</summary>
    protected virtual void PrepareFrame() { }
}
