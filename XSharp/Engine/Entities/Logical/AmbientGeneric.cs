using System;

using XSharp.Engine.Sound;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Nonspatial, Source-style sound emitter. The shared sound channels own playback and save-state cursors.</summary>
[Entity("ambient_generic")]
public class AmbientGeneric : LogicalEntity
{
    private bool startPending;

    // The channel can be reused for the exact same asset. Its revision is local to this process.
    // Keep these out of positional saves and rebind only after the channel cursors have loaded.
    [NotSerializable] private SoundChannel playback;
    [NotSerializable] private long revision;
    [NotSerializable] private int playingChannel, volumeFraction, fadeStep, fadeDelay;

    private const int FullVolume = 100 << 8;
    private const int UpdatesPerSecond = 5;

    public bool Playing => playback != null && playback.PlaybackRevision == revision && playback.Playing;

    [Property]
    public string SoundName
    {
        get; set;
    }
    [Property] public int Channel { get; set; } = 3;
    [Property]
    public bool StartSilent
    {
        get; set;
    }
    [Property] public double StopTime { get; set; } = -1;
    [Property] public double LoopTime { get; set; } = -1;

    /// <summary>Last play/stop intent. A replacement track on the shared channel is never stopped by this entity.</summary>
    [Property]
    public bool Active
    {
        get; private set;
    }

    public override void Spawn()
    {
        StopSound();
        startPending = true;
        base.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Enabled && startPending)
        {
            startPending = false;
            if (!StartSilent)
                PlaySound();
        }

        if (fadeStep == 0 || --fadeDelay > 0)
            return;
        if (!Playing)
        {
            fadeStep = 0;
            return;
        }

        // Source's ambient ramp starts after 100 ms and advances at 5 Hz in 8.8 units.
        volumeFraction += fadeStep;
        if (volumeFraction < 0)
        {
            StopSound();
            return;
        }
        if (volumeFraction >= FullVolume)
        {
            volumeFraction = FullVolume;
            fadeStep = 0;
        }
        fadeDelay = 60 / UpdatesPerSecond;
        ApplyGain();
    }

    [Input]
    public void PlaySound()
    {
        if (!Enabled)
            return;
        var channel = Engine.GetSoundChannelByIndex(Channel)
            ?? throw new InvalidOperationException("Invalid ambient sound channel.");
        startPending = false;
        if (Playing && playback == channel && channel.Stream.LoopPoint >= 0 &&
            Engine.MatchesAmbientSound(channel, SoundName))
            return;

        long previous = channel.PlaybackRevision;
        Engine.PlaySound(Channel, SoundName, StopTime, LoopTime);
        if (channel.PlaybackRevision == previous)
            return;

        // A channel change must release the old cue, but only once the new play succeeds.
        if (Playing)
            playback.StopStream();
        Active = true;
        BindPlayback(channel, Channel, FullVolume, 0, 0);
    }

    [Input]
    public void StopSound()
    {
        startPending = false;
        if (Playing)
            playback.StopStream();
        playback = null;
        fadeStep = 0;
        Active = false;
    }

    [Input]
    public void ToggleSound()
    {
        if (Playing)
            StopSound();
        else
            PlaySound();
    }

    [Input("Volume")]
    public void SetVolume(float value)
    {
        if (!float.IsFinite(value))
            throw new ArgumentOutOfRangeException(nameof(value));
        if (!Playing)
            return;
        volumeFraction = (int)MathF.Round(System.Math.Clamp(value, 0, 10) * 10) << 8;
        ApplyGain();
    }

    [Input] public void FadeIn(float seconds) => BeginFade(seconds, 1);
    [Input] public void FadeOut(float seconds) => BeginFade(seconds, -1);

    private void BeginFade(float seconds, int direction)
    {
        if (!float.IsFinite(seconds))
            throw new ArgumentOutOfRangeException(nameof(seconds));
        if (!Playing)
            return;
        int duration = (int)System.Math.Clamp(seconds, 0, 100);
        fadeStep = duration == 0 ? 0 : direction * FullVolume / (duration * UpdatesPerSecond);
        fadeDelay = 6;
    }

    private void ApplyGain() => playback.CueGain = (volumeFraction >> 8) / 100f;

    private void BindPlayback(SoundChannel channel, int index, int volume, int step, int delay)
    {
        playback = channel;
        revision = channel.PlaybackRevision;
        playingChannel = index;
        volumeFraction = volume;
        fadeStep = step;
        fadeDelay = delay;
        ApplyGain();
    }

    internal sealed record PlaybackState(int Entity, int Channel, string File, int Volume, int Step, int Delay);

    internal PlaybackState CapturePlayback() => Playing
        ? new(Index, playingChannel, playback.Stream.Source.RelativePath, volumeFraction, fadeStep, fadeDelay)
        : null;

    internal void RestorePlayback(SoundChannel channel, PlaybackState state)
    {
        if (state == null)
            BindPlayback(channel, Channel, FullVolume, 0, 0);
        else if (state.File == channel.Stream.Source?.RelativePath && state.Volume is >= 0 and <= FullVolume &&
            state.Step is >= -FullVolume / UpdatesPerSecond and <= FullVolume / UpdatesPerSecond &&
            state.Delay is >= 0 and <= 60 / UpdatesPerSecond)
            BindPlayback(channel, state.Channel, state.Volume, state.Step, state.Delay);
    }

    protected override void OnDeath()
    {
        StopSound();
        base.OnDeath();
    }
}
