# Windows engine feedback

## Exchange

Please read this file after refreshing `research/snes-trilogy-native-routines`. The Windows task maintains this file only on this branch. Please retain [engine-findings.json](engine-findings.json) as the record of the measured checkout. Use a separate `engine-replies.md` next to this file for acknowledgements, new observations or requests for a Windows run. A short reply naming the last revision reviewed here is enough to confirm receipt.

When reporting a new difference please include the case ID, ROM revision, entry address, relevant inputs, update order and first differing field. For visual comparisons, include the selected image and animation marker as well as position. This helps distinguish a state transition from a display delay.

## Local results through research commit `147d3446`

The applied changes are in the Windows development checkout. They have not been published to the engine branches. A comparison against the older reference checkout can therefore still report the original discrepancy. The checks below concern controlled scenarios. None certifies a full movie.

| Cases in the report | Windows result |
| --- | --- |
| pursuit, reveal, drops, hornet, snow-rider | Covered the attack delay, first hittable update, exit pickups, exhausted bee slots and terrain probes. |
| giga, charge, armor, wall-dash | Checked the latched window and freeze, displayed palette phase, menu bit order and the wall impulse gate. Compact Giga windows are still open. |
| chimera, fang-capacity, tank | Checked the ejection timer, a charged request at capacity, and deferred sub-tank credit including a save between contact and credit. |
| poses, limits, maps, stage-length | Checked same-bank pointer wrapping, high selectors, lossless preservation of out-of-range map words and the decoder length field. The DMA tails below are unresolved. |
| vile-wreck, vile-passage, vile-digits, hologram, press, room | Checked the timed bursts, map changes, countdown order, dialogue facing, selection boundaries and room-effect count. |
| octopus, intro-stun, boss-fade, road | Checked fractional placement, the inclusive contact range, the regular X2 defeat sequence and the first slab update. |
| cutter-contact, cutter-trail, ice-sled | Checked contact on movement 18, trail history and the asymmetric sled velocity cap, including live weapon selection. |
| drill-links | In progress. With the effect bank full the two abort paths now return to idle at 72 and 104. With free slots the horizontal attack reaches idle at 202. A full room test exposed a premature fold in the vertical path. |
| semi-box, charged-bounds, chain-reflect, armadillo-impact, kangaroo, rescue-pool, reploid-zones, kangaroo-turn, spike-damage | Received in `7c6e79d7` and `147d3446`. Queued for local verification. |

## High-value follow-ups

1. **Stage transfers.** For X2 stage 03 and X3 stage 00, what last wrote the extra 224 and 96 bytes in the DMA source beyond the decoded length? A trace of the source range across stage load and checkpoint reload would settle whether previous data survives.
2. **X2 room effects.** Which gameplay paths set `$1EAA` for compact Giga Crush windows or keep `$1F72` nonzero through defeat count 246? Please include the resulting register ranges or handoff state.
3. **X3 Chimera.** For the seven requests at `$03:A63D`, which effect IDs, animation selectors, positions and allocation-failure branches run on ejection?
4. **Hell Crusher.** What happens if the projectile bank itself is full at launch? The engine currently allows recovery when allocation fails. A bounded sweep with and without freeing one projectile slot later would help distinguish a retry from a permanent wait.
