# B411 / B412 · Bosspider body and bridge colors

On X1 stage 09, event $63 starts at observation 0. The room probe uses
the US cartridge, seed $1234, a stationary camera and the ordinary pellet.
The admission tests run the weapon, enemy and small-object passes through
$80:D2A0. The harness supplies the transfer result at $7F:8397. It does
not run DMA, a video interrupt or a movie.

## CPU evidence

The $86:AF43 descriptor selects the two consecutive rows at $85:CA80
and $85:CAA0. The body submits to queue 4 with attributes $29 and each
of the eight visible spans submits to queue 6 with attributes $2B. Both
have priority 2. The body wins a direct overlap. The spans appear at
191–195 and 373–377. Their small slots are free on 378.

| Pellet visit | HP | Body OBJ row | Recovery |
| --- | --- | --- | --- |
| None, 348 or 373 | 32 | 4 | 0 |
| 349, 357 or 372 | 31 | 0 on impact, then 4 | 24 on impact, then one less per visit |
| 349 and 369 | 31 | 0 only at 349 | 4 left at 369 |

The traces retain the body's visibility bit and submission throughout
the recovery interval. The $82:DCB7 hit clears only the palette bits.
The miss path at $82:DCCC restores them even on the first subsequent
visit. The later blocked pellet leaves the saved row and timer intact.

## Engine evidence

Before the change, all three recovered package cases failed at the first
preview on revision `42079e206`. The body reported no OBJ row instead of
4. The group used baked colors so it could not address either the flash
row or the second row of the transfer at draw time.

The package now retains indexed crops for the body, brood and bridges.
Only a surviving accepted hit uses the common flash palette. The bridge
draws use the second row before the body and restore the body palette
even when drawing fails. The engine still draws the spans as part of
the owner. The tests cover their ordering relative to the body. They
do not establish ordering against unrelated objects in the same plane.

The isolated route applies damage after the actor update. A separate
package test sends a real pellet using the shot button. The full stage
advances the RNG independently of the CPU harness and chose a different
lane. The test keeps X at the recorded offset from that lane. On the
recovered patch this exposed a countdown of 23 immediately after the
impact in both allocation modes. The pellet is processed before
`PostThink`. The corrected counter stays at 24 on this update, reaches
zero 24 visits later and leaves the body visible throughout.

Run the CPU controls from `tools/parity` with `XSHARP_TEST_ROM_X1` set
using `python -B -m unittest test_x1_bosspider test_x1_bosspider_palettes`.
The palette test is separate so the source receipts for the historical
terrain and contact studies remain reproducible.

Run `XSharp.Tests` in Release with the filter
`FullyQualifiedName~Bosspider`. The package cases load checkpoint 4 with
memory textures and silent channels. They check the indexed format,
palette identity, representative body and bridge colors and every
nontransparent flash entry. These are controller and draw-call tests.
They do not establish a Direct3D capture or full-frame movie parity.
