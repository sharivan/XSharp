using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 2114, 2115)]
    [InlineData(1, 547, 546)]
    [InlineData(175, 2114, 2115)]
    public void SlidameChecksTheStageExitWhileWaitingRisingOrReachingTheAnchor(
        int movementUpdate, int insideY, int outsideY)
    {
        // Stage 09, placement 3. The gate uses the anchor Y (1442), even
        // before arrival. Its inclusive player range is 547 through 2114.
        PrepareSlidameStageNineExit();
        Vector start = (640, 1904);
        var body = SpawnSlidame(3, start);
        var player = Target();
        var rise = new Vector(0, -FixedSingle.FromSubpixels(0x02A0));
        if (movementUpdate > 0)
        {
            player.Origin = start;
            TickSlidame(body);
        }
        player.Origin = (640, insideY);
        int completed = System.Math.Max(0, movementUpdate - 1);
        for (int i = 0; i < completed; i++)
            TickSlidame(body);
        if (movementUpdate == 0)
            TickSlidame(body);

        Assert.False(body.RestoringTerrain);
        Assert.Equal(start + rise * completed, body.Origin);
        Assert.Equal(movementUpdate == 0 ? "Idle" : "Move", body.CurrentAnimationName);
        player.Origin = (640, outsideY);
        TickSlidame(body);

        Assert.True(body.RestoringTerrain);
        Assert.False(body.Visible);
        Assert.Empty(engine.Entities.OfType<SlidameSideDevice>());
        Vector expected = movementUpdate == 175 ? new Vector(640, 1442) : start + rise * movementUpdate;
        Assert.Equal(expected, body.Origin);
        if (movementUpdate == 0)
            Assert.NotEqual(Vector.NULL_VECTOR, body.Velocity);
        else
            Assert.Equal(rise, body.Velocity);

        Vector speed = body.Velocity;
        TickSlidame(body);
        Assert.Equal(expected + speed, body.Origin);
    }

    private void PrepareSlidameStageNineExit()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.World))!.SetValue(engine, new World(10, 10));
        Set("partition", new Partition<Entity>(new Box(0, 0, 2560, 2560), 10, 10));
        Floor();
        engine.Camera.LeftTop = (512, 1776);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) 9);
        SetSlidamePackage(stage: 9, lastMapId: 137);
    }
}
