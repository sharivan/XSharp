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
    private readonly FadingControl sceneryFade = new();

    internal void PrepareSceneryOverlay(string path, JsonElement data, bool background = false)
    {
        if (sceneryPlanes.ContainsKey((path, background))) return;
        int width = data.GetProperty("width").GetInt32(), height = data.GetProperty("height").GetInt32();
        byte[] pixels = data.GetProperty("indices").GetBytesFromBase64();
        if (width <= 0 || height <= 0 || width > 4096 || height > 4096 || width * height != pixels.Length ||
            Array.Exists(pixels, value => value > (background ? 127 : 3)))
            throw new InvalidDataException("Invalid scenery plane: " + path);
        if (!SupportsSnesColorComposition) return;
        var palette = background ? null : PrecachePalette("scenery/" + path, new Color[4], 256, false);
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
            if (entity is ParallaxPlane { Alive: true, Enabled: true, Active: true, MarkedToRemove: false } plane)
                DrawParallaxPlane(plane);
    }

    internal void DrawParallaxPlane(ParallaxPlane plane)
    {
        if (!sceneryPlanes.TryGetValue((plane.Image, true), out var data)) return;
        var fade = FadingControl;
        if (plane.FadeRemaining > 0 && fade.FadingLevel == XSharp.Math.Geometry.Vector4.Zero)
        {
            float amount = plane.Darkness / 31f;
            sceneryFade.FadingLevel = new(amount, amount, amount, 0);
            fade = sceneryFade;
        }
        DrawRepeatedScenery(data.Image, BackgroundPalette, fade, plane.Scroll.X.Floor(), plane.Scroll.Y.Floor());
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
