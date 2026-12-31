# P02. Live inputs, fragment controllers and fixed armor

The independent packaged replay from the saved US X3 Frost Shield movie
still has its first extra task at display 734. On the uncoupled run the
horizontal difference was +376/256 pixels, camera X was two pixels ahead,
the logic and task counters were 235 and 82 instead of 234 and 81, and
the RNG word was 42887 instead of 14304. No frame index or recorded
control word enters the engine to compensate for that difference.

## Bounded CPU visits

The saved menu has both active armor slots hidden. The remaining wait
expires on sample 3. At $00:CB35 both gates change from 0 to 1 using
$1EFB and $1EFD. The control read at $00:9C45 follows on sample 4.
The branch at $00:9C4B skips the RNG call. On sample 13 admission
through $00:9987 updates both the controls and seed. Controller masks
come from the six bytes at $7E:FFC0 in the verified CX4 startup.

The earlier [display work](p02-x3-live-display.md) remains separate.
The following work was already priced with measured service inputs.
The live test now builds these inputs while advancing the packaged
stage and compares them before sending them to the clock.

| Dispatcher | Visits on 13–733 | Master clocks | Clocks on 733 |
| --- | ---: | ---: | ---: |
| $00:9987 mapped controls and seed | 721 | 2,098,110 | 2,910 |
| $02:FD23 and $02:FD2B fragment logic | 657 | 445,840 | 5,208 |
| $01:836B ordinary fixed slots | 1,422 | 788,704 | 1,088 |
| Total | 2,800 | 3,332,654 | 9,206 |

- There are 34 admissions with newly pressed controls. The shared RNG
  advances again during the actor pass at 291 and 721. The next input
  read sees the engine's final seed from the preceding visit.
- The small slots supply their own retained +0C limits. The 325 ice and
  332 shell visits include eight retirements before integration. Ice
  remains active across the pickup. The shell visits pause on 349–357.
  At 351 the second ice slot retires, so $0A82 reads 4, 4, 3, 3. The
  first resumed shell at 358 already sees two remaining pieces of ice.
- The 44 movement rebindings reset both active slots. Direct gun
  changes at $04:A4C2 and $04:A61F bypass this work. The repeated cell
  at 89 and the two selections at 105 still incur just two initializer
  visits per sweep. Each costs 716 master clocks instead of 544.
- The CPU also executes both fixed slots on each of the ten recovery
  sweeps. At 349 they copy the last three pixels of player motion. At
  350–358 they copy the held position. These 20 calls cost 10,880 clocks.
  They remain inside the restricted total because the original export
  does not split them from the other work. Charging them again would
  change the predicted phase.

## Charge, vehicle and player contact

The charge companion enters $01:84C1 with the previous selector left
in its vacant record. At 683 selector 16 changes to 14. The local sample
copies the new counter 20. At 684 the counter reaches 21 and the sample
remains 20. The next sample advances to 21. Animation, visibility and
controller clocks each have their own interval.

At 349 the empty vehicle visit runs before the pickup. The camera anchor
and player contact finish are both skipped. At 358 the vehicle visit
is still held when the anchor and contact finish resume. The terrain
contact belongs to the same player in all 712 admitted cases.

| Dispatcher | Visits on 13–733 | Master clocks | Clocks on 733 |
| --- | ---: | ---: | ---: |
| $01:84C1 charge companion | 51 | 63,618 | 1,216 |
| $00:DA3B empty vehicle | 712 | 68,352 | 96 |
| $00:DD27 scroll anchor | 712 | 105,376 | 148 |
| $04:B58A player contact finish | 712 | 333,216 | 468 |
| Total | 2,187 | 570,562 | 1,928 |

## Reproduction

With the private US inputs and muted output, run
`python -B -m unittest test_x3_live_dispatch test_x3_live_display` in
`tools/parity`, then run `X3FrostSubmissionOrderTests` and
`X3TaskClockCaptureTests` in Release. The CPU checks restart each bounded
visit from its preceding low-WRAM sample. The package advances continuously
from startup. Its companion clock still receives other measured services.
The predicted discard on 733 does not establish standalone replay parity.
