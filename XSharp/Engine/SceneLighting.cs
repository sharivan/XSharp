using System;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private int sceneBrightness = 15;
    /// <summary>Optional SNES scene intensity, 0..15. Lighting affects graphics only;
    /// native menus save the entry intensity and restore it when resuming the scene.
    /// Full intensity is the default; level loading resets it before host callbacks.</summary>
    public int SceneBrightness
    {
        get => sceneBrightness;
        set { if ((uint)value > 15) throw new ArgumentOutOfRangeException(nameof(value)); sceneBrightness = value; }
    }
}
