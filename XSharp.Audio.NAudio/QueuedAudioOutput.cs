using NAudio.Wave;

namespace XSharp.Engine.Sound;

/// <summary>Serializes device transitions while the game owns the logical stream.</summary>
internal sealed class QueuedAudioOutput(Func<IWavePlayer> createOutput, ISoundStream stream) : IDisposable
{
    private sealed class Run(ChannelVolumeProvider provider)
    {
        public readonly ChannelVolumeProvider Provider = provider;
        public readonly WaveFormat Format = provider.WaveFormat;
        public readonly TaskCompletionSource Cancel = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public readonly TaskCompletionSource Complete = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    // A device retains this reader across restarts. Its format is immutable even
    // while the game prepares the next cue at a different rate.
    private sealed class Reader(QueuedAudioOutput owner, WaveFormat format) : IWaveProvider
    {
        public WaveFormat WaveFormat { get; } = format;

        public int Read(byte[] buffer, int offset, int count)
        {
            lock (owner.gate)
                return owner.reader == this && owner.active is { } run
                    ? run.Provider.Read(buffer, offset, count) : 0;
        }
    }

    private readonly object gate = new();
    private Run active;
    private Run pending;
    private Task worker = Task.CompletedTask;
    private bool running;
    private IWavePlayer player;
    private volatile Reader reader;
    private Exception stoppingFailure;
    private Exception failure;

    public Task Completion { get; private set; } = Task.CompletedTask;
    public Exception LastException => Volatile.Read(ref failure);
    public bool Pending
    {
        get { lock (gate) return active != null || pending != null; }
    }

    // Called under playbackControl after Stop has detached any previous run.
    public void Play(ChannelVolumeProvider provider)
    {
        lock (gate)
        {
            if (stoppingFailure != null)
            {
                stream.Stop();
                throw new InvalidOperationException("Previous device worker is still stopping.", stoppingFailure);
            }
            pending = new Run(provider);
            Completion = pending.Complete.Task;
            Volatile.Write(ref failure, null);
            if (running) return;
            running = true;
            worker = Task.Run(ProcessAsync);
        }
    }

    public void Stop()
    {
        lock (gate)
        {
            // No old Read can observe the next source after this returns.
            // A superseded pending cue never reached a device.
            pending?.Complete.TrySetResult();
            pending = null;
            active?.Cancel.TrySetResult();
            active = null;
        }
    }

    private async Task ProcessAsync()
    {
        while (true)
        {
            Run run;
            lock (gate)
            {
                if (pending == null)
                {
                    running = false;
                    return;
                }
                active = run = pending;
                pending = null;
            }

            Exception error = null;
            try
            {
                PrepareDevice(run.Format);
                if (!run.Cancel.Task.IsCompleted)
                    error = await PlayUntilStoppedAsync(run).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                error = ex;
            }
            lock (gate)
            {
                if (active == run)
                {
                    active = null;
                    if (error != null) stream.Stop();
                }
                if (Completion == run.Complete.Task && error != null)
                    Volatile.Write(ref failure, error);
                run.Complete.TrySetResult();
            }
        }
    }

    private void PrepareDevice(WaveFormat format)
    {
        if (reader != null && reader.WaveFormat.Equals(format)) return;
        reader = null;
        player?.Dispose();
        player = null;
        var next = createOutput();
        var input = new Reader(this, format);
        try
        {
            next.Init(input);
        }
        catch
        {
            next.Dispose();
            throw;
        }
        player = next;
        reader = input;
    }

    private async Task<Exception> PlayUntilStoppedAsync(Run run)
    {
        var stopped = new TaskCompletionSource<Exception>(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnStopped(object sender, StoppedEventArgs args) => stopped.TrySetResult(args.Exception);
        player.PlaybackStopped += OnStopped;
        try
        {
            player.Play();
            await Task.WhenAny(stopped.Task, run.Cancel.Task).ConfigureAwait(false);
            if (stopped.Task.IsCompleted) return await stopped.Task.ConfigureAwait(false);
            try
            {
                player.Stop();
                // Stopped alone does not guarantee the last worker exited.
                return await stopped.Task.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                // Reject reuse while the driver still owns the old buffers.
                lock (gate)
                {
                    stoppingFailure = ex;
                    Volatile.Write(ref failure, ex);
                    if (pending != null)
                    {
                        stream.Stop();
                        pending.Complete.TrySetResult();
                        pending = null;
                    }
                }
                await stopped.Task.ConfigureAwait(false);
                lock (gate) stoppingFailure = null;
                return ex;
            }
        }
        finally
        {
            player.PlaybackStopped -= OnStopped;
        }
    }

    public void Dispose()
    {
        Stop();
        if (!worker.Wait(TimeSpan.FromSeconds(5)))
            throw new TimeoutException("Audio worker did not finish stopping. Refusing to dispose an active device.");
        player?.Dispose();
    }
}
