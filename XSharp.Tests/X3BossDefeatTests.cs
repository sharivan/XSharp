using System.Reflection;

using Moq;
using Moq.Protected;

using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class X3DefeatProbe : Boss
    {
        public override OriginalGame SoundGame => OriginalGame.X3;
        protected override void OnCreate() { }
        public void Tick() => base.OnThink();
        protected override void PlayExplosionLoop() => throw new InvalidOperationException("Unexpected X1 loop.");
        protected override void PlayExplosionEnd() => throw new InvalidOperationException("Unexpected X1 ending.");
    }

    private sealed class X3DefeatSourceFactAttribute : FactAttribute
    {
        public X3DefeatSourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the reviewed X3 source.";
        }
    }

    [X3DefeatSourceFact]
    public void X3BossDefeatDispatchAndEffectsMatchTheUsaRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        foreach (int site in new[] { 0x03D5A3, 0x13E39A, 0x13E9B7, 0x13F0AE, 0x3FEB02, 0x03CD87, 0x13F7A8 })
        {
            Assert.Equal(site is 0x03CD87 or 0x13F7A8 ? 0x22 : 0x5C, rom.Number(site));
            Assert.Equal(0x02E0BA, rom.Number(site + 1, 3));
            Assert.Equal(0x02E0E6, rom.Number(site + (site == 0x13F7A8 ? 9 : 5), 3));
        }
        Assert.Equal(60, rom.Number(0x02E0CC));
        Assert.Equal(70, rom.Number(0x13F7AD));
        foreach (int site in new[] { 0x02E0EE, 0x39A136, 0x13CD00, 0x3CBC04, 0x059257, 0x0793B0, 0x3CC933, 0x05A978 })
            Assert.Equal(0x3FE1C9, rom.Number(site + 1, 3));
        foreach (int site in new[] { 0x058FD1, 0x05A584, 0x05ACB5, 0x07916C, 0x13C83E, 0x3CC67E })
            Assert.Equal(Convert.FromHexString("A001A9F6226D8500"), rom.Read(site, 8));

        Assert.Equal(Convert.FromHexString("D9E109E268E2"), rom.Read(0x3FE1D3, 6));
        Assert.Equal(0x3FE28E, rom.Number(0x3FE1E6, 3));
        Assert.Equal(Convert.FromHexString("A9F6A003226D8500A93C"), rom.Read(0x3FE1E9, 10));
        Assert.Equal(0x3FE2BA, rom.Number(0x3FE1FF, 3));
        Assert.Equal(Convert.FromHexString("A996EBA9F6A22022AF8100"), rom.Read(0x3FE214, 11));
        Assert.Equal(1, rom.Number(0x3FE224));
        Assert.Equal(5, rom.Number(0x3FE22E));
        Assert.Equal(0x29, rom.Number(0x3FE244));
        Assert.Equal(3, rom.Number(0x3FE24A));
        Assert.Equal(60, rom.Number(0x3FE25E));
        Assert.Equal(0xFF, rom.Number(0x3FE28A));
        Assert.Equal(3, rom.Number(0x3FE300));
        Assert.Equal(0x02D859, rom.Number(0x3FE304, 3));
        Assert.Equal(0x07FE09, rom.Number(0x3FE34F, 3));
        Assert.Equal(0x07FE19, rom.Number(0x3FE390, 3));
        Assert.Equal(0x23, rom.Number(0x07FE0F));
        Assert.Equal(0x26, rom.Number(0x07FE13));
        Assert.Equal(0x01F31C, rom.Number(rom.Number(0x00F52B, 2) + 1, 3));
        Assert.Equal(0x01F4DE, rom.Number(rom.Number(0x00F539, 2) + 1, 3));
        int[] intervals = [16, 14, 12, 10, 10];
        int[] offsets = [-7, -15, -23, -31, -31];
        int[] masks = [15, 31, 47, 63, 63];
        for (int i = 0; i < intervals.Length; i++)
        {
            Assert.Equal(intervals[i], rom.Number(0x06B7C1 + i));
            Assert.Equal(offsets[i], (short)rom.Number(0x06B799 + 4 * i, 2));
            Assert.Equal(masks[i], rom.Number(0x06B79B + 4 * i, 2));
        }
    }

    private X3DefeatProbe PrepareX3DefeatProbe()
    {
        var type = typeof(X3DefeatProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var boss = engine.Entities.Create<X3DefeatProbe>().Target;
        Set("boss", engine.Entities.GetReferenceTo<Boss>(boss.Index));
        return boss;
    }

    [Theory]
    [InlineData(typeof(BlastHornet), 0, 642)]
    [InlineData(typeof(BlizzardBuffalo), 61, 704)]
    [InlineData(typeof(GravityBeetle), 71, 714)]
    [InlineData(typeof(ToxicSeahorse), 62, 705)]
    [InlineData(typeof(VoltCatfish), 62, 705)]
    [InlineData(typeof(CrushCrawfish), 62, 705)]
    [InlineData(typeof(TunnelRhino), 62, 705)]
    [InlineData(typeof(NeonTiger), 62, 705)]
    [InlineData(typeof(PressDisposer), 32, 675)]
    [InlineData(typeof(VoltKurageil), 32, 675)]
    [InlineData(typeof(Godkarmachine), 33, 613)]
    [InlineData(typeof(BitOfficer), 1, 673)]
    [InlineData(typeof(ByteOfficer), 1, 673)]
    [InlineData(typeof(VileMkII), 2, 674)]
    public void X3BossDefeatKeepsEachCallersWaitAndRelease(Type type, int worker, int exit)
    {
        var boss = (Boss)Activator.CreateInstance(type)!;
        Assert.True(boss.UsesX3Defeat);
        Assert.Equal(worker, boss.X3Defeat.WorkerVisit);
        Assert.Equal(worker + 61, boss.X3Defeat.PaletteVisit);
        Assert.Equal(worker + 550, boss.X3Defeat.HideVisit);
        Assert.Equal(worker + 642, boss.X3Defeat.DoneVisit);
        Assert.Equal(exit, boss.X3Defeat.ExitVisit);
        if (boss is VileMkII vile)
        {
            typeof(VileMkII).GetProperty(nameof(VileMkII.Control))!.SetValue(vile, VileMkIIControl.InFortress());
            Assert.Equal(644, boss.X3Defeat.ExitVisit); // controller times its own remaining 30
        }
    }

    [Theory]
    [InlineData("X3.Bit", false)]
    [InlineData("X3.Byte", false)]
    [InlineData("X3.Godkarmachine", false)]
    [InlineData("X3.VoltKurageil", true)]
    public void X3BossDefeatKeepsBackgroundPagesWhiteWhileObjectsDarken(string sheet, bool page)
    {
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        Get<Dictionary<string, int>>("precachedPalettesByName")[sheet] = 0;
        Boss Create<T>() where T : Boss, new()
        {
            PrepareFacingSprite<T>(sheet, "Original", 1);
            return engine.Entities.Create<T>().Target;
        }
        var boss = sheet switch
        {
            "X3.Bit" => Create<BitOfficer>(),
            "X3.Byte" => Create<ByteOfficer>(),
            "X3.Godkarmachine" => Create<Godkarmachine>(),
            _ => Create<VoltKurageil>()
        };
        Assert.Equal(sheet, boss.PaletteName);
        Set("boss", engine.Entities.GetReferenceTo<Boss>(boss.Index));
        typeof(Boss).GetProperty(nameof(Boss.Exploding))!.SetValue(boss, true);
        typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, boss.X3Defeat.PaletteVisit + 246);
        using var body = new AnimationPalette(sheet);
        body.Pixels[1] = new Color(16, 48, 72, 255);
        boss.Palette = body;
        WithX3DefeatLighting(() =>
        {
            var level = page ? 248 : 0;
            Assert.Equal(new Color(level, level, level, 255), engine.WorldSpritePalette(boss).GetColor(1));
            Assert.Equal(new Color(16, 48, 72, 255), body.GetColor(1));
        });
        if (boss is Godkarmachine)
        {
            // The caller retires one visit before the final zero-offset
            // restoration. Its foreground still has +1 on release.
            boss.Alive = true;
            typeof(Boss).GetProperty(nameof(Boss.Exploding))!.SetValue(boss, false);
            typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, 613);
            engine.ForegroundPalette = body;
            WithX3DefeatLighting(() =>
                Assert.Equal(new Color(24, 56, 80, 255), engine.RenderForegroundPalette.GetColor(1)));
        }
    }

    private sealed class X3Finisher : Weapon
    {
        internal void Arm(Player player)
        {
            Shooter = player;
            Alive = true;
            Damage = 1;
        }

        public override bool CanHit(Enemy enemy) => true;
        protected override void OnHit(Enemy enemy, FixedSingle damage) { }
    }

    [Fact]
    public void X3BossDefeatCopiesBuffalosLethalPoseBeforeTheFirstHold()
    {
        Floor();
        var player = Target();
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<BlizzardBuffalo>("X3.BlizzardBuffalo", "Body", 19);
        Get<Dictionary<string, int>>("precachedPalettesByName")["X3.BlizzardBuffalo"] = 0;
        Set("precachedSoundsByName", new Dictionary<string, int>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        var boss = engine.Entities.Create<BlizzardBuffalo>().Target;
        boss.Spawn();
        boss.NotifySpawn();
        boss.PostSpawn();
        var body = boss.Control;
        for (int i = 0; i < 512 && body.State != BlizzardBuffaloControl.Phase.WaitingForAction; i++)
            body.Advance(new(default, player.Origin), () => 0);
        Assert.Equal(BlizzardBuffaloControl.Phase.WaitingForAction, body.State);
        boss.Visible = true;
        boss.Health = 1;
        boss.LockPlayerOnDefeat = false;
        var type = typeof(X3Finisher);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        engine.Entities.Create<X3Finisher>().Target.Arm(player);
        StepGansekiCarrier(boss);
        Assert.True(boss.Exploding);
        Assert.False(engine.FreezingSprites);
        Assert.Equal(BlizzardBuffaloControl.Phase.Defeated, body.State);
        Assert.Equal(13, body.Selector);
        Assert.Equal(16, boss.CurrentAnimation.CurrentFrame);
        Assert.Equal(Vector.NULL_VECTOR, boss.Velocity);
        Assert.Equal(0, boss.ContactDamage.Floor());
        StepGansekiCarrier(boss, 60);
        Assert.False(engine.FreezingSprites);
        Assert.Equal(16, boss.CurrentAnimation.CurrentFrame);
        StepGansekiCarrier(boss);
        Assert.True(engine.FreezingSprites);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 5)]
    [InlineData(2, 5)]
    public void X3BossDefeatUsesTheSmallPoolInSmokeThenBurstOrder(int free, int draws)
    {
        var boss = PrepareX3DefeatProbe();
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        PrepareFacingSprite<BossDefeatExplosion>("Explosion", "Explosion", 22);
        var type = typeof(SnesObjectPoolController);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        Set("precachedSoundsByName", new Dictionary<string, int>());
        engine.UseOriginalObjectSlots = true;
        var pool = ReserveCarrierRecords(free, effects: true);
        var cues = new List<byte>();
        engine.NativeSoundRequested += request => cues.Add(request.Command);
        int sampled = 0;
        engine.RNG.Advanced += (_, _) => sampled++;
        boss.Alive = true;
        boss.LockPlayerOnDefeat = false;
        boss.Explode();
        typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, boss.X3Defeat.PaletteVisit);
        boss.Tick();
        Assert.Equal(draws, sampled);
        Assert.True(Assert.Single(cues) is 0x23 or 0x26);
        Assert.Equal(free > 0 ? 1 : 0, engine.Entities.OfType<BossDefeatSmoke>().Count());
        Assert.Equal(free > 1 ? 1 : 0, engine.Entities.OfType<BossDefeatExplosion>().Count());
        Assert.Equal(0, pool.FreeCount);
    }

    [Theory]
    [InlineData(0, 62)]
    [InlineData(1, 61)]
    [InlineData(2, 61)]
    [InlineData(3, 62)]
    public void X3BossDefeatDrivesHoldSmokeBurstsAndSeparateExit(int firstPhase, int expectedSmoke)
    {
        var boss = PrepareX3DefeatProbe();
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        PrepareFacingSprite<BossDefeatExplosion>("Explosion", "Explosion", 22);
        Set("precachedSoundsByName", new Dictionary<string, int>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        var advanceHost = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var player = Target();
        player.AlignX3LogicClock((byte)firstPhase);
        boss.Alive = boss.Visible = true;
        boss.LockPlayerOnDefeat = false;
        boss.Origin = (156.75, 140.25);
        boss.Direction = Direction.RIGHT;
        var cues = new List<byte>();
        engine.NativeSoundRequested += request => cues.Add(request.Command);
        int defeats = 0, bursts = 0, smoke = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        engine.RNG.UpdateSeed(RNG.INITIAL_SEED);
        var rng = new RNG();
        boss.Die();
        Assert.False(engine.FreezingSprites);
        for (int visit = 1; visit <= 705; visit++)
        {
            int poll = visit - 124;
            clock.SetValue(engine, (long)(poll + 256));
            advanceHost.Invoke(engine, null);
            boss.Tick();
            Assert.Equal(visit is >= 62 and <= 122, engine.FreezingSprites);
            Assert.Equal(visit < 612, boss.Visible);
            Assert.Equal(visit < 705, boss.Exploding);
            Assert.Equal(visit == 705 ? 1 : 0, defeats);
            Assert.Equal(visit - 123, boss.DefeatPaletteTick);
            if (poll is >= 0 and < 246 && (poll + firstPhase) % 4 == 0)
            {
                var puff = engine.Entities.OfType<BossDefeatSmoke>().Last();
                Assert.False(puff.DriftRight);
                Assert.Equal(new Vector(156 + Offset(rng.NextValue() & 31), 140 + Offset(rng.NextValue() & 15)), puff.Origin);
                smoke++;
            }
            int mask = poll switch
            {
                >= 0 and < 64 when poll % 16 == 0 => 15,
                >= 64 and < 162 when (poll - 64) % 14 == 0 => 31,
                >= 162 and < 246 when (poll - 162) % 12 == 0 => 47,
                >= 246 and < 488 when (poll - 246) % 10 == 0 => 63,
                _ => 0
            };
            if (mask > 0)
            {
                Assert.Equal((rng.NextValue() & 1) == 1 ? 0x23 : 0x26, Assert.Single(cues));
                var burst = engine.Entities.OfType<BossDefeatExplosion>().Last();
                Assert.Equal(new Vector(156 - mask / 2 + (rng.NextValue() & mask),
                    140 - mask / 2 + (rng.NextValue() & mask)), burst.Origin);
                bursts++;
            }
            else if (visit == 612)
                Assert.Equal(0x29, Assert.Single(cues));
            else
                Assert.Empty(cues);
            cues.Clear();
            Assert.Equal(rng.Value, engine.RNG.Value);
        }
        boss.Tick();
        Assert.Equal(1, defeats);
        Assert.Equal(43, bursts);
        Assert.Equal(expectedSmoke, smoke);
        Assert.Equal(smoke, engine.Entities.OfType<BossDefeatSmoke>().Count());
        Assert.Equal(bursts, engine.Entities.OfType<BossDefeatExplosion>().Count());

        static int Offset(int n) => n % 2 == 0 ? n / 2 : -(n / 2);
    }

    [Theory]
    [InlineData(122, 2, 6, 9, 2, 6, 9)]
    [InlineData(123, 2, 6, 9, 2, 6, 9)]
    [InlineData(125, 2, 6, 10, 2, 6, 10)]
    [InlineData(193, 31, 31, 31, 31, 31, 31)]
    [InlineData(195, 2, 6, 31, 2, 6, 31)]
    [InlineData(369, 31, 31, 31, 0, 0, 0)]
    [InlineData(431, 31, 31, 31, 1, 1, 1)]
    [InlineData(642, 3, 7, 10, 3, 7, 10)]
    [InlineData(643, 2, 6, 9, 2, 6, 9)]
    public void X3BossDefeatStartsPaletteTaskAfterBothWaits(int visit,
        int tileR, int tileG, int tileB, int objR, int objG, int objB)
    {
        // $03:D5A3 tail-jumps to the initializer. The first wait consumes
        // visits 2..61, the second 63..122. Task $00:96F6 starts on 123.
        var boss = PrepareX3DefeatProbe();
        typeof(Boss).GetProperty(nameof(Boss.Exploding))!.SetValue(boss, true);
        typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, visit);
        using var front = new AnimationPalette("scene");
        using var actor = new AnimationPalette("actor");
        engine.ForegroundPalette = engine.BackgroundPalette = front;
        boss.Palette = actor;
        static Color Rgb(int r, int g, int b) => new(r << 3, g << 3, b << 3, 255);
        var start = Rgb(2, 6, 9);
        Array.Fill(front.Pixels, start);
        Array.Fill(actor.Pixels, start);
        WithX3DefeatLighting(() =>
        {
            var scene = engine.RenderForegroundPalette ?? front;
            Assert.Equal(Rgb(tileR, tileG, tileB), scene.GetColor(127));
            Assert.Equal(start, scene.GetColor(128));
            Assert.Equal(Rgb(objR, objG, objB), engine.WorldSpritePalette(boss).GetColor(1));
            Assert.Same(actor, engine.WorldSpritePalette(new PaletteBank(3) { Palette = actor }));
            Assert.Equal(Rgb(objR, objG, objB), engine.WorldSpritePalette(new PaletteBank(4) { Palette = actor }).GetColor(1));
        });
    }

    [Theory]
    [InlineData(false, 0, false)]
    [InlineData(false, 1, true)]
    [InlineData(false, 71, true)]
    [InlineData(false, 489, true)]
    [InlineData(true, 122, false)]
    [InlineData(true, 123, true)]
    [InlineData(true, 193, true)]
    [InlineData(true, 611, true)]
    public void BossDefeatSmokeAndFlamesShareBlueObj2IndependentOfTheSceneFlash(bool third, int visit, bool blue)
    {
        Boss boss = third ? PrepareX3DefeatProbe() : PrepareX2DefeatProbe();
        Set("boss", engine.Entities.GetReferenceTo<Boss>(boss.Index));
        typeof(Boss).GetProperty(nameof(Boss.Exploding))!.SetValue(boss, true);
        typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, visit);
        using var source = new AnimationPalette("flames");
        Smoke.PALETTE.CopyTo(source.Pixels, 0);
        WithX3DefeatLighting(() =>
        {
            var burst = engine.WorldSpritePalette(new BossDefeatExplosion { Palette = source });
            Assert.Same(burst, engine.WorldSpritePalette(new BossDefeatSmoke { Palette = source }));
            Assert.Equal(Color.Transparent, burst.GetColor(0));
            ushort[] words = [0x7FFF, 0x7FB3, 0x7B49, 0x7A8D, 0x7A27, 0x7C62,
                0x5294, 0x7F45, 0x61E5, 0x5903, 0x031F, 0x051A, 0x6318, 0x4631, 0x0C63];
            for (int i = 1; i <= 15; i++)
            {
                int w = words[i - 1];
                var color = new Color((w & 31) << 3, (w >> 5 & 31) << 3, (w >> 10 & 31) << 3, 255);
                Assert.Equal(blue ? color : Smoke.PALETTE[i], burst.GetColor(i));
                Assert.Equal(Smoke.PALETTE[i], source.GetColor(i));
            }
            Assert.Same(source, engine.WorldSpritePalette(new PaletteBank(1) { Palette = source }));
        });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void BossDefeatSmokeAndBurstSamplePlayerPriorityOnceAndUseSeparateQueues(int layer)
    {
        PrepareEventSpawning();
        PrepareX2DefeatProbe();
        var player = Target();
        player.Layer = layer;
        var smoke = engine.Entities.Create<BossDefeatSmoke>().Target;
        var burst = engine.Entities.Create<BossDefeatExplosion>().Target;
        foreach (Sprite sprite in new Sprite[] { smoke, burst })
        {
            sprite.Spawn();
            engine.spawnedEntities.Remove(sprite);
            FinishSpawn(sprite);
        }
        player.Layer = 1 - layer;
        Assert.Equal(layer, smoke.Layer);
        Assert.Equal(layer, burst.Layer);
        Assert.Equal<byte?>(2, burst.OriginalObjectPalette);
        var body = new XSharp.Enemies.X3.HellCrusher();
        var expected = new Sprite[] { body, player, burst, smoke };
        Assert.Equal(expected, ObjectsBackToFront(smoke, player, body, burst));
        Assert.Equal(expected, ObjectsBackToFront(body, burst, player, smoke));
    }

    private void WithX3DefeatLighting(Action verify)
    {
        Mock.Get(engine).Protected().Setup<Palette>("CreatePalette", ItExpr.IsAny<ITexture>(), -1,
            ItExpr.IsAny<string>(), 256).Returns((ITexture _, int _, string key, int _) => new AnimationPalette(key));
        void Lighting(string name) => typeof(BaseEngine).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(engine, null);
        Lighting("PrepareHighwayLighting");
        try
        {
            Lighting("BeginHighwayLighting");
            verify();
        }
        finally
        {
            Lighting("DisposeHighwayLighting");
        }
    }
}
