# Native audio asset re-extraction validation

The 2026-11-15 canonical re-extraction replaces the initial redundant collection.
`native-audio-assets-validation.json` records 97 physical music WAVs, 459 stored
effect WAVs and 1,961,600,724 WAV bytes. There are still 98 audible music preset
references: X3 presets $28/$30 share an identical file. All 11,660 selected
catalog requests remain accounted for: 11,491 audible references and 169 silent
entries. No context or command mapping was removed to reduce the file count.

| Game | Old effect WAVs | Canonical effect WAVs | Music WAVs |
| --- | ---: | ---: | ---: |
| X1 | 1,939 | 135 | 33 |
| X2 | 2,345 | 180 | 32 |
| X3 | 1,905 | 144 | 32 |

The total drops from 6,287 to 556 WAV files, saving 904,922,552 WAV bytes. Counts
are stored byte-unique clips per game, not a guarantee of perceptually distinct
sounds. The former counts remain documented in Git and the deduplication research.

Checks performed:

- `dotnet test AudioExtractor.Tests -c Release`: twelve tests passed, including
  tagged-state parsing, static-resource bounds, baseline/source preservation and
  native upload order.
- `tools/Test-NativeAudioAssets.ps1`: complete staged and installed collections
  passed WAV headers, PCM16 stereo framing, frame counts, rates, SHA256,
  source/context mappings and orphan/duplicate payload checks. Every SFX context
  of one game has the same pre-overlay canonical state hash.
- `native-audio-reextraction-regression.json`: all 101 music preset entries and
  372 common-effect commands retained their previous payload hashes (including
  unchanged silent entries). Thus 98 audible music presets remain available.
- X1 commands $01/$04/$11/$13 have the same exact WAV hash in all 22 contexts;
  they also match probes with different preceding requests.
- X2 command $70 differs between overlays $57/$58, preserving actual program
  variants. X2's inherited preset-$2A dummy banks pass the static-resource bounds.
- Earlier decoder checks used NAudio `MediaFoundationReader` on one music WAV
  per game at 32040 Hz stereo; those payload hashes remain unchanged.

The old generated native-audio build cache was removed before rebuilding, so
obsolete clips are not retained alongside the new collection in the engine's
standard Release output. `dotnet build XSharp/XSharp.csproj -c Release` passed
with zero errors and the pre-existing unused `Sprite.MoveEvent` warning. The
complete verifier also passed against `XSharp/bin/Release/net9.0/Assets/Sounds/Native`;
its report was byte-identical to the staged and installed source reports.

Music remains capped at 180 seconds and effects at 15 seconds. No automatic exact
loop endpoint or hardware sample-parity claim follows from these checks.
Additional `Overlay-XX` contexts use preset $12's instrument subset plus the
selected effect-script bank; original level/checkpoint associations remain
separate research. Song contexts retain their native ordered bank lists.
