using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed partial class RexControlTests
{
    [ProgramFact]
    public void TheFixedActorRestrictsLaterTimersUntilItsFirstOffscreenPass()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(10, 0);
        var layout = stage.Game.World.ForegroundLayout;
        var read = Program();
        var fixedActor = new RexPartnerControl();
        var writer = new RexTimerControl();
        writer.Start(1);
        for (int t = 1; t <= 108; t++)
            Assert.False(writer.Advance(true, out _));
        var commits = new List<int>();
        var signals = new List<int>();
        // test_x3_rex_window.py --complete drives the same camera
        // and admits the earlier text worker through t436.
        for (int t = 109; t <= 2697; t++)
        {
            int camera = System.Math.Min(2656, 2432 + t);
            fixedActor.Advance(layout, (camera, 512), true, t is >= 134 and <= 436,
                false, false, false, read);
            Assert.Equal(t == 133 ? 0x48 : 0, fixedActor.Message);
            Assert.Equal(t <= 581, fixedActor.RestrictEnemies);
            if (fixedActor.SignalGate) signals.Add(t);
            if (t < 582) Assert.Equal(192, writer.Ticks);
            else if (!writer.Retiring && writer.Advance(!fixedActor.SignalGate, out _)) commits.Add(t);

            if (t == 109) Assert.Equal(new Vector(2733, 512), fixedActor.Origin);
            if (t == 124) Assert.Equal(671, fixedActor.Origin.Y.Floor());
            if (t is >= 125 and <= 132)
            {
                Assert.Equal(new Vector(2733, 679 + FixedSingle.FromSubpixels(96)), fixedActor.Origin);
                Assert.Equal(RexPartnerControl.Step.Land, fixedActor.Phase);
                Assert.Equal(t == 132 ? 128 : 0, fixedActor.Flags);
                Assert.Equal(1800, fixedActor.Timer);
            }
            if (t is >= 133 and <= 582) Assert.Equal(1852, fixedActor.Timer);
            if (t == 437) Assert.Equal(RexPartnerControl.Step.Turn, fixedActor.Phase);
            if (t == 438) Assert.Equal(2733 + FixedSingle.FromSubpixels(376), fixedActor.Origin.X);
            if (t == 581) Assert.False(fixedActor.Submitted);
            if (t >= 582)
            {
                Assert.Equal(RexPartnerControl.Step.Watch, fixedActor.Phase);
                Assert.Equal(3000 + FixedSingle.FromSubpixels(248), fixedActor.Origin.X);
                Assert.Equal(System.Math.Max(0, 2434 - t), fixedActor.Timer);
            }
            if (t == 2433) Assert.Equal(140, writer.Ticks);
        }
        Assert.Equal(new[] { 773, 1073, 1373, 1673, 1973, 2273 }, commits);
        Assert.Equal(new[] { 2434 }, signals);
        Assert.True(writer.Retiring);
        Assert.Equal(3, writer.Remaining);
        Assert.Equal(140, writer.Ticks);

        // Missing link and expiry are separate. The second window needs
        // the active approach and its stationary substep. Neither denied
        // window retries when a later slot becomes available.
        void Step(bool approaching = false, bool arrived = false) =>
            fixedActor.Advance(layout, (2572, 512), false, false, false, approaching, arrived, read);
        Step();
        Assert.True(fixedActor.SignalGate);
        Assert.True(fixedActor.RequestApproach);
        Assert.Equal(2952, fixedActor.Target);
        Step(false, true);
        Assert.True(fixedActor.RequestApproach);
        Assert.Equal(0, fixedActor.Message);
        Step(true, false);
        Assert.False(fixedActor.RequestApproach);
        Assert.Equal(0, fixedActor.Message);
        Step(true, true);
        Assert.Equal(0x49, fixedActor.Message);
        for (int i = 1; i <= 12; i++)
        {
            Step(true, true);
            Assert.Equal(0, fixedActor.Message);
            Assert.Equal(i < 11 ? 679 : 668, fixedActor.Origin.Y.Floor());
        }
        Assert.Equal(RexPartnerControl.Step.Done, fixedActor.Phase);
    }
}
