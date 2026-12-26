# X2 — Crystal Hunter applies gravity before limiting only the velocity high byte

Entry `$01:8DBC` at file offset `$008DBC` in the unheadered image. ID seven enters $01:8D1C via $00:F97C. D is the current weapon, DBR=$06, byte A and indexes, decimal clear. Setup selects one of two velocity pairs by bit three of $0A0F and reflects only the horizontal component using +$11 bit six. It submits selector one in group $10 at the muzzle. The existing flight gate at $8DA2 decrements a nonzero receiver delay and checks the previous visibility byte. A surviving shot reaches $8DBC, integrates both axes and then compares only the high byte of the new upward velocity. The animation, tile service and visibility check run in that order.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D | +$01 | 1 | State offset, two for normal flight. | `01:8D1C`, `01:8D2F`, `01:8D9C` |
| Weapon D | +$0E | 1 | Previous visibility result read before moving. | `01:8DA8`, `01:8DD0` |
| Weapon D | +$1A | 4 | Signed speeds, X then upward Y. | `01:8D64`, `01:8D69`, `01:8DC2`, `01:8DC6` |
| Weapon D | +$1E | 2 | Acceleration magnitudes, first Y then X. | `01:8D6E`, `01:8DBC` |
| Weapon D | +$30 | 1 | Receiver delay counts down on admitted visits. | `01:8D37`, `01:8DA0`, `01:8DA2`, `01:8DA6` |
| Low WRAM | $0A0F | 2 | Held controls, Up bit three. | `01:8D4F`, `01:8D52` |
| Low WRAM | $0A82 | 1 | Separate active Crystal Hunter count. | `01:8D3B`, `01:8D47` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:8D21` | `2D 8D` | `01` | `01:8D2D` | `01:8D1E` | Initialize. |
| `01:8D23` | `A2 8D` | `01` | `01:8DA2` | `01:8D1E` | Flight. |
| `01:8D25` | `8E 8D` | `01` | `01:8D8E` | `01:8D1E` | Reflect. |
| `01:8D27` | `AE 8D` | `01` | `01:8DAE` | `01:8D1E` | Impact. |
| `01:8D29` | `D4 8D` | `01` | `01:8DD4` | `01:8D1E` | Capture. |
| `01:8D2B` | `6D 8F` | `01` | `01:8F6D` | `01:8D1E` | Shatter. |
| `01:8D71` | `94 B6` | `06` | `06:B694` | `01:8D70` | Centered contact box with both half extents eight. |
| `01:8D76` | `28 9D` | `05` | `05:9D28` | `01:8D75` | Tile-program directory in bank five. |
| `01:8D48` | `2B 89 01` | encoded | `01:892B` | `01:8D47` | Place the slot at the gun using the retained pose. |
| `01:8D83` | `90 C6 08` | encoded | `08:C690` | `01:8D82` | Start selector one. |
| `01:8D87` | `B8 C9 08` | encoded | `08:C9B8` | `01:8D86` | Process its tile request before the first draw. |
| `01:8D8B` | `59 D8 00` | encoded | `00:D859` | `01:8D8A` | Tail-call the culler. |
| `01:8DBD` | `19 D9 00` | encoded | `00:D919` | `01:8DBC` | Subtract acceleration and integrate positions. |
| `01:8DC9` | `73 C6 08` | encoded | `08:C673` | `01:8DC8` | Advance the pose. |
| `01:8DCD` | `B8 C9 08` | encoded | `08:C9B8` | `01:8DCC` | Process any pending tiles. |
| `01:8DD1` | `59 D8 00` | encoded | `00:D859` | `01:8DD0` | Set visibility for the next flight test. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B6A6` | `0336A6` | `01:8D59`, `01:8D66` | 2 | 4 | 2 + 2 | 8 | Two pairs of word X magnitude and upward velocity. Offset four is the Up case. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:8D1C

Existing main-state table.

```asm
; Source    M   X   Instruction       Interpretation
01:8D1C   8   8   LDX $01           ; Read the byte offset.
01:8D1E   8   8   JMP ($8D21,X)     ; Index the program-bank directory.
```

### 01:8D2D

Initialize the flight controls.

```asm
; Source    M   X   Instruction       Interpretation
01:8D2D   8   8   LDA #$02
01:8D2F   8   8   STA $01           ; Select flight.
01:8D31   8   8   LDA #$FF
01:8D33   8   8   STA $10
01:8D35   8   8   STZ $18           ; Clear the transfer bias, suppression and priority.
01:8D37   8   8   STZ $30
01:8D39   8   8   STZ $12
01:8D3B   8   8   INC $0A82         ; Increment the separate Crystal Hunter count.
01:8D3E   8   8   LDA $09E9
01:8D41   8   8   AND #$70
01:8D43   8   8   ORA #$06          ; Retain player orientation bits.
01:8D45   8   8   STA $11
01:8D47   8   8   JSL $01892B       ; Place the slot at the gun using the retained pose.
```

### 01:8D4B

Choose one of two signed-velocity pairs.

