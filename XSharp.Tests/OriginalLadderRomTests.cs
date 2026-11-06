using System.Security.Cryptography;
using Xunit;

namespace XSharp.Tests;

public sealed class OriginalLadderRomTests
{
    [SourceRomFact("XSHARP_TEST_ROM_X1")]
    public void X1OriginalAcquisitionTestsOnlyLadderBodyAtCenterRightAndLeft()
    {
        var rom = ReadRom("XSHARP_TEST_ROM_X1", "449A00631208FBCC8D58209E66D0D488674B7FB1");
        // X1 USA $81:9FB1..9FD6. JSR $9D70 reads collision at signed offsets $29/$2A.
        Assert.Equal(Convert.FromHexString("642A642920709DC912F014A908852920709DC912F009A9F8852920709DC91208A52985862860"),
            rom[0x9FB1..0x9FD7]);
    }

    [SourceRomFact("XSHARP_TEST_ROM_X2")]
    public void X2OriginalAcquisitionUsesTheSameBodyOnlyProbeOrder()
    {
        var rom = ReadRom("XSHARP_TEST_ROM_X2", "637079014421563283CDED6AEAA0604597B2E33C");
        // X2 USA $08:C418..C43D. Only $12 succeeds; $13 is the top, handled separately.
        Assert.Equal(Convert.FromHexString("642A64292027C3C912F014A90885292027C3C912F009A9F885292027C3C91208A52985862860"),
            rom[0x44418..0x4443E]);
    }

    private static byte[] ReadRom(string variable, string expectedSha1)
    {
        byte[] bytes = File.ReadAllBytes(Environment.GetEnvironmentVariable(variable)!);
        if (bytes.Length % 0x8000 == 512) bytes = bytes[512..];
        Assert.Equal(expectedSha1, Convert.ToHexString(SHA1.HashData(bytes)));
        return bytes;
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute(string variable)
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(variable)))
                Skip = $"Set {variable} to the documented USA ROM to check its original instructions.";
        }
    }
}
