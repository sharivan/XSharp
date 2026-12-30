# B37–B38 • X2 Slidame, the ladder under the closed shaft

This compares three uninterrupted returns to the closed shaft at
`999a448e642383ac27becbd99b747a622864db12`. It follows the
[CPU analysis](../native-code/x2/x2-shared-08b334.md) through the
later world collision pass in XSharp.

## Controls

Use visit zero for the first body dispatch. Both runs begin with a
falling player at 16 HP and an open shaft. Hold the camera at the
marker minus (128, 112). In the CPU fixture the wide focus limits
leave the scroll unchanged while the camera runs. The managed
fixture fixes the scroll directly. The first clock is 51 for
events 56 and 55, and 115 for event 40.

| Stage, event | Player start | Hold Right | Hold Down | Map change | Parked | First Up |
|---|---|---|---|---:|---:|---:|
| 00, 56 | 6528, 751 | 6–46 | 47–90 | 210 | 315 | 316 |
| 09, 55 | 1368, 3759 | 6–52 | 53–96 | 323 | 364 | 365 |
| 09, 40 | 856, 2959 | 241–252 | 253–296 | 345 | 385 | 386 |

All other inputs through parking are neutral. Hold Up for 26 visits
then Jump alone for two. Player position, velocity, action and HP
are checked from admission. Use 1/256 pixel for motion, increasing
downwards for Y. The standing position is 17 pixels above the
ladder's top cell with a retained Y fraction of 128. Entry moves
the integer X onto the ladder while retaining its fraction. The
descent adds 24 pixels on entry and 33 steps of 376/256. The player
waits 55 + 248/256 pixels below the top.

The cell just above the ladder changes from empty to $3B. The top
and next lower cell stay $13 and $12. In the managed test,
`Layout.GetMapAtCell` reads the live geometry by row and column,
avoiding a second conversion through the world offset (0, −1).

## Where the runs separate

At the 24th Up visit the CPU's prior integer Y minus 22 still samples
$13. One upward step later the same sample reaches $3B. The unsigned
comparison at $08:B337 and branch at $08:B339 bypass the store at
$08:B34D. The player keeps the existing ladder action, with no
displacement or upward speed. Center and lower samples still see $12.

| Stage, event | First difference | Ladder X | CPU Y after Up 26 | XSharp Y after Up 26 |
|---|---:|---:|---:|---:|
| 00, 56 | 340 | 6584 + 240/256 | 788 + 184/256 | 786 + 200/256 |
| 09, 55 | 389 | 1432 + 192/256 | 3796 + 184/256 | 3794 + 200/256 |
| 09, 40 | 410 | 872 + 208/256 | 2996 + 184/256 | 2994 + 200/256 |

At the reference revision, `Player.cs` lines 2858–2893 check a
center point for the top of a ladder. The held-Up path assigns
upward speed again. It moves an extra 376/256 on Up 25 and 120/256
on Up 26. On that visit the `BlockedUpEvent` listener sees
`LADDER`, `OnLadderOnly` true and VY −376/256. The callback
in `Player.OnBlockedUp` (lines 1492–1540) calls
`SetAirStateAnimation`, selecting `GOING_UP` by the end of
the update. Jump on the next visit leaves both runs in `FALL`.
There is no displacement on this first falling visit. XSharp
retains −376/256 while the CPU reports zero. The next visit
moves down 64/256 in both runs, leaving a difference of 496/256
pixels. X and health stay equal.

## Controls at contact

For event 40, expanding the fixture's update calls at each contact
preserves all 414 stock observations. This checks the order of
`SetSlidameFrame`, contact refresh, input, `OnThink`,
`OnPostRender`, physics and the encounter pass. A second control
keeps the same input and sets only an upward VY to zero after
`OnThink` on a ladder with $3B at the prior Y minus 22.
All six interventions are −376 to zero. The three controlled
runs agree with the CPU on all 1151 visits, with no ceiling
callbacks. This isolates the missing stop on this material.
It leaves other materials and ladder profiles open.

Continue event 40 to 64 held Up visits from the same CPU state
after visit 411. X stays at 872 + 208/256. Native Y stays at
2996 + 184/256 with no further upward stores. The managed
player falls and remounts the ladder twice.

| Up visits | Stock action | Stock Y minus CPU Y in 1/256 pixel |
|---|---|---:|
| 25 | Ladder | −376 |
| 26–27 | Going up, fall | −496 |
| 28–36 | Pre-climb, ladder | −432 |
| 37–38 | Going up, fall | −552 |
| 39–47 | Pre-climb, ladder | −488 |
| 48–64 | Ladder, stationary | −488 |

Here the ceiling callbacks are at visits 411 and 422. Jump at
450 and 451 still selects falling and moves down by 64/256 on
the second visit. The final Y difference is 488/256. Applying
the same VY control on Up 25–64 gives agreement on all 452
visits and no callbacks. This is a dismount from below. The
runs leave the report of a living, unresponsive player above
the shaft unconfirmed.

## Reproduction

Use an approved X2 image in `XSHARP_TEST_ROM_X2` for the CPU run.
The [optional CPU test](../../../tools/parity/test_x2_slidame_motion.py)
compares all 1151 player visits and the 40 additional visits on
the extended branch against a compact motion calculation.
It uses the same placements, terrain, raw
button mapping and $00:CE73 scheduler boundaries as the
[approach tests](../../../tools/parity/test_x2_slidame_approach.py).
No position, velocity, HP or actor is reset during the route.

The [optional managed test](../../../tools/parity/test_x2_slidame_managed.py)
requires a .NET 9 SDK and the Git object for the revision above.
Set `XSHARP_TEST_CLOCK_BUILD` to its `XSharp.Tests/bin/Release/net9.0`
directory including dependencies, the X2 enemy assembly and portable
PDBs. The [runner](../../../tools/parity/managed_clock_control.py)
builds a temporary control with audio disabled. The
[symbol checks](../../../tools/parity/managed_field_symbols.py)
compare the assembly and PDB identifiers and hashes of the
listed sources. They do not attest every file in the build.
It checks 3620 managed visits from nine starts. The harness
verifies both stage packages byte for byte against the
same revision, then points the test process at the checkout for
`LoadSlidamePlacement`. It does not alter either package. The CPU and
managed checks can be run independently from the checkout.

```sh
python tools/parity/test_x2_slidame_motion.py --replay
python tools/parity/test_x2_slidame_managed.py
```