```asm
; Source    M   X   Instruction       Interpretation
01:8D4B   8   8   REP #$20
01:8D4D  16   8   LDX #$00
01:8D4F  16   8   LDA $0A0F         ; Read the player controls as a word.
01:8D52  16   8   BIT #$0008
01:8D55  16   8   BEQ $01:8D59      ; Clear bit three uses offset zero.
01:8D57  16   8   LDX #$04          ; Up selects the next four-byte pair.
01:8D59  16   8   LDA $B6A6,X       ; Read the X magnitude in 8.8.
01:8D5C  16   8   BIT $10           ; The word BIT sets V from +$11 bit six.
01:8D5E  16   8   BVS $01:8D64
01:8D60  16   8   EOR #$FFFF
01:8D63  16   8   INC A             ; Finish negation for a leftward shot.
01:8D64  16   8   STA $1A
01:8D66  16   8   LDA $B6A8,X       ; Upward speed is independent of facing.
01:8D69  16   8   STA $1C
01:8D6B  16   8   LDA #$0010
01:8D6E  16   8   STA $1E           ; Set vertical acceleration 16 and horizontal acceleration zero.
01:8D70  16   8   LDA #$B694        ; Centered contact box with both half extents eight.
01:8D73  16   8   STA $20
01:8D75  16   8   LDA #$9D28        ; Tile-program directory in bank five.
01:8D78  16   8   STA $31
```

### 01:8D7A

Assign, enqueue and cull.

```asm
; Source    M   X   Instruction       Interpretation
01:8D7A  16   8   SEP #$20
01:8D7C   8   8   LDA #$10
01:8D7E   8   8   STA $16           ; Use group sixteen.
01:8D80   8   8   LDA #$01
01:8D82   8   8   JSL $08C690       ; Start selector one.
01:8D86   8   8   JSL $08C9B8       ; Process its tile request before the first draw.
01:8D8A   8   8   JML $00D859       ; Tail-call the culler.
```

### 01:8D9A

Retain the reflection delay and visibility test for the new continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:8D9A   8   8   LDA #$02
01:8D9C   8   8   STA $01           ; Resume flight after velocity reversal.
01:8D9E   8   8   LDA #$1E
01:8DA0   8   8   STA $30           ; Seed thirty.
01:8DA2   8   8   LDA $30
01:8DA4   8   8   BEQ $01:8DA8      ; Zero leaves the gate open.
01:8DA6   8   8   DEC $30           ; The reflected visit already decrements the timer.
01:8DA8   8   8   LDA $0E
01:8DAA   8   8   BEQ $01:8DB2      ; A previous zero result exits via the reviewed retirement path.
01:8DAC   8   8   BRA $01:8DBC      ; Take the surviving-flight continuation.
```

### 01:8DBC

Advance first, then restrict only the high byte.

```asm
; Source    M   X   Instruction       Interpretation
01:8DBC   8   8   JSL $00D919       ; Subtract acceleration and integrate positions.
01:8DC0   8   8   LDA #$FB
01:8DC2   8   8   CMP $1D           ; Compare $FB against the new integer velocity byte.
01:8DC4   8   8   BMI $01:8DC8      ; Skip the high-byte replacement when N is set.
01:8DC6   8   8   STA $1D           ; Keep the low byte unchanged.
01:8DC8   8   8   JSL $08C673       ; Advance the pose.
01:8DCC   8   8   JSL $08C9B8       ; Process any pending tiles.
01:8DD0   8   8   JML $00D859       ; Set visibility for the next flight test.
```

## Sources

- `docs/parity/native-code/x2/x2-service-01892b.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-pool-f90d-06.md`
- `docs/parity/native-code/x2/x2-crystal-hunter.md`
- `docs/parity/native-code/x2/x2-actor-scrambler.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/x2-crystal-hunter/README.md`
- `XSharpShared/Engine/Players/X2/X2CrystalHunterControl.cs`
- `XSharp.Tests/X2CrystalHunterTests.cs`
- `tools/parity/test_x2_bank01_special.py`

## Open questions

- The orientation and Up matrix confirms initial speeds (±832,0) and (±768,320) in 1/256-pixel units. A forced reflected state negates X speed, stores 30 at +$30 and immediately enters flight, leaving 29 after this dispatch. The thirtieth reflected visit reads back zero. The clock counts weapon dispatches. The separate receiver scan determines when a released gate first permits contact.
- A forced upward velocity $FB00 becomes $FAF0 before integration. Screen Y advances from 94 to 99+16/256 before the stored velocity is changed to $FBF0. The next update reaches 103+48/256 and stores $FBE0. An offscreen pass leaves the record active until the next flight update, which releases both player counters without further movement.
- X2CrystalHunterControl.Step calls Move before CapFallHighByte and uses its retained Visible flag to defer removal. Both agree on the measured range. The native comparison branches on N from eight-bit CMP without correcting overflow. The tests cover ordinary flight and the falling boundary. Arbitrary injected positive extremes and the full capture protocol are separate cases.
