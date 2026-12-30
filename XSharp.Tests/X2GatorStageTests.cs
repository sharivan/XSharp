using System.Reflection;
using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using Phase = XSharp.Bosses.X2.WheelGatorControl.Phase;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2GatorStageTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SceneryWaitsForTeleportAndOnlyTheActivePulseRunsDuringTheDoor(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots);
        stage.LoadX2(8, 3);
        var game = stage.Game;
        // Use the checkpoint initialization seed once, before READY. The
        // retry must carry both clocks through the actual campaign reload.
        game.RNG.UpdateSeed(0x634B);
        string approach = Approach(false);
        Assert.Equal("2263aa0c9b41ab5423318f7c2790c720ad9350f0607bf27eb845ddfb2fba6d7e", approach);

        game.Player.Lives = 1;
        game.Player.Health = 1;
        using var bytes = new MemoryStream();
        using var trace = new BinaryWriter(bytes);
        var scroll = Assert.Single(game.Entities.OfType<BackgroundScroll>());
        for (int t = 540; t <= 1022; t++)
        {
            stage.Tick();
            var counter = unchecked((byte)ILogicClockSource.GetTick(scroll));
            var bg = scroll.BackgroundCameraPosition;
            Assert.Equal((t + 1 + System.Math.Max(0, t - 831)) & 255, counter);
            if (t >= 831)
            {
                Assert.Equal(60410, game.RNG.Value);
                Assert.Equal(2371 + System.Math.Max(0, t - 861), bg.X.Floor());
            }
            trace.Write((ushort)counter);
            trace.Write(game.RNG.Value);
            trace.Write((ushort)bg.X.Floor());
            trace.Write((ushort)bg.Y.Floor());
        }
        Assert.Equal("03cf40cd39f7d3fe9024a2b48228c7b512e55a0c222d32fd988a6a2a53341e31",
            Convert.ToHexStringLower(SHA256.HashData(bytes.ToArray())));
        Assert.Equal("4c5f1d2b19330e97efbf5aecc1081fa01d8a202db634036eed72f3d2c8a22267", Approach(true));

        string Approach(bool retry)
        {
            for (int i = 0; i < 640 && game.Player is not { Alive: true, PlayerSpawning: true }; i++)
            {
                stage.Tick();
                if (retry && game.Player is { Spawning: true, Alive: false })
                {
                    var opening = Assert.Single(game.Entities.OfType<ScreenShake>(), s => s.UseSourceLogicClock);
                    Assert.True(opening.CameraShakeActive);
                    Assert.Equal(3584, game.Camera.EventScroll.X.Floor());
                }
            }
            Assert.Equal(1288, game.Player.Origin.Y.Floor());
            Assert.Equal(retry ? 42382 : 30310, game.RNG.Value);
            var background = Assert.Single(game.Entities.OfType<BackgroundScroll>());
            var shake = Assert.Single(game.Entities.OfType<ScreenShake>(), s => s.UseSourceLogicClock);
            using var samples = new MemoryStream();
            using var output = new BinaryWriter(samples);
            for (int t = 2; t <= (retry ? 349 : 539); t++)
            {
                if (t > 2) stage.Tick(t is >= 20 and <= 97 ? Keys.RIGHT : Keys.NONE);
                var bg = background.BackgroundCameraPosition;
                var fg = game.Camera.EventScroll;
                var counter = unchecked((byte)ILogicClockSource.GetTick(shake));
                int x = 1792 + (t < 97 ? t : 96 + System.Math.Max(0, t - 348));
                Assert.True(x == bg.X.Floor(), $"Visit {t}, expected background X={x}, found {bg.X}");
                Assert.Equal(((retry ? 190 : 0) + t + 1) & 255, counter);
                bool pulse = retry ? t is <= 40 or >= 65 and <= 114 : t is >= 63 and <= 112;
                Assert.Equal(pulse, shake.CameraShakeActive);
                Assert.Equal(pulse && t % 2 == 0 ? 2 : 0, (fg.X - game.Camera.Left).Floor());
                output.Write((ushort)counter);
                output.Write(game.RNG.Value);
                output.Write((ushort)fg.X.Floor());
                output.Write((ushort)fg.Y.Floor());
                output.Write((ushort)bg.X.Floor());
                output.Write((ushort)bg.Y.Floor());
                output.Write((ushort)(shake.CameraShakeActive ? 1 : 0));
            }
            return Convert.ToHexStringLower(SHA256.HashData(samples.ToArray()));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PackagedFightCanRestoreCombatBranchesAndExitOverTheOil(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots);
        stage.LoadX2(8, 3);
        var game = stage.Game;
        for (int f = 0; f < 520 && game.Player is not { Alive: true, Landed: true, PlayerSpawning: false, InputLocked: false }; f++)
            stage.Tick();

        // The save includes delegates bound to the host. Its test proxy
        // lives in memory, so the serializer cannot resolve it by path.
        Assembly? ResolveHost(object? _, ResolveEventArgs e) =>
            e.Name == game.GetType().Assembly.FullName ? game.GetType().Assembly : null;
        var keys = Keys.NONE;
        AppDomain.CurrentDomain.AssemblyResolve += ResolveHost;
        try
        {
            Assert.Equal(0, WheelGatorSmoke.Run(game, input => keys = input, () => stage.Tick(keys)));
        }
        finally
        {
            AppDomain.CurrentDomain.AssemblyResolve -= ResolveHost;
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CheckpointThreeReopensAfterTheFirstSubmergedShot(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots);
        stage.LoadX2(8, 3);
        var game = stage.Game;
        WheelGator? first = null;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            // The READY display is outside the CPU trace. The first visible
            // movement is the third player visit, eight pixels below spawn.
            for (int i = 0; i < 640 && game.Player is not { Alive: true, PlayerSpawning: true }; i++)
                stage.Tick();
            var player = game.Player;
            Assert.True(player.Alive && player.PlayerSpawning);
            Assert.Equal(1288, player.Origin.Y.Floor());
            Assert.Equal(3712, player.Origin.X.Floor());
            Assert.Equal(3, game.CurrentCheckpoint.Point);
            Assert.Equal(16, player.Health);
            Assert.False(game.BossBattle || game.BossIntroducing);
            var boss = Assert.Single(game.Entities.OfType<WheelGator>());
            var door = game.Entities.OfType<BossDoor>().MaxBy(d => d.Origin.X.Floor())!;
            var sprite = Assert.Single(game.Entities.OfType<BossDoorSprite>(), s => s.Door == door);
            var cells = new List<byte>();
            Assert.NotSame(first, boss);
            Assert.False(boss.Alive);
            if (attempt == 1)
            {
                Assert.Equal(0, player.Lives);
                Assert.Null(game.GameManager.Context.SelectedWeaponId);
                Assert.DoesNotContain(game.Entities.OfType<WheelGatorShot>(), s => s.Alive);
            }

            using var entry = new MemoryStream();
            using var positions = new BinaryWriter(entry);
            for (int t = 3; t <= 539; t++)
            {
                stage.Tick(t is >= 20 and <= 97 ? Keys.RIGHT : Keys.NONE);
                positions.Write((ushort)player.Origin.X.Floor());
                positions.Write((ushort)((player.Origin.X.RawValue >> 8) & 255));
                positions.Write((ushort)player.Origin.Y.Floor());
                positions.Write((ushort)((player.Origin.Y.RawValue >> 8) & 255));
                if (t >= 149)
                {
                    positions.Write((ushort)game.Camera.Left.Floor());
                    positions.Write((ushort)game.Camera.Top.Floor());
                }
                var panel = t switch
                {
                    < 97 => BossDoorState.READY,
                    < 149 => BossDoorState.OPENING,
                    < 267 => BossDoorState.OPEN,
                    < 349 => BossDoorState.CLOSING,
                    _ => BossDoorState.READY
                };
                Assert.True(panel == door.State, $"Attempt {attempt + 1}, visit {t}, expected {panel}, found {door.State}");
                if (t is >= 97 and < 349)
                {
                    var animation = sprite.CurrentAnimation;
                    var sequence = animation.SpriteSheet.GetFrameSequence(animation.FrameSequenceName);
                    var source = sequence[animation.CurrentFrame].SourceBox;
                    // Native poses in the order of the 32px atlas columns.
                    // Column zero is transparent during the crossing.
                    ReadOnlySpan<byte> images = [8, 255, 0, 4, 5, 1, 2, 3, 6, 7];
                    cells.Add(images[source.Left.Floor() / 32]);
                }
                if (t is >= 97 and <= 267)
                    Assert.Equal(976488 + 116 * System.Math.Max(0, t - 149), player.Origin.X.RawValue >> 8);
                if (t is 293 or 294)
                    Assert.Equal(t == 293 ? "Falling" : "Stand", player.CurrentAnimationName);
                if (t == 349)
                {
                    Assert.Equal(1469, player.Origin.Y.Floor());
                    Assert.Equal(65071, boss.Surface!.Control.Height256);
                }
                var phase = t switch
                {
                    < 349 => Phase.Entry,
                    < 361 => Phase.Load,
                    < 393 => Phase.IntroRise,
                    < 415 => Phase.IntroFall,
                    < 539 => Phase.Fill,
                    _ => Phase.Dive
                };
                Assert.True(boss.Control.Current == phase, $"Visit {t}, expected {phase}, found {boss.Control.Current}");
            }
            Assert.Equal("07a63f07342e75d31d4bbed2ee868426d220641f98d66e49647f43f52f6db7c1",
                Convert.ToHexStringLower(SHA256.HashData(entry.ToArray())));
            Assert.Equal("488b1f9158996ec63b3de73fd2f8e96329d3c34f57a6063d32e1f7d10ac56cda",
                Convert.ToHexStringLower(SHA256.HashData(cells.ToArray())));
            Assert.True(game.BossBattle && !game.BossIntroducing);
            Assert.False(player.InputLocked);
            Assert.Equal(32, boss.Health);
            if (attempt == 1) break;
            first = boss;
            player.Lives = 1;
            player.Health = 1;
            using var bytes = new MemoryStream();
            using var trace = new BinaryWriter(bytes);
            for (int t = 540; t <= 831; t++)
            {
                stage.Tick();
                trace.Write((ushort)player.Origin.X.Floor());
                trace.Write((ushort)((player.Origin.X.RawValue >> 8) & 255));
                trace.Write((ushort)player.Origin.Y.Floor());
                trace.Write((ushort)((player.Origin.Y.RawValue >> 8) & 255));
                trace.Write((ushort)boss.Origin.Y.Floor());
                trace.Write((ushort)player.Health.Floor());
                Assert.Equal(t == 831, player.Dying);
            }
            Assert.Equal("2c08b14edb0114945ca7e75b507a975c9eed515dcb2752b0e9e30db28ca5911a",
                Convert.ToHexStringLower(SHA256.HashData(bytes.ToArray())));
            Assert.False(player.StageExitActive);
        }
    }
}
