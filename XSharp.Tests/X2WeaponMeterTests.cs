using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Gameplay.X2;
using XSharp.Graphics.Snes;
using XSharp.Tools.Enemies;
using Xunit;
using Texture = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2WeaponMeterTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 source.";
        }
    }

    [SourceFact]
    public void X2WeaponMeterMatchesAllTenPaletteProgramsAndLowerCapBorders()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("x2", rom.Profile.Game);
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(4, 1);
        var game = stage.Game;
        var meter = game.GetSpriteSheetByName("X2 Weapon Meter");
        string[] weapons = ["crystal_hunter", "bubble_splash", "silk_shot", "spin_wheel", "sonic_slicer",
            "strike_chain", "magnet_mine", "speed_burner", "giga_crush", "item_tracer"];
        for (int i = 0; i < weapons.Length; ++i)
        {
            byte selector = (byte)(2 * (i + 1));
            var memory = new X2Mode1VideoMemory(rom.Data, new byte[65536], new byte[512], new byte[512]);
            memory.StageWeapon(selector);
            memory.Upload([], true, false, 0, []);
            var palette = game.GetPaletteByName("X2 Weapon Meter" + weapons[i]);
            foreach (int slot in new[] { 1, 11, 13, 14, 15 })
            {
                ushort word = BinaryPrimitives.ReadUInt16LittleEndian(memory.Cgram[(2 * (0xB0 + slot))..]);
                uint pixel = (uint)palette.GetColor(slot).ToBgra();
                Assert.Equal(SnesTileRenderer.Color(word), pixel | ((pixel >> 5) & 0x070707));
            }

            // The native icon upload contains the whole lower cap. Compare
            // the 92 cells outside the separately checked 12 by 11 glyph.
            int address = 0x060000 | rom.Number(0x0696A2 + selector, 2);
            var rows = new Dictionary<int, int>();
            for (int p = address; (rom.Number(p) & 1) == 0; p += 7)
                rows[rom.Number(p + 2, 2)] = rom.Number(p + 4, 3);
            var piece = selector == 12 ? BaseEngine.X2MeterPiece.ChainBottom : BaseEngine.X2MeterPiece.Bottom;
            var texture = Assert.IsType<Texture>(meter.GetFrame((int)piece).Texture);
            for (int y = 0; y < 16; ++y)
                for (int x = 0; x < 14; ++x)
                {
                    if (y is >= 2 and < 13 && x is >= 1 and < 13) continue;
                    int column = x + 1;
                    int row = rows[y < 8 ? 0x6280 : 0x6380] + 32 * (column / 8) + 2 * (y % 8);
                    int expected = 0;
                    for (int plane = 0; plane < 4; ++plane)
                    {
                        int bits = rom.Number(row + (plane / 2) * 16 + plane % 2);
                        expected |= ((bits >> (7 - column % 8)) & 1) << plane;
                    }
                    Assert.Equal(expected, texture.Bytes[y * texture.Pitch + x]);
                }
        }
    }
}
