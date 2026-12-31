# Kaiser Sigma handoff and laser in X3 USA

## B426. Facing across the two encounters

[The CPU test](../../../tools/parity/test_x3_sigma_opening.py)
uses the same enemy slot and working RAM across the lethal contact,
blackout and opening. It supplies the starting position and facing,
a synthetic fade color, the previously measured palette worker grants,
the job stacks and dialogue admissions. The player does not traverse
the room in this control.

| Cap X | Cap +11 after defeat | Kaiser +11 | Kaiser origin |
| ---: | ---: | ---: | ---: |
| 2000 | `$29` | `$39` | 1972, 2688 |
| 1840 | `$69` | `$39` | 1972, 2688 |

On visit 28 of the successor, `$05:99F5` writes the new attributes,
`$05:9A01` sets X and `$05:9A0A` sets Y. The previous horizontal
flip is gone before the three children attach. The weak point is
12 pixels left and 32 above that anchor. This explains a displacement
that depends on the direction at the last hit. A death and reload are
unnecessary to distinguish the two cases.

## B427, B428 and B431. Charge, selection and color

[The projectile control](../../../tools/parity/test_x3_cx4_windows.py)
steps the parent at `$05:9D4C` and projectile `$2D` at `$05:8B2E`.
It keeps the camera at (1792, 2560) and services the CX4 row requests.
The two height inputs switch on the first visit after the charge starts.
The sound hook records command dispatch without playing audio.

| Parent visit | Low Y starts at 95, then 96 | Low Y starts at 96, then 95 |
| ---: | --- | --- |
| 0 | Selector 10, command `$73` | Selector 14, command `$73` |
| 61 | Selector 9, command `$72` | Selector 15, command `$72` |
| 62–326 | 265 window submissions upward | 265 window submissions downward |
| 327 | Feedback `$81` | Feedback `$81` |

These are dispatch counts with an even starting clock. The direction
depends on the low byte of player Y on visit 0. Retargeting at the
visible shot would break both controls. The two sound calls come from
`$05:9D6E` and `$05:9D90`.

`$05:8B78` writes `$7210` at `$0300` when the projectile initializes.
It stays there through the end of this controlled attack. The first
CGRAM entry in the paired B195 BSNES opening and lift captures changes
from zero to `$7210` at display 5967 and remains there through 6548.
These earlier captures establish the backdrop before the shot.
The laser masks the two background layers. Visible objects retain
their colors. The 5-bit channels are (16, 16, 28), giving (128, 128, 224)
in the engine's 8-bit palette conversion.
