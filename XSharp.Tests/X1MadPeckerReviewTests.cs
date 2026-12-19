using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1MadPeckerReviewTests
{
    [Theory]
    [InlineData(5)]
    [InlineData(15)]
    public void RejectedRetryConsumesFirstCooldownTickWithoutAnotherDraw(int rejectedNibble)
    {
        var control = new MadPeckerControl();
        control.Reset();
        var draws = new Queue<ushort>([(ushort) (0xA0 | rejectedNibble), 0xF4]);
        MadPeckerStep Tick() => control.Step(true, 5, false, draws.Dequeue);

        control.Step(true, 6, false, draws.Dequeue);
        Assert.Equal(2, control.Mode);
        Tick();
        Assert.Equal(4, control.Mode);
        Assert.Equal(18, control.Timer);
        for (int i = 0; i < 17; i++)
            Tick();
        Assert.Equal(1, control.Timer);
        Assert.Equal(default(MadPeckerStep), Tick()); // Failed allocation returns before the release test.
        Assert.Equal(6, control.Mode);
        Assert.Equal(0, control.Substate);
        Assert.Equal(60, control.Timer);
        Assert.Equal(2, draws.Count);

        for (int i = 0; i < 59; i++)
            Tick();
        Assert.Equal(1, control.Timer);
        Assert.Equal(2, draws.Count);
        Assert.True(Tick().CheckCamera);
        Assert.Equal(6, control.Mode);
        Assert.Equal(59, control.Timer);
        Assert.Single(draws);

        for (int i = 0; i < 58; i++)
            Tick();
        Assert.Equal(1, control.Timer);
        Assert.Single(draws);
        Assert.True(Tick().CheckCamera);
        Assert.Empty(draws);
        Assert.Equal(4, control.Mode);
        Assert.Equal(18, control.Timer);
        Assert.Equal(0, control.Animation.Frame);
        Assert.Equal(3, control.Animation.Remaining);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void MadPeckerHoldsCreeperUntilTheFirstReleaseFlag(int facing)
    {
        Prepare(typeof(MadPecker));
        Prepare(typeof(Creeper));
        var player = Target();
        player.Origin = new Vector(100 + facing * 50, 100);
        var parent = (MadPecker) Spawn(typeof(MadPecker));
        void Tick()
        {
            parent.PreThink();
            parent.DoFrame();
            parent.PostThink();
        }

        Assert.Equal(new Vector(100 - facing * 14, 100), parent.Origin);
        Tick(); // Exactly 64 pixels from the player.
        Assert.Equal(2, parent.NativeState.Mode);
        player.Origin = parent.Origin + (facing * 63, 0);
        Tick();
        Assert.Equal(18, parent.NativeState.Timer);
        for (int i = 0; i < 17; i++)
            Tick();
        Assert.Empty(engine.Entities.OfType<Creeper>());
        Tick();
        var child = Assert.Single(engine.Entities.OfType<Creeper>());
        child.NotifySpawn();
        child.PostSpawn();
        Assert.True(parent.NativeState.HoldingChild);
        Assert.Equal(2, child.NativeState.Mode);
        Assert.Equal(parent.Origin + (0, -9), child.Origin);

        for (int i = 0; i < 12; i++)
            Tick();
        Assert.Equal(new MadPeckerNativeState(4, 1, 0, 1, 0, 3, true), parent.NativeState);
        Assert.True(child.HeldByParent);
        Assert.Equal(parent.Origin + (0, -9), child.Origin);
        Tick();
        Assert.Equal(new MadPeckerNativeState(6, 1, 60, 3, 1, 4, false), parent.NativeState);
        Assert.False(child.HeldByParent);
        Assert.Equal(4, child.NativeState.Mode);
        Assert.Equal(parent.Origin + (facing * 18, -9), child.Origin);
        Assert.Equal(Vector.NULL_VECTOR, parent.Velocity);
    }
}
