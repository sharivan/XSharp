using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class OstrichTransfer(int stage, bool active, bool pending) : IX2ObjectGraphicsTask
    {
        public void Request(int current, int set) => throw new InvalidOperationException("The boss must only poll the task.");
        public bool IsActive(int current) => stage == current && active;
        public bool HasPendingTransfers(int current) => stage == current && pending;
    }

    [Theory]
    [InlineData(7, 7, true, false, true, true)]
    [InlineData(7, 7, false, true, true, true)]
    [InlineData(7, 7, true, true, true, true)]
    [InlineData(12, 12, true, false, true, true)]
    [InlineData(12, 12, false, true, true, true)]
    [InlineData(7, 12, true, true, true, false)]
    [InlineData(7, 7, true, true, false, false)]
    [InlineData(7, 7, false, false, true, false)]
    public void X2OstrichPollsSlotOneAndTheUploadBudgetBeforeAdvancingItsCheckpoint(
        int stage, int owner, bool active, bool pending, bool limited, bool waits)
    {
        PrepareX2CameraPool(limited);
        engine.PlayerProfile = PlayerProfile.X2;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        Set("<CurrentStage>k__BackingField", (ushort)stage);
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Checkpoint), typeof(OverdriveOstrich), typeof(BossHealthHUD) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        for (ushort i = 0; i < 10; i++)
            engine.AddCheckpoint(i, new Box(0, 0, 512, 224), (64, 0), (0, 0), (0, 0), (0, 0), 0);
        bool rematch = stage == 12;
        var point = engine.Checkpoints[rematch ? 8 : 1].Target;
        engine.RecordRespawnCheckpoint(point);
        var player = Target();
        var boss = engine.Entities.Create<OverdriveOstrich>(new { Rematch = rematch }).Target;
        boss.Control.Initialize((150, 120), rematch);
        var ready = new OverdriveOstrichControl.Input(150, 100, 0, 0, 1, Grounded: true);
        var first = boss.Control.Advance(ready, _ => throw new InvalidOperationException(), () => 0);
        Assert.Equal(OverdriveOstrichControl.Request.LockPlayer, first.Room);
        player.InputLocked = true;
        engine.X2ObjectGraphicsTask = new OstrichTransfer(owner, active, pending);
        var visit = typeof(OverdriveOstrich).GetMethod("OnThink", BindingFlags.NonPublic | BindingFlags.Instance)!
            .CreateDelegate<Action>(boss);
        visit();
        if (waits)
        {
            Assert.Equal(OverdriveOstrichControl.State.AwaitRoom, boss.Control.Mode);
            Assert.Same(point, engine.CurrentCheckpoint);
            Assert.True(player.InputLocked);
            engine.X2ObjectGraphicsTask = null;
            visit();
        }
        Assert.Equal(OverdriveOstrichControl.State.Approach, boss.Control.Mode);
        Assert.Same(rematch ? point : engine.Checkpoints[3].Target, engine.CurrentCheckpoint);
    }

    [Fact]
    public void X2OstrichReadsTheLiveUploadBudgetWithoutClearingDescriptors()
    {
        var loader = new X2ObjectGraphicsLoader();
        IX2ObjectGraphicsTask task = loader;
        loader.Request(7, 0);
        Assert.True(task.IsActive(7));
        Assert.False(task.HasPendingTransfers(7));
        // Each descriptor contributes its own length shifted by five.
        loader.Queue.Append([new(128, 0x1200, 0x7F0000, 16), new(128, 0x1208, 0x7F0010, 16)]);
        Assert.False(task.HasPendingTransfers(7));
        loader.Queue.Append([new(128, 0x1210, 0x7F0020, 32)]);
        Assert.False(task.HasPendingTransfers(12));
        Assert.True(task.HasPendingTransfers(7));
        Assert.Equal(3, loader.Queue.Transfers.Length);
        loader.ServiceNormalNmi(new SnesNtscCpuClock());
        Assert.False(task.HasPendingTransfers(7));
        Assert.True(task.IsActive(7));
    }
}
