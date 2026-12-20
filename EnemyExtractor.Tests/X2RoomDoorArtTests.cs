using System.Security.Cryptography;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class X2RoomDoorArtTests
{
    private sealed class X2RomFactAttribute : FactAttribute
    {
        public X2RomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the supported local X2 USA ROM.";
        }
    }

    [X2RomFact]
    public void IntroDoorArtMatchesTheEmbeddedStrip()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var sheet = X2RoomDoorArtExporter.Compose(rom);
        Assert.Equal((432, 16), (sheet.Width, sheet.Height));
        Assert.Equal("75312F8D1775A9A2FACEF5BBF0060B25D1A3D8E13986D5BA4C5C153F229A5DDE",
            Convert.ToHexString(SHA256.HashData(sheet.Pixels)));
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            X2RoomDoorArtExporter.Export(rom, temp.FullName);
            Assert.Equal(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", "HorizontalDoor.png")),
                File.ReadAllBytes(Path.Combine(temp.FullName, "HorizontalDoor.png")));
        }
        finally
        {
            temp.Delete(true);
        }
    }

    [X2RomFact]
    public void IntroDoorScriptsHaveDistinctTimingsAndImmediateTerminalFlags()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        int table = rom.Number(0x2FA000 + 0x1B * 3, 3);
        Assert.Equal(0x2FC877, table);
        Check(2, 52, [
            (9, 4), (13, 2), (14, 4), (13, 2), (10, 4), (11, 4), (12, 4), (9, 4), (10, 2),
            (11, 4), (12, 2), (13, 2), (14, 4), (13, 2), (15, 4), (16, 4), (17, 16)
        ]);
        Check(3, 82, [
            (17, 16), (16, 4), (15, 4), (13, 2), (14, 4), (13, 2), (9, 16), (10, 4),
            (11, 4), (12, 4), (9, 4), (10, 4), (11, 4), (12, 4), (13, 2), (14, 4), (13, 2)
        ]);

        void Check(int selector, int ticks, (int Pose, int Duration)[] expected)
        {
            int script = table + rom.Number(table + 2 * selector, 2);
            int elapsed = 0;
            for (int index = 0; index < expected.Length; index++)
            {
                int entry = script + 3 * index;
                Assert.Equal(expected[index], (rom.Number(entry + 2), rom.Number(entry)));
                bool terminal = index == expected.Length - 1;
                Assert.Equal(terminal ? 0x80 : 0, rom.Number(entry + 1));
                if (!terminal)
                    elapsed += rom.Number(entry);
            }
            Assert.Equal(ticks, elapsed);
        }
    }
}
