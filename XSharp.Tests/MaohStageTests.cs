using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class MaohStageTests
{
    [Fact]
    public void TheModuleReservesTheIntroBossMarkerOnlyForX3()
    {
        var content = new EnemyContentRegistry();
        content.RegisterModule(new X3BossesModule());
        Assert.Null(content.GetDefaultActorType(OriginalGame.X1, 0x50));
        Assert.Null(content.GetDefaultActorType(OriginalGame.X2, 0x50));
        Assert.Equal(typeof(Maoh), content.GetDefaultActorType(OriginalGame.X3, 0x50));
    }

    private static Keys Approach(int t)
    {
        var held = t < 480 ? Keys.RIGHT : Keys.NONE;
        if (t is >= 60 and <= 224 && (t - 60) % 25 < 23) held |= Keys.JUMP;
        return held;
    }

    [MacRoomFact]
    public void TheLastCheckpointDispatchesTheBoss()
    {
        foreach (bool originalSlots in new[] { true, false })
        {
            using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true);
            stage.LoadX3(0, 2);
            var game = stage.Game;
            var player = game.Player;
            var boss = Assert.Single(game.Entities.OfType<Maoh>());
            Assert.False(boss.Alive);
            for (int i = 0; i < 450 && !player.Alive; i++) stage.Tick();
            for (int t = 3; t <= 493; t++)
            {
                stage.Tick(Approach(t));
                if (t is < 487 or > 490) continue;
                Assert.Equal(t == 490, boss.Visible);
                Assert.Equal(t switch
                {
                    < 489 => new Vector(6688, 368),
                    489 => new Vector(6912, 472),
                    _ => new Vector(6784, 472)
                }, boss.Origin);
            }
            Assert.True(boss.Alive, $"slots={originalSlots}, X={player.Origin}, camera={game.Camera.LeftTop}");
            Assert.True(player.InputLocked);
            Assert.Equal(MaohControl.Phase.Waiting, boss.Control.State);
            var arms = game.Entities.OfType<MaohArm>().Where(a => a.Alive).ToArray();
            Assert.Equal(new[] { 1, 0, 2, 3, 4, 5, 6, 7 }, arms.Select(a => a.Part));
            if (originalSlots)
            {
                Assert.Equal(0xD18, boss.CameraEventSlotAddress);
                for (int i = 0; i < arms.Length; i++)
                    Assert.Equal(0xD58 + 64 * i, arms[i].CameraEventSlotAddress);
            }
            VerifyProjection(stage, boss, arms);
            Fight(stage, boss, arms);
            Defeat(stage, boss, arms);
        }
    }

    // Inputs from native_x3_maoh_floor.controls. The only controlled field
    // after the unassisted approach is the seed at the combat boundary.
    internal static Keys Pilot(int t, int x)
    {
        if (t < 1065) return Keys.NONE;
        int step = (t - 1065) % 67;
        bool left = (step < 16 && x > (t < 2601 ? 6911 : 6834)) || t is >= 2601 and < 2683;
        var keys = left ? Keys.LEFT : step is 16 or 17 ? Keys.RIGHT : Keys.NONE;
        if (step < 32) keys |= Keys.JUMP;
        if (step is 19 or 27) keys |= Keys.SHOT;
        return keys;
    }

    private static void VerifyProjection(PackagedStage stage, Maoh boss, MaohArm[] arms)
    {
        var game = stage.Game;
        var plane = Assert.Single(game.Entities.OfType<ParallaxPlane>(), p => p.BackgroundRisePixels > 0);
        for (int t = 494; t <= 1034; t++)
        {
            if (t is >= 809 and <= 938 or 968 or 1034) stage.TickAndRender(Keys.NONE);
            else stage.Tick();
            Assert.Equal(t < 1034, game.Player.InputLocked);
            Assert.Equal(t < 1034, game.BossIntroducing);
            if (t is 647 or 648)
                Assert.Equal(t == 647 ? 6975 : 6976, boss.Origin.X.Floor());
            if (t < 809) continue;
            int shake = t is >= 811 and <= 935 ? t & 1 : 0;
            Assert.Equal(256 + 2 * shake, game.WorldCameraLeftTop.Y.Floor());
            Assert.Equal(shake, game.BackgroundShakeOffset.Y.Floor());
            int y = System.Math.Max(315, 472 - System.Math.Max(0, t - 810));
            Assert.Equal(new Vector(6976, y), boss.Origin);
            Assert.Equal(t switch
            {
                809 => MaohControl.Phase.Waiting,
                <= 967 => MaohControl.Phase.Rising,
                < 1034 => MaohControl.Phase.Filling,
                _ => MaohControl.Phase.Choosing
            }, boss.Control.State);
            Assert.Equal((int)System.Math.Clamp((t - 968) / 2, 0, 32), boss.Control.Fill);
            Assert.Equal(1136 + 472 - y, plane.BackgroundCameraPosition.Y.Floor());
            if (t is 968 or 1034)
            {
                Assert.Equal(t == 968 ? 2 : 6, boss.CurrentAnimation.CurrentFrame);
                var calls = Mock.Get(game).Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite));
                foreach (var sprite in new Sprite[] { boss, arms[1] })
                {
                    var image = sprite.CurrentAnimation;
                    var texture = sprite.SpriteSheet.GetFrameSequence(image.FrameSequenceName)[image.CurrentFrame].Texture;
                    Assert.Contains(calls, c => ReferenceEquals(texture, c.Arguments[0]));
                }
            }
        }
        Assert.Equal(32, boss.Health.Floor());
        Assert.True(boss.HealthHUD.Visible);
        Assert.Equal(new Vector(6784, 256), game.Camera.LeftTop);
        Assert.Equal(new Vector(3648, 1293), plane.BackgroundCameraPosition);
        Assert.Equal((byte?)6, boss.ReleasedQueue);
        Assert.Equal((byte?)2, boss.OriginalObjectPriority);
        Assert.All(arms, a =>
        {
            Assert.Equal((byte?)4, a.ReleasedQueue);
            Assert.Equal((byte?)2, a.OriginalObjectPriority);
            Assert.Equal(a.Part < 2, a.Visible);
        });
    }

    private static void Fight(PackagedStage stage, Maoh boss, MaohArm[] arms)
    {
        var game = stage.Game;
        var plane = Assert.Single(game.Entities.OfType<ParallaxPlane>(), p => p.BackgroundRisePixels > 0);
        var player = game.Player;
        game.RNG.UpdateSeed(0x5034);
        var limits = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        var hits = new List<int>();
        var wounds = new List<int>();
        for (int t = 1035; t <= 4000 && !boss.Exploding; t++)
        {
            int hp = boss.Health.Floor(), health = player.Health.Floor();
            var input = Pilot(t, player.Origin.X.Floor());
            if (t is >= 1180 and <= 1210 or >= 1276 and <= 1306)
            {
                stage.TickAndRender(input);
                int age = t - (t < 1276 ? 1180 : 1276);
                int shake = age < 29 ? age & 1 : 0;
                Assert.Equal(256 + 2 * shake, game.WorldCameraLeftTop.Y.Floor());
                Assert.Equal(shake, game.BackgroundShakeOffset.Y.Floor());
            }
            else stage.Tick(input);
            Assert.True(player.Alive && !player.Dying);
            if (t is >= 1815 and <= 1818 or >= 2619 and <= 2623)
            {
                var expected = t switch
                {
                    1816 => (6784, 6656),
                    1817 => (6782, 6784),
                    2620 => (6784, 6781),
                    2621 => (6781, 6783),
                    2622 => (6783, 6784),
                    _ => (6784, 6784)
                };
                var observed = (game.Camera.Left.Floor(), limits.EffectiveBounds.MinX);
                Assert.True(observed == expected, $"Camera at {t}, expected {expected}, saw {observed}");
                Assert.Equal(t == 1818 ? 6784 : 6656, limits.RequestedBounds.MinX);
            }
            if (t is 1267 or 1268)
            {
                // The initial overlap still exposes the incoming velocity.
                Assert.Equal(t == 1267 ? (-376, -1299) : (138, -512),
                    ((player.Velocity.X * 256).Floor(), (player.Velocity.Y * 256).Floor()));
                Assert.Equal(t == 1268, player.TakingDamage);
            }
            if (t is 1266 or 1267 or 1358 or 1359)
            {
                Assert.Equal(t == 1266 ? 16 : t == 1359 ? 14 : 15, player.Health.Floor());
                if (t == 1358)
                {
                    Assert.Equal(0, player.RemainingInvincibilityFrames);
                    Assert.True(player.IsDamageImmune);
                }
            }
            if (player.Health.Floor() < health) wounds.Add(t);
            if (t is >= 2338 and <= 2346)
            {
                int shift = t switch { <= 2340 => 0, <= 2344 => 256 * (t - 2340), 2345 => 1024, _ => 1400 };
                Assert.Equal(XSharp.Math.Fixed.FixedSingle.FromSubpixels(1773964 - shift), player.Origin.X);
            }
            if (t is 1089 or 1090 or 2843 or 2986 or 2987)
            {
                var timer = typeof(Maoh).GetProperty("DamageFlashTicks",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                Assert.Equal(t >= 2986 ? 0 : t == 1090 ? 59 : 60, Assert.IsType<int>(timer!.GetValue(boss)));
            }
            if (hp > boss.Health.Floor())
            {
                hits.Add(t);
                Assert.Equal(32 - 2 * hits.Count, boss.Health.Floor());
            }
            if (t is 1035 or 1163 or 1259)
                Assert.Equal(t == 1035 ? MaohControl.Phase.Oscillating :
                    t == 1163 ? MaohControl.Phase.Vertical : MaohControl.Phase.Aiming, boss.Control.State);
            if (t < 1162) Assert.Equal(1293 + boss.Control.Lift, plane.BackgroundCameraPosition.Y.Floor());
            if (t is 1180 or 1181)
            {
                int Map(int x, int y) => game.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.ID ?? 0;
                int[] lower = t == 1180 ? [294, 295, 294, 295, 294] : [294, 176, 241, 25, 294];
                for (int i = 0; i < 5; i++)
                {
                    Assert.Equal(lower[i], Map(7057 + 32 - 16 * i, 403));
                    Assert.Equal(t == 1180 ? 292 : 0, Map(7057 - 32 + 16 * i, 387));
                }
            }
            if (t is 1180 or 1276)
            {
                var leader = arms[t == 1180 ? 0 : 1];
                Assert.Equal(MaohArmControl.Phase.Holding, leader.Control.State);
                Assert.Equal(383, leader.Origin.Y.Floor());
                Assert.Equal(t == 1180 ? 45561 : 27090, game.RNG.Value);
                Assert.Equal(4, game.Entities.OfType<MaohDebris>().Count(a => a.Alive));
            }
        }
        Assert.True(boss.Exploding);
        Assert.Equal(new[] { 1089, 1156, 1223, 1357, 1424, 1692, 1759, 1826,
            1893, 2161, 2228, 2295, 2709, 2776, 2843, 2987 }, hits);
        Assert.Equal(new[] { 1267, 1359, 1602, 1945, 2037, 2301, 2622, 2861 }, wounds);
        Assert.Equal(8, player.Health.Floor());
        Assert.True(player.InputLocked);
    }

    private static void Defeat(PackagedStage stage, Maoh boss, MaohArm[] arms)
    {
        var game = stage.Game;
        var plane = Assert.Single(game.Entities.OfType<ParallaxPlane>(), p => p.BackgroundRisePixels > 0);
        for (int age = 1; age < 894; age++)
        {
            if (age is 63 or 432 or 433 or 551 or 552) stage.TickAndRender(Keys.NONE);
            else stage.Tick();
            Assert.True(game.Player.InputLocked);
            Assert.Equal(age, boss.ExplodingFrameCounter);
            Assert.Equal(age < 552, boss.Visible);
            if (age is >= 433 and <= 449)
                Assert.Equal(768 - 16 * (age - 433), plane.BackgroundCameraPosition.Y.Floor());
            if (age is 623 or 624 or 754)
                Assert.Equal(age == 623 ? 8 : age == 624 ? 7 : 0, arms.Count(a => a.Alive));
        }
        stage.Tick();
        Assert.False(boss.HealthHUD.Visible);
        Assert.Empty(game.Entities.OfType<MaohArm>().Where(a => a.Alive));
        Assert.True(game.Player.Alive);
        Assert.Equal(6784, game.Camera.Left.Floor());
        Assert.True(game.Player.InputLocked);
        var ally = Assert.Single(game.Entities.OfType<MaohPartner>());
        int x = game.Player.PixelOrigin.X.Floor();
        bool facesRight = x >= 6912;
        int companionX = x + (facesRight ? -48 : 48);
        for (int t = 1; t <= 475; ++t)
        {
            Assert.False(game.Player.StageExitActive);
            if (t is 15 or 23 or 122 or 355 or 389 or 450 or 473)
                stage.TickAndRender(Keys.SHOT);
            else stage.Tick(Keys.SHOT);
            Assert.True(game.Player.InputLocked);
            Assert.Equal(System.Math.Max(x - 128, 6784 - (t - 1) * 2), game.Camera.Left.Floor());
            var phase = t switch
            {
                < 15 => MaohDepartureControl.Step.Drop,
                < 23 => MaohDepartureControl.Step.Land,
                < 390 => MaohDepartureControl.Step.Talk,
                < 450 => MaohDepartureControl.Step.Stand,
                < 458 => MaohDepartureControl.Step.Prepare,
                < 474 => MaohDepartureControl.Step.Beam,
                474 => MaohDepartureControl.Step.Leave,
                _ => MaohDepartureControl.Step.Done
            };
            Assert.True(ally.Control.Phase == phase, $"Departure {t} expected {phase}, saw {ally.Control.Phase}.");
            Assert.Equal(t < 473, ally.Control.Submitted);
            if (t is >= 15 and < 458)
            {
                Assert.Equal((companionX, (375 << 8) + 20), (ally.Origin.X.Floor(), ally.Origin.Y.RawValue >> 8));
                Assert.Equal(facesRight ? Direction.RIGHT : Direction.LEFT, ally.Direction);
                if (t >= 23) Assert.NotEqual(ally.Direction, game.Player.Direction);
            }
            if (t is >= 23 and <= 389)
            {
                var hud = Assert.Single(game.Entities.OfType<X3CapsuleDialogueHUD>());
                Assert.Equal(0x3C, hud.InitialMessageId);
                if (t == 121)
                {
                    Assert.Equal(96, hud.WindowState.Value.HalfWidth);
                    Assert.Equal(32, hud.WindowState.Value.HalfHeight);
                    Assert.Null(hud.TextState);
                }
                if (t == 122) Assert.Equal(X3CapsuleDialogueTextControl.Phase.StartupWait, hud.TextState.Value.Phase);
                if (t == 355) Assert.Equal(X3CapsuleDialogueTextControl.Phase.Finished, hud.TextState.Value.Phase);
                Assert.Equal(t != 389, hud.DialogueSignals.Printing);
            }
        }
        Assert.True(game.Player.StageExitActive);
        Assert.Equal(480, game.Player.VictoryTimer);
        VerifyDeparture(stage);
    }

    private static void VerifyDeparture(PackagedStage stage)
    {
        var game = stage.Game;
        var x = game.Player;
        // The signal belongs to the same visit as the last fixed-slot
        // update. $00:9D5F first decrements the deadline on the next visit.
        using var samples = new MemoryStream();
        using var writer = new BinaryWriter(samples);
        for (int n = 0; n <= 336; ++n)
        {
            if (n > 0) stage.Tick();
            if (n == 1)
            {
                Assert.Empty(game.Entities.OfType<MaohPartner>());
                Assert.Empty(game.Entities.OfType<X3CapsuleDialogueHUD>());
            }
            Assert.True(x.InputLocked && x.StageExitActive && x.Invincible);
            Assert.False(game.FadingControl.Fading);
            Assert.Equal(480 - n, x.VictoryTimer);
            Assert.Equal(n is >= 251 and < 309, x.VictoryPosing);
            Assert.Equal(n is >= 309 and < 317, x.State == PlayerState.PRE_TELEPORTING);
            Assert.Equal(n >= 317, x.Teleporting);
            Assert.Equal(n < 336, x.Visible);
            writer.Write(x.Origin.X.RawValue >> 8);
            writer.Write(x.Origin.Y.RawValue >> 8);
            writer.Write(game.WorldCameraLeftTop.X.Floor());
            writer.Write(game.WorldCameraLeftTop.Y.Floor());
            writer.Write((ushort)x.VictoryTimer);
            writer.Write(x.VictoryPosing);
            writer.Write(x.State == PlayerState.PRE_TELEPORTING);
            writer.Write(x.Teleporting);
            writer.Write(x.Visible);
        }
        Assert.Equal("7082F5618B761B9A4EAC34F1B0D912F2E9E1825FB5D9BCCC6BFBD85CEF6C09F1",
            Convert.ToHexString(SHA256.HashData(samples.ToArray())));
        // The one-level test campaign uses the standard fade callback.
        stage.Tick();
        Assert.True(game.FadingControl.Fading);
        for (int i = 0; i < 65 && game.Player == x; i++) stage.Tick();
        Assert.NotSame(x, game.Player);
        Assert.NotNull(game.Player);
        Assert.False(game.BossBattle);
        Assert.False(game.FadingControl.Fading);
    }
}
