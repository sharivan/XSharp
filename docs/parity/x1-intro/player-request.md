# X1 movement requests and outgoing poses

An X1 USA Rev 1 controller request changes the action at player offsets
`+$02/+$03` before loading the incoming animation. The image at `+$17`
can still belong to the outgoing action. The Intro captures use player
slot `$0BA8`. The first input advances sample 0 to sample 1.

## Native paths

| Branch or routine | Result on the request update |
| --- | --- |
| `$81:835E` | Idle chooses preparation or a direct walking resume. Idle can also finish its current script tick on the way to preparation. |
| `$81:83F4` | Preparation timer `+$4E` reaches zero, requests `$04/$00` and returns before the first walking image. |
| `$81:8450`, `$81:95D6` | Walking release clears the action and substate to request idle. |
| `$81:8638` | When the landing timer expires, the last landing cell remains on the idle request. |
| `$81:95EC` | A prepared jump requests `$06/$00`. The running jump instead dispatches its first jump update immediately. |
| `$81:9662` | Loss of ground support requests `$08/$00` before the falling animation is initialized. |

The source image on a request is not always the image from the preceding
video sample. A fresh shot at `$81:9496` can select `$31` before the request
returns. In Cars before Vile, sample 454 still shows `$32` while sample
455 requests walking with `$31`. The firing script at `$AF:A3E7` holds
its first image for three updates. The two tired images in the existing
atlas also have opposite order to their native image numbers.

## Implementation

`Player.CaptureX1RequestImage` reads the outgoing controller before
`SetState` replaces it. `X1RequestPresentation` selects an existing atlas
cell for strict X1 only. The renderer uses it for both the player and
equipped layers. The next active controller update clears the stored
request. Presentation does not advance an animation or mutate a hitbox.
The importer restores the walk image for a recording that begins on an
idle request. The second Bee Blader movie starts with exactly that state,
image `$0C` at sample 0.

The comparison covers ordinary movement requests. It excludes the beam
end, recoil end and scripted Vile release. There are 65 matching raw
samples in the seven captures, of which 64 follow a movie input.

| Movie | Raw requests | After an input |
| --- | ---: | ---: |
| First Bee Blader | 14 | 14 |
| Second Bee Blader | 9 | 8 |
| Falling floor area | 0 | 0 |
| Jamminger area | 2 | 2 |
| TAScar | 18 | 18 |
| Cars before Vile | 19 | 19 |
| Vile | 3 | 3 |

Before the change, all 64 post-input samples reported a shared animation
cell different from the native request image. The updated seven-movie
`transfers0` trace matched the requested image, sequence and offset in
all 64 cases. The separate unpaced `chain` run follows a different path.
No retained cell was reported outside those requests. This includes
Cars before Vile 448–450, where the release to idle holds the firing
timer at 15, and the scripted handoffs at 478 and Vile 2766.

Normal-speed captures help identify the cells. First Bee Blader
samples 259 and 264 show `$00` and
`$51`. Cars before Vile samples 10, 39, 23, 25 and 172 show `$1F`,
`$1E`, `$31`, `$32` and `$26`. Searching nearby offsets in the following
video frame yielded at least 95.6% opaque RGB555 correspondence in each
of these examples. This identifies artwork only. It does not establish
identical draw coordinates, full pixel equality or idle-script parity.

## Why the independent Cars run differs at Vile 695

The `cars` continuation matches all 19 requests in Cars before Vile.
Its first different request in Vile is sample 695. Both runs enter
preparation at 2 HP, but the outgoing idle scripts are at different
points. The discrepancy starts well before this input.

* The [music transfers](music-clock.md) for cues `$23` and `$24` appear
  in `transfers0` at Vile 49 and 628. The `cars` trace has no corresponding
  uploads. WRAM `$0B9C` and `transfers0.gameplayTick` repeat across 49–59,
  198–199 and 628–638. The independent run has no repeated updates
  in this range.
* The encounter releases X at 617 in `cars` and 637 in the original
  and `transfers0`. The difference is ten held updates from the first
  transfer, one additional repeat at 199 and nine updates inside the
  second transfer. The release happens before that transfer's final
  repeated logic sample.
* The traced shooting sequence is active at 618–660 in `cars`, compared
  with 645–670 in `transfers0`. The tired script therefore resumes ten
  updates earlier. On the preparation request at 695 its 40-tick cycle
  is at offset 34 (neutral `$00`) instead of 24 (`$1F`). The original
  has image `$1F` with six ticks remaining. The renderer uses the
  controller's actual phase in both modes.

## Regression checks

* Filter C# tests with `FullyQualifiedName~X1RequestPresentation` for
  walking release, support loss, preparation and jumping.
* `tools/parity/x1_intro_request.py` compares the reported image, atlas
  sequence and offset against the original WRAM. Unexpected retained
  cells during other controller states fail the check.
* Run `python -B tools/parity/test_x1_intro_request.py` with
  `XSHARP_TEST_ROM_X1_REV1` and `XSHARP_TEST_X1_INTRO_CAPTURES` set to
  verify the request branches, script mappings and capture counts.
