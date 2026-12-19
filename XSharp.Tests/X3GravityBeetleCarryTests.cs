using Moq;
using Moq.Protected;
using XSharp.Bosses.X3;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3GravityBeetleCarryTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GravityAppliesBeforeMotionAndOnlyTheCarrierSnapsToTheCeiling(bool named)
    {
        static CollisionData Arena(int x, int y) => y < 288 ? CollisionData.SOLID : CollisionData.NONE;
        var motion = new GravityBeetleCarryControl((6800, 423));
        Assert.Equal(new Vector(0, -6), motion.Velocity);
        Assert.Equal(new Vector(6800, 423), motion.Origin);
        motion.Advance(Arena);
        Assert.Equal(new Vector(0, -5.9375), motion.Velocity);
        Assert.Equal(new Vector(6800, 417.0625), motion.Origin);
        Assert.Equal(new Vector(6800, 417), motion.PlayerAnchor);

        for (int tick = 2; tick <= 22; tick++)
        {
            motion.Advance(Arena);
            Assert.False(motion.HitCeiling);
        }

        var copy = BossSnapshot.Restore(motion, named);
        foreach (var path in new[] { motion, copy })
        {
            path.Advance(Arena);
            Assert.True(path.HitCeiling);
            Assert.Equal(new Vector(0, -4.5625), path.Velocity);
            Assert.Equal(new Vector(6800, 302), path.PlayerAnchor);
            Assert.Equal(new Vector(6800, 306.25), path.Origin);
            path.Advance((_, _) => throw new InvalidOperationException("Repeated ceiling impact."));
            Assert.Equal(new Vector(6800, 306.25), path.Origin);
        }
    }
}

public sealed partial class LadderGapPhysicsTests
{
    public sealed class BeetleCarrierProbe : Sprite { }

    private BeetleCarrierProbe BeetleCarrier()
    {
        var carrier = engine.Entities.Create<BeetleCarrierProbe>().Target;
        carrier.Alive = true;
        carrier.Origin = (128, 68);
        return carrier;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GravityBeetleCarryReleasesAtTheProposedPixelAndChargesSixHpOnce(bool invincible)
    {
        var stream = new Mock<ISoundStream>();
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(stream.Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { { "X Hurt", 0 } });

        var player = CapturePlayer();
        var owner = BeetleCarrier();
        player.Origin = new Vector(128.25, 68.75);
        player.Invincible = invincible;
        Assert.True(player.TryCapture(owner));
        var motion = new GravityBeetleCarryControl(owner.Origin);
        static CollisionData Map(int x, int y) => y < 48 ? CollisionData.SOLID : CollisionData.NONE;
        Assert.False(GravityBeetleProjectile.AdvanceCapturedPlayer(owner, player, motion, Map));
        Assert.False(player.IsCaptured);
        Assert.True(player.TakingDamage);
        Assert.Equal(new Vector(128.25, 62.75), player.Origin);
        Assert.Equal(new Vector(128, 66.0625), motion.Origin);
        Assert.Equal((FixedSingle)10, player.Health);
        Assert.False(GravityBeetleProjectile.AdvanceCapturedPlayer(owner, player, motion, Map));
        Assert.Equal((FixedSingle)10, player.Health);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GravityBeetleCarryAbortsBeforeAdvancingWhenProtectionIsEnabled(bool god)
    {
        var owner = BeetleCarrier();
        var player = CapturePlayer();
        var motion = new GravityBeetleCarryControl(owner.Origin);
        Assert.True(player.TryCapture(owner));
        Assert.True(GravityBeetleProjectile.AdvanceCapturedPlayer(owner, player, motion, (_, _) => CollisionData.NONE));
        Assert.Same(owner, player.CaptureOwner);
        Assert.True(player.Visible);
        var position = player.Origin;

        if (god) player.GodMode = true;
        else player.NoClip = true;
        Assert.False(GravityBeetleProjectile.AdvanceCapturedPlayer(owner, player, motion,
            (_, _) => throw new InvalidOperationException("Protected player reached a probe.")));
        Assert.False(player.IsCaptured);
        Assert.False(player.TryCapture(owner));
        Assert.Equal(position, player.Origin);
        Assert.Equal((FixedSingle)16, player.Health);
    }

    [Fact]
    public void GravityBeetleCarryCannotStealOrReleaseAnotherCapture()
    {
        var owner = BeetleCarrier();
        var other = Captor();
        var player = CapturePlayer();
        Assert.True(player.TryCapture(other));
        var position = player.Origin;
        Assert.False(GravityBeetleProjectile.AdvanceCapturedPlayer(owner, player, new(owner.Origin),
            (_, _) => throw new InvalidOperationException("Foreign capture reached a probe.")));
        Assert.Same(other, player.CaptureOwner);
        Assert.Equal(position, player.Origin);
        Assert.Equal((FixedSingle)16, player.Health);
    }
}
