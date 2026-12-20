# Volt Catfish OBJ art

Source is the supplied X3 USA image, SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. A dollar sign denotes hexadecimal.
Frame numbers, script selectors and counts are decimal.

## Regeneration

Use the same source for both invocations. Run from this directory with fresh
packet and output directories.

```text
EnemyExtractor --rom <supplied-X3> --ids 58 --all-palettes --output <packets>
EnemyExtractor --rom <supplied-X3> --packets <packets> --recipe runtime-art.json --output <output>
```

The recipe exports every frame in assembly order. Its four groups are
catalog selections. Timing, repetitions and markers come from the script
tables at $3F:BA24 (body) and $3F:BB4B (projectile and charge effect).
The body uses centered 24-pixel half-extents. The projectile default is
6 by 6, with the vertical half-extent increased to 24 for the finisher
and charge pair by the controller.

## Static resources

Event $58 selects assembly $AE and graphics $CD. The table at $08:8623
resolves stage 05 load $0B to $08:8C63 and stage $0C load $08 to $08:9061.
Both begin with `CD 00 10 FE 01 40`. Stage 05 also loads $19 at $7F00,
outside the tiles referenced here.

The graphics descriptor at $06:F732 + 5 × $CD = $06:FB33 points at $2A:8E88.
The stream consumes $DCB bytes, ending immediately before $2A:9C53, and
produces $1600 bytes. The word at $08:D963 relative to $08:D7C9 selects
$08:DD93, whose transfer list is
`40 64 FF 40 66 FF 40 68 FF 40 6A FF 40 6C FF 20 EE`.
With offset $1000 the result occupies VRAM words $7400–$7EFF, or OBJ
indices $40–$EF. The projectile therefore uses tile bias 64. Its 52 poses
at $0D:B69C use only the static set. At $13:F1BF the parent copies its
tile offset and increments its assembly ID to $AF for projectile $27.

## Per-pose body transfers

$13:EB2B writes $F5B0 to +$31. Entry at $13:EB48 and combat at $13:EC73
draw, advance the script at $04:B94A and dispatch to $04:BCA2.
The 43 poses at $0D:B61B each select a relative word at $05:F5B0 + 2 × pose.
Each list comprises four six-byte direct transfers to $7000, $7100,
$7200 and $7300. The high destination bit terminates the fourth record.
The source bytes are sequential, even when the third row ends early.

| Offset | First source | Byte counts by destination | Body poses |
| --- | --- | --- | --- |
| $56 | $2F:A1A0 | $200, $200, $200, $200 | 0, 1, 4, 8, 9, 12, 15, 18, 37, 38 |
| $6E | $2F:A9A0 | $200, $200, $180, $160 | 2, 5–7, 10, 11, 14, 16, 35, 40, 41 |
| $86 | $2F:B080 | $200, $200, $1E0, $1C0 | 3, 13, 17, 19–34, 36, 39, 42 |

The packet alone has only the static tiles. Rebuilding from a fresh copy
of that set for each pose resolves every referenced subtile, including
the short rows, without retaining uploads from another pose.

## Palette selection

All parts of both assemblies use relative row zero. Palette index $01FE
selects the descriptor at $86:87F0. The length at $86:87EF is $40 words.
Both PNGs use the first row as their color-index key. The adapter must
select the appropriate row when drawing. The other rows are consecutive
in the same block and have no independent index in the recipe.

| Row | Address | Use | SHA-256 of the 32 raw bytes |
| --- | --- | --- | --- |
| 0 | $8C:F1E8 | Normal body | `2A8707B7FBB5893CF428B7B87B6BE7914695BE0784B83BE067890D472A02C7FE` |
| 1 | $8C:F208 | Projectiles and charge effect | `43DCBB39F5A8AE4D9F40CEBE1DF513B876FE6FAD5079275D20F0F6A7758D79A3` |
| 2 | $8C:F228 | Charge and dash, bit 1 clear | `0F8332DCBB0507DA0806992893240AE01F71A97520DE60B2CB1F9D2424021DB0` |
| 3 | $8C:F248 | Charge and dash, bit 1 set | `8AFA756AF5FFBDD7B1D19A9096D44CC294A20B90BA7E3FDF20A89F3EB6BCEF44` |

$13:EB07 initializes +$11 and +$38 to $29. $13:F1DC combines these
fields and adds two for a child. $08:B124 explicitly writes $2B for
the charge pair. $13:F0FE preserves facing and sets the body attribute
to $29 + 4 + ($09CC & 2). The dash impact restores the saved attribute.

## Small charge effect

$13:EF62 calls $13:F1F9 once. Successful allocation through $02:D859
enters $13:F20A, which writes effect $0D, selects the next assembly
$AF and palette row 1, copies the body coordinates and stores the owner
pointer at +$1E. The caller clears subtype +$0B. The effect shares the
projectile atlas but has its own dispatch at $00:F541 → $00:F5F0 → $01:CF28.

* $01:CF39 sets priority byte +$12 to 4, clears +$18, places Y at camera
  top minus 48 and starts script 6 (poses 0, 1 at two updates each).
* $01:CF56 requests retirement when $1F54 equals 4 or $1F55 equals $0A.
  Otherwise $01:CF7A adds eight pixels while owner Y minus effect Y is
  at least 48. Below that threshold it snaps to owner Y and starts
  script 14 (46, 50, 48, 49, 47, 51 at two updates each).
* $01:CFA7 requests retirement when $1F56 equals $0E. This path returns
  through the normal draw and advance calls at $01:CF6E. The subsequent
  cleanup dispatch at $01:CFB3 jumps to $02:D928.

## Independent checks

A separate ROM decode expanded each 16×16 part into its four 8×8 tiles.
The body references 152 distinct indices and the projectile 88. Their
disjoint union covers 0–239. For each pose in assembly order, append the
64 unpacked color indices of each distinct tile in ascending tile order.
The resulting SHA-256 values are independent of PNG packing and palette.

| Assembly | Bytes | SHA-256 |
| --- | --- | --- |
| $AE | 184000 | `B1B1495E864E25CA581880E97923134EC11053AADB21CDF1A3D96AF9DD42D450` |
| $AF | 17408 | `C888255DF89900FE692B49DDE1760DA3F76C6FD3F2D627096668FFE0233136E1` |

These checks cover source selection. Live PPU timing, priority and
frame-by-frame appearance require separate verification.
