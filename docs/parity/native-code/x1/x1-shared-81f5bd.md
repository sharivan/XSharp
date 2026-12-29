# X1 — Ninety-five lift visits on the approach to the hull

X1 USA v1.0, $81:F5BD at headerless file offset $00F5BD. The first active phase spends its quota on eight successful requests. The player then overlaps the column at X 5072 from visits 1420 through 1514. On every visit the post-camera change removes one integer pixel on both axes without losing the two fractions.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small record $1988 | +$03 | 1 | Eligible-attempt counter. | `81:F63A`, `81:F640` |
| Small record $1988 | +$0C | 1 | Unspent quota. | `81:F630`, `81:F648` |
| Small record $1988 | +$18 | 2 | Saved displacement. | `81:F573`, `81:F57D`, `81:F5E2` |
| Low WRAM | $0BAD | 2 | Current integer X. | `81:F5C0`, `81:F5C8` |
| Low WRAM | $0BCA | 2 | Saved integer X. | `81:F5C4` |
| Low WRAM | $0BB0 | 2 | Current integer Y. | `81:F5B6`, `81:F5BD` |
| Low WRAM | $0BC4 | 2 | Vertical speed. | `81:F5A6`, `81:F5AB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:F599` | `30 F6` | `81` | `81:F630` | `81:F598` | Try to create a child. |
| `81:F59F` | `0E 9C 84` | encoded | `84:9C0E` | `81:F59E` | Overlap. |
| `81:F635` | `6E 80 82` | encoded | `82:806E` | `81:F634` | Margin check. |
| `81:F643` | `D3 82 82` | encoded | `82:82D3` | `81:F642` | Small allocation. |
| `81:F65A` | `86 90 84` | encoded | `84:9086` | `81:F659` | X jitter. |
| `81:F671` | `86 90 84` | encoded | `84:9086` | `81:F670` | Y jitter. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:F567

Descending probes and the first accepted response.

```asm
; Source    M   X   Instruction       Interpretation
81:F567   8   8   REP #$10
81:F569   8  16   LDX $20
81:F56B   8  16   PHX               ; Save the usual collision descriptor.
81:F56C   8  16   LDX #$DE03
81:F56F   8  16   STX $20
81:F571   8  16   LDX $08
81:F573   8  16   STX $18           ; Save the controller displacement.
81:F575   8  16   LDY #$000C        ; Begin at index three times four.
81:F578   8  16   REP #$21
81:F57A  16  16   STY $0000
81:F57D  16  16   LDA $18
81:F57F  16  16   STA $08
81:F581  16  16   LDA #$DE03
81:F584  16  16   ADC $0000
81:F587  16  16   STA $20           ; Install the descriptor for the current column.
81:F589  16  16   LDA $DE13,Y
81:F58C  16  16   STA $05           ; Keep the tested X. The first accepted column here is index one.
81:F58E  16  16   LDA $DE15,Y
81:F591  16  16   CLC
81:F592  16  16   ADC $08           ; Add vertical displacement.
81:F594  16  16   STA $08
81:F596  16  16   SEP #$20
81:F598   8  16   JSR $F630         ; Offer a child before overlap.
81:F59B   8  16   LDX #$0BA8
81:F59E   8  16   JSL $849C0E       ; Test the actual player.
81:F5A2   8  16   BCC $81:F5D9      ; Miss advances to a lower index.
81:F5A4   8  16   REP #$21
81:F5A6  16  16   LDA $0BC4
81:F5A9  16  16   BPL $81:F5AE
81:F5AB  16  16   STZ $0BC4         ; Clamp downward motion.
81:F5AE  16  16   LDA $0006
81:F5B1  16  16   CMP #$0005
81:F5B4  16  16   BCC $81:F5C0      ; Depth must be at least five for this Y adjustment.
81:F5B6  16  16   LDA $0BB0
81:F5B9  16  16   CLC
81:F5BA  16  16   ADC #$FFFF
81:F5BD  16  16   STA $0BB0         ; On 1420 change integer Y from 548 to 547 while retaining fraction 205.
81:F5C0  16  16   LDA $0BAD
81:F5C3  16  16   CLC
81:F5C4  16  16   ADC $0BCA         ; Add the saved player X to the current integer X.
81:F5C7  16  16   LSR A             ; Take a logical half.
81:F5C8  16  16   STA $0BAD         ; On 1420 change integer X from 5050 to 5049 while retaining fraction 208.
81:F5CB  16  16   SEP #$20
81:F5CD   8  16   LDA #$01
81:F5CF   8  16   STA $0BE4         ; Set the player response latch.
81:F5D2   8  16   LDA #$08
81:F5D4   8  16   STA $0BD7
81:F5D7   8  16   BRA $81:F5DF      ; Skip all remaining columns.
```

