# P04 · The vacant slot can shift Sea Canthller's first gate by one turn

The archived slot at `$0D18` is free but already holds X and Y fractions
**231/45**. They survive placement and initialization. The body's first
gate request arrives on display **238**. Starting from an otherwise
identical slot with X fraction zero moves that request to **239**.
The boundary is **159 versus 160**. This precedes the
[first held player turn](p04-sea-clock.md) by more than ten displays.

## Fields to compare before integration

Capture the selected slot's opening word and `+$04/+$07` **before**
placing the actor. At `$07:D817` log the phase bytes `+$02/+$03`,
integer position `+$05/+$08`, target `$1F53/$1F55`, stream cursor
`+$35`, magnitude `+$37` and heading `+$39`. Record signed velocities
`+$1A/+$1C` before `$00:D9AF`. Store the new 24-bit position separately.
All X values here are in 1/256 pixel units. The initial Y fraction
persists at 45 and the first segment has zero vertical speed.

| Display | Body before the turn | After the turn |
| ---: | --- | --- |
| 0–201 | Vacant, X 143335, Y 178989 | Same fractions and stale X velocity 128 |
| 202 | Slot available | Placement (384, 1216) plus 231/45 subpixels |
| 203 | Placement present | X 32999, Y 307245, cursor 0 |
| 204 | Parts setup | Same coordinates, magnitude 512 |
| 205 | Prepare target (192, 1200) | Velocity 511, X 33510, cursor 5, next magnitude 384 |
| 206–236 | Travel, heading zero | Velocity 383 each turn, X 45383 on 236 |
| 237 | X 45383, integer X 177, distance 15 | Select the gate, retain velocity 383, X 45766 |
| 238 | Gate setup | Velocity zero, same X, cursor 8, issue `$9E` after player |

The [waypoint test](../../../tools/parity/test_x2_sea_course.py) verifies
that the routine at `$07:D858` compares
integer coordinates **before** movement. On 205 the
velocity helper at `$07:DB57` consumes 512.
The later speed lookup sets 384 for the next turn. Using that value
for the current turn would lose another 128 subpixels. On 237 a
successful comparison skips steering but still integrates the old
velocity. The first gate command consumes a separate turn.

## Fraction sweep

For initial X fraction `f`, the position entering 237 is
`128 × 256 + f + 511 + 31 × 383 = 45152 + f`. Integer X must reach
177 for the delta against 192 to be strictly below 16. This requires
`45152 + f ≥ 45312`. In the controlled trials the player stays at
X 313, in the same magnitude band as the recording.

| Initial X fraction | Integer X on entry | Action on 237 | First request | X after gate setup |
| ---: | ---: | --- | ---: | ---: |
| 0 | 176 | Steer | 239 | 45918 |
| 159 | 176 | Steer | 239 | 46077 |
| 160 | 177 | Select gate | 238 | 45695 |
| 231 | 177 | Select gate | 238 | 45766 |

The [regression](../../../tools/parity/test_x2_sea_fraction.py) follows
three independent paths.

* The measured prefix checks every original low-WRAM block through
  238 and the request callback at `$08:DCDD`. Only 231/45 represents
  this recording.
* The cartridge test varies all 256 X fractions at the branch entering
  237. For the four values above it runs the full route dispatch from
  `$07:D817` to `$07:D827` until the request, including the unchanged
  direction calculation when the delta is 16. Health is positive and
  the deferred control flag is clear.
* The compiled control runs both `RestoreVacantRecords` and
  `ImportInitialState` on an empty `ContentObjectSlotPool` with the
  original 15 slots enabled. It allocates the first slot and passes
  `slot.ApplyFractions((384,1216))` to `SeaCanthllerRoute.Reset`.
  `Advance` starts on 205. Both import paths agree with the predicted
  branch and request for every X fraction. This uses `b278f85d` with
  `X3GravityWellLightTests.cs` excluded from the private build after
  CS0103. The test verifies assembly and source identities.

The compiled components preserve the fractions when supplied. This test
does not run the complete movie importer, camera admission, allocation
competition or a rendered scene. To diagnose an early or late wait,
check the two fractions first, then the pre-move X, the already chosen
velocity, the turn that issues the request and the
[player's response](p04-sea-wait.md). A correct request on 238 can
coexist with a separately misreported pose on 239.

Run the CPU test with `XSHARP_TEST_ROM_X2`. The two additional tests
use the same private `XSHARP_TEST_SEA_TIMING` and `XSHARP_TEST_B2_BUILD`
settings as the [wait checks](p04-sea-wait.md#reproduce-privately).

```sh
python -B -m unittest discover -s tools/parity -p test_x2_sea_fraction.py
```
