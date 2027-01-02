using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private WaterSurfacePattern waterPattern;

    private void PrepareWaterPattern()
    {
        waterPattern = null;
        bool hasFlood = Boss is IBackgroundFloodSource ||
            preparedEntityAssets.Any(typeof(IBackgroundFloodSource).IsAssignableFrom);
        if (!hasFlood && (CurrentGame is not (OriginalGame.X2 or OriginalGame.X3) ||
            customLevel?.NativeWaterControllersEnabled == false ||
            customLevel?.HasWaterDisplay == false && Boss is not IDynamicWaterSource &&
                !preparedEntityAssets.Any(typeof(IDynamicWaterSource).IsAssignableFrom)))
            return;

        // Both games use the same surface cells. The existing flood strip
        // already contains these cells in the sandbox. No cross-game assembly
        // dependency for a standalone game or a level with its own strip.
        const string common = "Objects/WaterSurface.bin";
        const string flood = "Objects/X3/PressFlood.bin";
        string path = hasFlood ? flood : AssetExistsForPrecache(common) ? common : AssetExistsForPrecache(flood) ? flood : null;
        if (path == null) return;
        using var stream = OpenAssetForPrecache(path);
        waterPattern = WaterSurfacePattern.Read(stream, hasFlood);
    }

    /// <summary>Four 2bpp cells with a 32-pixel horizontal period. Only
    /// geometry is cached. Live stage palettes can change every frame.</summary>
    internal sealed class WaterSurfacePattern
    {
        private readonly record struct Run(int X, int End, int Y);
        private readonly List<Run>[] runs = [[], [], []];
        private readonly List<Rectangle>[] rectangles = [new(320), new(320), new(320)];
        private readonly record struct View(Rectangle Clip, int Surface, int Left, int Top,
            double ViewWidth, double ViewHeight, int Width, int Height);
        private View lastView;

        internal XSharp.Graphics.Color[] FloodPalette { get; private set; }

        private WaterSurfacePattern() { }

        internal static WaterSurfacePattern Read(Stream stream, bool hasFlood = false)
        {
            // Only the encounter flood has a fixed palette. Stage water uses live colors.
            byte[] vram = new byte[65536];
            stream.ReadExactly(vram.AsSpan(0, 32 + 6 * 16 + 4 * 2));
            Span<uint> palette = stackalloc uint[256];
            Span<uint> indices = stackalloc uint[32 * 8];
            for (int i = 0; i < palette.Length; i++)
                palette[i] = (uint)i;
            indices.Clear();
            SnesTileRenderer.Background(indices, 32, 8, vram, palette, new SnesTileLayer(128, 32, 2));

            var pattern = new WaterSurfacePattern();
            if (hasFlood)
            {
                using var reader = new BinaryReader(new MemoryStream(vram, 0, 32));
                pattern.FloodPalette = Array.ConvertAll(NativeObjectArt.ReadColors(reader), XSharp.Graphics.Color.FromBgra);
            }
            for (int y = 0; y < 8; y++)
            {
                var line = indices.Slice(y * 32, 32);
                for (int x = 0; x < line.Length;)
                {
                    int end = x + 1;
                    while (end < line.Length && line[end] == line[x]) end++;
                    if (line[x] is < 9 or > 11)
                        throw new InvalidDataException("Invalid water surface palette index.");
                    pattern.runs[line[x] - 9].Add(new Run(x, end, y));
                    x = end;
                }
            }
            return pattern;
        }

        internal ReadOnlySpan<Rectangle> Regions(int slot) => CollectionsMarshal.AsSpan(rectangles[slot]);

        internal void Project(Rectangle clip, int surface, int left, int top, double viewWidth, double viewHeight,
            int width, int height)
        {
            var view = new View(clip, surface, left, top, viewWidth, viewHeight, width, height);
            if (lastView == view) return;
            lastView = view;
            foreach (var group in rectangles) group.Clear();
            if (clip.IsEmpty) return;

            Span<int> y = stackalloc int[9];
            for (int i = 0; i <= 8; i++)
                y[i] = System.Math.Clamp(WaterEdge(surface + i, top, viewHeight, height), clip.Top, clip.Bottom);

            // X2 $02:E3FD and X3 $39:B8A9 set BG3HOFS to the same world
            // origin as the foreground, including a partially visible tile.
            Span<int> x = stackalloc int[33];
            for (int start = left & ~31; start < left + viewWidth; start += 32)
            {
                for (int i = 0; i <= 32; i++)
                    x[i] = System.Math.Clamp(WaterEdge(start + i, left, viewWidth, width), clip.Left, clip.Right);
                for (int slot = 0; slot < runs.Length; slot++)
                    foreach (var run in runs[slot])
                    {
                        int x0 = x[run.X], x1 = x[run.End], y0 = y[run.Y], y1 = y[run.Y + 1];
                        if (x1 > x0 && y1 > y0)
                            rectangles[slot].Add(Rectangle.FromLTRB(x0, y0, x1, y1));
                    }
            }
        }
    }
}
