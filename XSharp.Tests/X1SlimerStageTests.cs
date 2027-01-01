using System.Runtime.CompilerServices;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1SlimerStageTests
{
    private static ThunderSlimer Enter(PackagedStage stage)
    {
        stage.LoadX1(6, 0);
        var game = stage.Game;
        var x = game.Player;
        for (int i = 0; i < 500 && (!x.Alive || x.PlayerSpawning || x.InputLocked); i++)
            stage.Tick();
        for (int i = 0; i < 120; i++) stage.Tick();
        // Enter above the vertical transition. Skipping straight to the
        // encounter would leave the half-speed page under the boss.
        x.NoClip = x.Invincible = true;
        x.Origin = (2880, 708);
        game.CameraConstraintsBox = new Box(2816, 512, 2560, 480);
        game.Camera.FocusOn = x;
        game.Camera.SetOrigin(x.Origin, false);
        for (int i = 0; i < 85; i++)
            stage.Tick(i >= 10 && x.Origin.Y < 940 ? Keys.DOWN : Keys.NONE);
        var follow = Assert.Single(game.Entities.OfType<BackgroundFollow>());
        Assert.Equal(new Vector(256, 1024), follow.BackgroundCameraPosition);
        for (int i = 0; i < 300; i++)
        {
            stage.Tick(x.Origin.X < 3140 ? Keys.RIGHT : Keys.NONE);
            if (follow.HeldSlimer is { Control.Phase: SlimerPhase.Recover } boss)
            {
                Assert.Equal(new Vector(-56, 1048), follow.BackgroundCameraPosition);
                Assert.True(follow.BackgroundVisible && follow.UpperBackgroundOverTerrain);
                return boss;
            }
        }
        throw new InvalidOperationException("No held shell on the first recovery.");
    }

    private static string[] Ledger([CallerFilePath] string source = "") =>
        File.ReadAllLines(Path.Combine(Path.GetDirectoryName(source)!, "../docs/parity/cloud-reviews/b320-slimer-effects.csv"));

    [Theory]
    [InlineData(198, 276, 0xF294)]
    [InlineData(199, 277, 0xD76B)]
    public void CollapseKeepsTheBodyAndScattersAfterTheShellVanishes(int lethal, int exit, int seed)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var boss = Enter(stage);
        var follow = Assert.Single(game.Entities.OfType<BackgroundFollow>());
        var events = Ledger().Skip(1).Select(s => s.Split(','))
            .Where(row => int.Parse(row[0]) == lethal).ToLookup(row => int.Parse(row[1]));
        var cues = new List<int>();
        game.NativeSoundRequested += cue =>
        {
            if (cue.Source == typeof(ThunderSlimer).FullName) cues.Add(cue.Command);
        };
        // Match the post-impact state before the first dying update.
        game.Player.AlignX1LogicClock((byte)lethal);
        game.RNG.UpdateSeed((ushort)seed);
        boss.Control.Defeat();
        var seen = new HashSet<Sprite>();
        for (int u = 1; u <= exit; u++)
        {
            stage.Tick();
            if (u < exit)
            {
                Assert.True(boss.Alive);
                Assert.Equal(u == 1 || ((lethal + u) & 1) != 0, boss.Visible);
                Assert.Same(boss, follow.HeldSlimer);
                Assert.Equal(u >= exit - 240, boss.Control.ShellInterval == 0);
            }
            var added = game.Entities.OfType<Sprite>().Where(e =>
                e is X1SmallExplosionEffect or SlimerFragment && e.Alive && seen.Add(e))
                .Select(e => (e is SlimerFragment ? "2B" : "02", e.PixelOrigin.X.Floor(), e.PixelOrigin.Y.Floor()))
                .Order().ToArray();
            var expected = events[u].Select(row => (row[4], int.Parse(row[5]), int.Parse(row[6]))).Order().ToArray();
            Assert.True(expected.SequenceEqual(added),
                $"u{u} expected {string.Join(" ", expected)}, observed {string.Join(" ", added)}");
            var sounds = events[u].Where(r => r[14] != "").Select(r => Convert.ToInt32(r[14], 16));
            Assert.Equal(u == 1 ? sounds.Prepend(0x21) : sounds, cues);
            cues.Clear();
        }
        Assert.Equal(69, seen.OfType<SlimerFragment>().Count());
        Assert.Equal(38, seen.OfType<X1SmallExplosionEffect>().Count());
        Assert.False(boss.Alive);
        Assert.Null(follow.HeldSlimer);
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
        Assert.Contains(game.Entities.OfType<SlimerFragment>(), e => e.Alive);
    }
}
