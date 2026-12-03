using Moq;
using Moq.Protected;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void GodModeSurvivesBossDoorCompletionAndBlocksActualDamageAfterTemporaryProtectionEnds()
    {
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var c = ConsoleForTest();
        Execute(c, "sv_cheats 1; god");
        player.StartBossDoorCrossing();
        Assert.True(player.Invincible);
        player.StopBossDoorCrossing();
        Assert.False(player.Invincible); // The door's own protection ends normally.
        Assert.True(player.GodMode);
        Assert.True(player.IsDamageImmune);
        Assert.True(c.Variables["sv_god"].Bool);
        var health = player.Health;
        player.Hurt(player, 1);
        Assert.Equal(health, player.Health);
        player.HurtAfterAcceptedContact(player, 1);
        Assert.Equal(health, player.Health);
        Assert.False(player.TakingDamage);
        Assert.False(player.NoClip);
        Execute(c, "god");
        Assert.False(player.GodMode);
        Assert.False(player.IsDamageImmune);
        var stream = new Mock<ISoundStream>();
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(stream.Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { { "X Hurt", 0 } });
        player.Hurt(player, 1);
        Assert.Equal(health - (FixedSingle)1, player.Health);
    }

    [Fact]
    public void GodModeReleasesAnExistingCaptureAndPreventsFurtherCapture()
    {
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var owner = Captor();
        Assert.True(player.TryCapture(owner));
        engine.PlayerGodMode = true;
        Assert.False(player.IsCaptured);
        Assert.False(player.Static);
        Assert.False(player.TryCapture(owner));
        engine.PlayerGodMode = false;
        Assert.True(player.TryCapture(owner));
    }

    [Fact]
    public void EndingACutsceneDoesNotEndGodAndGodDoesNotLatchTheCutsceneInvincibility()
    {
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var c = ConsoleForTest(); Execute(c, "sv_cheats 1; god");
        bool saved = player.Invincible;
        Assert.False(saved);
        player.Invincible = true;
        player.Invincible = saved;
        Assert.True(player.IsDamageImmune);
        Execute(c, "god");
        Assert.False(player.IsDamageImmune);
        Assert.False(player.Invincible);
        player.MakeInvincible(60);
        Assert.False(c.Variables["sv_god"].Bool);
        Assert.True(player.IsDamageImmune);
    }
}
