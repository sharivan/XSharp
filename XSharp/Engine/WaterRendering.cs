using System;
using System.Drawing;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using Color = XSharp.Graphics.Color;

namespace XSharp.Engine;

[XSharp.Serialization.Serializable]
internal readonly record struct WaterScroll(int Left, int Vertical);

public abstract partial class BaseEngine
{
    // Project half-open world bounds to the destination samples whose centers
    // they contain. The same edge must round identically for adjacent bands.
    private static int WaterEdge(int position, int origin, double extent, int size)
        => (int)System.Math.Clamp(System.Math.Ceiling(((double)position - origin) * size / extent - 0.5), 0, size);

    internal static Rectangle WaterPixels(WaterWindow window, int cameraX, int cameraY,
        double viewWidth, double viewHeight, int width, int height)
    {
        int left = WaterEdge(window.Left, cameraX, viewWidth, width);
        int right = WaterEdge(window.Right, cameraX, viewWidth, width);
        int top = WaterEdge(window.Top, cameraY, viewHeight, height);
        int bottom = WaterEdge(window.Bottom, cameraY, viewHeight, height);
        return right > left && bottom > top ? Rectangle.FromLTRB(left, top, right, bottom) : Rectangle.Empty;
    }

    // The scratch pass uses the same dimensions as the stage. A null color
    // requests an unfiltered copy with neither fading nor alpha blending.
    protected virtual void DrawWaterRegion(ITexture texture, Rectangle region, SnesWaterColor? water)
    {
    }

    protected virtual void DrawWaterRegions(ITexture texture, ReadOnlySpan<Rectangle> regions, SnesWaterColor? water)
    {
        foreach (var region in regions)
            DrawWaterRegion(texture, region, water);
    }

    // Fallback for a standalone package with no indexed surface strip.
    // Each 32-pixel period in X2 $1C and X3 $3E:FD80 uses the same three slots.
    internal static SnesWaterColor SurfaceRow(int row, Color first, Color second, Color third)
    {
        (int a, int c) = row switch
        {
            1 => (1, 10),
            2 => (11, 12),
            3 => (12, 6),
            4 => (9, 3),
            5 => (5, 0),
            _ => (0, 0)
        };
        if (first == second) a = 0;
        if (third == second) c = 0;
        return new(a == 0 ? default : first, second, c == 0 ? default : third, a, c);
    }

    internal readonly record struct WaterBand(Rectangle Region, SnesWaterColor Color);

    // BG3VOFS is a display register. The water contact reference stays put.
    // X2 $02:E3E7..E3FA jumps past the edge at equality. X3 $39:B9BA..B9CE
    // keeps the partially visible first tile until the camera passes it.
    internal static int WaterScrollY(OriginalGame game, int cameraY, int surface)
    {
        int delta = cameraY - surface;
        return game switch
        {
            OriginalGame.X2 => delta >= 0 ? 8 : System.Math.Max(-256, delta),
            OriginalGame.X3 => delta is >= -240 and < 16 ? delta : -240,
            _ => delta
        };
    }

    // At most eight edge rows and one solid body. Group repeated rows so a
    // static palette or fully submerged camera can use a single lookup.
    internal static int MakeWaterBands(Span<WaterBand> bands, Rectangle region, int surface, int cameraTop,
        double viewHeight, int height, Color fill, ReadOnlySpan<Color> edge)
    {
        int count = 0, start = region.Top;
        int rows = edge.IsEmpty ? 0 : 8;
        for (int row = 0; row <= rows && start < region.Bottom; row++)
        {
            int end = row == rows ? region.Bottom :
                System.Math.Min(region.Bottom, WaterEdge(surface + row + 1, cameraTop, viewHeight, height));
            if (end <= start) continue;

            var color = row == rows ? new SnesWaterColor(fill) : SurfaceRow(row, edge[0], edge[1], edge[2]);
            if (count > 0 && bands[count - 1].Color == color)
                start = bands[--count].Region.Top;
            bands[count++] = new(Rectangle.FromLTRB(region.Left, start, region.Right, end), color);
            start = end;
        }
        return count;
    }

    // X1 $80:8B90 fills tile 2 with $00FF words (BG3 slot 1).
    // $82:F0A7 writes $5565 to that CGRAM entry via $0302..03.
    internal static Color LaunchWaterColor => new(5 << 3, 11 << 3, 21 << 3);

    // X3 $00:DA23 selects $DB7E while the panel owns the camera events.
    // $01:E241 restores the regular pass before the water hold starts.
    private bool X3WaterRestricted => CurrentGame == OriginalGame.X3 && CurrentStage == 4 &&
        Player is { DoorHoldsCameraTriggers: true };

    // One transfer per advancing frame. Re-presenting the same image must
    // not consume the scroll shadows or X3 window staged by this update.
    internal void LatchWaterDisplay()
    {
        if (Player is not { } player) return;
        player.DisplayedWaterScroll = player.SubmittedWaterScroll;
        player.DisplayedWaterWindow = player.SubmittedWaterWindow;
    }

