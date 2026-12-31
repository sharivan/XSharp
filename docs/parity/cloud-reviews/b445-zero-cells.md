# B445 and B448 · Playable Zero and the Z-Saber

The $4A, $4B and $50 assemblies face left when bit 6 of +$11 is
clear. The host player and melee weapon both use right-facing source
images. The original load path exposed the unflipped art to those
draws. Before normalization 276 of 280 views failed the pixel check.
Images 60 and 61 in group $4A were the two symmetric exceptions.

## CPU and transfers

[The CPU control](../../../tools/parity/test_x3_zero_cells.py)
dispatches $04:A63C and $04:A68A for the pilot's two body groups.
It visits $04:BCA2 for each image, validates the resulting DMA records
and projects both facings at one pivot. The test retains the resident
page when the program requests no upload. There are two such rows
in $4A and six in $50. Keeping the first opaque OAM candidate for each
pixel matters where parts of the same body overlap.

| Group | Images | Both views, opaque pixels | Pixels with multiple candidates |
| --- | ---: | ---: | ---: |
| $4A | 112 | 200,398 | 2,136 |
| $4B | 14 | 23,352 | 750 |
| $50 | 14 | 8,864 | 0 |

The [receipt](b445-zero-cells.json) contains two digests per image,
left then right. The plane is 128 × 128 indices centered on the actor,
with zero outside the opaque pixels. The package test reconstructs each
plane from its actual L8 texture, bounding box and direction. The
uncropped pivot catches one-pixel shifts even on asymmetric images.

## Color, order and recovery

With the active-pilot flag set, $04:B6C3 puts the body colors from
$0C:B580 at $0420. The separate $04:8E49 path copies $0C:B5A0 to
$0460 for the blade. The old blade bank used X's $0C:A460 colors.
The actor build now uses the selected palette. The body bank has the
same digest as before. The loader mirrors the two sheets and their
pivots once. Both runtime directions use the usual animation transform.

On each active visit $01:8CC2 gives the blade the player's integer
position, queue 0 and attributes $26 or $66. The blade covers the body
at equal BG priority. The test also checks the order of the actual
render calls. On flat ground the first active visit is 7 and the last
player image remains through visit 44. Air entry postpones emission
to visit 8. The unobstructed action finishes on visit 45. Introducing
floor contact at visit 43 keeps the airborne presentation for that
visit and finishes the ground recovery on visit 47. Both blade rows
occupy 24 visits. The package exercises them with both facings using
the charged pair and the next attack press.

The transfer check operates on the original CPU and the managed
indexed sheets. It does not compare a continuous PPU recording, the
menu, or scripted appearances of the other characters. To reproduce,
set the private source and run `python -B tools/parity/test_x3_zero_cells.py`
and the `X3ZeroCellStageTests` filter with the stage packages.
