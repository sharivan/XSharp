# X1 — Charged Rolling Shield position after contact, blink and release

X1 USA v1.0, $83:9DC5 at headerless file offset $019DC5. Both the active and retracting handlers jump to this six-instruction copy plus RTS. It writes only the integer player coordinates. Earlier contact and visibility checks therefore see the previous shield position. The last retract visit still writes position even when it has already cleared the slot. The context extends x1-rolling-shield with the second caller and the startup and release clocks.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 3 | Primary, phase and entry marker. | `83:9C68`, `83:9CA0`, `83:9CA4`, `83:9CD7`, `83:9D60` |
| Actor direct page | +$04 | 6 | Fraction and integer word for X then Y. Only the integer fields are replaced. | `83:9DCA`, `83:9DCF` |
| Actor direct page | +$0F | 1 | Script marker for startup and release. | `83:9D11`, `83:9D75` |
| Actor direct page | +$20 | 2 | Collision descriptor. $BFB2 for opposing slots then $BFAE. | `83:9CAF`, `83:9CB3`, `83:9CDD`, `83:9CE1` |
| Actor direct page | +$30 | 1 | Opposing-slot gate. | `83:9C75`, `83:9CA6`, `83:9D08`, `83:9D62` |
| Actor direct page | +$37 | 1 | Blink when nonzero. | `83:9CEB`, `83:9D06`, `83:9D2A`, `83:9D64` |
| Actor direct page | +$38 | 2 | Saved phase and entry marker. | `83:9C9E`, `83:9CA2`, `83:9CE5`, `83:9CE9` |
| Actor direct page | +$3A | 2 | Request byte offset. Cycle $0186, $0188, $018A, $018C, $0184. | `83:9D2E`, `83:9D32`, `83:9DAC`, `83:9DB9`, `83:9DC0` |
| Actor direct page | +$3C | 1 | Pulse divider. | `83:9D28`, `83:9DA2`, `83:9DA8` |
| Low WRAM | $0BAD | 2 | Current player integer X. | `83:9DC7` |
| Low WRAM | $0BB0 | 2 | Current player integer Y. | `83:9DCC` |
| Low WRAM | $0C25 | 1 | Charged ownership. | `83:9C96`, `83:9D7E` |
| Low WRAM | $0C30 | 1 | Protection latch. | `83:9C6E`, `83:9D81` |
| Low WRAM | $0B9C | 1 | Global tick controls blink and periodic CPU request. | `83:9CEF`, `83:9D3A` |
| Group $8E at $AF:DDC4 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:DDCA. Initial duration 5, marker $00 and image $00. | `83:9D0C`, `83:9D36`, `83:9D70` |
| Group $8E at $AF:DDC4 | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:DDFC. Initial duration 16, marker $80 and image $0A. | `83:9D0C`, `83:9D36`, `83:9D70` |
| Group $8E at $AF:DDC4 | +$0004 | 2 | Selector $02. Add the word to the group base for $AF:DE01. Initial duration 2, marker $00 and image $09. | `83:9D0C`, `83:9D36`, `83:9D70` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:9C5C` | `66 9C` | `83` | `83:9C66` | `83:9C55` | Offset $00. Initialize. |
| `83:9C5E` | `A8 9C` | `83` | `83:9CA8` | `83:9C55` | Offset $02. Active. |
| `83:9C60` | `4A 9D` | `83` | `83:9D4A` | `83:9C55` | Offset $04. Retract. |
| `83:9C62` | `9A 9C` | `83` | `83:9C9A` | `83:9C55` | Offset $06. Resume. |
| `83:9C64` | `4A 9D` | `83` | `83:9D4A` | `83:9C55` | Offset $08. Retract. |
| `83:9CFC` | `00 9D` | `83` | `83:9D00` | `83:9CAA` | Offset $00. Start. |
| `83:9CFE` | `20 9D` | `83` | `83:9D20` | `83:9CAA` | Offset $02. Sustain. |
| `83:9D5A` | `5E 9D` | `83` | `83:9D5E` | `83:9D4C` | Offset $00. Select. |
| `83:9D5C` | `75 9D` | `83` | `83:9D75` | `83:9D4C` | Offset $02. Wait for marker. |
| `83:9C59` | `CA 8F 84` | encoded | `84:8FCA` | `83:9C58` | All states reach the resource service, even after release. |
| `83:9CD0` | `C8 9B 84` | encoded | `84:9BC8` | `83:9CCF` | The scan still uses the previous shield coordinates. |
| `83:9CF6` | `B4 80 82` | encoded | `82:80B4` | `83:9CF5` | Queue the slot address if the old origin is in range. |
| `83:9CFA` | `C5 9D` | `83` | `83:9DC5` | `83:9CF9` | The integer copy still runs on a skipped submission. |
| `83:9D0D` | `07 8F 84` | encoded | `84:8F07` | `83:9D0C` | Start group $8E selector zero. The 15 rows before its sign marker consume 35 advances. |
| `83:9D1C` | `EA 8E 84` | encoded | `84:8EEA` | `83:9D1B` | Advance even after the transition. |
| `83:9D37` | `07 8F 84` | encoded | `84:8F07` | `83:9D36` | Pose one is installed once. No $848EEA step in this handler. |
| `83:9D44` | `CD 88 80` | encoded | `80:88CD` | `83:9D43` | Request $64. |
| `83:9D48` | `A2 9D` | `83` | `83:9DA2` | `83:9D47` | Decrement the divider even on the first visit. |
| `83:9DAF` | `11 80 82` | encoded | `82:8011` | `83:9DAE` | Pass current byte offset in Y16. |
| `83:9D54` | `B4 80 82` | encoded | `82:80B4` | `83:9D53` | While live present every visit. |
| `83:9D58` | `C5 9D` | `83` | `83:9DC5` | `83:9D57` | Always copy the position afterward. |
| `83:9D6B` | `00 80 82` | encoded | `82:8000` | `83:9D6A` | Submit the restoration request with X $30 and Y $46. |
| `83:9D71` | `07 8F 84` | encoded | `84:8F07` | `83:9D70` | Pose two begins. Five unmarked two-tick rows precede the marker. |
| `83:9D85` | `A3 83 82` | encoded | `82:83A3` | `83:9D84` | Clear words at slot +$00, +$02, +$0E and +$2C. |
| `83:9D8A` | `EA 8E 84` | encoded | `84:8EEA` | `83:9D89` | Advance one tick without clearing the slot. |
| `AF:A1AA` | `C4 DD AF` | encoded | `AF:DDC4` | `83:9D0C` | Group $8E. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:9C53

Weapon $12 in the player pool. D on a $40-byte weapon, DBR $86, M8/X8 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
83:9C53   8   8   LDX $01
83:9C55   8   8   JSR ($9C5C,X)     ; Offset six resumes active state. Four and eight share retraction.
83:9C58   8   8   JML $848FCA       ; All states reach the resource service, even after release.
```

