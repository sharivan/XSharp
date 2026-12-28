using System;
using XSharp.Engine.Levels;

namespace XSharp.Engine;

/// <summary>Window 1 hides BG1 and BG2, leaving OBJ and the backdrop alone.
/// Return inclusive native screen coordinates. Left > right disables a row.</summary>
public interface IBackgroundWindowSource
{
    (byte Left, byte Right) BackgroundWindow(int row);
}

public abstract partial class BaseEngine
{
    private readonly PowerPlantBand[] visibleMapBands = new PowerPlantBand[2 * Consts.SCREEN_HEIGHT + 2];
    private int visibleMapBandCount;

    private void PrepareBackgroundWindow()
    {
        visibleMapBandCount = 0;
        if (Editing || snesPass == null || !drawSprites || !GameplayLayerVisible("actors")) return;
        foreach (var entity in aliveEntities)
        {
            if (entity is not IBackgroundWindowSource source || !entity.Alive || entity.MarkedToRemove ||
                IsInterfaceEntity(entity)) continue;
            visibleMapBandCount = ProjectBackgroundWindow(source, visibleMapBands,
                Camera.Width.Floor(), Camera.Height.Floor(), snesPass.Width, snesPass.Height);
            break;
        }
    }

    // Only the two map passes are clipped. Coalesce equal scanlines and
    // leave pixels outside the native 256 x 224 viewport untouched.
    internal static int ProjectBackgroundWindow(IBackgroundWindowSource source, Span<PowerPlantBand> bands,
        int viewWidth, int viewHeight, int width, int height)
    {
        int dx = (viewWidth - Consts.SCREEN_WIDTH) / 2;
        int dy = (viewHeight - Consts.SCREEN_HEIGHT) / 2;
        int count = 0, next = 0;
        for (int y = 0; y < Consts.SCREEN_HEIGHT; y++)
        {
            var (left, right) = source.BackgroundWindow(y);
            if (right < left) continue;
            int last = y;
            while (last + 1 < Consts.SCREEN_HEIGHT && source.BackgroundWindow(last + 1) == (left, right))
                last++;
            var hole = WaterPixels(new(left + dx, right + dx + 1, y + dy, last + dy + 1),
                0, 0, viewWidth, viewHeight, width, height);
            y = last;
            if (hole.IsEmpty) continue;
            if (next < hole.Top) bands[count++] = new(0, next, width, hole.Top);
            if (hole.Left > 0) bands[count++] = new(0, hole.Top, hole.Left, hole.Bottom);
            if (hole.Right < width) bands[count++] = new(hole.Right, hole.Top, width, hole.Bottom);
            next = hole.Bottom;
        }
        if (next == 0) return 0;
        if (next < height) bands[count++] = new(0, next, width, height);
        return count;
    }
}
