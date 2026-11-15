# Native audio duplicate investigation

The initial collection replayed every common effect after separate native bank
uploads for each music/stage context. Bank transfers take different amounts of
time. Saving a quiet baseline after each transfer preserves different SPC/DSP
timer, interpolation and noise phases. Exact WAV hashing consequently retained
many byte variants of the same effect. The initial X1 collection had 1,939
stored effect clips for 3,608 audible context/command references; this was not
a count of 1,939 distinct original effects.

Measured examples before the correction: X1 commands $01/$04/$11/$13/$1E
produced 16/15/16/16/15 distinct hashes across 22 contexts. Command $01 varied
between 11,002 and 11,005 stereo sample frames. No shared non-null pointer was
found across different command IDs in X1's common native effect directory;
repeated context captures, rather than proven pointer aliases, were the issue.

## Correction

Every SFX extraction process now boots the identical driver/common-bank harness,
waits for the same quiet baseline and saves that canonical state. The selected
context's static ROM resource blocks are applied to the serialized SPC RAM,
in native upload order, without running extra emulated cycles. CPU registers,
SPC execution/timers, DSP state, noise and host capture timing remain identical.
The ordinary native CPU/APU command handshake and sequencer still render each
effect; there is no approximate synthesis or waveform averaging.

The Snes9x snapshot is parsed by tagged blocks, never by searching raw memory for
a coincidental signature. The `SND` block begins with 64 KiB of SMP RAM. Before
patching, the common effect/sample resource payloads must match the original ROM.
Only the known static resource region may change. X1 begins at $0DB0, X2/X3 at
$0DD0; these include inactive music buffers such as X2's inherited dummy preset
$2A. The driver, low RAM, I/O, timers and DSP serialization remain untouched.

Schema-2 SFX manifests record `captureProfile: canonical-apu-v1` and the hash
of the baseline before overlays. The asset verifier requires that hash to be
identical across all SFX contexts of one game. Resume rejects old schema/profile
captures. Exact SHA256-based sharing then removes true duplicate payloads while
preserving any real waveform change caused by a different program or instrument.
No perceptual threshold, rounding, resampling or normalization is used to merge
effects. Music aliases with exactly equal payloads share a named WAV too.

## Validation

- Twelve unit tests cover ROM/bootstrap/PCM behavior and the new state parser,
  preservation of every byte outside requested resource writes, ordered overlays,
  duplicate/truncated blocks, mismatched common resources and low-RAM rejection.
- Actual X1 commands $01/$04/$11/$13 produced identical WAV hashes in Common,
  Song-$11 and Song-$12 profiles; their baseline hashes also matched.
- Actual X2 command $70 still differed between effect overlays $57 and $58,
  verifying that genuine program variants survive the correction.
- Actual X2 inherited preset-$2A dummy banks rendered through the corrected
  static-region bounds without patching execution state.

The current complete inventory and round-trip checks are recorded in
`native-audio-assets-validation.json` and `native-audio-assets-checks.md`.
Native loop detection, descriptive naming and original checkpoint-to-overlay
associations remain separate work; this change does not claim hardware parity.

## Upstream format references

- [Snes9x tagged snapshot blocks](https://github.com/snes9xgit/snes9x/blob/master/snapshot.cpp)
- [SMP RAM and execution state serialization](https://github.com/snes9xgit/snes9x/blob/master/apu/bapu/smp/smp_state.cpp)
- [APU/SMP/DSP state composition](https://github.com/snes9xgit/snes9x/blob/master/apu/apu.cpp)

The C# interoperability/parser implementation is independent; no emulator
implementation source or native core binary is bundled with the tool.
