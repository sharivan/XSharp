# X3 capsule audio controls

The ordinary X3 capsule now applies its native music controls, rather than only
publishing them as observable requests. The implementation keeps the stage's
decoded stream running, applies a separate scene gain, and masks that stream
while the capsule theme owns all eight native effect voices. It neither replaces
the stage track nor changes its loop, stop point or user volume.

## Static source and regeneration

The pinned USA X3 ROM has SHA1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
[The source receipt](x3-capsule-audio-source.json) retains the CPU queue code,
SPC upload blocks, control handlers, gain curve and theme header with hashes.
These addresses refer to that revision:

| Source | Behavior |
| --- | --- |
| CPU `00:856D..858F` | Queue command A and parameter Y at `09A2/09A3`, with write/read indices `09D3/09D4`. |
| CPU `08:8409..844D` | Forward queued high commands and parameters to the APU ports. |
| CPU `13:C164` | Queue F1 when the capsule scene begins. |
| CPU `05:C88D` | Queue F6 with parameter 02 when the hologram initializes. |
| CPU `05:C9B2`, `05:C9C9` | Queue F5 with parameter 10 while dematerializing, then F1 at the animation marker. |
| SPC `054C`, `056F` | Dispatch F1; stop effect voices without stopping the music sequencer. |
| SPC `066E`, `0672` | F5 fades music in; F6 fades it out. |
| SPC `03DA..03EE` | Advance the 16-bit fade accumulator on the music timer. |
| SPC `0BC1..0C05` | Apply the fade and pause factors to music; effect processing bypasses them. |
| SPC `0C44`, table `0C6B` | Convert a 16-bit level into the nonlinear amplitude byte. |
| SPC `3268` | Command 5B has priority 50 hex and eight nonzero voice programs. |

Regenerate and check from the repository root:

```powershell
python tools/parity/extract_x3_capsule_audio.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
python tools/parity/extract_x3_capsule_audio.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --check
python tools/parity/extract_trilogy_volume_curve.py --rom-dir XSharp/Assets/ROMs
python tools/parity/extract_trilogy_volume_curve.py --rom-dir XSharp/Assets/ROMs --check
```

The first tool regenerates the small source receipt and the shared curve data.
The second independently verifies the curve in all three drivers and records
their source spans in [the trilogy receipt](trilogy-volume-curve-source.json).
Neither tool changes or generates PCM assets, and runtime playback needs no ROM.

## Fade state and mixing

SPC D4 is 00 for inactive, 01 for fade-out, and FF for fade-in. D5:D6 is the
step (parameter shifted left eight bits), and D7:D8 is the accumulator. Overflow
clamps to FFFF and clears the step; fade-in additionally clears D4. Fade-out
uses FFFF minus the accumulator, while fade-in uses the accumulator directly.
A request in the current direction returns before changing the step, even with
a zero parameter. Changing direction complements the accumulator to preserve
the current level. A zero parameter in a different direction disables the fade.

`NativeMusicFadeControl` implements these branches without a renderer or sound
device. Its serialized state includes the timer phase and pending command.
The host approximates the CPU/APU queue handoff by two engine updates and samples
the 62.5 Hz music timer from the 60 Hz engine clock. This is a bounded adaptation,
not instruction-scheduled CPU/APU synchronization.

`IStageMusicEffect` supplies a read-only gain and an independent audio update.
The engine advances providers once per audio frame, including while simulation
is paused, multiplies their gains with the pause envelope, and refreshes gain
after actor removal without advancing the clock again. Removing the capsule
or hologram releases its contribution. The hologram masks the stage stream only
while its own looping 5B clip is playing on the dedicated effect channel.
F1 explicitly clears effect streams/device tails and their playback deduplication
history, allowing another effect request in the same engine frame. Ordinary
finite sound playback retains its existing tail behavior.

The actual SPC arbitrates voice programs individually while continuing to run
music programs. A decoded stereo stream cannot reproduce that arbitration;
muting the continuing stage stream during this all-eight-voice theme is the
supported approximation. Partial voice effects, exact DSP writes and sample
phase are outside this implementation.

