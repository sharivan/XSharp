using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1SlideCannonReviewTests
{
    [Theory]
    [InlineData(false, -1)]
    [InlineData(true, 1)]
    public void WaitingAndFlashTransitionsDoNotMoveAndOnlyTheOuterStopFires(bool right, int sign)
    {
        var gun = new X1SlideCannonControl();
        Vector start = (100.5, 100.75);
        gun.Initialize(start, right, platform: false);
        Assert.Equal(X1SlideCannonPhase.Waiting, gun.Phase);
        Assert.Equal(90, gun.Timer);
        Assert.Equal(new Vector(sign, 0), gun.Velocity);
        for (int tick = 1; tick < 90; tick++)
            Assert.False(gun.Advance());
        Assert.Equal(1, gun.Timer);
        Assert.False(gun.Advance());
        Assert.Equal(X1SlideCannonPhase.Sliding, gun.Phase);
        Assert.Equal(69, gun.Timer);
        Assert.Equal(start, gun.Origin);
        for (int distance = 1; distance <= 68; distance++)
        {
            Assert.False(gun.Advance());
            Assert.Equal(start + (sign * distance, 0), gun.Origin);
            Assert.Equal(1, gun.Frame);
        }

        Vector end = start + (sign * 68, 0);
        foreach (int frame in new[] { 8, 1, 8 })
        {
            Assert.False(gun.Advance());
            Assert.Equal(X1SlideCannonPhase.Flashing, gun.Phase);
            Assert.Equal(frame, gun.Frame);
            Assert.Equal(end, gun.Origin);
        }
        Assert.True(gun.Advance());
        Assert.Equal(X1SlideCannonPhase.Firing, gun.Phase);
        Assert.Equal(2, gun.Frame);
        // Selector 2 terminates on the first update that sees the final marker.
        foreach (int frame in new[] { 2, 3, 3, 3, 3, 4, 4, 4, 4, 5, 5, 5, 5, 4, 4, 4, 4, 3 })
        {
            Assert.False(gun.Advance());
            Assert.Equal(frame, gun.Frame);
            Assert.Equal(end, gun.Origin);
        }
        Assert.False(gun.Advance());
        Assert.Equal(X1SlideCannonPhase.Waiting, gun.Phase);
        Assert.Equal(63, gun.Timer);
        Assert.Equal(1, gun.Frame);
        for (int tick = 0; tick < 62; tick++)
            Assert.False(gun.Advance());
        Assert.Equal(new Vector(sign, 0), gun.Velocity);
        Assert.False(gun.Advance());
        Assert.Equal(new Vector(-sign, 0), gun.Velocity);
        Assert.Equal(right, gun.FacesRight);
        Assert.Equal(end, gun.Origin);
        for (int tick = 0; tick < 72; tick++)
            Assert.False(gun.Advance());
        Assert.Equal(start, gun.Origin);
        Assert.Equal(X1SlideCannonPhase.Waiting, gun.Phase);
        Assert.Equal(30, gun.Timer);
        for (int tick = 0; tick < 30; tick++)
            Assert.False(gun.Advance());
        Assert.Equal(new Vector(sign, 0), gun.Velocity);
        Assert.Equal(start, gun.Origin);
        for (int tick = 0; tick < 71; tick++)
            Assert.False(gun.Advance());
        Assert.True(gun.Advance());
        Assert.Equal(end, gun.Origin);

        gun.Initialize(start, !right, platform: false);
        Assert.Equal(90, gun.Timer);
        Assert.Equal(1, gun.Frame);
        Assert.Equal(new Vector(-sign, 0), gun.Velocity);
        for (int tick = 0; tick < 161; tick++)
            Assert.False(gun.Advance());
        Assert.True(gun.Advance());
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(7)]
    [InlineData(8)]
    public void X1SlideCannonReviewQueuesTheLaserCueOnlyIfTheHostilePoolAdmitsTheShot(int occupied)
    {
        Prepare(typeof(SlideCannonBase));
        Prepare(typeof(SlideCannon));
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        for (int i = 0; i < occupied; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        var gun = (SlideCannon) Spawn(typeof(SlideCannon));
        gun.KillOnOffscreen = false;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        for (int tick = 0; tick < 162; tick++)
            StepSlideCannonReview(gun);
        Assert.Equal(X1SlideCannonPhase.Firing, gun.OriginalControl.Phase);
        Assert.False(pool.HasFree);
        if (occupied == 7)
        {
            Assert.Equal(0x33, Assert.Single(requests).Command);
            var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
            shot.Kill();
            Assert.True(pool.HasFree);
        }
        else
        {
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
            Assert.Empty(requests);
        }
    }

    [Fact]
    public void X1SlideCannonReviewRejectsHitsInsideTerrainThenUsesTheCommonReceiverRow()
    {
        Prepare(typeof(SlideCannonBase));
        Prepare(typeof(SlideCannon));
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 96), CollisionData.SOLID);
        var gun = (SlideCannon) Spawn(typeof(SlideCannon));
        Assert.Equal(CollisionData.NONE, gun.CollisionData);
        Assert.Equal(26, gun.Hitbox.Width.Floor());
        Assert.Equal(18, gun.Hitbox.Height.Floor());
        var probe = new SlideCannonReviewProbe();
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        for (int tick = 0; tick < 94; tick++)
            StepSlideCannonReview(gun);
        Assert.Equal(new Vector(96, 100), gun.Origin);
        Assert.True(gun.IgnoreShots);
        probe.Hurt(gun, 1);
        Assert.Equal(6, gun.Health.Floor());
        StepSlideCannonReview(gun);
        Assert.Equal(new Vector(95, 100), gun.Origin);
        Assert.True(gun.AcceptShots);
        probe.Hurt(gun, 1);
        Assert.Equal(4, gun.Health.Floor());
    }

    private sealed class SlideCannonReviewProbe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex => 0;
    }

    [Theory]
    [InlineData(0, -1)]
    [InlineData(1, 1)]
    [InlineData(128, 1)]
    [InlineData(256, -1)]
    public void X1SlideCannonReviewPlacesTheBaseBeforeTheFirstShotAndKeepsItAfterBreak(int placement, int sign)
    {
        Prepare(typeof(SlideCannonBase));
        Prepare(typeof(SlideCannon));
        PrepareEnemyExplosion();
        var gun = (SlideCannon) ContentEnemyRegistration.Create(engine, SlideCannon.Data, (ushort) placement, (200, 100));
        gun.Spawn();
        gun.CreateResources();
        gun.NotifySpawn();
        gun.PostSpawn();
        gun.KillOnOffscreen = false;
        Assert.False(gun.UsesGenericController);
        Assert.Equal((ushort) 0, gun.Subtype);
        Assert.Equal(sign > 0, gun.FacesRight);
        var platform = Assert.Single(engine.Entities.OfType<SlideCannonBase>());
        platform.CreateResources();
        platform.NotifySpawn();
        platform.PostSpawn();
        platform.KillOnOffscreen = false;
        Assert.Equal(new Vector(200 + 16 * sign, 116), platform.Origin);
        Assert.Equal(gun.FacesRight, platform.FacesRight);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        for (int tick = 0; tick < 161; tick++)
            StepSlideCannonReview(gun, platform);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        Assert.Empty(requests);
        Assert.Equal(8, gun.CurrentAnimation.CurrentFrame);
        StepSlideCannonReview(gun, platform);
        Assert.Equal(new Vector(200 + 68 * sign, 100), gun.Origin);
        Assert.Equal(gun.Origin + (16 * sign, 16), platform.Origin);
        Assert.Equal(2, gun.CurrentAnimation.CurrentFrame);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(0x33, Assert.Single(requests).Command);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.KillOnOffscreen = false;
        Vector muzzle = gun.Origin + (23 * sign, 0);
        Assert.Equal(muzzle, shot.Origin);
        Assert.Equal(new Vector(2 * sign, 0), shot.Velocity);
        // X1 $86:D1C6 = 00 00 05 05 00. The wider frame includes transparent space.
        Assert.Equal(muzzle - (5, 5), shot.Hitbox.LeftTop);
        Assert.Equal(muzzle + (5, 5), shot.Hitbox.RightBottom);
        gun.SmallHealthDropOdd = gun.SmallAmmoDropOdd = gun.BigHealthDropOdd = gun.BigAmmoDropOdd = gun.LifeUpDropOdd = 0;
        gun.NothingDropOdd = 100;
        gun.Break();
        Assert.True(gun.MarkedToRemove);
        Assert.Same(platform, Assert.Single(engine.Entities.OfType<SlideCannonBase>()));
        for (int tick = 0; tick < 95; tick++)
            StepSlideCannonReview(platform, shot);
        Assert.False(platform.MarkedToRemove);
        Assert.Equal(new Vector(200 + 71 * sign, 116), platform.Origin);
        Assert.Equal(muzzle + (190 * sign, 0), shot.Origin);
        Assert.False(shot.MarkedToRemove);
        StepSlideCannonReview(platform, shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(muzzle + (190 * sign, 0), shot.Origin);
    }

    private void StepSlideCannonReview(params Entity[] actors)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        foreach (var actor in actors)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }
}
