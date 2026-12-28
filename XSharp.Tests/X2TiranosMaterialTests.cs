using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(8, 14, 1891.125, 457, 1901.125, -1.5)]
    [InlineData(18, 8, 1883.5, 682, 1881.5, 1.5)]
    public void X2TiranosLandsAndTracksBothSidesOfTheRabbitWalkway(
        int placement, int landing, double floor, int finalX, double finalY, double finalSpeed)
    {
        Prepare(typeof(Tiranos));
        var package = X2EncounterTerrain("08", new Box(400, 1824, 384, 128));
        var record = package.Entries["events/native.json"][placement];
        Assert.Equal(0x3F, record.GetProperty("id").GetInt32());
        int x = record.GetProperty("x").GetInt32(), y = record.GetProperty("y").GetInt32();
        engine.Camera.SetOrigin(x, y, false);
        var body = engine.Entities.Create<Tiranos>(new { Origin = new Vector(x, y) }).Target;
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        for (int t = 1; t < landing; ++t)
        {
            VisitTiranos(body);
            Assert.Equal(new Vector(0, t / 8.0), body.Velocity);
        }
        VisitTiranos(body);
        Assert.Equal(new Vector(x, floor), body.Origin);
        Assert.Equal(new Vector(-1.5, 0), body.Velocity);
        for (int t = landing + 1; t <= 40; ++t) VisitTiranos(body);
        Assert.Equal(new Vector(finalX, finalY), body.Origin);
        Assert.Equal(new Vector(finalSpeed, 0), body.Velocity);
    }

    [Fact]
    public void X2TiranosStopsOnTheDescentBeforeFiringAllThreeShots()
    {
        X2EncounterTerrain("08", new Box(640, 1824, 160, 128));
        var motion = new TiranosMotion((688, 1880), Direction.LEFT);
        CollisionData Material(int x, int y) =>
            engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData
                ?? CollisionData.NONE;
        for (int i = 0; i < 70; i++) motion.Advance(null, Material, 0);
        Assert.Equal(new Vector(727, 1893.5), motion.Origin);
        var launches = new List<int>();
        for (int t = 71; t <= 130; ++t)
        {
            if (motion.Advance((775, 1893), Material, 0)) launches.Add(t);
            Assert.Equal(new Vector(728, 1893.5), motion.Origin);
            Assert.Equal(new Vector(t == 71 ? 1.5 : 0, 0), motion.Velocity);
            if (t <= 73) Assert.Equal(t switch { 71 => 1, 72 => 0, _ => 11 }, motion.Frame);
        }
        Assert.Equal(new[] { 94, 106, 118 }, launches);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2TiranosRecycledWalkwaySlotRefreshesTheRampOnlyAfterAllocatingTheRound(bool full)
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(Tiranos));
        X2EncounterTerrain("08", new Box(400, 1824, 208, 128));
        var player = Target();
        player.Origin = (600, 1894);
        engine.StageSize = (256, 224);
        engine.Camera.SetOrigin(496, 1880, false);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x3F, engine, 0, (496, 1880), out var actor));
        var body = Assert.IsType<Tiranos>(actor);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        var ram = new byte[8192];
        ram[0xD18 + 7] = 128;
        dispatcher.ImportInitialEnemyPool(ram);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(body.Spawning);
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(new Vector(496, 1880.5), body.Origin);
        if (full)
        {
            IX2ProjectileSlotSource slots = dispatcher;
            for (int i = 0; i < 8; i++)
                Assert.True(slots.ReserveProjectile(new Scriver { Index = 500 + i }, out _));
        }

        for (int t = 1; t <= 48; t++)
        {
            if (t == 26) player.Origin = (432, 1894);
            VisitTiranos(body);
            if (t == 14) Assert.Equal(new Vector(496, 1891.625), body.Origin);
            if (t >= 26) Assert.Equal(new Vector(478, 1895.625), body.Origin);
        }
        Assert.Empty(engine.Entities.OfType<TiranosProjectile>());
        VisitTiranos(body);
        Assert.Equal(6, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Assert.Equal(new Vector(478, full ? 1895.625 : 1896.625), body.Origin);
        if (full) Assert.Empty(engine.Entities.OfType<TiranosProjectile>());
        else Assert.Equal(new Vector(478, 1897), Assert.Single(engine.Entities.OfType<TiranosProjectile>()).Origin);
    }

    public static IEnumerable<object[]> TiranosPatrolTraces() => ReadTiranosTraces();

    private static IEnumerable<object[]> ReadTiranosTraces([CallerFilePath] string source = "")
    {
        string path = Path.Combine(Path.GetDirectoryName(source)!, "..", "docs", "parity",
            "native-code", "x2", "tiranos-patrol.csv");
        foreach (string line in File.ReadLines(path).Skip(1))
        {
            var row = line.Split(',');
            yield return [row[0], int.Parse(row[1]), int.Parse(row[2]), int.Parse(row[3]),
                int.Parse(row[4]), int.Parse(row[5]), row[6]];
        }
    }

    [Theory]
    [MemberData(nameof(TiranosPatrolTraces))]
    public void X2TiranosMatchesTheNativePatrolOnEveryPlacement(
        string stage, int placement, int x, int y, int subtype, int landing, string expected)
    {
        int descent = (landing * (landing + 1) / 16 + 15) & ~15;
        var package = X2EncounterTerrain(stage, new Box(x - 240, (y & ~15) - 64, 480, 160 + descent));
        var record = package.Entries["events/native.json"][placement];
        Assert.Equal((3, 0x3F, x, y, subtype), (record.GetProperty("type").GetInt32(),
            record.GetProperty("id").GetInt32(), record.GetProperty("x").GetInt32(),
            record.GetProperty("y").GetInt32(), record.GetProperty("subtype").GetInt32()));
        var motion = new TiranosMotion((x, y), (subtype & 64) == 0 ? Direction.LEFT : Direction.RIGHT);
        CollisionData Material(int px, int py) =>
            engine.World.ForegroundLayout.GetMapFrom(new Vector(px, py) + Consts.WORLD_OFFSET)?.CollisionData
                ?? CollisionData.NONE;
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        for (int t = 1; t <= 140; t++)
        {
            Assert.False(motion.Advance(null, Material, 0));
            Assert.Equal(t < landing, motion.Phase == TiranosPhase.Fall);
            writer.Write(motion.Origin.X.RawValue >> 8);
            writer.Write(motion.Origin.Y.RawValue >> 8);
            writer.Write((short)(motion.Velocity.X.RawValue >> 8));
            writer.Write((short)(motion.Velocity.Y.RawValue >> 8));
            writer.Write((byte)motion.Phase);
            writer.Write(motion.Facing == Direction.RIGHT);
            writer.Write((byte)motion.Frame);
        }
        Assert.Equal(expected, Convert.ToHexStringLower(SHA256.HashData(bytes.ToArray())));
    }

    [Fact]
    public void X2TiranosCrossesTheLadderTopBeforeTurningAtTheSolidWall()
    {
        Prepare(typeof(Tiranos));
        Floor();
        // Gator Capsule at Y=735, translated by (992,560). The $13 cell
        // is the ladder top at (1072,752). The wall ends at X=1055.
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((80, 192), CollisionData.TOP_LADDER);
        layout.AddMap((48, 160), CollisionData.SOLID);
        layout.AddMap((48, 176), CollisionData.SOLID);
        var body = engine.Entities.Create<Tiranos>(new { Origin = new Vector(110, 176) }).Target;
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();

        VisitTiranos(body);
        Assert.Equal(new Vector(110, 175.125), body.Origin);
        for (int i = 1; i <= 22; i++)
        {
            VisitTiranos(body);
            Assert.Equal(new Vector(110 - 1.5 * i, 175.125), body.Origin);
        }

        // $08:CF7D clips the leading side after the next step and retains X's fraction.
        VisitTiranos(body);
        Assert.Equal(new Vector(77.5, 175.125), body.Origin);
        VisitTiranos(body);
        Assert.Equal(new Vector(77.5, 175.125), body.Origin);
    }
}
