using NAudio.Wave;
using NLayer;

namespace XSharp.Engine.Sound;

/// <summary>Decodes once into a seekable PCM cache: loop seeks never revisit a codec keyframe.</summary>
public class NAudioWaveStreamFactory : WaveStreamFactory
{
    public override IWaveStream FromStream(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        string temporary = Path.Combine(Path.GetTempPath(), "XSharp.Audio-" + Guid.NewGuid().ToString("N") + ".encoded");
        try
        {
            using (var file = File.Create(temporary))
                stream.CopyTo(file);
            return FromFile(temporary);
        }
        finally { File.Delete(temporary); }
    }

    public override IWaveStream FromFile(string path)
    {
        using var header = File.OpenRead(path);
        Span<byte> magic = stackalloc byte[4];
        if (header.Read(magic) != 4)
            throw new InvalidDataException("Truncated audio file.");
        using var cache = new PcmCache();
        WaveFormat format;
        if (magic.SequenceEqual("RIFF"u8))
        {
            using var reader = new WaveFileReader(path);
            format = reader.WaveFormat;
            if (format.Encoding is not (WaveFormatEncoding.Pcm or WaveFormatEncoding.IeeeFloat))
                throw new NotSupportedException("WAV playback requires PCM or IEEE float samples.");
            CopyDecoded(reader, cache);
        }
        else if (magic.SequenceEqual("fLaC"u8))
        {
            // Windows FLAC decoding preserves the native rate. Read to actual EOF;
            // MediaFoundationReader.Length is a duration estimate and can be wrong.
            using var reader = new MediaFoundationReader(path);
            format = reader.WaveFormat;
            CopyDecoded(reader, cache);
        }
        else if (magic[..3].SequenceEqual("ID3"u8) || (magic[0] == 0xff && (magic[1] & 0xe0) == 0xe0))
        {
            // MpegFile honors LAME encoder delay/padding. The old MF decoder left
            // leading samples in extracted MP3s, shifting every manifest loop.
            using var reader = new MpegFile(path);
            // Preserve the PCM16 byte layout used by existing MP3 save-state
            // positions. NLayer internally decodes float; cache quantized PCM16.
            format = new WaveFormat(reader.SampleRate, 16, reader.Channels);
            var gapless = FfmpegMp3Gapless.Read(path);
            int decodedAlign = reader.Channels * sizeof(float);
            long skip = (gapless?.SkipFrames ?? 0) * decodedAlign;
            long remaining = gapless == null ? long.MaxValue : gapless.AudioFrames * decodedAlign;
            byte[] buffer = new byte[65536];
            byte[] pcm16 = new byte[buffer.Length / 2];
            int count;
            while (remaining > 0 && (count = reader.ReadSamples(buffer, 0, buffer.Length)) > 0)
            {
                int offset = (int) System.Math.Min(skip, count);
                skip -= offset;
                int take = (int) System.Math.Min(count - offset, remaining);
                int samples = take / sizeof(float);
                for (int i = 0; i < samples; i++)
                {
                    float sample = BitConverter.ToSingle(buffer, offset + i * sizeof(float));
                    int value = (int) System.Math.Clamp(System.Math.Round(sample * 32768.0), short.MinValue, short.MaxValue);
                    System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(pcm16.AsSpan(i * 2, 2), (short) value);
                }
                cache.Write(pcm16, samples * sizeof(short));
                remaining -= take;
            }
            if (gapless != null && remaining != 0)
                throw new InvalidDataException("Truncated gapless MP3.");
        }
        else
            throw new NotSupportedException("Supported audio files are PCM WAV, FLAC and MP3.");
        return new NAudioWaveStream(new RawSourceWaveStream(cache.Detach(format.BlockAlign), format));
    }

    private static void CopyDecoded(WaveStream reader, PcmCache cache)
    {
        byte[] buffer = new byte[65536 - 65536 % reader.WaveFormat.BlockAlign];
        int count;
        while ((count = reader.Read(buffer, 0, buffer.Length)) > 0)
            cache.Write(buffer, count);
    }

    public override long TimeToBytePosition(IWaveStream stream, double time)
    {
        if (!double.IsFinite(time) || time < 0)
            throw new ArgumentOutOfRangeException(nameof(time));
        long frames = checked((long) (time * stream.SampleRate));
        return checked(frames * stream.BlockAlign);
    }

    // Keep small effects in RAM; long songs spill into an automatically deleted
    // PCM file. The engine owns this cache until its PrecachedSound is disposed.
    private sealed class PcmCache : IDisposable
    {
        private const int MemoryLimit = 8 * 1024 * 1024;
        private Stream stream = new MemoryStream();
        public void Write(byte[] buffer, int count, int offset = 0)
        {
            if (stream is MemoryStream && stream.Length + count > MemoryLimit)
            {
                string file = Path.Combine(Path.GetTempPath(), "XSharp.Audio-" + Guid.NewGuid().ToString("N") + ".pcm");
                var disk = new FileStream(file, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.Read,
                    65536, FileOptions.DeleteOnClose | FileOptions.RandomAccess);
                try
                {
                    stream.Position = 0;
                    stream.CopyTo(disk);
                }
                catch { disk.Dispose(); throw; }
                stream.Dispose();
                stream = disk;
            }
            stream.Write(buffer, offset, count);
        }
        public Stream Detach(int blockAlign)
        {
            if (stream.Length == 0 || stream.Length % blockAlign != 0)
                throw new InvalidDataException("Decoder returned empty or incomplete PCM frames.");
            stream.Position = 0;
            var result = stream;
            stream = null;
            return result;
        }
        public void Dispose()
        {
            stream?.Dispose();
        }
    }
}
