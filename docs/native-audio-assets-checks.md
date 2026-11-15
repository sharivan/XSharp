# Native audio asset import validation

The 2026-11-15 local import uses the source ROM/core hashes recorded in each
manifest. `native-audio-assets-validation.json` contains the complete source
inventory: 98 music WAVs, 6,189 stored effect WAVs and 2,866,523,276 WAV bytes.
These are context-dependent byte variants, not distinct-sound counts. Every
one of the 11,660 selected catalog requests is accounted for: 11,491 audible
references and 169 silent entries.

Checks performed:

- `dotnet test AudioExtractor.Tests -c Release`: eight tests passed.
- `tools/Test-NativeAudioAssets.ps1`: every WAV header, stereo PCM16 framing,
  sample count, sample rate, SHA256, catalog/context mapping and reference passed;
  no orphan source WAVs were found.
- Verifier negative fixtures rejected both an altered PCM payload and a damaged
  RIFF signature; valid fixtures with shared effect references passed.
- Actual stage-bank extraction with the current tool succeeded for X2 overlay
  $63 and X3 overlay $61, including command $70 and numeric bank manifest arrays.
- Source ROM SHA1 remained equal to the pinned supported hashes after import.
- `dotnet build XSharp/XSharp.csproj -c Release -p:OutDir=D:\XSharpNativeAudioValidation\`
  passed with zero errors and the existing unused `Sprite.MoveEvent` warning.
  The complete asset verifier also passed against that fresh build output,
  producing the same per-game inventory and hashes as the source collection.
- NAudio `MediaFoundationReader`, the decoder used by the D3D9 sound factory,
  opened `x1-music-10.wav`, `x2-music-11.wav` and `x3-music-11.wav`; each yielded
  4096 decoded bytes at 32040 Hz stereo without an audio playback device.

Music recordings are capped at 180 seconds; effects at 15 seconds. No exact loop
endpoint or hardware sample-parity claim follows from these checks. Additional
`Overlay-XX` contexts explicitly use preset $12's instrument subset with the
selected effect-script bank; original level/checkpoint associations remain
separate research. Song contexts retain their native ordered bank lists.
