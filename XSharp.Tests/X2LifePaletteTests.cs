using System.Security.Cryptography;
using Xunit;
using Texture = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2LifePaletteTests
{
    [Fact]
    public void X2LifeRetainsBothWhiteIndicesAtTheOriginalSpritePivot()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(3, 1);
        var sheet = stage.Game.GetSpriteSheetByName("X Weapons");
        var common = sheet.GetFrameSequence("LifeUp");
        var indexed = sheet.GetFrameSequence("X2/LifeUp");
        Assert.Equal(8, common.Count);
        Assert.Equal(common.Count, indexed.Count);
        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        for (int i = 0; i < indexed.Count; i++)
        {
            var frame = indexed[i];
            Assert.Same(indexed[i < 4 ? 0 : 4], frame);
            Assert.NotSame(common[i], frame);
            Assert.Equal(common[i].BoundingBox, frame.BoundingBox);
            Assert.Equal(common[i].Hitbox, frame.Hitbox);
            if (i != 0 && i != 4) continue;
            var texture = Assert.IsType<Texture>(frame.Texture);
            Assert.Equal((16, 16), (texture.Width, texture.Height));
            for (int y = 0; y < 16; y++)
                digest.AppendData(texture.Bytes, y * texture.Pitch, 16);
        }

        // Original sheet $11, images 0 and 1, read as palette indices.
        Assert.Equal("3D9D42C50DFECD33EE8A785AA99B8DE08ED1A6239830C595684C3D9A63889EE6",
            Convert.ToHexString(digest.GetHashAndReset()));
    }
}
