namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // A scripted movie host can consume one input without beginning a graphics
    // scene or pacing against a display. As in Render, complete the tick even
    // when a transfer consumed its input but held gameplay and its clock.
    internal void AdvanceMovieLogic()
    {
        bool nextFrame = OnFrame();
        if (nextFrame && !Paused && !Freezing && !loadingLevel && Player is { Freezed: false })
            LatchWaterDisplay();
        CompleteLogicalFrame(nextFrame);
    }
}