### 83:9C66

Initialization.

```asm
; Source    M   X   Instruction       Interpretation
83:9C66   8   8   LDA #$02
83:9C68   8   8   STA $01           ; Next visit takes the active handler.
83:9C6A   8   8   LDA #$FF
83:9C6C   8   8   STA $10
83:9C6E   8   8   STA $0C30         ; Set player protection latch to $FF.
83:9C71   8   8   LDA #$08
83:9C73   8   8   STA $18
83:9C75   8   8   STA $30           ; Temporarily block opposing-record checks.
83:9C77   8   8   STZ $12
83:9C79   8   8   STZ $38           ; Clear both saved inner bytes.
83:9C7B   8   8   STZ $39
83:9C7D   8   8   LDA $0BB9
83:9C80   8   8   AND #$70
83:9C82   8   8   ORA #$06
83:9C84   8   8   STA $11           ; Latch the player flag group once.
83:9C86   8   8   LDA #$B9
83:9C88   8   8   STA $31
83:9C8A   8   8   LDA #$AF
83:9C8C   8   8   STA $32
83:9C8E   8   8   LDA #$8E
83:9C90   8   8   STA $16           ; Set script group $8E.
83:9C92   8   8   LDA #$80
83:9C94   8   8   STA $17
83:9C96   8   8   INC $0C25         ; Increment charged ownership without copying position.
83:9C99   8   8   RTS
```

### 83:9C9A

Resume path.

```asm
; Source    M   X   Instruction       Interpretation
83:9C9A   8   8   LDA #$02
83:9C9C   8   8   STA $01
83:9C9E   8   8   LDA $38
83:9CA0   8   8   STA $02           ; Restore saved offset and entry marker.
83:9CA2   8   8   LDA $39
83:9CA4   8   8   STA $03
83:9CA6   8   8   STZ $30           ; Enable the contact helper and fall through.
```

### 83:9CA8

Active caller from x1-rolling-shield.

