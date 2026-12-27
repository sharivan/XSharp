using System.IO.Compression;
using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // A distinct, empty handle for each authored cell lets the test observe
    // which frame reached RenderSprite without a rendering device.
    private sealed class PenguinBattleSheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var handle = Mock.Of<ITexture>(t => t.Width == 8 && t.Height == 8);
            var frame = CreateFrame(frames.Count, box, hitbox, handle, true);
            frames.Add(frame);
            return frame;
        }
    }

    [Fact]
    public void PenguinBattleTransferHoldsTheLastSubmittedPoseWhileTheSlotLoadsIdle()
    {
        using var source = new GZipStream(File.OpenRead(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int i = 0; i <= 539; ++i)
            source.ReadExactly(ram);
        var priorObjects = ram.AsSpan(0x0700, 544).ToArray();
        Assert.Equal(0x2A, ram[0x0E68 + 0x17] & 127);

        var (boss, _, dispatch) = PreparePenguinBattle();
        using var sheet = new PenguinBattleSheet();
        ChillPenguin.ConfigureBodyAnimations(sheet);
        boss.SpriteSheet = sheet;
        boss.SetAnimationNames("Introducing", "Idle");
        boss.CreateResources();
        var row = sheet.GetFrameSequence("Introducing");
        boss.SetCurrentAnimationByName("Introducing", row.LoopFromFrame);
        var prior = row[row.LoopFromFrame].Texture;
        var idle = sheet.GetFrameSequence("Idle")[0].Texture;
        Assert.NotSame(prior, idle);
        var advance = typeof(BaseEngine).GetMethod("AdvanceX1Transfer", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Func<bool>>(engine);

        for (int i = 540; i <= 546; ++i)
        {
            source.ReadExactly(ram);
            bool held = ram.AsSpan(0x0700, 544).SequenceEqual(priorObjects);
            Assert.Equal(i < 546, held);
            Assert.Equal(0x80, ram[0x0E68 + 0x17]);
            if (i == 540)
                dispatch();
            else
                Assert.Equal(!held, advance());

            Assert.True(boss.Visible);
            Assert.Equal("Idle", boss.CurrentAnimationName);
            Assert.Equal(0, boss.CurrentAnimation.CurrentFrame);
            var calls = Mock.Get(engine).Invocations;
            calls.Clear();
            boss.Render(null!);
            boss.Render(null!);
            var draws = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            Assert.Equal(2, draws.Length);
            Assert.All(draws, draw => Assert.Same(held ? prior : idle, draw.Arguments[0]));
            Assert.Equal("Idle", boss.CurrentAnimationName);
            Assert.Equal(0, boss.CurrentAnimation.CurrentFrame);
            Assert.Equal(held, engine.AwaitingMusicReturn(boss));
        }
    }
}
