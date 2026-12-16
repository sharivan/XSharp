using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly Dictionary<string, (ITexture Image, Palette Colors, int Key)> sceneryPlanes = new(StringComparer.Ordinal);

    internal void PrepareSceneryOverlay(string path, JsonElement data)
    {
        if (sceneryPlanes.ContainsKey(path)) return;
        int width = data.GetProperty("width").GetInt32(), height = data.GetProperty("height").GetInt32();
        byte[] pixels = data.GetProperty("indices").GetBytesFromBase64();
        if (width <= 0 || height <= 0 || width > 4096 || height > 4096 || width * height != pixels.Length ||
            Array.Exists(pixels, value => value > 3))
            throw new InvalidDataException("Invalid three-tone overlay: " + path);
        if (!SupportsSnesColorComposition) return;
        var palette = PrecachePalette("scenery/" + path, new Color[4], 256, false);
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
            sceneryPlanes.Add(path, (image, palette, -1));
        }
        catch
        {
            DisposeResource(image);
            throw;
        }
    }

    protected bool DrawingAdditiveScenery { get; private set; }

    internal void DrawSceneryOverlay(string path, int offset, int first, int second, int third)
    {
        if (!drawBackground || !GameplayLayerVisible("background") || !sceneryPlanes.TryGetValue(path, out var plane))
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
            sceneryPlanes[path] = (plane.Image, plane.Colors, key);
        }

        DrawingAdditiveScenery = true;
        try
        {
            var scale = Matrix.Scaling(AnimationDrawScale);
            for (int y = 0; y < Camera.Height; y += plane.Image.Height)
                for (int x = -(offset % plane.Image.Width); x < Camera.Width; x += plane.Image.Width)
                    RenderSprite(plane.Image, plane.Colors, FadingControl, Camera.LeftTop + new Vector(x, y), scale);
        }
        finally { DrawingAdditiveScenery = false; }
    }
}
