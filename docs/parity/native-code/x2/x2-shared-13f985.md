# X2 — Detailed checks four and five, command stepping and signed squares

Entry `$13:F985` at file offset `$09F985` in the unheadered image. Secondary displacements eight and ten in the detailed route check the result register for 16 commands, then compare 16 six-byte results. The first issues Y=0,4,…,$3C and alternates X=0,1 while expecting successive bytes 0..15. A mismatch exits immediately. The second submits a repeated byte to all three input registers and calls Y=$54, X=0. Six response bytes are compared from high to low, continuing after a mismatch. All 96 reference bytes at $13:FF00..FF5F agree with little-endian squares of sign-extended 24-bit inputs. These routines use D=0, DBR=$06, binary mode and byte widths throughout. Each wrapper advances the secondary displacement by two before reporting the result.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0883 | 1 | Steps remaining, decremented only after matching the expected byte. | `13:FB75`, `13:FBA3` |
| Low WRAM | $0889 | 3 | Three bytes for alternating X, expected result and command displacement. | `13:FB6D`, `13:FB70`, `13:FB78`, `13:FB7D`, `13:FB80`, `13:FB8D`, `13:FB95`, `13:FB98`, `13:FBA0` |
| D | $00 | 1 | Repeated input byte decreases from $FF through zero. | `13:F9A6`, `13:F9AC`, `13:F9D7`, `13:F9DC` |
| D | $02 | 1 | Reference index $5F, $59, …, $05. Final saved value $FF ends the scan. | `13:F9AA`, `13:F9C1`, `13:F9DE` |
| Low WRAM | $1F57 | 2 | Slot four increments on early mismatch. Slot five is set to one on any mismatch. | `13:FBA9`, `13:F9D0` |
| Cx4 I/O | $7F80 | 3 | Low response byte in check four, then a three-byte repeated input in check five. | `13:FB9B`, `13:F9AE`, `13:F9B1`, `13:F9B4` |
| Cx4 I/O | $7F83 | 6 | Six response bytes in little-endian order. | `13:F9C5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:F988` | `57 FA` | `13` | `13:FA57` | `13:F987` | Select label four. |
| `13:F98B` | `D7 FA` | `13` | `13:FAD7` | `13:F98A` | Mask NMI. |
| `13:F98E` | `6D FB` | `13` | `13:FB6D` | `13:F98D` | Visit up to sixteen command displacements. |
| `13:F991` | `CE FA` | `13` | `13:FACE` | `13:F990` | Enable NMI. |
| `13:F99A` | `6F FA` | `13` | `13:FA6F` | `13:F999` | Report slot four. |
| `13:FB84` | `80 26 7E` | encoded | `7E:2680` | `13:FB83` | Issue selector A=$0E, X alternating, Y=current displacement. |
| `13:F99F` | `57 FA` | `13` | `13:FA57` | `13:F99E` | Select label five. |
| `13:F9A2` | `D7 FA` | `13` | `13:FAD7` | `13:F9A1` | Mask NMI. |
| `13:F9BE` | `80 26 7E` | encoded | `7E:2680` | `13:F9BD` | Submit $0E, X=0, Y=$54 through WRAM. |
| `13:F9E4` | `CE FA` | `13` | `13:FACE` | `13:F9E3` | Enable NMI. |
| `13:F9ED` | `6F FA` | `13` | `13:FA6F` | `13:F9EC` | Report slot five. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `13:FF00` | `09FF00` | `13:F9C8` | 96 | 1 | 1 | 96 | Sixteen signed-square results, six bytes apiece. Both group and byte index descend. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:F985

Wrapper for check four.

```asm
; Source    M   X   Instruction       Interpretation
13:F985   8   8   LDA #$04
13:F987   8   8   JSR $FA57         ; Select label four.
13:F98A   8   8   JSR $FAD7         ; Mask NMI.
13:F98D   8   8   JSR $FB6D         ; Visit up to sixteen command displacements.
13:F990   8   8   JSR $FACE         ; Enable NMI.
13:F993   8   8   INC $D1           ; Advance the secondary displacement by two.
13:F995   8   8   INC $D1
13:F997   8   8   LDA #$04
13:F999   8   8   JMP $FA6F         ; Report slot four.
```

### 13:FB6D

Check four, count ascending response bytes.

