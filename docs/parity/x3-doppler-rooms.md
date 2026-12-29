# X3 Doppler III transfers

The [admission comparison](native-x3-gauntlet/README.md) recorded eight
missing rematches and eight working ordinary placements. Loading every
boss at the same checkpoint would also be wrong. At point 6 the original
camera walk reserves four consecutive records and keeps a single match.

| Pad | Checkpoint | Selector | Actor | Surviving slot |
|---:|---:|---:|---|---:|
| 1 | 3 | 4 | Blast Hornet | `$0D18` |
| 2 | 4 | 5 | Blizzard Buffalo | `$0D18` |
| 3 | 6 | 7 | Toxic Seahorse | `$0DD8` |
| 4 | 6 | 11 | Neon Tiger | `$0D18` |
| 5 | 5 | 8 | Volt Catfish | `$0D18` |
| 6 | 6 | 6 | Gravity Beetle | `$0D58` |
| 7 | 8 | 10 | Tunnel Rhino | `$0D18` |
| 8 | 6 | 9 | Crush Crawfish | `$0D98` |

## Room data and selection

The [pad, reload and checkpoint study](native-code/x3/x3-additional-checkpoints-12.md)
ties type 0, ID `$0D` to a stage-object record. The eight marker subtypes
set both a checkpoint and a room selector. Point 7 is an independent story
route and has no corresponding rematch pad. Occupied bits at `$1FDA`
disable completed pads. The first contact uses integer centers and keeps
both player fractions. Only floor contact starts the two 24-visit motion
phases. The handoffs preserve the preceding X writes.

The one-shot [type 1 marker](native-code/x3/x3-pool-f527-3a.md)
draws the sealed pads. It competes for a record in the forty-slot
effect pool at `$1818`. On its first visit `$01:ED50` checks the
completion bits in ascending order, independently of which pads are
visible. Each set bit runs three vertical columns of five map cells
through `$02:C411`. Use the pad subtypes to recover all eight centers
from the native placements. Missing or duplicate subtypes cannot
safely address the corresponding map patch.

The original package exports checkpoints 0–2. New exports read nine
records when the original stage 12 pad controller is present. The existing
package remains byte-for-byte unchanged. Runtime supplementation requires
the supported source revision, the original level ID, all eight native
markers and matching boss placements. Explicitly authored checkpoint
lists take precedence. The six additional records use the native
`$06:AECC` table, including Buffalo's double-width room. The story room
uses object selector 16 only when its exported map resources agree.

## Stage progress

A selected rematch owns the fight after the player finishes arriving.
Competing records have no collision, rendering, HUD or victory handler
and expire on first dispatch. Without a selected pad, opening a checkpoint
alone cannot choose a boss. Ordinary placements still use their original
single-boss path.

The room completion callback requests the same short reload to checkpoint
1 as `$04:D8E1` and sets the appropriate bit, with no ordinary stage
victory request. A remaining-life retry at any nonzero Doppler III point
also selects 1 at `$00:9D2F`. Starting a new stage clears both the mask
and active selector. Their absence in an older session means both are
zero. An active selector cannot refer to a completed rematch.

The player snapshot at `$00:9F41` retains HP, weapon selection and
conditional stored shots. `$00:9FA4` restores the extra bytes only for a
selected Hyper Charge with nonzero activation. The player initializer
at `$04:80CC`, `$04:80CE` and `$04:80D0` clears those three stocks
before the first player return. The separate mode byte survives. In
this route `$04:AB4A` sees action `$22` throughout teleport and
landing. With four points of energy, mode 6 therefore waits until
the visit after landing, then changes to 4 at `$04:AB5B` and to 2
at `$04:AB47`. Less than one whole point clears the activation at
`$04:AA46` before that test.
The current player must be alive before a short reload can replace the
room. Stage loading still clears placements and installs the destination
camera, resources and player. It skips the READY sequence.

## Validation and remaining work

Run `python -B -m unittest test_x3_gauntlet test_x3_doppler_retry test_x3_doppler_hub` in
`tools/parity` with `XSHARP_TEST_ROM_X3` pointing to the authorized USA
image. The retry control covers all nine points on stages 11, 12 and 13
with zero, one and two lives. It supplies a return for the brightness
worker and checks the decremented lives at that call separately.

The CPU hub controls cover all eight individual bit masks, zero, all
bits and the complementary mixed masks. They also exercise the independent
story gate with all 256 acquisition masks. The Hyper Charge control
keeps the real scheduler, loader, player and boss scripts from the
previous [transfer test](../../tools/parity/test_x3_gauntlet_rooms.py).
It uses explicit display grants, a partial bar and selected armor.

The filter `FullyQualifiedName~Doppler` includes all eight factory
selections, the four competing records, rejection without a valid
selector, completed bits, legacy checkpoint imports and session
validation. The packaged run admits all eight bosses after the ordinary
campaign wins, checks their original slots, signals completion and
checks each short return to the hub. A separate directional input
sequence jumps into the eighth pad and reaches Crawfish without a
direct room request. An independent control spends a life and checks
that the return retains the existing mask. HP, stock initialization,
lives, weapon selection, energy and the random seed have separate
assertions with sound muted at channel construction.

Before these changes the packaged retry selected point 6 instead of 1,
an active Hyper Charge lost its resume phase on the first teleport
visit and completed pads retained the old foreground. The controls
distinguish unselected Hyper Charge, a selected but inactive weapon
and an active mode with and without one full point of energy.

The forced completion signal does not measure the fight or its defeat
animation. The independent point 7 story, exact timing of room loading,
palette transfers and full rendering order still require separate
checks. These tests do not certify movie parity.
