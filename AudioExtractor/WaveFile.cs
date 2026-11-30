namespace XSharp.Tools.Audio;

public static class WaveFile
{
    /// <summary>Portable signed PCM16 stereo RIFF/WAVE. No playback device or compression backend required.</summary>
    public static void Write(string path, int sampleRate, ReadOnlySpan<short> samples, AudioLoop? loop = null)
    {
        if (sampleRate is < 8000 or > 192000 || samples.Length % 2 != 0)
            throw new ArgumentException("Expected valid-rate interleaved stereo.");
        int bytes = checked(samples.Length * 2);
        if (loop != null && (loop.StartFrame < 0 || loop.EndFrameExclusive <= loop.StartFrame || loop.EndFrameExclusive > samples.Length / 2))
            throw new ArgumentException("Invalid exclusive loop bounds.");
        using var writer = new BinaryWriter(File.Create(path));
        writer.Write("RIFF"u8);
        writer.Write(checked(36 + bytes + (loop == null ? 0 : 68)));
        writer.Write("WAVEfmt "u8);
        writer.Write(16);
        writer.Write((short) 1);
        writer.Write((short) 2);
        writer.Write(sampleRate);
        writer.Write(checked(sampleRate * 4));
        writer.Write((short) 4);
        writer.Write((short) 16);
        writer.Write("data"u8);
        writer.Write(bytes);
        foreach (short sample in samples)
            writer.Write(sample);
        if (loop != null)
        {
            writer.Write("smpl"u8);
            writer.Write(60);
            writer.Write(0);
            writer.Write(0);
            writer.Write((int) Math.Round(1e9 / sampleRate));
            writer.Write(60);
            writer.Write(0);
            writer.Write(0);
            writer.Write(0);
            writer.Write(1);
            writer.Write(0);
            writer.Write(0);
            writer.Write(0);
            writer.Write(checked((int) loop.StartFrame));
            writer.Write(checked((int) loop.EndFrameExclusive - 1));
            writer.Write(0);
            writer.Write(0);
        }
    }
    public static (int Start, int Length) AudibleRange(ReadOnlySpan<short> samples, int threshold = 4)
    {
        if (samples.Length % 2 != 0 || threshold is < 0 or > 32767)
            throw new ArgumentException("Invalid audio/threshold.");
        int first = 0, last = samples.Length / 2;
        while (first < last && Math.Abs((int) samples[first * 2]) <= threshold && Math.Abs((int) samples[first * 2 + 1]) <= threshold)
            first++;
        while (last > first && Math.Abs((int) samples[(last - 1) * 2]) <= threshold && Math.Abs((int) samples[(last - 1) * 2 + 1]) <= threshold)
            last--;
        return (first, last - first);
    }
}
