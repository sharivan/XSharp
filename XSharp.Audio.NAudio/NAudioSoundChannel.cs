using NAudio.Wave;

namespace XSharp.Engine.Sound;

public class NAudioSoundChannel : SoundChannel
{
    private readonly QueuedAudioOutput queued;
    private IWavePlayer player;
    private readonly Func<IWavePlayer> createOutput;
    private ISoundStream outputStream;
    private WaveFormat outputFormat;
    private TaskCompletionSource<bool> playbackStopped;
    private Exception lastPlaybackException;
    private bool disposed;
    private float volume;
    private float playbackGain = 1;
    private ChannelVolumeProvider volumeProvider;
    private bool muted;
    private bool consoleMuted;
    private float masterVolume = 1;
    private float transitionGain = 1;
    private float cueGain = 1;
    public override float CueGain
    {
        get { lock (playbackControl) return cueGain; }
        set
        {
            if (!float.IsFinite(value) || value is < 0 or > 1)
                throw new ArgumentOutOfRangeException(nameof(value));
            lock (playbackControl)
            {
                cueGain = value;
                if (volumeProvider != null) volumeProvider.Volume = EffectiveVolume(volume);
            }
        }
    }
    public override float TransitionGain
    {
        get
        {
            lock (playbackControl)
                return transitionGain;
        }
        set
        {
            if (!float.IsFinite(value) || value < 0 || value > 1)
                throw new ArgumentOutOfRangeException(nameof(value));
            lock (playbackControl)
            {
                transitionGain = value;
                if (volumeProvider != null)
                    volumeProvider.Volume = EffectiveVolume(volume);
            }
        }
    }
    public override float MasterVolume
    {
        get
        {
            lock (playbackControl)
                return masterVolume;
        }
        set
        {
            if (!float.IsFinite(value) || value < 0 || value > 1)
                throw new ArgumentOutOfRangeException(nameof(value));
            lock (playbackControl)
            {
                masterVolume = value;
                if (volumeProvider != null)
                    volumeProvider.Volume = EffectiveVolume(volume);
            }
        }
    }
    public override bool ConsoleMuted
    {
        get
        {
            lock (playbackControl)
                return consoleMuted;
        }
        set
        {
            lock (playbackControl)
            {
                consoleMuted = value;
                if (volumeProvider != null)
                    volumeProvider.Volume = EffectiveVolume(volume);
            }
        }
    }
    /// <summary>Output-only host policy. Playback, decoding, logical volume and saved cursors continue unchanged.</summary>
    public bool Muted
    {
        get
        {
            lock (playbackControl)
                return muted;
        }
        set
        {
            lock (playbackControl)
            {
                muted = value;
                if (volumeProvider != null)
                    volumeProvider.Volume = EffectiveVolume(volume);
            }
        }
    }
    public float OutputVolume
    {
        get
        {
            lock (playbackControl)
                return EffectiveVolume(volume);
        }
    }

    /// <summary>Last asynchronous output failure, if any, for diagnostics.</summary>
    public Exception LastPlaybackException => queued?.LastException ?? Volatile.Read(ref lastPlaybackException);

    /// <summary>Completion of the latest device run, after queued buffers drain or an explicit stop.</summary>
    public Task PlaybackCompletion
    {
        get
        {
            lock (playbackControl)
                return queued?.Completion ?? playbackStopped?.Task ?? Task.CompletedTask;
        }
    }

    public override bool OutputPending => queued?.Pending ?? !PlaybackCompletion.IsCompleted;

    public override float Volume
    {
        get
        {
            lock (playbackControl)
                return volume;
        }
        set
        {
            if (!float.IsFinite(value) || value < 0 || value > 1)
                throw new ArgumentOutOfRangeException(nameof(value));
            lock (playbackControl)
            {
                volume = value;
                if (volumeProvider != null)
                    volumeProvider.Volume = EffectiveVolume(value);
            }
        }
    }

    public override float PlaybackGain
    {
        get
        {
            lock (playbackControl)
                return playbackGain;
        }
        protected set
        {
            lock (playbackControl)
            {
                if (playbackGain == value)
                    return;
                playbackGain = value;
                if (volumeProvider != null)
                    volumeProvider.Volume = EffectiveVolume(volume);
            }
        }
    }

    private float EffectiveVolume(float baseVolume)
    {
        // Cue attenuation follows the existing normalized/clamped mix so50%
        // remains a real reduction even for a source amplified above unity.
        return muted || consoleMuted ? 0 : System.Math.Clamp(baseVolume * playbackGain * masterVolume * transitionGain, 0, 1) * cueGain;
    }

