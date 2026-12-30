using System.Security.Cryptography;
using System.Runtime.InteropServices;
using XSharp.Bosses.X2;
using XSharp.Enemies.X2;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, 1138, "953F0FED95456E1D0C410A0AF3826094FA762B3F2E7C547864FC1AA5F280961D")]
    [InlineData(true, 1149, "E4DB33351760A5219CCB1B1D638918ADA37D03D347568256354D839564A37BB0")]
    public void CrystalSnailKeepsTheForegroundInFrontOfThePreviousTile(bool mounted, int count, string expected)
    {
        using var graphics = new StageGraphics(engine);
        if (mounted) engine.Content.RegisterModule(new X2EnemiesModule());
        PrepareIndexedBossAtlas(typeof(CrystalSnailAtlas));
        var sheet = engine.GetSpriteSheetByName(CrystalSnailAtlas.Sheet);
        Assert.Equal(mounted, sheet.ContainsFrameSequence("BodyWithFlyby"));
        var frame = sheet.GetFrameSequence(mounted ? "BodyWithFlyby" : "Body")[19];
        var texture = Assert.IsAssignableFrom<ITexture>(frame.Texture);
        var cut = CrystalSnailAtlas.Body(19);
        Assert.Equal(Format.L8, texture.Format);
        var indices = new byte[cut.Width * cut.Height];
        var region = texture.LockRectangle();
        try
        {
            for (int y = 0; y < cut.Height; y++)
                Marshal.Copy(region.DataPointer + y * region.Pitch, indices, y * cut.Width, cut.Width);
        }
        finally { texture.UnlockRectangle(); }

        // Tile $08 covers seven of the backing tile's 18 nonzero samples.
        Assert.Equal(count, indices.Count(i => i != 0));
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(indices)));
    }
}
