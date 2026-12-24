using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Demos;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe WallReplayPlayer(JsonElement fixture, int begin)
    {
        foreach (var cell in fixture.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData)cell[2].GetInt32());
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        var first = fixture.GetProperty("frames")[begin];
        FixedSingle Read(string name) => FixedSingle.FromSubpixels(first.GetProperty(name).GetInt32());
        player.Direction = first.GetProperty("facingRight").GetBoolean() ? Direction.RIGHT : Direction.LEFT;
        player.Origin = (Read("x"), Read("y"));
        player.SetStandState();
        player.WalkingResumeUpdates = first.GetProperty("walkingResume").GetInt32();
        player.Velocity = (Read("vx"), -Read("vy"));
        player.PushKeys((Keys)first.GetProperty("input").GetInt32());
        player.PushKeys((Keys)first.GetProperty("input").GetInt32());
        return player;
    }

    // The fixture includes frame zero. The recording starts with the
    // input for the first update and has no intervening lag frames.
    private static DemoMovie? ConfiguredWallMovie(JsonElement fixture)
    {
        string? path = Environment.GetEnvironmentVariable("XSHARP_TEST_X1_WALL_MOVIE");
        if (string.IsNullOrEmpty(path))
        {
            string? folder = Environment.GetEnvironmentVariable("XSHARP_TEST_BIZHAWK_MOVIES");
            if (string.IsNullOrEmpty(folder))
                folder = Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES");
            if (string.IsNullOrEmpty(folder)) return null;
            path = Path.Combine(folder, "X Physics Collision Regresion in XSharp.bk2");
            if (!File.Exists(path)) return null;
        }
        using var stream = File.OpenRead(path);
        Assert.Equal(fixture.GetProperty("movieSha256").GetString(),
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream)));
        stream.Position = 0;
        var movie = Bk2MovieFile.Read(stream);
        Assert.Equal(DemoSource.BizHawk, movie.Source);
        Assert.Equal(DemoStart.CoreState, movie.Start);
        var frames = fixture.GetProperty("frames");
        Assert.Equal(0, frames[0].GetProperty("input").GetInt32());
        Assert.Equal(frames.GetArrayLength() - 1, movie.FrameCount);
        using var scene = OpenWallScene();
        byte[] first = new byte[8192];
        scene.ReadExactly(first);
        Assert.Equal(first, movie.BizHawk!.LowRam.ToArray());
        return movie;
    }

    private static GZipStream OpenWallScene() => new(File.OpenRead(Path.Combine(
        NativeLevelAnimationTests.Root, "docs/parity/x1-collision-regression/native-scene.bin.gz")), CompressionMode.Decompress);

    [Theory]
    [InlineData(0, 1149)]
    [InlineData(740, 919)]
    [InlineData(919, 1149)]
    public void X1WallReplayMovementTransitionsAndFacing(int begin, int end)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/X1/collision-regression.json")));
        var p = WallReplayPlayer(fixture.RootElement, begin);
        var rows = fixture.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        var movie = begin == 0 ? ConfiguredWallMovie(fixture.RootElement) : null;
        for (int f = begin + 1; f <= end; f++)
        {
            var r = rows[f];
            var keys = (Keys)r.GetProperty("input").GetInt32();
            if (movie != null)
            {
                Assert.Equal(f, r.GetProperty("frame").GetInt32());
                Assert.Equal(keys, movie[f - 1]);
                keys = movie[f - 1];
            }
            p.Tick(keys, animate: true);
            int native = r.GetProperty("state").GetInt32();
            bool state = native switch
            {
                0 => p.Standing,
                2 => p.PreWalking,
                4 => p.WalkingOnly,
                6 => p.NormalJumping || p.GoingUp,
                8 => p.Falling,
                20 => p.Dashing,
                32 => p.PostDashing,
                _ => false
            };
            Assert.True(state, $"Frame {f} wanted state {native:X2}, saw {p.State}.");
            Assert.True((p.Direction == Direction.RIGHT) == r.GetProperty("facingRight").GetBoolean(), $"Frame {f} facing {p.Direction}");
            Assert.True(p.WalkingResumeUpdates == r.GetProperty("walkingResume").GetInt32(),
                $"Frame {f} resume {p.WalkingResumeUpdates}, expected {r.GetProperty("walkingResume")}");
            void Check(string name, FixedSingle value)
            {
                var expected = FixedSingle.FromSubpixels(r.GetProperty(name).GetInt32());
                Assert.True(expected == value, $"Frame {f} {name} {value}, expected {expected}");
            }
            Check("x", p.Origin.X);
            Check("y", p.Origin.Y);
            Check("vx", p.Velocity.X);
            Check("vy", -p.Velocity.Y);
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X1IdleDashChecksTheIncomingWallBeforeAnOppositeTurn(bool right, bool blocked)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        var incoming = right ? Direction.RIGHT : Direction.LEFT;
        var opposite = right ? Direction.LEFT : Direction.RIGHT;
        player.Direction = incoming;
        if (blocked)
        {
            for (int y = 272; y < 320; y += 16)
                engine.World.ForegroundLayout.AddMap((right ? 96 : 48, y), CollisionData.SOLID);
            player.Origin = (right ? 89 : 71, 303);
        }
        player.Tick(Keys.NONE, true);
        Assert.True(player.Standing && player.Landed);
        Assert.Equal(blocked, right ? player.BlockedRight : player.BlockedLeft);
        player.WalkingResumeUpdates = 3;
        var origin = player.Origin;

        // $81:9777 probes the old facing. Only an accepted dash reaches
        // $81:897D and the opposite-direction stop in $81:9D24.
        player.Tick(Keys.DASH | (right ? Keys.LEFT : Keys.RIGHT), true);

        Assert.Equal(blocked ? opposite : incoming, player.Direction);
        Assert.False(player.Dashing);
        Assert.Equal(!blocked, player.PostDashing);
        Assert.Equal(blocked ? 2 : 3, player.WalkingResumeUpdates);
        Assert.Equal(origin, player.Origin);
        if (!blocked)
            Assert.Equal(right ? player.Physics.DashSpeed : -player.Physics.DashSpeed, player.Velocity.X);
    }

    [Theory]
    [InlineData(740, 856)]
    [InlineData(919, 1042)]
    public void X1WallReplayDashImagesIncludeTheRequestUpdate(int begin, int end)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/X1/collision-regression.json")));
        var p = WallReplayPlayer(fixture.RootElement, begin);
        using var gzip = OpenWallScene();
        byte[] frame = new byte[8192];
        var rows = fixture.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        for (int f = 0; f <= end; f++)
        {
            gzip.ReadExactly(frame);
            if (f <= begin) continue;
            p.Tick((Keys)rows[f].GetProperty("input").GetInt32(), animate: true);
            byte? expected = frame[0xBBF] is >= 0x36 and <= 0x3B ? frame[0xBBF] : null;
            var pose = p.HorizontalDashPresentation;
            Assert.True(expected == pose?.Image, $"Frame {f} dash image {pose?.Image:X2}, expected {expected:X2}.");
        }
    }
}
