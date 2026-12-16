using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void RoadAttackerDestructionEmitsFourBurstsAtRecordedPositions()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        var player = Target();
        var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
        void Tick()
        {
            car.PreThink();
            car.DoFrame();
            car.PostThink();
        }
        for (int phase = 0; phase < 2; phase++)
        {
            player.Hurt(car, car.Health);
            Tick();
            Tick();
        }
        player.Hurt(car, car.Health);
        Tick();
        var origin = car.Origin;
        var expected = new List<Vector>();
        for (int tick = 1; tick <= 15; tick++)
        {
            Tick();
            int? offset = tick switch { 1 => 0, 5 => -16, 10 => 8, 15 => -8, _ => null };
            if (offset.HasValue)
                expected.Add(origin.RoundToFloor() + (offset.Value, 0));
            Assert.Equal(expected, engine.Entities.OfType<XSharp.Engine.Entities.Effects.ExplosionEffect>()
                .Select(effect => effect.Origin).ToList());
            Assert.Equal(tick == 15, car.MarkedToRemove);
        }
    }

    [Fact]
    public void RoadAttackerClampFollowsCarrierAfterCarReleaseInBothDeliveries()
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        var anchor = Target();
        RoadAttackerClamp clamp = null!;
        int samples = 0;
        foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "clamp.csv")).Skip(1))
        {
            var r = Array.ConvertAll(line.Split(','), int.Parse);
            anchor.Origin = (r[2] + 0.75, r[3] + 0.5);
            if (r[1] == 0)
            {
                var car = engine.Entities.Create<RoadAttacker>(new
                {
                    Origin = anchor.Origin - new Vector(0, 48),
                    Carrier = engine.Entities.GetReferenceTo(anchor)
                }).Target;
                car.Spawn();
                car.CreateResources();
                car.NotifySpawn();
                car.PostSpawn();
                clamp = Assert.Single(engine.Entities.OfType<RoadAttackerClamp>(), c => !c.MarkedToRemove);
                clamp.NotifySpawn();
                clamp.PostSpawn();
            }
            else
            {
                clamp.PreThink();
                clamp.DoFrame();
                clamp.PostThink();
            }
            Assert.Equal(r[4] == 0, clamp.MarkedToRemove);
            if (!clamp.MarkedToRemove)
            {
                int[] actual = [clamp.Phase, clamp.Step, clamp.Extension, clamp.Image,
                    clamp.Origin.X.Floor(), clamp.Origin.Y.Floor()];
                Assert.True(actual.SequenceEqual(r[5..]), $"Expected {line}, actual {string.Join(',', actual)}");
            }
            samples++;
        }
        Assert.Equal(340, samples);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void RoadAttackerShellSkipsContactDuringHitStun(int stages)
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        var player = Target();
        var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
        void Tick()
        {
            car.PreThink();
            car.DoFrame();
            car.PostThink();
        }
        for (int i = 0; i < stages; i++)
        {
            player.Hurt(car, car.Health);
            Tick();
            Tick();
        }
        Assert.Equal(CollisionData.SOLID, car.CollisionData);
        var start = car.Origin;
        player.Hurt(car, 1);
        // $81:DCFC checks the phase after the chassis updates.
        foreach (int offset in new[] { -2, 0, -2 })
        {
            Tick();
            Assert.Equal(start + (offset, 0), car.Origin);
            Assert.Equal(CollisionData.NONE, car.CollisionData);
        }
        Tick();
        Assert.Equal(start + (-1, 0), car.Origin);
        Assert.Equal(CollisionData.SOLID, car.CollisionData);
    }

    [Fact]
    public void RoadAttackerDeckTracksTheShellAcrossDriverLossAndStopping()
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        var player = Target();
        var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
        void Tick()
        {
            car.PreThink();
            car.DoFrame();
            car.PostThink();
        }
        void Deck(int width, int top)
        {
            Assert.Equal(width, car.Hitbox.Width.Floor());
            Assert.Equal(top, (car.Hitbox.Top - car.Origin.Y - car.BodyOffset).Floor());
        }
        player.Hurt(car, car.Health);
        Tick();
        Deck(58, -8);
        Tick();
        Deck(56, -5);
        player.Hurt(car, car.Health);
        Tick();
        Deck(56, -5);
        Tick();
        Deck(56, -3);
    }

    [X1RomFact]
    public void RoadAttackerIntroEventExportsOneCarrierAtTheNativePlacement()
    {
        var writer = new XSharp.Exporter.LevelWriter();
        writer.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!, 0);
        using var memory = new MemoryStream();
        writer.Save(memory);
        memory.Position = 0;
        using var zip = new System.IO.Compression.ZipArchive(memory);
        using var entities = System.Text.Json.JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        var carrier = Assert.Single(entities.RootElement.EnumerateArray(),
            e => e.GetProperty("ClassName").GetString() == "logic_road_attacker_carrier");
        var origin = carrier.GetProperty("Properties").GetProperty("origin");
        Assert.Equal("6848", origin.GetProperty("x").GetString());
        Assert.Equal("384", origin.GetProperty("y").GetString());
    }

    [Fact]
    public void RoadAttackerCarrierWaitsForPlayerThenCreatesLinkedVehicles()
    {
        Prepare(typeof(RoadAttacker));
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = new Box(0, 256, 7168, 224);
        ((Entity)engine.Camera).Origin = (7009, 384);
        var type = typeof(RoadAttackerCarrier);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var player = Target();
        player.Origin = (7007, 436);
        var carrier = engine.Entities.Create<RoadAttackerCarrier>(new { Origin = new Vector(6848, 384) }).Target;
        carrier.Spawn();
        carrier.NotifySpawn();
        carrier.PostSpawn();
        void Advance()
        {
            carrier.PreThink();
            carrier.DoFrame();
            carrier.PostThink();
        }
        Advance();
        Assert.Equal(0, engine.CameraConstraintsBox.Left.Floor());
        player.Origin = (7008, 436);
        Advance();
        Assert.Equal(6976, engine.CameraConstraintsBox.Left.Floor());
        Assert.Equal(7680, engine.CameraConstraintsBox.Right.Floor());
        Assert.Equal(256, engine.CameraConstraintsBox.Top.Floor());
        Assert.Equal(480, engine.CameraConstraintsBox.Bottom.Floor());
        for (int i = 0; i < 650; i++)
            Advance();
        var cars = engine.Entities.OfType<RoadAttacker>().ToArray();
        Assert.Equal(2, cars.Length);
        Assert.All(cars, car =>
        {
            Assert.Same(carrier, car.Carrier.Target);
            Assert.False(car.SpawnOnNear);
            Assert.False(car.Respawnable);
        });
    }

    [Fact]
    public void RoadAttackerRequiresPlayerOnApproachSideAndSupportAtSixteenPixels()
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        var player = Target();
        var car = engine.Entities.Create<RoadAttacker>(new { Origin = new Vector(160, 176) }).Target;
        player.Origin = (160.75, 100);
        Assert.True(car.CanSpawnFromProximity());
        player.Origin = (161, 100);
        Assert.False(car.CanSpawnFromProximity());
        player.Origin = (100, 100);
        var unsupported = engine.Entities.Create<RoadAttacker>(new { Origin = new Vector(160, 175) }).Target;
        Assert.False(unsupported.CanSpawnFromProximity());
    }

    [Fact]
    public void RoadAttackerRidesMovingAnchorThenReleasesWithRecordedSpeed()
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        var anchor = Target();
        var car = engine.Entities.Create<RoadAttacker>(new
        {
            Origin = new Vector(150.25, 80.5),
            Carrier = engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Sprite>(anchor)
        }).Target;
        car.Spawn();
        car.CreateResources();
        car.NotifySpawn();
        car.PostSpawn();
        car.KillOnOffscreen = false;
        for (int i = 1; i <= 102; i++)
        {
            anchor.Origin = (150 + i, 100);
            car.PreThink();
            car.DoFrame();
            car.PostThink();
            if (i == 68)
                Assert.Equal(new Vector(218.25, 120.5), car.Origin);
        }
        Assert.Equal(new Vector(220.25, 120.5), car.Origin);
        Assert.Equal(-570, car.Velocity.X.RawValue >> 8);
        Assert.Empty(engine.Entities.OfType<RoadAttackerShot>());
    }

    [X1RomFact]
    public void RoadAttackerSourceChecksPlayerSideGroundSlotCountAndWorldBottom()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(Convert.FromHexString("A50538EDAD0BE2209030A910852A642922A09084C9349022"), rom.Read(0x81D5D9, 24));
        Assert.Equal(Convert.FromHexString("22D0A184C000F016C004B016"), rom.Read(0x81D5F1, 12));
        Assert.Equal(Convert.FromHexString("C98001B007A508C90003900C"), rom.Read(0x81D5A4, 12));
    }

    [Theory]
    [InlineData(483.9, 767, false)]
    [InlineData(484, 100, true)]
    [InlineData(100, 768, true)]
    [InlineData(100, -1, true)]
    public void RoadAttackerRetiresAtIntegerDistanceOrWorldBottom(double x, int y, bool removed)
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        Target().Origin = (100.75, 100);
        var car = engine.Entities.Create<RoadAttacker>(new { Origin = new Vector(x, y) }).Target;
        car.Spawn();
        car.CreateResources();
        car.NotifySpawn();
        car.PostSpawn();
        car.KillOnOffscreen = true;
        car.PreThink();
        car.DoFrame();
        Assert.Equal(removed, car.MarkedToRemove);
    }

    [Fact]
    public void RoadAttackerRejectsThirdCarIncludingPendingSpawns()
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        Target();
        RoadAttacker Car(int x) => engine.Entities.Create<RoadAttacker>(new { Origin = new Vector(x, 176) }).Target;
        var first = Car(160);
        var second = Car(240);
        var third = Car(320);
        Assert.True(first.CanSpawnFromProximity());
        first.Spawn();
        Assert.True(second.CanSpawnFromProximity());
        second.Spawn();
        Assert.False(third.CanSpawnFromProximity());
        first.Kill();
        Assert.True(third.CanSpawnFromProximity());
    }
}
