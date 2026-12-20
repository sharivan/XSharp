# Boomer Kuwanger contact and terrain

Source: the supplied X1 USA image, SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The body in stages 07 and 09 shares the same receiver and terrain service.

## Geometry

The pointer loaded at $87:8AFE and stored at $87:8B01 selects $86:C58D. Its first four bytes
describe the combat rectangle, centered at (0, 4) with half-extents (10, 18).
The five bytes at $86:C592 describe a separate terrain rectangle, centered at
(0, 2) with half-extents (12, 21) and inset 12. The thrown horn uses the
centered (5, 5) half-extents at $86:C319.

Dash at $87:8D96 and warp at $87:8EB5 call $82:823E before $84:91BE.
The hurt routine at $87:8FF4 instead writes X directly, two pixels opposite
the facing direction. The shared horizontal service uses the moved position
and the sign of the actual displacement. At X ± 12 the probe order is
Y + 2, Y - 7, Y + 11. The low two contact bits end a dash or warp even when
the resolved integer X matches the previous one. Hurt keeps its own timer.

The ground probe starts at Y + 23 and gains four pixels of lookahead with
the airborne flag clear. The one-based tile depth correction places the body
at floor Y - 24. The following bounds come from reading both foreground
layouts and resolving the actual edge materials.

| Stage | Camera left | Y after entrance | Floor | Left stop | Right stop |
| --- | ---: | ---: | ---: | ---: | ---: |
| 07 | 1792 | 168 | 192 | 1820 | 2019 |
| 09 | 4096 | 424 | 448 | 4124 | 4323 |

In stage 07 the wall cells on the lowest row above the floor are empty.
Testing only the bottom corner would miss a wall detected by the center probe.
The runtime samples the current layout, including restored door tiles.

## Receiver

$87:8C39 selects row $0D or row $05 during immunity. $84:9E10 reads a
relative word from $86:EF37 indexed by twice the row. The resulting tables
at $86:F0E5 and $86:EF9B each contain 30 columns. The ordinary row deals
1, 2, 3, 3 and 32 for the first five columns. Columns $07 and $10 deal
3 and 4 respectively and extend hurt from 16 to 24 ticks ($87:8C7F).
Only column $1B still deals damage while immune. Its value $7F must survive
the HP clamp because the hurt timer prevents the normal reaction.

$84:9EA4 first clears $1F1B. A negative horizontal attack speed then sets
bit $40. A positive speed leaves it clear. Zero speed instead compares the
integer positions and sets the bit for an attack at or to the right of the
body. $87:8C68 reads that bit for facing and recoil. The weapon receiver
runs after the action and before player contact. $87:8C49 skips hidden
targets unless $0BDB equals 2. $87:8CC9 suppresses player contact during
both the hidden and flickering intervals.

`X1KuwangerContactTests` covers the packaged rooms, probes, immunity,
extended recoil and facing. With `XSHARP_TEST_ROM_X1` set it additionally
checks all 60 damage entries, three rectangles and motion constants. These
are static and isolated movement checks. They cannot establish live
encounter parity or fortress admission.
