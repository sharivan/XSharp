# B61 · Why the first wall changes when Morgun fires

The [non-firing run](README.md) and the [firing cases](../../../tools/parity/test_x2_morgun_fire.py)
use the same marker 76, terrain and camera. Only the initial random
word changes between the two runs for a given approach. The
[CPU listing](../native-code/x2/x2-shared-02bb7d.md) identifies the
first correction and the later release sequence.

## First positional difference

Both approaches give the same result. On visit 21, immediately before
`$02:BA10`, both runs reach (2648,297) with fractions (224,112)/256
and speeds (-448,-352)/256. The script chosen on visit two changes
the **terrain descriptor** on subsequent visits.

| Seed | Incoming low marker | Body offset | Side samples on 21 | Result |
| --- | ---: | --- | --- | --- |
| $0D37 | 10 | $C805 | (2639,297) | Material $3B. Correct X to 2649 and stop |
| $0001 | 11 | $C819 | (2640,296), (2640,286), (2640,306) | All three are empty. Keep X 2648 |

On visit 22 the firing run reaches (2647,298) before correction.
Its first side sample now hits (2639,297) and corrects X to 2648.
It stops at (2648,298) with fractions (16,200)/256.

**Control for both seeds.** Change only bit zero of the incoming
animation flags before visit 21. The two outcomes exchange places,
including the contact bit and walk step. This separates shape selection
from velocity, actor origin, prior integer coordinates and the requested
action. It also provides a direct test for the two-vent placement,
whose parameter is zero.

In XSharp `999a448e642383ac27becbd99b747a622864db12`,
`Morgun.cs:100–123` switches the program but inherits the fixed terrain
box from `ContentEnemy.cs:97–100`. One box and one signed velocity
cannot reproduce both corrections for the same starting state. The
managed walk also calls physics before checking the look-ahead point.
Check that earlier path separately in a live trace.

## Three reservations, two nearby flames

Hold the player at (2752,214). On 64 Morgun enters fire mode
and loads a 30-visit timer. On 94 it locks integer sector five to
code three and sets frame 24. The shot index starts at zero. A release
attempt increments it twice, even on allocation failure.

| Visit | Frame and remaining duration | Offset | Code | Slot | Integer X, Y |
| --- | --- | ---: | ---: | --- | --- |
| 95 | 24, 1 | 0 | 3 | $1318 | 2659,273 |
| 98 | 10, 2 | 2 | 5 | $1358 | 2663,299 |
| 99 | 10, 1 | 4 | 7 | $1398 | 2623,1069 |

The second frame-ten visit still carries marker five. The bit-zero
test at `$02:BB7D` therefore repeats. The third horizontal word at
`$06:C895` also serves as the first vertical displacement. The third
vertical word at `$06:C899` also contains two aim codes. Together
they place the third slot at (-25,+771) from the left-facing actor.
It initializes on 100 and fails the camera test before moving on 101.

The upper pipe reaches its ignition request on 96. The lower pipe
does not ignite through 148 in this run. Recovery starts on 121,
loads its final 15 visits on 133 and returns to the walk on 148.

## Why the distant slot matters

At the marker 71 crossing the scan also admits marker 70 first.
On visit 132, marker 70 takes `$1398` for its third attempt. Marker 71
must therefore use `$13D8` for its first. After the out-of-range
projectile clears, marker 71 reuses `$1398` for the second on 135.
The two actors face right, so their third X displacement is +25.

The allocator requires a zero leading **word** in one of eight slots.
The tests exercise each vacancy, complete exhaustion, a slot becoming
free between requests and retained X and Y fractions. A failure at
the first offset still issues the command request and leaves offset
two for the next attempt. In `Morgun.cs:279–299`, FireOne checks a
global entity count and adds offsets to the actor origin. The original
writes only whole coordinates and preserves the selected slot's
fraction bytes.

## Aim and event timing

The sector controls use 32 directions on both facings. Facing left,
the folded sectors 0–5, 6–10 and 11–16 select 3, 7 and 11. Facing
right, the nonvertical groups select 29, 25 and 21, while straight up
and down bypass the table with 30 and 22. At (+80,-50) the original
returns sector six. Changing the target to (0,+80) after the lock
has no effect on the three requests.

The existing `X2MorgunReviewTests.cs:73–105` stops after the second
release. `NativeSpriteAnimation.cs:40–48` keeps the marker while a
duration remains, and `Morgun.cs:217–226` tests it on every update.
The additional attempt is consistent with that code path. The CPU
cases distinguish reservation, initialization and movement without
claiming that a third flame appears on screen.
