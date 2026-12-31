# Doppler I officers and Godkarmachine

All six trials use the supplied X3 USA revision, BizHawk 2.11 and BSNESv115+.
The loader receives stage 10, checkpoint 2 and both surviving officers at
`$00:9ABC` before the stage loads. The throw trial also sets
X's health before the battle begins. These checks cover specific actors
and effects. Full-scene movie parity remains unverified.

## Original measurements

| Observation | Visits and result |
| --- | --- |
| Officers | Bit and Bite start 48 pixels apart. Both move on visits 2183–2206, one pixel each per visit, and meet at room X 184. |
| Color | `$07:8BF1` processes both 16-color OBJ rows 30 times. Each component increases to 31 independently. CGRAM contains the new values one visit later. |
| Window | Visits 2213–2277 expand from column 176. The first 15 steps add one pixel on each side, the next 16 add two, then four until the left edge reaches zero. The next dispatch hands off. |
| Reveal | The white background leaves X and his health bar visible. The body and both backgrounds return together. Filling begins at 2612 and reaches 32 at 2676. The fight command is issued at 2678. |
| Hits | Airborne shots reduce HP at 2881 and 2953. `$05:8F92` calls `$02:DF64`. The upper OBJ attribute changes from `$39` to `$31` on impact. The next visits use bit 1 of `$09CC`. No BG2 blink occurs. The second hit includes 30 consecutive frames without a recovery dispatch. |

The original normal-speed and paused runs match for **2,201** consecutive
fusion images and **361** damage images. Each pair also matches on every
WRAM, VRAM, CGRAM, OAM and APURAM digest, the retained low-memory samples
and the common CPU visits. Each isolated process logged two X11 BadMatch
warnings and zero Waterbox hash mismatches. The compared images come from
the emulator video buffer. The extra upload observer in the paused fusion
run has no counterpart in the first normal run. Both damage runs include it.

## From the standard door to the battle cue

The packaged replay starts at checkpoint 2. After landing it waits until
the three palette programs reach frame 3 with six ticks left. It aligns
the two player clocks once. From then on, the input matches
`linux_x3_godkarmachine.py` with no further state changes by the test.
The original setup leaves both officers alive. The same scene is
also checked with the visiting X2 profile and all four X2 armor parts.
The original recording is for X3. The visitor comparison excludes the
player's graphics. The separate CPU test runs the allocator and speaker
request with each officer alone.

| Controller visits | Observed rule |
| --- | --- |
| 1302–1353 | The vertical standard door uses the single-panel program. The first pose lasts four visits. |
| 1354–1471 | The crossing stores 116/256 before the first movement. The camera reaches the next room before the panel closes. |
| 1472–1553 | The 82-visit closing program holds X. Grounded action `$1E/04` keeps the horizontal speed without integrating it. `$01:E248` restores the incoming 376/256 on 1554. |
| 1554–1573 | Setup locks the room. The next visit requests object program `$0D`. Seventeen busy checks precede allocation. `$07:8B1D` saves the room colors before the three small palette actors run. |
| 1574–1605 | Both officers converge vertically. The submission bounds at `$02:D636` reject centers at or beyond the bottom margin. The parent sees the landing signal one visit later. |
| 1606–2181 | The message begins. Only the active speaker advances, including the first tick of a new mouth script. At the end `$07:8BC8` tests the print bit before the message slot is released. |
| 2182–2276 | Bit moves ahead of Bite in the object queue on the first horizontal step. The two travel 24 pixels apiece. Their palette ramps continue after the movement stops. |
| 2277–2549 | The restored backdrop uses the colors saved at allocation. `$05:8E8B` requests the previous BG2 page. The camera moves 16 pixels per visit from 2296 to 2311. |
| 2550–2678 | `$05:8F1D` releases the three palette programs. They resume with four ticks left, write again at 2553 and continue through the health fill and the battle cue. |

