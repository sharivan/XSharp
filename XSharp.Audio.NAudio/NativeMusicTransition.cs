using System.Buffers.Binary;
using NAudio.Wave;

namespace XSharp.Engine.Sound;

/// <summary>Output-only de-clicking for the verified X2 fortress loop. Its
/// sequence boundary does not repeat the state of the S-DSP. Keep the intro,
/// the shared PCM, the manifest coordinates and the saved cursor unchanged.</summary>
internal sealed class NativeMusicTransition
{
    private const int Stride = 2 * sizeof(short);
    private const int LargeStep = 1 << 13; // A quarter of signed PCM16 full scale.

    private bool haveTail;
    private short left, right;
    private int frame, length;

    public void Process(PrecachedSound sound, long start, long end, long loop,
        SoundStreamHelper.OutputBoundary boundary, Span<byte> samples)
    {
        if (boundary == SoundStreamHelper.OutputBoundary.Start)
        {
            haveTail = false;
            length = 0;
        }
        else if (haveTail && boundary == SoundStreamHelper.OutputBoundary.Loop)
        {
            haveTail = false;
            // Blending from the actual decoded tail also covers MP3, whose
            // endpoints differ from the lossless source. Never seek the decoder.
            int dl = System.Math.Abs(left - BinaryPrimitives.ReadInt16LittleEndian(samples));
            int dr = System.Math.Abs(right - BinaryPrimitives.ReadInt16LittleEndian(samples[2..]));
            frame = 0;
            length = System.Math.Max(dl, dr) >= LargeStep ? sound.Metadata.SampleRate / 500 : 0;
        }

        // Two milliseconds of smoothstep, one pair of weights per stereo frame.
        // A convex blend cannot clip even at the two opposite PCM extremes.
        for (int i = 0; frame < length && i < samples.Length; i += Stride, frame++)
        {
            double t = (double)frame / length;
            double gain = t * t * (3 - 2 * t);
            Blend(samples[i..], left, gain);
            Blend(samples[(i + 2)..], right, gain);
        }

        if (start + samples.Length != end || loop < 0 ||
            sound.Metadata is not { Id: 0x29, Loop: { } range } cue ||
            !sound.Names.Contains("Native/X2/Music/29") ||
            range.EndFrameExclusive - range.StartFrame <= cue.SampleRate / 500 ||
            range.StartFrame * Stride != loop || range.EndFrameExclusive * Stride != end ||
            sound.Stream is not NAudioWaveStream { WaveFormat: { Encoding: WaveFormatEncoding.Pcm,
                Channels: 2, BitsPerSample: 16, BlockAlign: Stride } })
            return;

        left = BinaryPrimitives.ReadInt16LittleEndian(samples[^Stride..]);
        right = BinaryPrimitives.ReadInt16LittleEndian(samples[^2..]);
        haveTail = true;
    }

    private static void Blend(Span<byte> data, short tail, double gain)
    {
        int delta = BinaryPrimitives.ReadInt16LittleEndian(data) - tail;
        BinaryPrimitives.WriteInt16LittleEndian(data, (short)System.Math.Round(tail + delta * gain));
    }
}
