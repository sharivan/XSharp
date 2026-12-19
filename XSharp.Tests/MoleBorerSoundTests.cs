using System.Reflection;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void MoleBorerHoldsTheFirstPoseWithoutFootstepsOutsideTheActivationBand()
    {
        Prepare(typeof(MoleBorer));
        Floor();
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        Target().Origin = new Vector(150, 132);
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        Vector origin = actor.Origin;
        for (int tick = 0; tick < 120; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            Assert.Empty(requests);
            Assert.Equal(origin, actor.Origin);
            Assert.Equal("Original", actor.CurrentAnimationName);
            Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
            Assert.Equal(MoleBorerPhase.Waiting, actor.Phase);
        }
        Assert.False(actor.UsesGenericController);
        Assert.False(actor.Landed);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MoleBorerMechanicalBreakDoesNotAppendGenericExplosion23(bool full)
    {
        var actor = new MoleBorer { Origin = new Vector(100, 100) };
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(sheet);
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        try
        {
            if (full)
                count.SetValue(engine.Entities, XSharp.Engine.Consts.MAX_ENTITIES);
            typeof(MoleBorer).GetMethod("OnExplode", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, null);
            var cue = Assert.Single(requests);
            Assert.Equal(0x21, cue.Command);
            Assert.Equal(XSharp.Engine.Content.OriginalGame.X1, cue.Game);
            if (full)
                Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            else
                Assert.Equal(ExplosionEffectSound.ENEMY_DIE_3, Assert.Single(engine.Entities.OfType<ExplosionEffect>()).EffectSound);
        }
        finally { count.SetValue(engine.Entities, previous); }
    }
}

public sealed class MoleBorerAnimationTests
{
    [Fact]
    public void NativeWalkingScriptHoldsFrameThreeForFiveUpdatesButEntersItOncePerThirty()
    {
        var data = MoleBorer.Data.Art.OriginalAnimation;
        var animation = new NativeSpriteAnimation();
        animation.Set(data.Table, 0, data.Read);
        var entries = new List<int>();
        var held = new List<int>();
        for (int tick = 1; tick <= 65; tick++)
        {
            bool entered = animation.Remaining == 1;
            animation.Advance(data.Table & 0xFF0000, data.Read);
            if (animation.Frame == 3)
            {
                held.Add(tick);
                if (entered)
                    entries.Add(tick);
            }
        }
        Assert.Equal(new[] { 15, 45 }, entries);
        Assert.Equal(Enumerable.Range(15, 5).Concat(Enumerable.Range(45, 5)), held);
    }
}
