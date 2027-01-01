using System;
using System.IO;
using XSharp.Engine.Content;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private const string StagPlane = "Objects/X2/StagScenery.bin";
    private const string OstrichPlane = "Objects/X2/OstrichSand.bin";

    public void UpdateX2MagneticTiles(int page) => customLevel?.UpdateMagneticTiles(this, page);

    /// <summary>Apply one of the independent $05:85A1 and $05:85B9 image requests.</summary>
    public void UpdateX2VolcanoTiles(int page, bool rising) => customLevel?.UpdateVolcanoTiles(this, page, rising);

    // $00:9DFD changes BGMODE to 1. The direct staging service reads both
    // map descriptors from the same address, so a single 256x256 page wraps
    // horizontally and vertically. The 2bpp pixels index the live map palette.
    internal void PrepareStagScenery() => PrepareX2SceneryPage(StagPlane, 56, background: true);

    internal void PrepareOstrichSand()
    {
        PrecacheNativeSoundContext(OriginalGame.X2, "Song-17");
        PrepareX2SceneryPage(OstrichPlane, 65, background: false);
    }

    private void PrepareX2SceneryPage(string path, int tileCount, bool background)
    {
        if (scenerySources.ContainsKey((path, background)) || !AssetExistsForPrecache(path)) return;
        using var input = OpenAssetForPrecache(path);
        using var reader = new BinaryReader(input);
        byte[] tiles = reader.ReadBytes(tileCount * 16);
        byte[] page = new byte[256 * 256];
        for (int i = 0; i < 1024; i++)
        {
            int word = reader.ReadUInt16();
            int tile = word & 1023;
            if (tile >= tileCount || (background ? (word & 0x2000) != 0 : (word & 0x3C00) != 0x2400))
                throw new InvalidDataException("Invalid X2 scenery cell.");
            int bank = background ? word >> 8 & 28 : 0;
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
        if (input.ReadByte() != -1) throw new InvalidDataException("Unexpected X2 scenery size.");
        PrepareSceneryOverlay(path, new ScenerySource(256, 256, page), background, snowfall: false);
    }

    // $2131 = $44 enables half addition for BG3 only. A transparent
    // sand pixel leaves the main screen untouched, including its backdrop.
    internal void DrawOstrichSand(Vector scroll)
    {
        if (BackgroundPalette == null || !sceneryPlanes.ContainsKey((OstrichPlane, false))) return;
        Color Tone(int index)
        {
            var color = BackgroundPalette.GetColor(index);
            color.A = 128;
            return color;
        }
        DrawOverlay(OstrichPlane, scroll.X.Floor() & 255, scroll.Y.Floor() & 255,
            new(default, Tone(5), Tone(6), Tone(7)), additive: false);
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
