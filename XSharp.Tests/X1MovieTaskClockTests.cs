using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1MovieTaskClockCountsAdmittedScansIndependentlyOfInputAndGameplay()
    {
        byte[] ram = new byte[8192];
        ram[0xB9B] = 254;
        ram[0xB9C] = 68;
        var demo = engine.Demo;
        demo.StartInputPlayback(new DemoMovie([Keys.RIGHT, Keys.NONE, Keys.JUMP]));
        Assert.Null(demo.X1TaskCounter);
        demo.AlignX1TaskClock(RideStart(OriginalGame.X1, ram));
        Assert.Equal((byte)254, demo.X1TaskCounter);
        long before = engine.FrameCounter;
        Assert.True(demo.TryResolveInput(Keys.NONE, out _));
        demo.AdvanceX1TaskClock();
        Assert.Equal((byte)255, demo.X1TaskCounter);

        // A resumed worker consumes a video input but does not start a new scan.
        Assert.True(demo.TryResolveInput(Keys.NONE, out _));
        Assert.Equal((byte)255, demo.X1TaskCounter);
        Assert.True(demo.TryResolveInput(Keys.NONE, out _));
        demo.AdvanceX1TaskClock();
        Assert.Equal((byte)0, demo.X1TaskCounter);
        Assert.Equal(before, engine.FrameCounter);
        Assert.False(demo.TryResolveInput(Keys.NONE, out _));
        Assert.Equal((byte)0, demo.X1TaskCounter);
        demo.StopPlayback();
        Assert.Null(demo.X1TaskCounter);
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void X1MovieTaskClockDoesNotReadAnotherGamesTaskByte(OriginalGame game)
    {
        byte[] ram = new byte[8192];
        ram[0xB9B] = 123;
        engine.Demo.AlignX1TaskClock(RideStart(game, ram));
        engine.Demo.AdvanceX1TaskClock();
        Assert.Null(engine.Demo.X1TaskCounter);
    }
}
