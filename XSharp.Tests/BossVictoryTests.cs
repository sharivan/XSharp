using Moq;
using Moq.Protected;
using XSharp.Engine.Sound;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void DefeatBoss(Probe player)
    {
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 4).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Boss Defeated", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Boss Defeated"] = 0 });
        var demo = new DemoGameManager("victory", new LevelDefinition("stage", () => new MemoryStream()));
        demo.OnBossDefeated(engine, player);
    }

    [Theory]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void DefaultVictoryTurnsInPlace(string profile)
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        PutCommandPlayerOnFloor(player);
        player.Direction = Direction.LEFT;
        DefeatBoss(player);
        Assert.False(player.X1VictoryActive);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(128, player.Origin.X.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StrictVictoryWalksToCenterWithoutDependingOnBossType(bool airborne)
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        PutCommandPlayerOnFloor(player);
        if (airborne)
        {
            player.Origin -= new XSharp.Math.Fixed.Geometry.Vector(0, 32);
            player.Fall();
        }
        DefeatBoss(player);
        Assert.True(player.X1VictoryActive);
        Assert.True(player.InputLocked);
        Assert.True(player.Invincible);
        for (int i = 0; i < 120 && System.Math.Abs(player.Origin.X.Floor() - 256) >= 2; i++)
        {
            player.Tick(Keys.NONE);
            if (player.Origin.X > 128)
                Assert.True(player.Landed);
        }
        Assert.InRange(player.Origin.X.Floor(), 255, 257);
    }
}
