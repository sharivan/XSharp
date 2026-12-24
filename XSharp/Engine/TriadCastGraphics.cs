using System;
using System.Collections.Generic;
using System.IO;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal const string TriadCastResource = "Players/X3/TriadCast.bin";
    private readonly Dictionary<byte, SpriteSheet.Frame[]> triadCastFrames = new();

    internal void BuildTriadCastGraphics(SpriteSheet armor, Stream stream)
    {
        Span<byte> tiles = stackalloc byte[3 * 512];
        Span<byte> record = stackalloc byte[6];
        Span<byte> entries = stackalloc byte[32 * 4];
        ReadOnlySpan<byte> images = [29, 30, 31, 32, 33, 34, 39, 41, 35, 36, 37, 38, 40, 44, 45, 46, 47];
        foreach (byte image in images)
        {
            // Existing packages contain only the eight Triad Thunder poses.
            if (image == 35 && stream.CanSeek && stream.Position == stream.Length) break;
            // $05:D334 transfers can end before a complete 16-tile row.
            // Keep their VRAM word addresses and the gaps between rows.
            tiles.Clear();
            do
            {
                stream.ReadExactly(record);
                int row = (record[5] & 127) - 0x60;
                if (record[4] != 0 || row is < 0 or > 2 || record[0] is 0 or > 32)
                    throw new InvalidDataException("Invalid Triad Thunder transfer.");
                stream.ReadExactly(tiles.Slice(row * 512, record[0] * 16));
            } while ((record[5] & 128) == 0);

            // $33 base, $34 helmet, $35 arms, $37 legs, $36 body.
            // The raised X3 cannon extends above -32 on the two standing
            // throw frames. Move the texture anchor with the crop.
            int originY = image is 37 or 38 ? 40 : 32;
            var layers = new SpriteSheet.Frame[5];
            for (int i = 0; i < layers.Length; i++)
            {
                var indices = ReadPlayerLayer(stream, tiles, entries, true, 32, originY);
                layers[i] = AddIndexedPlayerFrame(armor, indices, 32, originY);
            }
            triadCastFrames[image] = layers;
        }
    }

    internal bool RenderTriadCastPlayer(Animation animation, IRenderTarget target, byte image)
    {
        if (!triadCastFrames.TryGetValue(image, out var layers))
            return false;
        var equipment = PlayerArmorEquipment;
        animation.Render(target, layers[equipment.Helmet?.Game == OriginalGame.X3 ? 1 : 0]);
        if (equipment.Arms?.Game == OriginalGame.X3) animation.Render(target, layers[2]);
        if (equipment.Legs?.Game == OriginalGame.X3) animation.Render(target, layers[3]);
        if (equipment.Body?.Game == OriginalGame.X3) animation.Render(target, layers[4]);
        return true;
    }
}
