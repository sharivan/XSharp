using System.Security.Cryptography;
using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SlidameStageTests
{
    // X2 00/56, 09/55 and 09/40. Begin at the standing edge of each
    // shaft. The first controller visit is zero, including the initial draw.
    [Theory]
    [InlineData(56, true, false)]
    [InlineData(55, true, false)]
    [InlineData(40, false, false)]
    [InlineData(40, true, true)]
    public void SlidameFirstDrawAndLeftEdgeJump(int marker, bool limited, bool early)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true)
        {
            IncludeStageObject = name => limited || !name.Contains("Slidame", StringComparison.Ordinal)
        };
        var (mx, my, dx, dy, rise, contact, crush) = marker switch
        {
            56 => (6528, 688, 0, 63, 105, 289, 290),
            55 => (1408, 3744, -40, 15, 154, 259, 339),
            _ => (896, 2928, -40, 31, 175, 280, 360)
        };
        var body = Enter(stage, marker == 56, (mx, my), (mx + dx, my + dy + 0.5));
        var game = stage.Game;
        var x = game.Player;
        var start = x.Origin;
        int jump = early ? contact + 1 : crush;
        int end = early ? contact + 44 : crush + 3;
        for (int t = 0; t <= end; t++)
        {
            stage.Tick(t < jump ? Keys.NONE : early ? Keys.LEFT | Keys.JUMP : Keys.JUMP);
            if (t == 0) CheckHead(game, body);
            int age = t - rise;
            if (age is >= 1 and <= 33 && age % 4 == 1)
                Assert.Equal(2 * (age / 4 + 1), game.AliveEntities.OfType<SlidameTrail>().Count());
            // A lethal hit freezes the player before the after-camera pass.
            if (t < crush && age is >= 74 and <= 206)
                CheckReturn(game, mx, age);
            if (t < jump)
            {
                Assert.Equal((FixedSingle)16, x.Health);
                if (t == contact) Assert.Equal(start, x.Origin);
            }
            else if (early)
            {
                // $01:D780 replaces the integer X but keeps the fractional
                // part of air control. X is then on the wall after 24 inputs.
                int held = t - contact;
                Assert.Equal((FixedSingle)16, x.Health);
                if (held == 1) Assert.Equal(FixedSingle.FromSubpixels(-1363), x.Velocity.Y);
                if (held == 2) Assert.Equal(start.X + FixedSingle.FromSubpixels(392), x.Origin.X);
                if (held >= 24)
                {
                    Assert.True(x.WallSliding);
                    Assert.Equal(start.Y + FixedSingle.FromSubpixels(-13730 + System.Math.Max(0, held - 32) * 512), x.Origin.Y);
                }
            }
            else
            {
                // $01:ADEF consumes both contacts even if Jump was accepted.
                if (t > crush) Assert.True(x.Dying);
                Assert.Equal(FixedSingle.ZERO, x.Health);
                Assert.Equal(new Vector(mx, start.Y), x.Origin);
            }
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void MovingBanksPushBeforeTheCeilingOnRepeatedWallKicks(bool limited, bool late)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        Enter(stage, false, (896, 2928), (856, 2959.5));
        var player = stage.Game.Player;
        // Event 40, test_x2_slidame_order.motion. Start at first contact,
        // then keep Left held and release Jump between successive kicks.
        int crush = late ? 80 : 77;
        using var trace = new MemoryStream();
        using var writer = new BinaryWriter(trace);
        for (int n = -280; n <= crush; n++)
        {
            bool release = late ? n == 45 : n is 25 or 46 or 58 or 70;
            stage.Tick(n <= 0 ? Keys.NONE : release ? Keys.LEFT : Keys.LEFT | Keys.JUMP);
            if (n == crush) break;
            Assert.Equal((FixedSingle)16, player.Health);
            if (n < 0) continue;
            if (!late && n == 43) Assert.Equal(FixedSingle.FromSubpixels(224160), player.Origin.X);
            if (!late && n == 53) Assert.Equal(FixedSingle.FromSubpixels(227232), player.Origin.X);
            writer.Write((int)(player.Origin.X.RawValue / 256));
            writer.Write((int)(player.Origin.Y.RawValue / 256));
            writer.Write((int)(player.Velocity.X.RawValue / 256));
            writer.Write((int)(player.Velocity.Y.RawValue / 256));
        }

        // On the lethal visit the engine enters Dying and clears velocity.
        Assert.Equal(FixedSingle.ZERO, player.Health);
        Assert.Equal(FixedSingle.FromSubpixels(late ? 229376 : 229824), player.Origin.X);
        Assert.Equal(FixedSingle.FromSubpixels(late ? 736828 : 733908), player.Origin.Y);
        Assert.Equal(late ? "AE6DBDA8E9B689AFEB3401611C6C4A0BB27F33B49883EC7CD3A3470D94899EDC"
                          : "B64722459D3206C49529DBA5664028A576DA035F1C10EEC08C825A73BB8B0524",
            Convert.ToHexString(SHA256.HashData(trace.ToArray())));
        stage.Tick();
        Assert.True(player.Dying);
    }

    [Fact]
    public void SlidameLadderEscapeKeepsJumpAfterBothSidesStop()
    {
        // 09/40. Right and Down leave X below the closing fronts. The
        // rewritten cell blocks Up, but Jump still detaches the player.
        using var stage = new PackagedStage(false, nativeCameraBounds: true);
        Enter(stage, false, (896, 2928), (856, 2959.5));
        var game = stage.Game;
        var x = game.Player;
        for (int t = 0; t <= 413; t++)
        {
            stage.Tick(t < 241 ? Keys.NONE : t < 253 ? Keys.RIGHT : t < 297 ? Keys.DOWN :
                t <= 385 ? Keys.NONE : t <= 411 ? Keys.UP : Keys.JUMP);
            if (t is >= 249 and <= 381)
                CheckReturn(game, 896, t - 175);
            if (t == 385)
            {
                Assert.True(x.OnLadderOnly);
                Assert.Equal(2, game.AliveEntities.OfType<SlidameSideDevice>().Count(s => s.Finished));
            }
            if (t == 411) Assert.True(x.OnLadderOnly);
            if (t >= 412) Assert.True(x.Falling);
            Assert.Equal((FixedSingle)16, x.Health);
        }
        Assert.Equal(FixedSingle.FromSubpixels(64), x.Velocity.Y);
    }

    private static Slidame Enter(PackagedStage stage, bool intro, Vector marker, Vector start)
    {
        stage.LoadX2(intro ? 0 : 9, (ushort)(intro ? 1 : 0));
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        for (int i = 0; i < 310; i++) stage.Tick();
        var x = game.Player;
        game.Camera.FocusOn = null!;
        game.Camera.StopMoving();
        game.Camera.NoConstraints = true;
        game.Camera.LeftTop = marker - (128, 112);
        x.Origin = start;
        x.SetStandState(Direction.LEFT);
        x.Health = 16;
        Assert.Single(game.Entities.OfType<CameraEventSpawner>()).RestartScan();
        game.CompleteGameplaySpawns();
        return Assert.Single(game.AliveEntities.OfType<Slidame>());
    }

    private static void CheckHead(BaseEngine game, Slidame body)
    {
        var calls = Mock.Get(game).Invocations;
        calls.Clear();
        game.DrawWorldActors(body.ObjectPlane);
        var draws = calls.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        var script = body.SpriteSheet.GetFrameSequence("Original");
        var palette = game.GetPaletteByName(SlidameArt.Palette);
        foreach (int pose in new[] { 8, 1, 14 })
        {
            var call = Assert.Single(draws, i => ReferenceEquals(i.Arguments[0], script[pose].Texture));
            Assert.Same(palette, call.Arguments[1]);
            if (pose != 8) continue;
            var head = X2IndexedActorPlane.Compose(game, call);
            Assert.Contains(new Color(224, 200, 0, 255).ToBgra(), head);
            Assert.Contains(new Color(0, 208, 88, 255).ToBgra(), head);
        }
    }

    private static void CheckReturn(BaseEngine game, int mx, int age)
    {
        // $01:E9E4 spends a script tick. The matching slot next sets
        // velocity at $01:E9FD and starts travelling one visit later.
        var segments = game.AliveEntities.OfType<SlidameTrail>().Where(t => !t.MarkedToRemove).ToArray();
        int active = age < 79 ? 9 : 8 - (age - 79) / 16;
        Assert.Equal(2 * active, segments.Length);
        foreach (var joint in segments)
        {
            int n = joint.Generation;
            int selected = n == 9 ? 75 : 79 + (8 - n) * 16;
            int initial = n == 9 ? 74 : n * 8 + 8;
            int distance = initial * 256 - System.Math.Max(0, age - selected) * 128;
            int sign = joint.Owner.Target.Right ? 1 : -1;
            Assert.Equal(mx + FixedSingle.FromSubpixels(distance * sign), joint.Origin.X);
            Assert.Equal(24 + ((age - 73) / 2 & 1), joint.CurrentAnimation.CurrentFrame);
        }
    }
}
