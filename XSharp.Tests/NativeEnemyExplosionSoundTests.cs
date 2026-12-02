using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(OriginalGame.X2, false)]
    [InlineData(OriginalGame.X3, false)]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, true)]
    public void MegaTortoiseBombRetainsX1DeferredExplosionIdentityInOtherGames(OriginalGame stage, bool full)
    {
        var romBoundary = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        romBoundary.SetupGet(r => r.Type).Returns((byte) stage);
        Set("mmx", romBoundary.Object);
        Assert.Equal(stage, engine.CurrentGame);
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(sheet);
        var bomb = new XSharp.Engine.Entities.Enemies.MegaTortoise.MegaTortoiseBomb { Origin = new Vector(100, 100) };
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            if (full)
                count.SetValue(engine.Entities, Consts.MAX_ENTITIES);
            typeof(XSharp.Engine.Entities.Enemies.MegaTortoise.MegaTortoiseBomb)
                .GetMethod("OnStartExploding", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(bomb, [null, null]);
            // Native actor 4A owns this cue at its next initialization; do not move it to the bomb callback.
            Assert.Empty(requests);
            if (full)
                Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            else
            {
                var effect = Assert.Single(engine.Entities.OfType<ExplosionEffect>());
                Assert.Equal(OriginalGame.X1, effect.NativeSoundGame);
                Assert.True(effect.UseX1NativeSoundBounds);
                Assert.Equal(ExplosionEffectSound.ENEMY_DIE_1, effect.EffectSound);
                Assert.True(effect.Spawning);
            }
            Assert.Equal(XSharp.Engine.Entities.Enemies.MegaTortoise.MegaTortoise.BOMB_EXPLOSION_DAMAGE, bomb.ContactDamage);
        }
        finally { count.SetValue(engine.Entities, previous); }
    }

    [Theory]
    [InlineData(-65, 0, false)]
    [InlineData(-64, 0, true)]
    [InlineData(319, 0, true)]
    [InlineData(320, 0, false)]
    [InlineData(0, -65, false)]
    [InlineData(0, -64, true)]
    [InlineData(0, 287, true)]
    [InlineData(0, 288, false)]
    [InlineData(65472, 0, true)]
    [InlineData(65856, 0, false)]
    public void X1DeferredExplosionUsesTheNativeUnsignedCameraMargin(int x, int y, bool audible)
    {
        Assert.Equal(audible, ExplosionEffect.InsideX1SoundBounds(new Vector(x + 500, y + 1000), new Vector(500, 1000)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ArmorSoldierFinalExplosionAlsoQueuesBeforeItsNativeVisual(bool full)
    {
        Prepare(typeof(XSharp.Enemies.X1.ArmorSoldierExplosion));
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(XSharp.Enemies.X1.ArmorSoldierExplosion).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(XSharp.Enemies.X1.ArmorSoldierExplosion)) { Called = true };
        var soldier = new XSharp.Enemies.X1.ArmorSoldier { Origin = new Vector(100, 100) };
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        var requests = new List<NativeSoundRequest>();
        int visualsAtRequest = -1;
        engine.NativeSoundRequested += r => { requests.Add(r); visualsAtRequest = engine.Entities.OfType<XSharp.Enemies.X1.ArmorSoldierExplosion>().Count(); };
        try
        {
            if (full)
                count.SetValue(engine.Entities, XSharp.Engine.Consts.MAX_ENTITIES);
            typeof(XSharp.Enemies.X1.ArmorSoldier).GetMethod("OnExplode", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(soldier, null);
            var request = Assert.Single(requests);
            Assert.Equal(OriginalGame.X1, request.Game);
            Assert.Equal(0x23, request.Command);
            Assert.Equal(0, visualsAtRequest);
            if (full)
                Assert.Empty(engine.Entities.OfType<XSharp.Enemies.X1.ArmorSoldierExplosion>());
            else
            {
                var visual = Assert.Single(engine.Entities.OfType<XSharp.Enemies.X1.ArmorSoldierExplosion>());
                Assert.True(visual.PlayExplosionSound);
                Assert.True((bool) visual.GetType().GetField("soundAlreadyRequested", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(visual)!);
            }
        }
        finally { count.SetValue(engine.Entities, previous); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NativeX2DispatcherQueuesBeforeItsSmallPoolAllocationEvenWhenNoSlotRemains(bool full)
    {
        foreach (var type in new[] { typeof(SnesObjectPoolController), typeof(XSharp.Enemies.X2.X2EnemyExplosion) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var sheet = new MemorySheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 9; i++)
            sequence.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["X2 Enemy Explosion"] = sheets.Count;
        sheets.Add(sheet);
        var controller = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        var pool = new XSharp.Engine.Parity.ContentObjectSlotPool(0x1818, 32, 40, true);
        typeof(SnesObjectPoolController).GetField("pool", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(controller, pool);
        if (full)
            for (int i = 0; i < 40; i++)
                Assert.True(pool.TryAllocate(10000 + i, out _));
        var requests = new List<NativeSoundRequest>();
        int visualsAtRequest = -1;
        engine.NativeSoundRequested += r => { requests.Add(r); visualsAtRequest = engine.Entities.OfType<XSharp.Enemies.X2.X2EnemyExplosion>().Count(); };
        typeof(XSharp.Enemies.X2.X2ActorDispatcher).GetMethod("SpawnExplosion", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(new XSharp.Enemies.X2.X2ActorDispatcher(), [new Vector(100.5, 100.75)]);
        var request = Assert.Single(requests);
        Assert.Equal(OriginalGame.X2, request.Game);
        Assert.Equal(0x23, request.Command);
        Assert.Equal(0, visualsAtRequest);
        if (full)
            Assert.Empty(engine.Entities.OfType<XSharp.Enemies.X2.X2EnemyExplosion>());
        else
        {
            var visual = Assert.Single(engine.Entities.OfType<XSharp.Enemies.X2.X2EnemyExplosion>());
            Assert.Equal(new Vector(100, 100), visual.Origin);
            Assert.Equal(0x1818, visual.NativeSlotAddress);
            Assert.True((bool) visual.GetType().GetField("soundAlreadyRequested", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(visual)!);
        }
    }

    [Theory]
    [InlineData(typeof(XSharp.Enemies.X1.Amenhopper), OriginalGame.X1, false)]
    [InlineData(typeof(XSharp.Enemies.X2.CannonDriver), OriginalGame.X2, false)]
    [InlineData(typeof(XSharp.Enemies.X3.HeadGunner), OriginalGame.X3, false)]
    [InlineData(typeof(XSharp.Enemies.X1.Amenhopper), OriginalGame.X1, true)]
    [InlineData(typeof(XSharp.Enemies.X2.CannonDriver), OriginalGame.X2, true)]
    [InlineData(typeof(XSharp.Enemies.X3.HeadGunner), OriginalGame.X3, true)]
    public void NativeEnemyExplosionQueuesBeforeItsVisualAttemptAndSurvivesAFullPool(Type type, OriginalGame game, bool full)
    {
        var actor = (Enemy) Activator.CreateInstance(type)!;
        actor.Origin = (100, 100);
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(sheet);
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        var requests = new List<NativeSoundRequest>();
        int visualsAtRequest = -1;
        engine.NativeSoundRequested += r => { requests.Add(r); visualsAtRequest = engine.Entities.OfType<ExplosionEffect>().Count(); };
        try
        {
            if (full)
                count.SetValue(engine.Entities, XSharp.Engine.Consts.MAX_ENTITIES);
            typeof(Enemy).GetMethod("OnExplode", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, null);
            var request = Assert.Single(requests);
            Assert.Equal(game, request.Game);
            Assert.Equal(0x23, request.Command);
            Assert.Equal("Enemy explosion", request.Action);
            Assert.Equal(type.FullName, request.Source);
            Assert.Equal(0, visualsAtRequest);
            if (full)
                Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            else
            {
                var effect = Assert.Single(engine.Entities.OfType<ExplosionEffect>());
                Assert.Equal(new Vector(100, 100), effect.Origin);
                Assert.Null(effect.NativeSoundGame); // deferred spawn cannot request 23 again
                Assert.Equal(ExplosionEffectSound.ENEMY_DIE_1, effect.EffectSound); // prepared missing-native fallback
            }
        }
        finally { count.SetValue(engine.Entities, previous); }
    }
}
