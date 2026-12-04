# Buster charge audio preferences

Charge audio has its own listening-comfort mix policy, separate from gameplay
charge timing, damage, the master volume and the stage-music pause envelope.
All four settings are archived user preferences, writable without cheats and
available on the pause settings **Sound** page for X1/X2/X3/custom menu profiles.

| Convar | Default | Meaning |
| --- | --- | --- |
| `snd_buster_charge_volume` | `0.5` | Initial charge gain,0..1. `1` retains the previous mix level. |
| `snd_buster_charge_full_mode` | `1` | `0`: keep volume; `1`: fade quieter; `2`: fade silent. |
| `snd_buster_charge_full_volume` | `0.25` | Remaining fraction of charge volume after a mode1 fade,0..1. |
| `snd_buster_charge_fade_time` | `1.75` | Fade duration in seconds,0..10. `0` changes gain immediately. |

Defaults start at50% of the old level and, once the maximum available charge is
ready, fade over105 admitted60 Hz updates to25% of that level:12.5% of the old
mix. The fade follows simulation updates rather than render calls; pause/frame
advance cannot advance it from drawing. This is an optional engine comfort
policy, not a claim that the original games use this envelope.
The lower initial default applies independently of the full-charge mode: mode0
still starts and remains at50% unless the user explicitly changes charge volume.

Maximum readiness is equipment dependent. Ordinary X1 waits for its full charge;
X1 arms wait for their upgraded tier. Native X2/X3 arms wait for the maximum
stored-shot tier, not the earlier intermediate upgrade. The legacy/custom path
uses the configured buster's full-charge threshold. Native and legacy/fallback
charge recordings share the same policy; actual assets are not rewritten.

For a quieter constant loop:

```text
snd_buster_charge_volume 0.35
snd_buster_charge_full_mode 0
```

For a gradual silence after maximum charge:

```text
snd_buster_charge_volume 0.5
snd_buster_charge_full_mode 2
snd_buster_charge_fade_time 0.75
```

To restore the previous charge mix without attenuation:

```text
snd_buster_charge_volume 1
snd_buster_charge_full_mode 0
```

Mode2 silences physical output while keeping the playback cursor alive. Changing
the option while charging can therefore restore volume without restarting the
sound. Existing pause/release/cancellation rules still stop the source; this
feature does not restart a charge sound cancelled by pause. The pause menu's
master/mute options and stage-music fade continue to work independently.

The standard environment bindings are also available, for example
`XSHARP_CVAR_SND_BUSTER_CHARGE_VOLUME=0.35` and
`XSHARP_CVAR_SND_BUSTER_CHARGE_FULL_MODE=2`. Menu and console changes persist
through the existing configuration-file workflow.

## Playback ownership and snapshots

`SoundChannel.CueGain` is a per-playback modifier. `PlayWithCueGain` applies the
initial attenuation before device playback; existing `Play` overloads preserve
their signatures and reset the modifier to1. Every accepted play/restore changes
the channel's playback revision. The charge policy tracks both source and
revision, so even replaying the same cached clip creates a new owner. Other cues
on channel2 do not inherit charge attenuation. NAudio applies this gain after
the existing normalized/clamped mix, so source amplification cannot cancel an
attenuation setting. User/channel, source, master, mute and transition controls
remain separate.

New saves and demo starting states retain the fade age in the optional
`xsharp-buster-charge-audio:v1` extension. Restore binds only a matching playing
source and applies current archived preferences; it never starts stopped audio.
Older snapshots without this extension apply current preferences to a recognized
active charge cue and begin a fresh fade because they contain no previous fade
age. No new fields are inserted into the legacy sound-stream or Player binary
layout. No decoding or asset reads occur when adjusting the mix.

The owned legacy charge cue is also stopped as soon as the player releases or
cancels charge; it no longer waits for the particle actor's deferred retirement.
This does not stop a replacement cue which has already reused the channel.

## Validation

The complete engine suite passes6,420 cases with34 existing skips; the complete
audio suite passes107 with7 existing skips. Coverage includes envelope limits,
zero-duration silence, mid-fade restoration, actual first-buffer attenuation,
post-normalization gain, ownership across replaying the same source, stopped
audio and sound-menu/configuration controls for all four menu families.

Eight muted Direct3D9 Penguin cases cover strict X1 with/without arms, relaxed
X1, X2/X3 with/without arms and custom. Each compares45 updates after a full
engine snapshot and45 through BK2 playback (blank live playback input), including
gain/envelope, gameplay frame and RNG. All three modes, live changes, release,
replacement cues and unchanged asset counts pass. A separate X2 pause regression
keeps stage music, cancels the charge/device tail, does not restart the loop on
resume and retains the existing late-input buffering window.

Core/Demo/Sandbox/host builds are clean. Tested, hosted and distributed engine
and NAudio binaries match. This validates the configurable software mix and
continuation behavior; it does not establish subjective loudness equivalence,
native SPC/DSP waveform parity or all original-game weapon/armor behavior.
See [the retained results and binary hashes](buster-charge-audio-validation.json).

The default duration was lengthened from0.5 to1.75 seconds on2026-12-04.
Archived preferences override defaults; set `snd_buster_charge_fade_time 1.75`
to update an existing configuration. The initial and final gains are unchanged.
