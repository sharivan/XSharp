using System.Runtime.CompilerServices;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Shot = XSharp.Bosses.X2.FlameStagProjectile;
using static XSharp.Bosses.X2.FlameStagControl;
using static XSharp.Bosses.X2.FlameStagTerrain;

namespace XSharp.Tests;

public sealed class X2FlameStagTerrainTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the supplied X2 image.";
        }
    }

    [SourceFact]
    public void SourceUsesSharedBodyTerrainAndSamplesTheGrabBeforeTheBody()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        foreach (int address in new[] { 0x06D044, 0x06D04E, 0x06D058, 0x06D062 })
            Descriptor(address, 0, 5, 10, 19, 6);
        Descriptor(0x06E10E, 0, 0, 9, 6, 3);
        Descriptor(0x06E118, 254, 0, 6, 9, 3);
        Assert.Equal(0x00D98D, rom.Number(0x04C849, 3));
        Assert.Equal(40, rom.Number(0x04C855));
        Assert.Equal(0x08CB5C, rom.Number(0x04C859, 3));
        Assert.Equal(0xF400, rom.Number(0x04C884, 2));
        Assert.Equal(0x08CD5E, rom.Number(0x04C88F, 3));
        Assert.Equal(4, rom.Number(0x08CDE5, 2));
        Assert.Equal(0x08CD5E, rom.Number(0x07EBAB, 3));
        Assert.Equal(0x08CD5E, rom.Number(0x07EBAF, 3));

        void Descriptor(int address, params int[] terrain)
        {
            for (int i = 0; i < terrain.Length; i++)
                Assert.Equal(terrain[i], rom.Number(address + 5 + i));
        }
    }

    [Theory]
    [InlineData(4, 3456, -1, 0, 89)]
    [InlineData(4, 3456, 0, 0, 89)]
    [InlineData(4, 3456, 1, 101, 101)]
    [InlineData(12, 1322, -3, 0, 89)]
    [InlineData(12, 1328, 1, 0, 89)]
    public void AirborneDefeatRegistersOnTheFirstJointFloorVisit(int stage, int x, int delta, int playerFloor, int registration)
    {
        // X2 USA, $04:C250. Begin at the vulnerable receiver 128 pixels
        // above each floor. The rematch cases face both ways near the left wall.
        int floor = stage == 4 ? 688 : 1472;
        int startY = floor - 128;
        var map = Arena(stage.ToString("D2"));
        var body = new FlameStagControl((byte)stage);
        typeof(FlameStagControl).GetProperty(nameof(body.Mode))!.SetValue(body, Behavior.Decide);
        typeof(FlameStagControl).GetProperty(nameof(body.X256))!.SetValue(body, x << 8);
        typeof(FlameStagControl).GetProperty(nameof(body.Y256))!.SetValue(body, startY << 8);
        typeof(FlameStagControl).GetProperty(nameof(body.Health))!.SetValue(body, (byte)1);
        var room = new Input(x + delta, floor - 17, stage == 4 ? 480 : 1280);
        Contact Terrain(Probe probe) => Resolve(probe, map);
        body.Advance(room with { AcceptedHit = new Hit(0, 0, delta <= 0) }, Terrain);
        Assert.Equal((Behavior.Defeat, Step.Start, Pose.Idle), (body.Mode, body.Phase, body.Animation));
        // At elapsed 155 the actor sees palette status 2 (cyan).
        for (int t = 1; t <= registration + 155; t++)
        {
            var step = body.Advance(room with
            {
                PlayerGrounded = t >= playerFloor,
                DefeatEffectStatus = t <= registration ? (byte)0 : X2DefeatPalette.Status(t - registration - 1)
            }, Terrain);
            Assert.Equal(t == 1, step.Signals.HasFlag(Signal.Freeze));
            Assert.Equal(t == 61, step.Signals.HasFlag(Signal.BeginEffect));
            Assert.Equal(t == registration, step.Signals.HasFlag(Signal.RequestExplosion));
            Assert.Equal(delta > 0, body.FacingRight);
            Assert.Equal(Pose.Hurt, body.Animation);
            Assert.Equal(x << 8, body.X256);
            Assert.Equal(0, body.Horizontal);
            int pose = FlameStagAnimation.Pose(body.Animation, body.AnimationAge);
            Assert.Equal(t < 6 ? 51 : 52, pose);
            if (t < 89)
            {
                int falls = System.Math.Max(0, t - 61);
                Assert.Equal((startY << 8) + falls * (falls + 1) * 32, body.Y256);
                Assert.Equal(-64 * falls, body.Upward);
            }
            else
            {
                Assert.Equal(floor - 25, body.Y);
                Assert.Equal(t < registration ? Step.BeginEffect : Step.WaitForCue, body.Phase);
                if (t >= registration) Assert.Equal(0, body.Upward);
                // $10:9A85 keeps the last opaque row of the hurt pose
                // at Y+18 while the grounded collision box reaches Y+24.
                var cut = FlameStagAtlas.Body(pose);
                Assert.Equal(floor - 1, body.Y + FlameStagContact.CollisionBox(body.Collider).Bottom.Floor());
                Assert.Equal(floor - 7, body.Y + cut.Height - cut.HotspotY - 1);
            }
        }
    }

    [Theory]
    [InlineData("04", 3344, 3568, 688)]
    [InlineData("12", 1312, 1504, 1472)]
    public void BothRoomsSeparateTheGrabImpactFromTheBodyLanding(string stage, int left, int right, int floor)
    {
        var map = Arena(stage);
        int x = (left + right) / 2;
        Assert.False(SolidBelowGrab(x, floor - 41, map));
        Assert.True(SolidBelowGrab(x, floor - 40, map));
        Assert.Equal(CollisionData.SOLID, map(x, floor));
        foreach (var shape in Enum.GetValues<Shape>())
        {
            Contact Drop(int y) => Resolve(new(x << 8, (y - 1) << 8, x << 8, (y << 8) + 193, -256, true, shape), map);
            Assert.False(Drop(floor - 40).Floor);
            Assert.False(Drop(floor - 29).Floor);
            var landing = new Contact(x << 8, ((floor - 25) << 8) + 193, Floor: true);
            Assert.Equal(landing, Drop(floor - 28));
            Assert.Equal(landing, Drop(floor - 24));
        }

        int y = floor - 25;
        Assert.Equal(new Contact(((left + 10) << 8) + 32, y << 8, true, true),
            Resolve(new((left + 11) << 8, y << 8, ((left + 9) << 8) + 32, y << 8, 0, true, Shape.Dash), map));
        Assert.Equal(new Contact(((right - 11) << 8) + 224, y << 8, true, true),
            Resolve(new((right - 12) << 8, y << 8, ((right - 10) << 8) + 224, y << 8, 0, false, Shape.Air), map));
    }

    [Fact]
    public void DoorIsSolidButRawGrabTestAlsoAcceptsNonblockingMaterials()
    {
        var map = Arena("04");
        Assert.Equal(CollisionData.DOOR, map(3343, 407));
        Assert.True(Resolve(new(3354 << 8, 407 << 8, 3353 << 8, 407 << 8, 0, true, Shape.Standing), map).Wall);
        Assert.True(SolidBelowGrab(100, 60, (x, y) => (x, y) == (100, 100) ? CollisionData.WATER : CollisionData.NONE));
        Assert.True(SolidBelowGrab(100, 60, (_, _) => (CollisionData)0x40));
    }

    [Fact]
    public void SideUsesActualMotionAndBottomInsetBeforeCorrectedFootTests()
    {
        var samples = new List<(int, int)>();
        CollisionData Sample(int x, int y)
        {
            samples.Add((x, y));
            return (x, y) is (112, 118) or (91, 128) ? CollisionData.SOLID : CollisionData.NONE;
        }

        Assert.Equal(new Contact(101 << 8, 103 << 8, true, true),
            Resolve(new(101 << 8, 99 << 8, 102 << 8, 100 << 8, -256, false, Shape.Carry), Sample));
        Assert.Equal(new[] { (112, 105), (112, 92), (112, 118), (101, 128), (91, 128) }, samples);
    }

    [Fact]
    public void RisingFractionWithoutIntegerMovementChecksTheCeilingOnly()
    {
        Assert.Equal(new Contact((100 << 8) + 64, (110 << 8) + 96),
            Resolve(new(100 << 8, (109 << 8) + 112, (100 << 8) + 64, (109 << 8) + 96, 16, true, Shape.Air),
                (x, y) => (x, y) == (110, 95) ? CollisionData.SOLID : CollisionData.NONE));
    }

    [Theory]
    [InlineData("04", 3344, 3568, 688)]
    [InlineData("12", 1312, 1504, 1472)]
    public void FirstShotFloatsOntoFloorAndSecondShotClimbsEitherWall(string stage, int left, int right, int floor)
    {
        var map = Arena(stage);
        int y = (floor - 10) << 8;
        var first = new Shot.Probe(((right - 9) << 8) + 17, y + 75, 0x500, -16, new Box(-9, -6, 18, 12));
        var corner = ResolveProjectile(first, map);
        Assert.Equal(new Shot.Collision(((right - 10) << 8) + 17, ((floor - 7) << 8) + 75, true, true), corner);
        Assert.False(ResolveProjectile(first with { Y256 = first.Y256 - 256 }, map).Floor);

        foreach (bool toRight in new[] { true, false })
        {
            int x = toRight ? right - 8 : left + 7;
            var second = new Shot.Probe((x << 8) + 29, (floor - 96) << 8, toRight ? 0x500 : -0x500,
                40, new Box(toRight ? -4 : -8, -9, 12, 18));
            var wall = ResolveProjectile(second, map);
            int stop = toRight ? right - 9 : left + 8;
            Assert.Equal(new Shot.Collision((stop << 8) + 29, second.Y256, true), wall);
            var climb = second with { X256 = wall.X256, Horizontal = 0, Upward = 0x500 };
            Assert.Equal(new Shot.Collision(wall.X256, wall.Y256), ResolveProjectile(climb, map));
        }
    }

    [Fact]
    public void ProjectileCeilingCorrectionLeavesItsCenterOffsetAndFractionsIntact()
    {
        var probe = new Shot.Probe((110 << 8) + 199, (40 << 8) + 27, 0, 0x500, new Box(-8, -9, 12, 18));
        var hit = ResolveProjectile(probe, (x, y) => (x, y) == (102, 31) ? CollisionData.SOLID : CollisionData.NONE);
        Assert.Equal(new Shot.Collision(probe.X256, (41 << 8) + 27, Ceiling: true), hit);
    }

    [Fact]
    public void RematchSlamReleasesThePlayerBeforeTheBodyLands()
    {
        var map = Arena("12");
        var body = new FlameStagControl(12);
        var samples = new List<int>();
        var room = new Input(1352, 1455, 1264)
        {
            Random = 8, Frame = 1,
            CheckBelowGrab = (x, y) =>
            {
                samples.Add(y);
                return SolidBelowGrab(x, y, map);
            }
        };
        Output Advance() => body.Advance(room with
        {
            AcceptedContact = body.Mode == Behavior.Grab && body.Phase is Step.Rush or Step.Apex
        }, p => Resolve(p, map));

        for (int i = 0; i < 800 && body.Phase != Step.Slam; i++) Advance();
        Assert.Equal((Behavior.Grab, Step.Slam), (body.Mode, body.Phase));
        Assert.True(Advance().Signals.HasFlag(Signal.AttachPlayer));
        Assert.Empty(samples);
        for (int i = 0; i < 64; i++)
        {
            int previous = body.Y;
            var frame = Advance();
            if (!frame.Signals.HasFlag(Signal.SlamDamage))
                continue;
            Assert.True(previous < 1432);
            Assert.Equal(body.Y, samples[^1]);
            Assert.InRange(body.Y, 1432, 1443);
            Assert.Equal(Step.Slam, body.Phase);
            Assert.True(frame.Signals.HasFlag(Signal.ReleasePlayer | Signal.Shake));
            Assert.False(frame.Signals.HasFlag(Signal.AttachPlayer));
            Assert.Equal(5, frame.RequestedPlayerDamage);
            int count = samples.Count;
            var landed = Advance();
            Assert.Equal((Step.Land, Pose.Slam, 1447), (body.Phase, body.Animation, body.Y));
            Assert.True(landed.Signals.HasFlag(Signal.Shake));
            Assert.False(landed.Signals.HasFlag(Signal.SlamDamage));
            Assert.Equal(count, samples.Count);
            return;
        }
        Assert.Fail("No player impact while descending through the rematch room.");
    }

    [Theory]
    [InlineData(4, 3384, 688, 25, 3557, 624, 64, 17, 3480, 128, 128)]
    [InlineData(12, 1352, 1472, 21, 1493, 1384, 192, 22, 1394, 0, 0)]
    public void EntryHitsTheWallAndReboundsOntoThePackagedFloor(int stage, int playerX, int floor,
        int outbound, int wallX, int wallY, int wallFraction, int inbound, int landX, int landFractionX, int landFractionY)
    {
        var map = Arena(stage.ToString("D2"));
        var body = new FlameStagControl((byte)stage);
        var room = new Input(playerX, floor - 17, floor - 208);
        void Advance() => body.Advance(room, p => Resolve(p, map));
        Advance();
        Advance();
        for (int i = 1; i < outbound; i++) Advance();
        Assert.Equal(Step.Enter, body.Phase);
        Advance();
        Assert.Equal((Step.Wall, Pose.Wall, wallX << 8, (wallY << 8) + wallFraction),
            (body.Phase, body.Animation, body.X256, body.Y256));
        for (int i = 0; i < 15; i++) Advance();
        Assert.Equal(Step.Enter, body.Phase);
        Assert.Equal(-0x480, body.Horizontal);
        Assert.Equal(0, body.Upward);
        for (int i = 1; i < inbound; i++) Advance();
        Assert.Equal(Step.Enter, body.Phase);
        Advance();
        Assert.Equal((Step.Land, Pose.Land, (landX << 8) + landFractionX, ((floor - 25) << 8) + landFractionY),
            (body.Phase, body.Animation, body.X256, body.Y256));
        Assert.Equal(-64 * inbound, body.Upward);
    }

    private static Func<int, int, CollisionData> Arena(string stage, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!,
            "..", "XSharp.LevelSandbox", "Assets", "Levels", "X2", stage + ".xlevel"));
        var data = LevelPackage.Read(stream).Entries;
        var layout = data["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = data["scenes/scenes.json"];
        var blocks = data["blocks/blocks.json"];
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        return (x, y) =>
        {
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            return (CollisionData)maps[map].GetProperty("collision").GetByte();
        };
    }
}
