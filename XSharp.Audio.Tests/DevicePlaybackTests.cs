using NAudio.Wave;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed class DevicePlaybackTests
{
    [LocalDevice]
    public async Task RapidReplacementPlaysEveryFiniteTargetThroughThePhysicalOutputQueue()
    {
        await VerifyRapidReplacement(false);
        await VerifyRapidReplacement(true);
    }

    private static async Task VerifyRapidReplacement(bool queued)
    {
        var factory = new NAudioWaveStreamFactory();
        string fixture = Path.Combine(AppContext.BaseDirectory, "Fixtures", "tone.wav");
        using var sound = new PrecachedSound("finite", fixture, factory.FromFile(fixture));
        WaveOutEvent? output = null;
        using var channel = new NAudioSoundChannel(() => output = new WaveOutEvent(), 0, queued) { Muted = true };
        for (int attempt = 0; attempt < 12; attempt++)
        {
            channel.Play(sound);
            // Let some runs stop during startup, and others while feeding buffers.
            if (attempt % 3 != 0)
                await Task.Delay(attempt % 3);
            channel.Play(sound);
            await channel.PlaybackCompletion.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Null(channel.LastPlaybackException);
            Assert.Equal(sound.Stream.Length, channel.Stream.Position);
            Assert.True(output!.GetPosition() >= sound.Stream.Length,
                $"Attempt {attempt}: output stopped before the entire finite PCM payload played.");
        }
    }

    [LocalDeviceWithGameAssets]
    public async Task VictoryToTeleportClipPlaysToCompletionOnRepeatedDeviceRuns()
    {
        await VerifyVictoryTransition(false);
        await VerifyVictoryTransition(true);
    }

    private static async Task VerifyVictoryTransition(bool queued)
    {
        string native = Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_AUDIO")!;
        string sounds = Path.GetFullPath(Path.Combine(native, "..", "X1"));
        var factory = new NAudioWaveStreamFactory();
        using var victory = new PrecachedSound("victory", "victory", factory.FromFile(Path.Combine(sounds, "16 - MMX - X Upgrade Complete.wav")));
        using var teleport = new PrecachedSound("teleport", "teleport", factory.FromFile(Path.Combine(sounds, "18 - MMX - X Fade Out.wav")));
        WaveOutEvent? output = null;
        using var channel = new NAudioSoundChannel(() => output = new WaveOutEvent(), 0, queued) { Muted = true };
        for (int attempt = 0; attempt < 6; attempt++)
        {
            channel.Play(victory);
            if (attempt > 0)
                await Task.Delay(attempt * 7);
            channel.Play(teleport);
            await channel.PlaybackCompletion.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Null(channel.LastPlaybackException);
            Assert.Equal(teleport.Stream.Length, channel.Stream.Position);
            Assert.True(output!.GetPosition() >= teleport.Stream.Length,
                $"Teleport attempt {attempt} did not reach its final output samples.");
        }
    }

    [LocalDevice]
    public void NativeEffectGainUsesIndependentPhysicalOutputsWithSilentPcm()
    {
        var previous = XSharp.Engine.BaseEngine.Engine;
        var engine = new Moq.Mock<XSharp.Engine.BaseEngine>().Object;
        typeof(XSharp.Engine.BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        try
        {
            using var musicOutput = new WaveOutEvent();
            using var effectOutput = new WaveOutEvent();
            using var music = new NAudioSoundChannel(() => musicOutput, 0.5f);
            using var effect = new NAudioSoundChannel(() => effectOutput, 0.25f);
            using var musicSource = new PrecachedSound("music", "Native/X1/Music/silent.wav", new NAudioWaveStream(
                new RawSourceWaveStream(new MemoryStream(new byte[44100 * 4]), new WaveFormat(44100, 16, 2))));
            using var effectSource = new PrecachedSound("effect", "Native/X1/Sfx/silent.wav", new NAudioWaveStream(
                new RawSourceWaveStream(new MemoryStream(new byte[44100 * 4]), new WaveFormat(44100, 16, 2))));
            music.Play(musicSource);
            effect.Play(effectSource);
            Assert.InRange(effectOutput.Volume, 0.9999f, 1f);
            Assert.Equal(0.6875f, effect.OutputVolume);
            Assert.InRange(musicOutput.Volume, 0.9999f, 1f);
            Assert.Equal(0.5f, music.OutputVolume);
            Assert.Equal(0.25f, effect.Volume);
            Assert.Equal(0.5f, music.Volume);
            effect.Stop();
            music.Stop();
            Assert.Null(effect.LastPlaybackException);
            Assert.Null(music.LastPlaybackException);
        }
        finally { typeof(XSharp.Engine.BaseEngine).GetProperty("Engine")!.SetValue(null, previous); }
    }

    public sealed class LocalDeviceAttribute : FactAttribute
    {
        public LocalDeviceAttribute()
        {
            if (Environment.GetEnvironmentVariable("XSHARP_TEST_AUDIO_DEVICE") != "1")
                Skip = "Set XSHARP_TEST_AUDIO_DEVICE=1 for a muted real WaveOut playback/format-switch smoke test.";
        }
    }

    public sealed class LocalDeviceWithGameAssetsAttribute : FactAttribute
    {
        public LocalDeviceWithGameAssetsAttribute()
        {
            if (Environment.GetEnvironmentVariable("XSHARP_TEST_AUDIO_DEVICE") != "1" ||
                string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_AUDIO")))
                Skip = "Set XSHARP_TEST_AUDIO_DEVICE=1 and XSHARP_TEST_NATIVE_AUDIO to exercise the actual victory/teleport files.";
        }
    }

    [LocalDevice]
    public void OutputDevicePlaysAndSwitchesRatesAndSampleFormats()
    {
        string fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures");
        var factory = new NAudioWaveStreamFactory();
        var manifest = AudioAssetManifest.Load(Path.Combine(fixtures, "manifest.json"));
        using var channel = new NAudioSoundChannel(0) { Muted = true };
        foreach (int id in new[] { 0, 1, 2, 0 })
        {
            var entry = manifest.GetEntry(id);
            using var source = new PrecachedSound("test", entry.FilePath, factory.FromFile(entry.FilePath), entry);
            channel.Play(source);
            Assert.True(SpinWait.SpinUntil(() => channel.Stream.Position > 0, TimeSpan.FromSeconds(3)));
            Assert.True(channel.Playing);
            Assert.Equal(0, channel.Volume);
            channel.Stop();
            Assert.False(channel.Playing);
        }
        // Also exercise sample-type switching independently of MP3's PCM16 cache.
        var floatMetadata = new AudioAssetMetadata(99, "synthetic-float", 48000, 1024,
            new SoundLoop(0, 1024), false, "", "");
        using var floating = new PrecachedSound("float", "float", new NAudioWaveStream(
            new RawSourceWaveStream(new MemoryStream(new byte[8192]), WaveFormat.CreateIeeeFloatWaveFormat(48000, 2))), floatMetadata);
        channel.Play(floating);
        Assert.True(SpinWait.SpinUntil(() => channel.Stream.Position > 0, TimeSpan.FromSeconds(3)));
        Assert.True(channel.Playing);
        channel.Stop();
    }
}
