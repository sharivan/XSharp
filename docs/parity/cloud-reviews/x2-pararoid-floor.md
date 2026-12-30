# X2 · What reaches the screen during S-38 assembly

## First room

The B164 antenna is part of the parasite's smaller image. Only its
upper rows survive in front of the parking position. The body changes
from the early object list to the list behind the chassis. The upper
part of the arm still uses its own place in that list. Switching the
whole arm to a different plane would also move it relative to the floor.

This is a controlled route starting at reset. The test selects stage 01,
checkpoint 1 in the stage initializer and supplies directional input
and shots. It uses an isolated Linux BizHawk 2.11 instance, BSNES v115+,
normal speed, zero frameskip and muted output. The image is 256 × 224
at 8:7. Sample numbers below label the **producer**. Its object command
appears in the next video buffer.

Two runs, continuously playing and paused between updates, matched
all 2,270 consecutive video buffers, WRAM, VRAM, OAM, CGRAM and pad
records. The X11 frontend reported two BadMatch warnings in each run.
Neither run reported a core hash mismatch. This validates repeatability
of the original reference. The initial sample below precedes the
[continuous check](#consecutive-displays-of-the-first-room).

| Producer | Pose | Opaque points | Visible points | Visible rows |
|---:|---:|---:|---:|---|
| 1438 | B9 | 45 | 45 | 88–103 |
| 1716 | B1 | 401 | 383 | 168–190 |
| 1776 | C7 | 68 | 20 | 146–149 |
| 1781 | C8 | 68 | 50 | 140–149 |
| 1788 | C9 | 68 | 62 | 136–149 |

At 1716 the higher priority BG1 tiles hide the bottom 18 points.
The neighboring odd producers, 1715 and 1717, omit the landing image.
At 1774 and 1775 both submit it. The transition has ended the timed
blink. At 1776 the center covers 43 of the smaller pose's points and the upper guard covers five.
The contact gate changes later, as shown by the
[body checks](x2-pararoid-player.md).

The comparison selects 1403–1404, 1438, 1510, 1583, 1656, 1678,
1714–1717, 1774–1777, 1781, 1788–1789, 1913, 1972–1994, 2012, 2040
and 2099. It matches the seven linked roles and the active parasite
and cover entries to the next OAM. An inactive cover's retained draw
byte alone cannot qualify a cell. All 2,087 assigned cells match.
The scanline test reaches 35 fetch requests on rows 189–190 of the
display after 1990 and rows 188–189 after 1994. The comparison keeps
the pixels admitted by the hardware limit.

Among positions where a reconstructed part wins the object comparison,
94,250 give OBJ priority 2 and 37,074 give higher priority BG1. The
RGB555 prediction agrees with the sampled output at all 131,324 points.
At 1776, (183,188) shows the side plate in OAM cell 50 over the rear
arm in 56. Across the selection there are 994 points with distinguishable
colors in that order. The separate [assembly order checks](x2-pararoid-presentation.md)
also exercise a turn and both facings.

## Consecutive displays of the first room

The [paired-buffer check](../../../tools/parity/test_linux_x2_pararoid_floor.py)
extends the original sample to every producer from 1398 through 2269.
The [reader](../../../tools/parity/linux_x2_pararoid_floor.py) checks
the core and clock settings, all 2,270 images, the recorded input, stage
selection and memory hashes in both runs. The retained VRAM binaries
begin at 910. Only the normal-speed copy is needed for the pixel test
once the byte streams agree.

The initializer selects stage 01 at `$00:9761` (902) and checkpoint 1 at
`$00:9779` (947). After startup the control holds right until world
X reaches 2890, and shoots for ten updates in each 22-update cycle.
Invoking the test with `XSHARP_TEST_PARAROID_FLOOR` set to the private
parent of `normal` and `paused` and `XSHARP_TEST_ROM_X2` set to the USA
image replays the comparison. Without those files, the ownership and
retired-cover controls are still available.

```sh
python -m unittest discover -s tools/parity -p 'test_linux_x2_pararoid_floor.py'
```

All 41,874 projected cells matched unique contiguous runs in OAM.
The seven pieces appeared in the same order on all 872 displays. A
line had at most 25 objects and 36 tile columns. The 34-column budget
dropped 66 opaque samples across 28 displays. After fetch, the test
checks only points where the first opaque object belongs to the assembly,
parasite or either cover. Of these, 2,004,939 show OBJ2 and 621,718 show
high BG1. All 2,626,657 predicted RGB555 samples match.

The table counts a pair only when the visible front color differs from
the first retained color of the other part. Multiple pairs can occur
at one screen point. The coordinates are in the 256 × 224 image.

| Front over back | Points | First producer | X, Y | OAM slots |
| --- | ---: | ---: | --- | --- |
| Side plate 15/04 over rear arm 15/08 | 15,616 | 1401 | 255, 188 | 51, 57 |
| Chest 14/04 over side plate 15/04 | 47,851 | 1403 | 254, 165 | 47, 53 |
| Near arm 15/06 over chest 14/04 | 118 | 1998 | 221, 174 | 44, 52 |
| Chest 14/04 over rear arm 15/08 | 49 | 2146 | 116, 129 | 35, 47 |

The near arm remains in front of the chest. Moving both arms behind
the chest would hide a visible part of the original near arm.

## Draws in the packaged stage

The [stage test](../../../XSharp.Tests/X2PararoidStageCompositionTests.cs)
enters the first room from checkpoint 1 under ordinary input. On landing
the submitted image has 401 opaque pixels and the upper foreground hides
18. It then checks both actor passes and the foreground atlas after a turn.
The clock below starts when input resumes. It is local to XSharp.

| Update | Facing | Seven parts, opaque | Plate over rear arm, different inks | Still visible | Sample point, plate / arm |
|---:|---|---:|---:|---:|---|
| 0 | Left | 2,981 | 50 | 4 | (183,188), 14 / 15 |
| 264 | Right | 3,199 | 33 | 33 | (230,151), 2 / 15 |

The expected masks combine separately decoded cells at the measured
displacements in a 128 × 128 window centered on the chassis. The test
compares palette indices across that window before the floor, then
counts visible overlaps after the foreground and upper actors. This
checks the two sampled combinations in the host, including the turn.
It does not equate elapsed input ticks with the original producer numbers.

## Following the rise and first attacks

A second test in the packaged stage runs through the same landing.
From the first update after control returns, it walks until X is 74
pixels from the left edge and fires on the measured 22-update cycle.
It verifies 494 consecutive submissions (producers 1776–2269).

* Each submission contains the coordinates of the center relative to the
  initial camera and the full 128 × 128 indexed image of the seven pieces.
  The CPU reference uses the decoded sprites before scanline fetch limits,
  other objects and stage layers. Each position is a pair of little-endian
  signed 32-bit words. The player stream uses the same coordinates with
  a third word for HP.
* At 2146 the chest covers the rear arm at (116,129), using palette
  index 4 over 15. At 2259 the near arm covers the chest at (156,101),
  using index 15 over 14. Both survive the upper floor. These two checks
  isolate the seven pieces and BG1. The earlier left- and right-facing
  controls also include other actors.

### What the comparison isolates

The [checkpoint comparison](#checkpoint-counters-and-tube-effects)
now includes the entire approach and attack without resetting the
generator during play. Before the effect update, the picture changed
at 2050 and the center position changed at 2058. The earlier test
had supplied `$8D7B` just before the attack to isolate the seven parts.

Three observations are tracked separately from the seven-part ordering.

* The upper guard calls `$04:9096` on even ticks and `$04:90D7` for the
  intermittent debris. The reference allocates small records 16 and
  2B. The landing adds six generator calls at 2154.
* The [one-update center flash](#contacts-at-the-edge-and-the-center-flash)
  now distinguishes the near arm and chest even with the same local
  color at (221,174) on producer 1998.
* The first comparison missed the 15 displaced screens on landing.
  The [landing pulse](#landing-pulse) now has a separate check.

These are controlled rendering and contact checks. This route does
not establish a full movie match.

## Landing pulse

The [landing test](../../../tools/parity/test_x2_bank04_pararoid.py)
runs the contact branch at `$04:87CB` and follows the vertical request
at `$04:87F8` through `$08:DFB2`. It writes duration 32, amplitude 2 and
period 1 before the sound command. The camera calls `$00:E135` with
direct page `$1E58`. The impact itself consumes the first tick and
toggles the phase to zero displacement. A second hit replaces the
countdown. Both room heights have the same relative motion.

| Producer | Remaining | BG1 Y | BG2 Y |
| ---: | ---: | ---: | ---: |
| 2151 | 0 | 256 | 128 |
| 2152 | 31 | 256 | 128 |
| 2153 | 30 | 258 | 129 |
| 2154 | 29 | 256 | 128 |
| 2181 | 2 | 258 | 129 |
| 2182 | 1 | 256 | 128 |
| 2183 | 0 | 256 | 128 |

XSharp retains the tracking camera. The same impact controller that
survives the stage 06 blocks supplies the foreground offset and the
event scroll. On an S-38 drop the background uses half the vertical
offset. Other impacts keep their independent request settings.

The [packaged room](../../../XSharp.Tests/X2PararoidStageCompositionTests.cs)
checks the first room's 494 submissions both in the room and relative
to the moving view. It samples the pending effect scroll before reading
the layer offsets, as a headless tick can omit rendering. The earlier
build returned zero on the first displaced update. The comparison now
matches the 15 two-pixel displacements, the 15 corresponding one-pixel
background shifts and the unaffected visits. The seed setup above still
applies to the attack branch. This does not compare every pixel in the
full room or the second room's background.

## An earlier chassis slot

The type-three pass at $00:D1C1 walks increasing addresses. A recycled
slot below the parent waits for the next scan. It subsequently runs
before the parasite. The [second room control](https://github.com/sharivan/XSharp/blob/af338172/docs/parity/cloud-reviews/b164-pararoid-return.md)
moves only the marker's initial record in the aligned approach.

| Parent | Chassis | First chassis visit | Center and feet admitted | Parasite admitted |
|---|---|---:|---:|---:|
| $0D18 | $0D58 | 2198 | 2388 | 2389 |
| $0DD8 | $0D18 | 2199 | 2389 | 2389 |

On a turn the first arrangement shows the previous direction of the
parasite for one visit. The second shows the new direction immediately.
The seven parts retain their order in both cases. The CPU checks distinguish
a submitted command from a visible pixel. With the earlier chassis, the
center can still be entirely below the floor when the antenna appears.

The managed controls use a real pool, a recycled first slot, an unlimited
pool and the preexisting unnumbered case. The chassis and children keep
their claims until retirement. The original retries a mandatory allocation
in place. Under extreme slot pressure the host defers creation until it
can reach the seventh child. The two covers are optional. Old unnumbered
saves keep the ordinary ordering.

The paired reference covers one controlled entrance. Simultaneous
overlap with all damage receivers, legacy cover flags in reused slots
and the complete movie scene still require comparison in the game.

## Contacts at the edge and the center flash

The two branches of [the receiver probe](../../../tools/parity/test_x2_pararoid_receivers.py)
exercise positions where just the upper guard, center or feet can take
a pellet. The guard at `$04:8BBE` and feet at `$04:8FFE` call
`$08:D752` then `$08:D79A`. The center calls the latter at `$04:8A58`.
Each scan consults the **previous** display byte at +$0E. Clearing that
byte prevents the hit for this visit, even though the next submission
writes `81` at all three positions. The center's visible sheet supplies
this bit for the separate damage receiver in XSharp.

On the approach from checkpoint 1, the pellet in `$10D8` is at
(2999,427) on producer 1391. The upper guard at (3022,444) is still
outside the window. The earlier host reflected the pellet and left
fraction `00` in the first slot. The reference lets it pass. At 1394
the record clears with X at 3017 and fraction `C0`. The next slot,
`$1118`, clears at 1445 with fraction `80`. These low bytes survive
the room transition. The test now fires on approach and recovers both
fractions through gameplay.

| Producer | Pellet X and fraction | Armor HP | +$27 | Center row |
| ---: | --- | ---: | --- | ---: |
| 1976 | 195 + 00/256 | 27 | 9B | 0 |
| 1998 | 194 + C0/256 | 24 | 98 | 0 |
| 2019 | 189 + 00/256 | 21 | 95 | 0 |

X is relative to the room here. The former early reflection shifted the
third contact to 2020. The center now uses the same flash as its receiver,
while the other six sheets stay on row 4. The next update restores row 4
on the center. At (221,174) on producer 1998, OAM 44 over 52 resolves to
CGRAM 207 (`1484`) over 143 (`7FF1`). Both pieces use local ink 15.
The test checks the two colors independently and keeps the index of the
winning texel during composition.

The [display replay](../../../tools/parity/test_linux_x2_pararoid_floor.py)
and the packaged test compare 210 active pellet records during 1277–1445
and 916 more during 1776–2269. Each update stores a byte count, then in
slot order the little-endian 16-bit slot address and world X and Y,
the X fraction and the main routine byte. These are controlled sections
of the route. The intervening cutscene and the unresolved small effects
are outside the pellet comparison.

## Dust at the floor

The upper guard's small effect (`16`) is separate from the flying
fragments (`2B`). The [paired replay](../../../tools/parity/linux_x2_pararoid_floor.py)
identifies each request by matching X, Y, tile, attribute and size with
an unused OAM entry on the next display. The 131 starts produce 2,943
requests. All stay at Y 192 relative to the view and use attribute
`29`, queue zero. Subtypes 2 through 5 use poses A9–AB (7, 9 and 7
updates). The others use AC–AE (7, 8 and 7 updates).

The existing `PararoidS38Part.png` sheet contains these six poses in
columns 1–6 of strip 5, starting at (48,275), following the original
41 poses in the actor metadata. Count each opaque OBJ sample
independently of other objects and of the scanline budget. Compare
against BG1 using the effective vertical offset on the submitted frame.

| Existing sheet at the sample | Winner against the map | Samples |
| --- | --- | ---: |
| Same RGB555 | OBJ2 | 35,173 |
| Same RGB555 | BG1 high | 19,866 |
| Transparent | BG1 high | 43,920 |

The last exposed row is 190. The high foreground hides the absent
lower halves of the larger poses in this room. The checks below cover
creation and reuse across all 40 small slots.

## Checkpoint counters and tube effects

`e81b5074` uses the room request during the actor pass. At producer
1390 the parasite writes the four camera targets at `$01:C395`. On
that update the scroll reaches 2722. From 1391 through 1437 it
advances two pixels per update to 2816. The previous implementation
held 2722 for a second update. This delayed assembly and shifted
every subsequent event relative to the gameplay clock.

The [packaged stage](../../../XSharp.Tests/X2PararoidStageCompositionTests.cs)
starts with the generator word `C236` and clock byte 33 from the end
of READY at 1243 in the [paired trace](../../../tools/parity/linux_x2_pararoid_floor.py).
It retains the controller input on approach, the Buster tests and both
arm witnesses. The generator advances continuously through the fight.
The old correction just before the first attack has been removed.

On 1656 the tube releases seven fragments before `$01:CA3A` frees
the palette slot. The first fragment therefore uses `$1838`. The
seven use group 0C poses 53, 55 and 56 on the existing parasite
sheet, flipped horizontally. Out of 518 live records, 233 request
display and four are outside the view. All 229 remaining placements
match packed OAM. Before other objects and map priority, all 9,531
on-screen opaque samples match in RGB555. Each admitted piece takes two
random draws. Its fractional coordinates remain in the vacant slot.
The first floor fragment at 1778 reuses `$1838` with half a pixel on
each axis.

### What the trace compares

For each of 993 consecutive updates (1277–2269), hash the generator
word (little endian), one count byte, then the live effects in slot
order. Each entry has its address (two bytes), type, X and Y
(four bytes each, in 1/256 pixel units), pose without the flag bit,
draw request, horizontal flip and queue. The digest starts with
`8557C5FB785B9171`. Both sides include visits with no active effects.
The 4,060 records comprise 518 glass, 2,943 stationary clouds and
599 airborne fragment records. The queues are 0, 0 and 2 respectively.
The stage test also checks that each of these effects ignores gameplay
contacts. It does not disable collisions on the robot or its projectiles.

At the floor, `$04:9096` reserves a small slot before the horizontal
offset draw. `$04:90D7` consumes a delay on even ticks and advances
the part index only on success. The first volley has nine launches.
The landing at 2154 adds three more. The clouds stop at the foreground
in the reference. Measure each sample against BG1 in isolation. In
the host, each of the six distinct poses is taken from a real render
call before applying the same high cells.

| Pose | Exposed texels | First Y | Last Y |
| --- | ---: | ---: | ---: |
| 41 | 21 | 186 | 190 |
| 42 | 32 | 185 | 190 |
| 43 | 14 | 185 | 190 |
| 44 | 1 | 190 | 190 |
| 45 | 3 | 188 | 190 |
| 46 | 1 | 188 | 188 |

### Palette at the break

The paired route above retires palette program 1E on frame 1
(cursor `8115`). [The earlier fixture](b94-moth-glass.md) retired
it on frame 0 (`8112`). Preserve the seven colors at 71–77. The row
restored by `$01:CA6B` starts at 112 and is disjoint. The managed test
waits eight extra updates in a second approach to exercise the other
color. Both paths check the last published colors through handoff.

The old banner omitted 37 small-effect visits before movement. The
first test went red at 1081 with zero ticks left instead of eight.
With the normal opening, the managed test checks all 575 frames and
timers from 1081 through 1655, plus eight further visits on the
delayed approach. The last timer is now 2 on both paths. The second
path checks the other color using the same periodic rule.

### Checkpoint READY

The X2 USA dispatch at `$00:984F` installs the task at `$1CF8`.
Allocation at `$00:9868` precedes the first call to `$00:D008`.
While `$D2=2`, each subsequent `$00:98B7` visit dispatches the small
effects, the HUD and the camera. The first two player visits after
release are stationary. `$00:98FB` starts the ordinary draw and clock
sequence. The paired checkpoint observations give the following
boundaries in producer time.

| Producer | Task | Glass timer | Clock byte | Generator |
| ---: | --- | ---: | ---: | --- |
| 1079 | Allocate READY, brightness 1 | 0 | 33 | `C236` |
| 1080 | Initialize the small record | 0 | 33 | `C236` |
| 1081 | First color write | 8 | 33 | `C236` |
| 1113 | First enabled READY cell | 8 | 33 | `C236` |
| 1242 | Last enabled cell | 7 | 33 | `C236` |
| 1243 | Release READY | 6 | 33 | `C236` |
| 1244 | First stationary visit | 5 | 34 | `467C` |
| 1245 | Second stationary visit | 4 | 35 | `D34F` |
| 1246 | First moving visit | 3 | 36 | `79C8` |
| 1277 | First controllable visit | 4 | 67 | `8043` |

The [reader](../../../tools/parity/linux_x2_pararoid_floor.py) and
[packaged tests](../../../XSharp.Tests/X2CheckpointReadyTests.cs)
compare 167 records for producers 1079–1245. Each record contains
brightness, generator word, READY script, ticks, delay, image and
enable flag, glass timer and seven RGB555 words. The comparison
uses a zeroed task after release and checks the clock separately
when the original dispatcher exists. The unlimited profile has no
fixed small-slot address. It must honor the same checkpoint gate.

Normal packaged X2 stages 1–8 with native controllers start their
own fade at allocation. The host starts the level's music and
`OnReady` callback twelve updates earlier, leaving the first moving
player visit unchanged. The tests follow the eight first checkpoints
through that visit. The intro, imported openings, camera introductions
and other games have their own presentation paths. This comparison
covers logical records. It leaves the device output and the full
movie timelines open.
