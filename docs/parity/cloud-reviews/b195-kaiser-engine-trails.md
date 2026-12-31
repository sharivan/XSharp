# B195. Charged shot and effect $34 in the Kaiser room

## Independent allocation limits

The [effect $34 study](../native-code/x3/x3-pool-f527-34.md) identifies
the charged and combined producers at $01:9107 and $01:C6D1.
Both compare the $0A82 count with 16 before scanning the forty small
objects at $1818..$1D17. The [CPU test](../../../tools/parity/test_x3_kaiser_trail_slots.py)
restores the private X3 opening boundary, moves the directions and jumps
20 visits earlier, then releases the buster at t185. It varies the live
counter and the headers independently before t189. A counter of 15 and
39 occupied headers still admit $1CF8. A counter of 16 or all 40 occupied
headers prevents entry to $01:87DD.

The projectile replaces a stale list 6 with list 0. Effect $34 copies the
gun address at +$0C and stores list 2 at +$12. Both position fractions
survive. For the first rightward particle the launch is at (1852,2635),
the offset is (-16,-14), and acceleration precedes the first movement
of 1496/256 pixels. Incoming X fractions 39 and 40 produce 1841 + 255/256
and exactly 1842. An incoming Y fraction of 173 stays 173/256.

## Engine checks

The initial seven managed cases all failed. A full pool admitted another
trail and all admitted positions lost their fractional bytes. Both
producers now call the shared small-effect allocator. The charged shot
and the trail identify their separate submission lists. Inside a list,
the weapon precedes the small effects and the lower effect address wins.

[DopplerSigmaTrailTests](../../../XSharp.Tests/DopplerSigmaTrailTests.cs)
checks both saturation paths, denial without an RNG advance, physical
slot release and replacement, and ordering after that replacement. The
stage test imports the previous slot occupants at the shortened fight
boundary. The first two palette controllers are live. The full route also
has $33/4E and $33/4D. The test reserves these two positions and restores
the fractions from Cap's earlier effects once. The lethal setup uses the
same one-HP adjustment as [the impact case](b195-kaiser-engine-missiles.md).

The shot appears in list 0 before the impact. The impact uses $18B8 at
t191..212. Eight particles are born at t189,193,197,201,205,209,213,217.
Particle 7 reuses $18B8 at t217 and precedes particles 1..6, while
particle 0 at $1898 still draws in front. At t193 particle 1 is now
1874 + 120/256 at the imported boundary. Without original slots its
X remains 1873 + 216/256 and there is no physical capacity check.

The engine counts live and queued trail entities for the separate cap.
Other producers sharing $0A82 and simultaneous pre-initialization
requests remain outside this check. The shortened entry does not
demonstrate an automatic replay of Cap's previous slot history.
The first checks cover object order.

## Charge on the return to idle

The [release control](../../../tools/parity/test_x3_kaiser_release_charge.py)
repeats the original room from the combat boundary at display 6398. The
CPU reaches $04:8207 in action $0866 with a pending request at $0A7B.
Charge starts before $04:8213 consumes the request. At $04:82F4 the
action is $0200. Either a held or a fresh fire button leaves the
counter at 0 and the phase at 2 on t1. Neither creates a pellet.
With no button down the counter and phase both stay at 0. The next
visit increments the held counter to 1.

For all 185 visits the CPU checks input, counter, phase, palette timer
and level against the lift recording. The clock reaches 20 on t21
and 80 on t81. CGRAM $91 alternates between $7BDE and $7FFF from t25.
The last highlight covers t181 and t182. On t183 the white is $7BDE.
The shot gets its slot on t185 with the old counter 183.

The [packaged control](../../../XSharp.Tests/DopplerSigmaReleaseChargeTests.cs)
previously found phase 0 on t1 and a counter of 182 at release.
The last highlight covered t182 and t183, with 420 incorrect colors
on t183. Both package variants failed the combined t182..183 color
digest while retaining coverage. The on-foot release now dispatches
the unmodified X3 buster clock with firing disabled on that visit.
The guard leaves upgraded arms, stored shots, other games and
custom timing profiles alone.

## Physical display and fall poses

The [lift observer](../../../tools/parity/test_x3_kaiser_engine_trails.py)
uses the previous release, controls and one-HP intervention. It adds the
40 small objects, the shot and missile records, and 73 VRAM observations.
Both isolated, muted BizHawk 2.11 BSNESv115+ runs used the supplied USA
image and CX4 firmware. The normal and paused consecutive passes matched
all 7,751 native 256 by 224 images (8:7), the observed memory domains and
3,663 additional WRAM records. The complete RGBA digest and all five
original products matched the historical lift control. Each run logged
two X11 BadMatch messages and zero Waterbox hash mismatches.

The producer at 6588 first appears on display 6589. Display 6590 keeps
the preceding DMA and 6591 shows the next producer. The physical check
retains that extra display. The stage comparison uses 44 logical visits
from t182 through t225, counting the held image once. It uses the current
world camera position, including the vertical shake.

| Physical winner | Opaque positions |
| --- | ---: |
| X | 21,829 |
| Charged shot | 13,120 |
| Missile | 1,692 |
| Impact | 6,793 |
| Trail | 1,482 |
| BG2 high | 5,787 |
| BG1 high | 4,922 |
| Other objects | 6 |

The native calculation resolves OAM first. The shot wins 496 positions
over X and 348 over its trails. The impact covers 138 additional points
of X. The display test checks all 55,631 selected positions against the
captured RGB values, including the BG winners. It also checks OAM
packing, line budgets, queues, attributes, the X3 player tile transfers
and the first fractional position of every trail.

[The packaged test](../../../XSharp.Tests/DopplerSigmaTrailColorTests.cs)
composes the five selected object types in their actual render order.
It compares the coverage mask and the BGR555 result, using a separate
opacity bit for black. Before the change, X had two wrong pixels on
each of t186..218. The optional fall resource supplies poses 26, 27,
35 and 36 from the same private transfer table as the contact bank.
All five ordinary armor lists have separate checks. The four added rows
occupy 5,132 bytes and the existing three generated files stay identical.
Mixed armor sets retain their common graphics. Packages without the
extension retain coverage checks and the two differing colors on each
of those 33 visits.

At t219 the original wait owns X's idle image even at three HP. The
ordinary tired pose differed in 61 covered positions and 194 colors
at common positions on each of seven visits. Kaiser now exposes its
existing wait image while closing. Both package variants pass coverage
and color comparisons for t219..225. This applies to the render input
and preserves the wait controller and the player's health.

The original stage hashes cover the five selected object groups before
BG occlusion. The [map comparison](b195-kaiser-engine-page.md) extends
these checks to both high planes, including the early pair at t182..183.

To repeat, set XSHARP_TEST_ROM_X3 and point XSHARP_TEST_KAISER_TRAILS
at the private normal and paused lift directories' parent. From
tools/parity, run the observer with --write to regenerate the compact
[projection](b195-kaiser-engine-trails.json), or without flags to
compare it. The independent admission test uses XSHARP_TEST_KAISER_LIVE
from the earlier room study. Run the charge check via
`python -B -m unittest test_x3_kaiser_release_charge`.
