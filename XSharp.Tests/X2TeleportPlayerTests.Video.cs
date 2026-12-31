using System.IO.Compression;
using System.Security.Cryptography;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2TeleportPlayerTests
{
    // SHA-256 over the binary frame-zero VRAM, CGRAM and OAM digests
    // reported by BizHawk for each BSNESv115+ X2 start.
    [Entrances]
    [InlineData("Basic Movements", "186E33B7FF450BD6A8148517E8A940622E36BE923457C8BC4BFF337DA594FFEF")]
    [InlineData("Gap Jumps", "D27643D3A700E04FCE6808E513880F00E3433FFFA09761AFAD7A8996E1478A1B")]
    [InlineData("Gator Capsule", "089EE9EEF42B50C7FF35263453566FD80D600DD7A50EAE88FC7E05F98C80DEB7")]
    [InlineData("Moth Stage (begin with burner)", "168E2874B4BBE457C843491ADDC96DB9353CC7BC7CC9F3F17B4A688251281C5B")]
    [InlineData("Moth Stage (begin with neons)", "168E2874B4BBE457C843491ADDC96DB9353CC7BC7CC9F3F17B4A688251281C5B")]
    [InlineData("Moth Stage (capsule)", "86DBBE06EA828035CC15EAF2B3784E33431BF5B4C7CBE23FAA6C92705A45FB1F")]
    [InlineData("Moth Stage (reaching the capsule)", "B7A98C83CF68D841EAE8D8F39D93F3B268D470E384565E4E4EA3A8CB443E8CD9")]
    [InlineData("Moth Stage (slope jumps)", "3A26878BF6F85ED0672A644CC288D657820FD40A3FB6DB165B3311FA7C81C722")]
    [InlineData("Sea Canthller", "982A27F4FC9752147355FA653408DD52C3F7F65A79D05F22511C5B586C03E7B9")]
    [InlineData("Stag Final Climb", "32B1AAAFB13E7890351DCE2BAC6F11778D3B3262CCD212D4FE96D217C1F63A61")]
    public void InitialDisplayUsesTheSavedVideoPages(string name, string expected)
    {
        using var movie = ZipFile.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!,
            name + ".bk2"));
        var entry = movie.GetEntry("Core.bin.zst")!;
        const string hash = "637079014421563283CDED6AEAA0604597B2E33C";
        var ordinary = BizHawkStart.TryRead("BSNESv115+", hash, entry);
        Assert.NotNull(ordinary);
        Assert.True(ordinary.InitialX2Vram.IsEmpty);
        Assert.True(ordinary.InitialX2Cgram.IsEmpty);
        var start = BizHawkStart.TryRead("BSNESv115+", hash, entry, includeX2Video: true);
        Assert.NotNull(start);
        Assert.Equal(ordinary.InitialMasterCycles, start.InitialMasterCycles);
        Assert.Equal(ordinary.InitialX2Port, start.InitialX2Port);
        Assert.Equal(65536, start.InitialX2Vram.Length);
        Assert.Equal(512, start.InitialX2Cgram.Length);
        Assert.Equal(544, start.InitialX2Oam.Length);
        Assert.Equal(544, start.InitialX2PendingOam.Length);
        int differences = 0;
        for (int i = 0; i < 544; i++)
            if (start.InitialX2Oam.Span[i] != start.InitialX2PendingOam.Span[i]) differences++;
        Assert.Equal(name switch
        {
            "Moth Stage (reaching the capsule)" => 70,
            "Sea Canthller" => 4,
            _ => 0
        }, differences);
        Assert.True(ordinary.InitialX2Oam.Span.SequenceEqual(start.InitialX2Oam.Span));
        Assert.True(start.LowRam.Span.Slice(0x300, 512).SequenceEqual(start.InitialX2Cgram.Span));
        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        digest.AppendData(SHA256.HashData(start.InitialX2Vram.Span));
        digest.AppendData(SHA256.HashData(start.InitialX2Cgram.Span));
        digest.AppendData(SHA256.HashData(start.InitialX2Oam.Span));
        Assert.Equal(expected, Convert.ToHexString(digest.GetHashAndReset()));
    }
}