    // Submit after the camera update. The palette belongs to the displayed
    // frame and must not be delayed along with the scroll pair.
    internal void SubmitWaterScroll()
    {
        if (Editing || CurrentGame is not (OriginalGame.X2 or OriginalGame.X3) || Player is not { } player)
            return;
        if (X3WaterRestricted || CurrentGame == OriginalGame.X2 && (player.CrossingBossDoor || player.X2WaterFirstFixedVisit))
            return;
        if (CurrentWaterWindow is not { } window)
        {
            // X3 $39:B821 removes the layer without writing $BD/$BF.
            if (CurrentGame == OriginalGame.X2)
                player.SubmittedWaterScroll = null;
            else
                player.SubmittedWaterWindow = null;
            return;
        }

        var camera = EffectCameraLeftTop;
        int left = camera.X.Floor(), top = camera.Y.Floor();
        if (CurrentGame == OriginalGame.X2)
        {
            // $02:E413 already sampled the moving height. A later writer may
            // have changed collision and contact before we submit BG3VOFS.
            int reference = CurrentStage == 12 && player.X2WaterActive == true && player.WaterReference != 0
                ? player.WaterReference : window.Top;
            player.SubmittedWaterScroll = new(left, WaterScrollY(OriginalGame.X2, top, reference));
        }
        else
        {
            player.X3WaterOffset = X3WaterVOffset(window, left, top, (int)System.Math.Ceiling((double)Camera.Width),
                (int)System.Math.Ceiling((double)Camera.Height),
                player.X3WaterOffset);
            player.SubmittedWaterScroll = new(left, player.X3WaterOffset);
            // The staged WH0/WH1 runs are screen coordinates. Preserve the
            // old origin even when a door later moves the world underneath.
            player.SubmittedWaterWindow = window.Translate(-left, -top);
        }
    }

    internal WaterWindow? BackgroundFlood
    {
        get
        {
            if (Boss is not IBackgroundFloodSource { FloodOrigin: { } origin } ||
                !Boss.Alive || Boss.MarkedToRemove) return null;
            int x = origin.X.Floor(), y = origin.Y.Floor();
            return new(x, x + 256, y, y + 48);
        }
    }

    internal ReadOnlySpan<Color> BackgroundFloodPalette => waterPattern?.FloodPalette;

