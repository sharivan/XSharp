using Moq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class PlayerWeaponSchedulingTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3HealthPickupSeparatesTheEnemyShotAndBodyPasses(bool explicitPhase)
    {
        // Frost Shield, X3 USA, 349..359. $1358 moves on contact, holds
        // through release, then moves again. $0D98 resumes one pass sooner.
        var runtime = new Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        runtime.SetupGet(r => r.Type).Returns((byte)OriginalGame.X3);
        Set("mmx", runtime.Object);
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerWeaponsAfterPlayer = explicitPhase;
        engine.UseOriginalObjectSlots = true;
        engine.HealthCapacity = 22;
        player.Health = 19;
        PrepareScreenClock();

        var camera = new Camera();
        enemy.CameraEventSlotAddress = 0x0D98;
        Observer spark = engine.Entities.Create<Observer>();
        spark.CameraEventSlotAddress = 0x1358;
        spark.Priority = SnesObjectPoolController.X3ProjectilePriority(spark.CameraEventSlotAddress);
        spark.Update = () => order.Add("spark");
        spark.Alive = true;
        alive.Add(spark);

        RecoveryDrop drop = engine.Entities.Create<RecoveryDrop>();
        drop.CameraEventSlotAddress = 0x1518;
        drop.Alive = true;
        alive.Add(drop);
        bool collected = false;
        drop.Collect = () =>
        {
            order.Add("item");
            if (collected) return;
            collected = true;
            player.Heal(2);
        };

        void Dispatch(bool first = false)
        {
            order.Clear();
            engine.BeginEntityUpdateFrame();
            if (!first) AdvanceScreenClock();
            if (!engine.Freezing) engine.AdvanceEntityControllers(false);
        }

        Dispatch(first: true);
        Assert.Equal(new[] { "player", "spark", "item" }, order);
        Assert.True(engine.CanUpdateGameplayEntity(spark));
        Assert.False(engine.CanUpdateGameplayEntity(enemy));
        Assert.False(engine.CanUpdateGameplayEntity(camera));
        for (int tick = 0; tick < 8; tick++)
        {
            Dispatch();
            Assert.Empty(order);
        }

        Dispatch();
        Assert.Equal(new[] { "item", "enemy" }, order);
        Assert.False(engine.CanUpdateGameplayEntity(spark));
        Assert.True(engine.CanUpdateGameplayEntity(enemy));
        Assert.True(engine.CanUpdateGameplayEntity(camera));
        Assert.Equal(21, player.Health.Floor());

        Dispatch();
        Assert.Equal(new[] { "player", "spark", "item", "enemy" }, order);
    }
}
