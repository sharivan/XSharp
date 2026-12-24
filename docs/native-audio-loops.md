# Single-cycle music and compact local assets

## X3 capsule theme in the effect directory (2026-12-02)

Hologram actor5C queues5B at05:C919 through01802B (05:C917 is the preceding
LDA immediate, not the call). This cue is a musical sequence in the common
effect directory, not preset1B from the music bank directory. SPC header3268
starts with priority50, followed by eight big-endian voice pointers at3269.
The regular music parser can analyze those voices after skipping that byte.

The source sequence has intro24 and period1536 ticks, ending at1560. At the
canonical32040 Hz capture, the full asset contains581120 PCM frames (18.1373s),
and repeats from frame9216 (0.2876s). The old15-second duration capture contained
480275 audible frames and omitted roughly3.15 seconds before the proper endpoint.
The first480275 frames of the corrected PCM have the exact old SHA256
9DB411F5CEC55463714A0B31DE803A7963232620DEE88988EC10A84CACD0D254.

AudioExtractor automatically analyzes this reviewed X3 effect. Its capture uses
`--effect-sequence-seconds` (default1800) as a separate safety cap, so a short
generic `--seconds 15` cannot cut the musical cycle again. Other unreviewed
effects retain their existing finite capture policy. `--no-loop-trim` explicitly
opts back into duration capture. Static analysis is regenerable without a core:

```powershell
dotnet run --project AudioExtractor -- --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --analyze-effect 91 --report docs/parity/x3-capsule-theme-source.json
```

For an existing native asset collection, `tools/Repair-X3CapsuleTheme.ps1`
recaptures only5B and updates every context sharing its verified old waveform.
It preserves ROM/core provenance, verifies file hashes, publishes Common last,
removes only the unreferenced old clip/cache record and applies semantic naming.
The repair is idempotent; fresh normal imports already use the corrected exporter.
All32 existing contexts now share `x3-5B-dr-light-capsule-theme.flac` and its
matching `.clip.json` manifest. The rename map records the regenerable hash name.
Generated audio remains ignored by Git.

These are sequence-derived musical boundaries on the512-sample driver grid,
not an assertion that DSP/echo state repeats sample-for-sample at the boundary.

Music formerly ran for a fixed 180-second window, so short looping songs were
stored repeatedly. Music bank upload timing also obscured aliases. Schema 3
uses the ROM's Capcom SNES sequence control flow, including finite repeats,
conditional exits and separate voice periods. A track ends naturally or is
exported through one combined loop; a safety cap remains explicitly marked.

The loop manifest retains native intro/period ticks, all voice boundaries and
tempo events. PCM coordinates are mapped onto the native 512-sample update grid
and aligned to the first audible onset. `precisionFrames` documents the roughly
16 ms timing granularity at the validated core's rate. These are musical
control-flow boundaries, not sample-exact DSP-state recurrences or a guarantee
of click-free looping in every player. Compound/poly-rhythmic songs can have a
longer joint period than any one melody. No arbitrary refrain is discarded.

Canonical music uses the original SPC $FB restart after applying the original
static sequence and instrument resources to the same quiet baseline. Native
rendering remains in Snes9x; the analyzer does not synthesize the song. Equal
PCM with equal loop coordinates shares a file. All native preset IDs remain
in the manifests, including reserved/silent entries.

WAV, FLAC and MP3 are supported. FLAC is the local asset default and verifies
losslessly against original rendered PCM. MP3 uses 44100 Hz LAME VBR and its
manifest coordinates refer to decoded PCM, with loop metadata rescaled.
WAV `smpl` ends are inclusive; manifest/FLAC loop ends are exclusive. MP3
gapless/delay handling is player-dependent, so use lossless output for precision.

The release check `--verify-assets` also checks the timing of each stage
and capsule entry before decoding it. It rejects duration-limited music,
missing loops, and files that contain a second cycle even if the tags and
the length agree. It calculates the 32,040 Hz source boundaries first,
then rounds the loop start to the nearest output sample and the exclusive
end up to include the final resampling interval. The installed-manifest
test in `MusicTimingVerificationTests` checks both canonical and distributed
metadata. Use the separate ROM audit to verify the sequence itself.