    private void RenderWaterColors(Palette palette, bool seedLaunchBackdrop = false)
    {
        // HUD sprites also obey the even OBJ window above the waterline
        // and while the transparent BG3 page covers the entire screen.
        if (searchlightCount > 0 && activeSearchlight.SubmittedWindow.MaskObjects)
            RestoreSearchlightRows();

        var flood = BackgroundFlood;
        // X1 stage 02 and the fortress use their own foreground/subscreen
        // blend controllers. Their collision cells do not install this BG3.
        if (Editing || snesPass == null || CurrentGame == OriginalGame.X1 && CurrentStage != 1 ||
            // X2 $00:9868 allocates READY with TM=$13. The next visit
            // dispatches $02:E394 and marks BG3 visible, still at brightness 1.
            CurrentGame == OriginalGame.X2 && (Player is { X2WaterFirstFixedVisit: true } ||
                ReadyHUD is { Alive: true, X2Opening.Remaining: StageReadySequence.Allocated }) ||
            (flood ?? CurrentWaterWindow) is not { } window)
            return;

        var camera = WorldCameraLeftTop;
        int left = camera.X.Floor(), top = camera.Y.Floor();
        double viewWidth = (double)Camera.Width, viewHeight = (double)Camera.Height;
        int columns = (int)System.Math.Ceiling(viewWidth), rows = (int)System.Math.Ceiling(viewHeight);
        int width = stageTexture.Width, height = stageTexture.Height;
        if (columns <= 0 || rows <= 0) return;

        // Line zero of the output is scanline one of the PPU. This shifts
        // texture sampling, not the HDMA mask or any physical water contact.
        Span<WaterWindow> windows = stackalloc WaterWindow[3];
        int count = 1, patternLeft = left, period, pageTop, pageHeight;
        Color body;
        Span<Color> edge = stackalloc Color[3];
        if (flood.HasValue)
        {
            // X3 $13:D1ED selects palette $54 and half-add. $08:CF82
            // enables BG3 over the existing main scene, not an opaque OBJ.
            var colors = BackgroundFloodPalette;
            if (colors.IsEmpty) return;
            body = colors[14];
            for (int i = 0; i < edge.Length; i++)
                edge[i] = FadingControl.Apply(colors[9 + i], FadingControl);
            windows[0] = window;
            patternLeft = left - window.Left;
            pageTop = window.Top;
            pageHeight = window.Bottom - window.Top;
            period = 512;
        }
        else if (CurrentGame == OriginalGame.X1)
        {
            int offset = WaterWindow.X1ScrollY(top, window.Top - WaterWindow.X1Reference);
            pageTop = top + 239 - offset;
            period = 512;
            pageHeight = 512 - 240;
            body = LaunchWaterColor;
            edge = default;
        }
        else
        {
            if (palette == null || palette.Capacity < 15) return;
            Span<Color> colors = stackalloc Color[15];
            palette.CopyColors(colors);
            body = colors[CurrentGame == OriginalGame.X2 ? 13 : 14];
            for (int i = 0; i < edge.Length; i++)
                edge[i] = FadingControl.Apply(colors[9 + i], FadingControl);

            pageHeight = 256;
            if (CurrentGame == OriginalGame.X2)
            {
                var scroll = Player?.DisplayedWaterScroll ??
                    new WaterScroll(left, WaterScrollY(OriginalGame.X2, top, window.Top));
                patternLeft = scroll.Left;
                pageTop = top - 1 - scroll.Vertical;
                period = 512;
            }
            else
            {
                // X3 image t uses the active $0902 table transferred from
                // t-1 and the same visit's $BD/$BF shadows. The current
                // layer gate above still wins on $39:B826. Without a beam
                // position we cannot split that last image at the TM write.
                if (Player is { } player)
                {
                    if (player.DisplayedWaterWindow is not { } published ||
                        player.DisplayedWaterScroll is not { } scroll) return;
                    window = published.Translate(left, top);
                    patternLeft = scroll.Left;
                    pageTop = top - 1 - scroll.Vertical;
                }
                else
                    pageTop = top - 1 - X3WaterVOffset(window, left, top, columns, rows, 0);
                period = 256;
                count = ProjectX3WaterWindow(windows, window, left, top, columns, rows);
            }
        }

        if (!flood.HasValue && CurrentGame != OriginalGame.X3)
            windows[0] = new(left, left + columns, top, top + rows);

        // X2 has a transparent second page. X3 repeats its opaque page,
        // but only inside the active horizontal window. Copy the source
        // once and read that same image for every disjoint color operation.
        if (pageTop > top) pageTop -= period;
        if (pageTop + pageHeight <= top) pageTop += period;
        if (pageTop >= top + rows || count == 0) return;
        var bounds = WaterPixels(new(left, left + columns, System.Math.Max(pageTop, top), top + rows),
            left, top, viewWidth, viewHeight, width, height);
        if (bounds.IsEmpty) return;
        if (!seedLaunchBackdrop)
        {
            SetRenderTarget(0, snesPass.RenderTarget);
            try { DrawWaterRegion(stageTexture, bounds, null); }
            finally { SetRenderTarget(0, stageTexture.RenderTarget); }
        }

        body = FadingControl.Apply(body, FadingControl);
        for (; pageTop < top + rows; pageTop += period)
        {
            foreach (var band in windows[..count])
            {
                int start = System.Math.Max(pageTop, band.Top);
                int end = System.Math.Min(pageTop + pageHeight, band.Bottom);
                if (end <= start) continue;
                var region = WaterPixels(band with { Top = start, Bottom = end },
                    left, top, viewWidth, viewHeight, width, height);
                if (region.IsEmpty) continue;
                if (seedLaunchBackdrop)
                {
                    // X1 $17/$13: an empty subscreen leaves BG3 at full color.
                    // Seed just the wet backdrop before the map and OBJ draws.
                    // Half(BG3, BG3) is BG3, while every opaque texel replaces
                    // this seed even if its RGB happens to equal CGRAM zero.
                    FillRectangle(new XSharp.Math.Geometry.RectangleF(region.X, region.Y, region.Width, region.Height),
                        new Color(body.R, body.G, body.B));
                }
                else
                    ComposeWaterPage(region, pageTop, patternLeft, top, viewWidth, viewHeight, width, height,
                        body, start < pageTop + 8 ? edge : default);
            }
        }
        if (searchlightCount > 0 && !seedLaunchBackdrop)
            RestoreSearchlightWater(bounds);
    }

    private void ComposeWaterPage(Rectangle region, int surface, int left, int top, double viewWidth,
        double viewHeight, int width, int height, Color body, ReadOnlySpan<Color> edge)
    {
        if (!edge.IsEmpty && waterPattern != null && (edge[0] != edge[1] || edge[1] != edge[2]))
        {
            waterPattern.Project(region, surface, left, top, viewWidth, viewHeight, width, height);
            for (int slot = 0; slot < edge.Length; slot++)
            {
                var rectangles = waterPattern.Regions(slot);
                if (!rectangles.IsEmpty)
                    DrawWaterRegions(snesPass, rectangles, new SnesWaterColor(edge[slot]));
            }
            int start = WaterEdge(surface + 8, top, viewHeight, height);
            if (start >= region.Bottom) return;
            region = Rectangle.FromLTRB(region.Left, System.Math.Max(region.Top, start), region.Right, region.Bottom);
            edge = default;
        }
        Span<WaterBand> bands = stackalloc WaterBand[9];
        int count = MakeWaterBands(bands, region, surface, top, viewHeight, height, body, edge);
        foreach (var band in bands[..count])
            DrawWaterRegion(snesPass, band.Region, band.Color);
    }
}
