using System;
using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // X3 $39:B8AF..B932 reads right, left, lower and upper Y at $06:DFF3.
    // WH1 includes the rightmost pixel. At right == camera X the controller
    // takes the fallback anyway. The lower word is a scanline count from
    // camera Y, so the last nominal world row is already outside the span.
    // Extend the native 256 x 224 clip to the host view in world pixels.
    private static WaterWindow? ClipX3WaterWindow(WaterWindow window, int left, int top, int viewWidth, int viewHeight)
    {
        if (viewWidth <= 0 || viewHeight <= 0 ||
            window.Right - 1 <= left || window.Left >= left + viewWidth ||
            window.Bottom - 1 <= top || window.Top >= top + viewHeight)
            return null;

        // $39:B916 uses 240 inner lines if the lower edge is off screen.
        // In the visible area this covers everything after the top run.
        return new WaterWindow(System.Math.Max(left, window.Left), System.Math.Min(left + viewWidth, window.Right),
            System.Math.Max(top, window.Top), System.Math.Min(top + viewHeight, window.Bottom - 1));
    }

    // $39:B74E initializes BG3VOFS to zero on setup. $39:B8A9 always copies
    // camera X to BG3HOFS. Only a successful clip reaches $39:B9BA..B9CE,
    // so the caller supplies the last VOFS for this active descriptor.
    internal static int X3WaterVOffset(WaterWindow window, int left, int top, int viewWidth, int viewHeight, int previousOffset)
        => ClipX3WaterWindow(window, left, top, viewWidth, viewHeight).HasValue
            ? WaterScrollY(OriginalGame.X3, top, window.Top)
            : previousOffset;

    // An active descriptor produces up to three disjoint half-open world
    // rectangles in scanline order. The first HDMA count starts at image
    // row zero. The +1 for BG3 texture sampling belongs only to the shader.
    internal static int ProjectX3WaterWindow(Span<WaterWindow> bands, WaterWindow window,
        int left, int top, int viewWidth, int viewHeight)
    {
        if (viewWidth <= 0 || viewHeight <= 0 || window.Left >= window.Right || window.Top >= window.Bottom)
            return 0;

        // $39:B72C/$B744 invert window 1 for main BG3. $08:831D..8326
        // copies $0962/$0964 to $0912/$0914. Both WH endpoints are inclusive,
        // so the default pair (0,0) admits the first screen column only.
        var column = new WaterWindow(left, left + 1, top, top + viewHeight);
        if (ClipX3WaterWindow(window, left, top, viewWidth, viewHeight) is not { } inner || inner.Top >= inner.Bottom)
        {
            // $39:B885..B89E writes one default line and a terminator.
            // WH0/WH1 retain their last values for the remaining lines.
            bands[0] = column;
            return 1;
        }

        // $39:B935..B9B5 emits an optional default run, the clipped pair
        // and one closing default line. Counts over 127 split at 127.
        int count = 0;
        if (inner.Top > top)
            bands[count++] = column with { Bottom = inner.Top };
        bands[count++] = inner;
        if (inner.Bottom < column.Bottom)
            bands[count++] = column with { Top = inner.Bottom };
        return count;
    }
}
