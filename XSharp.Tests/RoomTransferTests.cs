using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class RoomTransferProbe(Action complete) : IRoomTransferSource
    {
        public void Complete() => complete();
    }

    [Fact]
    public void RoomTransferOnlyRunsAtUpdateEndAndKeepsTheFirstRequest()
    {
        var order = new List<int>();
        var second = new RoomTransferProbe(() => order.Add(2));
        var first = new RoomTransferProbe(() =>
        {
            order.Add(1);
            Assert.True(engine.RequestRoomTransfer(second));
        });
        Assert.Throws<ArgumentNullException>(() => engine.RequestRoomTransfer(null!));
        Assert.True(engine.RequestRoomTransfer(first));
        Assert.False(engine.RequestRoomTransfer(second));
        Assert.Empty(order);

        Set("loadingLevel", true);
        var finish = typeof(BaseEngine).GetMethod("FinishGameplayUpdate", BindingFlags.NonPublic | BindingFlags.Instance)!;
        Assert.True((bool)finish.Invoke(engine, null)!);
        Assert.Equal([1], order);
        Assert.True((bool)finish.Invoke(engine, null)!);
        Assert.True((bool)finish.Invoke(engine, null)!);
        Assert.Equal([1, 2], order);
    }

    [Fact]
    public void ExistingVilePadParticipatesInTheSameTransferQueue()
    {
        var type = typeof(VileTransporter);
        Get<Dictionary<string, XSharp.Engine.Graphics.PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        var pad = engine.Entities.Create<VileTransporter>().Target;
        engine.QueueVileTransfer(pad);
        Assert.Same(pad, Get<IRoomTransferSource>("pendingTransport"));
        Assert.False(engine.RequestRoomTransfer(new RoomTransferProbe(() => Assert.Fail())));
        Assert.Same(pad, Get<IRoomTransferSource>("pendingTransport"));
    }

    [Fact]
    public void AShortReloadRestoresTheCurrentHealthExactlyOnce()
    {
        var player = Target();
        engine.HealthCapacity = 28;
        Assert.Equal((FixedSingle)28, player.ConsumeRoomArrivalHealth());
        player.QueueRoomArrival(11, 4, default);
        player.Lives = 2;
        Assert.Equal((FixedSingle)11, player.ConsumeRoomArrivalHealth());
        Assert.Equal(4, player.Lives);
        player.Lives = 3;
        Assert.Equal((FixedSingle)28, player.ConsumeRoomArrivalHealth());
        Assert.Equal(3, player.Lives);
        Assert.False(engine.TryReloadRoom(0));
        Assert.False(engine.ReloadingRoom);
    }
}