### 81:F5D9

Either step down one descriptor or release the temporary fields.

```asm
; Source    M   X   Instruction       Interpretation
81:F5D9   8  16   DEY
81:F5DA   8  16   DEY
81:F5DB   8  16   DEY
81:F5DC   8  16   DEY
81:F5DD   8  16   BPL $81:F578      ; Use four-byte strides.
81:F5DF   8  16   PLX
81:F5E0   8  16   STX $20           ; Restore the normal pointer.
81:F5E2   8  16   LDX $18
81:F5E4   8  16   STX $08           ; Restore displacement while leaving the last tested X in the record.
81:F5E6   8  16   SEP #$10
81:F5E8   8   8   RTL
```

### 81:F630

Throttle by eligible attempts before taking two random values.

```asm
; Source    M   X   Instruction       Interpretation
81:F630   8  16   LDA $0C
81:F632   8  16   BEQ $81:F68A      ; Zero quota ends the offer immediately.
81:F634   8  16   JSL $82806E
81:F638   8  16   BCS $81:F68A      ; Columns outside the margin do not spend retry time.
81:F63A   8  16   DEC $03           ; First eligible probe on 1309.
81:F63C   8  16   BNE $81:F68A
81:F63E   8  16   LDA #$0F
81:F640   8  16   STA $03           ; Reset to fifteen before attempting the reservation.
81:F642   8  16   JSL $8282D3       ; Ask for a small slot.
81:F646   8  16   BNE $81:F68A
81:F648   8  16   DEC $0C           ; Decrement quota after success.
81:F64A   8  16   INC $0000,X       ; Eight activations on 1309 through 1414, spaced fifteen visits apart.
81:F64D   8  16   LDA #$1B
81:F64F   8  16   STA $000A,X
81:F652   8  16   LDA #$80
81:F654   8  16   STA $000B,X       ; Parameter $80 and ID $1B.
81:F657   8  16   REP #$21
81:F659  16  16   JSL $849086
81:F65D  16  16   AND #$0007        ; Horizontal jitter zero through seven.
81:F660  16  16   STA $0000
81:F663  16  16   LDA $05
81:F665  16  16   CLC
81:F666  16  16   ADC #$FFF0        ; Base minus sixteen.
81:F669  16  16   CLC
81:F66A  16  16   ADC $0000
81:F66D  16  16   STA $0005,X
81:F670  16  16   JSL $849086
81:F674  16  16   AND #$003F        ; Vertical jitter zero through 63.
81:F677  16  16   STA $0000
81:F67A  16  16   LDA $08
81:F67C  16  16   CLC
81:F67D  16  16   ADC $0000
81:F680  16  16   CLC
81:F681  16  16   STA $0008,X
81:F684  16  16   TDC
81:F685  16  16   STA $000C,X       ; Store the controller link.
81:F688  16  16   SEP #$20
81:F68A   8  16   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-21.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-16.md`
- `docs/parity/native-code/x1/x1-pool-f336-0c.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `docs/parity/native-code/x1/x1-actor-4b.md`
- `docs/parity/native-code/x1/x1-shared-82e3ff.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_cave_path.py`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_window.py`
- `tools/parity/native_x1_stage01_columns.py`
- `tools/parity/test_x1_launch_course.py`

## Open questions

- Stage 01 checkpoint one. Use the foreground, player and READY setup of test_x1_chameleon_axemax. Execute the reset seed store. Starting on visit 175, supply controller words and consume the queues. Retain the camera, terrain, scan cursor, HP, inventory, actors and draws through visit 2419. There is no real-time interrupt, device feedback, concurrent transfer, scanline or display model.
- Continue right with the jump intervals in JUMPS. Release all buttons from 1826 through 1853. Tap left on 2308, walk right twice, then idle. A second path omits the 1355 through 1403 jump on a copy after visit 1354 and stops at $80:9AD6 on 1568.
- Use the action and facing windows from the Sky Claw test and the fall suffix at $81:8542 on the listed falls. Retain the stack and WRAM over independent contact and effect suffixes at $84:9D23 and $84:A484. Omit the external reads and local counter updates. Four contacts and sixteen effects cannot set the sign bit from zero. Only $80:9A75 and $82:E416 may consult the respective counters.
- The player leaves the lift at (5093,465) on 1514 and reaches (5095,466) on 1515. The current position each time comes from the original player, then the camera, then the column update.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1WhirlpoolController.cs Scan and OfferBubble use the same order, half-average and quota. This route does not exhaust the small pool or test failed allocations.
