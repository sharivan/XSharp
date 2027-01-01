using System;
using System.Security.Cryptography;
using Xunit;
using Texture = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2HeartTankArtTests
{
    [Fact]
    public void StageHeartMatchesAllFourAssembliesWithoutChangingTheSharedFrames()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(3, 1);
        var sheet = stage.Game.GetSpriteSheetByName("X Weapons");
        var common = sheet.GetFrameSequence("HeartTank");
        var images = sheet.GetFrameSequence("X2/HeartTank");
        Assert.NotNull(images);
        Assert.Equal(44, images.Count);
        Assert.Equal(common.Count, images.Count);
        // $38 images 0..3 in slot coordinates, x = -8..7, y = -8..8.
        string[] hashes =
        [
            "7BA97C68E15CFFCD228766715AE79EE60A0A73CEA0857C8EA5EE02776F7FB3F2",
            "F70AB5708F1BF4D1F874130715993437BE8F2AE0CCFFDCCFA6B875DF54FB2C87",
            "43E00758E33245D5176FB0A34905B055BDE87DD96CA4889A33E8D3F4AEF76D44",
            "D427676F83AEC86B298D3E58F9BA123A156A817111CD16E6EE9AFA970B31DCDF"
        ];
        for (int i = 0; i < images.Count; ++i)
        {
            var frame = images[i];
            Assert.Same(images[i / 11 * 11], frame);
            Assert.Equal(common[i].Hitbox, frame.Hitbox);
            Assert.NotSame(common[i].Texture, frame.Texture);
            if (i % 11 != 0) continue;
            var texture = Assert.IsType<Texture>(frame.Texture);
            var pixels = new byte[16 * 17 * 4];
            int left = 8 + frame.BoundingBox.Mins.X.Floor();
            int top = 8 + 8 + frame.BoundingBox.Mins.Y.Floor(); // placed item offset
            for (int y = 0; y < texture.Height; y++)
                for (int x = 0; x < texture.Width; x++)
                {
                    int offset = y * texture.Pitch + x * 4;
                    if (texture.Bytes[offset + 3] != 0)
                        Buffer.BlockCopy(texture.Bytes, offset, pixels, ((top + y) * 16 + left + x) * 4, 4);
                }
            Assert.Equal(hashes[i / 11], Convert.ToHexString(SHA256.HashData(pixels)));
        }
    }
}
