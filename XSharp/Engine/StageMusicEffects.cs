using System;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private void AdvanceStageMusicEffects()
    {
        if (Entities == null) return;
        foreach (var entity in Entities)
            if (entity.Alive && !entity.MarkedToRemove && entity is IStageMusicEffect effect) effect.AdvanceAudioFrame();
    }
    private float StageMusicEffectsGain
    {
        get
        {
            float gain = 1;
            if (Entities != null)
                foreach (var entity in Entities)
                    if (entity.Alive && !entity.MarkedToRemove && entity is IStageMusicEffect effect)
                    {
                        float value = effect.StageMusicGain;
                        if (float.IsFinite(value)) gain *= System.Math.Clamp(value, 0, 1);
                    }
            return gain;
        }
    }
    //Native F1 clears active effect voices, not the continuing music sequencer.
    //Stop() also discards queued device tails; ordinary finite playback keeps them.
    public void StopNativeEffectVoices()
    {
        if (soundChannels == null) return;
        for (int i = 0; i < soundChannels.Count; i++) if (i != 3) soundChannels[i].Stop();
        nativeSoundPlayback?.ResetEffectPlaybackHistory();
    }
}

/// <summary>The X3 door and boss can share one F6/01 fade. The old
/// source may expire after the panel retires. An unrelated track or
/// replacement must never inherit its attenuation.</summary>
[XSharp.Serialization.Serializable]
public sealed class X3DoorMusicFade
{
    private NativeMusicFadeControl fade;
    private readonly string track;

    public X3DoorMusicFade(BaseEngine engine) => fade = Begin(engine, out track);

    public float Gain(BaseEngine engine) => Gain(engine, fade, track);
    public void Advance(BaseEngine engine) => Advance(engine, ref fade, track);

    // BossDoor keeps the two members separate for pre-existing named snapshots.
    internal static NativeMusicFadeControl Begin(BaseEngine engine, out string track)
    {
        track = engine.GetSoundChannelByIndex(3)?.Stream.Source?.RelativePath;
        var control = new NativeMusicFadeControl();
        control.Submit(0xF6, 1, delay: 2);
        return control;
    }

    internal static float Gain(BaseEngine engine, NativeMusicFadeControl fade, string track) => fade != null &&
        engine.GetSoundChannelByIndex(3)?.Stream.Source?.RelativePath == track ? fade.Gain : 1;

    internal static void Advance(BaseEngine engine, ref NativeMusicFadeControl fade, string track)
    {
        if (fade == null) return;
        var channel = engine.GetSoundChannelByIndex(3);
        if (channel?.Stream.Source?.RelativePath != track)
        {
            fade = null;
            return;
        }
        fade.Advance();
        if (fade.EffectiveLevel == 0 && channel?.Stream.Source != null)
        {
            channel.Stop();
            fade = null;
        }
    }
}
