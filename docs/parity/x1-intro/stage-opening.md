# X1 highway stage opening

The first Intro movie starts during a suspended stage load. At sample 0
the screen is blank, the checkpoint camera is already at (0, 256) and
the player slot has no active controller. The first gameplay dispatch
occurs on sample 234. Importing at 233 used to miss the loading work,
camera fill, brightness ramp and READY controller.

## Source and scope

The [first Bee Blader receipt](frame-advance-first-bee.json) identifies the
user's BizHawk 2.11 BSNESv115+ recording, X1 USA Rev 1 reference and
ordered frames. The timing analysis uses the existing low WRAM snapshots
and a local copy of that revision. Sample 0 precedes the first input.
An address without a bank denotes low WRAM. Code and data locations below
are SNES bus addresses.

At entry, $D2/$D3/$D4 are 4/0/1 and $B3 is $80 (forced blank).
$1F7A, $1F82 and the graphics selectors $1F08/$1F09 are zero.
The saved scheduler words at $0030 are $0102, $852C, $012C and $013F.
The return words at $0138 are $9DFD, $99B9, $94DD and $8C5A. In
particular, $80:99B7 calls $9D9E and $80:9DFB calls $B577. The combination
identifies this suspended task much more narrowly than the blank flag.

[X1StageOpening](../../../XSharp/Engine/Demos/X1StageOpening.cs) recognizes
this state and can also resume the allocated or initialized READY slot.
[BizHawkImport](../../../XSharp/Engine/Demos/BizHawkImport.cs) requires the
initial checkpoint with the matching camera for this stage load. It uses
the checkpoint spawn and health capacity while the player slot still has
stale data. The $80:E68E lookup follows two offsets from $86:A780 to
$86:A7F2. $80:E673 installs X and Y from offsets +3 and +5 (128, 256).
In the recording the raw position words are zero through sample 49 and
$0BCF contains $A0 through 68. Treating that byte as current player HP
would incorrectly start X at 32 HP instead of 16.

The partial importer also creates the five `SnesObjectPoolController`
instances when it restores the low WRAM banks. The previous test host
created those controllers on demand after the teleport. This accounts
for the 1,876 extra logical observations in the first clip's continuous
gameplay trace. Those observations describe internal pool management
and do not count as additional native actors.

## Timing from the suspended task

$80:9976 dispatches by $D3. The first three destinations are $80:9989,
$80:9A30 and $80:9A6A. This table counts inclusive video samples.

| Samples | $D3/$D4 | Observation |
| --- | --- | --- |
| 0–40 | 0/1 | Graphics and stage data load while blank |
| 41–49 | 0/1 | Camera Y runs from 0 to 256 in 32-pixel increments |
| 50–68 | 2/0 | Checkpoint position installed, stage song requested |
| 69 | 2/1 | READY allocated, forced blank clears, brightness 2 |
| 70–102 | 2/1 | READY initialized with a 32-tick delay, brightness reaches 15 on 95 |
| 103–231 | 2/1 | Animation advances with the slot enabled |
| 232 | 2/1 | Terminal flag set, last image retained |
| 233 | 4/0 | READY released, $1F26 increments, player still inactive |
| 234 | 4/0 | $0BA9 becomes 2, player enters teleport state $22 |

Throughout 0–233 the gameplay counter $0B9C stays at $3D and the RNG
word $0BA6 stays at $6E54. The video byte $0B9E advances from $1F and
wraps normally. On 234 the gameplay counter reaches $3E and the RNG
word becomes $DF7D. Pausing the host or drawing an additional presentation
does not consume a movie input.

### Graphics and camera

The main task's return word at $0138 separates the work into six parts.

| Samples | Saved return | Work |
| --- | --- | --- |
| 0 | $9DFD | Interrupted background setup |
| 1 | $9E00 | Scheduler yield after setup |
| 2–5 | $9E34 | $80:B2EB common graphics page $0A |
| 6 | $9E45 | Yield before starting the object queue |
| 7–25 | $9E4B | $80:B091 group 0, four pages and terminator |
| 26–40 | $9E56 | $80:B436 stage data and terminator |

The common page comes from $86:F56F, entry zero. The object queue uses
$86:ACEE and the [graphics descriptor and DMA tables](arrival-decode.md).
Each compressed group expands to eight bytes. The interrupted decoder
counter at $FA drops through 352, 189, 19 and 0 on the common page.

| Page | Groups | Literals | Decode periods | Subsequent queue DMA tiles per wakeup |
| --- | ---: | ---: | ---: | --- |
| $0A | 512 | 2200 | 4 | Separate common upload |
| $39 | 188 | 753 | 2 | 47 |
| $3A | 256 | 879 | 2 | 64, 0, 10 |
| $3B | 272 | 1075 | 2 | 64, 0, 4 |
| $1F | 304 | 1522 | 2 | 64, 0, 12 |

