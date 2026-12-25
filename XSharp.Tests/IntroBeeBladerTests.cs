using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class IntroBeeBladerTests
{
    [Fact]
    public void PendingBurstRoundKeepsThePreviousSlotSpeedsUntilInitialization()
    {
        // Intro Rev 1 $1428: a Crusher head precedes the first round at 2064.
        var pool = new ContentObjectSlotPool(0x1428, 64, 8, true);
        Assert.True(pool.TryAllocate(1, out _));
        pool.WriteRetainedWord(1, 0x1C, 0x0200);
        pool.Release(1, new Vector(1936, 323.75));
        Assert.True(pool.TryAllocate(2, out var slot));
        Assert.Equal(0x1428, slot.Address);
        var muzzle = slot.ApplyFractions((2752, 357));
        Assert.Equal(new Vector(2752, 357.75), muzzle);
        Assert.Equal(new Vector(0, -2), BeeBladerShot.RoundVelocity(pool, 2, initialize: false));

        var velocity = BeeBladerShot.RoundVelocity(pool, 2, initialize: true);
        Assert.Equal(new Vector(-11.28125, 11.28125), velocity);
        Assert.Equal(0xF4B8, pool.ReadRetainedWord(2, 0x1A));
        Assert.Equal(0xF4B8, pool.ReadRetainedWord(2, 0x1C));
        var impact = BeeBladerShot.AdvanceRound(muzzle, false, null, p => p.Y >= 368 ? (byte)0x34 : (byte)0);
        Assert.Equal(new Vector(2753.71875, 366.03125), impact.Origin);
        pool.Release(2, impact.Origin);

        // The next owner inherits both words along with both fractions.
        Assert.True(pool.TryAllocate(3, out var recycled));
        Assert.Equal(slot.Address, recycled.Address);
        Assert.Equal(new Vector(2750.71875, 354.03125), recycled.ApplyFractions((2750, 354)));
        Assert.Equal(velocity, BeeBladerShot.RoundVelocity(pool, 3, initialize: false));
    }

    [Theory]
    [InlineData(2299, 32, 0, 697536, 81144, 0x5A3B, 0x5A3B, 0, 0, 0)]
    [InlineData(2303, 36, 2, 697024, 81336, 0x7F71, 0x75E0, 0x96, 2733, 301)]
    [InlineData(2323, 56, 4, 694464, 90232, 0x6233, 0x5B27, 0x94, 2692, 343)]
    [InlineData(2385, 112, 4, 693440, 139256, 0xB507, 0x189B, 0x95, 2679, 554)]
    public void WreckUsesSoundThenTwoPositionDrawsBeforeGravity(int frame, int clock, int step, int x,
        int y, int seed, int finalSeed, int sound, int effectX, int effectY)
    {
        // Rev 1 $0E68 before dispatch and $0BA6 after the gameplay draw.
        var actor = new BeeBladerMotion(x) { Phase = BeeBladerPhase.Wreck, Step = step, Y = y };
        var rng = new RNG((ushort)seed);
        var effect = actor.WreckExplosion(clock & 3, (clock & 7) == 0, rng.NextValue);
        Assert.True(finalSeed == rng.Value, $"RNG mismatch on Intro frame {frame}");
        if (sound == 0)
            Assert.Null(effect);
        else
            Assert.Equal(((byte)sound, effectX, effectY), effect!.Value);
    }

    [Fact]
    public void WreckSlowsExplosionsAfterDeckBreak()
    {
        var actor = new BeeBladerMotion(0) { Phase = BeeBladerPhase.Wreck, Step = 2 };
        Assert.Null(actor.WreckExplosion(1, false, () => throw new InvalidOperationException()));
        Assert.NotNull(actor.WreckExplosion(0, false, () => 0));
        foreach (var step in new[] { 4, 6 })
        {
            actor.Step = step;
            Assert.Null(actor.WreckExplosion(0, false, () => throw new InvalidOperationException()));
            Assert.NotNull(actor.WreckExplosion(0, true, () => 0));
        }
    }

    [Theory]
    [InlineData(392.453125, 57, 612.828125, 616.828125)]
    [InlineData(424.828125, 50, 610.203125, 616.203125)]
    public void DeckInitializesThenPatchesBeforeItsFirstMotion(double initial, int landingAge,
        double lastAirborne, double settled)
    {
        int speed = 0, gravity = 56;
        var y = (FixedSingle)initial;
        for (int age = 0; age <= landingAge; age++)
        {
            bool landed = BeeBladerDeck.AdvanceFall(age, true, 616, ref y, ref speed, ref gravity);
            Assert.Equal(age == landingAge, landed);
            if (age <= 1)
                Assert.Equal(((FixedSingle)initial, 0), (y, speed));
            if (age == 2)
                Assert.Equal(((FixedSingle)(initial + 0.21875), 56), (y, speed));
            if (age == landingAge - 1)
                Assert.Equal((FixedSingle)lastAirborne, y);
        }
        Assert.Equal(((FixedSingle)settled, 1280, 0), (y, speed, gravity));
    }

    [Fact]
    public void BurstRoundChecksXAfterMotionBeforeTheSameTickDeckImpact()
    {
        // USA Rev 1 Intro, $1468 at 2092..2095. Allocation preserves both fractions.
        var origin = new Vector(2742.15625, 350.34375);
        var player = new Box(2709, 336, 12, 28);
        var probes = new List<Vector>();
        var hits = new List<bool>();
        void Probe(Vector position)
        {
            probes.Add(position);
            hits.Add(X2BusterControl.Intersects(position + new Box(-1, -9, 10, 10), player));
        }
        var init = BeeBladerShot.AdvanceRound(origin, true, Probe, _ => throw new InvalidOperationException());
        Assert.Equal(origin, init.Origin);
        Assert.Empty(probes);
        var first = BeeBladerShot.AdvanceRound(init.Origin, false, Probe, p => p.Y >= 368 ? (byte)0x34 : (byte)0);
        Assert.Equal(new Vector(2730.875, 361.625), first.Origin);
        Assert.Equal(0, first.Contact);
        var second = BeeBladerShot.AdvanceRound(first.Origin, false, Probe, p => p.Y >= 368 ? (byte)0x34 : (byte)0);
        Assert.Equal(new[] { first.Origin, new Vector(2719.59375, 372.90625) }, probes);
        Assert.Equal(new[] { false, true }, hits);
        Assert.Equal(new Vector(2721.59375, 366.90625), second.Origin);
        Assert.Equal(6, second.Contact);
    }

    [Fact]
    public void WeaponPassReadsRecoilPositionBeforeAddingDamageToTheDebt()
    {
        var actor = new BeeBladerMotion(2804 * 256 + 192);
        for (int i = 0; i < 30 && !actor.Choosing; i++)
            actor.Advance(2715, 0, 0, 0, 0, 368, 592);
        Assert.True(actor.Choosing);
        actor.Advance(2715, 52, 0, 0x7CE2, 0, 368, 592);
        Assert.Equal(BeeBladerPhase.Burst, actor.Phase);
        for (int i = 53; i <= 59; i++)
            actor.Advance(2715, i, i == 59 ? 4 : 0, 0, 0, 368, 592);
        actor.Advance(2715, 60, 0, 0, 0, 368, 592);
        Assert.Equal((2804 * 256 + 192, 28, 12), (actor.X, actor.Health, actor.Recoil));
        actor.Advance(2715, 61, 0, 0, 0, 368, 592, resolveDamage: () =>
        {
            Assert.Equal((2803 * 256 + 192, 28, 11), (actor.X, actor.Health, actor.Recoil));
            return 1;
        });
        Assert.Equal((27, 14), (actor.Health, actor.Recoil));
    }

    [Fact]
    public void DeploymentPrecacheCanResolveTheOptionalEnemyModule()
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X1BossesModule());
        Assert.Equal(typeof(BeeBlader), registry.GetDefaultActorType(OriginalGame.X1, 0x22));
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X1, 0x27));
        registry.RegisterModule(new XSharp.Enemies.X1.X1EnemiesModule());
        Assert.Equal(typeof(XSharp.Enemies.X1.BallDeVoux), registry.GetDefaultActorType(OriginalGame.X1, 0x27));
        Assert.Equal(19, BeeBlader.Data.Art.Frames.Length);
        var deck = BeeBladerDeck.Data.Art.Frames[0];
        Assert.Equal((224, 48, 112, 24), (deck.Width, deck.Height, deck.OriginX, deck.OriginY));
    }

    [X1RomFact]
    public void IntroExportsTwoLinkedDeckPatchesWithoutNativePlacementFields()
    {
        var writer = new XSharp.Exporter.LevelWriter();
        writer.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!, 0);
        using var memory = new MemoryStream();
        writer.Save(memory);
        memory.Position = 0;
        using var zip = new System.IO.Compression.ZipArchive(memory);
        using var entities = System.Text.Json.JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        var actors = entities.RootElement.EnumerateArray().ToArray();
        var bees = actors.Where(e => e.GetProperty("ClassName").GetString() == "enemy_bee_blader").ToArray();
        Assert.Equal(2, bees.Length);
        for (int i = 0; i < bees.Length; i++)
        {
            var properties = bees[i].GetProperty("Properties");
            Assert.False(properties.TryGetProperty("subid", out _));
            Assert.Equal(2672 + 640 * i, properties.GetProperty("DeckCenterX").GetInt32());
            Assert.Equal(368 + 32 * i, properties.GetProperty("DeckSurfaceY").GetInt32());
            var outputs = bees[i].GetProperty("Outputs").EnumerateArray().ToArray();
            Assert.Equal(new[] { "OnDeckBreak", "OnDeckLand", "OnWreckSettle" },
                outputs.Select(output => output.GetProperty("output").GetString()));
            var expected = new[]
            {
                ("deck", 49, "0,0,741", "240,48,362"),
                ("landing", 42, "0,0,780", "192,48,743"),
                ("wreck", 21, "16,0,747", "112,32,767")
            };
            for (int j = 0; j < outputs.Length; j++)
            {
                var (name, count, first, last) = expected[j];
                var target = $"intro_bee_blader_{i + 1}_{name}";
                Assert.Equal(target, outputs[j].GetProperty("target").GetString());
                Assert.Equal(j == 2 ? "ApplyWithXOffset" : "Apply", outputs[j].GetProperty("input").GetString());
                var patch = Assert.Single(actors.Where(e => e.GetProperty("ClassName").GetString() == "env_map_patch")
                    .Select(e => e.GetProperty("Properties")), p => p.GetProperty("targetname").GetString() == target);
                var maps = patch.GetProperty("MapReplacements").GetString()!.Split(';');
                Assert.Equal(count, maps.Length);
                Assert.Equal(first, maps[0]);
                Assert.Equal(last, maps[^1]);
            }
        }
    }

    [Theory]
    [InlineData(0, 2804, 368, 381, 6, 59, 16)]
    [InlineData(1, 3444, 400, 358, 7, 53, 15)]
    public void BothEncountersMatchTheRecordedFlightAndWreck(int clip, int x, int deck, int length, int stalls,
        int rounds, int explosions)
    {
        var samples = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "bee-blader.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).Where(r => r[0] == clip).ToArray();
        Assert.Equal(length + 1, samples.Length);
        // The pending slot retains the old HP and X fraction until initialization.
        var allocation = samples[0];
        Assert.Equal(0, allocation[5]);
        Assert.Equal(x * 256 + 192, allocation[7]);
        var actor = new BeeBladerMotion(allocation[7]);
        var rng = new RNG(checked((ushort)allocation[16]));
        int held = 0, shots = 0, hits = 0, choices = 0, wrecks = 0;
        for (int i = 1; i < samples.Length; i++)
        {
            var r = samples[i];
            int clock = r[2];
            if (clock == samples[i - 1][2])
                held++;
            else
            {
                rng.NextValue(); // One gameplay draw before actor dispatch.
                if (i > 1)
                {
                    if (actor.WreckExplosion(clock & 3, (clock & 7) == 0, rng.NextValue) != null)
                        wrecks++;
                    int roll = 0;
                    if (actor.Choosing)
                    {
                        roll = rng.NextValue();
                        choices++;
                    }
                    var action = actor.Advance(r[3], clock, r[4], roll, 0, deck, 592);
                    if (action == BeeBladerAction.Round)
                        shots++;
                    if (action == BeeBladerAction.BreakDeck)
                        hits++;
                }
            }

            int[] actual = [(int)actor.Phase, actor.Step, actor.X, actor.Y, actor.Upward, actor.Health,
                actor.Recoil, actor.Image, actor.Active ? actor.Timer : 0,
                actor.Active ? actor.LockLeft : 0, actor.Active ? actor.LockLeft : 6912, rng.Value];
            Assert.True(r[5..].SequenceEqual(actual),
                $"Clip {clip}, frame {r[1]} expected {string.Join(',', r[5..])}, got {string.Join(',', actual)}");
        }

        Assert.Equal((stalls, rounds, 1, 1, explosions), (held, shots, hits, choices, wrecks));
        Assert.False(actor.Active);
    }

    [Theory]
    [InlineData(0, 241, 61, 16, (int)BeeBladerAction.Round)]
    [InlineData(13, 241, 61, 16, (int)BeeBladerAction.Round)]
    [InlineData(14, 60, 2, 60, (int)BeeBladerAction.Missile)]
    [InlineData(20, 60, 2, 60, (int)BeeBladerAction.Missile)]
    [InlineData(21, 120, 2, 60, (int)BeeBladerAction.Deploy)]
    [InlineData(31, 120, 2, 60, (int)BeeBladerAction.Deploy)]
    public void AttackWindowsIncludeTheLastUpdate(int roll, int duration, int count, int delay, int expected)
    {
        var actor = new BeeBladerMotion(2804 << 8);
        BeeBladerAction Tick() => actor.Advance(2677, 0, 0, roll, 2, 368, 592);
        actor.Advance(2676, 0, 0, roll, 0, 368, 592);
        Assert.Equal(BeeBladerPhase.Waiting, actor.Phase);
        for (int i = 0; i < 30 && !actor.Choosing; i++)
            Tick();
        Assert.True(actor.Choosing);
        Assert.Equal(BeeBladerAction.None, Tick());
        int fired = 0;
        for (int i = 0; i < duration; i++)
        {
            var action = Tick();
            bool emit = count == 2 ? i == 0 || i == duration - 1 : i % 4 == 0;
            Assert.Equal(emit ? (BeeBladerAction)expected : BeeBladerAction.None, action);
            if (emit)
                fired++;
        }
        Assert.Equal(count, fired);
        Assert.Equal(BeeBladerPhase.Hover, actor.Phase);
        Assert.Equal(delay, actor.Timer);
    }

    [Fact]
    public void DeploymentRechecksPopulationAndAnIntactDeckEndsTheFallEarly()
    {
        var actor = new BeeBladerMotion(2804 << 8);
        BeeBladerAction Tick(int count, int damage = 0) => actor.Advance(2700, 1, damage, 31, count, 368, 592, true);
        for (int i = 0; i < 30 && actor.Phase != BeeBladerPhase.Deploy; i++)
            Tick(3);
        Assert.Equal(BeeBladerPhase.Deploy, actor.Phase);
        for (int i = 0; i < 119; i++)
            Assert.Equal(BeeBladerAction.None, Tick(3));
        Assert.Equal(BeeBladerAction.Deploy, Tick(2, 50));
        Assert.Equal(0, actor.Health);
        Assert.Equal(BeeBladerAction.Fall, Tick(0));
        var action = BeeBladerAction.None;
        for (int i = 0; i < 80 && action == BeeBladerAction.None; i++)
            action = Tick(0);
        Assert.Equal(BeeBladerAction.Finish, action);
        Assert.Equal(352, actor.Y >> 8);
        Assert.False(actor.Active);
    }
}
