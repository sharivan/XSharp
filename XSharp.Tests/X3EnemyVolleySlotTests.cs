using XSharp.Enemies.X3;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private ContentObjectSlotPool EnableX3ProjectileSlots(int available = 8)
    {
        var type = typeof(SnesObjectPoolController);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        if (available < 8)
        {
            for (int i = 0; i < 8; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
            for (int i = 8 - available; i < 8; i++) pool.Release(2000 + i, (0.25, 0.75));
        }
        return pool;
    }

    [Theory]
    [InlineData(0, 50, 1)]
    [InlineData(1, 150, -1)]
    [InlineData(2, 50, 1)]
    [InlineData(3, 150, -1)]
    public void TombortFillsTheRemainingRecordsInAngleOrder(int free, int playerX, int sign)
    {
        Floor();
        Prepare(typeof(Tombort));
        var type = typeof(TombortShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = Target();
        player.Origin = (playerX, 100);
        var body = (Tombort)Spawn(typeof(Tombort));
        engine.RNG.UpdateSeed(1);
        TombortPlayerShot(player);
        var pool = EnableX3ProjectileSlots(free);
        TickTombort(body, 115);
        var volley = engine.Entities.OfType<TombortShot>().OrderBy(s => s.CameraEventSlotAddress).ToArray();
        Assert.Equal(free, volley.Length);
        Assert.False(pool.HasFree);
        CompleteSpawns();
        int[] dx = [818, 614, 248], dy = [614, 818, 992];
        for (int i = 0; i < free; i++)
        {
            var shot = volley[i];
            Assert.Equal(-92 - free + i, shot.ControllerPriority);
            var muzzle = new Vector(100.25 - sign * 12, 112.75);
            var velocity = new Vector(FixedSingle.FromSubpixels(sign * dx[i]), FixedSingle.FromSubpixels(dy[i]));
            TickTombort(shot);
            Assert.Equal(muzzle, shot.Origin);
            Assert.Equal(velocity, shot.Velocity);
            Assert.False(shot.Visible);
            TickTombort(shot);
            Assert.True(shot.Visible);
            Assert.Equal(15, shot.CurrentAnimation.CurrentFrame);
            Assert.Equal(muzzle + velocity, shot.Origin);
            shot.Origin = (engine.Camera.Left - 33, 100);
            TickTombort(shot);
            Assert.False(shot.Visible);
            Assert.False(shot.MarkedToRemove);
            TickTombort(shot);
            Assert.True(shot.MarkedToRemove);
        }
        Assert.Equal(free, pool.FreeCount);
        pool.Release(2000, (0, 0));
        TickTombort(body, 24);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(free + 1, pool.FreeCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void WallCancerKeepsTheVerticalCueEvenWhenThePoolIsFull(int free)
    {
        var body = PrepareWallCancer();
        var pool = EnableX3ProjectileSlots(free);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        StepWallCancer(body, 141);
        Assert.Equal(0x47, Assert.Single(cues).Command);
        var pair = engine.Entities.OfType<WallCancerShot>().OrderBy(s => s.ControllerPriority).ToArray();
        Assert.Equal(free, pair.Length);
        Assert.False(pool.HasFree);
        CompleteSpawns();
        for (int i = 0; i < free; i++)
        {
            var shot = pair[i];
            Assert.Equal(i == 1, shot.Second);
            Assert.Equal(-92 - free + i, shot.ControllerPriority);
            StepWallCancer(shot);
            Assert.False(shot.Visible);
            Assert.Equal(0, shot.ControllerAge);
            Assert.Equal(new Vector(100.25, 100.75), shot.Origin);
            StepWallCancer(shot);
            Assert.True(shot.Visible);
            Assert.Equal(1, shot.ControllerAge);
            Assert.Equal(5, shot.AnimationSelector);
            Assert.False(shot.Released);
        }
        body.Kill();
        foreach (var shot in pair) StepWallCancer(shot);
        Assert.False(pool.HasFree);
        foreach (var shot in pair) StepWallCancer(shot);
        Assert.Equal(free, pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CaterkillerOnlyAdmitsTheLowerChargeAndPreservesItsFractions(bool leftWall)
    {
        var body = PrepareCaterkiller(50, 0, leftWall);
        var pool = EnableX3ProjectileSlots(1);
        StepCaterkiller(body, 33);
        var shot = Assert.Single(engine.Entities.OfType<CaterkillerShot>());
        Assert.True(shot.Lower);
        Assert.False(pool.HasFree);
        CompleteSpawns();
        StepCaterkiller(shot);
        Assert.False(shot.Visible);
        Assert.Equal(9, shot.CurrentAnimation.CurrentFrame);
        body.Origin = (105.75, 107.25);
        StepCaterkiller(shot, 68);
        Assert.True(shot.Visible);
        Assert.Equal(new Vector(105.25, 107.75), shot.Origin);
        Assert.Equal(Vector.NULL_VECTOR, shot.Velocity);
        StepCaterkiller(shot);
        Assert.Equal(new Vector(leftWall ? 121.25 : 89.25, leftWall ? 123.75 : 124.75), shot.Origin);
        Assert.Equal(17, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal(67, shot.RemainingTicks);
        body.Kill();
        StepCaterkiller(shot);
        Assert.False(pool.HasFree);
        StepCaterkiller(shot);
        Assert.Equal(1, pool.FreeCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void WildTankConsumesTheLaunchMarkerEvenIfThePoolIsFull(int free)
    {
        var body = SpawnReviewWildTank(150);
        var pool = EnableX3ProjectileSlots(free);
        StepReviewWildTank(body, 95);
        Assert.Equal(free, engine.Entities.OfType<WildTankShell>().Count());
        Assert.False(pool.HasFree);
        if (free == 0)
        {
            pool.Release(2000, (0, 0));
            StepReviewWildTank(body, 38);
            Assert.Equal(2, body.RoundsRemaining);
            Assert.Empty(engine.Entities.OfType<WildTankShell>());
            return;
        }
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<WildTankShell>());
        StepReviewWildTank(shot, 1);
        Assert.Equal(-93, shot.ControllerPriority);
        Assert.False(shot.Visible);
        Assert.Equal(new Vector(96.25, 141.75), shot.Origin);
        Assert.Equal(12, shot.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(shot, 1);
        Assert.True(shot.Visible);
        Assert.Equal(new Vector(98.875, 137), shot.Origin);
        Assert.Equal(new Vector(2.625, -4.75), shot.Velocity);
        body.Kill();
        StepReviewWildTank(shot, 1);
        Assert.False(pool.HasFree);
        StepReviewWildTank(shot, 1);
        Assert.Equal(1, pool.FreeCount);
    }
}
