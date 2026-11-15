namespace XSharp.Tools.Audio;

public static class WaveFile
{
    /// <summary>Portable signed PCM16 stereo RIFF/WAVE. No playback device or compression backend required.</summary>
    public static void Write(string path, int sampleRate, ReadOnlySpan<short> samples)
    {
        if (sampleRate is < 8000 or > 192000 || samples.Length % 2 != 0)
            throw new ArgumentException("Expected valid-rate interleaved stereo.");
        int bytes = checked(samples.Length * 2);
        using var writer = new BinaryWriter(File.Create(path));
        writer.Write("RIFF"u8);
        writer.Write(checked(36 + bytes));
        writer.Write("WAVEfmt "u8);
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)2);
        writer.Write(sampleRate);
        writer.Write(checked(sampleRate * 4));
        writer.Write((short)4);
        writer.Write((short)16);
        writer.Write("data"u8);
        writer.Write(bytes);
        foreach (short sample in samples)
            writer.Write(sample);
    }
    public static (int Start, int Length) AudibleRange(ReadOnlySpan<short> samples, int threshold = 4)
    {
        if (samples.Length % 2 != 0 || threshold is < 0 or > 32767)
            throw new ArgumentException("Invalid audio/threshold.");
        int first = 0, last = samples.Length / 2;
        while (first < last && Math.Abs((int)samples[first * 2]) <= threshold && Math.Abs((int)samples[first * 2 + 1]) <= threshold)
            first++;
        while (last > first && Math.Abs((int)samples[(last - 1) * 2]) <= threshold && Math.Abs((int)samples[(last - 1) * 2 + 1]) <= threshold)
            last--;
        return (first, last - first);
    }
}
