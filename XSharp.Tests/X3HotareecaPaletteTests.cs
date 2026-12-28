using XSharp.Enemies.X3;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3HotareecaPaletteTests
{
    [Fact]
    public void HotareecaAndItsTwoShotTypesKeepTheAssemblyButSelectAdjacentObjectPalettes()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX3(4, 0);
        var host = stage.Game;
        host.PrecacheEntityAssets(typeof(Hotareeca));
        var body = host.Entities.Create<Hotareeca>().Target;
        var ordinary = body.Palette;
        Assert.NotNull(ordinary);
        Assert.Equal<byte?>(4, body.OriginalObjectPalette);
        Assert.Equal<byte?>(3, body.OriginalObjectPriority);
        Assert.Equal(1, body.Layer);
        Assert.Equal(new Color(192, 176, 240, 255), ordinary.GetColor(1));
        foreach (bool guided in new[] { false, true })
        {
            var shot = host.Entities.Create<HotareecaProjectile>(new { Homing = guided }).Target;
            Assert.Equal(body.SpriteSheetName, shot.SpriteSheetName);
            Assert.Equal<byte?>(5, shot.OriginalObjectPalette);
            Assert.Equal<byte?>(3, shot.OriginalObjectPriority);
            Assert.Equal(1, shot.Layer);
            // The projectile is submitted in list 0, the body in list 6.
            // Either creation order must leave the projectile in front.
            Assert.Equal(0, body.GetSpawnPriority([shot]));
            Assert.Equal(-1, shot.GetSpawnPriority([body]));
            var row = shot.Palette;
            Assert.NotNull(row);
            Assert.NotSame(ordinary, row);
            Assert.Equal(Color.Transparent, row.GetColor(0));
            ushort[] colors = [0x7BBD, 0x6B39, 0x5AB5, 0x4A31, 0x39AD, 0x2929, 0x1CC5, 0x22FE,
                0x1A39, 0x1174, 0x0CAF, 0x7F45, 0x69E2, 0x4103, 0x18A6];
            for (int i = 0; i < colors.Length; i++)
            {
                int v = colors[i];
                Assert.Equal(new Color((v & 31) << 3, (v >> 5 & 31) << 3, (v >> 10 & 31) << 3, 255),
                    row.GetColor(i + 1));
            }
            // Fully submerged on the way to the closed exit. BG3 index 14
            // contributes $1840 in both captures, before the final RGB expansion.
            var water = new SnesWaterColor(new Color(0, 16, 48));
            if (guided)
                Assert.Equal(new Color(82, 49, 41, 255), water.Apply(row.GetColor(10)));
            else
                Assert.Equal(new Color(16, 115, 148, 255), water.Apply(row.GetColor(12)));
            Assert.Same(ordinary, body.Palette);
        }
    }
}
