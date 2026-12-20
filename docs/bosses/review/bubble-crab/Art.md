# Bubble Crab artwork

The X2 boss project links the existing sheet
`XSharp/Assets/Sprites/Enemies/Bosses/X2/Bubble Crab.png` as
`XSharp.Bosses.X2.Assets.BubbleCrab.png`. All compositing runs on the
temporary texture before precaching. The linked PNG stays unchanged.

The reference is the supplied X2 USA image, SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. Hexadecimal addresses and
identifiers use a $ prefix. Pose numbers are decimal.

## Group $33

The script list begins at $2F:E045 and the 63 assembly pointers begin
at $0D:9167. `Body` uses the raw pose number shared by the boss and
child actors. Graphics resource $31 at $1F:E0E0 expands to $1800 bytes
of SNES 4bpp tiles. Compose parts in reverse order, respecting the
horizontal and vertical mirror flags. Trim the resulting rectangle
while preserving the offset from its origin. This offset can be
outside the cut for small and drifting effects.

| Poses | Colors |
| --- | --- |
| 0–26, 32–34, 39–42, 61–62 | $05:B680 |
| 27–31, 35–38, 43–60 | $05:B6A0 |
| Shielded body | $05:B6E0 |

The atlas preserves these base colors through one combined palette.
The sheet contains the crab and small bubble components in isolation.
The temporary atlas reassembles poses 32–38 from those components,
including the reflection tile pairs and the two shell orientations.
The paired upper pixels of the mirrored $7C tile in pose 50 are
restored from the same color on the next row. The two reflection
parts of pose 38 have an additional $04 attribute. The digest uses
the effect palette to compare the geometry and base artwork.
Scene-dependent palette selection still requires a live check.

## Large barrier

$07:CB4C copies descriptors from $06:C6AA and $06:C6B1 to $08DF and
$08E6. These configure HDMA for BG2 vertical and horizontal scroll
($2110 and $210F). The large bubble therefore has separate presentation
from the OBJ animations. The linked 56 by 56 cut at (11, 110) has a
centered (28, 28) hotspot. `BarrierRows` also exposes its 56 rows as
one-pixel-high frames anchored at (28, 0). `BarrierPalette` switches
the nine visible colors between the teal and yellow-green variants
of the existing sheet. Their RGB values match entries at $05:D680
and $05:D220.

## Verification

`X2BubbleCrabAtlasTests` decodes the linked PNG, prepares the crops
and compares the 63 poses against the static assembly reference. The
SHA-256 is `7862D6E8D116C4A16B2F50CCAE4760A21CA75B6DC3116F7CCD74559AFF000E1C`.
Hash the width, height, hotspot X, hotspot Y and row-major pixels of
each pose as signed 32-bit little-endian integers. The pixels use
$00RRGGBB, with zero for transparency. The separate reference hash
for the large bubble contains just the sheet pixels. Neither digest
establishes the timing of HDMA, overlap priority, animated palettes
or the visual result of a complete fight.
