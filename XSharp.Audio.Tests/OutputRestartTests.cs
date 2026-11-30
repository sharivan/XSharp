using NAudio.Wave;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class OutputRestartTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task NewSoundWaitsForPreviousWorkerEvenWhenDeviceAlreadyReportsStopped(bool naturalEnd)
    {
        var output = new DeferredOutput();
        using var first = Sound("victory");
        using var second = Sound("teleport");
        using var channel = new NAudioSoundChannel(() => output, 0);
        channel.Play(first);
        if (naturalEnd)
            output.ReportStoppedBeforeWorkerExit();
        var restart = Task.Factory.StartNew(() => channel.Play(second), CancellationToken.None,
            TaskCreationOptions.LongRunning, TaskScheduler.Default);
        Assert.True(output.StopRequested.Wait(TimeSpan.FromSeconds(2)));
        try
        {
            Assert.NotSame(restart, await Task.WhenAny(restart, Task.Delay(150)));
            Assert.Same(first, channel.Stream.Source);
            Assert.Equal(1, output.Starts);
        }
        finally
        {
            output.FinishWorker();
            await restart.WaitAsync(TimeSpan.FromSeconds(2));
            output.FinishStopsImmediately = true;
        }
        Assert.Equal(2, output.Starts);
        Assert.Same(second, channel.Stream.Source);
        Assert.Equal(PlaybackState.Playing, output.PlaybackState);
        Assert.True(channel.Playing);
    }

    [Fact]
    public void OutputFactoryDoesNotCaptureTheGameUiSynchronizationContext()
    {
        var previous = SynchronizationContext.Current;
        var ui = new SynchronizationContext();
        SynchronizationContext? observed = ui;
        SynchronizationContext.SetSynchronizationContext(ui);
        try
        {
            using var channel = new NAudioSoundChannel(() =>
            {
                observed = SynchronizationContext.Current;
                return new DeferredOutput { FinishStopsImmediately = true };
            });
            Assert.Null(observed);
            Assert.Same(ui, SynchronizationContext.Current);
        }
        finally { SynchronizationContext.SetSynchronizationContext(previous); }
    }

    [Fact]
    public async Task DisposalWaitsForTheLastWorkerBeforeClosingItsDevice()
    {
        var output = new DeferredOutput();
        using var sound = Sound("teleport");
        using var channel = new NAudioSoundChannel(() => output, 0);
        channel.Play(sound);
        var disposal = Task.Factory.StartNew(channel.Dispose, CancellationToken.None,
            TaskCreationOptions.LongRunning, TaskScheduler.Default);
        Assert.True(output.StopRequested.Wait(TimeSpan.FromSeconds(2)));
        try
        {
            Assert.NotSame(disposal, await Task.WhenAny(disposal, Task.Delay(150)));
            Assert.False(output.Disposed);
        }
        finally
        {
            output.FinishWorker();
            await disposal.WaitAsync(TimeSpan.FromSeconds(2));
        }
        Assert.True(output.Disposed);
    }

    [Fact]
    public async Task FormatChangeJoinsOldWorkerBeforeReplacingDevice()
    {
        var firstOutput = new DeferredOutput();
        var secondOutput = new DeferredOutput { FinishStopsImmediately = true };
        var devices = new Queue<IWavePlayer>(new[] { firstOutput, secondOutput });
        using var first = Sound("victory");
        using var second = new PrecachedSound("other-rate", "other-rate", new NAudioWaveStream(
            new RawSourceWaveStream(new MemoryStream(new byte[32040 * 4]), new WaveFormat(32040, 16, 2))));
        using var channel = new NAudioSoundChannel(() => devices.Dequeue(), 0.25f);
        channel.Play(first);
        var restart = Task.Factory.StartNew(() => channel.Play(second), CancellationToken.None,
            TaskCreationOptions.LongRunning, TaskScheduler.Default);
        Assert.True(firstOutput.StopRequested.Wait(TimeSpan.FromSeconds(2)));
        try
        {
            Assert.NotSame(restart, await Task.WhenAny(restart, Task.Delay(150)));
            Assert.False(firstOutput.Disposed);
            Assert.Single(devices);
        }
        finally
        {
            firstOutput.FinishWorker();
            await restart.WaitAsync(TimeSpan.FromSeconds(2));
        }
        Assert.True(firstOutput.Disposed);
        Assert.Equal(1, secondOutput.Starts);
        Assert.Equal(32040, secondOutput.OutputWaveFormat.SampleRate);
        Assert.Equal(0.25f, channel.Volume);
    }

    private static PrecachedSound Sound(string name)
    {
        return new(name, name,
        new NAudioWaveStream(new RawSourceWaveStream(new MemoryStream(new byte[44100 * 4]), new WaveFormat(44100, 16, 2))));
    }

    private sealed class DeferredOutput : IWavePlayer
    {
        private bool workerActive;
        public ManualResetEventSlim StopRequested { get; } = new();
        public bool FinishStopsImmediately
        {
            get; set;
        }
        public int Starts
        {
            get; private set;
        }
        public bool Disposed
        {
            get; private set;
        }
        public PlaybackState PlaybackState
        {
            get; private set;
        }
        public WaveFormat OutputWaveFormat { get; private set; } = null!;
        public float Volume
        {
            get; set;
        }
        public IWaveProvider Provider { get; private set; } = null!;
        public event EventHandler<StoppedEventArgs>? PlaybackStopped;
        public void Init(IWaveProvider provider)
        {
            Provider = provider;
            OutputWaveFormat = provider.WaveFormat;
        }
        public void Play()
        {
            Starts++;
            workerActive = true;
            PlaybackState = PlaybackState.Playing;
        }
        public void Pause()
        {
            PlaybackState = PlaybackState.Paused;
        }

        public void Stop()
        {
            PlaybackState = PlaybackState.Stopped;
            if (!workerActive)
                return;
            StopRequested.Set();
            if (FinishStopsImmediately)
                FinishWorker();
        }
        public void ReportStoppedBeforeWorkerExit()
        {
            PlaybackState = PlaybackState.Stopped;
        }

        public void FinishWorker()
        {
            workerActive = false;
            PlaybackState = PlaybackState.Stopped;
            PlaybackStopped?.Invoke(this, new StoppedEventArgs(null));
        }
        public void Dispose()
        {
            Stop();
            Disposed = true;
            StopRequested.Dispose();
        }
    }
}
