using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private HellCrusher BeginCrusherDefeat(int effects = 0)
    {
        var body = PrepareHellCrusher();
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        PrepareVictoroidEffects();
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < effects; i++) pool.Release(3000 + i, (0.25, 0.75));
        body.Health = 1;
        new GansekiMineAttack(OriginalGame.X3, 2) { Alive = true }.Hurt(body, 1);
        Assert.Equal(HellCrusher.Phase.Defeat, body.Action);
        return body;
    }

    [Fact]
    public void HellCrusherDefeatFreezesThenWaitsAndResumesTheStageOnRelease()
    {
        var crusher = BeginCrusherDefeat();
        var player = engine.Player;
        var cues = new List<byte>();
        engine.NativeSoundRequested += request => cues.Add(request.Command);
        var music = new List<(OriginalGame Game, byte Command)>();
        engine.NativeMusicRequested += (game, command) => music.Add((game, command));
        var advanceHost = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var fade = new NativeMusicFadeControl();
        Assert.False(player.InputLocked);
        var origin = crusher.Origin;
        for (int visit = 1; visit <= 674; visit++)
        {
            clock.SetValue(engine, (long)visit);
            advanceHost.Invoke(engine, null);
            StepGansekiCarrier(crusher);
            Assert.Equal(visit is >= 32 and <= 92, engine.FreezingSprites);
            Assert.Equal(visit is >= 32 and < 674, player.InputLocked);
            Assert.Equal(visit is >= 92 and < 674, crusher.ControlsPlayer(player));
            Assert.Equal(visit < 582, crusher.Visible);
            Assert.Equal(visit == 674, crusher.MarkedToRemove);
            Assert.Equal(origin, crusher.Origin);
            if (visit == 32) fade.Submit(0xF6, 3);
            if (visit is >= 32 and < 674)
            {
                var audio = Assert.IsAssignableFrom<IStageMusicEffect>(crusher);
                Assert.Equal(fade.Gain, audio.StageMusicGain);
                fade.Advance();
                audio.AdvanceAudioFrame();
                if (visit == 582) Assert.Equal(0, audio.StageMusicGain);
            }
            if (visit < 674) Assert.Empty(music);
            if (visit == 93) Assert.Empty(cues);
            if (visit == 581) Assert.Equal(43, cues.Count);
        }
        Assert.Equal(44, cues.Count);
        Assert.All(cues.Take(43), cue => Assert.True(cue is 0x23 or 0x26));
        Assert.Equal(0x29, cues[^1]);
        Assert.Equal((OriginalGame.X3, (byte)0x1F), Assert.Single(music));
        Assert.Equal(1, Assert.IsAssignableFrom<IStageMusicEffect>(crusher).StageMusicGain);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void HellCrusherDefeatRemovalReleasesOnlyItsOwnFreezeAndLock(bool replace, bool priorLock)
    {
        PrepareEventSpawning();
        var body = BeginCrusherDefeat();
        var player = engine.Player;
        player.InputLocked = priorLock;
        StepGansekiCarrier(body, 32);
        Assert.True(engine.FreezingSprites);
        Assert.True(player.InputLocked);
        if (replace) engine.FreezeSprites(60, player);
        body.Kill();
        FinishRemoval(body);
        Assert.Equal(priorLock, player.InputLocked);
        Assert.Equal(replace, engine.FreezingSprites);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 5)]
    [InlineData(2, 5)]
    public void HellCrusherDefeatAllocatesSmokeBeforeDrawingTheBurst(int free, int expectedDraws)
    {
        var body = BeginCrusherDefeat(free);
        engine.Player.AlignX3LogicClock(1);
        StepGansekiCarrier(body, 93);
        engine.Player.AlignX3LogicClock(0);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        StepGansekiCarrier(body);
        Assert.Equal(expectedDraws, draws);
        var smoke = engine.Entities.OfType<BossDefeatSmoke>().ToArray();
        Assert.Equal(free > 0 ? 1 : 0, smoke.Length);
        Assert.All(smoke, effect => Assert.True(effect.DriftRight));
        Assert.Equal(free > 1 ? 1 : 0, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
    }

    [Theory]
    [InlineData(92, 2, 6, 9, 2, 6, 9)]
    [InlineData(163, 31, 31, 31, 31, 31, 31)]
    [InlineData(339, 31, 31, 31, 0, 0, 0)]
    [InlineData(613, 2, 6, 9, 2, 6, 9)]
    public void HellCrusherDefeatAppliesTheRoomPaletteWithoutAnActiveStageBoss(
        int visit, int tr, int tg, int tb, int or, int og, int ob)
    {
        var body = BeginCrusherDefeat();
        StepGansekiCarrier(body, visit);
        Assert.Null(engine.Boss);
        using var front = new AnimationPalette("scene");
        using var actor = new AnimationPalette("actor");
        engine.ForegroundPalette = engine.BackgroundPalette = front;
        body.Palette = actor;
        static Color Rgb(int r, int g, int b) => new(r << 3, g << 3, b << 3, 255);
        var start = Rgb(2, 6, 9);
        Array.Fill(front.Pixels, start);
        Array.Fill(actor.Pixels, start);
        WithX3DefeatLighting(() =>
        {
            var scene = engine.RenderForegroundPalette ?? front;
            Assert.Equal(Rgb(tr, tg, tb), scene.GetColor(127));
            Assert.Equal(start, scene.GetColor(128));
            Assert.Equal(Rgb(or, og, ob), engine.WorldSpritePalette(body).GetColor(1));
            Assert.Same(actor, engine.WorldSpritePalette(new PaletteBank(3) { Palette = actor }));
        });
    }

    [Theory]
    [InlineData(false, 20)]
    [InlineData(true, 34)]
    public void HellCrusherDefeatHoldsTheExtendedDrillWithoutPlayerOrWeaponContacts(bool vertical, int launch)
    {
        var body = PrepareHellCrusher();
        var player = CreateX3ContactTarget();
        player.Origin = (64, vertical ? 70 : 135);
        var entrance = Assert.Single(engine.Entities.OfType<X3MovieShake>());
        while (entrance.CameraShakeActive) entrance.AdvancePulse();
        var shots = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        shots.Release(2000, Vector.NULL_VECTOR);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 12; i++) effects.Release(3000 + i, (0.25, 0.75));
        StepGansekiCarrier(body, 59 + launch);
        var drill = Assert.Single(engine.Entities.OfType<HellCrusherDrill>());
        Assert.Equal(vertical, drill.Vertical);
        drill.NotifySpawn();
        drill.PostSpawn();
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int visit = 1; visit <= 10; visit++)
        {
            clock.SetValue(engine, (long)visit);
            StepGansekiCarrier(drill);
            StepGansekiCarrier(body);
        }
        Assert.NotEmpty(engine.Entities.OfType<HellCrusherLink>());
        var position = drill.Origin;
        body.Health = 1;
        new GansekiMineAttack(OriginalGame.X3, 2) { Alive = true }.Hurt(body, 1);
        Assert.Equal(HellCrusher.Phase.Defeat, body.Action);
        player.Origin = position;
        player.Contacts.Clear();
        for (int visit = 11; visit <= 151; visit++)
        {
            clock.SetValue(engine, (long)visit);
            StepGansekiCarrier(drill);
            Assert.Empty(player.Contacts);
            Assert.Equal(position, drill.Origin);
            Assert.True(drill.Visible);
            Assert.False(drill.MarkedToRemove);
            Assert.False(drill.ReflectShots);
        }
    }
}
