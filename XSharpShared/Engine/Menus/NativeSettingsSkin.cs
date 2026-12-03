using System;
using System.Collections.Generic;
using XSharp.Graphics.Snes;

namespace XSharp.Engine.Menus;

/// <summary>Native pause-frame tiles and label glyphs for authored settings.
/// All decoding happens during precache; there is no ROM or device dependency.</summary>
public sealed class NativeSettingsSkin
{
    public string Game { get; }
    public uint Background { get; }
    public uint Accent { get; }
    public uint[][] FrameTiles { get; } = new uint[9][];
    public uint[][] Glyphs { get; } = new uint[192][];
    private static readonly Dictionary<char, string> Supplemental = new()
    {
        ['Q']="01110/11011/11011/11011/11111/01110/00011", ['X']="11011/11011/01110/00100/01110/11011/11011",
        ['Z']="11111/00011/00110/01100/11000/11000/11111",
        ['0']="01110/11011/11011/11011/11011/11011/01110", ['1']="00110/01110/00110/00110/00110/00110/11111",
        ['2']="01110/11011/00011/00110/01100/11000/11111", ['3']="11110/00011/00011/01110/00011/00011/11110",
        ['4']="00011/00111/01111/11011/11111/00011/00011", ['5']="11111/11000/11000/11110/00011/11011/01110",
        ['6']="01110/11000/11000/11110/11011/11011/01110", ['7']="11111/00011/00110/00110/01100/01100/01100",
        ['8']="01110/11011/11011/01110/11011/11011/01110", ['9']="01110/11011/11011/01111/00011/00011/01110",
        [':']="00000/00110/00110/00000/00110/00110/00000", ['/']="00011/00011/00110/00110/01100/11000/11000",
        ['-']="00000/00000/00000/11111/11111/00000/00000", ['.']="00000/00000/00000/00000/00000/00110/00110",
        ['%']="11001/11011/00010/00100/01000/11011/10011", [',']="00000/00000/00000/00000/00110/00110/00100"
    };
    public NativeSettingsSkin(SnesMenuPackage package)
    {
        ArgumentNullException.ThrowIfNull(package);
        Game = package.Manifest.Game;
        INativePauseMenuComposition raster = Game switch
        {
            "X1" => new X1PauseMenuRaster(package), "X2" => new X2PauseMenuRaster(package), _ => new X3PauseMenuRaster(package)
        };
        NativePauseMenuView view = Game switch { "X1" => new X1PauseMenuView(), "X2" => new X2PauseMenuView(), _ => new X3PauseMenuView() };
        uint[] pixels = new uint[256 * 224];
        raster.Begin(view); raster.Draw(new(NativeMenuPart.Background), view); raster.Complete(pixels, view);
        int left = Game == "X1" ? 16 : 8, top = 8, width = Game == "X1" ? 224 : 120, height = Game == "X1" ? 120 : 208;
        // Same clear interior used by the existing responsive pause compositor;
        // weapon-owned cells may have been cleared to transparent tile zero.
        Background = pixels[20 * 256 + 136];
        for (int row = 0; row < 3; row++)
        for (int col = 0; col < 3; col++)
        {
            int x = left + (col == 0 ? 0 : col == 1 ? 16 : width - 8);
            int y = top + (row == 0 ? 0 : row == 1 ? 32 : height - 8);
            var tile = FrameTiles[row * 3 + col] = new uint[64];
            for (int py = 0; py < 8; py++) Array.Copy(pixels, (y + py) * 256 + x, tile, py * 8, 8);
        }
        var colors = package.PreviewPalette(0).Span;
        uint accent = colors[(Game == "X1" ? 7 : Game == "X2" ? 2 : 4) * 16 + 1];
        int luminance = -1;
        for (int i = 1; i < 16; i++)
        {
            uint c = colors[(Game == "X1" ? 7 : Game == "X2" ? 2 : 4) * 16 + i];
            int l = (int)((c >> 16 & 255) + (c >> 8 & 255) + (c & 255));
            if (l > luminance) { accent = c; luminance = l; }
        }
        Accent = accent;
        for (int selected = 0; selected < 2; selected++)
        for (int character = 32; character < 128; character++)
        {
            var glyph = Glyphs[selected * 96 + character - 32] = new uint[64];
            char ch = char.ToUpperInvariant((char)character);
            if (ch == ' ') continue;
            int tile = Tile(ch);
            int palette = Game == "X1" ? 7 : Game == "X2" ? 2 : selected == 1 ? 4 : 7;
            if (tile >= 0)
                for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                {
                    int color = 0, at = 0x2000 + tile * 32;
                    for (int bit = 0; bit < 4; bit++)
                        color |= ((package.Vram.Span[at + (bit >> 1) * 16 + y * 2 + (bit & 1)] >> (7 - x)) & 1) << bit;
                    if (color != 0)
                    {
                        uint value = colors[palette * 16 + color];
                        var scene = package.Manifest.Scene;
                        glyph[y * 8 + x] = selected == 0 && Game != "X3" ?
                            SnesTileRenderer.SubtractFixedColor(value, scene.FixedRed, scene.FixedGreen, scene.FixedBlue) : value;
                    }
                }
            else if (Supplemental.TryGetValue(ch, out var pattern))
            {
                // The native menu alphabet omits Q/Z and some punctuation.
                // Authored additions use its pixel height and native highlight ink.
                var rows = pattern.Split('/');
                for (int y = 0; y < 7; y++)
                {
                    // Borrow the native A's row inks, including the vertical
                    // color ramp, instead of introducing a white host-font glyph.
                    uint ink = 0; int brightest = -1;
                    for (int sampleX = 0; sampleX < 8; sampleX++)
                    {
                        int color = 0, at = 0x2000 + Tile('A') * 32;
                        for (int bit = 0; bit < 4; bit++)
                            color |= ((package.Vram.Span[at + (bit >> 1) * 16 + y * 2 + (bit & 1)] >> (7 - sampleX)) & 1) << bit;
                        if (color is 0 or 15) continue; // X3 reserves15 for the green label background.
                        uint candidate = colors[palette * 16 + color];
                        int light = (int)((candidate >> 16 & 255) + (candidate >> 8 & 255) + (candidate & 255));
                        if (light > brightest) { ink = candidate; brightest = light; }
                    }
                    var scene = package.Manifest.Scene;
                    if (selected == 0 && Game != "X3") ink = SnesTileRenderer.SubtractFixedColor(ink, scene.FixedRed, scene.FixedGreen, scene.FixedBlue);
                    for (int x = 0; x < 5; x++) if (rows[y][x] == '1') glyph[y * 8 + x + 1] = ink;
                }
            }
        }
    }
    public int Tile(char character)
    {
        char ch = char.ToUpperInvariant(character);
        if (Game == "X1")
        {
            int at = "ABCDEFGHIJKL".IndexOf(ch);
            if (at >= 0) return 0xC4 + at;
            at = "MNOPRSTUVWY".IndexOf(ch);
            return at < 0 ? -1 : 0xD4 + at;
        }
        int index = "ABCDEFGHIJKLMN".IndexOf(ch);
        if (index >= 0) return 0x72 + index;
        index = "OPRSTUVWXY".IndexOf(ch);
        return index < 0 ? -1 : 0x82 + index;
    }
}