```asm
; Source    M   X   Instruction       Interpretation
83:9CA8   8   8   LDX $02
83:9CAA   8   8   JSR ($9CFC,X)     ; Inner clock before all retraction gates.
83:9CAD   8   8   LDA #$B2
83:9CAF   8   8   STA $20
83:9CB1   8   8   LDA #$BF
83:9CB3   8   8   STA $21           ; Use half extents 20 for the opposing-slot test.
83:9CB5   8   8   LDA $0BAA
83:9CB8   8   8   CMP #$2C
83:9CBA   8   8   BEQ $83:9CD5      ; Mounted state $2C requests retraction.
83:9CBC   8   8   LDA $1F23
83:9CBF   8   8   BNE $83:9CD5      ; So does any departure latch.
83:9CC1   8   8   LDA $1F7B
83:9CC4   8   8   CMP #$04
83:9CC6   8   8   BEQ $83:9CD5      ; Reject exactly four.
83:9CC8   8   8   LDA $0BCF
83:9CCB   8   8   AND #$7F
83:9CCD   8   8   BEQ $83:9CD5      ; Ignore the pending health bit.
83:9CCF   8   8   JSL $849BC8       ; The scan still uses the previous shield coordinates.
83:9CD3   8   8   BPL $83:9CDB      ; Negative result is a blocking overlap.
83:9CD5   8   8   LDA #$08
83:9CD7   8   8   STA $01           ; Schedule outer offset eight and inner zero.
83:9CD9   8   8   STZ $02
83:9CDB   8   8   LDA #$AE
83:9CDD   8   8   STA $20
83:9CDF   8   8   LDA #$BF
83:9CE1   8   8   STA $21           ; Restore the larger half extents 24.
83:9CE3   8   8   LDA $02
83:9CE5   8   8   STA $38           ; Save the selected inner pair even on a request to retract.
83:9CE7   8   8   LDA $03
83:9CE9   8   8   STA $39
83:9CEB   8   8   LDA $37
83:9CED   8   8   BEQ $83:9CF5
83:9CEF   8   8   LDA $0B9C
83:9CF2   8   8   LSR A
83:9CF3   8   8   BCS $83:9CF9      ; Skip presentation on odd ticks when blinking.
83:9CF5   8   8   JSL $8280B4       ; Queue the slot address if the old origin is in range.
83:9CF9   8   8   JMP $9DC5         ; The integer copy still runs on a skipped submission.
```

### 83:9D00

First inner visit.

```asm
; Source    M   X   Instruction       Interpretation
83:9D00   8   8   LDX $03
83:9D02   8   8   BNE $83:9D11
83:9D04   8   8   INC $03
83:9D06   8   8   STZ $37           ; Disable blinking.
83:9D08   8   8   STZ $30           ; Allow contact immediately.
83:9D0A   8   8   LDA #$00
83:9D0C   8   8   JSL $848F07       ; Start group $8E selector zero. The 15 rows before its sign marker consume 35 advances.
83:9D10   8   8   RTS
```

### 83:9D11

Later startup visits.

```asm
; Source    M   X   Instruction       Interpretation
83:9D11   8   8   LDA $0F
83:9D13   8   8   BPL $83:9D1B      ; Test the marker before advancing.
83:9D15   8   8   LDA #$02
83:9D17   8   8   STA $02           ; Queue the sustained phase for the following visit.
83:9D19   8   8   STZ $03
83:9D1B   8   8   JSL $848EEA       ; Advance even after the transition.
83:9D1F   8   8   RTS
```

### 83:9D20

Sustained.

```asm
; Source    M   X   Instruction       Interpretation
83:9D20   8   8   LDX $03
83:9D22   8   8   BNE $83:9D3A
83:9D24   8   8   INC $03
83:9D26   8   8   LDA #$02
83:9D28   8   8   STA $3C           ; Two-count pulse divider.
83:9D2A   8   8   INC $37           ; Enable blinking.
83:9D2C   8   8   LDA #$86
83:9D2E   8   8   STA $3A
83:9D30   8   8   LDA #$01
83:9D32   8   8   STA $3B           ; Initial selector offset $0186.
83:9D34   8   8   LDA #$01
83:9D36   8   8   JSL $848F07       ; Pose one is installed once. No $848EEA step in this handler.
83:9D3A   8   8   LDA $0B9C
83:9D3D   8   8   AND #$0F
83:9D3F   8   8   BNE $83:9D47      ; A multiple of 16 on the global clock submits a CPU request.
83:9D41   8   8   LDA #$64
83:9D43   8   8   JSL $8088CD       ; Request $64.
83:9D47   8   8   JMP $9DA2         ; Decrement the divider even on the first visit.
```

### 83:9DA2

Control update. No transfer payload is retained.

