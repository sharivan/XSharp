# B195. Missile targeting at the left wall

The one-pixel discrepancy at t134 in the [impact study](b195-kaiser-engine-missiles.md)
comes from comparing two phases of the same visit. On the shifted jump
(+20) X enters with raw 8.8 position (464533, 692586). The CPU sees
(464157, 691735) at the redirect in $04:E90C and again at the player
scan in $04:CB31. Both read speed (−376, −851). On returning from
$00:9C40 the position is (464413, 691735), exactly one pixel to the right.
The packaged room produced both values before this change. The missile
used only the latter. Its target and player contact now use the position
requested before terrain correction on the early player physics path.

The actual missile at (1813, 2583) already gave (0, 512) and contact at
t190. Controlled CPU branches from the same t133 state distinguish the
two positions. The packaged controls replay the same inputs and adjust
only the missile origin at that boundary.

| Before t134 | CPU result | Earlier host result |
| --- | --- | --- |
| (1813, 2694) | (0, 512) | (124, 496) |
| (1813, 2695) | (124, 496) | (124, 496) |
| (1825, 2702) | 0 HP | 0 HP |
| (1826, 2702) | 3 HP | 0 HP |
| (1827, 2702) | 3 HP | 3 HP |

The steering control selects the four-missile attack with seed zero,
logic clock 59, task clock 91 and damage suppressed. Hold left and fire
from t1 and add jump at t232. At t239 the first missile in $13D8 has
(489700, 671287, 228, −457). Retain both fractions and move its integer
coordinates to (1800, 2724). On t240 the same two player positions recur,
with $04:E96B as the aim site. The CPU and repaired host double the speed
to (456, −914), staying on heading 2. The previous host turned to 3
and (307, −409). The controls at x=1799 and x=1801 turn and accelerate,
respectively.

Run `python -B -m unittest test_x3_kaiser_engine_shots.Aim` from
`tools/parity` with the approved X3 image and opening pair set as in
the impact study. Run `DopplerSigmaLayerTests.MissileAim` in Release
with the packaged final room. These checks cover the two missile types.
They do not compare the complete steering attack with live player damage,
other enemies, visual output or sound.