    public NAudioSoundChannel(float volume = 1) : this(() => new WaveOutEvent(), volume, queueDeviceOperations: true) { }

    /// <summary>The factory must create a fresh output instance. It runs without a UI synchronization context.</summary>
    public NAudioSoundChannel(Func<IWavePlayer> createOutput, float volume = 1)
        : this(createOutput, volume, queueDeviceOperations: false) { }

    /// <summary>Queue device work for game playback. Injected drivers can retain synchronous control.</summary>
    public NAudioSoundChannel(Func<IWavePlayer> createOutput, float volume, bool queueDeviceOperations) : base(volume)
    {
        if (!float.IsFinite(volume) || volume < 0 || volume > 1)
            throw new ArgumentOutOfRangeException(nameof(volume));
        this.volume = volume;
        this.createOutput = createOutput ?? throw new ArgumentNullException(nameof(createOutput));
        if (queueDeviceOperations)
            queued = new QueuedAudioOutput(CreateOutput, Stream);
        else
            player = CreateOutput();
    }

    private IWavePlayer CreateOutput()
    {
        // WaveOutEvent posts PlaybackStopped to the context captured in its
        // constructor. StopPlayer must be able to join from the game/UI thread
        // without waiting for that same thread to pump a posted notification.
        var context = SynchronizationContext.Current;
        IWavePlayer output;
        try
        {
            SynchronizationContext.SetSynchronizationContext(null);
            output = createOutput();
        }
        finally { SynchronizationContext.SetSynchronizationContext(context); }
        output.Volume = 1; // Some WaveOut drivers share device volume across handles.
        if (queued == null) output.PlaybackStopped += OnOutputStopped;
        return output;
    }

    private void OnOutputStopped(object sender, StoppedEventArgs args)
    {
        Volatile.Write(ref lastPlaybackException, args.Exception);
        // No playbackControl lock here: the controlling thread can be joining
        // this worker while holding it. Completion is the callback's last action.
        Volatile.Read(ref playbackStopped)?.TrySetResult(true);
    }

    protected override ISoundStream CreateSoundStream()
    {
        return new NAudioSoundStream();
    }

    public override void Dispose()
    {
        lock (playbackControl)
        {
            if (disposed)
                return;
            if (queued != null)
                queued.Dispose();
            else
            {
                StopPlayer();
                player.PlaybackStopped -= OnOutputStopped;
                player.Dispose();
            }
            base.Dispose();
            disposed = true;
        }
    }

    protected override void Init(ISoundStream stream)
    {
        outputStream = stream;
        outputFormat = ((NAudioSoundStream) stream).WaveFormat;
        volumeProvider = new ChannelVolumeProvider((NAudioSoundStream) stream) { Volume = EffectiveVolume(volume) };
        if (queued == null) player.Init(volumeProvider);
    }

    protected override void Play()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (queued != null)
        {
            queued.Play(volumeProvider);
            return;
        }
        var format = ((NAudioSoundStream) outputStream).WaveFormat;
        if (!format.Equals(outputFormat))
        {
            WaitForStoppedWorker();
            player.PlaybackStopped -= OnOutputStopped;
            player.Dispose();
            player = CreateOutput();
            volumeProvider = new ChannelVolumeProvider((NAudioSoundStream) outputStream) { Volume = EffectiveVolume(volume) };
            player.Init(volumeProvider);
            outputFormat = format;
        }
        if (player.PlaybackState == PlaybackState.Stopped)
        {
            // State becomes Stopped before WaveOutEvent's worker finally block
            // finishes. Reusing the device earlier lets that old worker stop a
            // newer playback or consume its PCM buffers.
            WaitForStoppedWorker();
            playbackStopped = new(TaskCreationOptions.RunContinuationsAsynchronously);
            Volatile.Write(ref lastPlaybackException, null);
            try
            {
                player.Play();
            }
            catch { playbackStopped.TrySetResult(true); throw; }
        }
        else
            player.Play();
    }

    private void WaitForStoppedWorker()
    {
        if (playbackStopped != null && !playbackStopped.Task.Wait(TimeSpan.FromSeconds(5)))
            throw new TimeoutException("The audio output worker did not finish stopping; refusing an unsafe restart.");
    }

    public override void StopPlayer()
    {
        lock (playbackControl)
        {
            if (disposed)
                return;
            if (queued != null)
                queued.Stop();
            else
            {
                player.Stop();
                WaitForStoppedWorker();
            }
        }
    }
}
