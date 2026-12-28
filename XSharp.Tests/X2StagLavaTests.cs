using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities.Triggers;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static byte[] StageMapPixels(ITexture texture, IEnumerable<int> maps)
    {
        var memory = Assert.IsType<LevelReaderTests.MemoryTexture>(texture);
        using var bytes = new MemoryStream();
        foreach (int id in maps)
            for (int row = 0; row < 16; row++)
                bytes.Write(memory.Bytes, (id / 32 * 16 + row) * memory.Pitch + id % 32 * 16, 16);
        return bytes.ToArray();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2StagLavaRunsThreeForegroundTransfersWithoutChangingTheStaticLavaOrOtherPlanes(bool mounted)
    {
        using var graphics = new StageGraphics(engine);
        engine.Content.RegisterModule(new X2EnemiesModule());
        if (mounted) engine.RegisterAssetAssembly(GetType().Assembly);
        PrepareEventSpawning();
        var root = PalettePackage("X2", 4);
        var loader = LoadStageGraphics(root, root.DefaultResources);
        var terrain = engine.ForegroundTilemap;
        var background = engine.BackgroundTilemap;
        byte[] untouched = StageMapPixels(terrain, [0x14A, 0x151]);
        byte[] bg2 = StageMapPixels(background, [0x13, 0x14, 0x15, 0x2BB]);
        string Hash() => Convert.ToHexString(SHA256.HashData(StageMapPixels(terrain, Enumerable.Range(0x14B, 6))));
        string initial = Hash();
        var timer = SpawnTestController<X2VolcanoTransfer>();
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(1408, 1648, false);
        TickRecoveryActor(timer);
        Assert.Equal(initial, Hash());
        string[] hashes =
        [
            "21EAFC42E259C1FAA3B90C06BAE2A2602602A11338E24F6ADB737EF00EAB6A56",
            "553FBFF22C49D6FD7CABCA5F1FB6FCE6CAE1FBB07A237979C0E8CA8AE8C53D2B",
            "D3F2A4A36F84739F1FF1E79B718B59669C89DA679D4099F88A90129AABEB769A"
        ];
        for (int visit = 1; visit <= 24; visit++)
        {
            TickRecoveryActor(timer);
            Assert.Equal(hashes[visit / 8 % 3], Hash());
            Assert.Equal(untouched, StageMapPixels(terrain, [0x14A, 0x151]));
            Assert.Equal(bg2, StageMapPixels(background, [0x13, 0x14, 0x15, 0x2BB]));
        }
        var next = root.AvailableResourceStates.Single(s => s.ObjectTile == 2 && s.Palette == 2);
        loader.SelectGraphics(engine, next, DynamicProperty.OBJECT_TILE);
        Assert.Equal(hashes[0], Hash());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2StagLavaUsesASeparateTransferForTheRisingBackground(bool mounted)
    {
        using var graphics = new StageGraphics(engine);
        engine.Content.RegisterModule(new X2EnemiesModule());
        if (mounted) engine.RegisterAssetAssembly(GetType().Assembly);
        var root = PalettePackage("X2", 4);
        LoadStageGraphics(root, root.DefaultResources);
        var maps = Enumerable.Range(7, 15).Concat(Enumerable.Range(0x2BB, 12)).ToArray();
        var terrain = StageMapPixels(engine.ForegroundTilemap, Enumerable.Range(0x14B, 6));
        string[] hashes =
        [
            "D04F51677EF6D65A74AB3994F7C6BCFAC8C276E97D00E65E0C3C6381736927AA",
            "D8216BF0FF95846AF229F525C859E8F66BBD6182CFB5FFDCDAF6FB36E61CA5FE",
            "F2C8E331C350E69F1B6CCE2F70E453FC7671172413386963F7FB6348FBB790BE"
        ];
        for (int page = 0; page < 3; page++)
        {
            engine.UpdateX2VolcanoTiles(page, rising: true);
            Assert.Equal(hashes[page], Convert.ToHexString(SHA256.HashData(StageMapPixels(engine.BackgroundTilemap, maps))));
            Assert.Equal(terrain, StageMapPixels(engine.ForegroundTilemap, Enumerable.Range(0x14B, 6)));
        }
    }
}
