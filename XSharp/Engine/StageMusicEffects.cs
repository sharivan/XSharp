using System;
using XSharp.Engine.Entities;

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
    internal void StopNativeEffectVoices()
    {
        if (soundChannels == null) return;
        for (int i = 0; i < soundChannels.Count; i++) if (i != 3) soundChannels[i].Stop();
        nativeSoundPlayback?.ResetEffectPlaybackHistory();
    }
}
