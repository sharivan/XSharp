using System;
using System.Drawing;
using XSharp.Engine.Content;
using XSharp.Engine.Parity;
using XSharp.Graphics.Snes;
using Color = XSharp.Graphics.Color;

namespace XSharp.Engine;

/// <summary>One submitted pair of Cx4 window pages. The camera belongs to the
/// actor pass that posted $22. A later follow update cannot move these rows.</summary>
public readonly record struct X2SearchlightWindow(int Left, int Top, int X, int Y,
    int Heading, bool Narrow, bool MaskObjects, ushort FixedColor)
{
    public void Generate(Span<byte> pages)
    {
        int center = (Heading - 128) & 255;
        int spread = Narrow ? 0 : 16;
        Cx4Window.Generate(pages, Left, Top, X, Y, center - spread, center + spread, Narrow ? 256 : 0);
    }

    // $2130 = $82. On the even pass the color window clips main to black.
    // A masked sub screen uses fixed color without halving the sum.
    public Color LaserColor(Color backdrop)
    {
        if (MaskObjects) return Color.FromBgra(SnesTileRenderer.Color(FixedColor));
        int fixedColor = FixedColor;
        int Channel(int shift, byte source) => System.Math.Min(31, (source >> 3) + (fixedColor >> shift & 31));
        ushort sum = (ushort)(Channel(0, backdrop.R) | Channel(5, backdrop.G) << 5 | Channel(10, backdrop.B) << 10);
        return Color.FromBgra(SnesTileRenderer.Color(sum));
    }
}

public interface IX2SearchlightWindow
{
    X2SearchlightWindow SubmittedWindow { get; }
}

public abstract partial class BaseEngine
{
    private IX2SearchlightWindow activeSearchlight;
    private readonly Rectangle[] searchlightSpans = new Rectangle[Consts.SCREEN_HEIGHT];
    private int searchlightCount;
    private ReadOnlySpan<Rectangle> SearchlightSpans => searchlightSpans.AsSpan(0, searchlightCount);

    public bool ComposesSearchlight(IX2SearchlightWindow source) => ReferenceEquals(activeSearchlight, source);

    internal static int ProjectSearchlight(X2SearchlightWindow window, Span<Rectangle> spans,
        int viewWidth, int viewHeight, int width, int height)
    {
        Span<byte> pages = stackalloc byte[2 * Cx4Window.PageSize];
        window.Generate(pages);
        int count = 0;
        int dx = (viewWidth - Consts.SCREEN_WIDTH) / 2, dy = (viewHeight - Consts.SCREEN_HEIGHT) / 2;
        for (int row = 0; row < Consts.SCREEN_HEIGHT; row++)
        {
            int left = pages[row], right = pages[row + Cx4Window.PageSize];
            if (left > right) continue;
            var dest = WaterPixels(new(left + dx, right + dx + 1, row + dy, row + dy + 1),
                0, 0, viewWidth, viewHeight, width, height);
            if (dest.IsEmpty) continue;
            if (count > 0 && spans[count - 1] is var last && last.Bottom == dest.Top &&
                last.Left == dest.Left && last.Right == dest.Right)
                spans[count - 1] = Rectangle.FromLTRB(last.Left, last.Top, last.Right, dest.Bottom);
            else
                spans[count++] = dest;
        }
        return count;
    }

    private void PrepareSearchlight(bool giga)
    {
        activeSearchlight = null;
        searchlightCount = 0;
        if (giga || Editing || snesPass == null || CurrentGame != OriginalGame.X2 ||
            !drawSprites || !GameplayLayerVisible("actors")) return;
        // The fallback sprite belongs beside its emitter. A level can
        // explicitly place that actor on either side of the upper map.
        foreach (var layer in sprites)
        foreach (var sprite in layer)
        {
            if (sprite is not IX2SearchlightWindow source || !sprite.Alive || sprite.MarkedToRemove ||
                !sprite.Visible || IsInterfaceEntity(sprite) || Stage.EntityLayer(sprite) != "actors") continue;
            if (ActiveLayerBlend() != null) return;
            activeSearchlight = source;
            searchlightCount = ProjectSearchlight(source.SubmittedWindow, searchlightSpans,
                Camera.Width.Floor(), Camera.Height.Floor(), stageTexture.Width, stageTexture.Height);
            return;
        }
    }

    // $212E/$212F mask the same OBJ and map pixels in main and sub.
    // Save the unobscured rows before a masked layer, then put those rows
    // back after its normal draw. No readback or second actor visit.
    private void SaveSearchlightRows(Color? fill = null)
    {
        SetRenderTarget(0, snesPass.RenderTarget);
        try
        {
            if (fill is { } color) Clear(color);
            else DrawWaterRegions(stageTexture, SearchlightSpans, null);
        }
        finally { SetRenderTarget(0, stageTexture.RenderTarget); }
    }

    private void RestoreSearchlightRows() => DrawWaterRegions(snesPass, SearchlightSpans, null);

    private void BeginSearchlightLayer(int layer)
    {
        if (searchlightCount == 0) return;
        var window = activeSearchlight.SubmittedWindow;
        if (!window.Narrow)
        {
            if (window.MaskObjects) SaveSearchlightRows();
        }
        else if (!window.MaskObjects)
        {
            // Odd laser visits leave OBJ visible. The lower map pass gives
            // way to fixed color, then the upper map pass gives way to OBJ.
            if (layer == 0)
                SaveSearchlightRows(window.LaserColor(customLevel?.NativeBackdrop ?? BackgroundColor));
            RestoreSearchlightRows();
        }
    }

    private void EndSearchlightLayer(int layer)
    {
        if (searchlightCount == 0) return;
        var window = activeSearchlight.SubmittedWindow;
        if (!window.Narrow)
        {
            if (window.MaskObjects) RestoreSearchlightRows();
        }
        else if (!window.MaskObjects && layer == 0)
            SaveSearchlightRows();
        else if (window.MaskObjects && layer == 1)
        {
            SaveSearchlightRows(window.LaserColor(Color.Black));
            RestoreSearchlightRows();
        }
    }

    // BG3 is masked every active visit. The ordinary underwater pass
    // retains the scene in snesPass only within its own copy bounds.
    private void RestoreSearchlightWater(Rectangle bounds)
    {
        Span<Rectangle> runs = stackalloc Rectangle[Consts.SCREEN_HEIGHT];
        int count = 0;
        foreach (var span in SearchlightSpans)
        {
            var overlap = Rectangle.Intersect(span, bounds);
            if (overlap.Width > 0 && overlap.Height > 0) runs[count++] = overlap;
        }
        if (count > 0) DrawWaterRegions(snesPass, runs[..count], null);
    }
}
