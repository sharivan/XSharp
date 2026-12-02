using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class GarakutaRobotMotionTests
{
    private static readonly Func<Vector, CollisionData> Empty = _ => CollisionData.NONE;
    private static readonly Func<byte, bool> Allocate = _ => true;
    private static readonly Func<bool> Waiting = () => false;
    private static void Step(GarakutaRobotMotion body, byte tick = 1, Func<byte, bool>? allocate = null,
        Func<bool>? arrived = null, Action? remove = null)
    {
        body.Advance(200, tick, Empty, allocate ?? Allocate, arrived ?? Waiting, remove ?? (() => { }));
    }

    [Fact]
    public void NativeUnbrokenPursuitMatchesAllCapturedBodyUpdates()
    {
        var rows = Read("garakuta-pursuit.csv");
        var grid = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "pararoid-r5-maps.txt"))
            .Select(Convert.FromHexString).ToArray();
        CollisionData Terrain(Vector p)
        {
            int x = (p.X.Floor() - 3328) >> 4, y = (p.Y.Floor() - 1472) >> 4;
            return x >= 0 && x < 64 && y >= 0 && y < 20 ? (CollisionData) grid[y][x] : CollisionData.NONE;
        }
        int compared = 0;
        foreach (var actor in rows.GroupBy(r => r["slot"]))
        {
            var start = actor.First();
            var body = new GarakutaRobotMotion((FixedSingle.FromSubpixels(start["x"]), FixedSingle.FromSubpixels(start["y"])));
            int previous = start["tick"];
            foreach (var r in actor.Skip(1).TakeWhile(r => r["mode"] == 2))
            {
                int updates = unchecked((byte) (r["tick"] - previous));
                Assert.InRange(updates, 0, 1);
                bool initializing = body.Mode == 0;
                if (updates != 0)
                    body.Advance(r["playerX"], (byte) r["tick"], Terrain, Allocate, Waiting, () => { });
                int[] expected = [r["x"], r["y"], r["vx"], r["vy"], r["gravity"], r["anim"], r["timer"], r["flags"], r["pose"] & 127, r["facing"] & 64];
                int[] actual = [body.Origin.X.RawValue>>8,body.Origin.Y.RawValue>>8,
                    unchecked((ushort)(body.Velocity.X.RawValue>>8)),unchecked((ushort)-(body.Velocity.Y.RawValue>>8)),
                    body.Gravity,body.Animation.ScriptAddress,body.Animation.Remaining,body.Animation.Flags,body.Animation.Frame,body.Facing==Direction.RIGHT?64:0];
                Assert.True(expected.SequenceEqual(actual), $"Slot {r["slot"]}, frame {r["frame"]}: expected [{string.Join(',', expected)}], actual [{string.Join(',', actual)}]");
                // The initializer leaves recycled $2B untouched. The first active
                // terrain helper replaces it before gameplay reads contact.
                if (!initializing)
                    Assert.Equal(r["contact"], body.Contact);
                previous = r["tick"];
                compared++;
            }
        }
        Assert.True(compared > 1500);
    }

    [Fact]
    public void NativeLayerTimelineMatchesAcceptedHitAndPieceArrivalContexts()
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "garakuta-combat.csv"));
        var names = lines[0].Split(',');
        var rows = lines.Skip(1).Select(l => l.Split(',').Select((v, i) => (names[i], v)).ToDictionary(v => v.Item1, v => v.v)).ToArray();
        int N(Dictionary<string, string> r, string key) => int.Parse(r[key]);
        var frames = rows.Where(r => r["pool"] == "enemy").ToArray();
        var first = frames[0];
        var body = new GarakutaRobotMotion((FixedSingle.FromSubpixels(N(first, "x")), FixedSingle.FromSubpixels(N(first, "y"))));
        var hits = Read("garakuta-combat-cues.csv").Where(r => r["command"] == 0x23).Select(r => r["frame"]).ToHashSet();
        var grid = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "pararoid-r5-maps.txt")).Select(Convert.FromHexString).ToArray();
        CollisionData Terrain(Vector p)
        {
            int x = (p.X.Floor() - 3328) >> 4, y = (p.Y.Floor() - 1472) >> 4;
            return x >= 0 && x < 64 && y >= 0 && y < 20 ? (CollisionData) grid[y][x] : CollisionData.NONE;
        }
        foreach (var r in frames.Skip(1))
        {
            int frame = N(r, "frame");
            bool Both() => rows.Count(p => p["pool"] == "projectile" && N(p, "frame") == frame && N(p, "arrived") > 0) == 2;
            body.Advance(N(r, "px"), (byte) N(r, "tick"), Terrain, Allocate, Both, () => { });
            if (hits.Contains(frame))
                body.BreakLayer();
            int[] expected = [N(r, "x"), N(r, "y"), N(r, "mode"), N(r, "step"), N(r, "layer"), N(r, "wait"), N(r, "spawnIndex"), N(r, "hidden"), N(r, "anim"), N(r, "timer"), N(r, "pose") & 127];
            int[] actual = [body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8, body.Mode, body.Step, body.Layer, body.Remaining, body.SpawnIndex, body.Hidden ? 1 : 0, body.Animation.ScriptAddress, body.Animation.Remaining, body.Animation.Frame];
            Assert.True(expected.SequenceEqual(actual), $"Native combat frame {frame}: expected [{string.Join(',', expected)}], actual [{string.Join(',', actual)}]");
        }
        Assert.Equal(4, hits.Count);
        Assert.Equal(3, body.Layer);
        Assert.Equal(4, body.Mode);
    }

    [Fact]
    public void NativeReturningPiecesMatchRecordedOwnerContextsAndActualRngDraws()
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "garakuta-combat.csv"));
        var fields = lines[0].Split(',');
        var rows = lines.Skip(1).Select(l => l.Split(',').Select((v, i) => (fields[i], v)).ToDictionary(v => v.Item1, v => v.v)).ToArray();
        int N(Dictionary<string, string> r, string key) => int.Parse(r[key]);
        Vector Position(Dictionary<string, string> r) => (FixedSingle.FromSubpixels(N(r, "x")), FixedSingle.FromSubpixels(N(r, "y")));
        var owner = rows.Where(r => r["pool"] == "enemy").ToDictionary(r => N(r, "frame"));
        var draws = Read("garakuta-combat-rng.csv").ToDictionary(r => (r["frame"], r["slot"]));
        int compared = 0;
        foreach (var group in rows.Where(r => r["pool"] == "projectile").GroupBy(r => N(r, "slot")))
        {
            var spawn = group.First();
            GarakutaPieceMotion? piece = null;
            foreach (var r in group.Skip(1))
            {
                int frame = N(r, "frame");
                if (piece == null)
                {
                    int draw = draws[(frame, group.Key)]["value"];
                    piece = new(Position(spawn), (N(spawn, "facing") & 64) != 0 ? Direction.RIGHT : Direction.LEFT, (byte) N(spawn, "subtype"), () => (ushort) draw);
                }
                else
                {
                    // Projectile dispatcher precedes the enemy dispatcher: aim at
                    // the owner's position from the preceding update, not its new one.
                    piece.Advance(Position(owner[frame - 1]));
                    Assert.Equal(unchecked((ushort) N(r, "vx")), unchecked((ushort) (piece.Velocity.X.RawValue >> 8)));
                    Assert.Equal(unchecked((ushort) N(r, "vy")), unchecked((ushort) -(piece.Velocity.Y.RawValue >> 8)));
                }
                Assert.Equal(Position(r), piece.Origin);
                Assert.Equal((N(r, "anim"), N(r, "timer"), N(r, "flags"), N(r, "pose") & 127, N(r, "arrived")),
                    ((int) piece.Animation.ScriptAddress, (int) piece.Animation.Remaining, (int) piece.Animation.Flags, (int) piece.Animation.Frame, (int) piece.Arrivals));
                compared++;
            }
        }
        Assert.Equal(71, compared);
    }

    [Fact]
    public void SplitRetriesAllocationWithoutSkippingPartsAndRequiresBothArrivalsToRebuild()
    {
        var body = new GarakutaRobotMotion((100.25, 100.5));
        Step(body);
        Assert.Equal(new Vector(100.25, 100.5), body.Origin);
        Assert.False(body.BreakLayer());
        Assert.Equal(6, body.Health);
        Assert.Equal(90, body.Remaining);
        for (int i = 0; i < 90; i++)
            Step(body);
        Assert.Equal(0, body.Step);
        Step(body);
        Assert.Equal(2, body.Step);
        var attempted = new List<byte>();
        bool available = false;
        bool Try(byte subtype)
        {
            attempted.Add(subtype);
            return available;
        }
        Step(body, allocate: Try);
        Step(body, allocate: Try);
        Assert.Equal(new byte[] { 0, 0 }, attempted);
        Assert.Equal(0, body.SpawnIndex);
        available = true;
        Step(body, allocate: Try);
        Assert.False(body.Hidden);
        Assert.Equal(1, body.SpawnIndex);
        Step(body, allocate: Try);
        Assert.True(body.Hidden);
        Assert.Equal(127, body.Health);
        Assert.Equal(4, body.Step);
        Vector hiddenStart = body.Origin;
        Step(body);
        Assert.NotEqual(hiddenStart, body.Origin);
        int removed = 0;
        Step(body, arrived: () => true, remove: () => removed++);
        Assert.Equal(1, removed);
        Assert.Equal(6, body.Step);
        Assert.True(body.Hidden);
        Step(body);
        Assert.Equal(0, body.Layer);
        Assert.Equal(6, body.Health);
        Assert.Equal(90, body.Remaining);
        Assert.False(body.Hidden);
    }

    [Fact]
    public void ConsecutiveHitsCanBreakTheNextLayerBeforeRegeneration()
    {
        var body = new GarakutaRobotMotion((100, 100));
        Step(body);
        Assert.False(body.BreakLayer());
        Assert.Equal(90, body.Remaining);
        Assert.False(body.BreakLayer());
        Assert.Equal(10, body.Health);
        Assert.Equal(75, body.Remaining);
        for (int i = 0; i < 76; i++)
            Step(body);
        var pieces = new List<byte>();
        Step(body, allocate: s => { pieces.Add(s); return true; });
        Step(body, allocate: s => { pieces.Add(s); return true; });
        Assert.Equal(new byte[] { 2, 3 }, pieces);
        Step(body, arrived: () => true);
        Step(body);
        Assert.Equal(1, body.Layer);
        Assert.Equal(6, body.Health);
        Assert.False(body.BreakLayer());
        Assert.True(body.BreakLayer());
        Assert.Equal(4, body.Mode);
        Assert.Equal(60, body.Remaining);
    }

    [Fact]
    public void BallisticDebrisUsesTwoDrawsAndTheFourOriginalPartPoses()
    {
        for (byte subtype = 39; subtype <= 42; subtype++)
        {
            int draws = 0;
            var debris = new X2DebrisMotion();
            debris.Initialize((100.25, 100.5), subtype, () => { draws++; return 0; });
            Assert.Equal(2, draws);
            Assert.Equal(-512, debris.VelocityX);
            Assert.Equal(768, debris.VelocityY);
            Assert.Equal(subtype - 30, debris.Animation.Frame);
            for (int i = 0; i < 4; i++)
                Assert.True(debris.Step(0, 0));
            Assert.Equal(subtype - 30, debris.Animation.Frame);
            Assert.Equal(576, debris.VelocityY);
        }
    }

    [Fact]
    public void PieceDrawsOnceKeepsFractionsAndUsesAFrozenOriginalPartPose()
    {
        int draws = 0;
        var piece = new GarakutaPieceMotion((100.25, 100.5), Direction.RIGHT, 2, () => { draws++; return 128; });
        Assert.Equal(1, draws);
        Assert.Equal(new Vector(100.25, 164.5), piece.Origin);
        Assert.Equal(11, piece.Animation.Frame);
        var pose = (piece.Animation.ScriptAddress, piece.Animation.Remaining, piece.Animation.Flags, piece.Animation.Frame);
        for (int i = 0; i < 60 && piece.Arrivals == 0; i++)
            piece.Advance((100, 100));
        Assert.True(piece.Arrivals > 0);
        Assert.Equal(pose, (piece.Animation.ScriptAddress, piece.Animation.Remaining, piece.Animation.Flags, piece.Animation.Frame));
    }

    private static Dictionary<string, int>[] Read(string name)
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", name));
        var fields = lines[0].Split(',');
        return lines.Skip(1).Select(line => line.Split(',').Select(int.Parse).Select((v, i) => (fields[i], v)).ToDictionary(p => p.Item1, p => p.v)).ToArray();
    }
}
