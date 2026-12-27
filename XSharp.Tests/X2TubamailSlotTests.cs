using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (X2ActorDispatcher Dispatcher, TubamailS Generator) PrepareX2Tubamail(byte[] memory, bool recycleFirst = false)
    {
        PrepareX2CameraPool(true);
        PrepareTubamailChild();
        Target().Origin = (150, 275);
        engine.Camera.SetOrigin((128, 300), false);
        var dispatcher = StartX2SlotImporter();
        dispatcher.ImportInitialEnemyPool(memory);
        var holder = new Scriver { Index = 74 };
        if (recycleFirst)
            Assert.True(dispatcher.AllocateLinkedEnemy(holder, out _));
        var body = engine.Entities.Create<TubamailS>().Target;
        body.Origin = (100, 304);
        Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, body));
        body.Spawn();
        CompleteImportedEnemy(body);
        if (recycleFirst)
            dispatcher.ReleaseEnemySlot(holder);
        return (dispatcher, body);
    }

    [Fact]
    public void X2TubamailGeneratorUsesASetupVisitAndReservesTheChildUntilDeferredRelease()
    {
        var memory = new byte[8192];
        X2RecycledBytes(memory, 0xD18, 64, 192);
        X2RecycledBytes(memory, 0xD58, 128, 64);
        var (dispatcher, generator) = PrepareX2Tubamail(memory);
        Assert.Equal(new Vector(100.25, 304.75), generator.Origin);
        TickTubamail(generator);
        Assert.False(generator.Visible);
        TickTubamail(generator, 54);
        Assert.Empty(engine.Entities.OfType<Tubamail>());
        TickTubamail(generator);
        var child = Assert.Single(engine.Entities.OfType<Tubamail>());
        Assert.True(child.InitializeInCurrentUpdate);
        Assert.Equal(101, dispatcher.LinkedEnemyPriority(child));
        Assert.Equal(new Vector(100.5, 300.25), child.Origin);
        CompleteImportedEnemy(child);
        Assert.False(child.Visible);
        Assert.Equal(101, child.ControllerPriority);

        // $08:F937 loads the speed on the next visit. Fourteen movement
        // updates bring the integer Y to the target, then the hold starts.
        TickTubamail(child);
        Assert.Equal(new Vector(100.5, 300.25), child.Origin);
        Assert.Equal(new Vector(0, -1.75), child.Velocity);
        TickTubamail(child, 14);
        Assert.Equal(new Vector(100.5, 275.75), child.Origin);
        TickTubamail(child, 17);
        Assert.Equal(new Vector(100.5, 275.75), child.Origin);
        TickTubamail(child);
        Assert.Equal(new Vector(102.5, 275.75), child.Origin);

        // $08:F8E6 checks the old position before motion. Routine four
        // retains the slot until the following enemy pass.
        engine.Camera.SetOrigin((300, 300), false);
        TickTubamail(child);
        Assert.False(child.Visible);
        Assert.False(child.MarkedToRemove);
        Assert.Equal(new Vector(102.5, 275.75), child.Origin);
        Assert.Equal(101, dispatcher.LinkedEnemyPriority(child));
        TickTubamail(child);
        Assert.True(child.KilledOnOffscreen);
        Assert.Equal(0, dispatcher.LinkedEnemyPriority(child));
        Assert.Equal(0, dispatcher.TubamailCount);
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 74 }, out var recycled));
        Assert.Equal(0xD58, recycled.Address);
        Assert.Equal(new Vector(32.5, 64.75), recycled.ApplyFractions((32, 64)));
    }

    [Fact]
    public void X2TubamailReusingAnEarlierEnemySlotRunsSetupOnTheFollowingPass()
    {
        var (dispatcher, generator) = PrepareX2Tubamail(new byte[8192], recycleFirst: true);
        Assert.Equal(101, generator.ControllerPriority);
        TickTubamail(generator, 56);
        var child = Assert.Single(engine.Entities.OfType<Tubamail>());
        Assert.Equal(100, dispatcher.LinkedEnemyPriority(child));
        Assert.False(child.InitializeInCurrentUpdate);
        CompleteImportedEnemy(child);
        TickTubamail(child);
        Assert.Equal(Vector.NULL_VECTOR, child.Velocity);
        TickTubamail(child);
        Assert.Equal(new Vector(0, -1.75), child.Velocity);
    }

    [Fact]
    public void X2TubamailFailedReleaseRetainsTheNativeIncrement()
    {
        var memory = new byte[8192];
        for (int i = 1; i < 15; i++)
            memory[0xD18 + 64 * i] = 1;
        memory[0x1F61] = 2;
        var (dispatcher, generator) = PrepareX2Tubamail(memory);
        TickTubamail(generator, 56);
        Assert.Empty(engine.Entities.OfType<Tubamail>());
        Assert.Equal(3, dispatcher.TubamailCount);
        TickTubamail(generator, 100);
        Assert.Equal(3, dispatcher.TubamailCount);
    }
}
