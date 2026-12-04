using System.Buffers.Binary;
using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

public class MusicSequenceTests
{
    [Theory]
    [InlineData("x2", 0x5B, true)] [InlineData("x3", 0x5B, true)]
    [InlineData("x1", 0x5B, false)] [InlineData("x2", 0x5C, false)]
    [InlineData("x1", 0xAE, true)] [InlineData("x2", 0xAE, false)]
    public void ReviewedCapsuleThemesUseSequenceTimingInsteadOfTheShortEffectCap(string game, byte command, bool music)
        => Assert.Equal(music, MusicSequence.IsMusicEffect(game, command));
    [Fact]
    public void EffectPriorityBytePrecedesTheEightVoicePointers()
    {
        var ram = new byte[65536];
        ram[0x1000] = 0x50; // Priority, not part of the first voice pointer.
        ram[0x1001] = 0x10; ram[0x1002] = 0x11;
        new byte[] { 5, 2, 0, 0x21, 0x41, 0x16, 0x10, 0x15 }.CopyTo(ram, 0x1011);
        var result = MusicSequence.ParseEffect(ram, 0x1000, 0x5B);
        Assert.Equal(0x5B, result.Sequence);
        Assert.Equal(3, result.IntroTicks); Assert.Equal(6, result.PeriodTicks);
        Assert.Equal(9, result.EndTicks);
        Assert.Throws<InvalidDataException>(() => MusicSequence.ParseEffect(ram, 65520));
    }
    static byte[] Image(params byte[] stream)
    {
        var ram = new byte[65536];
        ram[0x1000] = 0x10;
        ram[0x1001] = 0x10;
        stream.CopyTo(ram, 0x1010);
        return ram;
    }
    [Fact]
    public void NativeGotoSeparatesIntroFromOneCycle()
    {
        var song = MusicSequence.Parse(Image(5, 2, 0, 0x21, 0x41, 0x16, 0x10, 0x14), 0x1000);
        Assert.Equal(3, song.IntroTicks);
        Assert.Equal(6, song.PeriodTicks);
        Assert.Equal(9, song.EndTicks);
        Assert.Equal(2560, song.FrameAt(9, 32040));
    }
    [Fact]
    public void FiniteRepeatAndBreakDoNotBecomeInfiniteLoops()
    {
        var finite = MusicSequence.Parse(Image(5, 2, 0, 0x41, 0xE, 2, 0x10, 0x13, 0x17), 0x1000);
        Assert.Equal(18, finite.EndTicks);
        Assert.Equal(0, finite.PeriodTicks);
        var withBreak = MusicSequence.Parse(Image(5, 2, 0, 0x41, 0x12, 0, 0x10, 0x1C, 0xE, 2, 0x10, 0x13, 0x17), 0x1000);
        Assert.Equal(18, withBreak.EndTicks);
        Assert.Equal(0, withBreak.PeriodTicks);
    }
    [Fact]
    public void DottedAndTripletNotesAndTempoChangesPreserveSourceTime()
    {
        var song = MusicSequence.Parse(Image(5, 2, 0, 2, 0x41, 0, 5, 1, 0, 0x41, 0x17), 0x1000);
        Assert.Equal(13, song.EndTicks);
        Assert.Equal(2, song.Tempos.Count);
        Assert.Equal(4608, song.FrameAt(13, 32040));
    }
    [Fact]
    public void IndependentVoicesUseWholeCombinedCycle()
    {
        byte[] ram = Image(5, 2, 0, 0x41, 0x16, 0x10, 0x13);
        ram[0x1002] = 0x10;
        ram[0x1003] = 0x30;
        new byte[] { 2, 0x41, 0x16, 0x10, 0x30 }.CopyTo(ram, 0x1030);
        var song = MusicSequence.Parse(ram, 0x1000);
        Assert.Equal(18, song.PeriodTicks); // LCM of 6 and 9, not one voice's partial cycle.
    }
    [Theory]
    [InlineData(0x1E)]
    [InlineData(0x1F)]
    public void ReservedReturningHandlersStillConsumeTheirPrefetchedOperand(byte command)
    {
        // $17 is data here, not an end command; $41 must be the only timed event.
        var song = MusicSequence.Parse(Image(5, 2, 0, command, 0x17, 0x41, 0x17), 0x1000);
        Assert.False(song.Silent);
        Assert.Equal(6, song.EndTicks);
        Assert.Throws<InvalidDataException>(() => MusicSequence.Parse(Image(5, 2, 0, command, 0x41, 0x16, 0x10, 0x13), 0x1000));
    }
    [Fact]
    public void ConcurrentTempoWritesFollowNativeChannelUpdateOrder()
    {
        byte[] ram = Image(5, 2, 0, 0x41, 0x17);
        ram[0x100E] = 0x10;
        ram[0x100F] = 0x30;
        new byte[] { 5, 1, 0, 0x41, 0x17 }.CopyTo(ram, 0x1030);
        var song = MusicSequence.Parse(ram, 0x1000);
        var tempo = Assert.Single(song.Tempos);
        Assert.Equal(7, tempo.Voice); // Header7 -> SPC channel0, processed last.
        Assert.Equal(256, tempo.Value);
        Assert.Equal(3072, song.FrameAt(6, 32040));
    }
    [Fact]
    public void SilentStreamsAndMalformedZeroTimeCyclesAreNotInventedLoops()
    {
        Assert.True(MusicSequence.Parse(Image(0x17), 0x1000).Silent);
        Assert.Throws<InvalidDataException>(() => MusicSequence.Parse(Image(0x16, 0x10, 0x10), 0x1000));
    }
    [Fact]
    public void WaveSamplerChunkUsesInclusiveEndButManifestUsesExclusiveEnd()
    {
        string file = Path.GetTempFileName();
        try
        {
            WaveFile.Write(file, 32040, new short[8], new(1, 4, 0, 1, 512));
            var bytes = File.ReadAllBytes(file);
            Assert.Equal(128, bytes.Length);
            Assert.Equal(1, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(112, 4)));
            Assert.Equal(3, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(116, 4)));
        }
        finally { File.Delete(file); }
    }
    [Fact]
    public void CompressedFormatsRoundTripAndKeepRealLoopBounds()
    {
        string? encoder = Environment.GetEnvironmentVariable("XSHARP_TEST_FFMPEG");
        if (string.IsNullOrEmpty(encoder))
            return;
        string directory = Path.Combine(Path.GetTempPath(), "xsharp-codec-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            short[] pcm = Enumerable.Range(0, 64080).Select(i => (short) (Math.Sin((i / 2) * 0.05) * 10000)).ToArray();
            foreach (string format in new[] { "wav", "flac", "mp3" })
            {
                var item = AudioExport.Write(directory, "tone-" + format, pcm, 32040, format, encoder, 2, new(0, 32040, 0, 1, 512));
                var decoded = AudioExport.Decode(encoder, Path.Combine(directory, item.File));
                Assert.Equal(item.AudioFrames, decoded.Frames);
                Assert.Equal(item.AudioFrames, item.Loop!.EndFrameExclusive);
                if (format != "mp3")
                    Assert.Equal(item.PcmSha256, decoded.PcmSha256);
            }
        }
        finally { foreach (string path in Directory.EnumerateFiles(directory)) File.Delete(path); Directory.Delete(directory); }
    }
}
