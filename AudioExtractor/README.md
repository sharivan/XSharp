# Original SNES audio extraction

`AudioExtractor` is an independent .NET 9 console project and reusable
`XSharp.Tools.Audio` API. It has no dependency on the engine, graphics, audio
playback devices, BizHawk, MegaEDX or the other extraction tools. It accepts a
locally supplied supported ROM and a Snes9x libretro core, then renders the
original SPC700/DSP driver into ordinary **PCM16 stereo WAV** files. The output
sample rate is the core's reported rate (32040 Hz in the validated core).

## Run from cmd

Install the external core once (Windows x64):

```cmd
powershell -NoProfile -File tools\Get-AudioExtractorCore.ps1
```

The helper downloads from the official Libretro buildbot into
`%LOCALAPPDATA%\XSharp\AudioExtractor\core`, refuses to overwrite an existing
core, and saves its source URL and SHA256. That native binary is not bundled or
relicensed by XSharp; Snes9x's own license applies. Alternatively provide a
compatible core built from its official sources.

Extract music (defaults: the game's reviewed song-ID range, up to 180 seconds):

```cmd
dotnet run --project AudioExtractor -- --rom "C:\ROMs\Megaman X (USA).sfc" --core "%LOCALAPPDATA%\XSharp\AudioExtractor\core\snes9x_libretro.dll" --output "D:\XSharpAudio\X1\music" --music
```

Extract sound effects (defaults: command candidates 1..176, up to 10 seconds):

```cmd
dotnet run --project AudioExtractor -- --rom "C:\ROMs\Megaman X (USA).sfc" --core "%LOCALAPPDATA%\XSharp\AudioExtractor\core\snes9x_libretro.dll" --output "D:\XSharpAudio\X1\sfx"
```

Use the X2 or X3 ROM instead for those games; the game/revision is identified
from headerless SHA1. Both headered and unheadered inputs are supported. Known
revisions: X1 USA 1.0 / Rev 1, X2 USA, X3 USA. Unsupported hashes are rejected
before emulation; source ROM files are never modified.

`--ids 4,17,19` selects decimal IDs; filenames use hexadecimal (04, 11, 13).
`--music --ids 30 --seconds 240` renders song 1E for up to four minutes.
Output directories must be empty. `--banks 66,71` explicitly uploads additional
SPC instrument banks before extraction, for example X1 battle overlays 42/47.
Those banks depend on the game/stage; this is not an automatic stage-bank catalog.
Bank block bounds/termination are checked before entering the native loader.

Publish the console executable:

```cmd
dotnet publish AudioExtractor -c Release -r win-x64 --self-contained false -o "%LOCALAPPDATA%\XSharp\AudioExtractor\app"
```

## What is extracted

Each non-silent item produces `x1-music-1E.wav` or `x1-sfx-11.wav` (equivalent
prefixes for X2/X3). `manifest.json` records ROM/core hashes, core version,
original queue location, capture duration, sample count, trimmed initial
silence and WAV SHA256. Effects stop after one second of silence, or at their
requested cap; silent effect candidates stop after three seconds. Music always
runs for the requested cap to preserve internal pauses. Leading/trailing digital
silence is trimmed with a four-unit PCM threshold. The source timing removed
from the beginning remains recorded in sample frames.

This is synthesized audio, not just BRR instrument samples or MIDI. Music and
SFX have separate paths: an in-memory replacement of the initial game task runs
the ROM's original driver upload, common banks 0/1/2, optional overlay banks and
music dispatcher, then yields frames without executing gameplay. SFX requests
use the original WRAM ring and CPU/APU handshake. Each effect restores a clean
baseline; each song reloads a private ROM image. This prevents logo/intro sounds
and later gameplay events contaminating the output. No GPU/window is created.

The signature matcher verifies the queue routine's register-save/restore and
ring-index operations, plus the reviewed ROM hash. Native bootstrap signatures
locate the original task entry, frame-yield routine, SPC uploader and music
loader. Tables/addresses are revision-specific; this is not a general SNES ripper.

## Explicit boundaries

- Song candidates: X1 10..30, X2/X3 10..31 (hex). Silent/control entries remain
  in the manifest without inventing a title or a WAV.
- Effect IDs include aliases, reserved commands and sounds that need a stage's
  instrument overlay. Naming every sound and mapping every stage bank is still
  separate research. The tool does not certify complete game audio coverage.
- `duration-limit` means a bounded recording, **not a detected loop endpoint**.
  Automatic exact loop-point detection and `smpl` loop tags are not implemented.
  Increase `--seconds` for longer recordings. Do not treat a cutoff as seamless.
- Native rendering uses the supplied core. This is not a sample-by-sample
  certification against an actual SNES or BizHawk.
- Extraction stays local. ROMs, extracted WAVs and the external core are not
  distributed with this repository. HunterBaseStudio can reuse the neutral API;
  no editor integration is claimed here.

## Research and validation

The review of the three recompilation hosts found minimal SPC upload adapters,
not an HLE replacement of the Capcom sequencer: their current comments route
real execution through the framework's SPC core. Only the architecture was
consulted; no noncommercial host code was copied into this tool.

Pinned references:

- [X1 adapter, 16cf34f](https://github.com/mstan/MegaManXSNESRecomp/blob/16cf34fc17e75225bc38bf20933530e7089aec5f/src/mmx_spc_player.c)
- [X2 adapter, 622aa88](https://github.com/mstan/MegaManX2Recomp/blob/622aa882881a07c8238ce17a14381c7d75a979d7/src/x2_spc_player.c)
- [X3 adapter, 11fd733](https://github.com/mstan/MegaManX3Recomp/blob/11fd7339d8005657130e35e33a7aec5a9ab9f1bb/src/x3_spc_player.c)
- [X1 effect cache and instrument overlays](https://github.com/mstan/MegaManXSNESRecomp/blob/16cf34fc17e75225bc38bf20933530e7089aec5f/src/mmx_boss_rush_audio.c)
- [Official Snes9x libretro implementation](https://github.com/snes9xgit/snes9x/blob/master/libretro/libretro.cpp)

`dotnet test AudioExtractor.Tests` checks native signature rejection, bootstrap
instruction generation/source preservation, PCM framing, signed sample encoding
and silence bounds. Local ROM/core integration results are recorded separately
in `docs/audio-extractor-validation.json`.
