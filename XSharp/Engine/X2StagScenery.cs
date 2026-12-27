using System;
using System.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private const string StagPlane = "Objects/X2/StagScenery.bin";

    /// <summary>Apply one of the independent $05:85A1 and $05:85B9 image requests.</summary>
    public void UpdateX2VolcanoTiles(int page, bool rising) => customLevel?.UpdateVolcanoTiles(this, page, rising);

    // $00:9DFD changes BGMODE to 1. The direct staging service reads both
    // map descriptors from the same address, so a single 256x256 page wraps
    // horizontally and vertically. The 2bpp pixels index the live map palette.
    internal void PrepareStagScenery()
    {
        if (scenerySources.ContainsKey((StagPlane, true)) || !AssetExistsForPrecache(StagPlane)) return;
        using var input = OpenAssetForPrecache(StagPlane);
        using var reader = new BinaryReader(input);
        const int tileCount = 56;
        byte[] tiles = reader.ReadBytes(tileCount * 16);
        byte[] page = new byte[256 * 256];
        for (int i = 0; i < 1024; i++)
        {
            int word = reader.ReadUInt16();
            int tile = word & 1023;
            if (tile >= tileCount || (word & 0x2000) != 0)
                throw new InvalidDataException("Invalid Flame Stag background cell.");
            int bank = word >> 8 & 28;
            int cell = (i >> 5) * 2048 + (i & 31) * 8;
            for (int y = 0; y < 8; y++)
            {
                int line = tile * 16 + 2 * ((word & 0x8000) == 0 ? y : 7 - y);
                for (int x = 0; x < 8; x++)
                {
                    int bit = (word & 0x4000) == 0 ? 7 - x : x;
                    int color = (tiles[line] >> bit & 1) | ((tiles[line + 1] >> bit & 1) << 1);
                    if (color != 0) page[cell + 256 * y + x] = (byte)(bank | color);
                }
            }
        }
        if (input.ReadByte() != -1) throw new InvalidDataException("Unexpected Flame Stag background size.");
        PrepareSceneryOverlay(StagPlane, new ScenerySource(256, 256, page), background: true, snowfall: false);
    }

    private void DrawStagScenery()
    {
        if (customLevel?.HasStagScenery != true || !sceneryPlanes.TryGetValue((StagPlane, true), out var plane)) return;
        Vector scroll = Vector.NULL_VECTOR;
        foreach (var actor in aliveEntities)
        {
            if (actor is not X2Bg3ScrollSlot { Alive: true, Initialized: true, MarkedToRemove: false } marker ||
                IsInterfaceEntity(actor)) continue;
            scroll = marker.Scroll;
            break;
        }
        DrawRepeatedScenery(plane.Image, BackgroundPalette, FadingControl, scroll.X.Floor(), scroll.Y.Floor());
    }
}
