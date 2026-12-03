using XSharp.Engine.Menus;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeSettingsSkinTests
{
    [Theory]
    [InlineData("X1", 0xC4, 7)] [InlineData("X2", 0x72, 2)] [InlineData("X3", 0x72, 7)]
    public void NativeSettingsUseTheSelectedGamesOriginalLabelTilesAndPalette(string game, int tile, int palette)
    {
        using var stream = typeof(NativeSettingsSkinTests).Assembly.GetManifestResourceStream($"Menus/{game}/equipment.xmenu")!;
        var package = SnesMenuPackage.Load(stream); var skin = new NativeSettingsSkin(package);
        Assert.Equal(game, skin.Game); Assert.Equal(tile, skin.Tile('A'));
        Assert.Equal(9, skin.FrameTiles.Length); Assert.All(skin.FrameTiles, t => Assert.Equal(64, t.Length));
        Assert.Contains(skin.FrameTiles.SelectMany(t => t), color => color != skin.Background);
        uint[] glyph = skin.Glyphs['A' - 32];
        for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++)
        {
            int index = 0;
            for (int plane = 0; plane < 4; plane++)
                index |= ((package.Vram.Span[0x2000 + tile * 32 + plane / 2 * 16 + y * 2 + plane % 2] >> (7 - x)) & 1) << plane;
            uint expected = index == 0 ? 0u : package.PreviewPalette(0).Span[palette * 16 + index];
            if (index != 0 && game != "X3")
            {
                var scene = package.Manifest.Scene;
                expected = SnesTileRenderer.SubtractFixedColor(expected, scene.FixedRed, scene.FixedGreen, scene.FixedBlue);
            }
            Assert.Equal(expected, glyph[y * 8 + x]);
        }
        foreach (char c in "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789:/-%")
            Assert.Contains(skin.Glyphs[c - 32], color => color != 0);
        Assert.All(skin.Glyphs[0], color => Assert.Equal(0u, color));
        if (game == "X3")
            Assert.True(skin.Glyphs['0' - 32].Count(color => color != 0 && color != skin.Background) > 10,
                "Supplemental digits must use font ink rather than palette15's panel background.");
    }
    [Fact]
    public void NativeGamesDoNotShareOneGenericPanelOrFontPalette()
    {
        NativeSettingsSkin Load(string game)
        {
            using var stream = typeof(NativeSettingsSkinTests).Assembly.GetManifestResourceStream($"Menus/{game}/equipment.xmenu")!;
            return new(SnesMenuPackage.Load(stream));
        }
        var skins = new[] { Load("X1"), Load("X2"), Load("X3") };
        Assert.False(skins[0].FrameTiles.SelectMany(t => t).SequenceEqual(skins[1].FrameTiles.SelectMany(t => t)));
        Assert.False(skins[1].FrameTiles.SelectMany(t => t).SequenceEqual(skins[2].FrameTiles.SelectMany(t => t)));
    }
}
