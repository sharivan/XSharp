# X2 Intro factory effects and Buster charge levels

## Locating the reported sound

The descending floor, platform and robot beneath X identify the
[opening factory](cloud-reviews/x2-factory.md). The foreground row at Y 944
has materials $0C through $09 between X 5984 and 6047. A platform four cells
wide spans X 6112 through 6175 at Y 896. The solid floor starts at Y 960.
With an illustrative camera origin of (6016,768), these surfaces project to
rows 128 and 192 and the ceiling occupies the top 64 pixels. Slidame is
farther right in the vertical shaft centered at X 6528.

The original [middle belt item](native-code/x2/x2-pool-f653-15.md)
reaches this platform with a Scrambler. In the existing one-batch CPU
control the body is at (6145,945) on updates 400, 408, 472 and 488. These
are controls for the location, independent of the player's camera. No
screen capture from the report was used to time the effect.

The middle item passes the member test at $07:F283, checks the shared
counter at $07:F289 and requests $72
at $07:F292 every eight updates. With the first item scan numbered zero,
82 requests occur in 665 scans, from 8 through 656. The 300-update
factory admission delay permits more than one batch to run at once. Even a
single emitter can request this program again before its roughly 306 ms
capture has drained. A second source of duplication occurs in the neighboring
Slidame encounter, where both field devices request movement on the same
update. The individual gameplay requests remain visible in the audit hook.

## Charging above the conveyor

[The playback test](../../XSharp.Tests/X2FactoryPlaybackTests.cs) starts
the packaged Intro at checkpoint 1 in each roster mode. Its input clears
the Bar Wayings, takes damage, descends into the factory and makes a wall
jump onto the platform. X and the camera follow the normal controllers.
The test neither sets their positions nor grants invulnerability. X stands
at (6136,879) with the camera at (6008,768). One Scrambler on a conveyor
passes through pixel (6145,945) under the platform.

In the unrestricted roster the test now waits 28 updates at entry.
The earlier input reached the platform before the incoming Scrambler
and X was knocked back on update 1930. Both rosters now retain the
stationary window. Its first belt request falls on update 1954 with
original slots and 1962 with the unrestricted roster.
The offsets below are logical updates in this XSharp input route. They
do not date the user's screenshot or measure the SPC sample phase.

| Offset | Audited action |
| ---: | --- |
| 0 | Two conveyors request X2 Song-19 $72. |
| 20 | Holding fire starts the lemon on host channel 1. |
| 29, 30 | Only in the unrestricted roster, the lemon hits a Scrambler and two $23 requests follow. |
| 40 | X2 Common $02 starts on host channel 2. In the same update there are two belt requests with the original slots and three without the limit. |
| 146 | The carried robot is beneath the player. |
| 152 | In the original slot mode X enters the damage state. The stationary sample ends just before this update. |

Across 152 updates, the belts request the same program 44 times on
19 updates spaced eight apart. Six of the updates have three requests.
With original slot limits the triples begin at offset 56. With the
unrestricted roster they begin at 40. Both expose the same bank and
gain. The movement program from Song-29 and the Mecha Arm grip do not
appear during this observation.

The test replays the actual requests on silent synthetic canonical
streams. Only one shared output carries the belt, with 19 starts. The
charge starts once on its own channel. With the hardware output muted
and the harness channel volume set to 0.25, the measured gain products
are 0.25 for the belt and 0.125 for the charge. Those values multiply
the mix of each clip. They are independent of the SPC track numbers.
This is a scheduling and gain check. It cannot establish which sound the
listener heard or evaluate their installed bank, decoder or output level.

## The original effect mixer

Each program selects a fixed set of SPC voice tracks. Its $07 command
maps a level through the [17-point driver curve](trilogy-volume-curve-source.json).
In X1 the handler is at $0954 and the curve at $0C51. In X2 and X3 the
corresponding addresses are $095B and $0C6B. The index and interpolation
fraction come from shifting the level paired with a low byte of $FF right
by three bits. The result goes to $0228 plus the track index. Effect tracks
$50 through $57 therefore use $0278 through $027F.

The effect branch at $0BCA in X1 and $0BE4 in X2 and X3 bypasses the
music fade. The mixer still applies the track level, envelope and pan before
writing the DSP left and right volumes. The following initial gains are
intermediate integers in the driver, before those later operations.

