using System.Reflection;
using XSharp.Engine.Entities.Enemies.AxeMax;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void AxeMaxPlacementUsesEnteringColumnsBeforeItsBoundsReachTheViewport()
    {
        PrepareEventSpawning();PrepareAxeMaxAudioActor(2);
        engine.Camera.SetOrigin(128,128,false);
        var actor=engine.AddAxeMax(0,(347,100)).Target;
        Assert.True(actor.SpawnOnCameraColumn);Assert.True(actor.Respawnable);
        var spawner=Assert.Single(engine.Entities.OfType<XSharp.Engine.Entities.CameraEventSpawner>());
        spawner.OnCameraUpdated();Assert.False(actor.Spawning);
        engine.Camera.SetOrigin(191,128,false);spawner.OnCameraUpdated();Assert.False(actor.Spawning);
        engine.Camera.SetOrigin(192,128,false);spawner.OnCameraUpdated();Assert.True(actor.Spawning);
    }

    [Fact]
    public void AxeMaxBodyUsesItsNativeEightHpAndThreeContactDamage()
    {
        var actor = PrepareAxeMaxAudioActor(2);
        InitializePendingAxeMaxSprites();
        Assert.Equal(8, actor.Lumberjack.Health.Floor());
        Assert.Equal(3, actor.Lumberjack.ContactDamage.Floor());
    }

    [Fact]
    public void AxeMaxMissingLogsWaitSixteenNonThrowingUpdatesBeforeTheirFirstReplacement()
    {
        var actor = PrepareAxeMaxAudioActor(2);
        InitializePendingAxeMaxSprites();
        actor.Lumberjack.State = AxeMaxLumberjackState.THROWING;
        foreach (var log in actor.TrunkBase.TrunkPile.ToArray()) log.Target.Kill();
        var step = typeof(AxeMaxTrunkBase).GetMethod("OnThink", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int i=0;i<40;i++) step.Invoke(actor.TrunkBase,null);
        Assert.Empty(actor.TrunkBase.TrunkPile);
        actor.Lumberjack.Kill();
        for (int i=0;i<15;i++)
        {
            step.Invoke(actor.TrunkBase,null);
            Assert.Empty(actor.TrunkBase.TrunkPile);
        }
        step.Invoke(actor.TrunkBase,null);
        Assert.Single(actor.TrunkBase.TrunkPile);
    }

    [Fact]
    public void AxeMaxRegeneratedLogIsShootableWhileRisingAndKeepsDamageAtItsSixteenthMove()
    {
        var actor=PrepareAxeMaxAudioActor(2);InitializePendingAxeMaxSprites();
        typeof(AxeMaxTrunkBase).GetProperty(nameof(AxeMaxTrunkBase.FirstRegenerating))!.SetValue(actor.TrunkBase,false);
        AxeMaxTrunk log=engine.Entities.Create<AxeMaxTrunk>(new { TrunkBase=actor.TrunkBase,TrunkIndex=0,Origin=actor.TrunkBase.GetTrunkPositionFromIndex(0) });
        log.Spawn();InitializePendingAxeMaxSprites();
        Assert.True(log.Rising);
        Assert.True(log.Hurtbox.Alive);
        log.Hurtbox.Hurt(log.Hurtbox,1);
        Assert.Equal(2,log.Hurtbox.Health.Floor());
        var step=typeof(AxeMaxTrunk).GetMethod("OnRising",BindingFlags.Instance|BindingFlags.NonPublic)!;
        for(int i=0;i<16;i++)step.Invoke(log,new object[]{null,(long)i});
        Assert.True(log.Idle);
        Assert.Equal(actor.TrunkBase.GetTrunkPositionFromIndex(0),log.Origin);
        Assert.Equal(2,log.Hurtbox.Health.Floor());
    }
}
