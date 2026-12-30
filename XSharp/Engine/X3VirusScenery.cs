using System;
using System.Buffers.Binary;
using System.IO;
using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private const string VirusPlane = "Objects/X3/DopplerVirus.bin";

    // $00:A4BD builds the high-priority BG3 map. $05:A216 submits
    // two lists to the same 12 x 12 character area at word address zero.
    public void PrepareX3Virus()
    {
        if (scenerySources.ContainsKey((VirusPlane, false)) || !AssetExistsForPrecache(VirusPlane)) return;
        using var stream = OpenAssetForPrecache(VirusPlane);
        if (stream == null) return;
        using var reader = new BinaryReader(stream);
        byte[] program = reader.ReadBytes(1366);
        if (program.Length != 1365 || Convert.ToHexString(SHA256.HashData(program)) !=
            "E9351FBBA2AE6B8BD6EE6C27F681FD68B996FC53A1BE259E5FC55AED60473247")
        {
            LogWarning($"Invalid {VirusPlane}. Skipping the virus overlay.", "X3");
            return;
        }

        const int size = Cx4Wireframe.Width;
        PrepareSceneryOverlay(VirusPlane, new ScenerySource(size, size, new byte[size * size])
            { Wireframe = program }, false, false);
    }

    public bool X3VirusAvailable => sceneryPlanes.ContainsKey((VirusPlane, false));

    public void DrawX3Virus(Vector center, byte angle, byte scale)
    {
        var key = (VirusPlane, false);
        if (!drawBackground || !GameplayLayerVisible("background") ||
            !sceneryPlanes.TryGetValue(key, out var plane)) return;

        var page = scenerySources[key];
        ReadOnlySpan<byte> program = page.Wireframe;
        Span<byte> tiles = stackalloc byte[Cx4Wireframe.BufferSize];
        for (int i = 2; i <= 6; i += 4)
        {
            int address = BinaryPrimitives.ReadUInt16LittleEndian(program[i..]);
            Cx4Wireframe.Draw(program[(10 + address - 0xE02C)..], address, program[i + 2],
                angle, scale, tiles, append: i != 2);
        }

        // $05:A28B writes the same CGRAM word to all three visible colors.
        if (plane.Key == default)
        {
            int c = BinaryPrimitives.ReadUInt16LittleEndian(program);
            var tint = new Color((c & 31) << 3, (c >> 5 & 31) << 3, (c >> 10 & 31) << 3, 255);
            plane.Colors.SetColors(0, [Color.Transparent, tint, tint, tint]);
            sceneryPlanes[key] = (plane.Image, plane.Colors, new(Color.Transparent, tint, tint, tint));
        }

        for (int y = 0, dest = 0; y < page.Height; y++)
        {
            int row = (y >> 3) * 192 + 2 * (y & 7);
            for (int x = 0; x < page.Width; x++)
            {
                int at = row + (x >> 3) * 16;
                int bit = 7 - (x & 7);
                page.Indices[dest++] = (byte)(((tiles[at] >> bit) & 1) | (((tiles[at + 1] >> bit) & 1) << 1));
            }
        }
        UploadScenery(plane.Image, page);
        // $02:DB0D uses 48 minus the screen coordinate on both axes.
        // The first visible scanline samples BG3 row one.
        RenderSprite(plane.Image, plane.Colors, FadingControl, center - (48, 49), Matrix.Scaling(AnimationDrawScale));
    }
}
