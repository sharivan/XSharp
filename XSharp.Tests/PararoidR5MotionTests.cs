using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class PararoidR5MotionTests
{
    [Fact]
    public void NativeFallJumpCaptureAndEscapeMatchTheRecordedControllerContexts()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies");
        Dictionary<string, int>[] Read(string name)
        {
            var lines = File.ReadAllLines(Path.Combine(root, name));
            var names = lines[0].Split(',');
            return lines.Skip(1).Select(line => line.Split(',').Select(int.Parse).Select((v, i) => (names[i], v)).ToDictionary(v => v.Item1, v => v.v)).ToArray();
        }
        var rows = Read("pararoid-r5-actors.csv");
        var context = Read("pararoid-r5-context.csv").ToDictionary(r => (r["frame"], r["site"]));
        var random = Read("pararoid-r5-rng.csv");
        var grid = File.ReadLines(Path.Combine(root, "pararoid-r5-maps.txt")).Select(Convert.FromHexString).ToArray();
        CollisionData Terrain(Vector p)
        {
            int x = (p.X.Floor() - 3328) >> 4, y = (p.Y.Floor() - 1472) >> 4;
            return x >= 0 && x < 64 && y >= 0 && y < 20 ? (CollisionData) grid[y][x] : CollisionData.NONE;
        }
        var c = new PararoidR5Motion((FixedSingle.FromSubpixels(rows[0]["x"]), FixedSingle.FromSubpixels(rows[0]["y"])), (ushort) rows[0]["subtype"]);
        int previousTick = rows[0]["tick"];
        foreach (var r in rows.Skip(1))
        {
            int frame = r["frame"];
            var draws = new Queue<Dictionary<string, int>>(random.Where(v => v["frame"] == frame));
            context.TryGetValue((frame, 0x01B449), out var entry);
            context.TryGetValue((frame, 0x01B63F), out var follow);
            context.TryGetValue((frame, 0x01B8BA), out var overlap);
            context.TryGetValue((frame, 0x01B6BF), out var escape);
            int edges = escape?.GetValueOrDefault("actionEdges") ?? 0;
            Keys actions = Keys.NONE;
            if ((edges & 0x8000) != 0)
                actions |= Keys.JUMP;
            if ((edges & 0x4000) != 0)
                actions |= Keys.SHOT;
            if ((edges & 0x80) != 0)
                actions |= Keys.DASH;
            if ((edges & 0x40) != 0)
                actions |= Keys.WEAPON;
            if ((edges & 0x20) != 0)
                actions |= Keys.LWS;
            if ((edges & 0x10) != 0)
                actions |= Keys.RWS;
            var player = follow ?? entry ?? throw new InvalidDataException("Missing original controller entry context.");
            bool eligible = (player["playerHp"] & 127) > 0 && player["playerState"] is not (0x0E02 or 0x2202 or 0x2402 or 0x2602 or 0x2802 or 0x2A02);
            var target = new PararoidR5Target((player["px"], player["py"]), (player["playerFlags"] & 64) != 0 ? Direction.RIGHT : Direction.LEFT,
                (byte) (follow?.GetValueOrDefault("pose") ?? 0), eligible, overlap != null && (overlap["status"] & 1) != 0, actions,
                escape != null && (escape["rawHigh"] & 15) == 0 && ((edges >> 8) & 15) != 0);
            int steps = unchecked((byte) (r["tick"] - previousTick));
            Assert.InRange(steps, 0, 1);
            if (steps != 0)
                c.Advance(target, () => unchecked((ushort) draws.Dequeue()["value"]), Terrain);
            int[] expected = [r["x"], r["y"], r["vx"], r["vy"], r["mode"], r["state"], r["step"], r["anim"], r["timer"], r["pose"] & 127, r["flags"], r["facing"] & 64, r["f38"], r["f39"], r["f3a"], r["f33"]];
            int[] actual = [c.Origin.X.RawValue>>8,c.Origin.Y.RawValue>>8,unchecked((ushort)(c.Velocity.X.RawValue>>8)),unchecked((ushort)-(c.Velocity.Y.RawValue>>8)),
                c.Mode,c.Step,c.Substep,c.Animation.ScriptAddress,c.Animation.Remaining,c.Animation.Frame,c.Animation.Flags,c.Facing==Direction.RIGHT?64:0,c.Escape,c.InputClock,c.CollisionPhase,c.ContactSuppressed ? 1 : 0];
            Assert.True(expected.SequenceEqual(actual), $"Frame {frame} expected [{string.Join(',', expected)}] actual [{string.Join(',', actual)}]");
            Assert.Empty(draws);
            previousTick = r["tick"];
        }
        Assert.Equal(376, rows.Length);
    }
    private static readonly Func<Vector, CollisionData> Empty = _ => CollisionData.NONE;
    private static PararoidR5Target Target(bool overlap = false, Keys physical = Keys.NONE, Keys previous = Keys.NONE)
    {
        return new((110, 100), Direction.LEFT, 0, true, overlap, physical & ~previous,
                (physical & Keys.MOVEMENT_KEYS) == 0 && (previous & Keys.MOVEMENT_KEYS) != 0);
    }

    [Theory]
    [InlineData(0, Direction.LEFT)]
    [InlineData(64, Direction.RIGHT)]
    public void SpawnUsesSubtypeFacingClearsFractionsAndStartsTheOriginalFall(int subtype, Direction facing)
    {
        var c = new PararoidR5Motion((100.75, 100.5), (ushort) subtype);
        int draws = 0;
        c.Advance(Target(), () => { draws++; return 0; }, Empty);
        Assert.Equal(facing, c.Facing);
        Assert.Equal(new Vector(100, 100.1875), c.Origin);
        Assert.Equal(new Vector(0, 0.1875), c.Velocity);
        Assert.Equal(2, c.Mode);
        Assert.Equal(47, c.Animation.Remaining);
        Assert.Equal(0, draws);
    }

    [Fact]
    public void RepeatedGroundJumpsDrawOncePerJumpAndRestoreTheNormalColliderAfterLanding()
    {
        var c = new PararoidR5Motion((100, 100), 0);
        int draws = 0, landings = 0;
        for (int i = 0; i < 600 && draws < 4; i++)
        {
            byte before = c.Mode;
            c.Advance(new((200, 100), Direction.LEFT, 0, false, false), () => { draws++; return 0; }, p => p.Y >= 128 ? CollisionData.SOLID : CollisionData.NONE);
            if (before == 4 && c.Mode == 8)
            {
                landings++;
                Assert.False(c.ExpandedCollider);
            }
        }
        Assert.Equal(4, draws);
        Assert.Equal(4, landings);
    }

    [Theory]
    [InlineData(0, Keys.SHOT)]
    [InlineData(2, Keys.JUMP)]
    [InlineData(4, Keys.DASH)]
    [InlineData(6, Keys.JUMP)]
    public void CaptureSelectsOneNativeActionWithoutLockingMovement(int random, Keys action)
    {
        var c = new PararoidR5Motion((100, 100), 0);
        int draws = 0;
        c.Advance(Target(true), () => { draws++; return (ushort) random; }, Empty);
        Assert.True(c.Attached);
        Assert.Equal(1, draws);
        for (int i = 0; i < 80 && c.ForcedPressed == Keys.NONE; i++)
            c.Advance(Target(), () => throw new Exception("Unexpected RNG draw"), Empty);
        Assert.Equal(action, c.ForcedPressed);
        Assert.Equal(action == Keys.SHOT ? Keys.NONE : action, c.ForcedHeld);
        Assert.Equal((FixedSingle) 113, c.Origin.X); // Native pose zero: X+3, Y-14; keep own fraction.
        Assert.Equal((FixedSingle) 86.1875, c.Origin.Y);
        if (action != Keys.SHOT)
        {
            for (int i = 1; i < 8; i++)
            {
                c.Advance(Target(), () => 0, Empty);
                Assert.Equal(Keys.NONE, c.ForcedPressed);
            }
            c.Advance(Target(), () => 0, Empty);
            Assert.Equal(action, c.ForcedPressed);
        }
    }

    [Fact]
    public void EscapeRequiresTransitionsRatherThanAConstantHeldButtonAndReleasesTheOverlay()
    {
        var c = new PararoidR5Motion((100, 100), 0);
        c.Advance(Target(true), () => 4, Empty);
        for (int i = 0; i < 80; i++)
            c.Advance(Target(false, Keys.SHOT, Keys.SHOT), () => 0, Empty);
        Assert.True(c.Attached);
        Assert.Equal(0, c.Escape);
        for (int i = 0; i < 20; i++)
            c.Advance(Target(false, Keys.SHOT, Keys.NONE), () => 0, Empty);
        Assert.Equal(20, c.Escape);
        Assert.True(c.Attached);
        c.Advance(Target(), () => 0, Empty);
        Assert.Equal(16, c.Mode);
        c.Advance(Target(), () => 0, Empty);
        Assert.Equal(Keys.NONE, c.ForcedHeld);
        Assert.Equal(Keys.NONE, c.ForcedPressed);
        Assert.Equal(Direction.RIGHT, c.Facing);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(12)]
    [InlineData(80)]
    public void SaveStatePreservesTheCapturePulseAndFutureEscapeMotion(int updates)
    {
        var c = new PararoidR5Motion((100, 100), 64);
        c.Advance(Target(true), () => 6, Empty);
        for (int i = 0; i < updates; i++)
            c.Advance(Target(), () => 0, Empty);
        using var data = new MemoryStream();
        using var serializer = new EngineBinarySerializer(data);
        serializer.WriteObject(c);
        data.Position = 0;
        var restored = Assert.IsType<PararoidR5Motion>(serializer.ReadObject());
        for (int i = 0; i < 180; i++)
        {
            var target = Target(false, i % 2 == 0 ? Keys.JUMP : Keys.NONE, i % 2 == 0 ? Keys.NONE : Keys.JUMP);
            c.Advance(target, () => 0, Empty);
            restored.Advance(target, () => 0, Empty);
            Assert.Equal((c.Origin, c.Velocity, c.Mode, c.Step, c.Substep, c.Escape, c.ForcedHeld, c.ForcedPressed),
                (restored.Origin, restored.Velocity, restored.Mode, restored.Step, restored.Substep, restored.Escape, restored.ForcedHeld, restored.ForcedPressed));
            Assert.Equal((c.Animation.ScriptAddress, c.Animation.Remaining, c.Animation.Flags, c.Animation.Frame),
                (restored.Animation.ScriptAddress, restored.Animation.Remaining, restored.Animation.Flags, restored.Animation.Frame));
        }
    }
}
