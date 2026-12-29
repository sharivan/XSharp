using System.IO;
using XSharp.Engine.Entities.Logical;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private const string BeetlePlane = "Objects/X3/BeetleSky.bin";

    internal void PrepareBeetleScenery()
    {
        if (scenerySources.ContainsKey((BeetlePlane, true)) || !AssetExistsForPrecache(BeetlePlane)) return;
        using var stream = OpenAssetForPrecache(BeetlePlane);
        PrepareSceneryOverlay(BeetlePlane, ReadBeetleScenery(stream), background: true, snowfall: false);
    }

    internal static ScenerySource ReadBeetleScenery(Stream stream)
    {
        // BG2SC $59 holds two 32x32 maps side by side. The first sixteen
        // character slots are solid fills. Stage tiles start at VRAM $2200.
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, leaveOpen: true);
        byte[] characters = reader.ReadBytes(0x75E0);
        var pixels = new byte[512 * 256];
        for (int cell = 0; cell < 2048; cell++)
        {
            int word = reader.ReadUInt16();
            int tile = word & 1023;
            if ((word & 0x3C00) != 0x0400 || tile >= 16 + characters.Length / 32)
                throw new InvalidDataException("Invalid Gravity Beetle background cell.");
            int start = (cell >> 10) * 256 + (cell >> 5 & 31) * 4096 + (cell & 31) * 8;
            for (int y = 0; y < 8; y++)
            {
                int row = (tile - 16) * 32 + 2 * ((word & 0x8000) == 0 ? y : 7 - y);
                for (int x = 0; x < 8; x++)
                {
                    int bit = (word & 0x4000) == 0 ? 7 - x : x;
                    int color = tile < 16 ? tile :
                        ((characters[row] >> bit) & 1) | (((characters[row + 1] >> bit) & 1) << 1) |
                        (((characters[row + 16] >> bit) & 1) << 2) | (((characters[row + 17] >> bit) & 1) << 3);
                    if (color != 0) pixels[start + y * 512 + x] = (byte)(16 + color);
                }
            }
        }
        return new ScenerySource(512, 256, pixels);
    }

    internal bool DrawBeetleScenery(int layer, X3BeetleSky sky)
    {
        if (sky.State != X3BeetleSky.Phase.Scrolling ||
            !sceneryPlanes.TryGetValue((BeetlePlane, true), out var plane)) return false;

        // Every cell has low priority. The first visible SNES scanline is 1.
        if (layer == 0 && World.BackgroundLayout.Visible && World.BackgroundLayout.DownLayerVisible &&
            (RenderBackgroundPalette ?? BackgroundPalette) is { } palette)
            DrawRepeatedScenery(plane.Image, palette, FadingControl, sky.BackgroundCameraPosition.X.Floor(), 1);
        return true;
    }
}
