# Original music driver review (2026-12-04)

The long X1 compound cycles are also present in the original SPC control flow.
Do not shorten these assets at one melody's boundary: the other voices would
restart at a different phase. This investigation does not prove that every
phrase is perceptually distinct, or that the existing joint period is the
shortest possible audible loop.

## Native source rules

Read-only bank0 extraction from the three supported local ROMs was inspected.
The [source receipt](parity/native-music-driver-source.json) identifies revisions,
SPC addresses and relevant instructions. Instruction mnemonics were checked
against the [Snes9x SPC700 disassembler](https://github.com/snes9xgit/snes9x/blob/master/apu/bapu/smp/debugger/disassembler.cpp).

* X1's dispatcher is at `$08BB`; X2/X3 use `$08C2`. For commands `$04..$1F`
  the dispatcher reads an operand before entering the handler. Even `$1E/$1F`,
  whose handlers immediately return, consume that byte. The previous analyzer
  treated both as zero-operand commands and could interpret data as events.
* Header entries0..7 initialize channels7..0. The music update visits channels7..0,
  so the last header entry wins conflicting tempo writes at the same sequence
  time. `MusicVoice.Voice` remains the header entry for metadata compatibility;
  the new native probe reports both indices explicitly.
* Repeat commands `$0E..$11` load an empty counter and jump; only later visits
  decrement it, falling through at zero. The operand is **additional repeats**,
  so the existing count+1 interpretation is correct. Conditional exits
  `$12..$15` fire when the stored counter is1, clear it and apply the exit flags.

The two analyzer corrections have synthetic regression tests. Static analysis
was rerun for all101 music presets:33 X1,34 X2 and34 X3. No intro, period, end
tick or estimated duration changed. X1 preset2F's tempo-source attribution now
correctly names header7 instead of header0 at simultaneous equal-value writes;
its actual tempo values and duration are unchanged. The installed audio files
and loop coordinates were therefore preserved rather than recaptured needlessly.
The older installed manifest retains that historical tempo-source attribution.

## Muted original-driver observations

`NativeMusicLoopProbe` loads the original static banks over a quiet canonical
Snes9x state and issues native music restart `$FB`. Each report compares two
5,500-frame captures from that same state. All three cursor/volume controls
matched. These are original-driver experiments, not XSharp playback simulations.

| X1 preset | Header entries / native channels | Observed backward GOTO intervals |
| --- | --- | --- |
| [19](parity/x1-native-music-loops/19.json) | header0/channel7 versus header4/channel3 | 1,861 versus2,031 SNES frames |
| [27](parity/x1-native-music-loops/27.json) | header0/channel7 versus header4/channel3 | about415 versus441 frames |
| [2D](parity/x1-native-music-loops/2D.json) | header1/channel6 versus header7/channel0 | 461–462 versus475–477 frames |

The associated sampled volume registers were nonzero. This contradicts the
hypothesis that the anomalous periods arise solely from an analyzer repeat-count
error, and establishes different native cursor phases in these fixtures. It does
not establish isolated-stem audibility, echo/noise recurrence, waveform equality
or a perceptually minimal period. Some GOTO boundaries were missed between
snapshots; the complete reports retain those gaps instead of replacing them
with inferred events. Do not derive exact sequence tick counts from these rounded
frame intervals.

Reproduce with the standalone tool, a supported user-owned ROM and Snes9x core:

```cmd
AudioExtractor --rom "C:\ROMs\Megaman X (USA).sfc" --core snes9x_libretro.dll --probe-music 25 --probe-frames 5500 --report music19.json
AudioExtractor --rom "C:\ROMs\Megaman X (USA).sfc" --core snes9x_libretro.dll --probe-music 39 --probe-frames 5500 --report music27.json
AudioExtractor --rom "C:\ROMs\Megaman X (USA).sfc" --core snes9x_libretro.dll --probe-music 45 --probe-frames 5500 --report music2D.json
```

No emulator window, audio device or gameplay scene transition is involved. The
reports retain core version/hash and ROM/state hashes. The probe may also be
used with supported X2/X3 ROMs; the three full observations above are X1 only.

## Remaining optimization boundary

The earlier fixed-duration repeated-loop recordings and redundant music aliases
have already been replaced by sequence-bounded, deduplicated assets. Penguin
demo packaging already omits unused native music. This review does not claim a
further reduction of the three compound tracks. A shorter faithful representation
would need stronger phrase/audibility evidence or a separately designed layered
music format; arbitrarily trimming one flattened WAV/FLAC/MP3 would alter native
voice phase. Other active goal requirements remain open.
