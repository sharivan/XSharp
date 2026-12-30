using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Logical;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly record struct OverlayColors(Color Backdrop, Color First, Color Second, Color Third);
    private readonly Dictionary<(string Path, bool Background), (ITexture Image, Palette Colors, OverlayColors Key)> sceneryPlanes = new();
    private HighwayPalette snowForeground;
    private Palette snowBackground;
    private Palette sceneryPaletteSource, sceneryPaletteResult;
    private long scenerySourceRevision;
    private int sceneryDarkness;
    internal Palette RenderBackgroundPalette { get; private set; }

    internal sealed record ScenerySource(int Width, int Height, byte[] Indices)
    {
        internal bool StagePalette { get; init; }
        internal byte[] Wireframe { get; init; }

        internal static ScenerySource Read(string path, JsonElement data, bool background)
        {
            if (data.ValueKind != JsonValueKind.Object ||
                !data.TryGetProperty("width", out var w) || w.ValueKind != JsonValueKind.Number || !w.TryGetInt32(out int width) ||
                !data.TryGetProperty("height", out var h) || h.ValueKind != JsonValueKind.Number || !h.TryGetInt32(out int height) ||
                width is <= 0 or > 4096 || height is <= 0 or > 4096 ||
                !data.TryGetProperty("indices", out var indices) || indices.ValueKind != JsonValueKind.String ||
                !indices.TryGetBytesFromBase64(out var pixels) || pixels.Length != width * height ||
                Array.Exists(pixels, value => value > (background ? 127 : 3)))
                throw new InvalidDataException("Invalid scenery plane: " + path);
            return new(width, height, pixels);
        }
    }
    private readonly Dictionary<(string Path, bool Background), ScenerySource> scenerySources = new();
    private bool hasSnowfall;

    internal void PrepareSceneryOverlay(string path, JsonElement data, bool background = false, bool snowfall = false)
    {
        if (!scenerySources.TryGetValue((path, background), out var source))
            source = ScenerySource.Read(path, data, background);
        PrepareSceneryOverlay(path, source, background, snowfall);
    }

    internal void PrepareSceneryOverlay(string path, ScenerySource source, bool background, bool snowfall)
    {
        var key = (path, background);
        scenerySources.TryAdd(key, source);
        hasSnowfall |= snowfall;
        PrepareSceneryTexture(key, source);
    }

    private void RecreateSceneryResources()
    {
        // Level entities and their scroll clocks survive a device change.
        // Reuse the validated plane data without reopening or respawning the map.
        foreach (var (key, source) in scenerySources)
            PrepareSceneryTexture(key, source);
    }

    private void DisposeSceneryResources()
    {
        foreach (var plane in sceneryPlanes.Values)
            DisposeResource(plane.Image);
        sceneryPlanes.Clear();
        // The palette registry owns the palette textures.
        snowForeground = null;
        snowBackground = null;
        sceneryPaletteSource = sceneryPaletteResult = RenderBackgroundPalette = RenderForegroundPalette = null;
    }

    private void PrepareSceneryTexture((string Path, bool Background) key, ScenerySource source)
    {
        if (!SupportsSnesColorComposition && source.Wireframe == null && !source.StagePalette) return;
        if (hasSnowfall && snowForeground == null)
        {
            snowForeground = new HighwayPalette(PrecachePalette("snow/foreground", [], 256, false), neutral: true);
            snowBackground = PrecachePalette("snow/background", [], 256, false);
        }
        if (sceneryPlanes.ContainsKey(key)) return;
        var (width, height, _) = source;
        var (path, background) = key;
        var palette = source.StagePalette ? null : background
            ? PrecachePalette("parallax/" + path, new Color[256], 256, false)
            : PrecachePalette("scenery/" + path, new Color[4], 256, false);
        var image = CreateEmptyTexture(width, height, Format.L8);
        try
        {
            UploadScenery(image, source);
            sceneryPlanes.Add(key, (image, palette, default));
        }
        catch
        {
            DisposeResource(image);
            throw;
        }
    }

    private static void UploadScenery(ITexture image, ScenerySource source)
    {
        var (width, height, pixels) = source;
        var locked = image.LockRectangle();
        try
        {
            if (width == locked.Pitch)
                Marshal.Copy(pixels, 0, locked.DataPointer, width * height);
            else
                for (int y = 0; y < height; y++)
                    Marshal.Copy(pixels, y * width, IntPtr.Add(locked.DataPointer, y * locked.Pitch), width);
        }
        finally { image.UnlockRectangle(); }
    }

    private void RenderParallaxPlanes()
    {
        if (sceneryPlanes.Count == 0 || BackgroundPalette == null) return;
        DrawStagScenery();
        DrawOstrichScenery();
        foreach (var entity in aliveEntities)
        {
            if (snowForeground != null && entity is ScrollingOverlay
                { Alive: true, Enabled: true, MarkedToRemove: false, Snowfall: true, Darkness: > 0 } snow && !IsInterfaceEntity(snow))
            {
                RenderBackgroundPalette = SubtractSceneryColors(snowBackground, snow.Darkness);
                if (ForegroundPalette != null)
                    RenderForegroundPalette = snowForeground.Apply(ForegroundPalette, snow.Darkness);
            }
            if (entity is not ParallaxPlane { Alive: true, Enabled: true, MarkedToRemove: false } plane || IsInterfaceEntity(entity))
                continue;
            if (plane.BackgroundDarkness > 0 && sceneryPlanes.TryGetValue((plane.Image, true), out var data))
                RenderBackgroundPalette = SubtractSceneryColors(data.Colors, plane.BackgroundDarkness);
            DrawParallaxPlane(plane);
        }
    }

    internal void DrawParallaxPlane(ParallaxPlane plane)
    {
        if (!sceneryPlanes.TryGetValue((plane.Image, true), out var data)) return;
        if (plane.BackdropRgb is >= 0 and <= 0xFFFFFF)
        {
            int amount = plane.BackgroundDarkness;
            uint rgb = (uint)plane.BackdropRgb;
            if (amount > 0)
                rgb = XSharp.Graphics.Snes.SnesTileRenderer.SubtractFixedColor(rgb, amount, amount, amount);
            FillRectangle(RenderRectangle, Color.FromBgra(rgb | 0xFF000000u), FadingControl);
        }
        if (!plane.Active) return;
        var palette = SubtractSceneryColors(data.Colors, plane.Darkness);
        DrawRepeatedScenery(data.Image, palette, FadingControl, plane.Scroll.X.Floor(), plane.Scroll.Y.Floor());
    }

    internal Palette SubtractSceneryColors(Palette destination, int darkness)
    {
        var source = BackgroundPalette;
        if (darkness == 0) return source;
        if (source == sceneryPaletteSource && source.ContentRevision == scenerySourceRevision &&
            destination == sceneryPaletteResult && darkness == sceneryDarkness)
            return destination;

        Span<Color> colors = stackalloc Color[256];
        int count = System.Math.Min(source.Capacity, colors.Length);
        source.CopyColors(colors[..count]);
        colors[count..].Clear();
        for (int i = 0; i < count; i++)
        {
            var color = colors[i];
            if (color.A == 0) continue;
            var rgb = XSharp.Graphics.Snes.SnesTileRenderer.SubtractFixedColor(
                (uint)color.ToBgra(), darkness, darkness, darkness);
            colors[i] = Color.FromBgra((rgb & 0xFFFFFF) | ((uint)color.A << 24));
        }
        destination.SetColors(0, colors);
        sceneryPaletteSource = source;
        scenerySourceRevision = source.ContentRevision;
        sceneryPaletteResult = destination;
        sceneryDarkness = darkness;
        return destination;
    }

    private void DrawRepeatedScenery(ITexture image, Palette palette, FadingControl fade, int left, int top)
    {
        int width = image.Width, height = image.Height;
        int startX = -((left % width + width) % width);
        int startY = -((top % height + height) % height);
        var scale = Matrix.Scaling(AnimationDrawScale);
        for (int y = startY; y < Camera.Height; y += height)
            for (int x = startX; x < Camera.Width; x += width)
                RenderSprite(image, palette, fade, Camera.LeftTop + new Vector(x, y), scale);
    }

    protected bool DrawingAdditiveScenery { get; private set; }

    /// <summary>Add a fixed color within an active color window. Like
    /// overlay sprites the draw is scoped, including on a device failure.</summary>
    public void FillAdditiveWindow(Box box, Color color, FadingControl fade)
    {
        bool saved = DrawingAdditiveScenery;
        DrawingAdditiveScenery = true;
        try { FillRectangle(box, color, fade); }
        finally { DrawingAdditiveScenery = saved; }
    }

    internal void DrawSceneryOverlay(string path, int offset, int first, int second, int third)
    {
        static Color Gray(int n)
        {
            int value = n * 255 / 31;
            return new Color(value, value, value, 255);
        }
        DrawOverlay(path, offset, 0, new(default, Gray(first), Gray(second), Gray(third)), true);
    }

    // $2131=$7F averages the main BG3 (including its black backdrop) with
    // the scrolling world on the sub-screen. HUD drawing follows this pass.
    internal void DrawSnowOverlay(string path, int x, int y, Color first, Color second, Color third) =>
        DrawOverlay(path, x, y, new(new Color(0, 0, 0, 128), first, second, third), false);

    private void DrawOverlay(string path, int x, int y, OverlayColors key, bool additive)
    {
        if (!drawBackground || !GameplayLayerVisible("background") || !sceneryPlanes.TryGetValue((path, false), out var plane))
            return;
        if (plane.Key != key)
        {
            plane.Colors.SetColors(0, [key.Backdrop, key.First, key.Second, key.Third]);
            sceneryPlanes[(path, false)] = (plane.Image, plane.Colors, key);
        }

        DrawingAdditiveScenery = additive;
        try
        {
            DrawRepeatedScenery(plane.Image, plane.Colors, FadingControl, x, y);
        }
        finally { DrawingAdditiveScenery = false; }
    }
}
