using XSharp.Bosses.X2;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X2HunterWaitsForTheAddressEvenWhenTheOriginalChildIsGone(bool dispatcher, bool limited)
    {
        PrepareX2CameraPool(limited);
        if (dispatcher)
        {
            var owner = X2EnemyFactories.EnsureDispatcher(engine);
            owner.NotifySpawn();
            owner.PostSpawn();
        }

        var type = typeof(OverdriveRocketNose);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        Sprite Create()
        {
            var actor = engine.Entities.Create<OverdriveRocketNose>().Target;
            actor.Alive = true;
            return actor;
        }

        var child = Create();
        var replacement = Create();
        Assert.True(X2FortressSlots.ReserveActor(engine, child, out var first));
        Assert.Equal(limited ? 0x0D18 : 0, first.Address);
        bool Occupied() => X2FortressSlots.ActorOccupied(engine, first.Address, child.Alive && !child.MarkedToRemove);
        Assert.True(Occupied());
        child.Kill();
        Assert.False(Occupied());
        Assert.True(X2FortressSlots.ReserveActor(engine, replacement, out var next));
        Assert.Equal(first.Address, next.Address);
        Assert.Equal(limited, Occupied());
        replacement.Kill();
        Assert.False(Occupied());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2HunterChecksActivityEvenWhenTheSlotCannotBeAllocated(bool dispatcher)
    {
        PrepareX2CameraPool(true);
        var initial = new byte[8192];
        initial[0x0D19] = 2;
        initial[0x0D58] = 128;
        if (dispatcher)
        {
            var owner = X2EnemyFactories.EnsureDispatcher(engine);
            owner.NotifySpawn();
            owner.PostSpawn();
            owner.ImportInitialEnemyPool(initial);
        }
        else
        {
            var bank = SnesObjectPoolController.GetOrCreate(engine, 0x0D18, 64, 15).Pool;
            bank.ImportInitialState(initial);
            Assert.False(bank.IsVacant(0));
            Assert.False(bank.IsVacant(1));
        }
        Assert.False(X2FortressSlots.ActorOccupied(engine, 0x0D18, true));
        Assert.True(X2FortressSlots.ActorOccupied(engine, 0x0D58, false));
        Assert.False(X2FortressSlots.ActorOccupied(engine, 0x0D19, true));
        Assert.False(X2FortressSlots.ActorOccupied(engine, 0x10D8, true));
    }
}
