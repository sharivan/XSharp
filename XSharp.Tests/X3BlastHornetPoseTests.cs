using XSharp.Bosses.X3;
using static XSharp.Bosses.X3.BlastHornetControl;
using static XSharp.Bosses.X3.BlastHornetPose;
using Xunit;

namespace XSharp.Tests;

public class X3BlastHornetPoseTests
{
    [Fact]
    public void EntryUsesPostAdvancePoseAndAnIndependentWingClock()
    {
        var body = new BlastHornetControl((210, 320));
        Input input = new((0, 256), (197, 425));
        body.Advance(input);
        Assert.True(body.Advance(input).SpawnEntryEffect);
        Assert.Equal(4, BodyFrame(body.Animation, body.AnimationAge));

        int[] flight = [5, 6, 5, 4, 5, 6];
        int[] wings = [1, 2, 0, 1, 2, 0];
        for (int i = 0; i < flight.Length; i++)
        {
            body.Advance(input);
            Assert.Equal(flight[i], BodyFrame(body.Animation, body.AnimationAge));
            Assert.Equal(wings[i], WingFrame(i + 1));
        }

        for (int i = flight.Length; i < 60 + 18 + 44 + 20 + 103; i++)
            body.Advance(input);
        Assert.Equal(Phase.EntryPose, body.State);
        Assert.Equal(18, BodyFrame(body.Animation, body.AnimationAge));
        body.Advance(input);
        Assert.True(body.EndMarker);
        Assert.Equal(17, BodyFrame(body.Animation, body.AnimationAge));
        body.Advance(input);
        Assert.Equal(Phase.EntryRecovery, body.State);
        Assert.Equal(1, body.AnimationAge);
        Assert.Equal(17, BodyFrame(body.Animation, body.AnimationAge));
    }

    [Fact]
    public void ReleasePosesLastThreeUpdatesAndSignalRepeats()
    {
        Assert.Equal(9, BodyFrame(5, 22));
        Assert.Equal(14, BodyFrame(10, 3));
        for (int offset = 0; offset < 3; offset++)
        {
            Assert.Equal(10, BodyFrame(5, 23 + offset));
            Assert.Equal(27, BodyFrame(10, 4 + offset));
            Assert.Equal(27, BodyFrame(10, 31 + offset));
        }

        Assert.Equal(11, BodyFrame(5, 26));
        Assert.Equal(14, BodyFrame(10, 7));
        Assert.Equal(14, BodyFrame(10, 23));
    }

    [Fact]
    public void DiveRepeatsOnlyItsFinalPose()
    {
        int[] stinger = [19, 21, 19, 22, 19, 20, 23, 24];
        for (int i = 0; i < stinger.Length; i++)
        {
            Assert.Equal(stinger[i], BodyFrame(6, 55 + i * 2));
            Assert.Equal(stinger[i], BodyFrame(6, 56 + i * 2));
        }

        for (int age = 71; age < 120; age++)
            Assert.Equal(17, BodyFrame(6, age));
    }

    [Theory]
    [InlineData(0, 44, 7)]
    [InlineData(0, 89, 4)]
    [InlineData(1, 63, 6)]
    [InlineData(1, 64, 12)]
    [InlineData(5, 49, 4)]
    [InlineData(7, 20, 12)]
    [InlineData(7, 21, 4)]
    [InlineData(8, 39, 26)]
    [InlineData(8, 40, 25)]
    [InlineData(8, 55, 25)]
    [InlineData(8, 56, 15)]
    [InlineData(8, 64, 4)]
    [InlineData(9, 20, 15)]
    [InlineData(9, 21, 14)]
    [InlineData(9, 50, 14)]
    [InlineData(11, 9, 12)]
    [InlineData(11, 10, 5)]
    public void SelectorBoundariesUseAssemblyIndices(int animation, int age, int expected)
    {
        Assert.Equal(expected, BodyFrame(animation, age));
    }

    [Fact]
    public void DefeatFreezesSelectorEightWhileWingPoseChangesImmediately()
    {
        var body = new BlastHornetControl((210, 320));
        Input input = new((0, 256), (197, 425));
        for (int i = 0; i < 360 && body.State != Phase.Rise; i++)
            body.Advance(input);
        Assert.Equal(Phase.Rise, body.State);

        body.Advance(input with { Damage = 32 });
        Assert.Equal(Phase.Defeat, body.State);
        for (int i = 0; i < 10; i++)
        {
            Assert.Equal(8, body.Animation);
            Assert.Equal(1, body.AnimationAge);
            Assert.Equal(25, BodyFrame(body.Animation, body.AnimationAge));
            Assert.Equal(3, WingFrame(i, defeated: true));
            body.Advance(input);
        }
        Assert.Equal(Phase.Fall, body.State);
    }

    [Fact]
    public void WingSelectorsCannotBeUsedAsBodyPoses()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BodyFrame(2, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => BodyFrame(3, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => BodyFrame(4, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => WingFrame(-1));
    }
}
