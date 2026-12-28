using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DefeatArtBindingTests
{
    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void RoomEffectsBindBothIndexedGroupsAfterPrecache(OriginalGame game)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var host = stage.Game;
        if (game == OriginalGame.X3) stage.LoadX3(7, 0);
        else stage.LoadX2(8, 0);
        string name = game + "DefeatEffects";
        Assert.Equal(game, host.CurrentGame);
        var sheet = host.GetSpriteSheetByName(name);
        var palette = host.GetPaletteByName(name);
        Assert.NotNull(sheet);
        Assert.NotNull(palette);
        Assert.Equal(2, sheet.FrameSequenceCount);
        Assert.Null(sheet.CurrentTexture);
        Check(host.Entities.Create<BossDefeatExplosion>().Target, "Explosion", 22);
        Check(host.Entities.Create<BossDefeatSmoke>().Target, "Smoke", 24);

        void Check(Sprite effect, string group, int duration)
        {
            effect.Origin = host.Camera.Origin;
            effect.Spawn();
            effect.NotifySpawn();
            effect.PostSpawn();
            Assert.Same(sheet, effect.SpriteSheet);
            Assert.Same(palette, effect.Palette);
            Assert.Equal(group, effect.CurrentAnimationName);
            Assert.Equal(0, effect.CurrentAnimation.CurrentFrame);
            var sequence = sheet.GetFrameSequence(effect.CurrentAnimation.FrameSequenceName);
            Assert.Equal(duration, sequence.Count);
            for (int i = 0; i < duration; i++)
            {
                var frame = sequence[i];
                var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(frame.Texture);
                Assert.Equal(Format.L8, texture.Format);
                Assert.Contains(texture.Bytes, value => value is > 0 and < 16);
            }
        }
    }
}
