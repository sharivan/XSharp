# B72 • Entering the Kuwanger lock from the left

The two user clips identify X1 USA Rev 1, BSNESv115+, SHA-1
`C65216760BA99178100A10D98457CF11496C2097`. This investigation uses
short input prefixes and selected initial coordinates from those clips.
The [CPU run](../../../tools/parity/test_x1_kuwanger_entry.py)
executes X1 USA **1.0**, SHA-1
`449A00631208FBCC8D58209E66D0D488674B7FB1`. The instruction addresses
refer to that target. No Rev 1 ROM, save state or frame-by-frame
reference for these two clips is loaded by the CPU run.

| Input source | Movie length | Prefix used | Initial position, 1/256 pixel | Initial scroll |
|---|---:|---:|---|---|
| Kuwanger Stage (before Iceless) | 1341 | 98 | 391176, 700208 | 1400, 2560 |
| Kuwanger Stage (after Iceless) | 1409 | 83 | 417224, 220966 | 1501, 765 |

The second starting point and scroll equal the endpoint of the
[historical 418-input run](../native-x1-kuwanger-focus/README.md).
The optional movie test verifies the two archive hashes, core,
revision, lengths and exact button prefixes independently.

## Player, camera, then event

Start with the target's stage 07 foreground, original button table,
an idle entry on $3B support, boots and a 16-HP test player with
seven spare lives. The
starting view spans possible X origins 1280–1536. The lower
limit is 2560, with the top pinned to 2560 in the first run
and open to 0 in the second. The first route includes the already
resident type-2 lock in slot $1D18. The second includes no lock.

The player and camera use the [elevator check's scheduler
windows](../native-x1-elevator-follow/README.md). Each input reaches
$80:E559 from $80:9A6A. The contact pass and foreground scroll
complete at $80:D28D. The check then enters $80:D2A0 for the event
pass. The bounded player wrapper omits the bookkeeping interval
between $81:816B and $81:817F. The probe rejects reads of its omitted
counter. Other actors, splitters, foreground transfers, the
secondary background and effect passes are outside this control.
No player adjustment is supplied between visits. Both prefixes
end before the next fall-initialization boundary at $81:8526.

In the first run Right begins on 55. Add Up on 62, Dash on 64
and Jump on 76. Region $07 is the [stage's placement
65](../native-x1-kuwanger-locks/README.md). Its marker is at
(1552, 2720), while the rectangle starts at X 1536. The first
qualifying position on 63 is 1536 + 112/256. The foreground pass
has already published the origin and effective bounds when $81:F708
requests top 0 and left 1536. The first four crossings reproduce
the translated position inputs of `X1KuwangerCameraTests.cs`
lines 41–72 with a world offset of (1280, 2432).

| Input | X in 1/256 pixel | Y in 1/256 pixel | Left scroll | Active minimum X | Active minimum Y |
|---:|---:|---:|---:|---:|---:|
| 62 | 392952 | 700208 | 1406 | 1280 | 2560 |
| 63 | 393328 | 700208 | 1408 | 1280 | 2560 |
| 64 | 394213 | 700208 | 1411 | 1413 | 2558 |
| 65 | 395098 | 700208 | 1415 | 1417 | 2558 |
| 66 | 395983 | 700208 | 1418 | 1420 | 2558 |
| 76 | 403948 | 700208 | 1451 | 1453 | 2558 |
| 77 | 404833 | 698909 | 1453 | 1455 | 2553 |
| 89 | 415453 | 688313 | 1494 | 1496 | 2556 |
| 90 | 416338 | 687846 | 1498 | 1500 | 2556 |
| 98 | 423418 | 686414 | 1525 | 1527 | 2558 |

The top of the view stays at 2560. The active upper limit follows
the player's negative integer displacement while opening. The player
leaves the rectangle through its top at 90. The last request persists.
The second route changes direction during ascent and reaches
(1498, 740) on 83 with unchanged limits.

## How far can the new left edge push X?

A control keeps the first 63 inputs and releases all buttons from 64
through 133. It runs twice, with slot $1D18 active and then with that
slot disabled before the first input. Up to the first crossing both
runs have the same position and camera. With the event absent the
scroll stays at X 1408 and the player stays at 1536 + 112/256. With
the event present there are 71 successive command pairs. The first
request affects the active minimum on 64 and visible scroll on 65.
The minimum closes by two pixels per visit until 127. Scroll reaches
1536 on 128.

