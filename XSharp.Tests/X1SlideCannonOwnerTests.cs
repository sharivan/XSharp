using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SlideCannonSpawner PlaceSlideCannonOwner(bool bounded = true, bool facesRight = true)
    {
        PrepareEventSpawning();
        Prepare(typeof(SlideCannon));
        foreach (var type in new[] { typeof(SlideCannonSpawner), typeof(SlideCannonAnchor) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.Content.RegisterModule(new X1EnemiesModule());
        engine.UseOriginalObjectSlots = bounded;
        Assert.True(engine.Content.TryCreateEntity("logic_slide_cannon_spawner", engine, (200, 128), out var entity));
        var marker = Assert.IsType<SlideCannonSpawner>(entity);
        marker.FacesRight = facesRight;
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(marker.Alive);
        Assert.Equal(bounded ? 0x1D08 : 0, marker.CameraEventSlotAddress);
        return marker;
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void SlideCannonOwnerSpawnsExactlyOnePairAndOneSmallChild(bool bounded, bool facesRight)
    {
        var marker = PlaceSlideCannonOwner(bounded, facesRight);
        int sign = facesRight ? 1 : -1;
        StepScenery(marker);
        Assert.All(engine.Entities.OfType<SlideCannonPart>(), child => Assert.False(child.InitializeInCurrentUpdate));
        engine.CompleteGameplaySpawns();
        StepScenery(marker);
        var platform = Assert.Single(engine.Entities.OfType<SlideCannonBase>());
        var gun = Assert.Single(engine.Entities.OfType<SlideCannon>());
        var anchor = Assert.Single(engine.Entities.OfType<SlideCannonAnchor>());
        Assert.Equal(new Vector(200 - sign * 32, 128), platform.Origin);
        Assert.Equal(new Vector(200 - sign * 48, 112), gun.Origin);
        Assert.Equal(new Vector(164, 120), anchor.Origin);
        Assert.Equal(facesRight, gun.FacesRight);
        Assert.Equal(facesRight, platform.FacesRight);
        Assert.True(platform.Alive && gun.Alive && anchor.Alive);
        Assert.Same(marker, platform.Emitter.Target);
        Assert.Equal(marker.CameraEventSlotAddress, gun.OwnerAddress);
        Assert.Equal(1, engine.FindFreeX1SmallEffectSlot(31));
        if (!bounded) return;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        Assert.True(pool.TryGetOwnedSlot(platform.Index, out var first));
        Assert.True(pool.TryGetOwnedSlot(gun.Index, out var second));
        Assert.Equal(0x0E68, first.Address);
        Assert.Equal(0x0EA8, second.Address);
        gun.Kill();
        StepScenery(marker);
        Assert.True(platform.Alive);
        Assert.True(gun.MarkedToRemove);
        Assert.DoesNotContain(engine.Entities.OfType<SlideCannon>(), e => !e.MarkedToRemove && (e.Alive || e.Spawning));
        Assert.Equal(14, pool.FreeCount);
    }

    [Theory]
    [InlineData(15, false, false)]
    [InlineData(15, true, true)]
    [InlineData(14, true, false)]
    public void SlideCannonOwnerConsumesEachFailedRegularAttemptOnce(int occupied, bool freeNext, bool expectGun)
    {
        var marker = PlaceSlideCannonOwner();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        for (int i = 0; i < occupied; i++)
            Assert.True(pool.TryAllocate(4000 + i, out _));
        StepScenery(marker);
        Assert.Single(engine.Entities.OfType<SlideCannonAnchor>());
        Assert.Empty(engine.Entities.OfType<SlideCannon>());
        if (freeNext) pool.Release(4000, (0.5, 0.25));
        StepScenery(marker);
        pool.Release(4001, Vector.NULL_VECTOR);
        StepScenery(marker);
        engine.CompleteGameplaySpawns();
        if (expectGun)
            Assert.Equal(new Vector(152.5, 112.25), Assert.Single(engine.Entities.OfType<SlideCannon>()).Origin);
        else
            Assert.Empty(engine.Entities.OfType<SlideCannon>());
        Assert.Equal(occupied == 14 ? 1 : 0, engine.Entities.OfType<SlideCannonBase>().Count());
    }

    [Fact]
    public void SlideCannonOwnerRetriesOnlyTheSmallRecordUntilSuccess()
    {
        var marker = PlaceSlideCannonOwner();
        var small = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < 31; i++)
            Assert.True(small.TryAllocate(4000 + i, out _));
        StepScenery(marker);
        Assert.Empty(engine.Entities.OfType<SlideCannonAnchor>());
        Assert.Equal(2, engine.Entities.OfType<SlideCannonPart>().Count());
        small.Release(4003, (0.25, 0.5));
        StepScenery(marker);
        engine.CompleteGameplaySpawns();
        var anchor = Assert.Single(engine.Entities.OfType<SlideCannonAnchor>());
        Assert.Equal(3, anchor.NativeSlot);
        Assert.Equal(new Vector(164.25, 120.5), anchor.Origin);
        anchor.Kill();
        StepScenery(marker);
        Assert.Equal(1, small.FreeCount);
        Assert.Equal(2, engine.Entities.OfType<SlideCannonPart>().Count());
    }

    [Theory]
    [InlineData(-64, -64, true)]
    [InlineData(319, 287, true)]
    [InlineData(-65, 0, false)]
    [InlineData(0, -65, false)]
    [InlineData(320, 0, false)]
    [InlineData(0, 288, false)]
    public void SlideCannonOwnerChecksBothCameraAxesBeforeCreation(int x, int y, bool inside)
    {
        var marker = PlaceSlideCannonOwner();
        marker.Origin = (engine.Camera.Left + x, engine.Camera.Top + y);
        StepScenery(marker);
        Assert.Equal(!inside, marker.MarkedToRemove);
        Assert.Equal(!inside, marker.KilledOnOffscreen);
        Assert.Equal(inside ? 2 : 0, engine.Entities.OfType<SlideCannonPart>().Count());
        Assert.Equal(inside ? 1 : 0, engine.Entities.OfType<SlideCannonAnchor>().Count());
        var events = SnesObjectPoolController.GetOrCreate(engine, 0x1D08, 16, 16, OriginalGame.X1).Pool;
        Assert.Equal(inside ? 15 : 16, events.FreeCount);
    }
}