The original 47-visit lead was visible only when entering through the
door. Comparing the relative movement from the start of the merge had
hidden it. The shared [door handler](native-code/x3/x3-boss-door.md),
[officer dispatch](native-code/x3/x3-actor-45.md) and
[secondary camera](native-code/x3/x3-shared-00e1a3.md) drive the check.

### Which image is compared

The main controller writes the two officer palettes and queues their
sprites for the next presentation. The window registers `$2126/7` are
different. The PPU applies writes during the visible scan. The first
central column therefore appears on the same display as the final
white officer colors. The renderer uses the next window width with
the current buffered objects while keeping the controller radius intact.
The first lines of the actual display retain the preceding width until
the register write. The standard input reaches a 13-line split. Delaying the last advance
can increase this to 20 lines.

`X3FusionEntryTests` checks the following independent digests.

* 1,449 visits from 1230 through 2678 include both clocks, camera,
  fixed-point player position, stored velocity, door and palette hold.
* On the 1,124 visits from 1555 through 2678 the player keeps the
  [ground wait script](x3-player-wait.md). The room requests action
  `$1E` after X's turn at 1554. Its first idle visit holds the full
  80-tick duration. [`$04:B90F`](native-code/x3/x3-actor-hamma-hamma.md#04b90f)
  sees the preceding text update. When the text job is live, `$1F51`
  is zero and `$1F50` is two, selector `$87` replaces idle `$50`. This
  includes Bit's first page and the joint page. Image `$63` therefore
  occurs on 80 visits despite X having no line in this encounter.
  Both X3 and the visiting X2 profile with all four upgrades are
  checked for pose order. A separate unarmored digest compares the
  submitted X3 sprite plane with the first OBJ page and palette row 1
  in the following display. All 1,124 images contain 525 opaque pixels
  each (590,100 total). On image `$63`, the original keeps the standing
  base intact and adds OBJ tile `$20` with four opaque samples. The
  authored composite changed one more pixel at the edge of the face.
  XSharp now draws the existing mouth crop over the idle pose. Helmets
  retain their own face cuts. The visiting profile checks the layer
  selection. The unarmored reference does not cover its artwork.
* The 52 opening and 82 closing visits check the submitted 16 by 48
  door panel against 85,920 nontransparent OBJ samples. The first
  closing visit at 1472 positions the actor. Only the following 15
  visits of pose 8 submit tile $FA at both edges. The atlas already
  contains that pose in the eleventh double-width cell.
* The 576 message presentations from 1607 through 2182 include 571
  nonempty windows, 8,418,496 opaque samples and 248,370 glyph pixels.
  BG3 uses scanline one as the first visible source row, independently
  of the window mask. At [$00:E797](native-code/x3/x3-shared-00e66f.md)
  the advance marker samples bit 4 of $09CC. The host clock previously
  added an extra 21-pixel mark on nine visits of this input.
* 703 visits from 1574 through 2276 include both positions, arrival
  parameters, poses, indexed pixels and submitted BGRA. The 3,032,694
  nontransparent samples count the frontmost officer at overlaps.
* 497 images from 2183 through 2679 cover 27,046,740 RGB555 samples.
  The test composes the two scene layers, white window, ordered actors
  and fades from the packaged renderer's submissions at 1:1. It excludes
  the three bounding rectangles for X and both gauges. The original and
  the game are sampled once per visit, without skipping a presentation.

The packaged test compares the original video samples, including the
top of the flash. Applying the final width to the full height would
change 622 RGB555 pixels across 65 displays. The paired test retains
that calculation as a separate diagnostic. None of the 622 differences
remain in the new two-band projection of the standard entrance.

### Timing the expanding window

The [officer controller](native-code/x3/x3-actor-5d.md) first sets both
edges to column 176 and enables the window at `$07:8C2A`. The following
dispatches widen the right edge at `$07:8C5B` until it saturates, then
write the left edge at `$07:8C6D`. The upper part of the display still
has the preceding width. On setup there is no preceding white area.

Six extra input schedules advance the last text page 24, 27, 28, 29,
31 and 32 visits later. They move the same register writes across
different phases of X's [idle animation](x3-player-wait.md). No memory
edits select the animation. The paired runs agree on all 756 images
and all five memory domains. For each of the 390 window updates, the
test reads the write order, both edges and the first white row from
each newly covered column above the HUD. Both edges change on the
same row when both registers are written.

| Work on the upcoming dispatch | Enable | First widening | Subsequent widening |
| --- | ---: | ---: | ---: |
| No new player tiles | 13 | 4 | 1 |
| Select image 0 or 1 | 16 | 8 | 5 |
| Transfer image 0 or 1 | 20 | 12 | 9 |
| Select image 2 | 14 | 6 | 2 |

Values count lines showing the previous width. Selection occurs on
the last tick of the outgoing image. Uploads use the first tick of
the incoming one. Image 2 reuses resident tiles, so its first tick
has no upload delay. The renderer reads the current script state
without changing its clock, the simulation radius or actor order.
This timing model is specific to the measured room and player work.

This is a software check of the submitted layers. It does not cover
subscanline timing, the entire HUD, the Windows graphics driver or the
complete movie. The original paired recordings also agree across the
299 distinct VRAM pages used to decode the objects.

## Component restoration

At visit 2277 the convergence window hands off to a white background.
`$05:8E65` copies the 32 destination OBJ colors to the saved table before
writing white. `$02:E1FD` dispatches `$02:E016` every eighth logic tick.
It moves each component one step toward its own destination. Starting from
white this is `max(destination, 31 - steps)` per channel. The first step
reaches CGRAM at 2302 and the last at 2542. Linear interpolation applied
too much white to the brighter components.

The native test checks both WRAM and the following CGRAM transfer for
111 background entries from 2278–2542 and 32 OBJ entries from 2297–2542.
All 37,287 words match, excluding the unchanged backdrop slot which is
checked separately. The engine applies the minimum to BG1, BG2 and the
boss for the 335 reveal visits. X and the HUD keep their normal colors.
`SnesWindowColorTests` covers 256 input values at every minimum, alpha
and reset. `GpuFadeTests` also switches between lookup tables with the
same color and strength but different operations.

## Split wave

The first trial has three dispatches at `$08:9B39` (2782, 3008 and 3103).
The leading edge hits the wall with the center 32 pixels from the left and
138 from the top. The parent spends four active visits on the impact.
The third wave skips one dispatch during hit stop. At `$08:9B58` and
`$08:9B6B` the parent in slot `$1358` admits the downward wave first,
then the upward wave. Both later slots run `$08:9B79` *on that visit*
and show pose 152, with the vertical flip bit set only on the first child.
The next dispatch at `$08:9B94` moves them four pixels each. They reach
Y 183 and 24 on their 11th and 29th movement visits respectively.

## Open palm, punch and release

The hand trials start with both officers at Doppler I checkpoint 2. A
different door input and dialogue cadence lead to the hand attack under
`$05:900E` on 2729. The boss and the two hands run from their normal entries.
The **grab** trial keeps the 16 HP granted by the level test. **Throw**
starts with the same inputs and sets maximum and current HP to 32 at
2669, before control returns at 2720. This changes whether X survives
the punch. Both traces use the same contact positions and attack visits.

| Completed update | Observation |
| --- | --- |
| 2743–2783 | The open hand starts at (140, 141) and moves left by 64/256 for 40 visits. It then tracks X. |
| 2808 | `$32:F451` checks the 6 × 4 half-extents at the old position (37 + 202/256, 137 + 178/256). X loses 6 HP. The player retains his previous coordinates for this update. |
| 2809–2848 | The hook copies its previous integer position to X. It drops 32/256 per visit for 40 visits, then stores an upward speed of four. |
| 2879 | The ceiling stops the hook at Y 20 + 178/256. X cannot rise past Y 34. The hit costs 6 HP, starts the vertical shake and leaves the hook in place for 96 visits. |
| 2975–3058 | After 60 more visits at 32/256 downward, it drops four pixels at a time until the low Y byte reaches 120. |
| 3065–3149 | The fist starts at (128, 143), takes 64 visits to reach (112, 143), then moves left in steps of four. The strike occurs on the visit **after** passing the palm's X. It defeats X at 4 HP or leaves him at 14 HP in the prepared trial. |
| 3150–3202 | A hidden carrier launched at the fist's position moves X left. The two visible hands stay at (37, 120) and (36, 143). The carrier reaches X 20 while the player stops at X 22. Horizontal shake and a 48-visit hold precede release. |
| 3203–3259 | Both hands start back together. The open hand moves down one pixel for 15 visits, from 120 to 135. The fist rises twice, from 143 to 141. Each advances two pixels horizontally per visit, even inside the vertical dead band. The palm docks at X 149 on 3258 and the fist at X 150 on 3259. |

At `$08:B170`, the low Y bytes of each hand and its parent are compared
after X motion. A Y separation of at least four changes only the integer
byte by one. A horizontal separation below eight ends the return regardless
of the remaining height difference. Neither test zeros a subpixel fraction.

The **miss** trial changes the jump and holds Right during the descent.
X keeps 16 HP. On 2814 the palm hits the left wall at
(22 + 86/256, 155 + 224/256). Its horizontal speed is already +2 but
the palm waits there. The fist launches on 2821 and hits X coordinate
22 on 2908. Both hands move on 2909. The palm rises 14 pixels to Y 141
while the fist rises two. They dock together on 2972.

In **high**, X holds Left and jumps off the wall. The palm stops at
(22 + 202/256, 71 + 250/256) on 2817. The fist arrives on 2911.
The return starts on 2912. The palm ends at (150 + 202/256,
135 + 250/256) on 2975 after 64 horizontal steps and 64 downward
corrections. The fist ends at (150, 141) on that same update.

The four hand traces cover the two directions of the vertical correction
and distinguish the held fist from the independent throw worker. The
packaged tests also start X high and low with contact disabled, exercise
the two health outcomes and check a full round trip through player
capture, the transition into falling and return to control.

### Replaying the hand attacks

`$05:9016` selects the attack on 2729. The wind-up begins one
body visit later at `$05:9164`. Both hands have a setup visit before
motion. The records reused from the two officers still contain the final
vertical step of the arrival. The wind-up moves X only. Once in motion
the palm updates before the fist and both update before the body.
`$05:91B5` sees the completion bit from the first hand to dock. The
second hand can still have a step to take, as happens on 3259 in **throw**.

The shorter **aim** recording repeats **high** with CPU observations
in the pursuit loop. On 2796–2800, `$04:D315` reads room X positions
21, 20, 21, 21, 22. The wall correction leaves X at column 22 on all
five visits. At `$04:D38F` the indices into `$06:B42C` alternate
43, 42, 43, 42, 43. The corresponding screen speeds in 1/256 pixel
units are (−818, −614) and (−914, −456). Using the final wall position
for aiming loses the changes on 2797 and 2799.

`HandsReplayTheDoorwayInputsThroughBothMissesAndTheTwoHealthOutcomes`
starts at 2720 with the packaged room, contact enabled, the indicated
health and a seed selecting this attack. It plays the inputs through
2978 twice, 3149 and 3261, including the alternate Right inputs during
the camera shake. `hand_fingerprint` reads the same 1,490 updates
from the original. The SHA-256 inputs are signed little-endian 32-bit
integers. Each visit includes X's position and HP, the boss position and
pose, then each hand's pose, position and stored velocity, or −1 for
an empty slot. Positions are relative to the room. All coordinates and
velocities use 1/256 pixel units with Y positive downward. The check
starts after the dialogue and does not establish full movie parity.

## Music

At `$05:8F89` the requested command is `$22`. The upload routine
`$00:83D5` receives `$4E`, `$4F`, `$50`, `$52`, then `$22`.
The sequence block matches that of the isolated preset. The directory
entry at `$39B4` and the region starting at `$3400` retain data from
the prior stage. The cursor probe saw all eight voices advance during the
opening combat interval. Cursor activity alone cannot verify the sample data.

### Resident instrument and stereo comparison

The supplied image leaves bank `$51` in SPC memory after both the Doppler I
(`$17`) and Vile (`$2C`) presets. This includes the sample directory entry
at `$39B4`, the instrument at `$3AD6` and `$1A16` bytes at `$B240`.
Isolating `$22` on a quiet baseline previously lost this state. The capture
and loop probe now initialize that bank before replaying the observed
uploads. The native preset table and sound effect contexts are unchanged.

The audio harness used Snes9x 1.63 af870e0 at 32,040 Hz after 300 boot
frames. It hashed interleaved signed 16-bit stereo directly in memory
for 935 updates (498,469 sample frames, including the capture margin).
Isolated and stage-initialized runs differed on 933 updates, first at
zero-based update 2. Initializing only `$51` before the preset matched
both stage-initialized runs on every update. Individually adding `$4D`,
`$53` or `$60` left the isolated result unchanged.

| Initial state | L/R RMS | SHA-256 of callback samples |
| --- | --- | --- |
| Isolated preset | 4182.50 / 4012.65 | `EBE1FC912D02ED534CA966A1B33E7D0108DA7F5D1D67659ACB8EFC9EE0F34934` |
| Stage resources or resident instrument | 4404.18 / 4272.81 | `5D501670E6A1D61E9A240C56FA55A5DE32988AD66C9747C0C2CDAE37DDC47035` |

The corrected driver probe reported stable controls across two runs of
1,970 updates. Set `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_AUDIO_CORE`
to the local image and audio core, then run `X3BossMusicTests` in
`AudioExtractor.Tests` to check both transitions. These compare the
extraction harness under matched starting conditions. They do not measure
a user's installed files or live gameplay mixed with sound effects.
See [updating existing captures](../../AudioExtractor/README.md#regenerable-local-assets).

## Reproduce

Run `tools/parity/linux_x3_godkarmachine.py` on Linux. For each of
`fusion`, `damage`, `grab`, `throw`, `miss`, `high` and `aim`, run `normal` and `paused` with a separate
new output folder outside Git, `--emulator` pointing to EmuHawk.exe,
`--rom` to the supplied USA image and `--cx4` to its firmware.
Use `compare` with the normal folder and `--paused` with the paused
folder. Keep all images and binary dumps private.

The optional test in `tools/parity/test_linux_x3_godkarmachine.py`
checks the recorded image and domain hashes. Set `XSHARP_TEST_X3_FUSION`
to a private folder containing `fusion/normal`, `fusion/paused`,
`damage/normal` and `damage/paused`. Set `XSHARP_TEST_X3_HANDS` to the folder
containing corresponding pairs for `grab`, `throw`, `miss` and `high`.
Set `XSHARP_TEST_X3_AIM` to the parent of `aim/normal` and `aim/paused`.
For the full entrance check, set `XSHARP_TEST_X3_FUSION_ENTRY` to a
parent of `fusion/normal` and `fusion/paused` recorded with VRAM output.
For the delayed inputs set `XSHARP_TEST_X3_FUSION_RASTER` to the
directory containing the six `raster24`, `raster27`, `raster28`,
`raster29`, `raster31` and `raster32` pairs. Each pair follows
the same `normal` and `paused` layout.
Earlier captures still exercise the original timing tests. The added
`vram.bin` payload uses the order of first occurrence in `samples.csv`.
Each page is checked against its own digest. Keep these files outside Git.
With the packaged XSharp resources, `GodkarmachineTests` and `X3FusionStageTests` check controller timing,
relative placement, palette increments, scene visibility, subsequent
damage, hand returns and wall impacts. The measurements cover register
values and selected scene behavior. They do not establish identical final
pixels for all layers of the XSharp scene.
