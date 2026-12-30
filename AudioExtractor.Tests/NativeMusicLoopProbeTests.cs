using System.Text.Json;
using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

public sealed class NativeMusicLoopProbeTests
{
    private static string? LocalRom => Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2");
    private static string LocalCore => Environment.GetEnvironmentVariable("XSHARP_TEST_AUDIO_CORE") ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "XSharp", "AudioExtractor", "core", "snes9x_libretro.dll");

    private sealed class OriginalDriverAttribute : FactAttribute
    {
        public OriginalDriverAttribute()
        {
            if (!File.Exists(LocalRom) || !File.Exists(LocalCore))
                Skip = "Provide the local X2 audio extraction ROM and the reviewed Snes9x audio core.";
        }
    }

    [OriginalDriver]
    public void OriginalDriverReplaysTheReviewedX2BoundaryFromTheSameState()
    {
        var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        NativeMusicLoopReport Load(int preset) => JsonSerializer.Deserialize<NativeMusicLoopReport>(
            File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, $"x2-native-music-{preset:X2}-boundary.json")), json)!;
        var shared = Load(0x29);
        var third = Load(0x22);
        Assert.Equal(0x29, shared.Preset);
        Assert.Equal(0x22, third.Preset);

        // The Windows and Linux cores have different binary hashes. Both must
        // reproduce the same input state, cursors and unmodified PCM.
        string hash = AudioExport.Hash(LocalCore);
        var driver = Assert.Single(new[] { shared, third }, item => item.CoreSha256 == hash);
        var rom = AudioRom.Read(File.ReadAllBytes(LocalRom!));
        foreach (var sample in new[] { shared, third })
        {
            Assert.Equal(sample.RomSha1, rom.Sha1);
            var result = NativeMusicLoopProbe.Run(rom, LocalCore, checked((byte)sample.Preset), sample.RenderFrames);
            Assert.True(result.ControlStable);
            Assert.Equal(hash, result.CoreSha256);
            Assert.Equal(driver.CoreVersion, result.CoreVersion);
            Assert.Equal(sample.CoreName, result.CoreName);
            Assert.Equal(sample.Fps, result.Fps);
            Assert.Equal(JsonSerializer.Serialize(sample.Sequence), JsonSerializer.Serialize(result.Sequence));
            Assert.Equal(sample.CanonicalStateSha256, result.CanonicalStateSha256);
            Assert.NotNull(result.Boundary);
            Assert.Equal(sample.Boundary, result.Boundary);
            Assert.Equal(JsonSerializer.Serialize(sample.ObservedGotos), JsonSerializer.Serialize(result.ObservedGotos));
        }
    }

    [Fact]
    public void BoundaryComparesUninterruptedDriverWithTheExactExportedCycle()
    {
        var song = new MusicSequence(1, false, 1, 1, 2, 1, [], [new MusicTempo(0, 256, 0)], "looping");
        const int origin = 7;
        short[] pcm = new short[2 * (origin + 1025)];
        pcm[2 * (origin + 512) + 1] = short.MaxValue;
        pcm[^4] = 100;
        pcm[^3] = short.MinValue;
        pcm[^2] = 80;
        pcm[^1] = short.MinValue + 1;
        var hit = Assert.IsType<NativeMusicBoundary>(NativeMusicLoopProbe.MeasureBoundary(song, 32040, pcm));
        Assert.Equal(origin, hit.LeadingTrimFrames);
        Assert.Equal(512, hit.LoopStart);
        Assert.Equal(1024, hit.EndExclusive);
        Assert.Equal(65535, hit.WrappedStep);
        Assert.Equal(20, hit.UninterruptedStep);
        Assert.Equal(65534, hit.RestartError);
        pcm[^1] = 0;
        Assert.Equal(hit.PcmSha256, NativeMusicLoopProbe.MeasureBoundary(song, 32040, pcm)!.PcmSha256);
        Assert.Null(NativeMusicLoopProbe.MeasureBoundary(song, 32040, pcm.AsSpan(0, pcm.Length - 2)));
        Assert.Null(NativeMusicLoopProbe.MeasureBoundary(song with { PeriodTicks = 0 }, 32040, pcm));
        Assert.Null(NativeMusicLoopProbe.MeasureBoundary(song, 32040, new short[pcm.Length]));
    }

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
