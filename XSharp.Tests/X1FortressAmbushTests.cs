using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FortressAmbushTests
{
    private static Vector Entry(int x, int y) =>
        new(FixedSingle.FromPixelsAndSubPixels(x, 125), FixedSingle.FromPixelsAndSubPixels(y, 231));

    [Theory]
    [InlineData(0)]
    [InlineData(120)]
    public void PursuitWaitsForClosingAndTheLastLineBeforeTheRun(int extra)
    {
        // Same window schedule as test_x1_fortress_pursuit, plus a slow reader.
        static byte Floor(X1TerrainSample p) => p.Y >= 1456 ? (byte)CollisionData.SOLID : (byte)0;
        var actor = new FortressAmbushControl();
        actor.Initialize(new Vector(2178, 1268), 0, 0);
        Assert.Equal(new Vector(2176, 1280), actor.Origin);
        for (int t = 103; t <= 294 + extra; t++)
        {
            byte cue = (byte)(t < 155 ? 0 : t < 165 ? 1 : 2);
            var request = actor.Pursue(new(cue, Printing: t >= 131 && t < 175 + extra), Floor);
            Assert.Equal(t == 131 ? (byte?)0x15 : null, request.Message);
            Assert.Equal(t == 131 ? (byte?)8 : null, request.Portrait);
            Assert.Equal(t == 293 + extra, request.Release);
            if (t is 122 or 123 or 160)
            {
                Assert.Equal(new Vector(2176, 1431), actor.Origin);
                Assert.Equal((byte)(t == 122 ? 17 : t == 123 ? 16 : 6), actor.Image);
            }
            if (t >= 165 && t < 175 + extra) Assert.Equal((byte)2, actor.Action);
            if (t == 256 + extra) Assert.Equal((byte)0, actor.Image);
            if (t >= 122 && t <= 293 + extra)
                Assert.Equal(new Vector(2176 + 4 * System.Math.Max(0, t - 256 - extra), 1431), actor.Origin);
        }
        Assert.Equal((byte)0, actor.Phase);
    }

    [Fact]
    public void AmbushHasIndependentGatesForThePlayerAndTheLastCommand()
    {
        var actor = new FortressAmbushControl();
        actor.Initialize(Entry(2432, 1424), 6, 0);
        Assert.Equal(Entry(2176, 1280), actor.Origin);
        Assert.True(actor.AdvanceAmbush(0, 2304).Hold);
        Assert.Equal(Entry(2688, 1280), actor.Origin);
        foreach (int x in new[] { 2303, 2302, 2303, 2304 })
        {
            Assert.Equal(default, actor.AdvanceAmbush(0, x));
            Assert.Equal(180, actor.HoldTime);
            Assert.Equal(1, actor.Delay);
            Assert.Equal(x == 2304 ? 4 : 2, actor.Step);
        }

        int[] commandVisits = [1, 81, 111, 141, 171, 179, 209, 229, 249, 289];
        int[] commands = [3, 2, 19, 59, 60, 9, 57, 58, 57, 42];
        for (int visit = 1; visit <= 291; visit++)
        {
            var request = actor.AdvanceAmbush(0, 2303);
            Assert.Equal(visit == 180, request.Release);
            Assert.Equal(System.Math.Max(0, 180 - visit), actor.HoldTime);
            Assert.Equal(visit < 290 ? 2 : visit == 290 ? 4 : 0, actor.Phase);
            int index = System.Array.IndexOf(commandVisits, visit);
            Assert.Equal(index < 0 ? -1 : commands[index], request.Command ?? -1);
        }
    }

    [Fact]
    public void TheStageWallCorrectsTheScriptedOriginBeforeTheTriggerWait()
    {
        var actor = new FortressAmbushControl();
        actor.Initialize(Entry(2432, 1424), 6, 0);
        static byte Room(X1TerrainSample p) => p.X >= 2688 ? (byte)CollisionData.SOLID : (byte)0;
        Assert.True(actor.AdvanceAmbush(0, 2303, Room).Hold);
        Assert.Equal(Entry(2683, 1280), actor.Origin);
        Assert.Equal(1, actor.Contact);
        Assert.Equal(default, actor.AdvanceAmbush(0, 2303, Room));
        Assert.Equal(Entry(2683, 1280), actor.Origin);
        Assert.Equal(0, actor.Contact);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void NonzeroProgressRetiresTheMarkerAtTheNextDispatch(byte progress)
    {
        var actor = new FortressAmbushControl();
        actor.Initialize(Entry(2432, 1424), 6, progress);
        Assert.Equal(default, actor.AdvanceAmbush(progress, 2432));
        Assert.Equal(4, actor.Phase);
        Assert.Equal(default, actor.AdvanceAmbush(progress, 2432));
        Assert.Equal(0, actor.Phase);
        Assert.Equal(Entry(2176, 1280), actor.Origin);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(8)]
    public void ArmorDestroyedOverridesAllThreeEarlyParameters(byte parameter)
    {
        var actor = new FortressAmbushControl();
        actor.Initialize(Entry(2432, 1424), parameter, 2);
        Assert.Equal(14, actor.Action);
        Assert.Equal(default, actor.AdvanceAmbush(2, 2432));
        Assert.Equal(default, actor.AdvancePartner(2, 3, true));
        Assert.Equal(2, actor.Phase);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void PartnerRequiresTheClosingWindowAndTheLaterJumpRequest(byte progress)
    {
        var actor = new FortressAmbushControl();
        actor.Initialize(Entry(0, 0), 8, progress);
        var initial = actor.AdvancePartner(progress, 3, true);
        Assert.Equal(Entry(2912, 1422), actor.Origin);
        Assert.True(initial.Stand);
        Assert.Equal(progress == 1, initial.Animate);
        if (progress == 0)
        {
            Assert.Equal(default, actor.AdvancePartner(progress, 4, true));
            Assert.Equal(2, actor.Step);
            Assert.Equal(default, actor.AdvancePartner(progress, 3, false));
            Assert.Equal(4, actor.Step);
            Assert.Equal(default, actor.AdvancePartner(progress, 5, true));
            Assert.Equal(4, actor.Step);
            var close = actor.AdvancePartner(progress, 4, true);
            Assert.True(close.Stand && close.Animate);
        }
        Assert.Equal(6, actor.Step);
        Assert.Equal(default, actor.AdvancePartner(progress, 0, false));
        Assert.Equal(8, actor.Action);
        Assert.Equal(default, actor.AdvancePartner(progress, 0, true));
        Assert.Equal(10, actor.Action);
        Assert.Equal(0, actor.Step);
    }

    [Fact]
    public void JumpTestsThePriorHeightAndRunsOneLastStepBeforeDialogue()
    {
        var actor = new FortressAmbushControl();
        actor.Initialize(Vector.NULL_VECTOR, 8, 1);
        actor.AdvancePartner(1, 0, false);
        actor.AdvancePartner(1, 0, true);
        for (int visit = 3; visit <= 216; visit++)
        {
            var panel = new FortressAmbushControl.Window(
                Cue: (byte)(visit < 88 ? 0 : visit < 94 ? 1 : 2),
                Mouth: (byte)(visit is >= 89 and < 92 ? 1 : 0),
                Printing: visit is >= 85 and < 96);
            var request = actor.Jump(panel);
            Assert.Equal(visit == 84, request.Message.HasValue);
            if (visit == 84)
            {
                Assert.Equal((0x14, 5), ((int)request.Message!.Value, (int)request.Portrait!.Value));
                Assert.Equal((739328, 357952, -1420, 8), Motion());
            }
            switch (visit)
            {
                case 3: Assert.Equal((19, 32), Pose()); break;
                case 35: Assert.Equal((20, 16), Pose()); break;
                case 36: Assert.Equal((745472, 362496, 1652, 4), Motion()); break;
                case 37: Assert.Equal((745344, 360908, 1588, 4), Motion()); break;
                case 61: Assert.Equal((742272, 341996, 52, 4), Motion()); break;
                case 62: Assert.Equal((742144, 342008, -12, 6), Motion()); break;
                case 83: Assert.Equal((739456, 357044, -1356, 6), Motion()); break;
                case 88: Assert.Equal((23, 5), Pose()); break;
                case 89: Assert.Equal((22, 31), Pose()); break;
                case 92: Assert.Equal((23, 5), Pose()); break;
                case 94: Assert.Equal((22, 32), Pose()); break;
                case 96: Assert.Equal((24, 3), Pose()); break;
                case 215: Assert.Equal((27, 1), Pose()); break;
                case 216: Assert.Equal((24, 3), Pose()); break;
            }
            if (visit >= 96) Assert.Equal(216 - visit, actor.Delay);
        }
        Assert.Equal(12, actor.Action);
        Assert.Equal(0, actor.Step);

        (int, int) Pose() => (actor.Image, actor.Remaining);
        (int, int, int, int) Motion() =>
            (actor.Origin.X.RawValue >> 8, actor.Origin.Y.RawValue >> 8, actor.Upward, actor.Step);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void ArmEquipmentIsReadAtTheMessageAndAgainAfterTheFinalDelay(bool ownedAtMessage, bool ownedAtEnd)
    {
        var actor = new FortressAmbushControl();
        actor.Initialize(Entry(2432, 1424), 6, 2);
        for (int visit = 1; visit <= 157; visit++)
        {
            var panel = new FortressAmbushControl.Window(
                Cue: (byte)(visit < 8 ? 0 : visit < 14 ? 1 : 2),
                Mouth: (byte)(visit is >= 9 and < 12 ? 1 : 0),
                Printing: visit is >= 8 and < 16 || visit == 96);
            var request = actor.HandOff(visit < 3 ? 2999 : 3000, visit >= 5,
                visit < 7 ? 2871 : 2872, 2872, visit < 156 ? ownedAtMessage : ownedAtEnd, panel);
            Assert.Equal(Entry(3044, 1447), actor.Origin);
            Assert.Equal(visit == 3, request.Hold);
            Assert.Equal(visit == 5, request.Landed);
            Assert.Equal(visit == 7, request.Message.HasValue);
            if (visit == 7)
            {
                Assert.Equal(ownedAtMessage ? 0x1C : 0x1D, (int)request.Message!.Value);
                Assert.Equal(6, (int)request.Portrait!.Value);
            }
            Assert.Equal(visit == 96, request.Burst);
            Assert.Equal(visit == 156 && !ownedAtEnd, request.AwardArms);
            Assert.Equal(visit == 156 && ownedAtEnd, request.Release);
            Assert.Equal(visit < 156 ? 2 : visit == 156 ? 4 : 0, actor.Phase);
            if (visit is >= 96 and <= 156) Assert.Equal(156 - visit, actor.Delay);
        }
    }
}
