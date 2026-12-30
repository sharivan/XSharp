using System;
using XSharp.Serialization;

namespace XSharp.Engine.Sound;

/// <summary>
/// Stream for playback
/// </summary>
public class SoundStreamHelper : ISoundStream, ISerializable
{
    protected PrecachedSound source;
    protected bool ignoreUpdatesUntilPlayed;
    private readonly object sync = new();
    private long position;
    private long stopPoint;
    private long loopPoint = -1;
    private bool playing;
    private OutputSegment lastOutput;

    public bool IgnoreUpdatesUntilPlayed
    {
        get
        {
            lock (sync)
                return ignoreUpdatesUntilPlayed;
        }
    }

    public PrecachedSound Source
    {
        get => source;
        set => UpdateSource(value);
    }

    /// <summary>
    /// Length of the decoded PCM source.
    /// </summary>
    public long Length => source?.Stream.Length ?? 0;

    /// <summary>
    /// Channel-local PCM byte position; independent of other channels using the source.
    /// </summary>
    public long Position
    {
        get
        {
            lock (sync)
                return position;
        }
        set
        {
            lock (sync)
            {
                if (value < 0 || value > Length || value % (source?.Stream.BlockAlign ?? 1) != 0)
                    throw new ArgumentOutOfRangeException(nameof(value));
                lastOutput = null;
                position = value;
            }
        }
    }

    public long StopPoint
    {
        get
        {
            lock (sync)
                return stopPoint;
        }
        set
        {
            lock (sync)
            {
                long end = value == -1 ? Length : value;
                if (source != null)
                    ValidateRange(source.Stream, end, loopPoint);
                lastOutput = null;
                stopPoint = end;
            }
        }
    }

    public long LoopPoint
    {
        get
        {
            lock (sync)
                return loopPoint;
        }
        set
        {
            lock (sync)
            {
                if (source != null)
                    ValidateRange(source.Stream, stopPoint, value);
                lastOutput = null;
                loopPoint = value;
            }
        }
    }

    public bool Looping => LoopPoint >= 0;

    public bool Playing
    {
        get
        {
            lock (sync)
                return playing;
        }
        set
        {
            lock (sync)
                playing = value;
        }
    }

    public SoundStreamHelper()
    {
        Playing = false;
    }

    public SoundStreamHelper(PrecachedSound source, long stopPoint, long loopPoint)
    {
        UpdateSource(source, stopPoint, loopPoint);
        Playing = true;
    }

    public SoundStreamHelper(PrecachedSound source, double stopTime, double loopTime) : this(source, stopTime >= 0 ? ISoundStream.WaveStreamUtil.TimeToBytePosition(source.Stream, stopTime) : -1, loopTime >= 0 ? ISoundStream.WaveStreamUtil.TimeToBytePosition(source.Stream, loopTime) : -1) { }

    public SoundStreamHelper(PrecachedSound source, long loopPoint) : this(source, -1, loopPoint) { }

    public SoundStreamHelper(PrecachedSound source) : this(source, -1, -1) { }

    public int Read(byte[] buffer, int offset, int count) => Read(buffer, offset, count, null);

    public enum OutputBoundary { Start, Continue, Loop }

    /// <summary>Each call receives a contiguous PCM segment under the channel
    /// lock, after the shared reader is released. A seek, track change or raw
    /// read starts a new run, even when the byte position happens to match.</summary>
    public delegate void OutputSegment(PrecachedSound sound, long start, long end, long loop,
        OutputBoundary boundary, Span<byte> samples);