| Visit | Left scroll | Active minimum X | Player X, integer part |
|---:|---:|---:|---:|
| 63 | 1408 | 1280 | 1536 |
| 64 | 1408 | 1410 | 1536 |
| 65 | 1410 | 1412 | 1536 |
| 124 | 1528 | 1530 | 1536 |
| 125 | 1530 | 1532 | 1538 |
| 126 | 1532 | 1534 | 1540 |
| 127 | 1534 | 1536 | 1542 |
| 128–133 | 1536 | 1536 | 1544 |

The four passes through $80:E131 on 125–128 move the player with
zero velocity. All four retain the low byte 112. This makes it
possible to distinguish a camera correction from normal walking
or dash motion in a trace.

## The same marker under both loader policies

The [managed control](../../../tools/parity/test_x1_kuwanger_entry_managed.py)
uses the tested sources at
`999a448e642383ac27becbd99b747a622864db12`. It reads just the
marker and matching trigger metadata in
`XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel`, puts them in the
empty test package and calls `LevelEntityLoader.Prepare`. The trigger
is admitted before the first visit. The test uses the real partition,
`CameraLockTrigger.DoFrame` and `Camera.PostThink` in that order,
after the player step. Each movie prefix runs twice. One pass
supplies each CPU position to the camera. The other uses the strict
player controller, real button transitions and physics with only
the initial position supplied. The release control uses that same
physics path. All three support runs use solid cells checked against
the target map. In the full entrance run they span X 1504 through
1680 at Y 2752, in the release control 1520 through 1552 at Y 2752
and in the exit run 1568 through 1616 at Y 880. Coordinates identify
the top left of each 16 by 16 cell. These are isolated floor
fixtures. They omit distant terrain, the allocator, other actors
and devices. Null effect factories suppress dash particles.

At every physical visit the test checks both coordinates and both
controller velocities before the camera pass. During the two movie
prefixes these match the target, including zero horizontal movement
on the jump input and the turn in the second prefix. The release
test checks the incoming player X from the preceding camera pass.
All modes also check the post-camera position, origin, prior origin,
active bounds, requested bounds and trigger count.

| Loader setting | Initial trigger origin | X1RegionIndex | Trigger at load |
|---|---|---|---|
| Original slots | 1552, 2720 | 7 | Placed |
| Ordinary | 1536, 2688 | Empty | Spawning |

Both rectangle projections cover exactly X 1536–1695 and
Y 2688–2751. Both first apply the requested limits on input 63.
In `XSharp/Engine/IO/LevelEntityLoader.cs` lines 640–655 only the
streamed trigger receives the index. In
`Entities/Triggers/CameraLockTrigger.cs` lines 96–104, only a trigger
with that index records the preceding window. With the index,
`Entities/Camera.cs` lines 650–658, 721–777 and 851–856 retain that
window through the contact visit. The effective minimum then
converges after each scroll.

Without the index the managed camera treats X 1536 as the active
minimum on the first contact. It advances from the prior 1406 toward
1536 at eight pixels per visit. The new left scroll on 63 is 1414
and reaches 1536 on 79. The player correction on the release route
then occurs all at once on 79. Moving only the index between the
two treatments reverses these outcomes.

| Input window | Visits | Different left scrolls | Different active minimum X | Different previous lefts | Different player X |
|---|---:|---:|---:|---:|---:|
| Before, positions or physics, indexed | 98 | 0 | 0 | 0 | 0 |
| Before, positions or physics, no index | 98 | 36 | 36 | 35 | 0 |
| Release, physics, indexed | 133 | 0 | 0 | 0 | 0 |
| Release, physics, no index | 133 | 65 | 64 | 65 | 49 |
| After, positions or physics, no marker | 83 | 0 | 0 | 0 | 0 |

Counts are per run. Together the 14 combinations cover 1,482 managed
visits. The 49 different release positions span inputs 79–127. The
`--original-object-slots` switch in `XSharpDemo/Program.cs`
lines 98 and 146 selects the indexed path. The movie parity
command already sets that option in
`tools/XSharp.X1MovieParity/Program.cs` line 103. The difference is
specific to loader policy in this isolated control. It does not
account for later discrepancies in full Rev 1 movie runs.

## Reproduction

Use the approved X1 USA 1.0 image in `XSHARP_TEST_ROM_X1`.
To check the source inputs too, point `XSHARP_TEST_X1_KUWANGER_MOVIES`
to the local directory containing both original BK2 files. The
archive check is optional. The CPU controls use the stated numeric
inputs and may run independently. For the .NET control, follow the
[local build instructions](../native-field-controls/README.md)
and set `XSHARP_TEST_CLOCK_BUILD`.

```sh
python tools/parity/test_x1_kuwanger_entry.py --replay
python tools/parity/test_x1_kuwanger_entry_managed.py
```
