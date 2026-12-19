# X1 highway light ownership

The Intro light uses two different pools in X1 USA Rev 1. A map marker
occupies a small-effect slot during the camera fill. Dispatching that
marker creates the fixed-color controller in the logical event pool.
The distinction matters for other actors competing for either slot.

## Reference timeline

Sample zero is the saved movie state. The observations below use the
first [Intro capture](0.json) and the [Vile capture](6.json). The engine
can derive the transitions from the [stage task](stage-opening.md),
the current scroll and the controller state.

| Samples | Small-effect slot `$1928` | Event slot `$1D08` |
|---|---|---|
| 0/0–44 | Vacant | Vacant |
| 0/45–68 | Pending type `$19` | Vacant |
| 0/69 | Pending while READY is reserved at `$1CE8` | Vacant |
| 0/70–232 | Released | Type `$11`, parameter 4, no scan |
| 0/233 | Released | Still reserved after READY exits |
| 0/234 | Released | First scan, gap 367 and parameter 0 |
| 6/2921 | — | Still live under forced blank |
| 6/2922 | — | Cleared with the stage |

## Allocation and transfer

1. The first column at `$85:82E2` starts with column 4 followed by
   `01 70 01 19 00 80 80`. The marker is at (128, 368), type 1,
   ID `$19`. Each fill update at `$80:99D7` adds 32 to the vertical
   scroll. The downward scan at `$80:DCAC` starts one column before
   the camera's left edge and checks ten columns. Its interval is
   `[scrollY + 240, scrollY + 272)`. The test at `$80:DD13` excludes
   368 at scroll 96 and includes it at scroll 128.
2. `$80:DD50` calls the pool dispatcher `$82:82AC`. Type 1 selects
   `$82:82D3`, the 32-byte small effects. The first free slot receives
   `01 00 00 00 00 80 00 00 70 01 19 00 02 FA 00 00` followed by
   sixteen zero bytes. The word at `+$0C` points to the stage record
   at `$7E:FA02`. No small-effect dispatch occurs during music upload
   or the first pass at `$80:9A30` that reserves READY.
3. The next pass at `$80:9A51` visits the small-effect slots in ascending
   address order through `$80:D345`. The `$19` table entry at `$80:F3EB`
   points to `$80:F4B6`, which calls `$82:F03A`. Stage zero selects
   `$82:F0D9`. It changes the marker ID to `$11` and checks for an
   existing controller through `$84:A20A`. With no duplicate it clears
   `$C9` and `$CB..CD`, writes `$13` to `$212C` and `$C0`, and stores
   `$BD` in `$CA`.
4. `$82:8307` finds the first free 16-byte event slot. This Intro starts
   with a cleared pool, so the slot at `$1D08` becomes
   `01 00 00 00 00 00 00 00 00 00 11 04 00 00 00 00`. The allocator
   increments the active byte and writes the ID, parameter and zero level.
   `$82:8398` releases the marker. Its old coordinates and ID can remain
   in memory after release. The event now owns the first slot shared
   with [locks and splitters](camera-locks.md).

## First update and retirement

The event stays unchanged for all 164 samples from its creation through
the return to gameplay. The first dispatch at `$80:9A6A` increments
`$0B9C` from `$3D` to `$3E`. The gameplay loop calls `$80:D39B` at
`$80:D294`. Entry `$80:F5BC` leads through `$80:F635` to `$82:FD0A`.
At horizontal scroll zero the first right anchor is 367. The scan
stores that gap at `+7` and replaces the initial parameter at `+$0B`
with zero. Phase and wait remain zero. A zero-HP dispatch would enter
the separate 60-tick death path, so advancing during loading would
corrupt both timing and color.

Gameplay imports preserve the saved slot without consuming a scan.
For example, at 3/55 the level changes to 1, clearing the left anchor
while retaining gap 436. At 3/56 the scan records left anchor 4975 and
gap 435. During the final fade, the controller survives until
[`$80:DB3F` clears the scene](password-screen.md).

[Ownership tests](../../../XSharp.Tests/X1HighwayLightLifetimeTests.cs)
cover the two pools, cancellation during standby and gameplay import.
[The color audit](../../../tools/parity/audit_x1_highway_color.py)
checks the living-player records against low WRAM. These checks do not
establish full-screen pixel parity.
