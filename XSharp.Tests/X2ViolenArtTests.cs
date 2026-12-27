using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Independent forward-order OBJ composition, skipping occupied pixels.
    // Digest includes signed pivots and dimensions before each ARGB image.
    [Theory]
    [InlineData("Violen", 226, 27, "CFDCE61219D809C137C8FA3ADAF16AE2C3D25C0B072610460F0710A8BDF3E150")]
    [InlineData("ViolenVolley", 5, 8, "474BDAEDE661D9CE626FCC3C4AAD53258F98266EF6917D41863A7AC11F0148A7")]
    public void ViolenAssembliesKeepBothTransferPalettesAndPivots(string name, int tiles, int count, string expected)
    {
        using var source = GetType().Assembly.GetManifestResourceStream($"Objects/X2/{name}.bin");
        Assert.NotNull(source);
        using var reader = new BinaryReader(source);
        var body = NativeObjectArt.ReadColors(reader);
        var flail = NativeObjectArt.ReadColors(reader);
        var data = reader.ReadBytes(tiles * 32);
        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        for (int i = 0; i < count; i++)
        {
            var frame = NativeObjectArt.ReadFrame(reader, data, i >= 17 ? flail : body, maxHeight: count == 27 ? 80 : 16);
            int[] bounds = [frame.X, frame.Y, frame.Width, frame.Height];
            digest.AppendData(MemoryMarshal.AsBytes(bounds.AsSpan()));
            digest.AppendData(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()));
        }
        Assert.Equal(source.Length, source.Position);
        Assert.Equal(expected, Convert.ToHexString(digest.GetHashAndReset()));
    }

    [Fact]
    public void ViolenPublishesSeparateSequencesForTheBodyFlailAndVolley()
    {
        using var graphics = new StageGraphics(engine);
        Mock.Get(engine).Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new MemorySheet());
        Mock.Get(engine).Setup(e => e.CreateAtlasSource(It.IsAny<int>(), It.IsAny<int>())).CallBase();
        engine.RegisterAssetAssembly(GetType().Assembly);
        ViolenRoom.Precache(engine);
        foreach (string name in new[] { "X2.Violen", "X2.Violen.Flail", "X2.Violen.Shot" })
        {
            int poses = name.EndsWith(".Shot", StringComparison.Ordinal) ? 8 : 27;
            Assert.Equal(poses, engine.GetSpriteSheetByName(name).GetFrameSequence("Original").Count);
            Assert.NotNull(engine.GetPaletteByName(name));
        }
    }
}
