using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class OutputRestartTests
{
    [Fact]
    public void CueGainAppliesBeforeTheFirstBufferAndDoesNotLeakToTheNextPlayback()
    {
        var output = new DeferredOutput { FinishStopsImmediately = true };
        using var channel = new NAudioSoundChannel(() => output, 1);
        using var cue = Sound("X1/charge.wav");
        channel.PlayWithCueGain(cue, .5f);
        Assert.Equal(.5f, ((ChannelVolumeProvider)output.Provider).Volume);
        Assert.Equal(1, channel.Volume);
        long revision = channel.PlaybackRevision;
        channel.CueGain = 0;
        channel.Play(cue);
        Assert.Equal(revision + 1, channel.PlaybackRevision);
        Assert.Equal(1, channel.CueGain);
        Assert.Equal(1, channel.OutputVolume);
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.CueGain = float.NaN);
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.PlayWithCueGain(cue, 2));
    }

    [Fact]
    public void ChargeMixUsesItsOwnedPlaybackAndRestoresTheFadeWithoutRestartingStoppedAudio()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var previous = BaseEngine.Engine;
        var engine = new Mock<BaseEngine>().Object; engine.ConsoleAutoConfig = false;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        var output = new DeferredOutput { FinishStopsImmediately = true };
        using var channel = new NAudioSoundChannel(() => output, 1);
        using var cue = Sound("Native/X1/Sfx/Common/charge.wav");
        try
        {
            typeof(BaseEngine).GetField("soundChannels", flags)!.SetValue(engine, new List<SoundChannel> { channel, channel, channel });
            void Invoke(string name, params object[] args) => typeof(BaseEngine).GetMethod(name, flags)!.Invoke(engine, args);
            channel.Play(cue); Assert.Equal(1, channel.OutputVolume); // Source normalization exceeds unity.
            // Pin this envelope scenario; the user-facing default can evolve independently.
            engine.Console.Variables["snd_buster_charge_fade_time"].Set("0.5");
            Invoke("BindBusterChargeSound");
            Assert.Equal(.5f, channel.OutputVolume); // Attenuation follows the normalized/clamped mix.
            var envelope = (BusterChargeSoundEnvelope)typeof(BaseEngine).GetField("chargeSoundEnvelope", flags)!.GetValue(engine)!;
            for (int i = 0; i <= 15; i++) envelope.Advance(true);
            Invoke("RefreshBusterChargeSoundGain");
            Assert.Equal(.3125f, channel.OutputVolume);
            string saved = (string)typeof(BaseEngine).GetMethod("CaptureBusterChargeSoundRuntime", flags)!.Invoke(engine, null)!;
            channel.Play(cue); // Reusing even the same source is a distinct owner.
            Invoke("RefreshBusterChargeSoundGain"); Assert.Equal(1, channel.CueGain);
            Invoke("RestoreBusterChargeSoundRuntime", saved); Assert.Equal(.3125f, channel.OutputVolume);
            engine.Console.Variables["snd_buster_charge_full_mode"].Set("2");
            engine.Console.Variables["snd_buster_charge_fade_time"].Set("0");
            Invoke("RefreshBusterChargeSoundGain"); Assert.Equal(0, channel.OutputVolume);
            Assert.True(channel.Playing); // Silence keeps the cursor alive; settings changes never restart it.
            engine.Console.Variables["snd_buster_charge_full_mode"].Set("0");
            Invoke("RefreshBusterChargeSoundGain"); Assert.Equal(.5f, channel.OutputVolume);
            channel.PlayWithCueGain(cue, .3f);
            Invoke("RefreshBusterChargeSoundGain"); Assert.Equal(.3f, channel.CueGain);
            channel.Stop(); Invoke("RestoreBusterChargeSoundRuntime", saved);
            Assert.False(channel.Playing);
            var failure = Assert.Throws<TargetInvocationException>(() => Invoke("RestoreBusterChargeSoundRuntime",
                "{\"Path\":\"charge\",\"Envelope\":{\"FullUpdates\":-2}}"));
            Assert.IsType<InvalidDataException>(failure.InnerException);
        }
        finally { typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previous); }
    }
}
