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
stable. The distribution fingerprint uses the tool's DistributionCode
assembly metadata, derived from the target framework, project and C# sources.
Editing evidence in the embedded sound-name catalog changes the DLL but leaves
the conversion stamp intact. A build without the stamp falls back to hashing
the complete DLL. The standalone tool retains its usual version metadata.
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
The first conversion after upgrading a v1 cache rebuilds it once to record
per-track metadata. The v2 cache checks the conversion stamp, quality, encoder
hash, source root and manifest hashes. A full hit also checks the lossless
source hashes, clip sidecar paths, output hashes and override paths. A modified
source that disagrees with its manifest stops the build before publication.

When a manifest changes, the tool rebuilds the affected metadata in a staging
directory. It copies a previous MP3 only if the source path and bytes, declared
PCM hash, sample rate, frame count, loop, conversion stamp, encoder and quality
still match and the output hash checks out. A changed loop or damaged MP3
therefore requires encoding just that track. Publication still swaps the whole
package under the existing cache lock.

The build log distinguishes three fields.

- `convertedFiles` counts all unique MP3s in the package.
- `encodedFiles` counts tracks encoded during this invocation.
- `reused` means the entire package was valid. A metadata-only refresh can
  report `reused=false` and `encodedFiles=0`.

Run `dotnet test AudioExtractor.Tests -c Release` and
`python -m unittest discover -s tools/tests -p test_native_audio_distribution.py`
with FFmpeg installed to exercise source corruption, cache repair, changes to
loop points and quality, catalog edits, and the actual build and publish targets.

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

## Authored music packaging and playback verification

The ten older OST files use their own timing, separate from the extracted
stage banks. Seven contain the same size ID3v2.4 APIC frame. Neither Windows
host uses that cover art. `build/AuthoredMusic.targets` substitutes intermediate
copies under each host's obj directory after its own file exclusions, for
both build and publish. The original MP3s remain intact. The task drops
only a single picture frame in a plain ID3v2.4 tag and updates its size.
Text, padding, encoder delay metadata and MPEG audio are preserved. Other
tag versions, flags, invalid sizes and multiple pictures pass through.

| Host OST only | Tracks | Previous bytes | Current bytes | Saved |
| --- | ---: | ---: | ---: | ---: |
| Penguin Demo | 4 | 5,024,510 | 4,547,158 | 477,352 |
| LevelSandbox | 10 | 17,696,224 | 14,354,760 | 3,341,464 |

These are file sizes before archive compression. The Demo tracks form a
subset of the Sandbox tracks. Whole-file SHA-256 of the decoded PCM from
the engine's NAudio/NLayer backend matches for each source and package
pair. The synthetic release-policy test checks metadata and unchanged audio
bytes, including safe fallback when a tag cannot be rewritten.

The authored Penguin file decodes to 89.808 seconds with the engine decoder.
The stage loops at 83 seconds back to 50.152 seconds. The unused 6.808 seconds
are shorter than one 32.848-second period. Keep them for full-file playback
and saved positions. No new loop points were inferred from waveform similarity.

An offline diagnostic found a large waveform step in X2 preset $29.
The larger absolute channel difference from the last signed 16-bit sample
to the first loop sample was 18,928 units in the installed MP3, about 39.7
times the RMS first difference of the previous 100 ms across both channels.
An independent FFmpeg stereo PCM16 decode measured 15,379 units (39.0 times
RMS) in the source FLAC and 14,592 (49.81 times RMS) in the MP3. The step
already exists before distribution. The decoder-dependent size warrants
review but cannot establish a duplicated cycle or a new loop point.

The Wolf Sigma battle entry point used the ordinary 63.240-second boss track
with a 105.582-second end. Its existing 52.020 to 105.582 second range now
uses track 30, already registered in the Sigma precache. Ending a battle also
stops Jedi and Wolf Sigma cues when present, without stopping unrelated music.
This checks the music entry points only. It does not establish encounter timing.

For each of the 82 native loop entries (80 distinct MP3 paths) and eight
authored ranges the tests compare 37 PCM frames before and 241 after the
exclusive stop against direct decoded reads. One buffer crosses the boundary.
Other reads split immediately before, at and after it. They check the exact
cursor and active channel after wrapping. These checks verify transport,
not whether the waveform itself has an audible transient or whether a shorter
musical period is perceptually acceptable.

```powershell
$env:XSHARP_TEST_NATIVE_AUDIO = (Resolve-Path XSharp/Assets/Sounds/Native).Path
$env:XSHARP_TEST_NATIVE_DISTRIBUTION_HOST = (Resolve-Path XSharp.LevelSandbox/bin/Release/net9.0-windows7.0).Path
dotnet test XSharp.Audio.Tests -c Release --filter "FullyQualifiedName~NativeDistributionPackageTests|FullyQualifiedName~ExistingAuthoredMusicTimeRanges"
dotnet test XSharp.Tests -c Release --filter FullyQualifiedName~BossMusicTests
python -m unittest tools.tests.test_release_package_policy
```

## Embedded MP3 loop marks and native continuation

The standalone MP3 writer previously rounded both loop coordinates before
encoding. When the final resampling interval contained a fraction of a frame,
FFmpeg emitted that last sample. The exporter updated the JSON exclusive end
after decoding, leaving the earlier, shorter value in ID3 and the cache key.
The engine reads JSON. Consumers reading TXXX directly could drop one frame.

The EOF mark now uses integer ceiling before encoding and the decoded frame
count must agree. Internal loop points retain nearest-frame rounding. For
example, 30,720 input frames at 32,040 Hz map to 42,284 frames at 44,100 Hz
at EOF, or a mark at 42,283 when the source continues. Aliases of a distributed
file must agree on both embedded loop coordinates.

