using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public sealed class PowerPlantLightTests
{
    [Fact]
    public void PoweredCorridorKeepsTheLastColorUntilThePlayerLeaves()
    {
        var light = new PowerPlantLightControl();
        light.Initialize(false);
        for (int tick = 0; tick < 200; tick++)
        {
            light.Advance(true, false, false);
            Assert.Equal(System.Math.Min(22, tick / 2), light.Subtraction);
        }
        for (int tick = 0; tick < 60; tick++)
        {
            light.Advance(false, false, false);
            Assert.Equal(System.Math.Clamp(23 - tick / 2, 0, 22), light.Subtraction);
        }
    }

    [Fact]
    public void OutageAlternatesAfterEachHoldAndRecoversOnExitOrDeath()
    {
        var light = new PowerPlantLightControl();
        light.Initialize(true);
        void Step(int count, bool inside = true, bool dead = false)
        {
            for (int i = 0; i < count; i++)
                light.Advance(inside, true, dead);
        }
        Step(63);
        for (int cycle = 0; cycle < 2; cycle++)
        {
            Assert.Equal(30, light.Subtraction);
            Step(99);
            Assert.Equal(30, light.Subtraction);
            Step(1);
            Assert.Equal(29, light.Subtraction);
            Step(30);
            Assert.Equal(15, light.Subtraction);
            Step(97);
            Assert.Equal(15, light.Subtraction);
            Step(1);
            Assert.Equal(16, light.Subtraction);
            Step(30);
        }
        Step(65, inside: false);
        Assert.Equal(0, light.Subtraction);
        Step(63);
        Assert.Equal(30, light.Subtraction);
        Step(32, dead: true);
        Assert.Equal(0, light.Subtraction);
    }
}
