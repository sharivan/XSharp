namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly Timing.FixedRateClock simulationClock = new(System.Diagnostics.Stopwatch.Frequency, Consts.TICKRATE);
    private bool presentationOnly, suppressPresentation;
    private Timing.FrameWaiter frameWaiter;

    /// <summary>Run all due complete updates, presenting only the final result.
    /// A repeated display frame must not poll input, consume a movie row, advance
    /// RNG, or run either half of the entity lifecycle.</summary>
    private void RenderVideoFrame(long timestamp)
    {
        int ticks = simulationClock.Consume(timestamp);
        try
        {
            presentationOnly = ticks == 0;
            for (int i = 0; i < System.Math.Max(1, ticks); i++)
            {
                suppressPresentation = i < ticks - 1;
                if (presentationOnly) RenderSingleFrame();
                else RenderConsoleTimedFrame();
            }
        }
        finally { presentationOnly = false; suppressPresentation = false; }
    }

    /// <summary>Presentation preference, applied by the renderer at the next
    /// safe frame boundary. Simulation and manual frame advance keep their own clock.</summary>
    public bool VerticalSync { get; set; } = Consts.VSYNC;
    public virtual bool? ActiveVerticalSync => null;

    /// <summary>Apply device settings before input/AI starts, so a device reset
    /// cannot discard the physics half of an already-started simulation update.</summary>
    protected virtual void PrepareFrame() { }
}
