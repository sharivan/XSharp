using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class IntroRoadAttackerTests
{
    [Theory]
    [InlineData(6, 14)]
    [InlineData(6, 8)]
    public void StunContactIncludesEveryEdgeAndCornerAfterMovement(int halfWidth, int halfHeight)
    {
        var shot = new IntroStunMotion(new Vector(128.75, 128.25)) { Horizontal = 512 };
        shot.Advance(Vector.NULL_VECTOR);
        int contacts = 0;
        for (int y = -halfHeight - 9; y <= halfHeight + 9; y++)
        for (int x = -halfWidth - 9; x <= halfWidth + 9; x++)
        {
            var center = new Vector(130.25 + x, 128.75 + y);
            bool inside = System.Math.Abs(x) <= halfWidth + 8 && System.Math.Abs(y) <= halfHeight + 8;
            Assert.False(shot.Touches(center, halfWidth, halfHeight, previouslyVisible: false));
            bool touches = shot.Touches(center, halfWidth, halfHeight, previouslyVisible: true);
            Assert.Equal(inside, touches);
            if (touches)
                contacts++;
        }
        Assert.Equal((2 * halfWidth + 17) * (2 * halfHeight + 17), contacts);
    }

    [Theory]
    [InlineData(-13, -4, 0, -17)] // TAScar frame 581, relative to the chassis
    [InlineData(16, -4, 0, -17)]
    [InlineData(17, -4, 18, 0)] // equal depth resolves horizontally
    [InlineData(-17, -4, -18, 0)]
    [InlineData(-36, -4, 0, 0)]
    [InlineData(0, 12, 0, 0)] // no downward push
    [InlineData(0, -21, 0, 0)]
    [InlineData(0, -22, 0, 1)] // inclusive contact at the upper edge
    [InlineData(0, -23, 0, 0)]
    public void RoadAttackerNewDeckResolvesShallowestAxis(int x, int y, int dx, int dy)
    {
        var motion = new RoadAttackerMotion((0, 0), false);
        var player = new Vector(x, y) + XSharp.Engine.Consts.HITBOX;
        Assert.Equal(new Vector(dx, dy), RoadAttacker.ResolveDeckContact(player, motion.Deck));
    }

    [Fact]
    public void RoadAttackerCarrierUsesTheRecordedPageTransfersAndBackgroundPivot()
    {
        var initial = Vector.NULL_VECTOR;
        var published = Vector.NULL_VECTOR;
        int pages = 0, held = 0;
        foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "carrier-background.csv")).Skip(1))
        {
            var r = Array.ConvertAll(line.Split(','), int.Parse);
            var camera = new Vector(r[2] + 0.25, r[3] + 0.75);
            var ship = new Vector(r[4] + 0.875, r[5] + 0.5);
            if (r[0] == 4 && r[1] <= 965)
            {
                if (pages == 0)
                    initial = RoadAttackerCarrier.HullScroll(camera, ship);
                published = RoadAttackerCarrier.PageScroll(initial, ++pages);
                Assert.Equal(pages == 35, r[8] == 1);
            }
            else if (r[9] == 0)
                published = RoadAttackerCarrier.HullScroll(camera, ship);
            else
                held++; // No new presentation while the original clock is stalled.
            Assert.Equal(new Vector(r[6], r[7]), published);
        }
        Assert.Equal(35, pages);
        Assert.Equal(19, held);
    }

    [Fact]
    public void RoadAttackerPassengerUsesTheBundledIntroArt()
    {
        var passenger = typeof(RoadAttackerPassenger);
        Assert.True(typeof(XSharp.Engine.Entities.Sprite).IsAssignableFrom(passenger));
        using var art = passenger.Assembly.GetManifestResourceStream("XSharp.Enemies.X1.Assets.Sprites.Enemies.Bosses.X1.Vile.png");
        Assert.NotNull(art);
    }

    private static Func<X1TerrainSample, byte> IntroRoad()
    {
        static string TestDirectory([System.Runtime.CompilerServices.CallerFilePath] string source = "") =>
            Path.GetDirectoryName(source)!;
        using var file = File.OpenRead(Path.Combine(TestDirectory(), "../XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel"));
        var data = XSharp.Engine.IO.LevelPackage.Read(file).Entries;
        var layout = data["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = data["scenes/scenes.json"];
        var blocks = data["blocks/blocks.json"];
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        byte Terrain(X1TerrainSample point)
        {
            int x = point.X, y = point.Y;
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            return maps[map].GetProperty("collision").GetByte();
        }

        return Terrain;
    }

    [Fact]
    public void RoadAttackerPassengerFightsThroughCaptureCamera()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "encounter-opening.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        Assert.Equal(352, rows.Length);
        static Vector Point(int[] row, int index) => new(row[index] / 256.0, row[index + 1] / 256.0);
        var terrain = IntroRoad();
        var armor = new IntroArmorCombat(new RoadAttackerArrival(Point(rows[0], 4)) { Image = 13, ImageTime = 1, Upward = -1408 });
        // Only player movement before impact and incoming hits are external.
        // Start at the original $0BA6 seed at release.
        var random = new XSharp.Engine.RNG((ushort)rows[0][28]);
        var shots = new List<(IntroStunMotion Motion, int Start, bool Right)>();
        IntroCaptureMotion? capture = null;
        int stunned = -1;
        foreach (var r in rows.Skip(2))
        {
            int frame = r[0];
            random.NextValue(); // shared gameplay tick before the projectile and actor pools
            var player = Point(r, 13);
            foreach (var (shot, start, right) in shots)
                if (frame == start + 1)
                    shot.Aim(player, right, random.NextValue());
            if (capture != null)
            {
                capture.Advance(terrain);
                player = capture.Position;
                Assert.Equal((r[17] & 128) != 0, capture.Ready);
            }
            armor.Advance(player.X.Floor(), 2, capture?.Ready == true, () => random.NextValue(), terrain,
                (origin, right) =>
                {
                    var slot = shots.Count == 0 ? new Vector(40 / 256.0, 152 / 256.0) : new Vector(40 / 256.0, 88 / 256.0);
                    shots.Add((new IntroStunMotion(origin + slot), frame, right));
                });
            if (capture != null)
            {
                capture.Grip(armor);
                Assert.Equal(Point(r, 13), capture.Position);
            }
            if (r[12] != 0)
                armor.Hit(1, true);
            int[] actual = [armor.Phase, armor.Step, armor.Position.X.RawValue >> 8, armor.Position.Y.RawValue >> 8,
                armor.Horizontal, armor.Upward, armor.Image, armor.ImageTime, armor.Landed ? 1 : 0];
            Assert.True(actual.SequenceEqual(r[2..11]),
                $"Frame {frame} expected {string.Join(',', r[2..11])}, got {string.Join(',', actual)}");
            Assert.Equal(frame < 692 ? 0 : frame < 792 ? 1 : 2, shots.Count);
            for (int i = 0; i < shots.Count; i++)
            {
                var (shot, start, _) = shots[i];
                int index = 18 + i * 5;
                if (r[index] < 0)
                    continue;
                if (frame > start + 1)
                {
                    shot.Advance(shot.Attached ? capture!.AttachmentPoint : player);
                    if (stunned < 0 && shot.Touches(player, 6, 14, previouslyVisible: frame > start + 2))
                    {
                        stunned = frame;
                        capture = new(player, player.X < armor.Position.X);
                        shot.Attached = true;
                    }
                }
                Assert.Equal(Point(r, index + 1), shot.Position);
                Assert.Equal(r[index] == 2, shot.Attached);
                if (frame > start)
                    Assert.Equal((r[index + 3], r[index + 4]), (shot.Horizontal, shot.Upward));
            }
            Assert.True(random.Value == r[28], $"RNG diverged at frame {frame}");
        }
        Assert.Equal(781, stunned);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void RoadAttackerPassengerPunchExtendsAndWithdrawsWithoutMovingTheBody(int facing)
    {
        var origin = new Vector(100, 414);
        var actor = new IntroArmorCombat(new RoadAttackerArrival(origin));
        var fists = new List<int>();
        for (int i = 0; i < 60; i++)
        {
            actor.Advance(100 + facing * 20, 16, false, () => 1, _ => 0, (_, _) => Assert.Fail("Unexpected shot"));
            Assert.Equal(origin, actor.Position);
            Assert.Equal(facing > 0, actor.Right);
            if (actor.Fist >= 0)
                fists.Add(actor.Fist);
            if (actor.Phase == 4)
                break;
        }
        Assert.Equal(4, actor.Phase);
        Assert.Equal(new[] { 0, 0, 0, 0, 1, 1, 1, 1, 2, 2 }, fists);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void VileLongDashCyclesWindupAndTestsFistsBeforeAdvancing(int facing)
    {
        var origin = new Vector(500, 414);
        var armor = new IntroArmorCombat(new RoadAttackerArrival(origin));
        int draws = 0;
        void Tick() => armor.Advance(500 + facing * 160, 4, false, () => ++draws,
            p => p.Y >= 448 ? (byte)XSharp.Engine.Collision.CollisionData.SOLID : (byte)0,
            (_, _) => Assert.Fail("Unexpected shot"));

        Tick();
        Assert.Equal(0x26, armor.Phase);
        Assert.Equal(facing > 0, armor.Right);
        // $AF:C79F, with a -21 byte loop. No movement on the dispatch
        // that initializes the combo at $83:D314 either.
        int[] windup = [16, 0, 13, 14, 15, 14, 13];
        for (int tick = 0; tick < 60; tick++)
        {
            Tick();
            Assert.Equal((2, windup[tick / 2 % 7], 2 - tick % 2), (armor.Step, armor.Image, armor.ImageTime));
            Assert.Equal((-1, 0, origin), (armor.Fist, armor.Sound, armor.Position));
        }

        Tick();
        Assert.Equal((4, 23, 1, -1, 0x3B), (armor.Step, armor.Image, armor.ImageTime, armor.Fist, armor.Sound));
        Assert.Equal(origin, armor.Position);
        // $AF:C779, including the inactive terminal entry (flags $90).
        int[] images = [23, 24, 24, 25, 25, 24, 24, 23];
        int[] fists = [0, 1, 1, 2, 2, -1, -1, 0];
        for (int move = 1; move <= 63; move++)
        {
            Tick();
            Assert.Equal((images[move % 8], 1 + move % 2, fists[(move - 1) % 8]),
                (armor.Image, armor.ImageTime, armor.Fist));
            Assert.Equal(origin + (facing * move * 4, 0), armor.Position);
            Assert.Equal((0x26, 0, facing * 1024), (armor.Phase, armor.Sound, armor.Horizontal));
        }
        Tick();
        Assert.Equal((18, 0, -1), (armor.Phase, armor.Step, armor.Fist));
        Assert.Equal(origin + (facing * 252, 0), armor.Position);
        Assert.Equal(1, draws);
    }

    [Theory]
    [InlineData(31, 3, 1, 24)]
    [InlineData(31, 4, 1, 8)]
    [InlineData(32, 3, 1, 14)]
    [InlineData(159, 4, 2, 6)]
    [InlineData(160, 3, 1, 24)]
    [InlineData(160, 4, 1, 38)]
    public void RoadAttackerPassengerChoosesByRangeAndHealth(int dx, int hp, int roll, int phase) =>
        Assert.Equal(phase, IntroArmorCombat.Decide(dx, hp, () => roll));

    [Theory]
    [InlineData(true, 0, 1024)]
    [InlineData(true, 1, 512)]
    [InlineData(false, 0, -1024)]
    [InlineData(false, 2, -512)]
    public void RoadAttackerPassengerAimsInBothDirections(bool right, int roll, int speed)
    {
        var shot = new IntroStunMotion((100, 100));
        shot.Aim((right ? 180 : 20, 100), right, roll);
        Assert.Equal((speed, 0), (shot.Horizontal, shot.Upward));
    }

    [Theory]
    [InlineData(96)]
    [InlineData(256)]
    [InlineData(640)]
    public void RoadAttackerRescueCrossesTheActualViewport(int width)
    {
        var armor = new IntroArmorCombat(new RoadAttackerArrival((7371, 414))) { Phase = 26 };
        var rescue = new IntroRescueMotion(armor, (7330, 417), 7331 - width / 2, Vector.NULL_VECTOR);
        var road = IntroRoad();
        int shots = 0;
        for (int tick = 0; tick < 1000 && !rescue.Board; tick++)
        {
            rescue.Advance(armor, road);
            if (rescue.Fired)
                shots++;
        }
        Assert.Equal(2, shots);
        Assert.True(rescue.Board);
    }

    [Fact]
    public void RoadAttackerPassengerRescueOnShippedRoadThroughBoarding()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "rescue.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        Assert.Equal(714, rows.Length);
        static Vector Point(int[] row, int index) => new(row[index] / 256.0, row[index + 1] / 256.0);
        var road = IntroRoad();
        var first = rows[0];
        var armor = new IntroArmorCombat(new RoadAttackerArrival(Point(first, 4)))
        {
            Phase = 26, Horizontal = first[6], Upward = first[7], Image = 32, ImageTime = 6
        };
        var rescue = new IntroRescueMotion(armor, Point(first, 10), 7203, new Vector(.25, .9375));
        int clock = first[1], ticks = 0;
        foreach (var r in rows)
        {
            if (clock != r[1])
            {
                ticks++;
                clock = r[1];
                rescue.Advance(armor, road);
            }
            int[] actual = [armor.Phase, armor.Step, armor.Position.X.RawValue >> 8, armor.Position.Y.RawValue >> 8,
                armor.Horizontal, armor.Upward, armor.Image, armor.ImageTime];
            Assert.True(actual.SequenceEqual(r[2..10]),
                $"Frame {r[0]} expected {string.Join(',', r[2..10])}, got {string.Join(',', actual)}");
            Assert.Equal(Point(r, 10), rescue.Player.Position);
            Assert.Equal((r[13], r[14], Point(r, 15)), (rescue.AllyPhase, rescue.AllyStep, rescue.Ally));
            Assert.Equal(r[18] != 0, rescue.StunActive);
            Assert.Equal(r[0] >= 1547, rescue.Recall);
            Assert.Equal(r[0] == 1674, rescue.Pan);
            Assert.Equal(r[0] == 2016, rescue.Board);
            Assert.Equal(r[0] is 1504 or 1935, rescue.Fired);
            if (rescue.ShotVisible)
                Assert.Equal((r[19] / 256, r[20] / 256), (rescue.Shot.X.Floor(), rescue.Shot.Y.Floor()));
        }
        Assert.Equal(697, ticks);
    }

    [Fact]
    public void RoadAttackerPassengerLandsOnTheShippedIntroRoad()
    {
        var terrain = IntroRoad();
        var samples = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "passenger.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        Assert.Equal(427, samples.Length);
        // Only position is initialized on allocation. The old occupant's
        // image, velocity and floor flags have no meaning until the next tick.
        var actor = new RoadAttackerArrival(new Vector(samples[0][4] / 256.0, samples[0][5] / 256.0));
        int ticks = 0;
        for (int i = 1; i < samples.Length; i++)
        {
            var r = samples[i];
            if (r[1] == samples[i - 1][1])
                continue;
            actor.Advance(terrain);
            ticks++;
            // During the final transfer compare the last video sample of this clock.
            while (i + 1 < samples.Length && samples[i + 1][1] == r[1])
                r = samples[++i];
            int[] actual = [actor.Phase, actor.Step, actor.Position.X.RawValue >> 8,
                actor.Position.Y.RawValue >> 8, actor.Upward, actor.Image, actor.ImageTime,
                actor.Landed ? 1 : 0, actor.Ready ? 0 : 1];
            Assert.True(actual.SequenceEqual(r[2..]),
                $"Frame {r[0]} expected {string.Join(',', r[2..])}, got {string.Join(',', actual)}");
        }
        Assert.Equal(417, ticks);
        Assert.True(actor.Ready);
        Assert.False(actor.Aborted);
    }

    [Fact]
    public void RoadAttackerCarrierFollowsBothMoviesAcrossTheSaveBoundary()
    {
        var motion = new RoadCarrierMotion(7040, 256);
        var drops = new List<int>();
        int samples = 0, clock = 0;
        foreach (string line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "carrier.csv")).Skip(1))
        {
            var r = Array.ConvertAll(line.Split(','), int.Parse);
            clock = r[2];
            // Other actors consume RNG too. Replay only the duration selection.
            int Random() => r[6] switch { 200 => 0, 30 => 2, 100 => 4, 60 => 6, _ => throw new InvalidDataException(line) };
            motion.Advance(r[3], (r[2] & 1) == 0, Random, _ => drops.Add(r[1]), r[4], _ => throw new InvalidOperationException());
            int[] actual = [motion.Phase, motion.TurnTimer, motion.DropTimer,
                motion.Position.X.RawValue >> 8, motion.Position.Y.RawValue >> 8, motion.Horizontal * 32];
            Assert.True(actual.SequenceEqual(r[5..]), $"Expected {line}, actual {string.Join(',', actual)}");
            samples++;
        }
        Assert.Equal(681, samples);
        Assert.Equal(new[] { 46, 291 }, drops);
        int handoffSamples = 0;
        foreach (string line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "handoff.csv")).Skip(1))
        {
            var r = Array.ConvertAll(line.Split(','), int.Parse);
            if (clock != r[2])
                motion.Advance(r[3], (r[2] & 1) == 0, () => throw new InvalidOperationException(),
                    _ => throw new InvalidOperationException(), 2,
                    terrain: p => (byte)(p.Y >= 448 ? 0x35 : 0));
            clock = r[2];
            int[] actual = [motion.Step, motion.TurnTimer, motion.Position.X.RawValue >> 8,
                motion.Position.Y.RawValue >> 8, motion.Horizontal * 32,
                motion.CameraLeft < 0 ? 6976 : motion.CameraLeft, motion.CameraLeft < 0 ? 7424 : motion.CameraLeft,
                motion.Step >= 10 ? 1 : 0];
            Assert.True(actual.SequenceEqual(r[4..]), $"Expected {line}, actual {string.Join(',', actual)}");
            Assert.Equal(r[0] == 6 || r[1] >= 478, motion.HoldingPlayer);
            handoffSamples++;
        }
        Assert.Equal(636, handoffSamples);
        Assert.Equal(new Vector(7490, 256), motion.Arrival);
        int returnSamples = 0;
        foreach (string line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "return.csv")).Skip(1))
        {
            var r = Array.ConvertAll(line.Split(','), int.Parse);
            if (clock != r[1])
                motion.Advance(0, (r[1] & 1) == 0, () => throw new InvalidOperationException(),
                    _ => throw new InvalidOperationException(), 2,
                    terrain: _ => throw new InvalidOperationException(),
                    signals: new CarrierSignals(r[2], r[3] != 0, r[4] != 0, r[5] != 0));
            clock = r[1];
            int[] actual = [motion.Step, motion.TurnTimer, motion.Position.X.RawValue >> 8,
                motion.Position.Y.RawValue >> 8];
            Assert.Equal(r[10] != 0, motion.Finished);
            Assert.True(actual.SequenceEqual(r[6..10]), $"Expected {line}, actual {string.Join(',', actual)}");
            // On clock 209 the original unlocks during repeated video frames.
            // Compare at the last sample of each active game clock.
            if (r[0] is < 628 or >= 637)
                Assert.Equal(r[0] < 637, motion.HoldingPlayer);
            returnSamples++;
        }
        Assert.Equal(2070, returnSamples);
    }

    [Fact]
    public void BothCarrierDeliveriesKeepTheCarSlotFractionsAndLaunchIntoPursuit()
    {
        RoadAttackerMotion motion = null!;
        int samples = 0;
        foreach (string line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "delivery.csv")).Skip(1))
        {
            var r = Array.ConvertAll(line.Split(','), int.Parse);
            if (r[1] == 0)
                motion = new RoadAttackerMotion((r[6] / 256.0, r[7] / 256.0), delivered: true);
            else if (motion.InDelivery)
                motion.AdvanceDelivery((r[2], r[3]));
            else
                motion.Advance(0, false, _ => 0, () => throw new InvalidOperationException());
            int[] actual = [motion.Phase, motion.DeliveryTick, motion.Origin.X.RawValue >> 8,
                motion.Origin.Y.RawValue >> 8, motion.Horizontal, motion.Upward, motion.Wheels.Frame,
                motion.Body.Frame, motion.Cooldown];
            Assert.True(actual.SequenceEqual(r[4..]), $"Expected {line}, actual {string.Join(',', actual)}");
            samples++;
        }
        Assert.Equal(208, samples);
    }

    [Fact]
    public void DriverAndCoastingCarAcrossBothMovies()
    {
        var motion = new RoadAttackerMotion((5880, 388));
        static byte Tile(Vector p) => (byte)(p.Y >= (p.X < 6160 ? 400 : 448) ? 52 : 0);
        int clock = 68, count = 0, shots = 0;
        int[] rolls = [1, 1, 3, 0];
        bool riding = false;
        foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "road.csv")).Skip(1))
        {
            var r = Array.ConvertAll(line.Split(','), int.Parse);
            if (r[2] != clock)
            {
                var before = motion.ShellOrigin;
                motion.Advance(r[3], riding, Tile, () => rolls[shots++]);
                if (riding)
                    Assert.Equal(new Vector(r[17], r[18]), motion.ShellOrigin - before);
                switch (r[1])
                {
                    case 93: motion.Hit(3); break;
                    case 94: motion.Hit(2); break;
                    case 98: motion.Hit(1); break;
                    case 580: motion.Hit(0); break;
                }
            }
            var player = new Vector(r[3], r[16]);
            riding = motion.Phase is 4 or 6 && RoadAttackerMotion.OnDeck(
                player + XSharp.Engine.Consts.HITBOX, motion.Origin.RoundToFloor() + motion.Deck);
            Assert.True(riding == (r[4] != 0), $"Rider contact mismatch at {line}");
            clock = r[2];
            count++;
            int[] actual = [motion.Phase, motion.Step, motion.HP, motion.Origin.X.RawValue >> 8,
                motion.Origin.Y.RawValue >> 8, motion.Horizontal, motion.Upward, motion.Wheels.Frame,
                motion.Cooldown, motion.Body.Frame, motion.BodyOffset];
            Assert.True(actual.SequenceEqual(r[5..16]), $"Expected {line}, actual {string.Join(',', actual)}");
        }
        Assert.Equal(1132, count);
        Assert.Equal(4, shots);
        motion.Advance(7347, false, Tile, () => throw new InvalidOperationException());
        Assert.Equal(15, motion.Destruction);
        Assert.Equal(0, motion.Cooldown);
    }
}
