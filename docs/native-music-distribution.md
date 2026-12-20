# MP3 music distribution

Executable hosts request `XSharpNativeMusicFormat=mp3` when importing
`build/NativeAudioAssets.targets`. Canonical local extraction remains lossless
FLAC. Ordinary effects retain their original files and PCM. Stage music and
reviewed musical effects (X1 AE, X2/X3 5B capsule themes) are distributed as
44,100 Hz LAME VBR MP3, quality 2 by default.

Parallel builds use a shared MSBuild target in `build/NativeAudioExtractor.proj`.
It builds the tool once per build graph under `build/obj/native-audio-tool`,
isolated from the solution's own AudioExtractor outputs. Each game still runs
its own distribution pass. This private tool build excludes Git revision
metadata and Source Link so unrelated gameplay commits leave the DLL hash
stable. Changes to the extractor code or embedded data still invalidate the
cache. The normal standalone tool retains its usual version metadata.
Setting `XSharpNativeAudioExtractorPath` to a
prebuilt DLL bypasses the tool build, as in release CI. Source-format builds
and builds without manifests do not need the tool.

Conversion occurs during build/publish. Playback still decodes once during
level precache into the normal PCM cache. MP3 is lossy; exact original PCM
remains available in canonical FLAC. Runtime needs no encoder, extractor or ROM.

## Build and regeneration

Provide FFmpeg through `XSHARP_FFMPEG`, `XSharpNativeMusicEncoder`, the existing
local AudioExtractor encoder installation, or PATH. Missing encoders fail the
build explicitly. The release workflow installs FFmpeg on its build runner.

```powershell
dotnet build XSharp.LevelSandbox/XSharp.LevelSandbox.csproj -c Release
dotnet build XSharpDemo/XSharpDemo.csproj -c Release
```

`XSharpNativeMusicQuality` accepts LAME VBR values 0..9 (lower is higher quality).
`-p:XSharpNativeMusicFormat=source` retains the canonical format. Reusable targets
default to `source`; executable projects opt in to MP3. Penguin's Demo still
excludes foreign games and bulk native Music banks, using its declared existing
OST (Chill Penguin, Boss Intro, Boss Battle and Boss Defeated) plus X1/common
effects and its capsule theme. The six authored fortress tracks stay out of
the Demo build and publish lists. Fortress bosses prepare their shared cues
independently of Penguin and Jedi Sigma. Sandbox includes all selected
games. The engine library does not propagate native audio transitively.
The Demo mounts the X1 effects and metadata from `XSharp.Assets.X1.dll`.
Only the shared README remains under its loose `Assets/Sounds/Native`.
Sandbox retains loose audio for all three games.

Prepare the sparse overlay separately with the standalone tool:

```powershell
dotnet run --project AudioExtractor -c Release -- --prepare-distribution XSharp/Assets/Sounds/Native --output XSharp/Assets/Sounds/NativeMusicMp3/manual-all --games X1,X2,X3 --mp3-quality 2
```

Add `--effects-only` for capsule music without bulk stage tracks. Output must
be absent or a cache owned by this tool, outside the source root. Ignored
`NativeMusicMp3` caches separate game scope, stage music inclusion and quality.
Fingerprints include tool, source manifests and encoder hashes. Cached outputs
are hash-checked before reuse; corrupt payloads rebuild. Locking and staged
publication prevent partial caches.

Each waveform is verified against its lossless PCM and encoded hash before
conversion. Context aliases share one converted file. Changed manifests and
matching clip sidecars reference MP3 names, hashes, decoded lengths and rescaled
loop coordinates. Build/publish replace only validated source-relative paths
and remove obsolete converted waveforms instead of shipping both formats.
Canonical sources and ordinary effects are never rewritten.

The X1/X2/X3 profile assemblies embed only their reusable effects, with the
same converted capsule themes as the loose distribution. Bulk native stage
music is available from the host's loose Music directory, so Penguin's X1
profile assembly no longer hides the entire soundtrack inside its DLL. This
also prevents embedded lossless manifests from overriding the MP3 manifests.

## Loop audit and current limits

The conversion preserves each intro and one declared loop, rescaling from
32,040 to 44,100 Hz. Endpoints address gapless decoded PCM frames, with an
exclusive end. A source tail after that endpoint is omitted and counted in
`distributionTrimmedSourceFrames`. Regressions cover this synthetic case.
The current real sources had no such extra frames; no native sequence was
silently shortened during this conversion.

```powershell
python tools/parity/audit_native_music.py --report native-music-boundaries.json
python tools/parity/audit_native_music.py --native-root XSharp.LevelSandbox/bin/Release/net9.0-windows7.0/Assets/Sounds/Native --report distributed-music-boundaries.json
dotnet AudioExtractor/bin/Release/net9.0/XSharp.Tools.Audio.dll --verify-assets XSharp/Assets/Sounds/Native --ffmpeg $env:XSHARP_FFMPEG --report canonical-audio.json
dotnet AudioExtractor/bin/Release/net9.0/XSharp.Tools.Audio.dll --verify-assets XSharp.LevelSandbox/bin/Release/net9.0-windows7.0/Assets/Sounds/Native --ffmpeg $env:XSHARP_FFMPEG --report distributed-audio.json
```

