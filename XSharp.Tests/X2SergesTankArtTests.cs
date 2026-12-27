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
    [Fact]
    public void SergesTankArtUsesTheThreeLoadedRowsAndEveryAssemblyPivot()
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X2/SergesTank.bin");
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var colors = Enumerable.Range(0, 3).Select(_ => NativeObjectArt.ReadColors(reader)).ToArray();
        byte[] tiles = reader.ReadBytes(121 * 32);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        for (int i = 0; i < 46; i++)
        {
            int bank = i is >= 7 and <= 13 or 31 or >= 40 and <= 43 ? 1 : i is >= 17 and <= 34 ? 2 : 0;
            var frame = NativeObjectArt.ReadFrame(reader, tiles, colors[bank]);
            int[] bounds = [frame.X, frame.Y, frame.Width, frame.Height];
            hash.AppendData(MemoryMarshal.AsBytes(bounds.AsSpan()));
            hash.AppendData(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()));
        }
        Assert.Equal(stream.Length, stream.Position);
        Assert.Equal("79ACB18088C1DCFC5B2A256925694D6F946813BD9B73B17B9B67068A516479BB",
            Convert.ToHexString(hash.GetHashAndReset()));

        using var graphics = new StageGraphics(engine);
        Mock.Get(engine).Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new MemorySheet());
        Mock.Get(engine).Setup(e => e.CreateAtlasSource(It.IsAny<int>(), It.IsAny<int>())).CallBase();
        engine.RegisterAssetAssembly(GetType().Assembly);
        SergesTankArt.Precache(engine);
        foreach (string name in new[] { SergesTankArt.Equipment, SergesTankArt.Pilot, SergesTankArt.Shots })
        {
            Assert.Equal(46, engine.GetSpriteSheetByName(name).GetFrameSequence(SergesTankArt.Sequence).Count);
            Assert.NotNull(engine.GetPaletteByName(name));
        }
    }
}
