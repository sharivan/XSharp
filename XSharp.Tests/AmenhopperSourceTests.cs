using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class AmenhopperSourceTests
{
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned local original ROM.";
        }
    }
    [SourceRomFact]
    public void ReviewedSourceSpansAndEveryAnimationByteMatchThePinnedX1Rom()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/amenhopper-source.json")));
        Assert.Equal(doc.RootElement.GetProperty("romSha1").GetString(), rom.Sha1);
        Assert.Equal(0xCB6A, rom.Number(0x82AB2E, 2));
        Assert.Equal(new byte[] { 2, 0xFE, 13, 8, 0 }, rom.Read(0x86CB6A, 5));
        var collider = rom.Read(0x86CB6A + 5, 5);
        Assert.Equal(new X1TerrainCollider(-1, -4, 17, 10, 12), new((sbyte) collider[0], (sbyte) collider[1], collider[2], collider[3], collider[4]));
        Assert.Equal(0xC129, rom.Number(0x828DEC, 2));
        Assert.Equal(new byte[] { 24, 48, 80, 128 }, rom.Read(0x86C13D, 4));
        Assert.Equal(0xA0, rom.Number(0x86EF37 + 6, 2));
        Assert.Equal(AmenhopperRuntime.DamageTable.ToArray(), rom.Read(0x86EFD7, 30));
        Assert.Equal(rom.Read(0x86BBA7, 8), AmenhopperDrops.BodyWeights.ToArray());
        Assert.Equal(rom.Read(0x86BC97, 8), AmenhopperDrops.ProjectileWeights.ToArray());
        Assert.Equal(0xF493, rom.Number(0x80F3E7, 2));
        Assert.Equal(new byte[] { 0x22, 0x1D, 0xF1, 0x81, 0x60 }, rom.Read(0x80F493, 5));
        foreach (var span in doc.RootElement.GetProperty("spans").EnumerateArray()
            .Concat(doc.RootElement.GetProperty("stageRoute").GetProperty("spans").EnumerateArray())
            .Concat(doc.RootElement.GetProperty("terrainService").GetProperty("spans").EnumerateArray())
            .Concat(doc.RootElement.GetProperty("receiverReviewPending").GetProperty("spans").EnumerateArray()))
        {
            byte[] bytes = rom.Read(Convert.ToInt32(span.GetProperty("address").GetString(), 16), span.GetProperty("length").GetInt32());
            Assert.Equal(span.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(bytes)));
        }
        var animation = Amenhopper.Data.Art.OriginalAnimation;
        Assert.Equal(rom.Sha1, animation.RomSha1);
        foreach (var span in animation.Segments)
            Assert.Equal(rom.Read(span.Address, span.Bytes.Length), span.Bytes);
        var splash = AmenhopperSplashMotion.Data;
        Assert.Equal(rom.Sha1, splash.RomSha1);
        foreach (var span in splash.Segments)
            Assert.Equal(rom.Read(span.Address, span.Bytes.Length), span.Bytes);
        Assert.False(new Amenhopper().UsesGenericController);
        Assert.True(Amenhopper.Data.HasNativeAnimation);
    }

    [Fact]
    public void CommittedReferenceCapturesMatchTheirDocumentedHashes()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/amenhopper-source.json")));
        foreach (string name in new[] { "groundFixture", "projectileFixture", "waterBranchFixture", "terrainFixture", "terrainBranches", "damageDropFixture" })
            foreach (var file in doc.RootElement.GetProperty(name).GetProperty("files").EnumerateArray())
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies", Path.GetFileName(file.GetProperty("path").GetString())!);
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(File.ReadAllText(path).Replace("\r\n", "\n"));
                Assert.Equal(file.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(bytes)));
            }
    }

    [SourceRomFact]
    public void SplashGraphicsPaletteAndEveryComposedPixelMatchTheirNativeSources()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/amenhopper-source.json")));
        var evidence = doc.RootElement.GetProperty("splashArt");
        int descriptor = rom.Profile.Graphics + 0x18 * 5;
        Assert.Equal(Convert.ToInt32(evidence.GetProperty("graphicsDescriptor").GetString(), 16), descriptor);
        Assert.Equal(Convert.ToInt32(evidence.GetProperty("graphicsSource").GetString(), 16), rom.Number(descriptor + 2, 3));
        var decoded = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(rom.Number(descriptor + 2, 3)), rom.Number(descriptor, 2), "x1");
        Assert.Equal(1024, decoded.Bytes.Length);
        Assert.Equal(evidence.GetProperty("capturedVramSha256").GetString(), Convert.ToHexString(SHA256.HashData(decoded.Bytes)));
        var palette = rom.Read(0x85B7C0, 32);
        Assert.Equal(evidence.GetProperty("capturedCgramSha256").GetString(), Convert.ToHexString(SHA256.HashData(palette)));
        var colors = Enumerable.Range(0, 16).Select(i =>
        {
            int value = palette[i * 2] | palette[i * 2 + 1] << 8;
            return new Rgba((byte) ((value & 31) * 8), (byte) (((value >> 5) & 31) * 8), (byte) (((value >> 10) & 31) * 8), (byte) (i == 0 ? 0 : 255));
        }).ToArray();
        var frames = SpriteExtractor.Frames(rom, 0x1A).Frames;
        var composed = SpriteExtractor.ComposeSheet(frames, GraphicsDecoder.Tiles4Bpp(decoded.Bytes), colors);
        Assert.All(composed.Frames, f => Assert.Empty(f.MissingTiles));
        using var stream = typeof(Amenhopper).Assembly.GetManifestResourceStream("XSharp.Enemies.X1.Assets.Enemies.AmenhopperSplash.png")!;
        var image = CommonEnemyArtTests.ReadPng(stream);
        Assert.Equal((composed.Canvas.Width, composed.Canvas.Height), (image.Width, image.Height));
        Assert.Equal(composed.Canvas.Pixels, image.Pixels);
        Assert.Equal(16, AmenhopperSplash.Data.Art.Frames.Length);
        Assert.True(AmenhopperSplash.Data.HasNativeAnimation);
        Assert.NotEqual(Amenhopper.Data.Key, AmenhopperSplash.Data.Key);
    }
}
