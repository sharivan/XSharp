using Moq;
using NAudio.Wave;
using XSharp.Engine;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class OutputRestartTests
{
    [Fact]
    public void MusicTransitionGainPreservesUserMixMuteAndPlaybackAcrossSourceReplacement()
    {
        var first = new DeferredOutput { FinishStopsImmediately = true };
        var second = new DeferredOutput { FinishStopsImmediately = true };
        var devices = new Queue<IWavePlayer>(new[] { first, second });
        using var channel = new NAudioSoundChannel(() => devices.Dequeue(), 0.5f) { MasterVolume = 0.8f };
        using var a = Sound("X1/a.wav");
        using var b = Sound("X1/b.wav");
        channel.Play(a);
        channel.TransitionGain = 128 / 255f;
        Assert.Equal(0.5f, channel.Volume);
        Assert.Equal(0.4f * 128 / 255f, channel.OutputVolume, 6);
        Assert.True(channel.Playing);
        channel.ConsoleMuted = true;
        channel.TransitionGain = 0.75f;
        Assert.Equal(0, channel.OutputVolume);
        channel.ConsoleMuted = false;
        channel.Play(b);
        Assert.Equal(0.3f, channel.OutputVolume, 6);
        Assert.Equal(0.75f, channel.TransitionGain);
        Assert.Equal(0.5f, channel.Volume);
        channel.TransitionGain = 1;
        Assert.Equal(0.4f, channel.OutputVolume, 6);
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.TransitionGain = float.NaN);
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.TransitionGain = 2);
    }
    [Fact]
    public void ConsoleMixingPreservesChannelVolumeAndCannotOverrideHostMute()
    {
        var first = new DeferredOutput { FinishStopsImmediately = true };
        var second = new DeferredOutput { FinishStopsImmediately = true };
        var devices = new Queue<IWavePlayer>(new[] { first, second });
        using var channel = new NAudioSoundChannel(() => devices.Dequeue(), 0.5f) { MasterVolume = 0.4f };
        using var a = Sound("X1/a.wav");
        using var b = new PrecachedSound("second", "X1/b.flac", new NAudioWaveStream(
            new RawSourceWaveStream(new MemoryStream(new byte[32040 * 4]), new WaveFormat(32040, 16, 2))));
        channel.Play(a);
        Assert.Equal(0.2f, ((ChannelVolumeProvider) first.Provider).Volume);
        channel.ConsoleMuted = true;
        Assert.True(channel.Playing);
        Assert.Equal(0, channel.OutputVolume);
        channel.Play(b);
        Assert.Equal(0, ((ChannelVolumeProvider) second.Provider).Volume);
        channel.Muted = true;
        channel.ConsoleMuted = false;
        channel.MasterVolume = 1;
        Assert.Equal(0, channel.OutputVolume);
        Assert.Equal(0.5f, channel.Volume);
        channel.Muted = false;
        Assert.Equal(0.5f, channel.OutputVolume);
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.MasterVolume = float.NaN);
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.MasterVolume = 2);
    }

    [Fact]
    public void OutputMuteSurvivesVolumeRestoreAndFormatChangesWithoutStoppingPlayback()
    {
        var first = new DeferredOutput { FinishStopsImmediately = true };
        var second = new DeferredOutput { FinishStopsImmediately = true };
        var devices = new Queue<IWavePlayer>(new[] { first, second });
        using var channel = new NAudioSoundChannel(() => devices.Dequeue(), 0.5f) { Muted = true };
        using var a = Sound("X1/a.wav");
        using var b = new PrecachedSound("second", "X1/b.flac", new NAudioWaveStream(
            new RawSourceWaveStream(new MemoryStream(new byte[32040 * 4]), new WaveFormat(32040, 16, 2))));
        channel.Play(a);
        Assert.True(channel.Playing);
        Assert.Equal(0, channel.OutputVolume);
        Assert.Equal(0, ((ChannelVolumeProvider) first.Provider).Volume);
        channel.SaveVolume();
        channel.Volume = 1;
        channel.RestoreVolume();
        Assert.Equal(0.5f, channel.Volume);
        Assert.Equal(0, channel.OutputVolume);
        channel.Play(b);
        Assert.True(channel.Playing);
        Assert.Equal(0, ((ChannelVolumeProvider) second.Provider).Volume);
        channel.Muted = false;
        Assert.Equal(0.5f, ((ChannelVolumeProvider) second.Provider).Volume);
    }
    [Theory]
    [InlineData("Native/X1/Sfx/Common/tone.wav", 2.75f)]
    [InlineData("Native/X2/Sfx/Clips/tone.flac", 2.75f)]
    [InlineData("Native\\X3\\Sfx\\Clips\\tone.mp3", 2.75f)]
    [InlineData("Native/X1/Music/tone.flac", 1f)]
    [InlineData("X1/legacy.wav", 1f)]
    public void NativeEffectGainPreservesLogicalVolumeAndResetsForLegacySounds(string path, float gain)
    {
        var previous = BaseEngine.Engine;
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        try
        {
            var output = new DeferredOutput { FinishStopsImmediately = true };
            using var channel = new NAudioSoundChannel(() => output, 0.25f);
            using var native = Sound(path);
            using var legacy = Sound("X1/legacy.wav");
            channel.Play(native);
            Assert.Equal(0.25f, channel.Volume);
            Assert.Equal(gain, channel.PlaybackGain);
            Assert.Equal(0.25f * gain, ((ChannelVolumeProvider) output.Provider).Volume);
            channel.Play(legacy);
            Assert.Equal(1, channel.PlaybackGain);
            Assert.Equal(0.25f, ((ChannelVolumeProvider) output.Provider).Volume);
            engine.NativeSoundGain = 1;
            channel.Play(native);
            Assert.Equal(0.25f, ((ChannelVolumeProvider) output.Provider).Volume);
        }
        finally { typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previous); }
    }

    [Fact]
    public void NativeGainSurvivesFormatReplacementWithoutBeingAppliedTwice()
    {
        var previous = BaseEngine.Engine;
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        try
        {
            var first = new DeferredOutput { FinishStopsImmediately = true };
            var second = new DeferredOutput { FinishStopsImmediately = true };
            var devices = new Queue<IWavePlayer>(new[] { first, second });
            using var channel = new NAudioSoundChannel(() => devices.Dequeue(), 0.25f);
            using var a = Sound("Native/X1/Sfx/a.wav");
            using var b = new PrecachedSound("second", "Native/X2/Sfx/b.flac", new NAudioWaveStream(
                new RawSourceWaveStream(new MemoryStream(new byte[32040 * 4]), new WaveFormat(32040, 16, 2))));
            channel.Play(a);
            channel.Play(b);
            Assert.Equal(0.6875f, ((ChannelVolumeProvider) second.Provider).Volume);
            Assert.Equal(0.25f, channel.Volume);
            channel.SaveVolume();
            channel.Volume = 0.1f;
            channel.RestoreVolume();
            Assert.Equal(0.6875f, ((ChannelVolumeProvider) second.Provider).Volume);
            channel.Volume = 0.8f;
            Assert.Equal(1, ((ChannelVolumeProvider) second.Provider).Volume); // Output headroom is bounded.
        }
        finally { typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previous); }
    }

    [Theory]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(-1f)]
    public void NativeGainRejectsInvalidValues(float gain)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Mock<BaseEngine>().Object.NativeSoundGain = gain);
    }
}
