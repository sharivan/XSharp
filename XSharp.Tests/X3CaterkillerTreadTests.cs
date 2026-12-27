using XSharp.Enemies.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Caterkiller.TreadRecord StartTread(Caterkiller body)
    {
        body.CameraEventSlotAddress = 0x0E18;
        StepCaterkiller(body);
        var tread = Assert.Single(engine.Entities.OfType<Caterkiller.TreadRecord>());
        engine.spawnedEntities.Remove(tread);
        FinishSpawn(tread);
        return tread;
    }

    [Fact]
    public void X3CaterkillerTreadFollowsIntegerMotionAndKeepsItsOwnFractions()
    {
        var (body, effects) = PrepareTreadPool("X3", 1, true);
        body.Origin = (96.875, 100.25);
        engine.World.ForegroundLayout.AddMap((112, 128), CollisionData.SOLID);
        var tread = StartTread(body);
        var pool = effects.Pool;
        Assert.True(pool.TryGetOwnedSlot(tread.Index, out var slot));
        Assert.Equal(0x1918, slot.Address);
        Assert.Equal(0x0E18, pool.ReadRetainedWord(tread.Index, 0x1A));
        Assert.True(tread.InitializeInCurrentUpdate && tread.UpdateAfterCamera);
        Assert.False(tread.CheckTouchingEntities);
        Assert.True(tread.Submitted);
        Assert.Equal(new Vector(96.5, 100.5625), tread.Origin);
        Assert.Equal((2, 0, 5, 4), (tread.Mode, tread.Command, tread.Image, tread.Ticks));

        void Visit()
        {
            StepCaterkiller(body);
            TickRecoveryActor(tread);
        }

        for (int i = 0; i < 32; i++)
        {
            Visit();
            Assert.Equal((2, 4, 5, 4), (tread.Mode, tread.Command, tread.Image, tread.Ticks));
        }
        Visit();
        Assert.Equal(new Vector(96.875, 101), body.Origin);
        Assert.Equal(new Vector(96.5, 101.5625), tread.Origin);
        Assert.Equal((2, 0, 5, 3), (tread.Mode, tread.Command, tread.Image, tread.Ticks));
        for (int i = 0; i < 3; i++)
            Visit();
        Assert.Equal((2, 0, 4, 4), (tread.Mode, tread.Command, tread.Image, tread.Ticks));
        Assert.Equal(new Vector(96.5, 103.5625), tread.Origin);

        // A body outside the drawing window requests mode four. Its
        // companion keeps the slot through this final submission test.
        body.KillOnOffscreen = true;
        body.Origin = (600, 104);
        Visit();
        Assert.Equal(4, tread.Mode);
        Assert.False(tread.Submitted);
        Assert.False(tread.MarkedToRemove);
        Assert.Equal(0, pool.FreeCount);
        TickRecoveryActor(tread);
        Assert.True(tread.MarkedToRemove);
        Assert.Equal(1, pool.FreeCount);
    }

    [Fact]
    public void X3CaterkillerTreadReleasesImmediatelyWhenItsOwnerIsMissing()
    {
        var (body, effects) = PrepareTreadPool("X3", 1, true);
        var tread = StartTread(body);
        body.Kill();
        TickRecoveryActor(tread);
        Assert.True(tread.MarkedToRemove);
        Assert.Equal(1, effects.Pool.FreeCount);
    }

    [Fact]
    public void X3CaterkillerTreadNeverRetriesAfterAFullPool()
    {
        var (body, effects) = PrepareTreadPool("X3", 1, true);
        Assert.True(effects.Pool.TryAllocate(body.Index, out _));
        StepCaterkiller(body);
        effects.Pool.Release(body.Index, body.Origin);
        StepCaterkiller(body, 3);
        Assert.Empty(engine.Entities.OfType<Caterkiller.TreadRecord>());
        Assert.Equal(1, effects.Pool.FreeCount);
        Assert.Equal(29, body.RemainingTicks);
    }

    [Fact]
    public void X3CaterkillerTreadLeavesUnboundedPlayAlone()
    {
        var (body, _) = PrepareTreadPool("X3", 1, true, slots: false);
        StepCaterkiller(body, 2);
        Assert.Empty(engine.Entities.OfType<Caterkiller.TreadRecord>());
    }
}
