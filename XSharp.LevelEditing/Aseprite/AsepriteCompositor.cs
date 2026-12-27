using System.Drawing;
using static System.Math;

namespace XSharp.LevelEditing;

internal sealed record AsepriteRenderCel(int X, int Y, int Width, int Height, int ZIndex, byte Opacity, byte[] Rgba);
internal sealed record AsepriteRenderLayer(int Depth, bool IsGroup, bool Visible, byte Opacity, int BlendMode, AsepriteRenderCel? Cel);

/// <summary>Flattens one frame of straight RGBA cels, preserving the file's layer order and group hierarchy.</summary>
internal static class AsepriteCompositor
{
    private const int MaxGroupDepth = 64;
    private const int MaxGroupPixels = 32 * 1024 * 1024;

    private readonly record struct Item(int Order, AsepriteRenderCel Cel, int Opacity, int Mode, Rectangle Clip);

    internal static byte[] Render(int width, int height, IReadOnlyList<AsepriteRenderLayer> layers, bool compositeGroups = true)
    {
        AsepriteDocument.ValidateSize(width, height, 1);
        int cursor = 0, groupPixelsLeft = MaxGroupPixels;
        var frame = new List<Item>();
        ReadLevel(0, true, frame);
        return Draw(frame, new Rectangle(0, 0, width, height));

        void ReadLevel(int depth, bool parentVisible, List<Item> items)
        {
            int sibling = 0;
            while (cursor < layers.Count)
            {
                var layer = layers[cursor];
                if (layer.Depth >= 0 && layer.Depth < depth) return;
                if (layer.Depth != depth)
                    throw new InvalidDataException($"Invalid Aseprite group hierarchy at layer {cursor}.");
                // Isolated groups occupy one slot. In a pass-through stack every file layer counts,
                // including hidden and empty layers, before applying the active frame's z offsets.
                int order = compositeGroups ? sibling++ : cursor;
                cursor++;
                bool visible = parentVisible && layer.Visible;
                if (!layer.IsGroup || compositeGroups)
                    AsepritePixelBlend.ValidateMode(layer.BlendMode);

                if (layer.IsGroup)
                {
                    if (depth >= MaxGroupDepth || layer.Cel != null)
                        throw new InvalidDataException("Invalid Aseprite group cel or excessive nesting.");
                    if (!compositeGroups)
                    {
                        ReadLevel(depth + 1, visible, items);
                        continue;
                    }

                    var children = new List<Item>();
                    ReadLevel(depth + 1, visible && layer.Opacity > 0, children);
                    if (children.Count == 0) continue;

                    // Allocate only the union of visible child rectangles. Sparse groups with far
                    // apart cels can still expand greatly, so limit aggregate scratch space per frame.
                    var bounds = children[0].Clip;
                    for (int i = 1; i < children.Count; i++)
                        bounds = Rectangle.Union(bounds, children[i].Clip);
                    groupPixelsLeft -= bounds.Width * bounds.Height;
                    if (groupPixelsLeft < 0)
                        throw new InvalidDataException("Aseprite group buffers exceed 128 MiB in one frame.");

                    var group = new AsepriteRenderCel(bounds.X, bounds.Y, bounds.Width, bounds.Height,
                        0, 255, Draw(children, bounds));
                    items.Add(new(order, group, layer.Opacity, layer.BlendMode, bounds));
                }
                else if (layer.Cel is { } cel)
                {
                    if (cel.Width <= 0 || cel.Height <= 0 || cel.Rgba.Length % 4 != 0 ||
                        (long) cel.Width * cel.Height != cel.Rgba.Length / 4)
                        throw new InvalidDataException("Aseprite cel size does not match its RGBA data.");
                    int opacity = AsepritePixelBlend.Product(layer.Opacity, cel.Opacity);
                    if (!visible || opacity == 0) continue;

                    int left = Max(0, cel.X), top = Max(0, cel.Y);
                    int right = (int) Min(width, (long) cel.X + cel.Width);
                    int bottom = (int) Min(height, (long) cel.Y + cel.Height);
                    if (right > left && bottom > top)
                        items.Add(new(order, cel, opacity, layer.BlendMode, Rectangle.FromLTRB(left, top, right, bottom)));
                }
            }
        }
    }

    private static byte[] Draw(List<Item> items, Rectangle bounds)
    {
        // Aseprite .ase specification, notes 5 and 6. A positive offset wins a tie with a stationary cel.
        items.Sort(static (a, b) =>
        {
            int order = ((long) a.Order + a.Cel.ZIndex).CompareTo((long) b.Order + b.Cel.ZIndex);
            return order != 0 ? order : a.Cel.ZIndex.CompareTo(b.Cel.ZIndex);
        });

        var pixels = new byte[bounds.Width * bounds.Height * 4];
        foreach (var item in items)
        {
            var cel = item.Cel;
            var clip = item.Clip;
            int bytes = clip.Width * 4;
            for (int y = clip.Top; y < clip.Bottom; y++)
            {
                int src = ((y - cel.Y) * cel.Width + clip.Left - cel.X) * 4;
                int dst = ((y - bounds.Top) * bounds.Width + clip.Left - bounds.Left) * 4;
                AsepritePixelBlend.DrawRow(pixels.AsSpan(dst, bytes), cel.Rgba.AsSpan(src, bytes), item.Opacity, item.Mode);
            }
        }
        return pixels;
    }
}
