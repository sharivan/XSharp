# X2 — Weapon contact point, independent overlap fallbacks and signed offsets

Entry `$08:E191` at file offset `$046191` in the unheadered image. The $08:DB5D caller has byte A, word indexes, D on the receiver, X on the weapon and DBR=$06. The long helper saves P and recomputes inclusive overlap through $08:D865. It assumes an admitted pair with valid +$20 words and never branches on the returned carry. For each axis compare the weapon half-extent with the low byte of the positive overlap depth. If smaller, use the weapon integer origin for that axis. Otherwise halve the full depth word with a logical right shift. If the receiver center is less than the weapon center, use the receiver’s positive edge minus half the depth. Otherwise use its negative edge plus half the depth. The result goes to $0000/$0002 and the caller copies it to weapon +$33/+$35. The helper preserves D and P. It returns X as the receiver descriptor. Y holds the weapon descriptor except on vertical fallback, where it holds the weapon base.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Receiver at D | +$05 | 2 | Integer X, adjusted by signed and possibly mirrored dx. | `08:E1D0`, `08:E201` |
| Receiver at D | +$08 | 2 | Integer Y, adjusted by signed dy. | `08:E24D`, `08:E275` |
| Receiver at D | +$11 | 1 | Bit $40 mirrors the horizontal displacement. | `08:E1BA`, `08:E1EB` |
| Receiver at D | +$20 | 2 | Short descriptor pointer loaded into X. | `08:E1A0` |
| Weapon at saved X | +$20 | 2 | Short weapon descriptor pointer transferred to Y. | `08:E19C`, `08:E19F` |
| Weapon at saved X | +$33 | 4 | Integer impact coordinates X and Y written by the feedback caller. | `08:DB67`, `08:DB6D` |
| Weapon descriptor at Y | +$02 | 2 | Unsigned half-width and half-height. | `08:E1A4`, `08:E22A` |
| Receiver descriptor at X | +$00 | 4 | Signed dx and dy then unsigned half-width and half-height. | `08:E1B7`, `08:E1D5`, `08:E23D`, `08:E252` |
| Low WRAM | $0000 | 2 | Signed penetration on entry to the horizontal gate, then contact X. | `08:E1B2`, `08:E1E3`, `08:E216`, `08:E224` |
| Low WRAM | $0002 | 2 | Signed penetration on entry to the vertical gate, then contact Y. | `08:E238`, `08:E260`, `08:E28A`, `08:E297` |
| Low WRAM | $0004 | 2 | Horizontal depth. Halved in place only on the edge path. | `08:E1A7`, `08:E1AC`, `08:E1AF`, `08:E1E0`, `08:E213` |
| Low WRAM | $0006 | 2 | Vertical depth. Halved in place only on the edge path. | `08:E22D`, `08:E232`, `08:E235`, `08:E25D`, `08:E287` |
| Low WRAM | $0008 | 2 | Temporary adjusted center or half-extent. | `08:E1D2`, `08:E20A`, `08:E24F`, `08:E27E` |
| Low WRAM | $0010 | 2 | Preserved weapon base after the overlap calculation. | `08:E198`, `08:E21E`, `08:E291` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:DB5E` | `91 E1 08` | encoded | `08:E191` | `08:DB5D` | Produce the two integer contact words. |
| `08:E195` | `65 D8 08` | encoded | `08:D865` | `08:E194` | Calculate signed overlap words and positive depths. No carry gate follows. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:DB54

Existing feedback caller. Save two result bytes and the weapon pointer before recomputing overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004         ; Preserve the previous low result byte.
08:DB57   8  16   PHA
08:DB58   8  16   LDA $0005         ; Preserve the previous high result byte.
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX               ; Save the weapon base because the helper replaces X.
08:DB5D   8  16   JSL $08E191       ; Produce the two integer contact words.
08:DB61   8  16   PLX               ; Recover the original weapon base.
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Publish impact X.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X       ; Publish impact Y.
```

### 08:E191

Overlap and horizontal gate.

```asm
; Source    M   X   Instruction       Interpretation
08:E191   8  16   PHP               ; Save the complete incoming status.
08:E192   8  16   SEP #$20
08:E194   8  16   JSL $08D865       ; Calculate signed overlap words and positive depths. No carry gate follows.
08:E198   8  16   STX $0010         ; Save the weapon base in scratch.
08:E19B   8  16   TXY
08:E19C   8  16   LDX $0020,Y       ; Load its descriptor pointer.
08:E19F   8  16   TXY               ; Y becomes the weapon descriptor.
08:E1A0   8  16   LDX $20           ; X becomes the receiver descriptor.
08:E1A2   8  16   SEP #$20
08:E1A4   8  16   LDA $0002,Y
08:E1A7   8  16   CMP $0004         ; Compare the byte half-width against the low byte of horizontal depth.
08:E1AA   8  16   BCC $08:E21B      ; Use the weapon origin when the half-width is strictly smaller.
08:E1AC   8  16   LSR $0005         ; Shift the high byte first.
08:E1AF   8  16   ROR $0004         ; Rotate carry into the low byte for floor(depth / 2).
08:E1B2   8  16   LDA $0001         ; Read the sign of horizontal penetration.
08:E1B5   8  16   BMI $08:E1E8      ; Negative selects the receiver’s left edge.
```