Generated per-game audio, manifests and encoding cache records remain local in
ignored `XSharp/Assets/Sounds/Native/{X1,X2,X3}` directories. A stash was ruled
out by the user because stash blobs also occupy `.git`. The old audio-bearing
local history is filtered separately, preserving code trees, current user edits,
branch contents and recoverable non-audio historical work. No remote push or
fetch is involved. Git cleanup evidence is recorded in `audio-history-cleanup.json`.
The regenerated collection contains 555 FLAC files (96 music and 459 effects),
totaling 308,098,819 encoded bytes. All 98 audible music presets remain mapped;
82 have loops and 16 end naturally. See `native-audio-assets-checks.md` for the
full decode validation and precision limits.

Primary references consulted:

- [Capcom SNES sequence parser](https://github.com/vgmtrans/vgmtrans/blob/00aa7fff8c0307a4d6d3f5611b25e6d6656091e4/src/main/formats/CapcomSnes/CapcomSnesSeq.cpp)
- [Capcom SNES ROM-driver signatures](https://github.com/vgmtrans/vgmtrans/blob/00aa7fff8c0307a4d6d3f5611b25e6d6656091e4/src/main/formats/CapcomSnes/CapcomSnesScanner.cpp)
- [Official FFmpeg download links](https://ffmpeg.org/download.html)
- [FFmpeg FLAC encoder](https://ffmpeg.org/ffmpeg-codecs.html#flac-2)

The C# control-flow analyzer is an independent implementation. Format facts and
timing formulae were cross-checked against the ROM driver and the cited zlib-
licensed VGMTrans reference; no VGMTrans source file is distributed here.

## Remaining duration review (2026-12-02)

X2's Dr. Light capsule theme (effect5B) was separately repaired on2026-12-03:
8 intro ticks,768 loop ticks,32,040Hz, sample3,072 through the exclusive end248,832.
All43 context aliases and the paired renamed manifest now use that finite
intro-plus-one-loop FLAC. `tools/Repair-CapsuleTheme.ps1 -Game X2` regenerates it;
`-Game X3` retains the existing X3 repair. The older X3-specific script remains
a compatibility entry point. Source evidence is in
[the X2 theme receipt](parity/x2-capsule-theme-source.json). Timing is on the
512-sample driver update grid, not a sample-exact DSP state recurrence.

The current manifests still contain long X1 compound cycles: preset19 has
intro768 and joint period50688 ticks (377.256 decoded seconds); voice4 reports
period4608 while the other seven report4224. Preset2D reports intro1536 and joint
period50688 (522.355 seconds), combining periods1536/768/4608/384/792. Preset27
reports intro432 and period13056 (121.272 seconds), including periods768 and816.
These values come from the installed schema-3 manifests, not a new original-game
recording. A joint control-flow recurrence is not evidence that the longest
recording is the shortest reusable musical loop. Recheck voice control flow,
audible state and repeated phrases before replacing these bounds; the present
packaging correction does not claim to have solved that extractor requirement.

The Penguin demo now excludes unused native Music directories from both build
and publish, retaining native SFX for configurable profiles and the OST track
declared in its embedded level. LevelSandbox retains the full collection. See
the host selection option in [AudioExtractor's README](../AudioExtractor/README.md).
Only generated host outputs are pruned; regeneration source assets are preserved.

`AudioExtractor --rom <ROM> --analyze-music --report <JSON>` now regenerates
the per-voice/tempo analysis without an emulator. Reports were checked for all
33 X1, 34 X2 and 34 X3 presets, including stdout/report equality, at most eight
voices and intro+period endpoint consistency. Estimated sequence time is kept
separate from the decoded asset's trimmed/tail duration.

A candidate exact-symbolic-phrase reduction was investigated and discarded.
It shortened a few individual unrolled voice phrases, but not the compound
periods responsible for these large files. Including every parameter in the
recurrence identity additionally moved many loop starts later and increased
estimated duration. Neither candidate was applied to the generator, capture
profile, manifests or audio. The remaining work is to inspect the discrepant
voice streams and their audible state in the original driver; a shorter bound
must preserve the meaningful musical changes rather than arbitrarily cutting
at one melody's period. The core-free reports are retained as the reproducible
starting point for that investigation.

The2026-12-04 [original-driver review](native-music-driver-review.md) now confirms
different backward-GOTO intervals in those three X1 presets using muted headless
Snes9x captures with matching controls. The repeat-count implementation was
confirmed, not shortened. The analyzer now consumes the prefetched operand of
reserved `$1E/$1F` commands and resolves simultaneous tempo writes in native
header order. All101 preset durations are unchanged. The reusable
`--probe-music` command and revision-pinned reports preserve the investigation;
further shortening of the compound recordings remains unproven.
