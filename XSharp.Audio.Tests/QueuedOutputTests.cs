using NAudio.Wave;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class OutputRestartTests
{
    [Fact]
    public async Task QueuedStopDuringDeviceCreationCancelsStartAndPreservesSavedCursor()
    {
        using var entered = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var output = new DeferredOutput { FinishStopsImmediately = true };
        using var sound = Sound("saved");
        using var channel = new NAudioSoundChannel(() =>
        {
            entered.Set();
            if (!release.Wait(TimeSpan.FromSeconds(5))) throw new TimeoutException();
            return output;
        }, 0, queueDeviceOperations: true);
        var request = Task.Run(() => channel.Play(sound));
        try
        {
            Assert.True(entered.Wait(TimeSpan.FromSeconds(3)));
            await request.WaitAsync(TimeSpan.FromSeconds(2));
            channel.StopPlayer();
            channel.Stream.Position = 32;
            Assert.True(channel.Playing);
            Assert.False(channel.OutputPending);
        }
        finally { release.Set(); }
        await channel.PlaybackCompletion.WaitAsync(TimeSpan.FromSeconds(3));
        Assert.Equal(0, output.Starts);
        Assert.Equal(32, channel.Stream.Position);
        Assert.Null(channel.LastPlaybackException);
    }

    [Fact]
    public async Task QueuedDeviceFailureReleasesPlaybackGuardAndAllowsRetry()
    {
        var output = new DeferredOutput { FinishStopsImmediately = true };
        int attempt = 0;
        using var sound = Sound("retry");
        using var channel = new NAudioSoundChannel(() =>
            ++attempt == 1 ? throw new IOException("device unavailable") : output, 0, queueDeviceOperations: true);
        channel.Play(sound, true);
        await channel.PlaybackCompletion.WaitAsync(TimeSpan.FromSeconds(3));
        Assert.IsType<IOException>(channel.LastPlaybackException);
        Assert.False(channel.Playing || channel.OutputPending || channel.Stream.IgnoreUpdatesUntilPlayed);
        channel.Play(sound);
        Assert.True(SpinWait.SpinUntil(() => output.Starts == 1, TimeSpan.FromSeconds(3)));
        channel.Stop();
        await channel.PlaybackCompletion.WaitAsync(TimeSpan.FromSeconds(3));
        Assert.Null(channel.LastPlaybackException);
    }

    [Fact]
    public async Task QueuedStopFailureRejectsReuseUntilTheActualCallback()
    {
        var device = new Moq.Mock<IWavePlayer>();
        using var started = new ManualResetEventSlim();
        device.Setup(x => x.Play()).Callback(started.Set);
        device.Setup(x => x.Stop()).Throws(new IOException("delayed driver stop"));
        using var sound = Sound("charge");
        using var channel = new NAudioSoundChannel(() => device.Object, 0, queueDeviceOperations: true);
        channel.Play(sound);
        var previous = channel.PlaybackCompletion;
        try
        {
            Assert.True(started.Wait(TimeSpan.FromSeconds(3)));
            channel.Stop();
            Assert.True(SpinWait.SpinUntil(() => channel.LastPlaybackException != null, TimeSpan.FromSeconds(3)));
            Assert.IsType<IOException>(channel.LastPlaybackException);
            Assert.False(previous.IsCompleted);
            Assert.Throws<InvalidOperationException>(() => channel.Play(sound));
            Assert.False(channel.Playing);
            device.Verify(x => x.Play(), Moq.Times.Once);
        }
        finally
        {
            device.Raise(x => x.PlaybackStopped += null, new StoppedEventArgs(null));
        }
        await previous.WaitAsync(TimeSpan.FromSeconds(3));
    }

    [Fact]
    public async Task QueuedDisposalWaitsForOutputEvenWhenReportedStopped()
    {
        var output = new DeferredOutput();
        using var sound = Sound("tail");
        using var channel = new NAudioSoundChannel(() => output, 0, queueDeviceOperations: true);
        channel.Play(sound);
        Assert.True(SpinWait.SpinUntil(() => output.Starts == 1, TimeSpan.FromSeconds(3)));
        output.ReportStoppedBeforeWorkerExit();
        var disposal = Task.Run(channel.Dispose);
        try
        {
            Assert.True(output.StopRequested.Wait(TimeSpan.FromSeconds(3)));
            Assert.False(disposal.IsCompleted || output.Disposed);
        }
        finally { output.FinishWorker(); }
        await disposal.WaitAsync(TimeSpan.FromSeconds(3));
        Assert.True(output.Disposed);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task QueuedReplacementDetachesOldReaderBeforeChangingSource(bool formatChange)
    {
        var firstDevice = new DeferredOutput();
        var secondDevice = new DeferredOutput { FinishStopsImmediately = true };
        var devices = new Queue<IWavePlayer>(new[] { firstDevice, secondDevice });
        using var first = Sound("charge");
        using var skipped = Sound("intermediate");
        using var last = formatChange ? new PrecachedSound("other", "other", new NAudioWaveStream(
            new RawSourceWaveStream(new MemoryStream(new byte[32040 * 4]), new WaveFormat(32040, 16, 2)))) : Sound("last");
        using var channel = new NAudioSoundChannel(() => devices.Dequeue(), 0, queueDeviceOperations: true);
        channel.Play(first);
        Assert.True(SpinWait.SpinUntil(() => firstDevice.Starts == 1, TimeSpan.FromSeconds(3)));
        var previous = channel.PlaybackCompletion;
        var replacement = Task.Run(() => channel.Play(skipped));
        try
        {
            Assert.True(firstDevice.StopRequested.Wait(TimeSpan.FromSeconds(3)));
            Assert.Same(replacement, await Task.WhenAny(replacement, Task.Delay(1000)));
            await replacement;
            var superseded = channel.PlaybackCompletion;
            channel.Play(last);
            Assert.True(superseded.IsCompleted);
            Assert.False(previous.IsCompleted);
            Assert.True(channel.Playing && channel.OutputPending);
            Assert.Same(last, channel.Stream.Source);
            Assert.False(firstDevice.Disposed);
            Assert.Equal(44100, firstDevice.Provider.WaveFormat.SampleRate);
            Assert.Equal(0, firstDevice.Provider.Read(new byte[32], 0, 32));
            Assert.Equal(0, channel.Stream.Position);
            Assert.Single(devices);
        }
        finally
        {
            firstDevice.FinishStopsImmediately = true;
            firstDevice.FinishWorker();
            await replacement.WaitAsync(TimeSpan.FromSeconds(3));
        }
        await previous.WaitAsync(TimeSpan.FromSeconds(3));
        var active = formatChange ? secondDevice : firstDevice;
        Assert.True(SpinWait.SpinUntil(() => active.Starts == (formatChange ? 1 : 2), TimeSpan.FromSeconds(3)));
        Assert.Equal(formatChange, firstDevice.Disposed);
        if (formatChange)
            Assert.Equal(0, firstDevice.Provider.Read(new byte[32], 0, 32));
        Assert.Equal(32, active.Provider.Read(new byte[32], 0, 32));
        Assert.Equal(32, channel.Stream.Position);
        Assert.False(channel.PlaybackCompletion.IsCompleted);
        channel.Stop();
        Assert.False(channel.Playing || channel.OutputPending);
        await channel.PlaybackCompletion.WaitAsync(TimeSpan.FromSeconds(3));
        Assert.Null(channel.LastPlaybackException);
    }
}
