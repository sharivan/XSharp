using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using XSharp.Engine.Sound;
using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly BusterChargeSoundEnvelope chargeSoundEnvelope = new();
    private SoundChannel chargeSoundChannel;
    private PrecachedSound chargeSoundSource;
    private long chargeSoundRevision;
    private sealed record ChargeSoundRuntime([property: JsonRequired] string Path,
        [property: JsonRequired] BusterChargeSoundEnvelope.State Envelope);
    private SoundChannel BusterChargeChannel => soundChannels is { Count: > 2 } ? soundChannels[2] : null;

    private bool OwnsChargeSound => chargeSoundChannel != null && soundChannels is { Count: > 2 } &&
        soundChannels[2] == chargeSoundChannel && chargeSoundChannel.PlaybackRevision == chargeSoundRevision &&
        chargeSoundChannel.Stream.Source == chargeSoundSource;

    private void BindBusterChargeSound()
    {
        ClearBusterChargeSound();
        var channel = BusterChargeChannel;
        if (channel?.Stream.Source == null || !channel.Playing) return;
        chargeSoundChannel = channel; chargeSoundSource = channel.Stream.Source;
        chargeSoundRevision = channel.PlaybackRevision;
        RefreshBusterChargeSoundGain();
    }
    private void ClearBusterChargeSound()
    {
        if (OwnsChargeSound) chargeSoundChannel.CueGain = 1;
        chargeSoundChannel = null; chargeSoundSource = null;
        chargeSoundEnvelope.Reset();
    }
    private void RefreshBusterChargeSoundGain()
    {
        if (!OwnsChargeSound || !chargeSoundChannel.Playing && !chargeSoundChannel.OutputPending)
        {
            ClearBusterChargeSound(); return;
        }
        chargeSoundChannel.CueGain = chargeSoundEnvelope.Gain(
            (float)Console.Variables["snd_buster_charge_volume"].Float,
            Console.Variables["snd_buster_charge_full_mode"].Int,
            (float)Console.Variables["snd_buster_charge_full_volume"].Float,
            (int)System.Math.Round(Console.Variables["snd_buster_charge_fade_time"].Float * 60));
    }
    private void AdvanceBusterChargeSound()
    {
        // The legacy particle actor retires on the following update. Do not let
        // that deferred visual cleanup leave an audible tail after release.
        if (OwnsChargeSound && Player?.BusterChargeSoundActive != true)
        {
            chargeSoundChannel.Stop(); ClearBusterChargeSound(); return;
        }
        if (OwnsChargeSound) chargeSoundEnvelope.Advance(Player?.BusterChargeAtMaximum == true);
        RefreshBusterChargeSoundGain();
    }
    internal void StartLegacyBusterChargeSound()
    {
        if (WaveStreamUtil == null) return;
        long previous = BusterChargeChannel?.PlaybackRevision ?? -1;
        var sound = precachedSounds[precachedSoundsByName["X Charge"]];
        BusterChargeChannel?.PlayWithCueGain(sound, (float)Console.Variables["snd_buster_charge_volume"].Float, 3.350, 1.585);
        BusterChargeChannel?.RestoreVolume();
        if (BusterChargeChannel is { } channel && channel.PlaybackRevision != previous)
            BindBusterChargeSound();
    }
    private string CaptureBusterChargeSoundRuntime() => OwnsChargeSound && chargeSoundChannel.Playing
        ? JsonSerializer.Serialize(new ChargeSoundRuntime(chargeSoundSource.RelativePath, chargeSoundEnvelope.Snapshot)) : null;
    private bool IsPreparedChargeSound(PrecachedSound source)
    {
        if (source == null) return false;
        if (source.Names.Contains("X Charge")) return true;
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
            if (nativeSoundPlayback?.TryGetCommandName(game, "Common", game == OriginalGame.X1 ? (byte)3 : (byte)2,
                out string name) == true && source.Names.Contains(name)) return true;
        return false;
    }
    private void RestoreBusterChargeSoundRuntime(string json)
    {
        ClearBusterChargeSound();
        if (json == null)
        {
            // Older snapshots retain the playing source but have no fade age.
            // Apply the current preference and start a fresh fade, never restart audio.
            if (Player?.BusterChargeSoundActive == true && IsPreparedChargeSound(BusterChargeChannel?.Stream.Source))
                BindBusterChargeSound();
            return;
        }
        try
        {
            var saved = JsonSerializer.Deserialize<ChargeSoundRuntime>(json) ?? throw new InvalidDataException("Missing charge audio state.");
            var validated = new BusterChargeSoundEnvelope(); validated.Restore(saved.Envelope);
            if (string.IsNullOrWhiteSpace(saved.Path)) throw new InvalidDataException("Missing charge audio source.");
            var channel = BusterChargeChannel;
            // Muted/stopped channels stay stopped; loading never restarts a cancelled cue.
            if (channel?.Playing != true || channel.Stream.Source?.RelativePath != saved.Path) return;
            BindBusterChargeSound(); chargeSoundEnvelope.Restore(saved.Envelope);
            RefreshBusterChargeSoundGain();
        }
        catch (Exception error) when (error is JsonException or ArgumentException)
        { throw new InvalidDataException("Invalid charge audio state.", error); }
    }
}
