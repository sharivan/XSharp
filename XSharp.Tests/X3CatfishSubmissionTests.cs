using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void TheRotorAndBothArcsSubmitAfterTheirOwnerAndBeforeTheCrawlingBody(bool slots, bool crabFirst)
    {
        PrepareEventSpawning();
        Floor();
        Prepare(typeof(Crablaster));
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        if (slots) EnableX3ProjectileSlots();
        var crab = engine.Entities.Create<Crablaster>(new { Origin = new Vector(148, 100) }).Target;
        var body = engine.Entities.Create<EarthCommander>(new { Origin = new Vector(100, 100) }).Target;

        void SpawnBody(Sprite actor)
        {
            actor.Spawn();
            actor.CreateResources();
            engine.CompleteGameplaySpawns();
        }
        if (crabFirst) SpawnBody(crab);
        SpawnBody(body);
        if (!crabFirst) SpawnBody(crab);
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        TickEarthCommander(rotor);
        // Eight decrements are followed by the zero branch.
        TickEarthCommander(body, 9);
        engine.CompleteGameplaySpawns();
        var arcs = engine.Entities.OfType<EarthCommanderArc>().OrderByDescending(a => a.Mirrored).ToArray();
        Assert.Equal(2, arcs.Length);
        if (slots)
        {
            Assert.Equal(0x1318, rotor.CameraEventSlotAddress);
            Assert.Equal(0x1358, arcs[0].CameraEventSlotAddress);
            Assert.Equal(0x1398, arcs[1].CameraEventSlotAddress);
        }
        foreach (var arc in arcs) TickEarthCommander(arc, 2);

        // $00:DC59 submits the hostile projectile pool before $00:DCC0
        // sweeps enemies. $03:8F70 packs queue 4 before queue 6. Convert
        // that order to the reverse order used for painting in one layer.
        var observed = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        engine.ObserveMovieDrawQueues(observed);
        Sprite[] expected = [crab, arcs[1], arcs[0], rotor, body];
        Assert.Equal(expected, expected.OrderBy(a => observed[a].Order).ToArray());
        foreach (var actor in expected)
        {
            Assert.Equal(0, observed[actor].Layer);
            Assert.Equal(actor.Priority, observed[actor].Order);
            Assert.Equal((byte)2, actor.OriginalObjectPriority);
            Assert.Equal(actor == crab ? (byte)6 : (byte)5, actor.OriginalObjectPalette);
            Assert.Equal(actor == body ? (byte)4 : (byte)6, actor.ReleasedQueue);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CrablasterSparksUseTheEarlierQueueEvenWhenLaunchedAfterTheBody(bool slots)
    {
        PrepareEventSpawning();
        Floor();
        Prepare(typeof(Crablaster));
        if (slots) EnableX3ProjectileSlots();
        var body = engine.Entities.Create<Crablaster>(new { Origin = new Vector(100, 100) }).Target;
        body.Spawn();
        body.CreateResources();
        engine.CompleteGameplaySpawns();
        AdvanceCrablaster(body, 48);
        engine.CompleteGameplaySpawns();
        var sparks = engine.Entities.OfType<CrablasterShot>().OrderBy(s => s.Side).ToArray();
        Assert.Equal(2, sparks.Length);
        var observed = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        engine.ObserveMovieDrawQueues(observed);
        Assert.True(observed[body].Order < observed[sparks[1]].Order);
        Assert.True(observed[sparks[1]].Order < observed[sparks[0]].Order);
        foreach (var spark in sparks)
        {
            Assert.Equal(observed[body].Layer, observed[spark].Layer);
            Assert.Equal((byte)2, spark.OriginalObjectPriority);
            Assert.Equal((byte)6, spark.OriginalObjectPalette);
            Assert.Equal((byte)4, spark.ReleasedQueue);
        }
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Frost Shield", 5516, 3383, 3265, 2148, 2178, 1331, 0)]
    [InlineData("Tornado Fang", 2036, 517, 513, 292, 522, 439, 10)]
    public void RetainedProjectileSlotsReadTheCurrentOwnerAndSelector(string title, int frames,
        int bodies, int rotors, int arcs, int crabs, int sparks, int flashes)
    {
        // Check the byte fields at every sampled endpoint, including
        // repeated and interrupted lists. This does not count OAM uploads
        // or prove the display window. The damage flash has its own clock.
        var directory = Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!;
        using var input = File.OpenRead(Path.Combine(directory, title, "scene-memory.bin"));
        Assert.Equal((long)frames * 8192, input.Length);
        Sprite[] actors = [new EarthCommander(), new EarthCommanderRotor(),
            new EarthCommanderArc(), new Crablaster(), new CrablasterShot()];
        int[] submitted = new int[actors.Length];
        byte[] memory = new byte[8192];
        int damageRows = 0;
        for (int sample = 0; sample < frames; sample++)
        {
            input.ReadExactly(memory);
            for (int slot = 0x1318; slot < 0x1518; slot += 64)
                Check(slot, memory[slot + 10] switch { 3 => 1, 4 => 2, 9 => 4, _ => -1 });
            for (int slot = 0x0D18; slot < 0x10D8; slot += 64)
                Check(slot, memory[slot + 10] switch { 6 => 0, 0x11 => 3, _ => -1 });
        }
        Assert.Equal(new[] { bodies, rotors, arcs, crabs, sparks }, submitted);
        Assert.Equal(flashes, damageRows);

        void Check(int slot, int index)
        {
            if (index < 0 || memory[slot] == 0 || (memory[slot + 14] & 128) == 0) return;
            var sprite = actors[index];
            var attributes = memory[slot + 17];
            Assert.Equal(memory[slot + 18], sprite.ReleasedQueue);
            Assert.Equal((byte)(attributes >> 4 & 3), sprite.OriginalObjectPriority);
            if ((attributes & 14) == 0)
                damageRows++;
            else
                Assert.Equal((byte)(attributes >> 1 & 7), sprite.OriginalObjectPalette);
            submitted[index]++;
        }
    }
}
