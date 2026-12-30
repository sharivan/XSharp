using System.Buffers.Binary;
using NAudio.Wave;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed class NativeMusicTransitionTests
{
    // B46/B255. Use flat stereo regions with the measured step sizes,
    // without relying on game content or an output device.
    private const int Start = 128, End = 512, Bytes = 4;
    private const string Track = "Native/X2/Music/29";

    private static PrecachedSound Source(string name, int rate, int left, int right, out byte[] pcm)
    {
        pcm = new byte[End * Bytes];
        for (int i = 0; i < End; i++)
        {
            int sign = i < End / 2 ? 1 : -1;
            BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(i * Bytes), (short)(sign * (left / 2) + (sign > 0 ? left % 2 : 0)));
            BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(i * Bytes + 2), (short)(-sign * (right / 2) - (sign > 0 ? right % 2 : 0)));
        }
        var wave = new NAudioWaveStream(new RawSourceWaveStream(new MemoryStream(pcm), new WaveFormat(rate, 16, 2)));
        var entry = new AudioAssetMetadata(name.EndsWith("22") ? 0x22 : 0x29, "fixture", rate,
            End, new SoundLoop(Start, End), rate == 32040, "", "");
        return new(name, "fixture", wave, entry);
    }

    private static byte[] Read(IWaveProvider provider, int frames, int chunk)
    {
        byte[] result = new byte[frames * Bytes + 6];
        result.AsSpan().Fill(0x55);
        for (int offset = 0; offset < frames; offset += chunk)
        {
            int length = System.Math.Min(chunk, frames - offset) * Bytes;
            Assert.Equal(length, provider.Read(result, 3 + offset * Bytes, length));
        }
        Assert.All(result[..3], b => Assert.Equal(0x55, b));
        Assert.All(result[^3..], b => Assert.Equal(0x55, b));
        return result[3..^3];
    }

    [Theory]
    [InlineData(32040, 15379, 13688)]
    [InlineData(44100, 18928, 16778)]
    public void TheOutputBridgesAnOutlierAtEveryActualWrapEvenAcrossSeparateReads(int rate, int left, int right)
    {
        using var source = Source(Track, rate, left, right, out var pcm);
        byte[] before = (byte[])pcm.Clone();
        int period = End - Start;
        int total = End + period * 2 + 120;
        byte[] expected = pcm.Concat(pcm[(Start * Bytes)..]).Concat(pcm[(Start * Bytes)..])
            .Concat(pcm[(Start * Bytes)..((Start + 120) * Bytes)]).ToArray();
        byte[]? reference = null;
        foreach (int chunk in new[] { total, End, End - 1, End + 1, 7, 1 })
        {
            using var stream = new NAudioSoundStream(source, End * (long)Bytes, Start * (long)Bytes);
            stream.Play();
            var provider = new ChannelVolumeProvider(stream);
            byte[] output = Read(provider, total, chunk);
            Assert.Equal((Start + 120) * Bytes, stream.Position);
            Assert.Equal(expected[..(End * Bytes)], output[..(End * Bytes)]);
            for (int wrap = End; wrap < total; wrap += period)
            {
                for (int i = wrap; i < wrap + 100; i++)
                for (int channel = 0; channel < 2; channel++)
                {
                    int p = i * Bytes + channel * 2;
                    int a = BinaryPrimitives.ReadInt16LittleEndian(output.AsSpan(p - Bytes));
                    int b = BinaryPrimitives.ReadInt16LittleEndian(output.AsSpan(p));
                    Assert.InRange(System.Math.Abs(a - b), 0, 512);
                }
                int start = (wrap + rate / 500) * Bytes;
                int end = System.Math.Min(wrap + period, total) * Bytes;
                Assert.Equal(expected[start..end], output[start..end]);
            }
            reference ??= output;
            Assert.Equal(reference, output);
        }
        using var raw = new NAudioSoundStream(source, End * (long)Bytes, Start * (long)Bytes);
        raw.Play();
        Assert.Equal(expected, Read(raw, total, 13));
        Assert.Equal(before, pcm);
    }

    [Theory]
    [InlineData("Native/X2/Music/22", 15379, false)]
    [InlineData("Native/X3/Music/29", 15379, false)]
    [InlineData("replacement", 15379, false)]
    [InlineData(Track, 15379, true)]
    [InlineData(Track, 5, false)]
    public void UnrelatedCuesEditedRangesAndSmallStepsPlayUnmodified(string name, int step, bool custom)
    {
        using var sound = Source(name, 32040, step, step, out var pcm);
        int loop = (custom ? Start + 1 : Start) * Bytes;
        using var stream = new NAudioSoundStream(sound, (long)pcm.Length, loop);
        stream.Play();
        byte[] output = Read(new ChannelVolumeProvider(stream), End + 80, 12);
        Assert.Equal(pcm.Concat(pcm[loop..(loop + 80 * Bytes)]).ToArray(), output);
    }

    [Theory]
    [InlineData("seek")]
    [InlineData("restore")]
    [InlineData("replace")]
    [InlineData("stop")]
    public void ADiscontinuityDiscardsThePreviousTailEvenAtTheSamePosition(string change)
    {
        using var sound = Source(Track, 32040, 15379, 13688, out var first);
        using var other = Source(Track, 32040, 26500, 24700, out var second);
        using var stream = new NAudioSoundStream(sound, (long)first.Length, (long)Start * Bytes);
        var provider = new ChannelVolumeProvider(stream);
        Read(provider, End + 4, 37);
        long next = stream.Position;
        switch (change)
        {
            case "seek":
                stream.Position = 0;
                stream.Position = next;
                break;
            case "restore":
            case "replace":
                stream.UpdateSource(change == "replace" ? other : sound, (long)first.Length, (long)Start * Bytes);
                stream.Position = next;
                break;
            case "stop":
                stream.Stop();
                stream.Play();
                break;
        }

        byte[] raw = change == "replace" ? second : first;
        Assert.Equal(raw[(int)next..((int)next + 90 * Bytes)], Read(provider, 90, 13));
    }

    [Fact]
    public void MutingOnlyAffectsOutputEvenMidTransition()
    {
        using var sound = Source(Track, 32040, 15379, 13688, out var pcm);
        using var stream = new NAudioSoundStream(sound, (long)pcm.Length, (long)Start * Bytes);
        var provider = new ChannelVolumeProvider(stream);
        byte[] reference = Read(provider, End + 100, 11);
        stream.Reset();
        provider.Volume = 0;
        Assert.All(Read(provider, End + 20, 11), sample => Assert.Equal(0, sample));
        provider.Volume = 1;
        Assert.Equal(reference[^(80 * Bytes)..], Read(provider, 80, 37));
    }

    [Fact]
    public void OppositeFullScaleEndpointsStayMonotoneOnBothChannels()
    {
        using var sound = Source(Track, 32040, 0, 0, out var pcm);
        for (int i = 0; i < End; i++)
        {
            bool head = i < End / 2;
            BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(i * Bytes), head ? short.MinValue : short.MaxValue);
            BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(i * Bytes + 2), head ? short.MaxValue : short.MinValue);
        }
        using var stream = new NAudioSoundStream(sound, (long)pcm.Length, (long)Start * Bytes);
        stream.Position = pcm.Length - Bytes;
        byte[] output = Read(new ChannelVolumeProvider(stream), 66, 1);
        int left = short.MaxValue, right = short.MinValue;
        for (int i = 0; i < output.Length; i += Bytes)
        {
            int a = BinaryPrimitives.ReadInt16LittleEndian(output.AsSpan(i));
            int b = BinaryPrimitives.ReadInt16LittleEndian(output.AsSpan(i + 2));
            Assert.InRange(left - a, 0, 1536);
            Assert.InRange(b - right, 0, 1536);
            (left, right) = (a, b);
        }
        Assert.Equal((short.MinValue, short.MaxValue), ((short)left, (short)right));
    }

    [NativeCollectionTests.LocalAssets]
    public void NativeFortressAudioKeepsTheManifestCursorAndOnlySoftensTheLargeStep()
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_AUDIO")!;
        CheckFortressMusic(root);
    }

    internal static void CheckFortressMusic(string root)
    {
        var manifest = AudioAssetManifest.Load(Path.Combine(root, "X2", "Music", "manifest.json"));
        var factory = new NAudioWaveStreamFactory();
        foreach (int id in new[] { 0x29, 0x22 })
        {
            var entry = manifest.GetEntry(id);
            using var sound = new PrecachedSound($"Native/X2/Music/{id:X2}", entry.FilePath,
                factory.FromFile(entry.FilePath), entry);
            entry.ValidateContent(sound.Stream);
            var range = entry.GetByteRange(sound.Stream);
            using var source = new NAudioSoundStream(sound, range.Stop, range.Loop);
            source.Position = range.Stop - Bytes;
            int frames = entry.SampleRate / 10;
            byte[] raw = Read(source, frames + 1, 257);
            long expected = range.Loop + frames * Bytes;
            Assert.Equal(expected, source.Position);
            var provider = new ChannelVolumeProvider(source);
            foreach (int chunk in new[] { frames + 1, 1 })
            {
                source.Position = range.Stop - Bytes;
                byte[] output = Read(provider, frames + 1, chunk);
                Assert.Equal(expected, source.Position);
                if (id == 0x22)
                {
                    Assert.Equal(raw, output);
                    continue;
                }

                int tail = (1 + entry.SampleRate / 500) * Bytes;
                Assert.Equal(raw[..Bytes], output[..Bytes]);
                Assert.Equal(raw[tail..], output[tail..]);
                Assert.True(Step(raw, 1) >= 8192);
                Assert.Equal(0, Step(output, 1));
                Assert.True(Enumerable.Range(1, frames).Max(i => Step(output, i)) < Step(raw, 1));
            }
        }

        static int Step(byte[] b, int i)
        {
            int Delta(int p) => System.Math.Abs(BinaryPrimitives.ReadInt16LittleEndian(b.AsSpan(p)) -
                BinaryPrimitives.ReadInt16LittleEndian(b.AsSpan(p - Bytes)));
            return System.Math.Max(Delta(i * Bytes), Delta(i * Bytes + 2));
        }
    }
}
