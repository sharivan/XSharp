using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed class SlidameExitMapsTests
{
    [Theory]
    [InlineData(0, 16, 288, "89C7D4AEC79F20434FCFDC8D8E341772B0249347466FBEB03841C829E5031ECD")]
    [InlineData(1, 33, 432, "671996E2C6538B1BE952CBF226037AC723DBAE09C2E5D9E206D87316EA81350E")]
    [InlineData(2, 40, 512, "27C38D4EEE6C12E48CA909B3908BEDD2BA6EAF2D91CC75DD694D7D1A4E89C752")]
    [InlineData(3, 40, 456, "254C11463633682C8A64C9D0930F376FDFD6A586816E1B1D88943BBCD11859DF")]
    [InlineData(4, 40, 512, "589BF09E7B959619A70CD2218B54C692DF79D6EBA31A25AE7171930E4E16E9F0")]
    public void EmbeddedGroupsMatchThePinnedOrderedMapWrites(int variant, int groups, int writes, string sha)
    {
        var program = ReadEmbedded()[variant];
        Assert.Equal(variant, program.Variant);
        Assert.Equal(variant == 0 ? 0 : 9, program.Stage);
        Assert.Equal(groups, program.Groups.Length);
        Assert.Equal(writes, program.Groups.Sum(group => group.Length));
        Assert.Equal(sha, Fingerprint(program));
    }

    [Fact]
    public void DecoderRejectsAnUnknownRevision()
    {
        Assert.Throws<ArgumentException>(() => Mmx2SlidameExitMaps.Read(new byte[0x8000]));
    }

    [X2RomFact]
    public void RomReaderDecodesAllFiveProgramsWithOrWithoutTheCopierHeader()
    {
        byte[] input = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        byte[] payload = input.Length % 0x8000 == 512 ? input[512..] : input;
        byte[] headered = new byte[512 + payload.Length];
        payload.CopyTo(headered, 512);
        var embedded = ReadEmbedded();
        var expected = embedded.Select(Fingerprint).ToArray();
        Assert.Equal(expected, Mmx2SlidameExitMaps.Read(payload).Select(Fingerprint));
        Assert.Equal(expected, Mmx2SlidameExitMaps.Read(headered).Select(Fingerprint));
    }

    private static Mmx2SlidameExitProgram[] ReadEmbedded()
    {
        using var stream = typeof(Slidame).Assembly.GetManifestResourceStream("XSharp.Enemies.X2.Assets.Enemies.Slidame.exit.json")!;
        return JsonSerializer.Deserialize<Mmx2SlidameExitProgram[]>(stream)!;
    }

    private static string Fingerprint(Mmx2SlidameExitProgram program)
    {
        string writes = string.Join("\n", program.Groups.SelectMany((group, index) => group.Select(write =>
            FormattableString.Invariant($"{index},{write.X},{write.Y},{write.Map}"))));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(writes)));
    }

    private sealed class X2RomFactAttribute : FactAttribute
    {
        public X2RomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the documented X2 USA ROM.";
        }
    }
}
