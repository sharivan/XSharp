using System.Reflection;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Ladder = XSharp.Enemies.X1.LadderYadder;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void LadderYadderLeavesItsNativeHoldAndReversesAtMissingLadderTerrain()
    {
        Prepare(typeof(Ladder));
        Target().NoClip = true;
        var actor = (Ladder)Spawn(typeof(Ladder));
        actor.KillOnOffscreen = false;
        for (int frame = 0; frame < 33; frame++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!
                .SetValue(engine, engine.FrameCounter + 1);
            actor.PreThink(); actor.DoFrame(); actor.PostThink();
        }
        Assert.Equal(new Vector(100, 101), actor.Origin);
        Assert.Equal("Original", actor.CurrentAnimationName);
    }
}
