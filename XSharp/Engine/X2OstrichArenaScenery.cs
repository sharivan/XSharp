using System;
using System.Security.Cryptography;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private static readonly string[] OstrichBandNames = CreateOstrichBandNames();

    private static string[] CreateOstrichBandNames()
    {
        var names = new string[X2OstrichBands.Count];
        for (int i = 0; i < names.Length; i++) names[i] = $"X2/OstrichArena/{i}";
        return names;
    }

    internal bool HasOstrichBands => scenerySources.ContainsKey((OstrichBandNames[0], true));

    internal static byte[] ReadOstrichArena(BackgroundLayout layout)
    {
        if (layout == null || layout.SceneColCount < 2 || layout.SceneRowCount < 2) return null;
        // The two adjacent resident maps match the first two scenes of
        // the second row, including tile flips and palette selection.
        var page = new byte[512 * 256];
        for (int row = 0; row < 32; row++)
            for (int col = 0; col < 64; col++)
            {
                var cell = layout.GetMapAtCell(16 + row / 2, col / 2)?[row & 1, col & 1];
                if (cell is not { UpLayer: false, Palette: >= 0 and <= 7, Tile.Data: { Length: 64 } data }) return null;
                int start = row * 8 * 512 + col * 8;
                for (int y = 0; y < 8; y++)
                    for (int x = 0; x < 8; x++)
                    {
                        int color = data[(cell.Flipped ? 7 - y : y) * 8 + (cell.Mirrored ? 7 - x : x)];
                        if (color is 0 or > 15) return null;
                        page[start + 512 * y + x] = (byte)((cell.Palette << 4) | color);
                    }
            }
        // Keep ordinary layout rendering for edited or incomplete maps.
        return Convert.ToHexString(SHA256.HashData(page)) ==
            "CD6DBF303783AC06A72CBD3850D31F802EB2FF3D7454AC2A0C9BA900FCB7FAB4" ? page : null;
    }

    internal void PrepareOstrichBands()
    {
        if (HasOstrichBands || ReadOstrichArena(World?.BackgroundLayout) is not { } page) return;
        for (int i = 0; i < X2OstrichBands.Count; i++)
        {
            int top = X2OstrichBands.Top(i);
            int height = X2OstrichBands.Top(i + 1) - top;
            // VOFS is one wrapped page. Visible scanlines start at one.
            byte[] pixels = page.AsSpan((top + 1) * 512, height * 512).ToArray();
            PrepareSceneryOverlay(OstrichBandNames[i], new ScenerySource(512, height, pixels), true, false);
        }
    }

    internal bool DrawOstrichBands(int layer, X2OstrichBands bands)
    {
        if (!sceneryPlanes.ContainsKey((OstrichBandNames[0], true))) return false;
        if (layer != 0 || !World.BackgroundLayout.Visible || !World.BackgroundLayout.DownLayerVisible ||
            (RenderBackgroundPalette ?? BackgroundPalette) is not { } palette) return true;

        // $03:F3BB reads $1E5D including the road impact pulse. Scale
        // the shaken camera once per band, without shaking the result again.
        var origin = bands.Road ? RenderCameraLeftTop : Camera.LeftTop;
        int shake = (origin.X - Camera.Left).Floor();
        var scale = Matrix.Scaling(AnimationDrawScale);
        for (int i = 0; i < X2OstrichBands.Count; i++)
        {
            var image = sceneryPlanes[(OstrichBandNames[i], true)].Image;
            int y = X2OstrichBands.Top(i);
            for (int x = -(bands.ShakenLeft(i, shake) & 511); x < Camera.Width; x += 512)
                RenderSprite(image, palette, FadingControl, origin + new Vector(x, y), scale);
        }
        return true;
    }
}
