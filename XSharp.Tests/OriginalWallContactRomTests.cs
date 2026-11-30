using System.Security.Cryptography;
using Xunit;

namespace XSharp.Tests;

public sealed class OriginalWallContactRomTests
{
    [X2RomFact]
    public void NativeContactMaskProbesAndFallEntryMatchThePinnedOriginalRom()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        void Check(int address, string hex)
        {
            int offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
            byte[] expected = Convert.FromHexString(hex);
            Assert.Equal(expected, rom[offset..(offset + expected.Length)]);
        }
        // Clear the old contact byte, then skip side resolution if integer X did not move.
        Check(0x08CD6E, "B52B2900FF952B");
        Check(0x08CE4C, "C230B50538F5228500E220F04C");
        // DBR $06: actor-relative center (0,-1), half width 6, half height 17, inset 8.
        Check(0x06A158, "00FF061108");
        // Sliding tests the previous resolved side mask before requesting the next movement.
        Check(0x089C2C, "A5372903245EF006A52DC936D0034C25BA");
        // Ordinary falling entry calls $BE74, which clears the incoming slide speed.
        Check(0x0898AB, "A9028503A9042487D0052074BE800B");
    }

    [X2RomFact]
    public void NativeWallKickTestsHeadroomBeforeTheSideProbe()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        // Falling: JSL headroom, BCS rejects, then JSL wall probe. Carry from
        // the center/right/left checks prevents preparation under a ceiling.
        Assert.Equal(Convert.FromHexString("22B5D508B0362273D6089021"), rom[0x418FC..0x41908]);
        // Center Y minus half height minus two, then center X first.
        Assert.Equal(Convert.FromHexString("C210A620BD060038FD080038E902852ABD050085292060CB293FC933"),
            rom[0x455B5..0x455D1]);
    }

    private sealed class X2RomFactAttribute : FactAttribute
    {
        public X2RomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the documented X2 USA ROM to validate original contact instructions.";
        }
    }
}