### 08:E1B7

Receiver X at its positive edge.

```asm
; Source    M   X   Instruction       Interpretation
08:E1B7   8  16   LDA $0000,X       ; Horizontal center displacement byte.
08:E1BA   8  16   BIT $11           ; Test receiver-facing bit six through V.
08:E1BC   8  16   BVC $08:E1C1
08:E1BE   8  16   EOR #$FF          ; Negate in byte mode before sign extension.
08:E1C0   8  16   INC A
08:E1C1   8  16   CMP #$00          ; Refresh N from the resulting byte.
08:E1C3   8  16   REP #$20
08:E1C5  16  16   BMI $08:E1CC      ; A negative byte needs high bits set.
08:E1C7  16  16   AND #$00FF        ; Otherwise zero-extend.
08:E1CA  16  16   BRA $08:E1CF
```

### 08:E1CC

Negative X displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:E1CC  16  16   ORA #$FF00        ; Extend the signed low byte to a word.
```

### 08:E1E8

Receiver X at its negative edge.

```asm
; Source    M   X   Instruction       Interpretation
08:E1E8   8  16   LDA $0000,X       ; Horizontal center displacement byte.
08:E1EB   8  16   BIT $11           ; Test receiver-facing bit six through V.
08:E1ED   8  16   BVC $08:E1F2
08:E1EF   8  16   EOR #$FF          ; Negate in byte mode before sign extension.
08:E1F1   8  16   INC A
08:E1F2   8  16   CMP #$00          ; Refresh N from the resulting byte.
08:E1F4   8  16   REP #$20
08:E1F6  16  16   BMI $08:E1FD      ; A negative byte needs high bits set.
08:E1F8  16  16   AND #$00FF        ; Otherwise zero-extend.
08:E1FB  16  16   BRA $08:E200
```

### 08:E1FD

Negative X displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:E1FD  16  16   ORA #$FF00        ; Extend the signed low byte to a word.
```

### 08:E1CF

Right edge minus half the depth.

```asm
; Source    M   X   Instruction       Interpretation
08:E1CF  16  16   CLC
08:E1D0  16  16   ADC $05           ; Add the signed offset to receiver integer X.
08:E1D2  16  16   STA $0008         ; Keep the adjusted center temporarily.
08:E1D5  16  16   LDA $0002,X
08:E1D8  16  16   AND #$00FF        ; Use the low half-width byte.
08:E1DB  16  16   CLC
08:E1DC  16  16   ADC $0008         ; Add it to the center.
08:E1DF  16  16   SEC
08:E1E0  16  16   SBC $0004         ; Move inward by half the horizontal depth.
08:E1E3  16  16   STA $0000         ; Replace the signed penetration word by contact X.
08:E1E6  16  16   BRA $08:E228
```

### 08:E200

Left edge plus half the depth.

```asm
; Source    M   X   Instruction       Interpretation
08:E200  16  16   CLC
08:E201  16  16   ADC $05           ; Adjust receiver X.
08:E203  16  16   PHA               ; Preserve the center across the width read.
08:E204  16  16   LDA $0002,X
08:E207  16  16   AND #$00FF
08:E20A  16  16   STA $0008         ; Save unsigned half-width.
08:E20D  16  16   PLA
08:E20E  16  16   SEC
08:E20F  16  16   SBC $0008         ; Subtract the half-width from the restored center.
08:E212  16  16   CLC
08:E213  16  16   ADC $0004         ; Add half the horizontal depth.
08:E216  16  16   STA $0000         ; Store contact X.
08:E219  16  16   BRA $08:E228
```

### 08:E21B

Horizontal fallback.

```asm
; Source    M   X   Instruction       Interpretation
08:E21B   8  16   REP #$20
08:E21D  16  16   PHY               ; Preserve the weapon descriptor for the vertical axis.
08:E21E  16  16   LDY $0010         ; Use the saved weapon base.
08:E221  16  16   LDA $0005,Y       ; Read the raw weapon integer origin without applying the descriptor offset.
08:E224  16  16   STA $0000
08:E227  16  16   PLY               ; Recover the descriptor.
```

### 08:E228

Vertical gate.

```asm
; Source    M   X   Instruction       Interpretation
08:E228  16  16   SEP #$20          ; Return to byte comparisons.
08:E22A   8  16   LDA $0003,Y
08:E22D   8  16   CMP $0006         ; Compare weapon half-height with depth low byte.
08:E230   8  16   BCC $08:E28F      ; Strictly smaller takes the raw weapon Y.
08:E232   8  16   LSR $0007         ; Halve the word depth.
08:E235   8  16   ROR $0006
08:E238   8  16   LDA $0003         ; Read the sign of vertical penetration.
08:E23B   8  16   BMI $08:E265      ; Negative selects the receiver’s top edge.
```

