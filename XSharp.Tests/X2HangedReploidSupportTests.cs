using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (HangedReploid Body, HangedReploidMotion Motion, ContentObjectSlotPool Pool) PrepareHangingSupport()
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(HangedReploid));
        Target().Origin = (220, 100);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var body = engine.Entities.Create<HangedReploid>(new { Origin = new Vector(100.25, 100.5) }).Target;
        body.Spawn();
        engine.CompleteGameplaySpawns();
        TickPlatformSprite(body); // $01:BDED initializes the owner without requesting the small slot.
        Assert.Equal(40, pool.FreeCount);
        return (body, Assert.Single(engine.Entities.OfType<HangedReploidControl>()).Motion, pool);
    }

    [Fact]
    public void X2HangedReploidSupportUsesIndependentFractionsAndReleasesOnTheNextBodyVisit()
    {
        var (body, motion, pool) = PrepareHangingSupport();
        var ram = new byte[8192];
        ram[0x1838 + 4] = 128;
        ram[0x1838 + 7] = 204;
        pool.RestoreVacantRecords(ram);
        Assert.True(pool.TryAllocate(5000, out _));

        TickPlatformSprite(body);
        Assert.Equal(2, motion.State);
        Assert.Equal(38, pool.FreeCount);
        var child = Assert.Single(engine.Entities.OfType<Sprite>().Where(s => pool.TryGetOwnedSlot(s.Index, out _)));
        Assert.True(pool.TryGetOwnedSlot(child.Index, out var reserved));
        Assert.Equal(0x1838, reserved.Address);
        Assert.True(child.Spawning && child.UpdateAfterCamera && child.InitializeInCurrentUpdate);
        engine.AdvanceAfterCameraControllers(false);
        Assert.False(child.Visible);
        var initial = new Vector(100.5, FixedSingle.FromPixelsAndSubPixels(80, 204));
        Assert.Equal(initial, child.Origin);
        Assert.Equal(24, child.CurrentAnimation.CurrentFrame);
        for (int visit = 1; visit <= 16; visit++)
        {
            TickPlatformSprite(body);
            var expectedX = (visit - 1) % 8 < 4 ? body.Origin.X.Floor() : 100;
            engine.AdvanceAfterCameraControllers(false);
            Assert.True(child.Visible);
            Assert.Equal(new Vector(expectedX + 0.5, initial.Y - 4 * (visit % 8)), child.Origin);
            Assert.Equal(24 + visit % 8 / 2, child.CurrentAnimation.CurrentFrame);
        }

        engine.Player.Origin = body.Origin;
        TickPlatformSprite(body);
        Assert.True(body.Released);
        Assert.Equal(0, motion.Step);
        Assert.True(pool.TryGetOwnedSlot(child.Index, out _));
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(initial.Y - 4, child.Origin.Y);
        TickPlatformSprite(body);
        Assert.Equal(2, motion.Step);
        Assert.True(child.MarkedToRemove);
        Assert.True(pool.TryAllocate(5001, out var reused));
        Assert.Equal(reserved, reused);
    }

    [Theory]
    [InlineData(true, 4)]
    [InlineData(false, 1)]
    public void X2HangedReploidSupportReleaseKeepsTheBodyAndDefeatRetainsItsFallSpeed(bool hit, int fallVisits)
    {
        var (body, motion, pool) = PrepareHangingSupport();
        TickPlatformSprite(body);
        engine.AdvanceAfterCameraControllers(false);
        var child = Assert.Single(engine.Entities.OfType<HangedReploidSupport>());

        if (hit)
            motion.QueueHit(HangedReploidHitZone.Support);
        else
            engine.Player.Origin = body.Origin;
        TickPlatformSprite(body);
        Assert.Equal((4, 0), ((int)motion.State, (int)motion.Step));
        Assert.Equal(hit ? 0 : 1, motion.Health);
        Assert.Equal(hit ? 0 : 1, body.Health.Floor());
        Assert.True(body.Released && body.Alive && motion.HoldsSupport);
        Assert.False(body.Broke || body.MarkedToRemove || body.HeadOnly || motion.CleanupPending);
        Assert.True(pool.TryGetOwnedSlot(child.Index, out _));
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());

        engine.AdvanceAfterCameraControllers(false);
        TickPlatformSprite(body);
        Assert.Equal(2, motion.Step);
        Assert.Equal(8, motion.Health);
        Assert.Equal(8, body.Health.Floor());
        Assert.True(child.MarkedToRemove);
        Assert.False(pool.TryGetOwnedSlot(child.Index, out _));
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);

        for (int i = 0; i < fallVisits; i++) TickPlatformSprite(body);
        var impact = body.Origin;
        var speed = new Vector(0, FixedSingle.FromSubpixels(64 * fallVisits));
        Assert.Equal(speed, body.Velocity);
        // Use the same no-item draw as the intact defeat regression.
        engine.RNG.UpdateSeed(0x466D);
        body.Health = 0;
        Assert.False(body.MarkedToRemove);
        Assert.Equal(speed, body.Velocity);
        Assert.Equal(impact, body.Origin);
        engine.RNG.NextValue();
        TickPlatformSprite(body);
        Assert.False(body.Visible || body.MarkedToRemove);
        Assert.Equal(speed, body.Velocity);
        Assert.Equal(impact, body.Origin);
        Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        TickPlatformSprite(body);
        Assert.True(body.MarkedToRemove);
    }

    [Theory]
    [InlineData(true, 0x1818)]
    [InlineData(false, 0x1838)]
    public void X2HangedReploidSupportUnlinksAtTheCorrectSideOfTheExplosion(bool headless, int explosionSlot)
    {
        var (body, motion, pool) = PrepareHangingSupport();
        TickPlatformSprite(body);
        engine.AdvanceAfterCameraControllers(false);
        motion.QueueHit(headless ? HangedReploidHitZone.Head : HangedReploidHitZone.Body);
        TickPlatformSprite(body);
        Assert.Equal(headless ? 6 : 8, motion.State);
        Assert.Equal(0, motion.Step);
        Assert.False(pool.IsVacant(0));
        engine.AdvanceAfterCameraControllers(false);
        if (!headless)
            motion.QueueHit(HangedReploidHitZone.Support);
        TickPlatformSprite(body);
        Assert.Equal(headless ? 2 : 10, motion.Step);
        Assert.Equal(explosionSlot, Assert.Single(engine.Entities.OfType<X2EnemyExplosion>()).NativeSlotAddress);
        Assert.Equal(!headless, pool.IsVacant(0));
    }

    [Fact]
    public void X2HangedReploidSupportRetriesAFullPoolAndRestartsTheOwnerPoseOnSuccess()
    {
        var (body, motion, pool) = PrepareHangingSupport();
        for (int i = 0; i < 40; i++)
            Assert.True(pool.TryAllocate(5000 + i, out _));
        engine.Player.Origin = body.Origin;
        for (int i = 0; i < 5; i++)
        {
            TickPlatformSprite(body);
            Assert.Equal(0, motion.State);
            Assert.False(body.Released);
            Assert.Equal(15 - i, motion.Animation.Remaining);
        }
        pool.Release(5003, new Vector(10.125, 20.25));
        TickPlatformSprite(body);
        Assert.Equal(2, motion.State);
        Assert.Equal(15, motion.Animation.Remaining);
        Assert.False(pool.HasFree);
        body.Kill();
        Assert.True(pool.TryAllocate(5100, out var reused));
        Assert.Equal(new SnesObjectSlot(0x1878, 32, 64), reused);
    }
}
