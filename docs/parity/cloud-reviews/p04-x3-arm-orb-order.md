# P04 · X3 upgraded arm submission order

The first climbing inversion occurred at display 107, between the
player and the orbiter in slot `$1118`. The existing arm controller
already selected the correct list. The render layer did not follow the
selector through its orbit.

## Order within one task

The initial weapon request clears offset `+$12`. The core writes `$0C`
at `$01:C119`, so its ordinary carrier bypasses packing. At `$01:C3D2`
each orbiter reads the current pattern's selector. The three parts enter
in descending subtype order, which is ascending physical slot order.
They start on lists 6, 2 and 2. List 2 precedes the player and list 6
follows the player. The original shot sweep visits all three before the
enemy sweep. The [orbiter controller](../native-code/x3/x3-pool-f7a8-1d.md)
also records the selector for each delayed history reader.

The runtime reinserts just the part changing lists. An equal selector
requires the original sweep and slot order. A first trial using only
the moving selector fixed the player comparison but put the orbiters
behind Head Gunner and Meta Capsule on list 6. The captured list exposed
310 remaining inversions involving orbiters before the first hold.

The test seeds the previous occupant's selector with 8 immediately
before each setup. Head Gunner and Meta Capsule overwrite it with 6
at `$07:C457` and `$07:C084`. Their submission order now uses the
enemy sweep. The suspended Meta Capsule projectile writes 4 at
`$04:F268`. Caterkiller writes 6 at `$07:A2BD`. The imported arm in X2
keeps the host's existing order.

## Unassisted and CPU comparisons

| Recording | Displays audited | Orbiter submissions | Pairs involving orbiters | Inverted before | Inverted now |
| --- | --- | ---: | ---: | ---: | ---: |
| Climbing to body armor | 107–154 | 144 | 930 | 235 | 0 |
| Neons to heart tank | 388–475 | 171 | 339 | 192 | 0 |
| Frost Shield | 1,127–1,204 | 135 | 403 | 154 | 0 |

No live pair in the table is unavailable. Across the entire climbing
window all 1,543 same-plane pairs agree. The complete climbing replay
still loses a post at 155. That is now the first difference in movement
and order. Across 1,364 states, the end-of-display comparison improves
from 1,203 inversions to 442 with the same 1,539 unavailable pairs.
The neon route has 1,800 resolved pairs and 257 unavailable across
the recorded end states. Its earlier effect allocations still differ.
Frost Shield keeps the 21 missed posts across 5,516 states. Its first
remaining order discrepancy is at 2,035 in this build.

Repeat the [private export](p04-x3-catfish-shaft-actors.md) separately
for all three recordings. Use the verified US source and captures. Set
`XSHARP_TEST_X3_CATFISH_CLIMB_TRACE`, `XSHARP_TEST_X3_CATFISH_NEONS_TRACE`
and `XSHARP_TEST_X3_FROST_TRACE` to their respective outputs. Run the
[managed tests](../../../XSharp.Tests/X3ArmOrbOrderTests.cs), the enemy
tests for the four controllers above and the
[opening regressions](p04-x3-catfish-sprite-rows.md). In `tools/parity`
run

```sh
python -B -m unittest test_x3_arm_orb_order
```

The CPU comparison reads transient lists before consumption. It supplies
no data to the player or the renderer. These remain partial regressions.
