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
    private static readonly string[] RisePages = [RisePlane + "#0", RisePlane + "#1", RisePlane];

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
        var colors = Enumerable.Range(0, 128).ToArray();
        void Prepare(string key, byte[] patterns)
        {
            var frame = NativeObjectArt.ReadBackgroundPage(map, colors, patterns, 0x11E, 0, 0);
            var page = new ScenerySource(frame.Width, frame.Height, Array.ConvertAll(frame.Pixels, i => (byte)i))
                { StagePalette = true };
            PrepareSceneryOverlay(key, page, background: true, snowfall: false);
        }

        // BG2 shares patterns $11E..$12A with the seven floor maps. The
        // initial stage bank already contains the third of the three pages.
        Prepare(RisePlane, data[..graphics]);
        const string floor = "Objects/X3/DopplerFloor.bin";
        if (!AssetExistsForPrecache(floor)) return;
        using var transfer = OpenAssetForPrecache(floor);
        if (transfer == null) return;
        using var source = new BinaryReader(transfer);
        const int header = 7 * (2 + 4 * 2);
        byte[] bank = source.ReadBytes(header + 3 * graphics + 1);
        if (bank.Length != header + 3 * graphics || Convert.ToHexString(SHA256.HashData(bank)) !=
            "71A1F18306C3795EFCFC735DD6D9FACED232C3A720A9CE274D97F549758C65CF")
        {
            LogWarning($"Invalid {floor}. Keeping the initial rise patterns.", "X3");
            return;
        }
        for (int i = 0; i < 2; i++)
            Prepare(RisePages[i], bank.AsSpan(header + i * graphics, graphics).ToArray());
    }

    public bool X3RiseAvailable => sceneryPlanes.ContainsKey((RisePlane, true));

    public bool DrawX3Rise(int layer, Vector scroll)
    {
        // Read the last transfer committed by $02/05, including a deferred
        // upload. A second draw or a paused frame must not advance it.
        int page = customLevel?.DopplerFloorPage ?? -1;
        if (((uint)page >= RisePages.Length || !sceneryPlanes.TryGetValue((RisePages[page], true), out var plane)) &&
            !sceneryPlanes.TryGetValue((RisePlane, true), out plane)) return false;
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
