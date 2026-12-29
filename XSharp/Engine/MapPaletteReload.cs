using XSharp.Engine.Entities.Triggers;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>
    /// Reload the stage map colors before applying a palette selector.
    /// Keep sprite banks and live tile selections. Ordinary palette triggers
    /// use <see cref="Palette"/> and retain rows absent from the selector.
    /// </summary>
    public void ReloadStageMapPalette(int selector)
    {
        if (customLevel?.NativePaletteWrites != true)
        {
            Palette = selector;
            return;
        }

        var target = CurrentResourceState with { Palette = selector };
        customLevel.SelectGraphics(this, target, DynamicProperty.PALETTE, reloadMapPalette: true);
        CurrentResourceState = target;
    }
}
