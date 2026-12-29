using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FortressAmbushBurstTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void BothCountdownsAdvanceDuringTheFlashAndReleaseOnlyOnce(int parity)
    {
        var actor = new FortressAmbushControl();
        actor.Initialize((0, 0), 8, 1);
        actor.AdvancePartner(1, 0, false);
        actor.AdvancePartner(1, 0, true);
        for (int tick = 3; tick <= 216; tick++)
            actor.Jump(new(Cue: (byte)(tick < 94 ? 0 : 2), Printing: tick < 96));
        Assert.Equal((12, 0), ((int)actor.Action, (int)actor.Step));

        static byte Room(X1TerrainSample point) =>
            point.Y >= 1456 || point.X >= 3168 ? (byte)CollisionData.SOLID : (byte)0;
        int fade = 31, brightness = 0;
        for (int visit = 217; visit <= 730; visit++)
        {
            int clock = (visit + parity) & 255;
            var request = actor.BreakFree(clock, visit is 666 or 667, Room);
            Assert.Equal(visit is >= 218 and <= 472 && (clock & 31) == 0, request.Shake);
            Assert.Equal(visit is >= 218 and <= 472, request.Scatter);
            Assert.Equal(visit == 490, request.Impact);
            Assert.Equal(visit == 665, request.Load);
            Assert.Equal(visit == 668, request.Release);
            if (visit == 473) brightness = 1;
            if (visit is >= 474 and <= 665 && (clock & 1) == 0 && brightness < 31) brightness++;
            if (visit > 668 && (clock & 1) == 0 && fade > 0) fade--;
            Assert.Equal(brightness, actor.Brightness);
            Assert.Equal(visit >= 665 ? fade : 0, actor.Fade);
            int moves = System.Math.Clamp(visit - 489, 0, 175);
            int y = 357952 - moves * 512 + 8 * moves * (moves + 1);
            Assert.Equal(System.Math.Min(739328 + moves * 512, 808704), actor.Origin.X.RawValue >> 8);
            Assert.Equal(moves < 76 ? y : 366336 + (y & 255), actor.Origin.Y.RawValue >> 8);
            Assert.Equal(visit < 565 ? 0 : visit is >= 625 and <= 664 ? 5 : 4, actor.Contact);
            if (visit < 473) Assert.Equal(472 - visit, actor.Delay);
            if (visit is >= 473 and <= 665) Assert.Equal(665 - visit, actor.Delay);
            if (visit is >= 665 and < 668) Assert.Equal(12, actor.Step);
            if (visit is >= 668 and < 729) Assert.Equal(8, actor.Step);
        }
        if (parity == 0) actor.BreakFree(731, false, Room);
        Assert.Equal(14, actor.Action);
        Assert.Equal(0, actor.Step);
    }
}
