using System.Security.Cryptography;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed class PlaybackTests
{
    private static string Fixture(string file)
    {
        return Path.Combine(AppContext.BaseDirectory, "Fixtures", file);
    }

    private readonly NAudioWaveStreamFactory factory = new();

    [Theory]
    [InlineData(0, "tone.wav", 32040, 4)]
    [InlineData(1, "tone.flac", 32040, 4)]
    [InlineData(2, "tone.mp3", 44100, 4)]
    public void FormatsDecodeToTheManifestTimelineAndLoopWithoutCodecSeeks(int id, string file, int rate, int align)
    {
        var metadata = AudioAssetManifest.Load(Fixture("manifest.json")).GetEntry(id);
        using var pcm = factory.FromFile(Fixture(file));
        metadata.Validate(pcm);
        Assert.Equal(rate, pcm.SampleRate);
        Assert.Equal(align, pcm.BlockAlign);
        byte[] decoded = ReadAll(pcm);
        if (metadata.Lossless)
            Assert.Equal(metadata.PcmSha256, Convert.ToHexString(SHA256.HashData(decoded)));
        else
        {
            byte[] reference = File.ReadAllBytes(Fixture("mp3-reference.f32"));
            Assert.Equal(reference.Length / 2, decoded.Length);
            double error = 0;
            for (int i = 0; i < decoded.Length; i += 2)
                error += System.Math.Abs(BitConverter.ToInt16(decoded, i) / 32768.0 - BitConverter.ToSingle(reference, i * 2));
            Assert.True(error / (decoded.Length / 2) < 0.0001, $"MP3 sample alignment/error: {error}");
        }
        using var sound = new PrecachedSound("tone", file, pcm) { };
        var range = metadata.GetByteRange(pcm);
        using var helper = new SoundStreamHelper(sound, range.Stop, range.Loop);
        byte[] actual = new byte[decoded.Length * 3];
        // Odd callback boundaries still consist of complete PCM frames.
        int split = align * 101;
        Assert.Equal(split, helper.Read(actual, 0, split));
        Assert.Equal(actual.Length - split, helper.Read(actual, split, actual.Length - split));
        for (int i = 0; i < actual.Length; i++)
        {
            long source = i < range.Stop ? i : range.Loop + (i - range.Stop) % (range.Stop - range.Loop);
            Assert.Equal(decoded[source], actual[i]);
        }
        Assert.True(helper.Playing);
    }

    [Theory]
    [InlineData("tone.wav")]
    [InlineData("tone.flac")]
    [InlineData("tone.mp3")]
    public void FromStreamSniffsTheFormatAndKeepsCallerInputOpen(string file)
    {
        using var input = File.OpenRead(Fixture(file));
        using var pcm = factory.FromStream(input);
        Assert.True(input.CanRead);
        Assert.True(pcm.Length > 0);
        Assert.Equal(64, pcm.Read(new byte[64], 0, 64));
    }

    [Fact]
    public void MultipleChannelsKeepIndependentCursorsAndDoNotOwnCachedSources()
    {
        using var pcm = factory.FromFile(Fixture("tone.wav"));
        using var sound = new PrecachedSound("tone", "tone.wav", pcm);
        var first = new SoundStreamHelper(sound);
        using var second = new SoundStreamHelper(sound);
        byte[] a = new byte[256], b = new byte[256], c = new byte[256];
        first.Read(a, 0, a.Length);
        second.Read(b, 0, b.Length);
        Assert.Equal(a, b);
        Assert.Equal(256, first.Position);
        first.Read(c, 0, c.Length);
        second.Read(b, 0, b.Length);
        Assert.Equal(c, b);
        first.Dispose();
        Assert.Equal(256, second.Read(b, 0, b.Length));
    }

    [Fact]
    public void FiniteClipsReleasePlaybackGuardAndCanRestart()
    {
        using var pcm = factory.FromFile(Fixture("tone.wav"));
        using var sound = new PrecachedSound("tone", "tone.wav", pcm);
        using var helper = new SoundStreamHelper();
        helper.UpdateSource(sound, true);
        helper.Play();
        Assert.True(helper.IgnoreUpdatesUntilPlayed);
        Assert.Equal(pcm.Length, helper.Read(new byte[pcm.Length + 16], 0, (int) pcm.Length + 16));
        Assert.False(helper.Playing);
        Assert.False(helper.IgnoreUpdatesUntilPlayed);
        helper.UpdateSource(sound);
        helper.Play();
        Assert.Equal(64, helper.Read(new byte[64], 0, 64));
        Assert.Equal(64, helper.Position);
    }

    [Theory]
    [InlineData(16, 16)]
    [InlineData(16, 20)]
    [InlineData(17, 0)]
    [InlineData(16, 3)]
    [InlineData(16, -2)]
    public void InvalidPlaybackRangesFailInsteadOfHanging(long stop, long loop)
    {
        using var pcm = factory.FromFile(Fixture("tone.wav"));
        using var sound = new PrecachedSound("tone", "tone.wav", pcm);
        Assert.Throws<ArgumentOutOfRangeException>(() => new SoundStreamHelper(sound, stop, loop));
    }

    [Fact]
    public void AReaderThatStopsMakingProgressDoesNotSpinAtTheLoopPoint()
    {
        using var sound = new PrecachedSound("broken", "broken", new EmptyReader());
        using var helper = new SoundStreamHelper(sound, 16L, 4L);
        Assert.Equal(0, helper.Read(new byte[64], 0, 64));
        Assert.False(helper.Playing);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void ExclusiveLoopEndpointCanPrecedeEofAndLoopAtZero(long loop)
    {
        using var pcm = factory.FromFile(Fixture("tone.wav"));
        byte[] source = ReadAll(pcm);
        using var sound = new PrecachedSound("tone", "tone.wav", pcm);
        using var helper = new SoundStreamHelper(sound, 16L, loop);
        byte[] actual = new byte[112];
        Assert.Equal(actual.Length, helper.Read(actual, 0, actual.Length));
        for (int i = 0; i < actual.Length; i++)
            Assert.Equal(source[i < 16 ? i : loop + (i - 16) % (16 - loop)], actual[i]);
    }

    [Fact]
    public void PcmSeekingIsExactAfterRepeatedBackwardAndForwardSeeks()
    {
        using var pcm = factory.FromFile(Fixture("tone.flac"));
        byte[] decoded = ReadAll(pcm);
        foreach (long position in new long[] { 4000, 0, 800, 32000, 4000 })
        {
            pcm.Position = position;
            byte[] actual = new byte[512];
            Assert.Equal(512, pcm.Read(actual, 0, actual.Length));
            Assert.Equal(decoded.Skip((int) position).Take(512), actual);
        }
    }

    private static byte[] ReadAll(IWaveStream pcm)
    {
        pcm.Position = 0;
        byte[] result = new byte[pcm.Length];
        int done = 0, n;
        while ((n = pcm.Read(result, done, result.Length - done)) > 0)
            done += n;
        Assert.Equal(result.Length, done);
        return result;
    }

    private sealed class EmptyReader : IWaveStream
    {
        public long Position
        {
            get; set;
        }
        public long Length => 16;
        public int SampleRate => 32040;
        public int BlockAlign => 4;
        public int Read(byte[] b, int o, int c)
        {
            return 0;
        }

        public void Dispose()
        {
        }
    }
}
