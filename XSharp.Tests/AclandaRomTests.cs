using System.Security.Cryptography;
using XSharp.Engine.Entities.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class AclandaRomTests
{
    [X2RomFact]
    public void BodyChoicesAndAnimationTriplesMatchThePinnedOriginalRom()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        static int Offset(int address) => ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
        ushort Word(int address) => BitConverter.ToUInt16(rom, Offset(address));

        for (int choice = 0; choice < 32; choice++)
        {
            var body = new AclandaBody();
            body.Reset();
            for (int tick = 0; tick < 30; tick++)
                body.Step(1000, choice < 16 ? 800 : 851, false, () => (ushort) (0xFF00 | (choice & 15)));
            Assert.Equal(rom[Offset(0x06DA72) + choice], (byte) body.Attack);
        }
        foreach (byte id in Enumerable.Range(0, 24).Select(value => (byte) value))
        {
            var script = AclandaAnimationData.Get(id);
            int address = 0x2FE5F6 + Word(0x2FE5F6 + id * 2);
            Assert.Equal((ushort) address, script.Address);
            foreach (var entry in script.Entries)
            {
                Assert.Equal(new byte[] { entry.Duration, entry.Flags, entry.Frame }, rom[Offset(address)..(Offset(address) + 3)]);
                address += 3;
            }
            int loopAddress = address + (short) Word(address);
            Assert.Equal(0x2F0000 + script.Address + script.LoopEntry * 3, loopAddress);
        }
        for (int index = 0; index < AclandaAimData.Coefficients.Length; index++)
            Assert.Equal(unchecked((short) Word(0x06B332 + index * 2)), AclandaAimData.Coefficients[index]);
        foreach (byte id in new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 })
        {
            var script = ScriverAnimationData.Get(id);
            int address = 0x2FA7FA + Word(0x2FA7FA + id * 2);
            Assert.Equal((ushort) address, script.Address);
            foreach (var entry in script.Entries)
            {
                Assert.Equal(new byte[] { entry.Duration, entry.Flags, entry.Frame }, rom[Offset(address)..(Offset(address) + 3)]);
                address += 3;
            }
            Assert.Equal(0x2F0000 + script.Address + script.LoopEntry * 3, address + (short) Word(address));
        }
    }

    private sealed class X2RomFactAttribute : FactAttribute
    {
        public X2RomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the documented X2 USA ROM to validate extracted data.";
        }
    }
}
