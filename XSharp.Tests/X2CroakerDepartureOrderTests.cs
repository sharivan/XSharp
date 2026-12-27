using XSharp.Enemies.X2;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void CroakerDeparturesConsumeDrawsInSlotOrderAfterLowerManagedIndexReturns()
    {
        PrepareEventSpawning();
        PrepareMovieInventory(OriginalGame.X2);
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(CroakerHopper));
        Target().Origin = (528, 922);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((536, 924), false);
        PrepareFacingSprite<NativeWallSlideDust>("X Effects", "WallSlideEffect", 6);
        var dispatcher = SpawnTestController<X2ActorDispatcher>();
        SpawnTestController<PlayerWeaponController>().EnableNativeDust = true;

        var ram = new byte[8192];
        ram[0xD98] = 1; // Another camera actor is between the two pairs.
        dispatcher.ImportInitialEnemyPool(ram);
        var returning = (CroakerHopper)Spawn(typeof(CroakerHopper));
        var resident = (CroakerHopper)Spawn(typeof(CroakerHopper));
        Assert.True(returning.Index < resident.Index);
        returning.Origin = (432, 948);
        resident.Origin = (656, 884);
        returning.Condition = resident.Condition = CroakerHopperCondition.Retreat;

        // The original pool visits residents by address even when the
        // engine reuses a previously inactive entity with a lower index.
        Assert.True(dispatcher.AllocateLinkedEnemy(resident, out var first));
        Assert.Equal(0xD18, first.Address);
        TickCroaker(resident, 3);
        Assert.True(dispatcher.AllocateLinkedEnemy(returning, out var last));
        Assert.Equal(0xDD8, last.Address);
        TickCroaker(returning, 3);

        // Basic Movements 1989, after the stage draw and before weather.
        engine.AlignX2LogicClock(88);
        engine.RNG.UpdateSeed(0x1A76);
        foreach (var body in new[] { returning, resident }.OrderBy(body => body.ControllerPriority))
            TickCroaker(body);

        Assert.Equal(0x6EF1, engine.RNG.Value);
        var particles = engine.Entities.OfType<NativeWallSlideDust>().OrderBy(effect => effect.NativeSlotAddress).ToArray();
        Assert.Equal(2, particles.Length);
        Assert.Equal(new Vector(653, 888), particles[0].Origin);
        Assert.Equal(new Vector(427, 949), particles[1].Origin);
        Assert.Equal(100, resident.ControllerPriority);
        Assert.Equal(103, returning.ControllerPriority);
    }
}
