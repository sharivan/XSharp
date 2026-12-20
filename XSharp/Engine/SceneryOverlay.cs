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
    private readonly Dictionary<(string Path, bool Background), (ITexture Image, Palette Colors, int Key)> sceneryPlanes = new();
    private Palette sceneryPaletteSource, sceneryPaletteResult;
    private long scenerySourceRevision;
    private int sceneryDarkness;
    internal Palette RenderBackgroundPalette { get; private set; }

    internal void PrepareSceneryOverlay(string path, JsonElement data, bool background = false)
    {
        if (sceneryPlanes.ContainsKey((path, background))) return;
        int width = data.GetProperty("width").GetInt32(), height = data.GetProperty("height").GetInt32();
        byte[] pixels = data.GetProperty("indices").GetBytesFromBase64();
        if (width <= 0 || height <= 0 || width > 4096 || height > 4096 || width * height != pixels.Length ||
            Array.Exists(pixels, value => value > (background ? 127 : 3)))
            throw new InvalidDataException("Invalid scenery plane: " + path);
        if (!SupportsSnesColorComposition) return;
        var palette = background
            ? PrecachePalette("parallax/" + path, new Color[256], 256, false)
            : PrecachePalette("scenery/" + path, new Color[4], 256, false);
        var image = CreateEmptyTexture(width, height, Format.L8);
        try
        {
            var locked = image.LockRectangle();
            try
            {
                for (int y = 0; y < height; y++)
                    Marshal.Copy(pixels, y * width, IntPtr.Add(locked.DataPointer, y * locked.Pitch), width);
            }
            finally { image.UnlockRectangle(); }
            sceneryPlanes.Add((path, background), (image, palette, -1));
        }
        catch
        {
            DisposeResource(image);
            throw;
        }
    }

    private void RenderParallaxPlanes()
    {
        if (sceneryPlanes.Count == 0 || BackgroundPalette == null) return;
        foreach (var entity in aliveEntities)
        {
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

    internal void DrawSceneryOverlay(string path, int offset, int first, int second, int third)
    {
        if (!drawBackground || !GameplayLayerVisible("background") || !sceneryPlanes.TryGetValue((path, false), out var plane))
            return;
        static Color Gray(int n)
        {
            int value = n * 255 / 31;
            return new Color(value, value, value, 255);
        }
        int key = first | second << 8 | third << 16;
        if (plane.Key != key)
        {
            plane.Colors.SetColors(1, [Gray(first), Gray(second), Gray(third)]);
            sceneryPlanes[(path, false)] = (plane.Image, plane.Colors, key);
        }

        DrawingAdditiveScenery = true;
        try
        {
            DrawRepeatedScenery(plane.Image, plane.Colors, FadingControl, offset, 0);
        }
        finally { DrawingAdditiveScenery = false; }
    }
}
