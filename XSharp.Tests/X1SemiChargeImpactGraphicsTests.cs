using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (BusterSemiCharged Shot, Action Finish) PrepareSemiChargeGraphics()
    {
        var shot = (BusterSemiCharged)SpawnX1ContactShot(true, out _);
        shot.RestoreImportedAge(10);
        TickRecoveryActor(shot);
        var receiver = new X1ContactReceiver { Origin = shot.Origin + (47, 0), Health = 8 };
        Assert.True(shot.CanHit(receiver));
        shot.NotifyHit(receiver, 2);
        Assert.NotNull(shot.PendingX1Impact);

        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.UseX1TransferTiming = true;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)8);
        Set("aliveEntities", new EntitySet<Entity> { shot });
        var finish = typeof(BaseEngine).GetMethod("FinishX1HighwayGraphics",
            BindingFlags.Instance | BindingFlags.NonPublic)!.CreateDelegate<Action>(engine);
        return (shot, finish);
    }

    [Fact]
    public void X1SemiChargeImpactGraphicsAccumulateOnlyTheActualScriptReloads()
    {
        var (shot, finish) = PrepareSemiChargeGraphics();
        // Contact selects the response for the next weapon dispatch.
        finish();
        Assert.Equal(0, Get<int>("priorHighwayTiles"));
        ReadOnlySpan<int> expected = [16, 0, 0, 0, 0, 0, 16, 0, 16, 0];
        for (int index = 0; index < expected.Length; index++)
        {
            TickRecoveryActor(shot);
            Assert.True(shot.Hitting);
            Assert.Equal(10 - index, shot.X1ImpactTicks);
            finish();
            Assert.Equal(expected[index], Get<int>("priorHighwayTiles"));
            Assert.False(engine.PendingX1MainTask);
        }
        TickRecoveryActor(shot);
        finish();
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(0, Get<int>("priorHighwayTiles"));
    }

    [Fact]
    public void X1SemiChargeImpactGraphicsIgnoreDisabledTimingAndAnUnrelatedExplosion()
    {
        var (shot, finish) = PrepareSemiChargeGraphics();
        TickRecoveryActor(shot);
        Assert.Equal(10, shot.X1ImpactTicks);
        engine.UseX1TransferTiming = false;
        finish();
        Assert.Equal(0, Get<int>("priorHighwayTiles"));
        engine.UseX1TransferTiming = true;
        shot.State = SemiChargedState.EXPLODING;
        finish();
        Assert.Equal(0, Get<int>("priorHighwayTiles"));
    }
}
