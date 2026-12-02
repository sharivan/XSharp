using NAudio.Wave;

namespace XSharp.Engine.Sound;

public class NAudioWaveStream(WaveStream stream) : WaveStream, IWaveStream
{
    private WaveStream stream = stream;

    public override long Position
    {
        get => stream.Position;
        set => stream.Position = value;
    }

    public override long Length => stream.Length;

    public override WaveFormat WaveFormat => stream.WaveFormat;

    public int SampleRate => WaveFormat.SampleRate;
    public override int BlockAlign => WaveFormat.BlockAlign;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            stream?.Dispose();
        base.Dispose(disposing);
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        return stream.Read(buffer, offset, count);
    }
}
