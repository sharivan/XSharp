# B61 · Morgun at the two vents

The X2 USA checks in `docs/parity/native-morgun` on the shared research
branch separate the body, gas scan and released flame. The five
`test_x2_morgun_*.py` modules passed 34 checks against the supplied
image. The managed path below uses the stage package and the actual
controller. No movie or captured coordinates select a movement rule.

## Approach

All eight path controls failed in the original engine. The same
movement code had been sweeping a fixed rectangle on every visit.
In `$02:B952` setup returns before drawing a random number or selecting
a script. The next visit chooses an action. During the walk, horizontal
speed changes by 16 subpixels and upward speed by eight per move. Only
the approach after the ahead probe and the moving jump call
`$08:CD5E`. The corrected sweep retains both fractions on a snap.

The saved facing bit is set again at `$02:B984`. A right-facing
placement turns left for one update, then restores right. A clear bit
does not force a left turn. This explains the neighboring controls
without changing the two-vent placement, whose parameter is zero.

| Marker | First ahead probe with material 3B | Side contact | Corrected integer position |
| ---: | ---: | ---: | ---: |
| 70 | 53 | 55 | 2742, 662 |
| 71 | 48 | 59 | 2774, 782 |
| 76 | 2 | 21 | 2649, 297 |
| 77 and 78 | — | — | Gas pipes beside 76 |

Three other placements reach (2633,454), (2617,955) and (2633,1119)
after 32, 49 and 37 visits. The controls also run the stationary
interval, retreat, turn and restoration. The table uses zero for the
initialization visit.

## The incoming marker

`$02:BC62` uses the low nibble selected by the **incoming** animation
marker. The ten-byte descriptor has distinct damage and terrain
rectangles. At the two vents the non-firing branch reaches the side on
21 with fractions (224,112). With the same origin and a firing draw,
the incoming shape misses the wall on 21 and finds it on 22 at
(2648,298) with fractions (16,200). After animation changes at 37,
the incoming damage descriptor is still `$C805`. It becomes `$C80F`
on 38. The attached flame uses the outgoing selector for the gas scan.

## Releases and retirement

The original three releases at 95, 98 and 99 use consecutive offsets
0, 2 and 4. Failure still consumes a release. A full eight-slot bank
previously created a projectile. The old launch also used the actor's
fractional origin for a reused slot. All six reservation and lifetime
tests failed before the change. They now cover zero to three free
records, the far third release, initialization, 89 integrations,
a reused slot, the horizontally displaced hitbox and removal.
`$15:FA6C` checks the prior submission before the narrow draw test.
Blink suppression skips that test, leaving the low eligibility bit
intact. The larger camera check runs before the timer decrement.

Run `X2MorgunPathTests.cs` and `X2MorgunReviewTests.cs` in the common
enemy fixture. Fifteen new and ten existing checks passed. A moving
player and simultaneous live weapon hits in slot order, the two gas
ignitions, and an independent comparison of all visible layers from
both camera approaches remain open.
