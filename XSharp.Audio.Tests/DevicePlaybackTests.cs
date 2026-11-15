using XSharp.Engine.Sound;
using NAudio.Wave;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed class DevicePlaybackTests
{
    public sealed class LocalDeviceAttribute : FactAttribute
    {
        public LocalDeviceAttribute()
        {
            if (Environment.GetEnvironmentVariable("XSHARP_TEST_AUDIO_DEVICE") != "1")
                Skip = "Set XSHARP_TEST_AUDIO_DEVICE=1 for a muted real WaveOut playback/format-switch smoke test.";
        }
    }

    [LocalDevice]
    public void OutputDevicePlaysAndSwitchesRatesAndSampleFormats()
    {
        string fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures");
        var factory = new NAudioWaveStreamFactory();
        var manifest = AudioAssetManifest.Load(Path.Combine(fixtures, "manifest.json"));
        using var channel = new NAudioSoundChannel(0);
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