### 08:E23D

Receiver Y at its bottom edge.

```asm
; Source    M   X   Instruction       Interpretation
08:E23D   8  16   LDA $0001,X       ; Read the vertical offset with no mirror step.
08:E240   8  16   REP #$20
08:E242  16  16   BMI $08:E249      ; Use N from the byte read despite widening A.
08:E244  16  16   AND #$00FF        ; Zero-extend a nonnegative offset.
08:E247  16  16   BRA $08:E24C
```

### 08:E249

Negative Y displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:E249  16  16   ORA #$FF00        ; Sign-extend the offset to a word.
```

### 08:E265

Receiver Y at its top edge.

```asm
; Source    M   X   Instruction       Interpretation
08:E265   8  16   LDA $0001,X       ; Read the vertical offset with no mirror step.
08:E268   8  16   REP #$20
08:E26A  16  16   BMI $08:E271      ; Use N from the byte read despite widening A.
08:E26C  16  16   AND #$00FF        ; Zero-extend a nonnegative offset.
08:E26F  16  16   BRA $08:E274
```

### 08:E271

Negative Y displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:E271  16  16   ORA #$FF00        ; Sign-extend the offset to a word.
```

### 08:E24C

Bottom edge minus half the depth.

```asm
; Source    M   X   Instruction       Interpretation
08:E24C  16  16   CLC
08:E24D  16  16   ADC $08           ; Adjust integer Y.
08:E24F  16  16   STA $0008         ; Keep the adjusted center.
08:E252  16  16   LDA $0003,X
08:E255  16  16   AND #$00FF        ; Mask the half-height.
08:E258  16  16   CLC
08:E259  16  16   ADC $0008         ; Add it to the center.
08:E25C  16  16   SEC
08:E25D  16  16   SBC $0006         ; Subtract half the vertical depth.
08:E260  16  16   STA $0002         ; Store contact Y.
08:E263  16  16   BRA $08:E29A
```

### 08:E274

Top edge plus half the depth.

```asm
; Source    M   X   Instruction       Interpretation
08:E274  16  16   CLC
08:E275  16  16   ADC $08           ; Adjust integer Y.
08:E277  16  16   PHA               ; Preserve the adjusted center.
08:E278  16  16   LDA $0003,X
08:E27B  16  16   AND #$00FF
08:E27E  16  16   STA $0008         ; Keep the unsigned half-height.
08:E281  16  16   PLA
08:E282  16  16   SEC
08:E283  16  16   SBC $0008         ; Subtract it from the restored center.
08:E286  16  16   CLC
08:E287  16  16   ADC $0006         ; Add half the vertical depth.
08:E28A  16  16   STA $0002         ; Store contact Y.
08:E28D  16  16   BRA $08:E29A
```

### 08:E28F

Vertical fallback and common status restoration.

```asm
; Source    M   X   Instruction       Interpretation
08:E28F   8  16   REP #$20
08:E291  16  16   LDY $0010         ; Recover the weapon base. This time Y remains the base.
08:E294  16  16   LDA $0008,Y       ; Read weapon integer Y without its vertical offset.
08:E297  16  16   STA $0002         ; Store the fallback coordinate.
08:E29A  16  16   PLP               ; Every path restores the entry P including M, X and carry.
```

### 08:E29B

Return to $08:DB61.

```asm
; Source    M   X   Instruction       Interpretation
08:E29B   8  16   RTL               ; Long return in the original widths.
```

## Sources

- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-actor-42.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `XSharp.Gameplay.X2/NativeBuster.cs`
- `XSharp.Tests/X2BusterControlTests.cs`
- `tools/parity/test_x2_bank08_objects.py`

## Open questions

- X2BusterControl.ContactPoint agrees with the ordinary charged-impact case. Starting with receiver position 5783 + 123/256, 115 + 227/256 and weapon origin 5812.5, 118 with X offset -3, the actual caller stores 5799 and 118 while preserving the fractional origin. Probe 128 signed combinations of offsets, mirroring, directions and depths one to eight. The strict fallback is independent per axis and equality takes the edge formula.
- The managed axis calculation uses full integers. Two synthetic cases expose width limits. With coincident X=100, half-widths 127 and 128 produce depth $0100. Native byte CMP sees zero and the word shift gives 128, so X=101 rather than the managed origin 100. For mirrored receiver dx=-128 at X=300, the overlap test negates after sign extension but the reconstruction negates before extension. Against a weapon at 443 with half-widths 10 and 5, the native X is 182 instead of the full-width result 438. Test actual descriptor reachability before changing the engine.
- The probe supplies synthetic descriptors in the low WRAM mirror and exercises the original code and caller. These arithmetic boundaries do not demonstrate a gameplay discrepancy for the reviewed projectiles. Missing descriptors or a rejected pair are outside the helper’s admitted-input contract.
