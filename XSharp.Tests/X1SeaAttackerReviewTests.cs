using XSharp.Enemies.X1;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1SeaAttackerReviewTests
{
    [Theory]
    [InlineData(1,2,2,0)]
    [InlineData(29,4,4,2)]
    [InlineData(69,4,2,8)]
    public void FatalHitClearsActiveSubphaseBeforeTheDestructionDispatch(int updates,int phase,int subphase,int frame)
    {
        var body=new X1SeaAttackerControl();
        body.Initialize((100.5,200.75),200);
        for(int i=0;i<updates;i++)body.Advance(200,0,0);
        Assert.Equal(phase,body.Phase);
        Assert.Equal(subphase,body.Subphase);
        Assert.Equal(frame,body.Animation.Frame);
        var origin=body.Origin;
        var velocity=body.Velocity;
        var remaining=body.Animation.Remaining;
        var wait=body.Wait;

        body.BeginDestruction();
        Assert.Equal(6,body.Phase);
        Assert.Equal(0,body.Subphase);
        Assert.True(body.Alive);
        Assert.False(body.Destruction);
        Assert.Equal(wait,body.Wait);

        body.Advance(0,0,0);
        Assert.True(body.Destruction);
        Assert.False(body.Alive);
        Assert.False(body.Visible);
        Assert.Equal(origin,body.Origin);
        Assert.Equal(velocity,body.Velocity);
        Assert.Equal(frame,body.Animation.Frame);
        Assert.Equal(remaining,body.Animation.Remaining);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(63,true,false)]
    [InlineData(64,true,true)]
    [InlineData(64,false,false)]
    public void SeaAttackerChecksRetirementOnBothInitialDispatches(int bottomGap,bool retire,bool removed)
    {
        Prepare(typeof(SeaAttacker));
        Target().NoClip=true;
        engine.Camera.SetOrigin((128,128),false);
        var origin=new Vector(engine.Camera.Left.Floor()+100,
            engine.Camera.Top.Floor()+engine.Camera.Height.Floor()+bottomGap);
        var actions=Get<Dictionary<string,PrecacheAction>>("precacheActions");
        actions[typeof(SeaAttackerSpawner).AssemblyQualifiedName!]=new(typeof(SeaAttackerSpawner)){Called=true};

        SeaAttackerSpawner emitter=engine.Entities.Create<SeaAttackerSpawner>(new{Origin=origin,KillOnOffscreen=retire});
        emitter.Spawn();
        emitter.NotifySpawn();
        emitter.PostSpawn();
        Assert.Equal(removed,emitter.MarkedToRemove);
        Assert.Equal(!removed,emitter.OriginalControl.Alive);
        Assert.Equal(2,emitter.OriginalControl.Phase);
        Assert.Equal(1,emitter.OriginalControl.Wait);
        Assert.Equal(1,emitter.OriginalControl.Rolls);

        SeaAttacker body=engine.Entities.Create<SeaAttacker>(new{Origin=origin,KillOnOffscreen=retire});
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(removed,body.MarkedToRemove);
        Assert.Equal(!removed,body.OriginalControl.Alive);
        Assert.False(body.OriginalControl.Destruction);
        Assert.False(body.OriginalControl.Visible);
        Assert.Equal(origin,body.Origin);
        Assert.Equal(2,body.OriginalControl.Phase);
        Assert.Equal(0,body.OriginalControl.Subphase);
        Assert.Equal(0,body.OriginalControl.Animation.Frame);
    }
}
