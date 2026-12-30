# B61 · Moving flame contact and retirement

The [firing run](firing.md) reserves three projectile slots. The
[flame cases](../../../tools/parity/test_x2_morgun_flame.py) follow
the first nearby shot in each direction through its
[bank-$15 controller](../native-code/x2/x2-shared-15fa1f.md).
The attached tail instead participates in the [gas scan](vents.md).

## First possible hit

Use marker 76 with the player initially at (2752,214), as in the
firing run. Repeat an individual visit with the player centered on
the projectile to test contact. The last column uses raw HP with
the high feedback bit removed.

| Visit | Integer X, Y | Fractions over 256 | Timer | Eligibility at end | Player HP from 16 |
| --- | --- | --- | ---: | --- | ---: |
| 95 | 2659,273 | 0,0 | Uninitialized | Reserved | 16 |
| 96 | 2659,273 | 0,0 | 90 | $00 | 16 |
| 97 | 2660,271 | 28,87 | 89 | $81 | 16 |
| 98 | 2661,269 | 56,174 | 88 | $81 | 13 |
| 158 | 2727,170 | 200,18 | 28 | $01 | 13 |
| 179 | 2751,135 | 20,53 | 7 | $00 | 13 |
| 180 | 2752,133 | 48,140 | 6 | $00 | 16 |
| 185 | 2757,125 | 188,63 | 1 | $00 | 16 |
| 186 | 2757,125 | 188,63 | 0 | Released | 16 |

The first projectile movement adds 284 to X and subtracts 425 from Y
in subpixels. The first movement also submits the record, opening the
gate for the following visit. A reused slot starting with fractions
(240,200) instead reaches (2661,272) with fractions (12,31) after the
same movement. A left-facing release in the marker 71 control uses
(-501,+99) in native horizontal and upward velocity.

## Test the horizontal center

The original contact record at `$06:DF25` has radii four and signed
center (-1,0). Facing right reverses the X displacement. Offsets here
are integer player origin minus projectile origin after motion. Each
axis accepts equality, with a one-pixel outside check on each edge.

| Facing | Player X | Ordinary Y | Dash Y |
| --- | --- | --- | --- |
| Left | -11 to 9 | -17 to 19 | -17 to 7 |
| Right | -9 to 11 | -17 to 19 | -17 to 7 |

At XSharp `999a448e642383ac27becbd99b747a622864db12`,
`Morgun.cs:364–367` gives MorgunFlame a box at (-4,-5) with size
eight by eight. Its center (0,-1) stays on X zero when mirrored.
For a direct shape comparison use an ordinary player at (+11,+1)
against the right-facing shot, or (-11,+1) against the left-facing
shot, with matched integer origins. The CPU accepts each. A normal
buster centered on the projectile has no projectile-side weapon
scan. The health byte remains three.

## Two camera checks and a retained bit

Before moving, `$00:D813` accepts camera-relative X -64 through 319
and Y -64 through 287. Failure clears the slot without decrementing
the timer. After motion, `$00:D859` accepts X -32 through 287 and
Y -16 through 239. Failure here clears the eligibility byte after
the player check.

With 30 left, both phases still submit. Below 30, an even phase
skips submission but can retain the low eligibility bit from a
previous visit. Thus visit 158 can hurt without a fresh submission.
Visit 179 can hurt before the out-of-range draw check closes the gate.
Visit 186 clears the slot before movement. There are 89 integrations.
This describes the CPU call order. It does not measure displayed
pixels or a continuously moving player.
