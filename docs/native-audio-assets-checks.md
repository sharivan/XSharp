# Native audio validation: schema 3

The 2026-11-15 single-cycle FLAC extraction supersedes the fixed-duration WAV
collection. The machine-readable inventory is `native-audio-assets-validation.json`.

| Game | Music files | Effect files | Total files | Encoded bytes | Loop references |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 33 | 135 | 168 | 147,874,237 | 27 |
| X2 | 31 | 180 | 211 | 71,262,404 | 26 |
| X3 | 32 | 144 | 176 | 88,962,178 | 29 |
| Total | 96 | 459 | 555 | 308,098,819 | 82 |

All 11,660 catalog requests remain accounted for: 11,491 audible references and
169 silent entries. The 98 audible music presets comprise 82 loop references
and 16 finite-track references. X2 presets $19/$2B and X3 $28/$30 share exact
PCM and loop definitions. No music export reaches the 1800-second safety cap.
Effect captures retain their 15-second cap; 44/86/102 X1/X2/X3 catalog entries
reach that limit. Counts describe stored exact variants, not perceptually
distinct sounds or exhaustive coverage of all runtime resource combinations.

Validation performed:

- Nineteen tests passed with `XSHARP_TEST_FFMPEG` set, including actual
  WAV/FLAC/MP3 codec round trips, native repeat/break/rhythm/tempo analysis,
  combined voice periods, WAV `smpl` metadata, canonical state and ROM bounds.
- The complete verifier decoded every unique FLAC and checked lossless PCM
  SHA256, encoded SHA256, rate, frame count, all catalog references, canonical
  state consistency, loop bounds/endpoints and orphan/duplicate files.
- Staged, installed and normal Release build collections produced identical
  reports: SHA256 `36086D4F2E60C45124735A3E1A75DDDF5FDE4CE112E8C35DC2996FA242EB9C38`.
- A real X1 music export also passed MP3 decoding at 44100 Hz with rescaled
  loop coordinates. Native FLAC decoded through NAudio MediaFoundationReader
  at 32040 Hz stereo without opening a playback device.
- `dotnet build XSharp/XSharp.csproj -c Release` passed, with the existing
  unused `Sprite.MoveEvent` warning. Obsolete generated output was removed
  before the build and the complete copied collection was verified afterward.

Loop coordinates derive from native sequence control flow on a 512-native-sample
grid, approximately 16 ms at 32040 Hz. They are not sample-exact DSP echo/noise
recurrences. Compound voice cycles can span multiple melody repeats. See
`native-audio-loops.md` for the precision boundary and original-code references.

`native-audio-reextraction-regression.json` is historical schema-2 evidence;
its previous payload equality checks do not apply to schema-3 music, whose
canonical restart, duration and encoding intentionally changed. Its original
audio-bearing reference commit was removed by the authorized local history
cleanup. Current validation relies on the regenerated collection and report,
not on the availability of old audio blobs in Git.

Generated per-game files remain in ignored local directories. History cleanup
retains tool source and non-audio code trees; `audio-history-cleanup.json`
records the checks and storage reduction. No remote push or fetch was performed.
