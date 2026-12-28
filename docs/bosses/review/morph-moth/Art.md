# Morph Moth artwork

`XSharp.Bosses.X2` links the existing project sheet
`XSharp/Assets/Sprites/Enemies/Bosses/X2/Morph Moth.png` under the logical
name `XSharp.Bosses.X2.Assets.MorphMoth.png`. The source PNG stays unchanged.
The atlas uses its $8888D8 and $FF00FF background colors as transparent
keys. All preparation happens on the temporary texture before precaching.

The reference is the supplied X2 USA image, SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. Values prefixed with $ are
hexadecimal. Pose numbers below are decimal. Raw pose numbers correspond
to `MorphMothAnimation.Pose(group, script, age)`.

| Group | Script table | Assembly table | Sequence | Poses | Role |
| --- | --- | --- | --- | --- | --- |
| $4E | $2F:F0C9 | $0D:9ACA | Cocoon | 0–9 | Shell, burn, spin and broken shell |
| $4F | $2F:F154 | $0D:9AE8 | Thread | 0–15 | Thread direction, end, debris and released junk |
| $50 | $2F:F1C4 | $0D:9B24 | Moth | 0–22 | Wings, adult body and composite previews |
| $69 | $2F:F2A5 | $0D:A3B8 | Dust | 0–4 | Scattered particles |

## Rendering sources

$2A:B63F loads $4A from $21:F287. $2A:B646 and $2A:B64C load $4B
from $21:F506 and $73 from $26:9F08. Palette selector $C0 points to
$06:8527. The normal colors come from $05:B8E0 and the red variants
from $05:B920. The combined palette enables the red samples and ordinary
sprites to coexist. This does not reproduce global palette changes.

For the ordinary assemblies, process the 4bpp tiles in reverse part order,
honor the two mirror bits and place each part at its signed offset. Use
16 tiles per source row on $4A and $4B. The small $73 sheet stores ten
tiles in the first row and eight in the second. Tile $10 in its 16-wide
OBJ layout thus maps to the eleventh decoded tile. Trim transparent
margins and keep the offset to the actor origin. The thread scripts use
only poses 0–15. The additional assembly pointers 16–19 lie beyond those
scripts.

The body and wing actors run on independent clocks. Poses 0–2 contain
the wings and 3–15 contain the body. Poses 16–22 are composite assemblies
used by scripts 10 and 11. The atlas builds these last seven poses in
temporary space on the sheet. The original combined OAM records place
the body three pixels above the separate body's origin. The wings shift
one pixel right for pose 20 and two left and two down for pose 22.

The sparse tile $0C for debris pose 11 is overlaid on the right shell
example at (209, 455). Only its occupied pixels are copied. In adult
poses 9, 10 and 15 the eye graphics come from the two samples above the
dust strip. The paired thread poses 1 and 10 share their pixels but
differ by one pixel in their horizontal origin.

## Cx4 scale and rotation

All ten $4E assembly pointers reference $0E:D8A7. The nine 16×16 parts
begin at (-24, -24). The actual source changes through $05:A4D9, which
lists ten descriptors with $480-byte packed 48×48 inputs. Decode the low
nibble first. Pose 0 uses $28:DB40, pose 1 uses $2B:FB80, poses 2–7
use $2A:8600 through $2A:9C80 at $480-byte intervals, pose 8 repeats
pose 6 and pose 9 uses $2A:A100.

$03:B364..B3FB writes the angle (128 minus the high byte of $3A, modulo
512), pivot (25, 24), dimensions (48, 48) and the two scale registers
from $3E. The source-to-destination scale is $1000 divided by the register
value. Six eight-row slices are submitted using the offsets at $06:D35A.
The host applies an animation transform to the supplied upright cuts.
This avoids selecting an arbitrary rotation example from the first
four hundred rows of the sheet. The half-shell pivot lies on the seam.

## Validation and limits

The automated test `X2MorphMothAtlasTests` exercises every script, checks
all 54 frame slots, and hashes the pixels and pivots of the following
32 verified poses in group and pose order.

* $4F, all 16 thread and scrap poses.
* $50, poses 0–4, 6, 9–12 and 15.
* $69, all five dust poses.

Write width, height, horizontal and vertical hotspot as signed little-endian
32-bit integers, then pixels in row order as $00RRGGBB. Transparent pixels
are zero. The native reference SHA-256 is
`F335E6CC82F27FB615C1D8E0FB70FBBD010B102E2AB67E01F2CE8F33110BA4D2`.

Cocoon poses 0, 2, 3 and 4 agree with the packed sources after repeating
the center column as in the supplied sheet. The remaining cocoon cuts
use nearby sheet examples. Adult poses 5, 7, 8, 13, 14 and the composite
previews still have differences from the reconstructed assemblies.
In particular the $4B resource ends before the bottom row addressed by
some parts of poses 13 and 14. Additional tile residency needs verification.
The merged atlas now has an equally sized hit palette. The extra fire
colors map back to their 4bpp indices before the hit row is selected.
The thread retains its own palette and is inserted behind the pivot.
The [beam checks](README.md#presentation-and-beam-checks) cover the Cx4
window and fixed-color writes. Exact motion between slices and full
hardware overlap priority still require an independent live capture.
