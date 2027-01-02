using System;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private NativeSoundPlayback nativeSoundPlayback;

    private float? nativeSoundGainOverride;

    /// <summary>Explicit playback multiplier for native effects. Canonical captures already
    /// include driver levels. Unidentified effect banks keep the old compensation until set.</summary>
    public float NativeSoundGain
    {
        get => nativeSoundGainOverride ?? 1;
        set
        {
            if (!float.IsFinite(value) || value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));
            nativeSoundGainOverride = value;
        }
    }

    internal float GetSoundPlaybackGain(PrecachedSound sound)
    {
        var parts = sound?.RelativePath?.Replace('\\', '/').Split('/');
        if (parts is not { Length: >= 4 } || !parts[0].Equals("Native", StringComparison.OrdinalIgnoreCase)
            || !parts[2].Equals("Sfx", StringComparison.OrdinalIgnoreCase))
            return 1;
        return nativeSoundGainOverride ?? (sound.Metadata?.PreservesApuMix == true ? 1 : 2.75f);
    }

    /// <summary>Simulation-side audit hook, including device-free hosts and absent optional assets.</summary>
    public event Action<NativeSoundRequest> NativeSoundRequested;

    /// <summary>Keep the original command order in a trace without allocating
    /// a second mixer channel for a sound immediately replaced on the SPC.</summary>
    public void ReportSupersededNativeSound(OriginalGame game, byte command, byte replacement,
        string action, string source, string context = "Common") =>
        NativeSoundRequested?.Invoke(new NativeSoundRequest(game, command, action, context, source, FrameCounter)
            { SupersededBy = replacement });

    // The common X3 driver consumes $03 without producing an independent
    // effect. Report the queue entry and end the player's charge voice.
    private void EndX3WeaponChargeSound(string action)
    {
        NativeSoundRequested?.Invoke(new NativeSoundRequest(OriginalGame.X3, 0x03, action, "Common", "Player", FrameCounter));
        StopNativeChargeSound(OriginalGame.X3);
    }

    public bool HasNativeSoundAssets(OriginalGame game, string context = "Common")
    {
        return nativeSoundPlayback?.HasContext(game, context) == true;
    }

    /// <summary>Loads and validates a native bank during level loading. Missing optional banks are
    /// remembered without probing the disk again during gameplay. Contexts must be single directory names.</summary>
    public bool PrecacheNativeSoundContext(OriginalGame game, string context = "Common")
    {
        if (WaveStreamUtil == null)
            return false;
        nativeSoundPlayback ??= new(this);
        return nativeSoundPlayback.Precache(game, context);
    }

    /// <summary>Requests cached native audio. A null channel uses the shared enemy pool;
    /// a host-owned channel can keep a sustained effect separate and address it by its stable cache alias.</summary>
    public bool PlayNativeSound(OriginalGame game, byte command, string action, string source,
        string context = "Common", bool deduplicate = false, int? channelIndex = null)
        => PlayNativeSound(game, command, action, source, loop: false, context: context,
            deduplicate: deduplicate, channelIndex: channelIndex);

    /// <summary>Explicit repetition overload. Retains the original public method
    /// signature so existing content assemblies can still request finite cues.</summary>
    public bool PlayNativeSound(OriginalGame game, byte command, string action, string source, bool loop,
        string context = "Common", bool deduplicate = false, int? channelIndex = null)
    {
        if (channelIndex < 0 || (channelIndex.HasValue && soundChannels != null && channelIndex >= soundChannels.Count))
            throw new ArgumentOutOfRangeException(nameof(channelIndex));
        var request = new NativeSoundRequest(game, command, action, context, source, FrameCounter, deduplicate)
            { ChannelIndex = channelIndex, Loop = loop };
        return PlayNativeSoundRequest(request);
    }
    private bool PlayNativeSoundRequest(NativeSoundRequest request)
    {
        if (!float.IsFinite(request.CueGain) || request.CueGain is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(request));
        NativeSoundRequested?.Invoke(request);
        if (WaveStreamUtil == null || soundChannels == null || soundChannels.Count < 8)
            return false;
        return nativeSoundPlayback?.Play(request) == true;
    }

    internal void PlayNativePreparedSound(int channel, string name, bool repeat, float cueGain = 1,
        bool ignoreUpdatesUntilPlayed = false)
    {
        if (!Consts.ENABLE_OST && channel == 3) return;
        var sound = precachedSounds[precachedSoundsByName[name]];
        var target = GetSoundChannelByIndex(channel);
        long previousRevision = target.PlaybackRevision;
        target.PlayWithCueGain(sound, cueGain, loopTime: repeat && sound.Metadata?.Loop == null ? 0 : -1,
            ignoreUpdatesUntilPlayed: ignoreUpdatesUntilPlayed);
        if (target.PlaybackRevision != previousRevision)
            target.RestoreVolume();
    }

    /// <summary>Interrupts the matching native source and its queued device tail on a host-owned
    /// channel. Does not load assets or stop a different sound which has since reused the channel.</summary>
    public bool StopNativeSound(int channelIndex, OriginalGame game, byte command, string context = "Common")
    {
        if (soundChannels == null || nativeSoundPlayback?.TryGetCommandName(game, context, command, out string name) != true)
            return false;
        var channel = GetSoundChannelByIndex(channelIndex);
        if (channel == null || !precachedSoundsByName.TryGetValue(name, out int index) || channel.Stream.Source != precachedSounds[index])
            return false;
        channel.Stop();
        return true;
    }
}