```asm
; Source    M   X   Instruction       Interpretation
83:9DA2   8   8   DEC $3C
83:9DA4   8   8   BNE $83:9DC4      ; Skip on the first count.
83:9DA6   8   8   LDA #$02
83:9DA8   8   8   STA $3C           ; Reload two.
83:9DAA   8   8   REP #$30
83:9DAC  16  16   LDY $3A
83:9DAE  16  16   JSL $828011       ; Pass current byte offset in Y16.
83:9DB2  16  16   LDA $3A
83:9DB4  16  16   INC A
83:9DB5  16  16   INC A
83:9DB6  16  16   CMP #$018E        ; Compare the next offset to $018E.
83:9DB9  16  16   STA $3A
83:9DBB  16  16   BCC $83:9DC2      ; Unsigned lower continues.
83:9DBD  16  16   LDA #$0184
83:9DC0  16  16   STA $3A           ; Wrap to $0184. Five selections in ten visits.
83:9DC2  16  16   SEP #$30
83:9DC4   8   8   RTS
```

### 83:9D4A

Second caller, either outer four or eight.

```asm
; Source    M   X   Instruction       Interpretation
83:9D4A   8   8   LDX $02
83:9D4C   8   8   JSR ($9D5A,X)     ; Inner state zero or two.
83:9D4F   8   8   LDA $00
83:9D51   8   8   BEQ $83:9D57      ; After release skip presentation.
83:9D53   8   8   JSL $8280B4       ; While live present every visit.
83:9D57   8   8   JMP $9DC5         ; Always copy the position afterward.
```

### 83:9D5E

Retraction entry.

```asm
; Source    M   X   Instruction       Interpretation
83:9D5E   8   8   LDA #$02
83:9D60   8   8   STA $02           ; Select inner offset two.
83:9D62   8   8   INC $30
83:9D64   8   8   STZ $37           ; Stop blinking.
83:9D66   8   8   LDX #$30
83:9D68   8   8   LDY #$46
83:9D6A   8   8   JSL $828000       ; Submit the restoration request with X $30 and Y $46.
83:9D6E   8   8   LDA #$02
83:9D70   8   8   JSL $848F07       ; Pose two begins. Five unmarked two-tick rows precede the marker.
83:9D74   8   8   RTS
```

### 83:9D75

Retraction completion.

```asm
; Source    M   X   Instruction       Interpretation
83:9D75   8   8   LDA $0F
83:9D77   8   8   BPL $83:9D89      ; Only an already negative marker completes.
83:9D79   8   8   INC $30
83:9D7B   8   8   DEC $0BDD         ; Decrement player shot count.
83:9D7E   8   8   DEC $0C25         ; Decrement charged ownership.
83:9D81   8   8   STZ $0C30         ; Clear protection.
83:9D84   8   8   JSL $8283A3       ; Clear words at slot +$00, +$02, +$0E and +$2C.
83:9D88   8   8   RTS
```

### 83:9D89

Retraction in progress.

```asm
; Source    M   X   Instruction       Interpretation
83:9D89   8   8   JSL $848EEA       ; Advance one tick without clearing the slot.
83:9D8D   8   8   RTS
```

### 83:9DC5

Shared tail.

```asm
; Source    M   X   Instruction       Interpretation
83:9DC5   8   8   REP #$20
83:9DC7  16   8   LDA $0BAD         ; Word read of player integer X.
83:9DCA  16   8   STA $05           ; Leave the shield fraction at +$04 unchanged.
83:9DCC  16   8   LDA $0BB0         ; Word read of player integer Y.
83:9DCF  16   8   STA $08           ; Leave +$07 unchanged.
83:9DD1  16   8   SEP #$20          ; M8. N/Z reflect the 16-bit Y, C and V are unchanged.
83:9DD3   8   8   RTS               ; Short return to $9C58 with B:A = Y. D, DBR and both indexes unchanged.
```

## Sources

- `docs/parity/native-code/x1/x1-rolling-shield.md`
- `docs/parity/native-code/x1/x1-shared-84a2a7.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `docs/parity/native-code/x1/x1-service-8088cd.md`
- `XSharp/Engine/Entities/Weapons/X1RollingShieldWeapon.cs`
- `XSharp/Engine/Players/X1RollingShieldControl.cs`
- `XSharp.Tests/RollingShieldTests.cs`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression case. Count initialization as visit one with a clean slot and all retraction gates open. Visit 37 installs a negative marker, 38 queues inner two and 39 enables blinking. The first pulse is on visit 40. Retraction entered with inner zero releases on its twelfth visit. Change the player coordinates on that visit and check the inactive slot still receives both words.
- X1RollingShieldWeapon.OnThink assigns the full player Origin before calling Step and immediately kills the weapon when the owner is dying. This differs from the integer post-scan writes and the zero-HP request for a phased release here. X1RollingShieldControl.Step switches selectors on a negative marker. Verify which managed pass first enables blinking and which old center is used for collision.
- The tests stop before the outer resource service and model CPU control only. Observe player and weapon scheduling, propagation to the renderer and whether owner cleanup can supersede retraction. No X2 or X3 weapon mapping is inferred.
