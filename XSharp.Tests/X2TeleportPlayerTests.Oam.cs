using System.IO.Compression;
using System.Security.Cryptography;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using Xunit;
using ZstdSharp;

namespace XSharp.Tests;

public sealed partial class X2TeleportPlayerTests
{
    // SHA-256 of all 544 bytes of the initial BizHawk OAM domain.
    private const string EntranceOam = "79994468678944C60BCD37AF3729178E818A03559EC0BAAFB44DCA01F9C5CADC";

    [Entrances]
    [InlineData("begin with neons", EntranceOam)]
    [InlineData("begin with burner", EntranceOam)]
    [InlineData("slope jumps", "05A617BD3511A17439B2A40ECF628D95524C1D571042B016B70C2A76397EE252")]
    public void InitialOamUsesTheVerifiedWaterboxPage(string name, string expected)
    {
        using var movie = ZipFile.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!,
            $"Moth Stage ({name}).bk2"));
        var entry = movie.GetEntry("Core.bin.zst")!;
        const string hash = "637079014421563283CDED6AEAA0604597B2E33C";
        Assert.Null(BizHawkStart.TryRead("BSNESv115", hash, entry));
        var start = BizHawkStart.TryRead("BSNESv115+", hash, entry);
        Assert.NotNull(start);
        Assert.Equal(544, start.InitialX2Oam.Length);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(start.InitialX2Oam.Span)));

        using var stream = entry.Open();
        byte[] compressed = new byte[(int)entry.Length], buffer = new byte[2 * 1024 * 1024];
        stream.ReadExactly(compressed);
        using var decoder = new Decompressor();
        var state = buffer.AsSpan(0, decoder.Unwrap(compressed.AsSpan(), buffer.AsSpan()));
        BsnesCx4Waterbox.MasterCycles(state, OriginalGame.X3, out var wrongGame);
        Assert.True(wrongGame.Oam.IsEmpty);
        BsnesCx4Waterbox.MasterCycles(state[..^1], OriginalGame.X2, out var truncated);
        Assert.True(truncated.Oam.IsEmpty);
        const int status = 0x10C, dirty = status + 0xC568;
        int pages = 0;
        for (int i = 0; i < 0x52A; i++)
            if (i != 0x210) pages += state[dirty + i];
        int first = dirty + 0xC568 + pages * 4096 + 0x52C;
        foreach (int field in new[] { 1, 4, 5, 6, 7, 8, 9 })
        {
            state[first + field] ^= 128;
            Assert.NotNull(BsnesCx4Waterbox.MasterCycles(state, OriginalGame.X2, out var invalidSprite));
            Assert.True(invalidSprite.Oam.IsEmpty && invalidSprite.PendingOam.IsEmpty);
            state[first + field] ^= 128;
        }
        for (int page = 0x51A; page <= 0x52A; page++)
        {
            state[status + page] ^= 2;
            BsnesCx4Waterbox.MasterCycles(state, OriginalGame.X2, out var partial, includeTilesAndColors: true);
            Assert.True(partial.Vram.IsEmpty && partial.Cgram.IsEmpty);
            Assert.NotNull(BsnesCx4Waterbox.MasterCycles(state, OriginalGame.X2));
            state[status + page] ^= 2;
        }
        foreach (int offset in new[] { 0, 0xA8, 0xDC, status + 0x52C, dirty + 0x52C, dirty + 0x500 })
        {
            state[offset] ^= 2;
            BsnesCx4Waterbox.MasterCycles(state, OriginalGame.X2, out var invalid);
            Assert.True(invalid.Oam.IsEmpty);
            state[offset] ^= 2;
        }
    }
}
