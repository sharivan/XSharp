using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2StageSelectControlTests
{
    [SourceRomFact]
    public void MapRecordsAndPresentationFlagWaitsMatchTheSource()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal(SourceRevision, Convert.ToHexString(SHA1.HashData(rom)));

        static int Offset(int bank, int address) => bank * 0x8000 + address - 0x8000;
        int Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(offset));
        int FlagWait(int sheet, int selector)
        {
            // $08:C690 selects a relative script. $08:C673 decrements
            // the current duration. Callers test the flag before advancing.
            int directory = Offset(0x2F, 0xA000 + 3 * sheet);
            int table = Offset(rom[directory + 2], Word(directory));
            int entry = table + Word(table + 2 * selector);
            int ticks = 0;
            for (; (rom[entry + 1] & 128) == 0; entry += 3)
                ticks += rom[entry] == 0 ? 256 : rom[entry];
            return ticks;
        }

        for (byte offset = 0; offset < 90; offset += 9)
        {
            int record = Offset(6, 0x990D + offset);
            var control = Open(new(1, offset));
            if (offset == 0x3F)
            {
                Assert.Equal(0xFF, rom[record + 8]);
                control.Advance(Keys.NONE);
                Assert.Equal(0x36, control.Cursor);
                continue;
            }
            control.Advance(Keys.NONE);
            control.Advance(Keys.NONE);
            control.Advance(Keys.START);
            Assert.Equal(Word(record), control.Map.Grid.X);
            Assert.Equal(Word(record + 2), control.Map.Grid.Y);
            if (offset == 0x12)
            {
                Assert.Equal(0x80, rom[record + 8]);
                Assert.Equal(10, control.Phase);
                continue;
            }

            Assert.Equal(Word(record + 4), control.Map.Marker.X);
            Assert.Equal(Word(record + 6), control.Map.Marker.Y);
            byte stage = rom[record + 8];
            Assert.Equal(stage, control.Stage);
            byte mask = rom[Offset(6, 0x8857 + stage)];
            Assert.True(new X2StageSelectRoute(1, WeaponMask: mask).Owns(stage));
            Assert.False(new X2StageSelectRoute(1, WeaponMask: (byte) ~mask).Owns(stage));
            int sheet = rom[Offset(6, 0x98CF + stage - 1)];
            int script = Offset(6, Word(Offset(6, 0x98D7 + 2 * (stage - 1))));
            var expected = new List<byte>();
            while (rom[script] < 128)
                expected.Add(checked((byte) FlagWait(sheet, rom[script++] & 63)));
            Assert.Equal(expected.ToArray(), X2StageSelectControl.PresentationWaits(stage).ToArray());
        }

        Assert.Equal(2, FlagWait(0x91, 5));
        Assert.Equal(1, FlagWait(0x91, 9));
        for (int i = 0; i < 3; i++)
        {
            Assert.Equal(6, FlagWait(0x91, rom[Offset(6, 0xF0C3 + i)]));
            Assert.Equal(16, FlagWait(0x91, rom[Offset(6, 0xF0C6 + i)]));
        }
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the pinned X2 USA ROM to check stage selection.";
        }
    }
}
