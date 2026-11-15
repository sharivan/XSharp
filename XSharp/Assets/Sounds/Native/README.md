# Native ROM audio assets

This local collection is rendered by XSharp's standalone AudioExtractor from the
supported USA Mega Man X, X2 and X3 ROMs. Games remain separated:

```
Native/
  X1/ (and X2/, X3/)
    source-catalog.json
    Music/manifest.json
    Music/x1-music-XX.wav
    Sfx/Common/manifest.json
    Sfx/Song-XX/manifest.json
    Sfx/Overlay-XX/manifest.json (X2/X3)
    Sfx/Clips/<sha256>.wav
```

Music filenames use hexadecimal native preset IDs. Each effect context manifest
maps its native command IDs to shared PCM16 stereo WAVs. Equal hashes share a
clip only within the same original game. Source catalogs retain native sequence
aliases, ordered banks and non-null effect pointers. Silent commands remain in
the manifests with `end: no-audio` and no invented sound file.

Effects use the `canonical-apu-v1` capture profile: every context starts from the
same quiet CPU/SPC/DSP state, with only static ROM resources overlaid. Equal
effects therefore share an exact WAV instead of accumulating differences caused
by bank-upload timing. Genuine waveform changes remain separate. Music presets
with equal WAV payloads also share one file; use each preset's manifest mapping.

Song contexts preserve their native bank lists. Additional `Overlay-XX`
contexts combine the instrument banks of preset 12 with each stage effect bank;
their original level/checkpoint associations are not inferred by this import.

The source ROM and emulator core are needed only for import. Playback uses the
normal engine API, for example:

```csharp
engine.PrecacheSound("X1 native music 1E", @"Native\X1\Music\x1-music-1E.wav");
```

For an effect, resolve `entries[].file` relative to the selected context's
manifest folder, then supply the resulting path relative to `Assets/Sounds`.
The existing named sounds/music are not automatically remapped to numeric IDs.

Reproduce with `tools/Import-NativeAudio.ps1`; verify with
`tools/Test-NativeAudioAssets.ps1`. The importer captures up to 180 seconds per
music preset and 15 seconds per effect. Naturally silent tails are trimmed;
looping clips may end at the duration cap. These are bounded recordings with
no detected loop tags, so the duration limit is not a seamless loop point.
Catalog coverage does not certify every live gameplay bank combination or
sample-for-sample hardware parity. ROMs and the external native core are not
included. All original audio remains the property of its respective owners.
