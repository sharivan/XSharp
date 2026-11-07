using System.Reflection;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class JammingerTests
{
    [Fact]
    public void HealthMatchesOriginalInitialization()
    {
        // SNES X1 USA, Jamminger init loads 02 into object offset 27.
        Assert.Equal(2, Jamminger.HEALTH);
    }

    [Theory]
    [InlineData(0, -4)]
    [InlineData(1, -4)]
    [InlineData(10, -4)]
    [InlineData(11, -4)]
    [InlineData(12, 0)]
    [InlineData(13, 0)]
    [InlineData(59, 0)]
    [InlineData(60, 0)]
    [InlineData(70, 0)]
    [InlineData(71, 0)]
    public void LaughingAppliesOriginalEscapeThenPause(long frame, int speedY)
    {
        var enemy = new Jamminger { Velocity = (3, 9) };
        var state = new EntityState();
        typeof(EntityState).GetMethod("InitializeSubStates", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(state, [3]);
        for (int i = 0; i < 3; i++)
            state.RegisterSubState(i);
        typeof(Entity).GetField("stateArray", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(enemy, new[] { state });
        var tick = typeof(Jamminger).GetMethod("OnLaughing", BindingFlags.Instance | BindingFlags.NonPublic)!;
        tick.Invoke(enemy, [null, frame]);
        Assert.Equal(new Vector(0, speedY), enemy.Velocity);
    }

    [Fact]
    public void LaughingUsesTwelveEscapeFramesAndSixtyPauseFrames()
    {
        Assert.Equal(12, Jamminger.LAUGHING_ESCAPE_FRAMES);
        Assert.Equal(60, Jamminger.LAUGHING_PAUSE_FRAMES);
    }
}
