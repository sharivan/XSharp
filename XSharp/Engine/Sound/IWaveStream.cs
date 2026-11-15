using System;

namespace XSharp.Engine.Sound;

public interface IWaveStream : IDisposable
{
    /// <summary>Decoded PCM frame size and rate; encoded file bytes are never loop coordinates.</summary>
    public int SampleRate => 0;
    public int BlockAlign => 1;

    public long Position
    {
        get;
        set;
    }

    public long Length
    {
        get;
    }

    public int Read(byte[] buffer, int offset, int count);
}
