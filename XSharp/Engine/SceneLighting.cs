using System;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>Optional SNES scene intensity, 0..15. Lighting affects graphics only;
    /// native menus save the entry intensity and restore it when resuming the scene.
    /// Full intensity is the default; level loading resets it before host callbacks.</summary>
    public int SceneBrightness
    {
        get;
        set
        {
            if ((uint) value > 15)
                throw new ArgumentOutOfRangeException(nameof(value));
            field = value;
        }
    } = 15;

    private int frameBrightnessLimit = 15;

    /// <summary>A transient limit on this gameplay frame, independent of level lighting and menu fades.</summary>
    public int GameplayBrightness => System.Math.Min(SceneBrightness,
        Demo?.Opening?.Brightness ?? Demo?.X3PauseReturnBrightness ?? frameBrightnessLimit);

    public void LimitFrameBrightness(int brightness)
    {
        if ((uint)brightness > 15)
            throw new ArgumentOutOfRangeException(nameof(brightness));
        frameBrightnessLimit = System.Math.Min(frameBrightnessLimit, brightness);
    }
}
