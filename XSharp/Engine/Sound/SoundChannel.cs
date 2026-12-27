using System;

using XSharp.Serialization;

namespace XSharp.Engine.Sound;

public abstract class SoundChannel : IDisposable, ISerializable
{
    internal string name;
    protected readonly object playbackControl = new();

    public int Index
    {
        get;
        internal set;
    }

    public string Name
    {
        get => name;
        set => BaseEngine.Engine.UpdateSoundChannelName(this, value);
    }

    public ISoundStream Stream
    {
        get;
    }

    public bool Initialized
    {
        get;
        private set;
    }

    public abstract float Volume
    {
        get;
        set;
    }

    /// <summary>Source-category gain, separate from the channel/user volume. Backends apply it to output only.</summary>
    public virtual float PlaybackGain { get; protected set; } = 1;
    /// <summary>Host master mix policy; separate from per-channel volume and save cursors.</summary>
    public virtual float MasterVolume { get; set; } = 1;
    /// <summary>Presentation-only transition gain, independent of user/channel volume and source gain.</summary>
    public virtual float TransitionGain { get; set; } = 1;
    /// <summary>Per-playback presentation gain. Replaced cues always start at1;
    /// category/user/transition gains remain independent.</summary>
    public virtual float CueGain { get; set; } = 1;
    public long PlaybackRevision { get; private set; }
    public virtual bool ConsoleMuted
    {
        get; set;
    }

    public float SavedVolume
    {
        get;
        set;
    } = -1;

    public bool Playing => Stream.Playing;

    public virtual bool OutputPending => Playing;

    protected SoundChannel(float volume = 1)
    {
        Stream = CreateSoundStream();

        Initialized = false;
    }

    protected abstract ISoundStream CreateSoundStream();

    public virtual void Dispose()
    {
        Stream.Dispose();

        Initialized = false;

        GC.SuppressFinalize(this);
    }

    protected abstract void Init(ISoundStream stream);

    protected abstract void Play();

    public void Play(PrecachedSound sound, double stopTime, double loopTime, bool ignoreUpdatesUntilPlayed = false)
        => PlayWithCueGain(sound, 1, stopTime, loopTime, ignoreUpdatesUntilPlayed);

    /// <summary>Apply an initial per-cue gain before the first device buffer.
    /// Existing Play overloads retain their ABI and reset this modifier to1.</summary>
    public void PlayWithCueGain(PrecachedSound sound, float gain, double stopTime = -1,
        double loopTime = -1, bool ignoreUpdatesUntilPlayed = false)
    {
        if (!float.IsFinite(gain) || gain is < 0 or > 1) throw new ArgumentOutOfRangeException(nameof(gain));
        lock (playbackControl)
        {
            if (Stream.Playing && Stream.IgnoreUpdatesUntilPlayed)
                return;

            // Stop the device before changing the provider's source or format.
            StopPlayer();
            PlaybackRevision++;
            CueGain = gain;
            PlaybackGain = BaseEngine.Engine?.GetSoundPlaybackGain(sound.RelativePath) ?? 1;
            if (stopTime < 0 && loopTime < 0 && sound.Metadata != null)
            {
                var range = sound.Metadata.GetByteRange(sound.Stream);
                Stream.UpdateSource(sound, range.Stop, range.Loop, ignoreUpdatesUntilPlayed);
            }
            else
                Stream.UpdateSource(sound, stopTime, loopTime, ignoreUpdatesUntilPlayed);

            if (!Stream.Playing)
            {
                Stream.Play();
            }

            if (!Initialized)
            {
                Init(Stream);
                Initialized = true;
            }

            Play();
        }
    }

    public void Play(PrecachedSound sound, double loopTime, bool ignoreUpdatesUntilFinished = false)
    {
        Play(sound, -1, loopTime, ignoreUpdatesUntilFinished);
    }

    public void Play(PrecachedSound sound, bool ignoreUpdatesUntilFinished = false)
    {
        Play(sound, -1, -1, ignoreUpdatesUntilFinished);
    }

    public void ClearSoundLoopPoint(bool clearStopPoint = false)
    {
        Stream.LoopPoint = -1;
        if (clearStopPoint)
            Stream.StopPoint = -1;
    }

    public void ClearSoundStopPoint()
    {
        Stream.StopPoint = -1;
    }

    public void StopStream()
    {
        lock (playbackControl)
        {
            Stream.Stop();
        }
    }

    public abstract void StopPlayer();

    public void Stop()
    {
        lock (playbackControl)
        {
            StopStream();
            StopPlayer();
        }
    }

    public bool IsPlaying(PrecachedSound sound)
    {
        return Stream.Playing && Stream.Source == sound;
    }

    public void Deserialize(ISerializer serializer) => Deserialize(serializer, null);

    internal void Deserialize(ISerializer serializer, Func<ISoundStream, bool> suppressPlayback)
    {
        lock (playbackControl)
        {
            StopPlayer();
            Stream.Deserialize(serializer);
            PlaybackRevision++;
            CueGain = 1;
            PlaybackGain = BaseEngine.Engine?.GetSoundPlaybackGain(Stream.Source?.RelativePath) ?? 1;
            Volume = serializer.ReadFloat();
            SavedVolume = serializer.ReadFloat();

            if (Stream.Playing)
            {
                // Validate and consume the entire record before suppressing a
                // retired loop. No samples may reach the output device first.
                if (suppressPlayback?.Invoke(Stream) == true)
                {
                    Stream.Stop();
                    return;
                }

                if (!Initialized)
                {
                    Init(Stream);
                    Initialized = true;
                }

                Play();
            }
        }
    }

    public void Serialize(ISerializer serializer)
    {
        lock (playbackControl)
        {
            Stream.Serialize(serializer);
            serializer.WriteFloat(Volume);
            serializer.WriteFloat(SavedVolume);
        }
    }

    public void SaveVolume()
    {
        SavedVolume = Volume;
    }

    public void RestoreVolume()
    {
        if (SavedVolume >= 0)
        {
            Volume = SavedVolume;
            SavedVolume = -1;
        }
    }
}
