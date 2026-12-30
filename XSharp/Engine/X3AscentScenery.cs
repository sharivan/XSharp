using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private const string RisePlane = "Objects/X3/DopplerRise.bin";

    public void PrepareX3Rise()
    {
        if (scenerySources.ContainsKey((RisePlane, true)) || !AssetExistsForPrecache(RisePlane)) return;
        using var stream = OpenAssetForPrecache(RisePlane);
        if (stream == null) return;
        using var reader = new BinaryReader(stream);
        const int graphics = 13 * 32;
        byte[] data = reader.ReadBytes(graphics + 4096 + 1);
        if (data.Length != graphics + 4096 || Convert.ToHexString(SHA256.HashData(data)) !=
            "0376D382D32522CD5DCEA28E32D09986DE0FF9741C1E35C7BF5C3CF451FD1A26")
        {
            LogWarning($"Invalid {RisePlane}. Skipping the rising surface.", "X3");
            return;
        }

        // $39:C0EF selects two vertical BG2 screens. The upper screen is
        // clear. The lower one uses only high-priority cells on CGRAM row 7.
        var map = new ushort[1024];
        for (int i = 0; i < map.Length; i++)
        {
            ushort cell = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(graphics + 2048 + 2 * i));
            if ((cell & 1023) != 0) map[i] = cell;
        }
        var frame = NativeObjectArt.ReadBackgroundPage(map, Enumerable.Range(0, 128).ToArray(),
            data[..graphics], 0x11E, 0, 0);
        var page = new ScenerySource(frame.Width, frame.Height, Array.ConvertAll(frame.Pixels, i => (byte)i))
            { StagePalette = true };
        PrepareSceneryOverlay(RisePlane, page, background: true, snowfall: false);
    }

    public bool X3RiseAvailable => sceneryPlanes.ContainsKey((RisePlane, true));

    public bool DrawX3Rise(int layer, Vector scroll)
    {
        if (!sceneryPlanes.TryGetValue((RisePlane, true), out var plane)) return false;
        if (layer != 1 || !drawBackground || !GameplayLayerVisible("background") ||
            !World.BackgroundLayout.Visible || !World.BackgroundLayout.UpLayerVisible ||
            (RenderBackgroundPalette ?? BackgroundPalette) is not { } palette) return true;

        // Rows 53..63, with the first visible scanline at BG2 Y + 1.
        // The event increases the offset from 0 to 247, then holds it.
        int y = 53 * 8 - 1 - scroll.Y.Floor();
        if (y >= Camera.Height || y + plane.Image.Height <= 0) return true;
        var scale = Matrix.Scaling(AnimationDrawScale);
        var start = WorldCameraLeftTop.RoundToFloor();
        for (int x = -(scroll.X.Floor() & 255); x < Camera.Width; x += 256)
            RenderSprite(plane.Image, palette, FadingControl, start + (x, y), scale);
        return true;
    }
}
