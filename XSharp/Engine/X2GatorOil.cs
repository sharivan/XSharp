using System;
using System.IO;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private const string GatorOilPlane = "Objects/X2/GatorOil.bin";
    private byte[] gatorOilPattern;

    internal void PrepareGatorOil()
    {
        if (scenerySources.ContainsKey((GatorOilPlane, false)) || !AssetExistsForPrecache(GatorOilPlane)) return;
        using var input = OpenAssetForPrecache(GatorOilPlane);
        var pattern = new byte[32];
        input.ReadExactly(pattern);
        if (input.ReadByte() != -1) throw new InvalidDataException("Unexpected oil profile length.");
        gatorOilPattern = pattern;
        PrepareSceneryOverlay(GatorOilPlane, new ScenerySource(224, 48, new byte[224 * 48]), false, false);
    }

    // X2 list $32 loads page $81 into VRAM $0C00. Rows 22..26 contain
    // the 160 characters transferred by $00:D2C6. Row 27 retains the
    // solid index 2 pattern from list $30. Only columns 2..29
    // have high priority. BG3 scroll Y=$FFFF cancels the PPU line offset.
    public bool DrawGatorOil(Vector room, ReadOnlySpan<byte> samples) =>
        DrawGatorOil(room, samples, ForegroundPalette);

    public bool DrawGatorOil(Vector room, ReadOnlySpan<byte> samples, Palette foreground)
    {
        var key = (GatorOilPlane, false);
        if (foreground == null || gatorOilPattern == null ||
            !sceneryPlanes.TryGetValue(key, out var plane)) return false;
        if (!drawBackground || !GameplayLayerVisible("background")) return true;

        var page = scenerySources[key];
        // Cx4 $0C fills both bitplanes with index 2 and clears each
        // two-pixel lane down to sample + 16. Two adjacent profile tiles
        // supply the textured edge, independently of the contact threshold.
        for (int x = 0; x < page.Width; x++)
        {
            int edge = (samples[x >> 1] + 16) & 255;
            int bit = 7 - (x & 7);
            int tile = (x & 8) << 1;
            for (int y = 0, dest = x; y < page.Height; y++, dest += page.Width)
            {
                int row = y - edge;
                int index = row < 0 && y < 40 ? 0 : 2;
                if (y < 40 && edge != 0 && (uint)row < 8)
                {
                    int src = tile + row * 2;
                    index = (gatorOilPattern[src] >> bit & 1) | ((gatorOilPattern[src + 1] >> bit & 1) << 1);
                }
                page.Indices[dest] = (byte)index;
            }
        }
        UploadScenery(plane.Image, page);
        RenderSprite(plane.Image, foreground, FadingControl, room + (16, 176), Matrix.Scaling(AnimationDrawScale));
        return true;
    }
}