| Game and bank | Request | SPC voice | Level operand | Interpolated gain |
| --- | --- | --- | --- | --- |
| X2 Song-19 | $72 belt | 2 | 15 | 24 |
| X2 Song-19 | $71 movement | 0, 2 | 85, 105 | 136, 185 |
| X2 Song-29 | $72 movement | 0, 2 | 85, 105 | 136, 185 |
| X2 Song-19 and Song-29 | $73 Mecha Arm grip | 1 | 90 | 144 |
| X2 Common | $5D closure | 1, 2 | 100, 115 | 169, 216 |
| X1 Common | $03 charge | 0 | 36 | 59 |
| X2 and X3 Common | $02 charge | 0 | 30 | 49 |

The three drivers and both X2 bank selections are checked against the
authorized USA revisions by
[`test_trilogy_effect_levels.py`](../../tools/parity/test_trilogy_effect_levels.py).
The 665-scan queue control is part of
[`test_x2_bank02_actors.py`](../../tools/parity/test_x2_bank02_actors.py).

## Silent measurements

The X2 measurements used BizHawk 2.11 BSNES v115+ with the original
driver, common uploads and the indicated bank overlays, with no song.
After 260 boot updates a quiet reference was restored for each trial.
The private EmuHawk run used a separate profile, output disabled before
launch, 100% speed and consecutive advances. The observed gain bytes matched
the Song-19, closure and charge entries above over 1,555 observations.
A repeated 150-update paired movement control matched every sampled
APURAM and queue byte. The script closed its files and reported success
before the host reached its 1,800-second timeout during shutdown.
Simultaneous movement
requests still selected slots 0 and 2. Belt requests still selected only 2.

A separate in-memory BSNES run used the same driver and another ten quiet
updates after each restore. It had no playback device. It measured
interleaved 16-bit RMS over equal observation windows including silence.
A single request supplied the finite source for a software estimate, using
the extractor's stereo trimming threshold of 4. The old model allocated
up to three outputs and applied 2.75 times the normal 0.25 effect level.
The new model retriggered one captured program at 0.25. Charge used the
initial 0.5 cue setting in both models. The reference column scales the
complete driver trial by the same logical channel and cue settings.

| Song-19 trial | Updates | Scaled reference RMS | Old estimate | New estimate |
| --- | ---: | ---: | ---: | ---: |
| 12 belt requests, eight updates apart | 120 | 136.4 | 768.2 | 146.2 |
| 12 pairs at the same cadence | 120 | 126.3 | 1083.0 | 146.2 |
| 12 triples at the same cadence | 120 | 115.2 | 1206.0 | 146.2 |
| One movement pair | 130 | 533.9 | 2937.4 | 534.1 |
| Eight movement pairs, 16 updates apart | 155 | 724.1 | 4867.1 | 785.3 |
| Eight closures on consecutive updates | 100 | 728.9 | 3472.5 | 757.8 |
| Charge at initial cue level | 190 | 108.8 | 299.2 | 108.8 |

The separate Song-29 movement trial used $72 in place of $71. Over
155 updates with eight pairs, the scaled reference was 725.1 RMS. The
previous estimate was 4892.1 and the new estimate was 786.0. Both
headless BSNES runs finished successfully.

No modeled sample in these trials exceeded the signed 16-bit range. For
the tripled belt, the old peak was −21.88 dBFS and the new one −40.21 dBFS.
These tests reproduce amplification and concurrent voices. They do not
establish clipping on a user's system or isolate perceived pitch.

## Playback policy and limits

The [capture profile](../../XSharp/Assets/Sounds/Native/README.md)
`canonical-apu-v1` retains the original mixed level. The engine preserves
that level before applying user, transition and cue controls. It keeps the
compatibility gain for unrecognized profiles and honors explicit category
overrides. Shared finite requests for the same program reuse their output.
Dedicated channels, different contexts and loops remain separate. The
[device-free regressions](../../XSharp.Tests/NativeEffectLevelTests.cs)
cover gain selection, the three Busters, simultaneous requests, channel
replacement and restoration. The existing charge fade and full-charge
options still apply.

A device-free run at ca446c28 distinguished decoded input from the
remaining device tail. Six requests eight visits apart chose outputs
4, 6, 7, 4, 7 and 4 when all tails remained busy, when 7 drained and
finally when all drained. Charging used dedicated output 2 throughout
the overlap. The new control retains that allocation for unidentified
profiles. With a canonical finite program, all six starts use output 4.
The same program can replace an active tail after its last decoded byte.
The channel keeps the requested logical volume across replacement.

The shared-channel model does not emulate priority arbitration between
different overlapping SPC programs or their sub-frame phase. The local
legacy charge WAV, used when no native bank is installed, has an RMS of
4746.9 before the first loop boundary at 3.350 s. That fallback keeps its
original mix and charge settings. Actual encoded banks on the reporting
machine, driver resampling, speaker output and Windows WaveOut behavior
remain outside this measurement. No private material is required to run
the synthetic C# controls.