## Pause amplitude correction across the trilogy

The X1 curve table at `0C51` and the X2/X3 tables at `0C6B` are identical. The
960 retained pause samples also keep the low byte of the DD pause word at FF.
Consequently the held level is `80FF`, whose curve result is 102, compared with
254 at `FFFF`. The relative decoded-track gain is therefore `102 / 254`, rather
than the previous linear `128 / 255`. Normalizing by 254 preserves the full-volume
attenuation already present in extracted PCM. The additional D7 fade follows
the driver's separate multiplication by the curve byte divided by 256.
Original pause captures remain unchanged; this correction interprets their
recorded state using the independently retained driver curve.

## Validation boundaries

`NativeMusicFadeTests` executes the retained SPC instruction bytes through a
bounded independent executor: 576 command/state combinations, four subsequent
accumulator ticks per case, and all 65,536 possible curve inputs. It also checks
350 updates of JSON/binary continuation, pending controls and invalid-state
rejection. These are instruction comparisons for the fade component, not an
emulated DSP or a complete original-game audio comparison.

Engine tests cover composing independent scene gains with pause, preserving
the track cursor/loop/user volume, removal, paused/backend-free updates, and
F1 effect-stop behavior. Audio-backend tests cover replaying an effect in the
same frame after F1. The muted world test uses real prepared audio and the
production capsule/hologram, including binary/RNG continuation and cleanup.
Its older imported Sponge fixture has no declared music; `--capsule-audio`
explicitly precaches and starts looping native X2 music 12 solely as the
continuing background track under test. This does not claim that track is
the fixture level's own declared music. Runtime results and hashes belong in
[the host receipt](x3-capsule-audio-host.json).

After building `tests/XSharp.LevelSmoke/XSharp.LevelSmoke.csproj` and the
Sandbox, reproduce an accepted blue scene with the hidden, muted host:

```powershell
$content = (Resolve-Path XSharp.LevelSandbox/bin/Debug/net9.0-windows7.0).Path
$hostDll = (Resolve-Path tests/XSharp.LevelSmoke/bin/Debug/net9.0-windows7.0/XSharp.LevelSmoke.dll).Path
$map = (Resolve-Path XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel).Path
$packages = 'X1', 'X2', 'X3' | ForEach-Object { "--asset-package=$content/XSharp.Assets.$_.dll" }
$env:XSHARP_PHYSICS = 'x3'
dotnet $hostDll $map 0 --capsule-world --capsule-audio "--content-root=$content" @packages
```

Add `--capsule-audio-abort` for owner cleanup; `--capsule-mixed-armor` for the
mixed blue scene; or `--capsule-world-sequence=HelmetChip` with optional
`--capsule-world-refuse` for the pink admission branches. For pause, replace
`$map` with `--penguin` and the capsule options with `--demo-native-music` plus
one of `--native-pause-x1`, `--native-pause-x2` or `--native-pause-x3`.
These hosts mute their sound channels before initialization and disable console
auto-configuration; they do not launch or alter BizHawk.

JSON artifact SHA256 values in that receipt use UTF-8 text with universal
newlines normalized to LF. Binary and audio file hashes use raw bytes. Retained
CPU/SPC span hashes always use their original raw bytes.

The final 2026-12-02 run passed 5,483 engine tests (34 existing skips), 105 audio
tests (7 existing skips), both regeneration checks and all eight muted host cases:
blue capsule, pink capsule, refusal, mixed armor, interrupted scene, and X1/X2/X3
pause. Engine and Sandbox binaries match. The independent audio ramp is still
in progress at the tested X1/X2 visual returns (50/51 updates), but finishes
before the X3 return (66 updates). The host checks every closing/post-return
gain against the source-validated envelope rather than imposing one game's
visual duration on the other menus. Original-game DSP/audio-output equivalence
and the broader armor/capsule goal remain unproven and incomplete.
