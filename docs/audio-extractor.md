# Audio extraction

See [AudioExtractor](../AudioExtractor/README.md) for the console/API, supported
ROMs, official core setup, cmd examples and limits. It renders the native drivers
of X1/X2/X3 into PCM16 stereo WAV without initializing the XSharp engine.

The imported asset collection is under `XSharp/Assets/Sounds/Native`, separated
by X1, X2 and X3. `tools/Import-NativeAudio.ps1` regenerates it from locally
supplied ROMs; `tools/Test-NativeAudioAssets.ps1` verifies every catalog entry,
WAV header, sample count and SHA256. Source manifests retain the exact ROM/core
identity and capture caps. See `docs/native-audio-assets-validation.json` for the
recorded collection inventory.

Schema 3 replaces fixed-duration music exports with native sequence-loop/end
analysis and supports WAV/FLAC/MP3. Per-game generated assets/manifests now remain
local and ignored by Git; the previous audio-bearing local history was filtered.
See [single-cycle music and cleanup](native-audio-loops.md). Older numeric WAV
inventories below and in the deduplication investigation describe earlier runs.

The [canonical capture correction](native-audio-deduplication.md) removes
artificial duplicates caused by context-specific SPC/DSP timing. The collection
was re-extracted with identical effect baselines and retains 135/180/144 effect
WAVs for X1/X2/X3, with every original command/context mapping preserved. The
verifier rejects old capture profiles and divergent canonical baseline hashes.

Research for this import identified the original dispatcher's DB=$86 song
presets and the X2/X3 stage effect overlays ($57..$63 / $57..$61). The low
LoROM bank alias $09 must resolve like $89 when parsing upload pointers. X1's
effect command limit is $B1; X2/X3's is $80, with null common entries replaced
by stage-specific effect programs. Older 176-command-per-game preview counts
in `audio-extractor-validation.json` are historical broad scans, not counts of
distinct effects and not the defaults of the current catalog-based importer.
