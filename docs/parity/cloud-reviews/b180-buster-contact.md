# R32 / B180 · First buster contact in X2 and X3 USA

In each of 16 vulnerable boss states the pellet and intermediate
charge both remove **one HP**. The full charge removes **two**.
One lookup occurs in each of 48 contacts. An immediate second scan
with the same slot gives zero additional lookups in all 48.
The intermediate shot here means ID $01. No frame or palette sample
was supplied to identify the reported color independently.

## Charge and release

Count player +$57 increments after the arming visit. Exercise $08:BBD1
in X2 and $04:AB61 in X3. The held mask is +$37 bit 6. $1FD0 in X2
and $1FD1 in X3 carry the arm bit $02. Selection +$33 is zero.

| Input or counter | Phase +$58 before release | Request +$59 | Weapon +$0A |
|---|---|---|---|
| Fresh edge | — | $00 | $00 |
| 19, release | $02 | $00 | No new shot |
| 20 and 79 | $04 | $02 | $01 |
| 80 and 139 | $06 | $08 | $03 |
| 140, 199 and 200 without arms | $06 | $08 | $03 |
| 140 and 199 with arms | $08 | $00 | State $4A, +$8E/$8F = 1/1 |
| 200 with arms | $0A | $00 | State $4A, +$8E/$8F = 2/2 |

With a free slot at $10D8 the separate stock helpers return the
following weapon IDs.

| Game | First and second entries | Stocks 1/1 | Stocks 2/2 |
|---|---|---|---|
| X2 | $08:B05F and $08:B078 | $01, $1D | $03, $1D |
| X3 | $04:9C86 and $04:9CA6 | $1D, $01 | $1D, $03 |

The $1D column reads 1 on X2 row $16 and 2 on all other boss rows
below. It reads 10 for X2 row $03 and 9 for X3 row $02. These are
single cells. Multiple parts, fusion and cumulative damage are outside
the stock control.

## Same vulnerable states

Use the post-action boundaries from the [X2](../../../tools/parity/test_x2_boss_victory.py)
and [X3](../../../tools/parity/test_x3_boss_defeat.py) marker controls.
Set body $0D18 +$27 = 24. Erase the entire fixture pellet at $10D8.
Run the launchers for requests $00, $02 and $08, starting from a fresh
copy each time. Age zero is the first weapon pass. Keep the receiver
at the same boundary until weapon +$20 is nonzero.

| Game | Launcher / ID store | Weapon pass | Descriptor ages $00/$01/$03 | Descriptors in bank $06 |
|---|---|---|---|---|
| X2 | $08:B711 / $08:B86A | $00:D0A0 | 0/0/1 | $B5DA/$B5DE/$B688 |
| X3 | $04:A407 / $04:A50A | $00:DB9F | 0/1/1 | $B7FB/$B7FF/$B867 |

X2 shot origin differs from the fixture pellet by (−6,+4) for all
three requests. X3 uses (0,0). At the lookup M is 8 bits, indices
16 bits, DB $06, D $0D18 and X $10D8. Y equals the word at
base + 2 × body +$28 row, plus the unscaled weapon ID. The cell is
base + Y. Read the row before the caller writes a new value.

| Game | Scan | Lookup | Base | HP debit / bit 7 |
|---|---|---|---|---|
| X2 | $08:D79A | $08:DAD4 | $06:F3A4 | $08:DB09 / $08:DB36 |
| X3 | $04:CB74 | $04:CF0E | $06:E4A5 | $04:CF44 / $04:CFA1 |

In $00/$01/$03 order, raw +$27 becomes $97/$97/$96. Weapon
+$01/+$30 becomes 8/1. The immediate rescan strips bit 7 and leaves
23/23/22 HP. This rescan omits another AI or weapon update.

### X2

All addresses in the cell column are for ID $00 in bank $06. Add 1
or 3 for the two charged shots. Recovery values are decimal.

| Stage | Actor | Contact entry | Row before → after | Cell | Recovery store | Field | Set → exit |
|---|---|---|---|---|---|---|---|
| 01 | $4B | $29:890B | $16 → $05 | $F6DB | $29:891E | +$34 | 60 → 60 |
| 02 | $23 | $04:9CE7 | $09 → $09 | $F560 | $04:9D14 | +$37 | 60 → 59 |
| 03 | $1E | $07:C30A | $08 → $08 | $F53A | $07:C330 | +$39 | 60 → 59 |
| 04 | $38 | $04:C0C6 | $0E → $0E | $F61D | $04:C0DA | +$35 | 60 → 59 |
| 05 | $34 | $04:ACB5 | $06 → $05 | $F4EE | $04:ACFD | +$35 | 90 → 89 |
| 06 | $1D | $07:B630 | $07 → $07 | $F514 | $07:B668 | +$38 | 60 → 59 |
| 07 | $35 | $08:E9E9 | $0D → $0D | $F5F7 | $08:E9FD | +$35 | 60 → 59 |
| 08 | $3C | $03:B806 | $0F → $0F | $F643 | $03:B81A | +$35 | 60 → 59 |

### X3

All eight leave +$37 = 60 and +$28 = $01 after the hit.

| Stage | Actor | Contact entry | Initial row | Cell | Recovery store |
|---|---|---|---|---|---|
| 01 | $53 | $39:9E03 | $12 | $E74B | $39:9E41 |
| 02 | $52 | $03:CA0D | $13 | $E771 | $03:CA8C |
| 03 | $59 | $13:F3F7 | $14 | $E797 | $13:F44B |
| 04 | $57 | $13:E64E | $15 | $E7BD | $13:E687 |
| 05 | $58 | $13:EBF9 | $16 | $E7E3 | $13:EC40 |
| 06 | $54 | $03:D1EF | $17 | $E809 | $03:D238 |
| 07 | $55 | $3F:E7A7 | $18 | $E82F | $3F:E82C |
| 08 | $56 | $13:DE4D | $19 | $E855 | $13:DE89 |

[Neon Tiger's running control](../../../tools/parity/test_x3_neon_guard.py)
separates the guard from the fixed row. A release at visit 254
encounters row $0D after $13:DF02, reads $06:E668 = $80 at 266
and leaves 32 HP. A release at 255 reads $06:E856 = 1 at 265 and
leaves 31 HP with +$37 = 60.

## Common enemy controls

Run the weapon and actor passes through slot retirement. In
$00/$01/$03 order each case gives one lookup.

| Game and receiver | Player XY | Row and first cell | Contact ages | Initial HP → final HP | Slot clear ages |
|---|---|---|---|---|---|
| X2 Sole Solar $1A at (904,952) | (936,952) | $03, $06:F4C8 | 1/0/1 | 8 → 5/3/0 | 2/11/30 |
| X3 Crablaster $11 at (1952,1168) | (1917,1167) | $02, $06:E55D | 0/1/1 | 12 → 9/7/3 | 1/12/8 |

The lethal X2 $03 contact returns weapon +$01/+$30 = 6/0.
All five surviving contacts return 8/1. The [row audit](../native-damage-rows/README.md)
also covers a one-HP X2 target and the X3 moving contact boundary.

Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_ROM_X3 to the verified USA
inputs. Run the [opt-in checks](../../../tools/parity/test_x23_buster_contact.py)
with `python tools/parity/test_x23_buster_contact.py --replay`.
