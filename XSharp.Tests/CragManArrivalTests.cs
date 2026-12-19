using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using Xunit;
using CragMan = XSharp.Enemies.X1.CragMan;
using HitResponse = XSharp.Engine.Entities.Enemies.HitResponse;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4)]
    public void CragManShotShattersWithoutDroppingItemsOrSkippingRandomDraws(int freeSlots)
    {
        Prepare(typeof(CragMan));
        var rockType = typeof(CragMan).Assembly.GetType("XSharp.Enemies.X1.CragManRock")!;
        var fragmentType = typeof(CragMan).Assembly.GetType("XSharp.Enemies.X1.CragManRockFragment")!;
        var precache = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { rockType, fragmentType })
            precache[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };

        var crag = Spawn(typeof(CragMan));
        typeof(CragMan).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(crag, [crag.Origin + (64, 0)]);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), enemy => enemy != crag);
        shot.NotifySpawn();
        shot.PostSpawn();

        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int savedCount = engine.Entities.Count;
        try
        {
            count.SetValue(engine.Entities, Consts.MAX_ENTITIES - 8 - freeSlots);
            shot.Break();
            shot.Break();
            Assert.True(shot.MarkedToRemove);
            Assert.Equal(8, draws);
            Assert.Empty(requests);
        }
        finally
        {
            count.SetValue(engine.Entities, savedCount + freeSlots);
        }

        var fragments = engine.Entities.OfType<SpriteEffect>().ToArray();
        Assert.Equal(freeSlots, fragments.Length);
        for (int i = 0; i < fragments.Length; i++)
        {
            var fragment = fragments[i];
            fragment.NotifySpawn();
            fragment.PostSpawn();
            Assert.Equal(new[] { 24, 25, 25, 26 }[i], fragment.CurrentAnimation.CurrentFrame);
            Assert.Equal(i % 2 == 0, fragment.Velocity.X < 0);
            Assert.False(fragment.CheckTouchingEntities);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CragManUsesTheReloadGateAndThrowsOnlyAfterReceivingTheFallingRock(bool saturated)
    {
        Prepare(typeof(CragMan));
        Floor();
        Target();
        var rockType = typeof(CragMan).Assembly.GetType("XSharp.Enemies.X1.CragManRock")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[rockType.AssemblyQualifiedName!] =
            new PrecacheAction(rockType) { Called = true };
        var crag = (CragMan) Spawn(typeof(CragMan));
        crag.KillOnOffscreen = false;

        void Tick(ContentEnemy enemy)
        {
            enemy.PreThink();
            enemy.DoFrame();
            enemy.PostThink();
        }
        IEnumerable<ContentEnemy> Rocks() => engine.Entities.OfType<ContentEnemy>().Where(enemy => enemy != crag);

        for (int i = 0; i < 80 && !crag.Landed; i++)
            Tick(crag);
        Assert.True(crag.Landed);
        Assert.Equal("Idle", crag.CurrentAnimationName);
        engine.RNG.UpdateSeed(0x0109); // Next value is 0x030C, which passes the gate.
        for (int i = 1; i < 30; i++)
            Tick(crag);
        Assert.Empty(Rocks());
        Assert.Equal(0x0109, engine.RNG.Value);

        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int savedCount = engine.Entities.Count;
        try
        {
            if (saturated)
                count.SetValue(engine.Entities, Consts.MAX_ENTITIES - 8);
            Tick(crag);
        }
        finally
        {
            if (saturated)
                count.SetValue(engine.Entities, savedCount);
        }
        Assert.Equal(0x030C, engine.RNG.Value);
        if (saturated)
        {
            Assert.Empty(Rocks());
            Assert.Equal("Idle", crag.CurrentAnimationName);
            return;
        }

        var incoming = Assert.Single(Rocks());
        Assert.Equal((ushort) 0, incoming.Subtype);
        Assert.Equal(crag.Origin.X.Floor(), incoming.Origin.X);
        Assert.Equal(engine.Camera.Top.Floor() + 8, incoming.Origin.Y);

        // The parent can run before the queued spawn is finalized.
        Tick(crag);
        incoming.NotifySpawn();
        incoming.PostSpawn();
        incoming.KillOnOffscreen = false;
        var initialHeight = incoming.Origin.Y;
        Tick(incoming);
        Assert.Equal(initialHeight + (FixedSingle) 0.25, incoming.Origin.Y);
        for (int i = 0; i < 80 && !incoming.MarkedToRemove; i++)
        {
            Tick(crag);
            Tick(incoming);
        }
        Assert.True(incoming.MarkedToRemove);
        Assert.Equal(HitResponse.ACCEPT, crag.HitResponse);
        for (int i = 1; i < 37; i++)
            Tick(crag);
        Assert.Single(Rocks());
        Tick(crag);
        var shot = Assert.Single(Rocks(), enemy => enemy.Subtype == 0x17);
        Assert.Equal(crag.PixelOrigin + (22, -8), shot.Origin); // $83:DA68 copies the integer words.

        for (int i = 0; i < 26; i++)
            Tick(crag);
        Assert.Single(Rocks(), enemy => enemy.Subtype == 0x17);
        Assert.Equal(HitResponse.REFLECT, crag.HitResponse);
    }

    [Fact]
    public void CragManFallsOnlyInsideItsTriggerAndSoundsOnTheFirstLanding()
    {
        Prepare(typeof(CragMan));
        Floor();
        var player = Target();
        var crag = (CragMan) Spawn(typeof(CragMan));
        crag.KillOnOffscreen = false;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var start = crag.Origin;

        void Tick()
        {
            crag.PreThink();
            crag.DoFrame();
            crag.PostThink();
        }

        player.Origin = start + (80, 115);
        for (int i = 0; i < 15; i++)
            Tick();
        Assert.Equal(start, crag.Origin);
        Assert.Empty(requests);

        player.Origin = start + (79, 115);
        Tick();
        Assert.Equal(start, crag.Origin);
        Tick();
        Assert.True(crag.Origin.Y > start.Y);
        Assert.Empty(requests);
        for (int i = 0; i < 60 && requests.Count == 0; i++)
            Tick();

        var cue = Assert.Single(requests);
        Assert.Equal(OriginalGame.X1, cue.Game);
        Assert.Equal(0x20, cue.Command);
        Assert.Equal("Crag Man first landing", cue.Action);
        Assert.True(crag.Velocity.Y < 0);
        Assert.True(crag.Hitbox.Bottom <= (FixedSingle) 192);

        var impact = crag.Origin;
        Tick();
        Assert.True(crag.Origin.Y < impact.Y);
        player.Origin = (400, 192);
        for (int i = 0; i < 40; i++)
            Tick();
        Assert.Single(requests);
        Assert.True(crag.Landed);
        Assert.Equal("Idle", crag.CurrentAnimationName);
    }
}
