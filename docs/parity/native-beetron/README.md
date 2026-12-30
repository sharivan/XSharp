# B57 · X2 Beetron and the three Flame Stag walls

The [actor listing](../native-code/x2/x2-actor-beetron.md) established
two placements, the linked setup and three possible map records.
The [wall listing](../native-code/x2/x2-shared-07d47b.md) and
[CPU tests](../../../tools/parity/test_x2_beetron_walls.py) follow all
three sequences on the original stage 04 foreground. These tests also
supply a B59 player contact and a B60 destruction control.

## Reproduce the first timing difference

Count the first enemy scan after camera admission as zero. The first two
small slots are free. Visit zero initializes the body. Visits 1 and 2
create the drill and jet respectively. With the second slot blocked, only
the second allocation retries. A successful link is retained.

Move X right one pixel on visit 3 using the terrain code at `$00:CF10`.
The input center is six pixels short of the wall, 48 below the top map.
The resolved center is seven pixels short. The returned side bit is one
and the material is `$33`. One pixel less motion gives no side bit.
Moving at the top cap gives side bit one and material `$3B`. Both controls
leave the actor waiting.

| Stage 04 event | Camera top left | X after contact | Body at impact | First damage | Impact | Edit | Clear |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| 45 at (1688,1536) | (1584,1200) | (1769,1312) | (1723,1307) | 143 | 149 | 150 | 151 |
| 45 at (1688,1536) | (1584,1456) | (1769,1568) | (1723,1563) | 143 | 149 | 150 | 151 |
| 2 at (280,2656) | (192,2640) | (377,2752) | (331,2747) | 150 | 154 | 155 | 156 |

The actor takes camera Y minus 32 on visit 3. From visit 4 the camera and
player are held still. Enemy and small-slot visits continue in order. The
first aligned visit is 98. At 99 the body requests program 3 and the links
consume `$09` and `$0F`. Visits 100 through 120 see bit seven clear at
`$07:D344`. The animation tail sets the bit on 120. At 121 the body
requests program 5, the jet consumes `$0E` and the timer becomes 120.
Visit 122 decrements and moves 24/256 pixel.

**Compare at visit 110.** In XSharp `999a448e642383ac27becbd99b747a622864db12`,
`XSharp.Enemies.X2/Enemies/Functional/Beetron.cs` lines 21 and 119–138
set a twelve-update windup. With alignment on 98 and one update per
visit, that counter requests horizontal thrust on 110 and moves on 111.
The CPU stays stationary through 121. Check these transitions before
comparing wall timing at equal frame numbers. This comparison uses the
source and a matched alignment boundary. No live host frames were sampled.

## What changes on each visit

**Before impact.** In each controlled run ordinary player HP starts at
16 and receives 12 then `$8C` before wall contact. No player update
consumes that status in the fixture. For moving visit *n*, displacement
before wall correction is 12 × *n* × (*n* + 1) subpixels. Neither approach
reaches the speed cap.

**Impact.** The terrain sweep reports side one and material `$33` at
speed 672/256 for event 45 or 792/256 for event 2. Body X is corrected to
wall X minus 53. Request `$22`, the `$3C` argument at `$08:DF87` and body
selector 6 precede the special branch. Both small headers and links clear
immediately. All six original maps still block the next player step.

**Next enemy visit.** The absolute differences from shared spawn X and Y
must each be less than 768. At 767 the action runs. At 768 it skips both
the effects and the edit. The passing action selects body program 7 and
performs the following work.

1. Search seven times for ID `$2B` records. Parameters are `$C4`, `$C5`,
   `$C6`, `$C7`, `$C8`, `$CB` and `$CA` in that order. The former drill
   and jet slots are already available.
2. Select a fixed strip by current integer Y. At `$2A:A8C4` write the six
   map words in ascending world Y. Before each store the tests read all
   six words, verifying each intermediate state. Only after the sixth
   store can `$2A:A95A` submit a display update.
3. Search sixteen times for `$2B/CC`. The first successful child starts
   24 pixels below the top map. Each success consumes one random draw,
   keeps X within the selected 16-pixel column and advances Y by four.
4. Request `$23` at `$08:E0F3` and search one more time for ID `$02`,
   parameter 5, at body origin. It needs a 24th vacancy. At 23 vacancies
   the fragments fit but the explosion does not. With zero vacancies
   all 24 searches, the map changes and the request still occur.

| Body Y | Strip top | Foreground word offsets in bank $7E | New map IDs | Submitted cell counts | $A6 after |
| --- | --- | --- | --- | --- | ---: |
| Below 1408 | (1776,1264) | 43FE, 4C1E, 4C3E, 4C5E, 4C7E, 4C9E | 1–5, 22 | 5 then 1 | 64 |
| 1408–1663 | (1776,1520) | 4DFE, 5C1E, 5C3E, 5C5E, 5C7E, 5C9E | 1–6 | 5 then 1 | 64 |
| At least 1664 | (384,2704) | 7F30, 7F50, 7F70, 7F90, 7FB0, 7FD0 | 1–6 | 6 | 56 |

Both high strips begin on row 15 of a scene. WRAM updates top to bottom
across the scene boundary. Display submission starts with the wrapped
five cells. An off-camera band control still changes all six words with
no display submission. The controller at `$07:D47B` takes a Y band.
The comparison in `Beetron.Wall.cs`
walks upward from the actual hit and checks the two caps and four wall
cells. The supplied three columns satisfy those checks. The off-camera
control varies body Y on purpose and establishes no extra real placement.

**Solidity.** Immediately after the edit the two caps retain material
`$3B`. All four interior maps resolve to zero. Repeating the one-pixel
sweep at relative Y 40 or 56 passes. At 24 or 72 the player still overlaps
a cap and the result is `$3B`. A second waiting Beetron receives no
activation from the opening. On the following enemy visit `$00:DB4B`
clears the body while all 24 records remain active in the free-pool run.

The front-end source in `Beetron.Wall.cs` calls `SpawnExplosion` once
after the edit. The two native fragment loops are absent there.
The CPU observations separate those loops from the explosion and from
the map change. They establish requests and queue counts only. They do
not measure the interrupt, visible destruction frames or audio output.
