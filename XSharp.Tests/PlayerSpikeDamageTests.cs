using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // 0a765fea, docs/parity/native-spike-profiles/contacts.csv. The four visits
    // use the managed probe's translated tile. Only HP is compared across hosts.
    // X3 up/left exercise the material handlers without a base-layout fixture.
    public static IEnumerable<object[]> SpikeContactCases()
    {
        foreach (string profile in new[] { "x1", "x1-strict", "x2", "x3" })
        foreach (Direction side in new[] { Direction.UP, Direction.DOWN, Direction.LEFT, Direction.RIGHT })
        foreach (bool immune in new[] { false, true })
        {
            bool x1 = profile is "x1" or "x1-strict";
            yield return [profile, side, 0, immune, immune ? 16 : x1 ? 8 : 14, 0];
            yield return [profile, side, 1, immune, immune ? 16 : x1 ? 12 : 15, profile == "x3" && !immune ? 0x80 : 0];
            if (profile == "x3" && side is Direction.RIGHT or Direction.DOWN)
                yield return [profile, side, 2, immune, immune ? 16 : 15, immune ? 0 : 0x20];
        }
    }

    [Theory]
    [MemberData(nameof(SpikeContactCases))]
    public void NonLethalSpikeContactUsesNativeRequestBeforeArmor(
        string profile, Direction side, int body, bool immune, int expectedHealth, int barrier)
    {
        var player = PrepareSpikeContact(PlayerPhysicsProfile.FromName(profile), side);
        if (body != 0)
        {
            var game = profile switch
            {
                "x1" or "x1-strict" => OriginalGame.X1,
                "x2" => OriginalGame.X2,
                _ => OriginalGame.X3
            };
            engine.EquipArmor(ArmorParts.Body, new(game, body == 2));
        }
        if (immune)
            player.MakeInvincible(60);

        var keys = side switch { Direction.LEFT => Keys.LEFT, Direction.RIGHT => Keys.RIGHT, _ => Keys.NONE };
        bool touched = false;
        var changes = new List<FixedSingle>();
        player.HealthChangedEvent += (_, hp) => changes.Add(hp);
        for (int visit = 0; visit < 4; visit++)
        {
            player.Tick(keys);
            touched |= side switch
            {
                Direction.UP => player.TouchingNonLethalSpikeUp,
                Direction.DOWN => player.LandedOnNonLethalSpike,
                Direction.LEFT => player.TouchingNonLethalSpikeLeft,
                _ => player.TouchingNonLethalSpikeRight
            };
            if (visit == 0 && side == Direction.UP && player.Physics.DeferWorldCeilingContact)
            {
                Assert.True(touched);
                Assert.Equal(112, player.CollisionBox.Top.Floor());
                Assert.Equal((FixedSingle)expectedHealth, player.Health);
            }
        }
        Assert.Equal((FixedSingle)expectedHealth, player.Health);
        Assert.Equal(!immune, player.TakingDamage);
        Assert.Equal((byte)barrier, player.BodyBarrierState.Flags);
        if (immune)
        {
            Assert.True(touched);
            Assert.Empty(changes);
        }
        else
            Assert.Equal((FixedSingle)expectedHealth, Assert.Single(changes));
    }

    [Theory]
    [InlineData("legacy")]
    [InlineData("common")]
    [InlineData("custom")]
    public void NonLethalSpikeRetainsGenericPhysicsDamage(string name)
    {
        // Display names are not an original-game selector.
        var physics = name == "custom" ? new PlayerPhysicsProfile { Name = "x2" } : PlayerPhysicsProfile.FromName(name);
        var player = PrepareSpikeContact(physics, Direction.DOWN);
        for (int visit = 0; visit < 4; visit++)
            player.Tick(Keys.NONE);
        Assert.Equal((FixedSingle)12, player.Health);
        Assert.True(player.TakingDamage);
    }

    [Theory]
    [InlineData("x1-strict", false)]
    [InlineData("x1-strict", true)]
    [InlineData("x2", false)]
    [InlineData("x2", true)]
    public void DeferredSpikeCeilingRespectsGodModeAndNoClip(string profile, bool noClip)
    {
        var player = PrepareSpikeContact(PlayerPhysicsProfile.FromName(profile), Direction.UP);
        player.GodMode = !noClip;
        player.NoClip = noClip;
        player.Tick(Keys.NONE);
        Assert.Equal(!noClip, player.TouchingNonLethalSpikeUp);
        Assert.Equal((FixedSingle)16, player.Health);
        Assert.False(player.TakingDamage);
        Assert.False(player.Dying);
    }

    [Theory]
    [InlineData("x1-strict", false)]
    [InlineData("x1-strict", true)]
    [InlineData("x2", false)]
    [InlineData("x2", true)]
    public void DeferredLethalSpikeCeilingChecksImmunityAfterCorrection(string profile, bool immune)
    {
        var player = PrepareSpikeContact(PlayerPhysicsProfile.FromName(profile), Direction.UP, CollisionData.LETHAL_SPIKE);
        engine.EquipArmor(ArmorParts.Body, new(profile == "x2" ? OriginalGame.X2 : OriginalGame.X1));
        if (immune)
            player.MakeInvincible(60);
        player.Tick(Keys.NONE);
        Assert.Equal(112, player.CollisionBox.Top.Floor());
        Assert.Equal((FixedSingle)(immune ? 16 : 0), player.Health);
        Assert.Equal(!immune, player.Dying);
    }

    private Probe PrepareSpikeContact(PlayerPhysicsProfile physics, Direction side,
        CollisionData material = CollisionData.NON_LETHAL_SPIKE)
    {
        var manager = new DemoGameManager("spikes", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.PlayerPhysics = physics;
        var player = CapturePlayer();
        player.ApplyConsolePhysics(physics);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["X Hurt"] = 0 });
        Assert.Equal((FixedSingle)16, player.Health);
        engine.World.ForegroundLayout.AddMap((128, 96), material);
        if (side is Direction.DOWN or Direction.UP)
        {
            player.Fall();
            player.Origin = (136, side == Direction.DOWN ? 80 : 128);
            player.Origin += (0, side == Direction.DOWN ? 95 - player.CollisionBox.Bottom : 112 - player.CollisionBox.Top);
            player.Velocity = (0, side == Direction.DOWN ? 1 : -3);
        }
        else
        {
            player.Walk(side);
            player.Origin = (side == Direction.LEFT ? 160 : 112, 104);
            player.Origin += (side == Direction.LEFT ? 144 - player.CollisionBox.Left : 127 - player.CollisionBox.Right, 0);
            player.Velocity = (side == Direction.LEFT ? -1 : 1, 0);
        }
        return player;
    }
}
