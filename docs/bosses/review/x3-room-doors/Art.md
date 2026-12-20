# X3 intermediate room doors

The local X3 USA image has SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. Addresses and values with
a dollar sign are hexadecimal. Counts, pose numbers and timings are decimal.

## Map and sprite ownership

The foreground owns the door at rest. The item with ID $11 shares
$81:E037's vertical door controller with ID $07. The test of the item ID
at offset +$0A in $81:E06D selects a different graphics ID and assembly for the
intermediate door. The same ID check occurs at the two map helpers.

| Item | Graphics | Assembly | Reveal table | Close table |
| --- | --- | --- | --- | --- |
| $07 | $19 | $1B | $86:D653 | $86:D59F |
| $11 | $56 | $4C | $86:D737 | $86:D5F9 |

$81:E317 computes the reveal record at the table plus twelve times
the low six bits of the parameter. Six little-endian map words cover
two columns at event X and X + 16. Each column uses Y − 16, Y, Y + 16.
$81:E269 uses the close table plus six times the stage number, repeating
three words for both columns. $04:BEC0 updates the map and $00:BB6C
queues the display changes. Each map ID carries its own collision.
The following 25 item $11 records are present in the packaged stage event logs.

| Stage | Parameters in event order | Closed column |
| --- | --- | --- |
| 01 | $00 $01 $01 $01 | $0F $1F $2F |
| 02 | $02 $02 | $0E $0F $10 |
| 03 | $03 $03 $03 | $B4 $B5 $B6 |
| 04 | $09 $08 $0F $0A | $06 $05 $04 |
| 05 | $04 $04 | $04 $05 $06 |
| 06 | $05 $05 $06 | $0E $1E $2E |
| 07 | $07 $0D $0E | $01 $02 $03 |
| 08 | $0C $0C $0B $0B | $04 $05 $06 |

## Intermediate artwork

The $08:893B load record `56 00 1F 34 00 70` binds graphics $56 to
palette $0034. $86:F8E0 references the compressed data at $22:A1F3.
It consumes $11F bytes to supply $160 bytes, eleven 4bpp tiles.
$08:DB42 requests a $180-byte upload, but the ten poses reference
only tile indices 0–10. The palette descriptor at $86:8404 points to
16 BGR555 words at $8C:A740. Index zero is transparent.

$0D:9B42 has ten assembly pointers. Every pose occupies 16 × 48 pixels,
anchored at (8,24). Pieces are 8 × 8, including horizontal and vertical
flips. The strip places pose n at (16n,0). Opening uses the original event
X, closing uses the saved event X + 16 after the camera reaches its target
at $81:E1C8. Only one column animates at a time. The stage's two closed
columns remain governed by its foreground maps.

## Native scripts

$3F:80E4 selects $3F:DB5D. The first script starts at $3F:DB61. The
second starts at $3F:DB9C. The following pairs are pose × duration.

```text
open   0×6 1×6 2×16 4×4 5×4 6×4 2×4 4×4 5×4 6×4 2×4 3×4 2×4 3×4 2×5 7×5 8×5 9×5
close  9×6 8×5 7×5 2×5 3×4 2×4 3×4 2×4 6×4 5×4 4×4 2×4 6×4 5×4 4×4 2×16 1×6 0×6
```

The terminal triples are `50 80 09` and `50 80 00`. $81:E167 and
$81:E202 call $04:B94A and test the marker in the same update. The
first marked step is reached after 92 and 93 ticks respectively. The
80-tick hold does not delay the transition. None of the 25 intermediate
doors sets the $40 shortcut or the $80 boss bit. The $11/$0A exit in
stage 04 checks a separate player release condition at $81:E224.

## Reproduction

Run from the repository root with the supplied X3 file.

```text
EnemyExtractor --rom <X3-USA> --x3-room-door-art --output XSharp.Assets.X3/Objects
```

The X3 data package exposes `Objects/X3/RoomDoor.png` for level precache.
With `XSHARP_TEST_ROM_X3` set, `X3DynamicSpriteTilesTests` verifies the
strip against the packaged PNG and the SHA-256 of 30,720 independently
decoded RGBA bytes. It also checks all 36 unmarked triples and both
terminal markers. These are source checks. Presentation on either side
of the scroll boundary remains a separate live comparison.
