using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3DrillSubmissionTests
{
    private static string Movie => Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES") ?? "", "Tornado Fang.bk2");
    private static string Capture => Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES") ?? "",
        "Tornado Fang", "scene-memory.bin");

    private sealed class DrillMovieFact : FactAttribute
    {
        public DrillMovieFact()
        {
            if (!File.Exists(Movie) || !File.Exists(Capture))
                Skip = "Set XSHARP_TEST_MOVIES and XSHARP_TEST_X3_CAPTURES for the Tornado Fang route.";
        }
    }

    [DrillMovieFact]
    public void LiveArmorFollowersTrackPlayerAndWeaponWritesOnTheWholeRoute()
    {
        using var file = File.OpenRead(Capture);
        Assert.Equal("2DAF55675739638AC12762E83FF28794C4A9173BAA2CAB07CD8E3FAECD4157D4",
            Convert.ToHexString(SHA256.HashData(file)));
        file.Position = 0;
        var ram = new byte[8192];
        var movie = Bk2MovieFile.Read(Movie);
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            int visits = 0, hidden = 0;
            for (int sample = 0; sample <= 2035; ++sample)
            {
                if (sample != 0) game.AdvanceMovieLogic();
                Assert.Equal(sample, game.Demo.Position);
                file.ReadExactly(ram);
                var parts = game.Player.X3Followers;
                foreach (var part in new[] { parts.Arms, parts.Body, parts.Legs })
                {
                    var slot = ram.AsSpan(part.Address, 32);
                    Assert.Equal(slot[0], part.Activation);
                    if (!part.Active) continue;
                    visits++;
                    if (!part.Submitted) hidden++;
                    var expected = X3ArmorPose.Read(slot);
                    Assert.True(part.Pose == expected,
                        $"Sample {sample} / ${part.Address:X4}. Expected {expected}, got {part.Pose}.");
                    X3ArmorFollowerTests.CheckActive(part, slot);
                }
            }
            Assert.Equal(file.Length, file.Position);
            Assert.Equal((4072, 60), (visits, hidden));
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }

    [DrillMovieFact]
    public void DrillAndDebrisMatchBothPriorityBitsAndTheSubmissionOrder()
    {
        using var file = File.OpenRead(Capture);
        Assert.Equal("2DAF55675739638AC12762E83FF28794C4A9173BAA2CAB07CD8E3FAECD4157D4",
            Convert.ToHexString(SHA256.HashData(file)));
        var ram = new byte[8192];
        file.Position = ram.Length;
        var movie = Bk2MovieFile.Read(Movie);
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            var draw = new Dictionary<Sprite, BaseEngine.MovieDraw>();
            var order = new Dictionary<int, int>();
            int weapons = 0, reserved = 0, foreground = 0, ordinary = 0, pairs = 0;
            for (int sample = 1; sample <= 2035; ++sample)
            {
                game.AdvanceMovieLogic();
                Assert.Equal(sample, game.Demo.Position);
                file.ReadExactly(ram);
                game.ObserveMovieDrawQueues(draw);
                if (sample is >= 1485 and <= 1516)
                {
                    var ring = Assert.Single(draw.Keys.OfType<CrablasterShot>(),
                        s => s.Side == 0 && s.CameraEventSlotAddress == 0x1318);
                    Assert.Equal((ram[0x1326] & 128) != 0, ring.Visible);
                }
                order.Clear();
                foreach (var (sprite, entry) in draw)
                {
                    if (sprite is not (X3TornadoFangWeapon or X3DrillDebris) || !sprite.Alive || sprite.MarkedToRemove)
                        continue;
                    int slot;
                    if (sprite is X3DrillDebris debris)
                    {
                        slot = debris.NativeSlot.Address;
                        Assert.Equal(0x10, ram[slot + 10]);
                        if (!sprite.Visible) reserved++;
                        else if (entry.Layer == 1) foreground++;
                        else ordinary++;
                    }
                    else
                    {
                        Assert.True(game.X3WeaponPool().Pool.TryGetOwnedSlot(sprite.Index, out var record));
                        slot = record.Address;
                        Assert.Equal(((X3TornadoFangWeapon)sprite).Charged ? 0x17 : 0x0E, ram[slot + 10]);
                        weapons++;
                    }
                    Assert.Equal("actors", entry.Group);
                    Assert.Equal((ram[slot + 14] & 128) != 0, sprite.Visible);
                    Assert.Equal((ram[slot + 17] >> 4) & 3, entry.Layer + 2);
                    Assert.Equal(ram[slot + 18], sprite.ReleasedQueue);
                    if (sprite.Visible) order.Add(slot, entry.Order);
                }
                foreach (var (a, index) in order)
                    foreach (var (b, peer) in order)
                    {
                        if (a >= b || ((ram[a + 17] ^ ram[b + 17]) & 0x30) != 0) continue;
                        // These slots use queues 0 and 2. The lower selector
                        // wins the overlap, then the earlier physical slot.
                        bool inFront = ram[a + 18] <= ram[b + 18];
                        Assert.True(inFront == (index > peer), $"Sample {sample}, ${a:X4} and ${b:X4}");
                        pairs++;
                    }
            }
            Assert.Equal(file.Length, file.Position);
            Assert.Equal((1636, 24, 168, 168, 862), (weapons, reserved, foreground, ordinary, pairs));
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }
}
