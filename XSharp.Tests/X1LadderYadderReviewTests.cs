using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Ladder = XSharp.Enemies.X1.LadderYadder;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void LadderYadderSamplesFacingBeforePhaseDispatchAndContactAfterAnimation()
    {
        Prepare(typeof(Ladder));
        Target().NoClip = true;
        var actor = (Ladder)Spawn(typeof(Ladder));
        actor.KillOnOffscreen = false;
        var control = actor.OriginalControl;
        Tick();
        Assert.Equal(Direction.LEFT, actor.Direction);
        Assert.Equal(256, control.Upward);

        // These extension phases have no known entry from the normal climb.
        EnterExtension(2);
        Assert.Equal(4, control.Phase);
        Assert.Equal(Direction.LEFT, actor.Direction);
        Assert.Equal(new Vector(114, 100), actor.Origin);
        Tick();
        Assert.True(control.Right);
        Assert.Equal(Direction.LEFT, actor.Direction);
        Assert.Equal(31, control.HoldWait);
        Assert.Equal(6, control.Animation.Frame);
        Assert.Equal(HitResponse.IGNORE, actor.HitResponse);
        Assert.Equal(new Vector(100, 100), actor.Origin);
        Tick();
        Assert.Equal(Direction.RIGHT, actor.Direction);
        Assert.Equal(30, control.HoldWait);

        EnterExtension(6);
        Assert.Equal(0, control.Phase);
        Assert.Equal(Direction.RIGHT, actor.Direction);
        Assert.Equal(new Vector(90, 100), actor.Origin);
        Tick();
        Assert.False(control.Right);
        Assert.Equal(Direction.RIGHT, actor.Direction);
        Assert.Equal(31, control.HoldWait);
        Assert.Equal(0, control.Animation.Frame);
        Assert.Equal(HitResponse.ACCEPT, actor.HitResponse);
        Assert.Equal(new Vector(100, 100), actor.Origin);
        Assert.Equal(new Vector(0, -1), actor.Velocity);
        Tick();
        Assert.Equal(Direction.LEFT, actor.Direction);
        Assert.Equal(30, control.HoldWait);

        void EnterExtension(byte phase)
        {
            typeof(X1LadderYadderControl).GetProperty(nameof(control.Phase))!.SetValue(control, phase);
            typeof(X1LadderYadderControl).GetProperty(nameof(control.Subphase))!.SetValue(control, (byte)0);
            for (int i = 0; i < 30; i++) Tick();
        }

        void Tick()
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }
}
