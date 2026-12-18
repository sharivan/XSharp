using XSharp.Bosses.X1;
using XSharp.Engine.Content;
using Xunit;

namespace XSharp.Tests;

public sealed class IntroBeeBladerTests
{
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
    [InlineData(0, 2804, 368, 381, 6, 59)]
    [InlineData(1, 3444, 400, 358, 7, 53)]
    public void BothEncountersMatchTheRecordedFlightAndWreck(int clip, int x, int deck, int length, int stalls, int rounds)
    {
        // The native allocator retained the previous occupant's X fraction.
        var actor = new BeeBladerMotion(x * 256 + 192);
        int count = 0, held = 0, shots = 0, clock = -1, hits = 0;
        foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "bee-blader.csv")).Skip(1))
        {
            var r = Array.ConvertAll(line.Split(','), int.Parse);
            if (r[0] != clip)
                continue;
            if (count++ > 0)
            {
                if (clock == r[2])
                    held++;
                else
                {
                    var action = actor.Advance(r[3], r[2], r[4], 0, 0, deck, 592);
                    if (action == BeeBladerAction.Round)
                        shots++;
                    if (action == BeeBladerAction.BreakDeck)
                        hits++;
                }
            }

            clock = r[2];
            int[] actual = [(int)actor.Phase, actor.Step, actor.X, actor.Y, actor.Upward, actor.Health,
                actor.Recoil, actor.Image, actor.Active ? actor.Timer : 0,
                actor.Active ? actor.LockLeft : 0, actor.Active ? actor.LockLeft : 6912];
            Assert.True(r[5..].SequenceEqual(actual),
                $"Clip {clip}, frame {r[1]} expected {string.Join(',', r[5..])}, got {string.Join(',', actual)}");
        }

        Assert.Equal((length, stalls, rounds, 1), (count, held, shots, hits));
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
