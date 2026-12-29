using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X1LemonResistanceRecordsTheIglooReflectionAndExcludesTheOutgoingShotTwice()
    {
        var receiver = PrepareX1IglooReceiver();
        receiver.Origin = (144, 90);
        var shot = (BusterLemon)engine.ShootLemon(engine.Player, engine.Player.Origin, true, 42).Target;
        AdmitIglooShot(shot);
        shot.Origin = (87, 114);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
        slots.WriteRetainedWord(shot.Index, 0x33, 77);
        slots.WriteRetainedWord(shot.Index, 0x35, 46);
        void Check(int count, int x, int y)
        {
            Assert.Equal(count, slots.ReadRetainedByte(shot.Index, 0x30));
            Assert.Equal(x, slots.ReadRetainedWord(shot.Index, 0x33));
            Assert.Equal(y, slots.ReadRetainedWord(shot.Index, 0x35));
        }
        Assert.False(shot.CanHit(receiver));
        TickRecoveryActor(receiver);
        Check(0, 77, 46);
        shot.Origin = (93, 114);
        TickTombotActor(shot);
        Assert.Equal(new Vector(99, 114), shot.Origin);
        TickRecoveryActor(receiver);
        Assert.Equal(Igloo.HP, receiver.Health);
        Assert.Equal(new Vector(6, 0), shot.Velocity);
        Check(1, 99, 114);
        var beforeSetup = shot.FrameCounter;
        TickTombotActor(shot);
        Assert.Equal(new Vector(99, 114), shot.Origin);
        Assert.Equal(shot.Origin, shot.LastOrigin);
        Assert.Equal(beforeSetup, shot.FrameCounter);
        Assert.Equal(new Vector(-6, -3), shot.Velocity);
        Check(2, 99, 114);
        TickTombotActor(shot);
        Assert.Equal(new Vector(93, 111.25), shot.Origin);
        Check(2, 99, 114);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1LemonResistanceStillRecordsThePointWhenTheReceiverKeepsItsHealth(bool dash)
    {
        var shot = LaunchX1ContactLemon(true, dash, out var body);
        shot.Origin = (95, 108);
        body.MakeInvincible(12);
        var hp = body.Health;
        Assert.True(shot.CanHit(body));
        shot.Hit(body);
        Assert.Equal(hp, body.Health);
        Assert.Equal(LemonState.EXPLODING, shot.State);
        Assert.Equal<Vector?>(new Vector(98, 108), shot.PendingX1Impact);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
        Assert.Equal(98, slots.ReadRetainedWord(shot.Index, 0x33));
        Assert.Equal(108, slots.ReadRetainedWord(shot.Index, 0x35));
        Assert.Equal(1, slots.ReadRetainedByte(shot.Index, 0x30));
        TickRecoveryActor(shot);
        Assert.Equal(new Vector(98, 108), Assert.Single(engine.Entities.OfType<X1LemonImpact>()).Origin);
    }
}
