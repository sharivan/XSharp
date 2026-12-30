using NAudio.Wave;
using System.Buffers.Binary;

namespace XSharp.Engine.Sound;

/// <summary>Per-stream output attenuation. Shared decoded PCM and its loop/seek coordinates stay untouched.
/// WaveOut device volume is shared by some drivers and cannot implement independent channels.</summary>
public sealed class ChannelVolumeProvider(IWaveProvider source) : IWaveProvider
{
    private float volume = 1;
    public WaveFormat WaveFormat => source.WaveFormat;
    public float Volume
    {
        get => Volatile.Read(ref volume);
        set
        {
            if (!float.IsFinite(value) || value < 0 || value > 1)
                throw new ArgumentOutOfRangeException(nameof(value));
            Volatile.Write(ref volume, value);
        }
    }
    public int Read(byte[] buffer, int offset, int count)
    {
        int read = source is NAudioSoundStream channel
            ? channel.ReadForOutput(buffer, offset, count)
            : source.Read(buffer, offset, count);
        float gain = Volume;
        if (gain == 1 || read == 0)
            return read;
        var data = buffer.AsSpan(offset, read);
        var format = WaveFormat;
        int bits = format.BitsPerSample;
        if (gain == 0)
        {
            data.Fill(format.Encoding == WaveFormatEncoding.Pcm && bits == 8 ? (byte) 128 : (byte) 0);
            return read;
        }
        int size = bits / 8;
        if (size == 0 || read % size != 0)
            throw new InvalidDataException("Incomplete PCM sample.");
        for (int i = 0; i < read; i += size)
        {
            var sample = data[i..];
            if (format.Encoding == WaveFormatEncoding.IeeeFloat)
            {
                if (bits == 32)
                    BinaryPrimitives.WriteSingleLittleEndian(sample, BinaryPrimitives.ReadSingleLittleEndian(sample) * gain);
                else if (bits == 64)
                    BinaryPrimitives.WriteDoubleLittleEndian(sample, BinaryPrimitives.ReadDoubleLittleEndian(sample) * gain);
                else
                    throw new NotSupportedException("Unsupported float PCM format.");
            }
            else if (format.Encoding == WaveFormatEncoding.Pcm)
            {
                switch (bits)
                {
                    case 8:
                        sample[0] = (byte) (System.Math.Round((sample[0] - 128) * (double) gain) + 128);
                        break;
                    case 16:
                        BinaryPrimitives.WriteInt16LittleEndian(sample, (short) System.Math.Round(BinaryPrimitives.ReadInt16LittleEndian(sample) * (double) gain));
                        break;
                    case 24:
                        int value = sample[0] | sample[1] << 8 | sample[2] << 16;
                        if ((value & 0x800000) != 0)
                            value |= unchecked((int) 0xFF000000);
                        int scaled = (int) System.Math.Round(value * (double) gain);
                        sample[0] = (byte) scaled;
                        sample[1] = (byte) (scaled >> 8);
                        sample[2] = (byte) (scaled >> 16);
                        break;
                    case 32:
                        BinaryPrimitives.WriteInt32LittleEndian(sample, (int) System.Math.Round(BinaryPrimitives.ReadInt32LittleEndian(sample) * (double) gain));
                        break;
                    default:
                        throw new NotSupportedException("Unsupported integer PCM format.");
                }
            }
            else
                throw new NotSupportedException("Unsupported PCM encoding.");
        }
        return read;
    }
}
