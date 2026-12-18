using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class IntroRoadAttackerTests
{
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
    public void RoadAttackerPassengerUsesTheBundledIntroArt()
    {
        var passenger = typeof(RoadAttackerPassenger);
        Assert.True(typeof(XSharp.Engine.Entities.Sprite).IsAssignableFrom(passenger));
        using var art = passenger.Assembly.GetManifestResourceStream("XSharp.Enemies.X1.Assets.Sprites.Enemies.Bosses.X1.Vile.png");
        Assert.NotNull(art);
    }

    [Fact]
    public void RoadAttackerPassengerLandsOnTheShippedIntroRoad()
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
            actor.Advance(Terrain);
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