```asm
; Source    M   X   Instruction       Interpretation
13:FB6D   8   8   STZ $0889         ; First X selector zero.
13:FB70   8   8   STZ $088A         ; Expected first result zero.
13:FB73   8   8   LDA #$10
13:FB75   8   8   STA $0883         ; Sixteen comparisons unless one fails.
13:FB78   8   8   STZ $088B         ; First command displacement zero.
13:FB7B   8   8   LDA #$0E
13:FB7D   8   8   LDX $0889
13:FB80   8   8   LDY $088B
13:FB83   8   8   JSL $7E2680       ; Issue selector A=$0E, X alternating, Y=current displacement.
13:FB87   8   8   CLC
13:FB88   8   8   LDA $088B
13:FB8B   8   8   ADC #$04          ; Advance Y source by four before comparing.
13:FB8D   8   8   STA $088B
13:FB90   8   8   LDA $0889
13:FB93   8   8   EOR #$01          ; Toggle X source even on the failing visit.
13:FB95   8   8   STA $0889
13:FB98   8   8   LDA $088A
13:FB9B   8   8   CMP $7F80         ; Compare expected byte against $7F80.
13:FB9E   8   8   BNE $13:FBA9      ; First mismatch exits without advancing the expected byte.
13:FBA0   8   8   INC $088A         ; Next expected byte.
13:FBA3   8   8   DEC $0883
13:FBA6   8   8   BNE $13:FB7B      ; Repeat until 16 successful comparisons.
13:FBA8   8   8   RTS
```

### 13:FBA9

First mismatch.

```asm
; Source    M   X   Instruction       Interpretation
13:FBA9   8   8   INC $1F57         ; Increment result four and return early.
13:FBAC   8   8   RTS
```

### 13:F99C

Check five, full signed-square comparison.

```asm
; Source    M   X   Instruction       Interpretation
13:F99C   8   8   LDA #$05
13:F99E   8   8   JSR $FA57         ; Select label five.
13:F9A1   8   8   JSR $FAD7         ; Mask NMI.
13:F9A4   8   8   LDA #$FF
13:F9A6   8   8   STA $00           ; First repeated byte $FF.
13:F9A8   8   8   LDA #$5F
13:F9AA   8   8   STA $02           ; Last reference byte at displacement $5F.
13:F9AC   8   8   LDA $00
13:F9AE   8   8   STA $7F80         ; Write the repeated input as a three-byte value.
13:F9B1   8   8   STA $7F81
13:F9B4   8   8   STA $7F82
13:F9B7   8   8   LDA #$0E
13:F9B9   8   8   LDY #$54
13:F9BB   8   8   LDX #$00
13:F9BD   8   8   JSL $7E2680       ; Submit $0E, X=0, Y=$54 through WRAM.
13:F9C1   8   8   LDX $02
13:F9C3   8   8   LDY #$05          ; Start at the high byte of each six-byte response.
13:F9C5   8   8   LDA $7F83,Y
13:F9C8   8   8   CMP $13FF00,X     ; Compare against ROM in descending order. X persists across groups through $02.
13:F9CC   8   8   BEQ $13:F9D3
13:F9CE   8   8   LDA #$01
13:F9D0   8   8   STA $1F58         ; Any mismatch latches one, without ending the loop.
13:F9D3   8   8   DEX
13:F9D4   8   8   DEY
13:F9D5   8   8   BPL $13:F9C5      ; Continue through response byte zero.
13:F9D7   8   8   LDA $00
13:F9D9   8   8   SEC
13:F9DA   8   8   SBC #$11          ; Subtract $11 using SEC, ending with the all-zero input.
13:F9DC   8   8   STA $00
13:F9DE   8   8   STX $02           ; Save next high-byte displacement.
13:F9E0   8   8   TXA
13:F9E1   8   8   BPL $13:F9AC      ; TXA sets N on X=$FF after the last comparison.
13:F9E3   8   8   JSR $FACE         ; Enable NMI.
13:F9E6   8   8   INC $D1           ; Advance the secondary displacement by two.
13:F9E8   8   8   INC $D1
13:F9EA   8   8   LDA #$05
13:F9EC   8   8   JMP $FA6F         ; Report slot five.
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`
- `tools/parity/test_x2_bank00_boot.py`

## Open questions

- Regression checks every step and a changed response at steps zero, fourteen and fifteen. The square test drives the native $7E:2680 call, uses independent signed integer arithmetic for the responses and injects errors in the first and last reference bytes. All variants execute 96 comparisons. The $FFFFFF input has a square of one, distinguishing signed and unsigned interpretations.
- X2Cx4Geometry works with signed deltas and trigonometric tables for gameplay. The 24-bit inputs here are register tests, independent of the heading helper. This is a comparison against ROM expectations, with the device values supplied by a fixture. Confirm command semantics outside the sixteen repetitions before generalizing.
- The tests do not time Cx4 responses or establish how this diagnostic affects gameplay. Polling delays and non-repeated input bytes remain unmeasured.