[X1TransferBudget](../../../XSharpShared/Engine/Timing/X1TransferBudget.cs)
uses the existing 335,000-clock estimate for work after NMI during
forced blank. It subtracts the preceding DMA cost before counting groups.
The earlier 320,000-clock estimate predicts the same total duration for
each page, but misses which tasks continue without a scheduler scan.

The [decoder check](arrival-decode.md) through the last poll occurs after
2,085 literals of page $0A. The estimated cost is 961,372 clocks through
the poll and 1,021,896 through completion. Three full worker intervals
allow 1,005,000 clocks. The interrupt therefore falls in the final
non-yielding section. In the capture $FA drops from 19 to zero and $0B9B
does not advance. The common page queues two $0800-byte uploads, equivalent
to 128 tiles. With this DMA debit the first object page reaches its last
poll at 348,956 clocks, after its first interval. The first interrupts
leave 40, 96, 109 and 142 groups on the four object pages. None interrupts
the final non-yielding section.

The stage task waits for completion even when the interrupt falls in the
final decoder tail.
The data descriptor at $86:A220 supplies $3600 bytes. $80:B479 subtracts
$400 per wakeup, giving 14 transfers and a final terminator. The combined
graphics schedule occupies 41 samples from the observed interruption.

$80:99C0 saves the target Y at $D7 and subtracts 256. $80:99D7 adds 32
per update. Equality at $80:99E4 still routes through $80:DC36. Only
overshooting the target selects $80:99ED, which clamps the view and
continues to the checkpoint setup. This accounts for all nine fill samples.

### Music and READY

$80:9A0A reads cue $11 from $86:88B0 for stage zero. The
[music transfer model](music-clock.md) counts banks $40, $42 and $44
(4673, 1775 and 1981 payload bytes) followed by sequence $11 (1964 bytes).
The resulting hold is 19 video periods. The task is running on 50–67
($30 = 3, $0B9D = $FF). On 68 it has already returned to the scheduler
($30 = 2, $0B9D = 0), one sample before READY allocation.

The scheduler advances $0B9B at $80:80A6 when starting a scan, including
the scan that initiates the upload. Its remaining 18 intervals continue
the same task. Together with the common decoder tail this accounts for
19 intervals with a held task counter before the player starts. The
gameplay clock remains independent.

$80:9A30 allocates type $0A in the last small-effect slot at $1CE8.
$80:8973 advances the brightness every two ticks. $80:D345 dispatches
the slot through $80:F473 to $81:F091. The controller sets its position
to camera + (128, 112), installs the delay at $1CF4 and selects animation
set $19. $84:8F07 follows $AF:A04B to $AF:AF74 and adds the first relative
offset, 2. The script at $AF:AF76 uses duration, flags and image triples.

After the delay reaches zero, $84:8EEA consumes one tick on the first
enabled update. Images 0–11 have two ticks each. Image 12 holds for ten,
followed by six pairs of images 13 and 12 at eight ticks each. At $AF:AFC1
the terminal flag $80 retains image 12 until the next update releases
the slot through $82:8398. A stale cursor after release does not signify
a live READY slot.

## Regression coverage and limits

* [Loading source tests](../../../tools/parity/test_x1_intro_loading.py)
  read the ROM with `XSHARP_TEST_ROM_X1_REV1` and check the dispatch,
  graphics work, music stream lengths and READY script. With
  `XSHARP_TEST_X1_INTRO_CAPTURES` they also verify the reference
  `0/scene.bin` through the first gameplay dispatch.
* [Engine tests](../../../XSharp.Tests/X1StageOpeningTests.cs) exercise the
  entry signature, delay boundaries, script resumption and camera schedule.
  [The opening comparator](../../../tools/parity/x1_intro_ready.py) checks
  the engine trace against WRAM separately from the gameplay scores.
* [test_x1_intro_opening_pixels.py](../../../tools/parity/test_x1_intro_opening_pixels.py)
  checks the normal-speed images under `XSHARP_TEST_X1_INTRO_VIDEO/0/normal`.
  The $1CF6 enable flag first appears on 103. Presentation follows one
  sample later. Image 0 shows a small glint on 104. The first atlas
  cell appears on 105.
  The test uses 103 as the unchanged backdrop and hashes the 39 × 13 region
  at (108, 107) over 104–234 with five bits per color channel. The
  [renderer regression](../../../XSharp.Render.Tests/CameraPresentationProductionTests.cs)
  uses the same digest and checks submitted frames and coordinates on
  Direct3D 11 and OpenGL.

The suspended loader recognition covers the observed call chain. Arbitrary
interrupts in other loaders, decompression cycles on other stages, audio
waveforms and complete screen pixels fall outside this check. The banner
comparison discards unchanged background pixels. The engine uses prepared
assets and schedules the measured work without running a 65816 or SPC700.
These checks do not establish whole-scene parity.
