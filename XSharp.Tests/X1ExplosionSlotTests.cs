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
    private void PrepareExplosionSlotFixture(int occupied = 0)
    {
        Prepare(typeof(XSharp.Enemies.X1.SkyClaw));
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(sheet);
        for (int i = 0; i < occupied; i++)
        {
            var part = engine.Entities.Create<XSharp.Enemies.X1.SkyClawFragment>(new { NativeSlot = i, Origin = new Vector(100, 100) });
            part.Target.Spawn();
        }
    }

    [Fact]
    public void X1SharedExplosionReservesItsPendingSlotAndReleasesItOnRemoval()
    {
        PrepareExplosionSlotFixture(); engine.UseOriginalObjectSlots = true;
        var effect = engine.CreateExplosionEffect((100, 100), ExplosionEffectSound.NONE, OriginalGame.X1).Target;
        Assert.Equal(0, Assert.IsAssignableFrom<IX1SmallPoolEffect>(effect).NativeSlot);
        Assert.True(effect.Spawning);
        Assert.Equal(1, engine.FindFreeX1SmallEffectSlot(31));
        effect.CreateResources(); effect.NotifySpawn(); effect.PostSpawn();
        Assert.Equal(1, engine.FindFreeX1SmallEffectSlot(31));
        effect.Kill();
        Assert.Equal(0, engine.FindFreeX1SmallEffectSlot(31));
        var replacement = engine.CreateExplosionEffect((120, 100), ExplosionEffectSound.NONE, OriginalGame.X1).Target;
        Assert.Equal(0, Assert.IsAssignableFrom<IX1SmallPoolEffect>(replacement).NativeSlot);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OnlyNativeSlotModeLimitsCommonX1ExplosionsToThirtyOne(bool nativeSlots)
    {
        PrepareExplosionSlotFixture(31); engine.UseOriginalObjectSlots = nativeSlots;
        var effect = engine.CreateExplosionEffect((100, 100), ExplosionEffectSound.NONE, OriginalGame.X1);
        if (nativeSlots) Assert.Null(effect);
        else Assert.Equal(31, Assert.IsAssignableFrom<IX1SmallPoolEffect>(effect.Target).NativeSlot);
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void OtherGameExplosionsDoNotOccupyTheX1SmallPool(OriginalGame source)
    {
        PrepareExplosionSlotFixture(31); engine.UseOriginalObjectSlots = true;
        var effect = engine.CreateExplosionEffect((100, 100), ExplosionEffectSound.NONE, source);
        Assert.NotNull(effect);
        Assert.False(effect.Target is IX1SmallPoolEffect);
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void X1CommonExplosionUsesItsSourcePoolInOtherGames(OriginalGame stage)
    {
        PrepareExplosionSlotFixture(); engine.UseOriginalObjectSlots = true;
        var boundary = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        boundary.SetupGet(r => r.Type).Returns((byte)stage); Set("mmx", boundary.Object);
        var effect = engine.CreateExplosionEffect((100, 100), ExplosionEffectSound.NONE, OriginalGame.X1);
        Assert.Equal(stage, engine.CurrentGame);
        Assert.Equal(0, Assert.IsAssignableFrom<IX1SmallPoolEffect>(effect.Target).NativeSlot);
    }

    [Fact]
    public void X1SharedExplosionStillQueuesItsCueWhenTheSmallPoolIsFull()
    {
        PrepareExplosionSlotFixture(31); engine.UseOriginalObjectSlots = true;
        var actor = new XSharp.Enemies.X1.Amenhopper { Origin = (100, 100) };
        var requests = new List<NativeSoundRequest>(); engine.NativeSoundRequested += requests.Add;
        typeof(Enemy).GetMethod("OnExplode", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, null);
        Assert.Equal(0x23, Assert.Single(requests).Command);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        Assert.Null(engine.FindFreeX1SmallEffectSlot(31));
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void MegaTortoiseDeferredRegularBlastDoesNotUseTheSmallPool(OriginalGame stage)
    {
        PrepareExplosionSlotFixture(31); engine.UseOriginalObjectSlots = true;
        var boundary = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        boundary.SetupGet(r => r.Type).Returns((byte)stage); Set("mmx", boundary.Object);
        var bomb = new XSharp.Engine.Entities.Enemies.MegaTortoise.MegaTortoiseBomb { Origin = (100, 100) };
        typeof(XSharp.Engine.Entities.Enemies.MegaTortoise.MegaTortoiseBomb)
            .GetMethod("OnStartExploding", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(bomb, [null, null]);
        var effect = Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        Assert.Equal(OriginalGame.X1, effect.NativeSoundGame);
        Assert.False(effect is IX1SmallPoolEffect);
        Assert.True(effect.UseX1NativeSoundBounds);
    }
}
