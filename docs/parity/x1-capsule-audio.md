# X1 capsule theme loop and music return

The X1 Common effect AE is a musical sequence. Its 1536-tick period is 492544
PCM frames at 32040 Hz, or 15.372784 seconds. The previous asset ended at the
generic 15-second SFX limit, had no loop metadata and restarted about 373 ms too
early when requested with `loop:true`.

`MusicSequence.IsMusicEffect` now recognizes X1/AE as well as X2/X3/5B. Extraction
retains the complete first cycle, with start 0/end 492544 exclusive. The shared
clip, paired sidecar and 22 context manifests were regenerated, then renamed to
Dr Light Capsule Theme using the checked-in semantic name map. Media remain
local ignored regenerable assets. See `docs/native-audio-renames.json` for the
original and semantic filenames.

```powershell
tools/Repair-CapsuleTheme.ps1 -Game X1
dotnet run --project AudioExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --analyze-effect 174 --report sequence.json
```

The native hologram queues F6/02 when initialized, then F5/10 during dematerializing
at CPU 88:A8C0..A8E3, before the F1 animation marker stops effects. This requests a
smooth return of the stage track. The existing XSharp hologram routes these
commands through `NativeMusicFadeControl` on the stage channel while retaining
the track cursor. This change does not restart the stage song.

The [original-driver probe](x1-capsule-music-fade-probe.json) records 350 consecutive
APU snapshots from Snes9x 1.63 and the pinned USA ROM. It sends the reviewed
F6/02,AE,F5/10,F1 schedule to the original SPC driver. The accumulator rises
monotonically after F5, reaching full level at probe frame 315 after a frame 300
request. Effect stop is at 318. This establishes gradual restoration over about
16 APU ticks (roughly 256 ms), not an instantaneous volume switch.

```powershell
dotnet run --project AudioExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --core "$env:LOCALAPPDATA/XSharp/AudioExtractor/core/snes9x_libretro.dll" --probe-capsule-fade --report docs/parity/x1-capsule-music-fade-probe.json
```

The probe uses the original audio driver with a prepared bootstrap and muted
headless output. It does not measure the complete original gameplay scene,
CPU/APU sub-frame command latency or audible mixing equivalence. The retained
XSharp controller still approximates command handoff with two engine updates.
