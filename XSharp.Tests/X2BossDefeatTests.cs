using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class X2DefeatProbe : Boss
    {
        public override OriginalGame SoundGame => OriginalGame.X2;
        public int MixedLoops { get; private set; }
        public int MixedEnds { get; private set; }
        public bool Complete => ExplosionFinished;
        public bool Released => X2MotionReleased;
        public byte ObservedStatus => X2DefeatStatus;
        public bool HitFacing(Sprite attacker) => X2HitFacesRight(attacker);
        public void Tick() => base.OnThink();
        protected override void OnCreate() { }
        protected override void PlayExplosionLoop() => MixedLoops++;
        protected override void PlayExplosionEnd() => MixedEnds++;
    }

    [Fact]
    public void X2BossDefeatDoesNotStartTheX1MixedLoop()
    {
        var boss = new X2DefeatProbe { Alive = true, LockPlayerOnDefeat = false };
        boss.Explode();
        Assert.True(boss.Exploding);
        Assert.Equal(0, boss.MixedLoops);
    }

    // $2A:C055 loads 60 at count 520. $2A:C065 decrements on later visits.
    // Seven of the eight Maverick bodies test +$33 before the shared call.
    [Theory]
    [InlineData(519, false)]
    [InlineData(520, false)]
    [InlineData(542, false)]
    [InlineData(579, false)]
    [InlineData(580, false)]
    [InlineData(581, true)]
    public void X2BossDefeatPollsCompletionAfterAllSixtyTerminalDecrements(int count, bool finished)
    {
        var boss = new X2DefeatProbe();
        typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, count);
        Assert.Equal(finished, boss.Complete);
    }

    // Use the registration R and room signal V from the X2 USA
    // test_x2_boss_victory.defeat_samples receiver fixtures. Exercise the
    // actual virtual polls here. Flame Stag owns a separate grounded poll.
    [Theory]
    [InlineData(typeof(MorphMoth), 63, 644)]
    [InlineData(typeof(WireSponge), 63, 645)]
    [InlineData(typeof(WireSponge), 175, 757)]
    [InlineData(typeof(BubbleCrab), 62, 644)]
    [InlineData(typeof(MagnaCentipede), 62, 644)]
    [InlineData(typeof(CrystalSnail), 62, 644)]
    [InlineData(typeof(OverdriveOstrich), 62, 644)]
    [InlineData(typeof(WheelGator), 62, 644)]
    public void X2BossTerminalPollIsRelativeToRegistration(Type actor, int registration, int victory)
    {
        var boss = (Boss) Activator.CreateInstance(actor)!;
        var counter = typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!;
        var poll = typeof(Boss).GetProperty("ExplosionFinished", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int t = registration + 579; t <= victory + 1; t++)
        {
            // The virtual poll runs before the trailing increment.
            counter.SetValue(boss, t - registration - 1);
            Assert.Equal(t >= victory, (bool) poll.GetValue(boss)!);
        }
    }

    [Theory]
    [InlineData(typeof(MorphMoth))]
    [InlineData(typeof(WireSponge))]
    [InlineData(typeof(BubbleCrab))]
    [InlineData(typeof(FlameStag))]
    [InlineData(typeof(MagnaCentipede))]
    [InlineData(typeof(CrystalSnail))]
    [InlineData(typeof(OverdriveOstrich))]
    [InlineData(typeof(WheelGator))]
    [InlineData(typeof(Violen))]
    [InlineData(typeof(SergesTank))]
    [InlineData(typeof(AgileFlyer))]
    public void X2BodyIsAlreadyHiddenWhenTheRoomReceivesVictory(Type actor)
    {
        var boss = (Boss) Activator.CreateInstance(actor)!;
        Assert.True(boss.UsesX2Defeat);
        boss.Visible = true;
        typeof(Boss).GetProperty(nameof(Boss.Exploding))!.SetValue(boss, true);
        typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, actor == typeof(MorphMoth) ? 580 : 581);
        int notifications = 0;
        boss.BossDefeatedEvent += (_, _) =>
        {
            notifications++;
            Assert.False(boss.Visible);
            Assert.False(boss.Exploding);
        };
        var finish = typeof(Boss).GetMethod("FinishExplosion", BindingFlags.Instance | BindingFlags.NonPublic)!;
        finish.Invoke(boss, null);
        finish.Invoke(boss, null);
        Assert.Equal(1, notifications);
        Assert.False(boss.Visible);
    }

    [Fact]
    public void X2DefeatTaskRestoresTheBufferOneVisitBeforeTheBodyReadsItsFinalStatus()
    {
        var boss = PrepareX2DefeatProbe();
        boss.Explode();
        for (int elapsed = 1; elapsed <= 521; elapsed++)
        {
            boss.Tick();
            if (elapsed < 519) continue;
            Assert.Equal(elapsed, boss.ExplodingFrameCounter);
            Assert.Equal(elapsed - 1, boss.DefeatPaletteTick);
            Assert.Equal(elapsed < 521 ? 5 : 0xFF, boss.ObservedStatus);
            Assert.Equal(elapsed < 520 ? 5 : 0xFF, X2DefeatPalette.Status(boss.ExplodingFrameCounter));
            var (tiles, objects) = X2DefeatPalette.At(boss.ExplodingFrameCounter);
            Assert.Equal(elapsed == 519 ? new X2DefeatPalette(1, 1, 1) : default, tiles);
            Assert.Equal(tiles, objects);
            Assert.True(boss.Exploding);
        }
    }

    private X2DefeatProbe PrepareX2DefeatProbe()
    {
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        PrepareFacingSprite<BossDefeatExplosion>("Explosion", "Explosion", 22);
        foreach (var type in new[] { typeof(X2DefeatProbe), typeof(SnesObjectPoolController) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        Set("precachedSoundsByName", new Dictionary<string, int>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        var boss = engine.Entities.Create<X2DefeatProbe>().Target;
        boss.Origin = (100.25, 110.75);
        boss.Direction = Direction.LEFT;
        boss.LockPlayerOnDefeat = false;
        boss.Alive = true;
        return boss;
    }

    [Theory]
    [InlineData(-1, 99, true)]
    [InlineData(1, 101, false)]
    [InlineData(0, 99, false)]
    [InlineData(0, 100, true)]
    [InlineData(0, 101, true)]
    public void X2BossDefeatUsesShotVelocityBeforeIntegerPosition(int speed, int x, bool right)
    {
        var boss = PrepareX2DefeatProbe();
        var shot = engine.Entities.Create<X2DefeatProbe>().Target;
        shot.Origin = (x, 110);
        shot.Velocity = (FixedSingle.FromSubpixels(speed), 0);
        Assert.Equal(right, boss.HitFacing(shot));
    }

    [Theory]
    [InlineData(false, 63)]
    [InlineData(true, 43)]
    public void BossDefeatRestoresTheNextBurstWithoutRepeatingEarlierPolls(bool x3, int expectedBursts)
    {
        ReadOnlySpan<byte> intervals = x3 ? [16, 14, 12, 10, 10] : [10, 9, 8, 7, 7];
        int running = 1, bursts = 0;
        for (int tick = -1; tick <= 488; tick++)
        {
            int missing = 0;
            byte? expected = DefeatBurstClock.Poll(tick, ref running, intervals);
            Assert.Equal(expected, DefeatBurstClock.Poll(tick, ref missing, intervals));
            if (tick is >= 0 and < 488)
                Assert.Equal(running, missing);
            else
                Assert.Equal(0, missing);
            if (expected.HasValue)
                bursts++;
        }
        Assert.Equal(expectedBursts, bursts);
    }

    [Theory]
    [InlineData(0, 62)]
    [InlineData(1, 61)]
    [InlineData(2, 61)]
    [InlineData(3, 62)]
    public void X2BossDefeatDrivesBothClocksAndConsumesDrawsInNativeOrder(int phase, int smokeCount)
    {
        var boss = PrepareX2DefeatProbe();
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        engine.RNG.UpdateSeed(RNG.INITIAL_SEED);
        var random = new RNG();
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        var cues = new List<byte>();
        engine.NativeSoundRequested += request => cues.Add(request.Command);
        boss.Die();
        Assert.False(boss.Exploding || engine.FreezingSprites);
        for (int visit = 1; visit <= 62; visit++)
        {
            boss.Tick();
            Assert.Equal(visit >= 61, boss.Released);
            Assert.Equal(visit == 62, boss.Exploding);
            Assert.Equal(0, boss.ExplodingFrameCounter);
            Assert.True(engine.FreezingSprites);
            Assert.Equal(60, engine.FreezingSpritesFrames);
            Assert.Null(engine.OnFreezeSpritesComplete);
        }
        // Only the boss is being stepped here, independent of the host scheduler.
        engine.UnfreezeSprites();
        Assert.Empty(cues);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        Assert.Empty(engine.Entities.OfType<BossDefeatSmoke>());

        int nextBurst = 0, bursts = 0, smoke = 0;
        for (int count = 0; count <= 581; count++)
        {
            clock.SetValue(engine, (long)(phase + count));
            boss.Tick();
            Assert.Equal(count, boss.DefeatPaletteTick);
            Assert.Equal(count == 581 ? 1 : 0, defeats);
            Assert.Equal(count < 581, boss.Exploding);
            if (count < 246 && (phase + count) % 4 == 0)
            {
                int dx = Signed(random.NextValue() & 31), dy = Signed(random.NextValue() & 15);
                var puff = engine.Entities.OfType<BossDefeatSmoke>().Last();
                Assert.True(puff.DriftRight);
                Assert.Equal(new Vector(100 + dx, 110 + dy), puff.Origin);
                smoke++;
            }
            if (count == nextBurst && count < 488)
            {
                var (wait, start, mask) = count switch
                {
                    < 62 => (10, -7, 15),
                    < 154 => (9, -15, 31),
                    < 246 => (8, -23, 47),
                    _ => (7, -31, 63)
                };
                Assert.Equal((random.NextValue() & 1) == 1 ? 0x23 : 0x26, Assert.Single(cues));
                int x = 100 + start + (random.NextValue() & mask);
                int y = 110 + start + (random.NextValue() & mask);
                Assert.Equal(new Vector(x, y), engine.Entities.OfType<BossDefeatExplosion>().Last().Origin);
                bursts++;
                nextBurst += wait;
            }
            else if (count == 488)
                Assert.Equal(0x29, Assert.Single(cues));
            else
                Assert.Empty(cues);
            cues.Clear();
            Assert.Equal(smoke, engine.Entities.OfType<BossDefeatSmoke>().Count());
            Assert.Equal(bursts, engine.Entities.OfType<BossDefeatExplosion>().Count());
        }
        boss.Tick();
        Assert.Equal(1, defeats);
        Assert.Equal(0, boss.MixedLoops + boss.MixedEnds);
        Assert.Equal(smokeCount, smoke);
        Assert.Equal(63, bursts);
        Assert.Equal(random.Value, engine.RNG.Value);

        static int Signed(int n) => n % 2 == 0 ? n / 2 : -(n / 2);
    }

    [Fact]
    public void X2BossDefeatSmokeUsesTheImportedGameplayPhase()
    {
        var boss = PrepareX2DefeatProbe();
        var type = typeof(StageClockProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var source = engine.Entities.Create<StageClockProbe>().Target;
        source.Alive = true;
        source.LogicCounter = 3;
        boss.Explode();
        boss.Tick();
        Assert.Empty(engine.Entities.OfType<BossDefeatSmoke>());
        Assert.Single(engine.Entities.OfType<BossDefeatExplosion>());
        source.LogicCounter++;
        boss.Tick();
        Assert.Single(engine.Entities.OfType<BossDefeatSmoke>());
        Assert.Single(engine.Entities.OfType<BossDefeatExplosion>());
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 5)]
    [InlineData(2, 5)]
    public void X2BossDefeatSmokeReservesBeforeItsDrawsAndBurstReservesAfterItsCue(int free, int draws)
    {
        var boss = PrepareX2DefeatProbe();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        for (int i = 0; i < free; i++) pool.Release(2000 + i, (0.75, 0.25));
        int sampled = 0;
        engine.RNG.Advanced += (_, _) => sampled++;
        var cues = new List<byte>();
        engine.NativeSoundRequested += request => cues.Add(request.Command);
        boss.Explode();
        boss.Tick();
        Assert.Equal(draws, sampled);
        Assert.Single(cues);
        Assert.False(pool.HasFree);
        Assert.Equal(free >= 1, engine.Entities.OfType<BossDefeatSmoke>().Any());
        Assert.Equal(free >= 2, engine.Entities.OfType<BossDefeatExplosion>().Any());
        foreach (var effect in engine.Entities.OfType<SpriteEffect>())
        {
            Assert.Equal(new Vector(0.75, 0.25), effect.Origin - effect.Origin.RoundToFloor());
            effect.Kill();
        }
        Assert.Equal(free, pool.FreeCount);
    }

    [Theory]
    [InlineData(true, 33)]
    [InlineData(false, 32)]
    public void X2BossDefeatSmokeIntegratesBeforeTheSignTestAndRetiresAsymmetrically(bool right, int lifetime)
    {
        var boss = PrepareX2DefeatProbe();
        boss.Direction = right ? Direction.LEFT : Direction.RIGHT;
        boss.Explode();
        boss.Tick();
        var smoke = Assert.Single(engine.Entities.OfType<BossDefeatSmoke>());
        var start = smoke.Origin;
        smoke.NotifySpawn();
        smoke.PostSpawn();
        for (int visit = 1; visit <= lifetime; visit++)
        {
            if (visit > 1)
            {
                smoke.PreThink();
                smoke.DoFrame();
                smoke.PostThink();
            }
            int distance = visit * 192 - 3 * visit * (visit - 1);
            Assert.Equal(start + (FixedSingle.FromSubpixels(right ? distance : -distance), -2 * visit), smoke.Origin);
            Assert.Equal(visit == lifetime, smoke.MarkedToRemove);
            if (visit < lifetime)
            {
                int speed = 192 - visit * 6;
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(right ? speed : -speed), -2), smoke.Velocity);
                Assert.Equal(System.Math.Min(visit - 1, 21), smoke.CurrentAnimation.CurrentFrame);
            }
        }
    }

    [Theory]
    [InlineData(-17, false)]
    [InlineData(-16, true)]
    [InlineData(239, true)]
    [InlineData(240, false)]
    public void X2BossDefeatBurstChecksThePreviousVisibilityBeforeAdvancing(int y, bool visible)
    {
        var boss = PrepareX2DefeatProbe();
        boss.Explode();
        boss.Tick();
        var burst = Assert.Single(engine.Entities.OfType<BossDefeatExplosion>());
        burst.Origin = engine.EffectCameraLeftTop + (100, y);
        burst.NotifySpawn();
        burst.PostSpawn();
        Assert.Equal(visible, burst.Visible);
        Assert.False(burst.MarkedToRemove);
        if (visible)
        {
            for (int age = 1; age < 22; age++)
            {
                burst.AdvanceBurst();
                Assert.Equal(age, burst.CurrentAnimation.CurrentFrame);
                Assert.False(burst.MarkedToRemove);
            }
        }
        burst.AdvanceBurst();
        Assert.True(burst.MarkedToRemove);
    }

    private sealed class X2DefeatSourceFactAttribute : FactAttribute
    {
        public X2DefeatSourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 source.";
        }
    }

    [X2DefeatSourceFact]
    public void X2BossDefeatDispatchAndEffectsMatchTheUsaRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        foreach (int site in new[] { 0x298D1A, 0x298D4F, 0x298D61, 0x04A726, 0x04A79C, 0x04A8DA,
            0x07CA4D, 0x04C2D3, 0x04B1D6, 0x07BD4E, 0x08F090, 0x03BFBE })
            Assert.Equal(0x2ABFCB, rom.Number(site + 1, 3));
        Assert.Equal(60, rom.Number(0x2ABFF4));
        Assert.Equal(60, rom.Number(0x2AC05B));
        Assert.Equal(1, rom.Number(0x2AC026));
        Assert.Equal(3, rom.Number(0x2AC04C));
        Assert.Equal(3, rom.Number(0x2AC0E0));
        Assert.Equal(0x00DA97, rom.Number(0x2AC0E4, 3));
        Assert.Equal(0x15F9D3, rom.Number(0x2AC12F, 3));
        Assert.Equal(0x15F9E3, rom.Number(0x2AC155, 3));
        Assert.Equal(0x23, rom.Number(0x15F9D9));
        Assert.Equal(0x26, rom.Number(0x15F9DD));
        Assert.Equal(0x0508, rom.Number(0x15FA14, 2));
        Assert.Equal(0x08E0BE, rom.Number(0x15FA1C, 3));
        int[] intervals = [10, 9, 8, 7, 7];
        int[] offsets = [-7, -15, -23, -31, -31];
        int[] masks = [15, 31, 47, 63, 63];
        for (int i = 0; i < intervals.Length; i++)
        {
            Assert.Equal(intervals[i], rom.Number(0x06B581 + i));
            Assert.Equal(offsets[i], (short)rom.Number(0x06B56D + 4 * i, 2));
            Assert.Equal(masks[i], rom.Number(0x06B56F + 4 * i, 2));
        }
    }
}
