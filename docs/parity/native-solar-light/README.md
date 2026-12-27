# X2 Sole Solar and the stage 02 weather switch

**The body reads the previous small-object pass.** A Crystal Hunter hit on
the switch changes both the amount added to the charge and whether a given
placement can finish charging. The seeker plant requests two launches on
visits 305 and 325. The beam plant retracts without firing.

## Measured order

The [switch setup](../native-croaker-weather/README.md) admits weather and
the switch at logic count 0, then requests the weapon at (695,854) on count 2.
The CPU continues the actual queue after the hit. At count 20 each fork places
one [Sole Solar](../native-code/x2/x2-actor-sole-solar.md). This is visit 0.
The first marker at (904,952) has parameter 2 and the next at (1032,904) has 0.
Player position changes to (bodyX + 48, bodyY − 64) and the camera centers
on this marker. Admission time and this position change are controlled inputs.
The experiment leaves the approach on foot and concurrent room traffic open.

1. On visits 1, 118 and 202 the later small-object pass publishes light 0, 1 and 2.
   The body sees 1 on visit 1, 0 from 2 through 118, 1 through 202 and 2 thereafter.
   The tentative selector stays 2 in region 6 across both runs.
2. Visit 142 latches strength 1 in +$1F. The accumulator +$3C takes 60 additions
   of three on 143 through 202, reaching 180. The new light on 203 passes the
   alternate placement threshold and fails the primary threshold.
3. The alternate completion takes 76 more additions of one. Carry on 278 skips
   tracking and frees the charge slot. The saved strength gives a two-shot budget
   on 279. Frame 16 has a launch marker on 304 and 324. The requests follow
   one visit later.
4. The primary plant selects retraction on 203, clears the effect on 204 and
   moves downward on 275 through 338. Visit 339 restores dormancy. The stem
   remains linked throughout.

## Engine comparison

The last four columns give the first differing visit for each field and all
managed launch requests. A dash means agreement in that field over 340 visits.

| Body X | Light supply | Charge | Phase | Frame | Launches |
| ---: | --- | ---: | ---: | ---: | --- |
| 904 | Default | 143 | 185 | 191 | 212, 232, 252 |
| 904 | Previous | — | — | — | 305, 325 |
| 904 | Early | 202 | 278 | 284 | 307, 327 |
| 904 | Constant 1 | 203 | 228 | 234 | 255, 275 |
| 1032 | Default | 143 | 185 | 191 | 206, 305 |
| 1032 | Previous | — | — | — | none |
| 1032 | Early | 202 | 202 | 203 | none |
| 1032 | Constant 1 | 203 | 203 | 211 | 249 |

The fixture calls StepSoleSolar once, then WeatherSelectionController.OnThink.
**Default** leaves the Light property alone. **Previous** supplies the measured
light before the body. **Early** supplies the value that is only published at
the end of that visit. **Constant 1** retains the admission value. Only the
Previous case agrees on all sampled fields for both placements.
The controlled light feed isolates the queue boundary. It does not verify
automatic host wiring, rendering or projectile flight.

## Reproduction

The 11 [recorded columns](managed.csv) after each case name are
visit, candidate, region, light, phase, y, frame, marker, charge, strength, command. Visits start at 1. Y is integer pixels, frame is the
low seven bits of +$17, marker the low bit of +$0F, and charge the low byte.
Phase follows SoleSolarPhase. Both alignment groups map to Aligning. The command
field records the launch request (decimal 19 for seeker or 94 for beam), zero
otherwise. Run `python -B tools/parity/native_solar_light.py` with the pinned X2 USA
image. Add `--compare-managed` to rerun the historical controls on matching sources.
