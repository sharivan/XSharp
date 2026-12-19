using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ChopRegisterReviewTests
{
    // Stage 05, event 47. The native entry test uses player X, not distance.
    private static readonly Vector Placement = new(3704, 392);
    private static readonly Vector Target = new(3616, 440);

    [Fact]
    public void OpeningWaitsAtArenaEdgeThenScalesBrakesAndSettles()
    {
        var motion = new ChopRegisterMotion(Placement);
        void Tick(int n = 1)
        {
            for (int i = 0; i < n; i++)
                motion.Advance(Target, 0, () => throw new InvalidOperationException());
        }

        motion.Advance((3615, 440), 0, () => 0);
        Assert.Equal(ChopPhase.Waiting, motion.Phase);
        Assert.Equal(Placement, motion.Anchor);
        Tick();
        Assert.Equal(ChopPhase.Loading, motion.Phase);
        Tick();
        Assert.Equal(126, motion.Timer);
        Tick(125);
        Assert.Equal(1, motion.Timer);
        Tick();
        Assert.Equal(ChopPhase.Growing, motion.Phase);
        Assert.Equal(-0x600, motion.SpinSpeed);
        Assert.Equal(0, motion.Scale);
        Tick(71);
        Assert.Equal(71, motion.Scale);
        Tick();
        Assert.Equal(72, motion.Scale);
        Assert.Equal(ChopPhase.Braking, motion.Phase);
        Tick(79);
        Assert.Equal(-0x110, motion.SpinSpeed);
        Tick();
        Assert.Equal(0, motion.SpinSpeed);
        Assert.Equal(ChopPhase.Aligning, motion.Phase);
        Tick(122);
        Assert.Equal(ChopPhase.Settling, motion.Phase);
        Assert.Equal(63, motion.Timer);
        Assert.Equal(0x40, motion.Angle);
        Tick(62);
        Assert.Equal(1, motion.Timer);
        Tick();
        Assert.Equal(ChopPhase.Resting, motion.Phase);
        Assert.Equal(Placement, motion.Anchor);
        Assert.Equal(Vector.NULL_VECTOR, motion.Velocity);
        Assert.Equal(0, motion.Frame);
        Assert.Equal(new Vector(0, -54), motion.Tip);
        Assert.Equal(ChopZone.Blade, motion.Zone(new Box(3702, 336, 4, 4)));
        Assert.Equal(ChopZone.Hub, motion.Zone(new Box(3702, 390, 4, 4)));
        Assert.False(motion.TouchesBlade(new Box(3702, 390, 4, 4)));
        Assert.True(motion.TouchesBlade(new Box(3702, 336, 4, 56)));
        Assert.Equal(ChopZone.Hub, motion.Zone(new Box(3702, 336, 4, 56)));
        Assert.Equal(ChopZone.None, motion.Zone(new Box(3712, 390, 4, 4)));
    }

    [Fact]
    public void ThirdChoiceForcesSlashWithoutAnExtraRandomDraw()
    {
        var motion = new ChopRegisterMotion(Placement);
        int draws = 0;
        ushort Roll() => (ushort) (draws++ == 0 ? 0 : 5);
        void Reach(ChopPhase expected)
        {
            for (int i = 0; i < 1200 && motion.Phase != expected; i++)
                motion.Advance(Target, i, Roll);
            Assert.Equal(expected, motion.Phase);
        }

        Reach(ChopPhase.Choosing);
        Assert.Equal(32, motion.Timer);
        Reach(ChopPhase.Windup);
        Assert.Equal(1, draws);
        motion.Advance(Target, 0, Roll);
        Assert.Equal(189, motion.Timer);
        Reach(ChopPhase.Vertical);
        Assert.Equal(Placement, motion.Anchor);
        motion.Advance(Target, 0, Roll);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(640)), motion.Velocity);
        Reach(ChopPhase.Horizontal);
        motion.Advance(Target, 0, Roll);
        Assert.Equal(new Vector(-4, 0), motion.Velocity);
        Reach(ChopPhase.Spinning);
        Assert.Equal(2, draws);
        Reach(ChopPhase.Approaching);
        motion.Advance(Target, 1, Roll);
        Assert.Equal(0x20, motion.Speed);
        Reach(ChopPhase.Dashing);
        Reach(ChopPhase.Spinning);
        Reach(ChopPhase.SlashReady);
        Assert.Equal(2, draws);
        Assert.Equal(15, motion.Timer);
        Reach(ChopPhase.Slashing);
        Assert.Equal(23, motion.TurnTicks);
        Reach(ChopPhase.Resting);
        Assert.Equal(0, motion.TurnTicks);
        Assert.Equal(2, draws);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(3, 2)]
    [InlineData(4, 16)]
    [InlineData(7, 128)]
    [InlineData(37, 127)]
    public void HubUsesWeaponResponseRowSix(byte weapon, int expected)
    {
        Assert.Equal(expected, (int) ChopRegister.HubResponse(weapon));
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void ChopRegisterControlsOwnPoseDamageAndDelayedRemoval()
    {
        Prepare(typeof(ChopRegister));
        PrepareEnemyExplosion();
        var player = Target();
        player.Origin = (3616, 440);
        var body = (ChopRegister) Spawn(typeof(ChopRegister));
        body.KillOnOffscreen = false;
        void Tick()
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }

        Assert.False(body.UsesGenericController);
        Assert.Equal(7, body.HitboxPartCount);
        Assert.True(body.IgnoreShots);
        Assert.Equal(32, body.Health.Floor());
        Assert.Equal(2, body.ContactDamage.Floor());
        Tick();
        Assert.True(body.AcceptShots);
        Assert.False(body.Visible);
        for (int i = 0; i < 127; i++)
            Tick();
        Assert.False(body.Visible);
        Tick();
        Assert.True(body.Visible);
        Assert.Equal("Original", body.CurrentAnimationName);
        Assert.Equal(body.Motion.Frame, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        body.Break();
        Assert.False(body.MarkedToRemove);
        Assert.True(body.IgnoreShots);
        Assert.Equal(0, body.ContactDamage.Floor());
        for (int i = 0; i < 254; i++)
            Tick();
        Assert.False(body.MarkedToRemove);
        Tick();
        Assert.True(body.MarkedToRemove);
        Assert.Equal(32, engine.Entities.OfType<ExplosionEffect>().Count());
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }
}
