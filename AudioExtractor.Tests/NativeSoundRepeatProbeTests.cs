using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

public sealed class NativeSoundRepeatProbeTests
{
    [Fact]
    public void AQuietSingleHasNoFictionalAudibleTail()
    {
        short[] quiet = [0, 0, 0, 0, 0, 0];
        var result = NativeSoundRepeatProbe.Analyze(quiet, [0, 0, 10, 10, 0, 0], quiet, 1);
        Assert.Equal(0, result.SingleAudibleStart);
        Assert.Equal(0, result.SingleAudibleEndExclusive);
        Assert.Equal(0, result.SingleAudibleFrames);
        Assert.Equal("change-with-silent-single", result.Observation);
    }

    [Fact]
    public void AnUnstableControlCannotBeInterpretedAsARepeatPolicy()
    {
        short[] a = [0, 0, 10, 10, 20, 20, 0, 0];
        short[] b = [0, 0, 10, 10, 30, 30, 0, 0];
        var result = NativeSoundRepeatProbe.Analyze(a, a, b, 2);
        Assert.False(result.BaselineStable);
        Assert.True(result.RepeatedEqualsSingle);
        Assert.Equal("unstable-control-baseline", result.Observation);
        Assert.NotEqual(result.SinglePcmSha256, result.ControlPcmSha256);
    }

    [Theory]
    [InlineData(0, "difference-before-first-repeat")]
    [InlineData(2, "changes-during-single-audible-tail")]
    [InlineData(3, "no-change-before-single-audible-tail-ends")]
    public void FirstDifferenceIsReportedInStereoFramesAndRelativeToTheSingleTail(int frame, string observation)
    {
        short[] a = [0, 0, 10, 10, 20, 20, 0, 0];
        short[] b = (short[]) a.Clone();
        b[frame * 2 + 1]++;
        var result = NativeSoundRepeatProbe.Analyze(a, b, a, 2);
        Assert.True(result.BaselineStable);
        Assert.False(result.RepeatedEqualsSingle);
        Assert.Equal(frame, result.FirstDifferentPcmFrame);
        Assert.Equal(3, result.SingleAudibleEndExclusive);
        Assert.Equal(observation, result.Observation);
    }

    [Fact]
    public void UnequalCaptureLengthsAreNotTreatedAsEqualPcm()
    {
        short[] a = [0, 0, 10, 10];
        var result = NativeSoundRepeatProbe.Analyze(a, [0, 0, 10, 10, 0, 0], a, 1);
        Assert.False(result.RepeatedEqualsSingle);
        Assert.Equal(2, result.FirstDifferentPcmFrame);
    }

    [Fact]
    public void IdenticalCapturesHaveNoDifferenceAndInvalidStereoIsRejected()
    {
        short[] a = [0, 0, 10, 10];
        var result = NativeSoundRepeatProbe.Analyze(a, a, a, 1);
        Assert.Equal("no-observed-change", result.Observation);
        Assert.Null(result.FirstDifferentPcmFrame);
        Assert.Throws<ArgumentException>(() => NativeSoundRepeatProbe.Analyze([0], a, a, 0));
        Assert.Throws<ArgumentException>(() => NativeSoundRepeatProbe.Analyze(a, a, a, 3));
    }
}