| Bank | Looped music presets | Previously short LOOPEND marks | Distinct affected files | Short capsule marks |
| --- | ---: | ---: | ---: | ---: |
| X1 | 27 | 13 | 13 | 0 |
| X2 | 26 | 13 | 12 | 1 |
| X3 | 29 | 15 | 14 | 1 |

The music count includes aliases. Capsule themes are separate files from
the Common effect banks. The package test compares both ID3 marks with the
manifest for all 82 entries and all three capsule cues.

On the rebuilt Release Sandbox, all 85 pairs agreed. Comparing all 99 native
MP3 files with the preceding build showed 41 changed ID3 headers, zero size
difference and zero changes in SHA-256 of the MPEG payload after ID3v2.
There are 39 distinct corrected music files plus the two capsule files.
The existing FLAC sources and loop playback positions are unchanged.

### Distinguishing a waveform step from an export error

The [X2 preset $29 measurement](parity/x2-native-music-29-boundary.json)
compares the end of the declared loop with the next stereo sample from
the uninterrupted native driver. The headless audio probe runs twice from
one resource-loaded state. Both native cursor observations and the measured
boundary must agree. The PCM hash covers exactly the retained range, excluding
the extra sample. The probe state hash is taken after bank overlay, whereas
the export manifest names the quiet baseline before overlay.

* The first audible origin is frame 691. Relative to that origin, the loop
  starts at 31,232 and ends before 864,256 at 32,040 Hz. The SHA-256 of the
  retained stereo PCM matches the installed FLAC's PCM hash.
* The largest absolute channel step at that cut is 304 in continuous
  playback and 15,379 when jumping back. The first returning sample differs
  from the continuous next sample by up to 15,158 PCM16 units.
* At tempo 819, the intro and end fall at 60.01465 and 1,687.91209 driver
  intervals. Rounding up each mark gives 61 and 1,688. Their difference
  is 1,627 intervals. Rounding the period independently gives 1,628.
  Moving the start one interval earlier would enter the pre-loop region
  of header entry 4. The first few samples alone cannot justify that change.

The measurement establishes a discontinuity already present at the
sequence-defined cut. Fixing the MP3 tags preserves this waveform. There
is no change to the driver grid, duration, native PCM or playback cursor.
No audible comparison or sample-exact DSP recurrence is claimed.

```powershell
$env:XSHARP_TEST_AUDIO_CORE = Join-Path $env:LOCALAPPDATA 'XSharp/AudioExtractor/core/snes9x_libretro.dll'
$env:XSHARP_TEST_ROM_X2 = (Resolve-Path XSharp/Assets/ROMs/BestGame.mmx).Path
dotnet test AudioExtractor.Tests -c Release
dotnet AudioExtractor/bin/Release/net9.0/XSharp.Tools.Audio.dll --rom $env:XSHARP_TEST_ROM_X2 --core $env:XSHARP_TEST_AUDIO_CORE --probe-music 41 --probe-frames 1750 --report x2-boundary.json
dotnet AudioExtractor/bin/Release/net9.0/XSharp.Tools.Audio.dll --rom $env:XSHARP_TEST_ROM_X2 --core $env:XSHARP_TEST_AUDIO_CORE --probe-music 34 --probe-frames 1500 --report x2-boundary-22.json
```

The probe returns a null boundary when it cannot observe the full loop plus
the next frame. The native test requires the reviewed ROM and core. Synthetic
tests exercise both stereo channels, offset trimming, missing continuation,
finite music and full-scale differences without any external assets.

### X2 fortress playback at a loop boundary

The stage command at $00:9849 reads the table at $06:883A. The first
two Counter Hunter stages request $29. Stage $0B requests $22. The
[second capture](parity/x2-native-music-22-boundary.json) records the
latter separately. The extractor test accepts only the two recorded
Snes9x binaries and compares the initialization, sequence, cursor events
and PCM boundary for **both** commands on each run. The Linux run matched
the existing $29 reference, including the PCM hash.

A local muted check read one frame before the end and another 100 ms
after it, on the same NAudio path as the channel. The numbers below are
peak absolute differences between neighboring PCM16 samples on either
channel. The 2 ms column covers the first 64 or 88 frames after the wrap.

| Command | Input | Rate (Hz) | Step before | Step after | Peak over 2 ms after |
| --- | --- | ---: | ---: | ---: | ---: |
| $29 | Original PCM | 32,040 | 15,379 | 0 | 1,132 |
| $29 | MP3, NLayer | 44,100 | 18,928 | 0 | 871 |
| $22 | Original PCM | 32,040 | 5 | 5 | 2,299 |
| $22 | MP3, NLayer | 44,100 | 231 | 231 | 1,649 |

For the native $29 cue only, a jump of at least 8,192 units at the
declared loop triggers a short interpolation from the actual decoded
tail. This quarter-scale threshold and the 2 ms window are playback
choices in XSharp. They do not describe the original DSP. The channel
applies the blend before gain and output mute. Raw reads, altered ranges,
other cues, the cache, all frames after the window and the saved byte
cursor are unchanged. A seek or track change discards the previous tail.
The measured $22 output was byte-identical to its raw reads.

Run `NativeMusicTransitionTests` without a device. To include the installed
files, set `XSHARP_TEST_NATIVE_AUDIO` to the Native directory. For the
distributed MP3 check, set `XSHARP_TEST_NATIVE_DISTRIBUTION_HOST` to the
Sandbox build directory and run `NativeDistributionPackageTests` too.
The measurements above used local PCM and MP3 with temporary manifests.
They isolate a loop click. They do not establish audible equivalence
during the rest of a stage or identify a separate defect in $22.
