namespace XSharp.Engine.Entities;

/// <summary>Device-independent scene gain for the stage music channel. The audio
/// clock advances even while gameplay is paused. Gain reads never advance it.
/// Providers compose multiplicatively with pause attenuation and preserve the
/// music source, loop and cursor. Removed owners no longer affect the mix.</summary>
public interface IStageMusicEffect
{
    void AdvanceAudioFrame();
    float StageMusicGain { get; }
}
