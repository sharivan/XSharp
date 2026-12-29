using System.Security.Cryptography;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerCorridorTests
{
    [Fact]
    public void OriginalCorridorHasNoBreakAboveTheFortyPixelWall()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(13, 0, levelTest: true);
        stage.Tick();
        var game = stage.Game;
        var control = Assert.Single(game.Entities.OfType<BackgroundFollow>());
        var fg = Assert.IsType<LevelReaderTests.MemoryTexture>(game.ForegroundTilemap);
        var bg = Assert.IsType<LevelReaderTests.MemoryTexture>(game.BackgroundTilemap);
        var origin = control.BackgroundCameraPosition;
        for (int x = 256; x < 1688; x += 16)
            origin = BackgroundFollow.Advance(origin, (x, 3584), control.Offset, control.Mode);
        for (int y = 3584; y >= 3328; y -= 2)
            origin = BackgroundFollow.Advance(origin, (1688, y), control.Offset, control.Mode);
        Assert.Equal(new Vector(716, 256), origin);

        // Compare one bit per nontransparent pixel in scanline order.
        // The first visible world row is one below the camera's Y.
        static byte[] Coverage(Layout layer, LevelReaderTests.MemoryTexture atlas, Vector from)
        {
            var rows = new byte[224 * 32];
            for (int y = 0; y < 224; y++)
            {
                int v = from.Y.Floor() + y + 1;
                for (int x = 0; x < 256; x++)
                {
                    int u = from.X.Floor() + x;
                    if (layer.GetMapAtCell(v / 16, u / 16) is not { } map) continue;
                    int i = (map.ID / 32 * 16 + (v & 15)) * atlas.Pitch + map.ID % 32 * 16 + (u & 15);
                    if ((atlas.Bytes[i] & 15) != 0)
                        rows[y * 32 + x / 8] |= (byte)(128 >> (x & 7));
                }
            }
            return rows;
        }

        static int[] ClearRows(byte[] a, byte[] b) => Enumerable.Range(0, 224)
            .Where(i => Enumerable.Range(i * 32, 32).All(p => (a[p] | b[p]) == 0)).ToArray();
        void Check(int x, int y, string foreground, string background)
        {
            var pos = BackgroundFollow.Advance(origin, (x, y), control.Offset, control.Mode);
            Assert.Equal(new Vector((x >> 1) - 128, y - 3072), pos);
            var front = Coverage(game.World.ForegroundLayout, fg, (x, y));
            var back = Coverage(game.World.BackgroundLayout, bg, pos);
            Assert.Equal(foreground, Convert.ToHexString(SHA256.HashData(front)));
            Assert.Equal(background, Convert.ToHexString(SHA256.HashData(back)));
            if (x == 1688 && y == 3328)
            {
                // Halving the vertical displacement reproduces the gap.
                var old = Coverage(game.World.BackgroundLayout, bg, (716, 384));
                Assert.Equal(Enumerable.Range(63, 64), ClearRows(front, old));
            }
            if (y == 3584)
                Assert.Equal(Enumerable.Range(191, 33), ClearRows(front, back));
            else
                Assert.All(front.Zip(back, (f, b) => f | b), bits => Assert.Equal(255, bits));
        }

        // Original map masks from the stage $0D decompression and four
        // native tile descriptors per cell. No pixels are imported.
        Check(1688, 3328,
            "F4569921E5859A089F2B027AF1C492B09D717BA6F29EC530D34F36E66A937233",
            "90A37DD3D0036BEEEF371C1E272D67FFCC377AA6CDCE9495875CAE4F69695DA4");
        Check(1687, 3328,
            "70A0B9AC1B42BA55453937320939F283108585960C57E16A8DE346233A0BA1C5",
            "90A37DD3D0036BEEEF371C1E272D67FFCC377AA6CDCE9495875CAE4F69695DA4");
        Check(1689, 3328,
            "F0D89620A6665819EA541D4482FE03569A5874ACA8528BC369ACF283CCC9CBB3",
            "90A37DD3D0036BEEEF371C1E272D67FFCC377AA6CDCE9495875CAE4F69695DA4");
        Check(1688, 3326,
            "52E68F52BA6774731DA16B1D88BE47B2B4CB12E44F0E0B3249D3F37F588F7143",
            "4B097DB04FE90AAA8B1F3B3174B18BB7ACB8103FAC1810AD8FA663AE569A5E52");
        Check(1688, 3330,
            "228DD3A5F965DF2D02C53627C3129D4A618BE7CA2A4A3610B20B7500F9769A28",
            "5960E49503362B2757E3F7206CF6E33C2755453B2A41897D61082222E5A13EE4");

        // The lower room really does have 33 clear scanlines.
        for (int y = 3330; y <= 3584; y += 2)
            origin = BackgroundFollow.Advance(origin, (1688, y), control.Offset, control.Mode);
        for (int x = 1704; x < 1792; x += 16)
            origin = BackgroundFollow.Advance(origin, (x, 3584), control.Offset, control.Mode);
        Check(1792, 3584,
            "1AAE2DDA4016FEBD2765E64D20DD992319D388CC8A8690F1AE5F7984A4734DD3",
            "8EEE929CB144FC3D995551826CD1C2EEF03569D2C4DA1C2B3333EED345A523E3");
    }
}
