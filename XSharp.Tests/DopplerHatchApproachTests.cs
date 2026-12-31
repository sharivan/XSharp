using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using XSharp.Engine.Sound;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerHatchApproachTests
{
    // Exercise the real schema-3 lookup and command dispatch without audio
    // assets. PackagedStage supplies the silent decoder and muted channels.
    private static void MountMusic(BaseEngine engine)
    {
        const string root = "Sounds/Native/X3/Music/";
        var assembly = new Mock<Assembly>();
        assembly.Setup(a => a.GetName()).Returns(new AssemblyName("SigmaMusicTest"));
        var names = new List<string>();
        void Add(string file, byte[] bytes)
        {
            names.Add(root + file);
            assembly.Setup(a => a.GetManifestResourceStream(root + file)).Returns(() => new MemoryStream(bytes));
        }
        var entries = new byte[] { 0x1B, 0x2D, 0x2E }.Select(id =>
        {
            string file = $"x3-music-{id:X2}.flac";
            byte[] stub = [id];
            Add(file, stub);
            return new
            {
                id, file, sampleRate = 32000, audioFrames = 180 * 32000, lossless = false,
                sha256 = Convert.ToHexString(SHA256.HashData(stub)), pcmSha256 = ""
            };
        }).ToArray();
        Add("manifest.json", JsonSerializer.SerializeToUtf8Bytes(new { schema = 3, entries }));
        assembly.Setup(a => a.GetManifestResourceNames()).Returns(names.ToArray());
        engine.RegisterAssetAssembly(assembly.Object);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ChargeOnTheLeftEdgeRetainsTheIncomingCellAndReachesTheDialogueOnFoot(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true)
        {
            IncludePlayerBanks = true
        };
        var game = stage.Game;
        stage.LoadX3(13, 0, levelTest: true);
        var part = new ArmorPartEquipment(OriginalGame.X3);
        game.EquipArmor(new ArmorLoadout { Helmet = part, Body = part, Arms = part, Legs = part });
        for (int i = 0; i < 400 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var player = game.Player;
        var hatch = Assert.Single(game.Entities.OfType<DopplerHatch>());
        var sigma = Assert.Single(game.Entities.OfType<DopplerSigma>());
        for (int i = 0; i < 126; i++) stage.Tick(Keys.SHOT);
        player.Direction = Direction.LEFT;
        for (int i = 0; i < 9; i++) stage.Tick(Keys.JUMP | Keys.SHOT);
        DopplerHatchStageTests.Approach(stage, 1894, 2789, Keys.SHOT);
        Assert.Equal((byte)25, player.AirPresentation?.Image);
        Assert.True(player.NativeWeaponChargeCounter >= 120);
        var incoming = player.AirPresentation;
        var walking = new List<int?>();
        for (int t = 2; t <= 149; t++)
        {
            if (t is 2 or 67 or 90 or 149) stage.TickAndRender(Keys.SHOT);
            else stage.Tick(Keys.SHOT);
            Assert.Equal(incoming, player.AirPresentation);
            if (originalSlots) Assert.Equal((byte)25, player.X3Followers?.Arms.Pose.Image);
            Assert.True(player.InputLocked);
        }
        Assert.True(hatch.Control.Closed);
        Assert.Equal(2736, player.Origin.Y.Floor());
        stage.TickAndRender(Keys.SHOT);
        Assert.True(player.Falling && player.InputLocked);
        Assert.Equal(2735, player.Origin.Y.Floor());
        stage.TickAndRender(Keys.SHOT);
        Assert.True(player.Standing && player.Landed && player.InputLocked);
        for (int i = 0; i < 190 && sigma.Opening.Step != 8; i++)
        {
            stage.TickAndRender(Keys.SHOT | Keys.RIGHT | Keys.JUMP);
            Assert.True(player.InputLocked);
            if (!player.Walking) continue;
            // $05:9492 turns right on the last walking submission.
            Assert.Equal(player.Origin.X.Floor() < 1858 ? Direction.RIGHT : Direction.LEFT, player.Direction);
            Assert.Equal("Walking", player.CurrentAnimationName);
            Assert.Equal(2735, player.Origin.Y.Floor());
            Assert.Null(player.AirPresentation);
            Assert.False(player.TryGetNativeArmorPose(out _));
            walking.Add(player.WalkingPresentationIndex);
        }
        Assert.Equal(8, sigma.Opening.Step);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.True(player.Standing);
        Assert.Equal("Stand", player.CurrentAnimationName);
        Assert.Equal(1857, player.Origin.X.Floor());
        Assert.True(player.InputLocked);
        Assert.Equal(new int?[] { 0, 0, 1, 1, 3, 3, 3, 6, 6, 6, 9, 9, 9, 12, 12, 14, 14,
            16, 16, 16, 19, 19, 19, 22, 22, 22 }, walking);
        Assert.Null(player.MovementRequestPresentation);
        Assert.Null(player.AirPresentation);
        Assert.False(player.TryGetNativeArmorPose(out _));
        for (int i = 0; i < 900 && !sigma.Fighting; i++) stage.Tick(Keys.SHOT);
        Assert.True(sigma.Fighting);
        Assert.False(player.InputLocked);
        Assert.True(player.Standing);
    }

    [Fact]
    public void AReplacementTrackDoesNotInheritTheFadeAtHandoff()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        MountMusic(game);
        stage.LoadX3(13, 0, levelTest: true);
        for (int i = 0; i < 400 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var hatch = (IStageMusicEffect)Assert.Single(game.Entities.OfType<DopplerHatch>());
        var sigma = (IStageMusicEffect)Assert.Single(game.Entities.OfType<DopplerSigma>());
        DopplerHatchStageTests.Approach(stage);
        for (int i = 0; i < 100; i++) stage.Tick();
        Assert.True(hatch.StageMusicGain < 1);
        Assert.True(game.PlayNativeMusic(OriginalGame.X3, 0x2D));
        var channel = game.GetSoundChannelByIndex(3);
        for (int i = 0; i < 160; i++)
        {
            stage.Tick();
            Assert.Equal(1f, hatch.StageMusicGain * sigma.StageMusicGain);
            Assert.True(channel.Playing);
            Assert.Contains("Native/X3/Music/2D", channel.Stream.Source.Names);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void HatchAndSigmaOwnOnlyTheirCurrentTrackThroughBothDefeats(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        var game = stage.Game;
        MountMusic(game);
        var commands = new List<byte>();
        game.NativeMusicRequested += (source, id) =>
        {
            Assert.Equal(OriginalGame.X3, source);
            commands.Add(id);
        };
        stage.LoadX3(13, 0, levelTest: true);
        var player = game.Player;
        var sigma = Assert.Single(game.Entities.OfType<DopplerSigma>());
        for (int i = 0; i < 400 && player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var channel = game.GetSoundChannelByIndex(3);
        Assert.True(Consts.ENABLE_OST);
        void Playing(byte id)
        {
            Assert.True(channel.Playing, $"Expected {id:X2} after {Convert.ToHexString(commands.ToArray())}");
            Assert.Contains($"Native/X3/Music/{id:X2}", channel.Stream.Source.Names);
        }
        Playing(0x1B);
        commands.Clear();
        player.Invincible = true;
        var hatch = Assert.Single(game.Entities.OfType<DopplerHatch>());
        var effects = game.GetSoundChannelByIndex(2);
        effects.Stream.UpdateSource(channel.Stream.Source, 8192, 0);
        effects.Stream.Play();
        DopplerHatchStageTests.Approach(stage);
        Assert.False(effects.Playing);
        var entrance = new NativeMusicFadeControl();
        entrance.Submit(0xF6, 1, delay: 2);
        for (int i = 0; i < 260; i++)
        {
            stage.Tick(Keys.SHOT);
            entrance.Advance();
            var gain = ((IStageMusicEffect)hatch).StageMusicGain * ((IStageMusicEffect)sigma).StageMusicGain;
            Assert.Equal(entrance.EffectiveLevel != 0, channel.Playing);
            if (channel.Playing) Assert.Equal(entrance.Gain, gain);
        }
        Assert.Empty(commands);
        void Combat(bool kaiser, byte theme)
        {
            for (int i = 0; i < 2200 && !sigma.Fighting; i++) stage.Tick(Keys.SHOT);
            Assert.True(sigma.Fighting);
            Assert.Equal(kaiser, sigma.Kaiser);
            Assert.False(player.InputLocked);
            Assert.Equal(theme, Assert.Single(commands));
            Playing(theme);
            commands.Clear();
            player.Hurt(sigma, 32);
            Assert.True(sigma.Exploding);
            Assert.True(player.InputLocked);
            var fade = new NativeMusicFadeControl();
            fade.Submit(0xF6, 1);
            for (int t = 1; t <= 300; t++)
            {
                stage.Tick(Keys.SHOT);
                fade.Advance();
                Assert.Equal(fade.Gain, sigma.StageMusicGain);
                Assert.True(player.InputLocked);
                Assert.Empty(commands);
            }
        }
        Combat(false, 0x2D);
        Combat(true, 0x2E);
        for (int t = 301; t <= 673; t++)
        {
            stage.Tick(Keys.SHOT);
            if (t < 673) Assert.Empty(commands);
        }
        Assert.Equal(0x1B, Assert.Single(commands));
        Playing(0x1B);
        for (int t = 674; t <= 703; t++) stage.Tick(Keys.SHOT);
        Assert.Equal(0x1B, Assert.Single(commands));
        Playing(0x1B);
    }
}