    public int Read(byte[] buffer, int offset, int count, OutputSegment process)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        if (offset > buffer.Length - count)
            throw new ArgumentException("Invalid audio buffer range.");
        lock (sync)
        {
            if (!playing || source == null || count == 0)
                return 0;
            int align = source.Stream.BlockAlign;
            count -= count % align;
            int total = 0;
            bool retried = false;
            while (total < count)
            {
                long end = System.Math.Min(stopPoint, Length);
                bool wrapped = position >= end;
                if (wrapped)
                {
                    if (loopPoint < 0)
                    {
                        Finish();
                        break;
                    }
                    ValidateRange(source.Stream, end, loopPoint);
                    position = loopPoint;
                }
                int wanted = (int) System.Math.Min(count - total, end - position);
                int read;
                // Each channel owns its position. Access to the shared immutable
                // PCM cache's cursor must remain atomic across channels.
                lock (source.Stream)
                {
                    source.Stream.Position = position;
                    read = source.Stream.Read(buffer, offset + total, wanted);
                }
                if (read < 0 || read > wanted || read % align != 0)
                    throw new InvalidOperationException("Invalid PCM read length.");
                if (read == 0)
                {
                    // Truncated/faulting readers must not busy-loop forever.
                    if (retried || loopPoint < 0)
                    {
                        Finish();
                        break;
                    }
                    position = loopPoint;
                    lastOutput = null;
                    retried = true;
                    continue;
                }
                retried = false;
                process?.Invoke(source, position, end, loopPoint,
                    !ReferenceEquals(lastOutput, process) ? OutputBoundary.Start :
                    wrapped ? OutputBoundary.Loop : OutputBoundary.Continue,
                    buffer.AsSpan(offset + total, read));
                lastOutput = process;
                position += read;
                total += read;
                if (position == end && loopPoint < 0)
                {
                    Finish();
                    break;
                }
            }
            return total;
        }
    }

    private void Finish()
    {
        lastOutput = null;
        playing = false;
        ignoreUpdatesUntilPlayed = false;
    }

    private static void ValidateRange(IWaveStream stream, long stop, long loop)
    {
        int align = stream.BlockAlign;
        if (align <= 0 || stop < 0 || stop > stream.Length || stop % align != 0 ||
            (loop != -1 && (loop < 0 || loop >= stop || loop % align != 0)))
            throw new ArgumentOutOfRangeException(nameof(loop), "Invalid decoded PCM playback range.");
    }

    public void Reset() => Position = 0;

    public void Play()
    {
        lock (sync)
            playing = source != null;
    }

    public void Stop()
    {
        lock (sync)
            Finish();
    }

    public void UpdateSource(PrecachedSound source, long stopPoint, long loopPoint, bool ignoreUpdatesUntilPlayed = false)
    {
        lock (sync)
        {
            if (this.ignoreUpdatesUntilPlayed && playing)
                return;
            ArgumentNullException.ThrowIfNull(source);
            long end = stopPoint >= 0 ? stopPoint : source.Stream.Length;
            ValidateRange(source.Stream, end, loopPoint);
            lastOutput = null;
            this.source = source;
            this.stopPoint = end;
            this.loopPoint = loopPoint;
            position = 0;
            this.ignoreUpdatesUntilPlayed = ignoreUpdatesUntilPlayed;
        }
    }

    public void UpdateSource(PrecachedSound source, long loopPoint, bool ignoreUpdatesUntilPlayed = false)
    {
        UpdateSource(source, -1, loopPoint, ignoreUpdatesUntilPlayed);
    }

    public void UpdateSource(PrecachedSound source, bool ignoreUpdatesUntilPlayed = false)
    {
        UpdateSource(source, -1, -1, ignoreUpdatesUntilPlayed);
    }

    public void UpdateSource(PrecachedSound source, double stopTime, double loopTime, bool ignoreUpdatesUntilPlayed = false)
    {
        UpdateSource(source, stopTime >= 0 ? ISoundStream.WaveStreamUtil.TimeToBytePosition(source.Stream, stopTime) : -1, loopTime >= 0 ? ISoundStream.WaveStreamUtil.TimeToBytePosition(source.Stream, loopTime) : -1, ignoreUpdatesUntilPlayed);
    }

    public void UpdateSource(PrecachedSound source, double loopTime, bool ignoreUpdatesUntilPlayed = false)
    {
        UpdateSource(source, -1, loopTime, ignoreUpdatesUntilPlayed);
    }

    public void Deserialize(ISerializer serializer)
    {
        lock (sync)
        {
            string path = serializer.ReadString();
            var restored = path == null ? null : BaseEngine.Engine.GetSoundForStatePath(path);
            long restoredPosition = path == null ? 0 : serializer.ReadLong();
            bool restoredGuard = serializer.ReadBool();
            long restoredStop = serializer.ReadLong();
            long restoredLoop = serializer.ReadLong();
            bool restoredPlaying = serializer.ReadBool();
            if (restored != null)
            {
                if (restoredStop == -1)
                    restoredStop = restored.Stream.Length;
                ValidateRange(restored.Stream, restoredStop, restoredLoop);
                if (restoredPosition < 0 || restoredPosition > restored.Stream.Length ||
                    restoredPosition % restored.Stream.BlockAlign != 0)
                    throw new System.IO.InvalidDataException("Invalid saved audio position.");
            }
            lastOutput = null;
            source = restored;
            position = restoredPosition;
            stopPoint = restoredStop;
            loopPoint = restoredLoop;
            playing = restoredPlaying && restored != null;
            ignoreUpdatesUntilPlayed = restoredGuard && playing;
        }
    }

    public void Serialize(ISerializer serializer)
    {
        lock (sync)
        {
            serializer.WriteString(source?.RelativePath);
            if (source != null)
                serializer.WriteLong(position);
            serializer.WriteBool(ignoreUpdatesUntilPlayed);
            serializer.WriteLong(stopPoint);
            serializer.WriteLong(loopPoint);
            serializer.WriteBool(playing);
        }
    }

    public void Dispose()
    {
        // The engine owns cached audio; disposing a channel must not dispose it.
        Stop();
    }
}
