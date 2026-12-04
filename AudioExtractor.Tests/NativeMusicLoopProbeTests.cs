using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

public sealed class NativeMusicLoopProbeTests
{
    [Fact]
    public void GotosRetainFrameIntervalsAndNativeChannelMappingWhileFiniteRepeatsAreExcluded()
    {
        byte[] ram = new byte[65536];
        ram[0x1100] = 0x16;
        ram[0x1200] = 0x0E;
        var result = NativeMusicLoopProbe.Analyze([
            new(0, 3, 0x1100, 12), new(0, 7, 0x1200, 0),
            new(1, 3, 0x1020, 45), new(1, 7, 0x1030, 0),
            new(440, 3, 0x1100, 45), new(442, 3, 0x1021, 46),
            new(880, 3, 0x1100, 46), new(882, 3, 0x1020, 45)], ram, 0x1000);
        var edge = Assert.Single(result);
        Assert.Equal(4, edge.HeaderEntry);
        Assert.Equal(3, edge.Channel);
        Assert.Equal(0x1100, edge.SourceAddress);
        Assert.Equal(new[] { 1, 442, 882 }, edge.Frames);
        Assert.Equal(new[] { 441, 440 }, edge.FrameIntervals);
        Assert.Equal(new[] { 45, 46, 45 }, edge.Volumes);
        Assert.Equal(new[] { 0x1020, 0x1021, 0x1020 }, edge.DestinationCursors);
    }

    [Fact]
    public void ForwardEdgesAndCursorsOutsideTheSequenceAreNotInventedLoops()
    {
        byte[] ram = new byte[65536];
        ram[0x1100] = ram[0x800] = 0x16;
        Assert.Empty(NativeMusicLoopProbe.Analyze([
            new(0, 0, 0x1100, 1), new(1, 0, 0x1200, 1),
            new(2, 1, 0x800, 1), new(3, 1, 0x700, 1)], ram, 0x1000));
    }

    [Theory]
    [InlineData(-1, 0, 0, 0)] [InlineData(0, 8, 0, 0)]
    [InlineData(0, 0, 65536, 0)] [InlineData(0, 0, 0, 256)]
    public void MalformedSamplesAreRejected(int frame, int channel, int cursor, int volume)
        => Assert.Throws<ArgumentException>(() => NativeMusicLoopProbe.Analyze(
            [new(frame, channel, cursor, volume)], new byte[65536], 0x1000));

    [Fact]
    public void BackwardTimeAndInvalidResourceImagesAreRejected()
    {
        Assert.Throws<ArgumentException>(() => NativeMusicLoopProbe.Analyze(
            [new(2, 0, 0x1100, 1), new(1, 0, 0x1020, 1)], new byte[65536], 0x1000));
        Assert.Throws<ArgumentException>(() => NativeMusicLoopProbe.Analyze([], new byte[5], 0x1000));
        Assert.Throws<ArgumentException>(() => NativeMusicLoopProbe.Analyze([], new byte[65536], 0));
    }
}
