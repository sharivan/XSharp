using Moq;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DefeatArtBindingTests
{
    internal static void CheckBlueBursts(BaseEngine host, bool foreground = false)
    {
        var bursts = host.Entities.OfType<BossDefeatExplosion>().Where(b => b.Alive && b.Visible).ToList();
        Assert.NotEmpty(bursts);
        Assert.All(bursts, b => Assert.Equal(foreground ? 1 : host.Player.Layer, b.Layer));
        Assert.All(host.Entities.OfType<BossDefeatSmoke>().Where(s => s.Alive),
            s => Assert.Equal(host.Player.Layer, s.Layer));

        // Check the palette sent with the burst texture, not just the loaded bank.
        var sequence = host.GetSpriteSheetByName(host.CurrentGame + "DefeatEffects").GetFrameSequence("Explosion");
        var textures = Enumerable.Range(0, sequence.Count).Select(i => sequence[i].Texture).ToHashSet();
        var calls = Mock.Get(host).Invocations.Where(call => call.Method.Name == nameof(BaseEngine.RenderSprite)
            && call.Arguments[0] is ITexture image && textures.Contains(image)).ToList();
        Assert.NotEmpty(calls);
        foreach (var call in calls)
        {
            var palette = Assert.IsAssignableFrom<Palette>(call.Arguments[1]);
            Assert.Equal(new Color(152, 232, 248, 255), palette.GetColor(2)); // $7FB3
            Assert.Equal(new Color(16, 24, 248, 255), palette.GetColor(6)); // $7C62
        }
    }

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