The static audit compares all 101 presets with current ROM sequence analysis,
including voice timing and tempo values. It rejects extra frames after loop
endpoints, capped music and mismatched native loop ticks. It also integrates
tempo changes to verify both PCM boundaries independently of the declared file
length, catching a duplicated cycle even if the manifest ends there. Actual encoded hashes
and full decoded lengths are checked separately by `--verify-assets`.

The 2026-12-16 local audit checked both FLAC and Sandbox Release MP3 manifests.
The driver advances in 512-frame steps at 32,040 Hz. After quantizing in the
native domain, the MP3 loop start uses the nearest sample at 44,100 Hz. The
exclusive endpoint includes the last resampled interval. Rounding both up
incorrectly rejected X1 preset $11. The check requires exact sample indices
and validates the retained native frame count when supplied.

| Game | Looped | Finite | Silent | Unique music files | FLAC bytes | MP3 bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 27 | 6 | 0 | 33 | 142023314 | 48595511 |
| X2 | 26 | 6 | 2 | 31 | 63829971 | 19977224 |
| X3 | 29 | 4 | 1 | 32 | 80092176 | 23140148 |

All 82 looped entries matched a single joint cycle after the intro in both
formats. SHA-256 and stereo PCM frame counts from separate FFmpeg decodes
matched all referenced files. Counts exclude the authored OST and capsule
themes stored under Sfx. No re-encoding or trimming was necessary.

Long X1 sequences 19, 27 and 2D have differing native voice periods. The
[original driver review](native-music-driver-review.md) retains source and
original-driver cursor observations. A repeated melody does not prove all voices
can restart there. The shortest perceptual loop, isolated-voice audibility and
sample-exact DSP recurrence remain unproven.

Future compact native-resource playback is recorded in
[the native audio runtime roadmap](native-audio-runtime-roadmap.md).

## Penguin release checks

The 2026-12-20 timing audit repeated the 101-preset comparison above with
the same byte counts and no trailing frames. No source music was cut.
A separate SHA-256 comparison found 295 loose files identical to resources
already in the X1 assembly. The player also requested a legacy X2 WAV even
for the strict X1 launch. When that WAV is absent the semi-charged sound
alias now resolves X1 common command $04 through the native manifest.

| Loose Demo audio | Bytes |
| --- | ---: |
| Previous Release tree | 25,053,663 |
| Duplicate X1 resources removed | 7,782,763 |
| Legacy X2 shot removed | 73,508 |
| Remaining Debug, Release and Release publish trees, each | 17,197,392 |

These figures count uncompressed files under `Assets/Sounds` only. Each
verified output has 41 X1 WAVs, four authored tracks and the shared README.
The release check opens the X1 assembly, checks required manifests and
hashes the clips named by its common manifest. It rejects duplicate loose
banks and foreign audio. The Sandbox validation still checks loose manifests.

For incremental builds and publishes, the Demo compares known former files
with their source or converted counterparts by relative path and SHA-256.
It removes matching copies only. The native cleanup requires the X1 assembly.
Modified files and directories containing the Sandbox assembly are preserved.
Run `python -m unittest tools.tests.test_release_package_policy` for temporary
build and publish fixtures and negative release checks.

The local Release build and publish both contained four authored tracks
(5,024,510 bytes). Sandbox retained all ten (17,696,224 bytes). These legacy
OST files are counted separately from the native music conversion in the
[distribution report](native-music-distribution-validation.json).

After building the Demo, run the muted room and audio checks against its own
reduced asset tree. The first test covers the semi-charged shot, restored effects and
the slide cue at update 51 after 50 silent wind-up updates.
The second enters the boss room, checks both tracks, defeats Penguin and
returns to checkpoint zero. The separate fortress probe checks Sigma intro
and battle loop coordinates and a 180-frame state round trip.

```powershell
$demo = (Resolve-Path XSharpDemo/bin/Release/net9.0-windows7.0).Path
$env:XSHARP_MUTE_AUDIO = '1'
$env:XSHARP_BUSTER = 'x1'
$bank = Join-Path $demo 'XSharp.Assets.X1.dll'
dotnet run --project tests/XSharp.LevelSmoke -c Release -- --penguin 0 "--content-root=$demo" "--asset-package=$bank" --penguin-native-audio
dotnet run --project tests/XSharp.LevelSmoke -c Release -- --penguin 2 "--content-root=$demo" "--asset-package=$bank" --boss-victory
dotnet run --project tests/XSharp.BosspiderSmoke -c Release
python -m unittest tools.tests.test_release_package_policy
```
