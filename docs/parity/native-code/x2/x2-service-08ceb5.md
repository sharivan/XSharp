# X2 — Side material dispatch and the nonblocking stop result

X2 USA $08:CEB5 distinguishes stopping the three-position side search from asserting a wall flag. With D=0 and X at the actor, it snapshots the integer position and indexes 64 bank-$08 words by twice the low six material bits. Fifty entries return zero. Materials $33..$3F snap the sampled point outside the tile and assert contact. Material $11 moves integer X halfway back toward its saved value and clears the selected contact bit, yet returns success to stop further sampling. The caller at $08:CE4C establishes 16-bit indexes with REP #$30, narrows A at $08:CE55 and branches on the service result after $08:CE7A and $08:CE8E. $08:CD5E establishes D=0 and clears the restore-control word. This is a static ROM review of bank $08 code.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor base in X | +$05 | 2 | Current integer X in pixels. The correction and midpoint preserve the preceding fractional byte. | `08:CEB8`, `08:CF92`, `08:CF94`, `08:CF96`, `08:CF9A`, `08:CFB3`, `08:CFBD`, `08:CFC5` |
| Actor base in X | +$08 | 2 | Integer Y in pixels, snapshotted before dispatch. | `08:CEBC` |
| Actor base in X | +$22 | 2 | Saved integer X used for the midpoint calculation. Separate from the immediate pre-dispatch snapshot. | `08:CFB1` |
| Actor base in X | +$29 | 1 | Signed horizontal probe offset. Its high bit selects the side and the direction of the solid correction. | `08:CED4`, `08:CF86` |
| Actor base in X | +$2B | 1 | Bit 0 for the nonnegative probe side and bit 1 for the negative side. Other bits survive all three outcomes. | `08:CEDF`, `08:CEE1`, `08:CEEB`, `08:CEED`, `08:CEF7`, `08:CEF9` |
| Actor base in X | +$2D | 1 | Raw material from the most recent lateral sample. Includes the attribute bits even when the result is a miss. | `08:CEC0` |
| Actor base in X | +$A7 | 2 | Extra actor word zeroed on a solid response when the byte at $1F2E is nonzero. | `08:CFA3`, `08:CFFC`, `08:CFFE` |
| Direct page $0000 | +$01 | 1 | Sign extension of the solid correction, zero for 17 minus u or $FF for minus u. | `08:CF7F`, `08:CF8A`, `08:CF98` |
| Direct page $0000 | +$06 | 2 | Odd-sum rounding adjustment, either zero or one. | `08:CFBA`, `08:CFC3` |
| Direct page $0000 | +$0C | 1 | One-based sample column within a 16-pixel tile. The lookup computes (sample X & 15) + 1. | `08:CF84`, `08:CF8C` |
| Direct page $0000 | +$10 | 2 | Pre-response integer X, optionally restored by $08:CEA8. | `08:CEBA`, `08:CEE3`, `08:CEEF` |
| Direct page $0000 | +$12 | 2 | Pre-response integer Y, optionally restored by $08:CEA8. | `08:CEBE`, `08:CEE3`, `08:CEEF` |
| Direct page $0000 | +$2C | 2 | Original actor base retained while X holds a scaled index or the midpoint gate word. | `08:CEC2`, `08:CED0`, `08:CF7D`, `08:CFAC` |
| Low WRAM mirror | $1F2E | 2 | The midpoint path tests this word through LDX. Solid and special paths test only the low byte through LDA. The adjacent high byte need not be the same logical field. | `08:CF9C`, `08:CFC9`, `08:CFD6`, `08:CFE2`, `08:CFEF` |
| Low WRAM mirror | $0A56 | 1 | Bit 3 is set by the gated midpoint path. | `08:CFD0` |
| Low WRAM mirror | $09FE | 1 | Conditional input byte written as $02 by material $3E or $7F by $3F before the optional long call. | `08:CFDD`, `08:CFE9` |
| Low WRAM mirror | $1F2D | 1 | Conditional copy of bit 6 from $09E9 in its original bit position. | `08:CFF4`, `08:CFF7`, `08:CFF9` |
| Low WRAM mirror | $0A62 | 1 | Nonzero suppresses the long call for special materials. | `08:D000`, `08:D003` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:CEB6` | `6F CB` | `08` | `08:CB6F` | `08:CEB5` | Signed-offset material lookup returning the unmasked byte. |
| `08:CEE4` | `A8 CE` | `08` | `08:CEA8` | `08:CEE3` | Conditional rollback for positive and negative outcomes. |
| `08:CEF0` | `A8 CE` | `08` | `08:CEA8` | `08:CEEF` | Conditional rollback for a miss. |
| `08:CFED` | `7D CF` | `08` | `08:CF7D` | `08:CFEC` | Shared solid correction for materials $3E and $3F. |
| `08:D006` | `E4 DB 08` | encoded | `08:DBE4` | `08:D005` | Long call enabled by $1F2E nonzero and $0A62 zero. |
| `08:CEFD` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $00. Miss, return zero. |
| `08:CEFF` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $01. Miss, return zero. |
| `08:CF01` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $02. Miss, return zero. |
| `08:CF03` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $03. Miss, return zero. |
| `08:CF05` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $04. Miss, return zero. |
| `08:CF07` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $05. Miss, return zero. |
| `08:CF09` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $06. Miss, return zero. |
| `08:CF0B` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $07. Miss, return zero. |
| `08:CF0D` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $08. Miss, return zero. |
| `08:CF0F` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $09. Miss, return zero. |
| `08:CF11` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $0A. Miss, return zero. |
| `08:CF13` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $0B. Miss, return zero. |
| `08:CF15` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $0C. Miss, return zero. |
| `08:CF17` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $0D. Miss, return zero. |
| `08:CF19` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $0E. Miss, return zero. |
| `08:CF1B` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $0F. Miss, return zero. |
| `08:CF1D` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $10. Miss, return zero. |
| `08:CF1F` | `AA CF` | `08` | `08:CFAA` | `08:CECC` | Material $11. Midpoint, clear contact and stop. |
| `08:CF21` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $12. Miss, return zero. |
| `08:CF23` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $13. Miss, return zero. |
| `08:CF25` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $14. Miss, return zero. |
| `08:CF27` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $15. Miss, return zero. |
| `08:CF29` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $16. Miss, return zero. |
| `08:CF2B` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $17. Miss, return zero. |
| `08:CF2D` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $18. Miss, return zero. |
| `08:CF2F` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $19. Miss, return zero. |
| `08:CF31` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $1A. Miss, return zero. |
| `08:CF33` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $1B. Miss, return zero. |
| `08:CF35` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $1C. Miss, return zero. |
| `08:CF37` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $1D. Miss, return zero. |
| `08:CF39` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $1E. Miss, return zero. |
| `08:CF3B` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $1F. Miss, return zero. |
| `08:CF3D` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $20. Miss, return zero. |
| `08:CF3F` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $21. Miss, return zero. |
| `08:CF41` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $22. Miss, return zero. |
| `08:CF43` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $23. Miss, return zero. |
| `08:CF45` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $24. Miss, return zero. |
| `08:CF47` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $25. Miss, return zero. |
| `08:CF49` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $26. Miss, return zero. |
| `08:CF4B` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $27. Miss, return zero. |
| `08:CF4D` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $28. Miss, return zero. |
| `08:CF4F` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $29. Miss, return zero. |
| `08:CF51` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $2A. Miss, return zero. |
| `08:CF53` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $2B. Miss, return zero. |
| `08:CF55` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $2C. Miss, return zero. |
| `08:CF57` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $2D. Miss, return zero. |
| `08:CF59` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $2E. Miss, return zero. |
| `08:CF5B` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $2F. Miss, return zero. |
| `08:CF5D` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $30. Miss, return zero. |
| `08:CF5F` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $31. Miss, return zero. |
| `08:CF61` | `51 D3` | `08` | `08:D351` | `08:CECC` | Material $32. Miss, return zero. |
| `08:CF63` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Material $33. Solid side correction. |
| `08:CF65` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Material $34. Solid side correction. |
| `08:CF67` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Material $35. Solid side correction. |
| `08:CF69` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Material $36. Solid side correction. |
| `08:CF6B` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Material $37. Solid side correction. |
| `08:CF6D` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Material $38. Solid side correction. |
| `08:CF6F` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Material $39. Solid side correction. |
| `08:CF71` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Material $3A. Solid side correction. |
| `08:CF73` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Material $3B. Solid side correction. |
| `08:CF75` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Material $3C. Solid side correction. |
| `08:CF77` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Material $3D. Solid side correction. |
| `08:CF79` | `D6 CF` | `08` | `08:CFD6` | `08:CECC` | Material $3E. Conditional $02 and solid correction. |
| `08:CF7B` | `E2 CF` | `08` | `08:CFE2` | `08:CECC` | Material $3F. Conditional $7F and solid correction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:CEB5

Read the sample, dispatch by material and select the side bit.

```asm
; Source    M   X   Instruction       Interpretation
08:CEB5   8  16   JSR $CB6F         ; Read material through the signed actor offsets. $08:CBC9..CBCC restores P, X and D, retaining the byte in A.
08:CEB8   8  16   LDY $05,X
08:CEBA   8  16   STY $10           ; Save the integer X word after the lookup has finished using its long pointer.
08:CEBC   8  16   LDY $08,X
08:CEBE   8  16   STY $12           ; Save integer Y in the next word.
08:CEC0   8  16   STA $2D,X         ; Record the complete material, including attribute bits 6 and 7.
08:CEC2   8  16   STX $2C           ; Save the actor base before repurposing X.
08:CEC4   8  16   AND #$3F          ; Use only material bits 0..5 for the lateral response.
08:CEC6   8  16   ASL A             ; Double for two-byte entries. The largest byte offset is $7E.
08:CEC7   8  16   XBA               ; Park the scaled index in the hidden high byte of A.
08:CEC8   8  16   LDA #$00
08:CECA   8  16   XBA               ; Swap back with high byte zero for the 16-bit transfer.
08:CECB   8  16   TAX
08:CECC   8  16   JSR ($CEFD,X)     ; Call one of 64 absolute words in the program bank. Offsets $00..$7E are even.
08:CECF   8  16   PHP               ; Save the response flags before restoring X and testing the side.
08:CED0   8  16   LDX $2C           ; Reload the 16-bit actor base, including after the midpoint handler repurposed X.
08:CED2   8  16   LDA #$01          ; Default to bit 0 for nonnegative offsets.
08:CED4   8  16   BIT $29,X
08:CED6   8  16   BPL $08:CEDA      ; BIT uses bit 7 of actor +$29 for the side, irrespective of the sign of the original movement.
08:CED8   8  16   LDA #$02          ; Negative sample offset selects bit 1.
08:CEDA   8  16   PLP               ; Restore response Z and N. The side mask stays in A. The five destinations all return with M=8 and X=16.
```

### 08:CEDB

Classify the handler result and finish the search.

```asm
; Source    M   X   Instruction       Interpretation
08:CEDB   8  16   BEQ $08:CEE9      ; Zero clears this side and allows another sample.
08:CEDD   8  16   BMI $08:CEF5      ; A negative result clears this side but still terminates sampling.
08:CEDF   8  16   ORA $2B,X         ; A positive result merges the selected side with any existing flags.
08:CEE1   8  16   STA $2B,X         ; Assert the selected contact bit.
08:CEE3   8  16   JSR $CEA8         ; Optionally restore both saved coordinates if scratch $14 is nonzero. This helper preserves widths.
08:CEE6   8  16   LDA #$01          ; Return one with Z clear so the caller stops.
08:CEE8   8  16   RTS
```

### 08:CEE9

Clear a missed side and allow another probe.

```asm
; Source    M   X   Instruction       Interpretation
08:CEE9   8  16   EOR #$FF          ; Invert just the selected mask.
08:CEEB   8  16   AND $2B,X
08:CEED   8  16   STA $2B,X         ; Clear the current side and preserve every other contact bit.
08:CEEF   8  16   JSR $CEA8         ; Run the same conditional coordinate restore.
08:CEF2   8  16   LDA #$00          ; Return zero with Z set, permitting the next sample when available.
08:CEF4   8  16   RTS
```

### 08:CEF5

Handle a negative response without setting a blocking contact.

```asm
; Source    M   X   Instruction       Interpretation
08:CEF5   8  16   EOR #$FF          ; Invert the side mask for the $11 midpoint result.
08:CEF7   8  16   AND $2B,X
08:CEF9   8  16   STA $2B,X         ; Remove the selected wall bit.
08:CEFB   8  16   BRA $08:CEE3      ; Join the success exit after the positive path's flag store.
```

### 08:CF7D

Separate the actor from a solid tile by an integer pixel correction.

```asm
; Source    M   X   Instruction       Interpretation
08:CF7D   8  16   LDX $2C           ; Recover the actor base from scratch.
08:CF7F   8  16   STZ $01           ; Start with a zero high byte for positive correction.
08:CF81   8  16   LDA #$11
08:CF83   8  16   SEC
08:CF84   8  16   SBC $0C           ; For one-based tile column u, compute 17 minus u.
08:CF86   8  16   BIT $29,X
08:CF88   8  16   BMI $08:CF91      ; Negative probe offset uses this rightward correction. The sampled point lands at tile start plus 16.
08:CF8A   8  16   DEC $01           ; Use $FF as the high byte of a leftward correction.
08:CF8C   8  16   LDA $0C           ; Read the same one-based column u, ranging from 1 to 16.
08:CF8E   8  16   EOR #$FF
08:CF90   8  16   INC A             ; Complete the low byte of minus u. The sampled point lands at tile start minus one.
08:CF91   8  16   CLC
08:CF92   8  16   ADC $05,X
08:CF94   8  16   STA $05,X         ; Store corrected integer X low byte, preserving the preceding fraction.
08:CF96   8  16   LDA $06,X
08:CF98   8  16   ADC $01           ; Propagate carry into the high byte with the selected sign extension.
08:CF9A   8  16   STA $06,X         ; Complete the 16-bit integer update.
08:CF9C   8  16   LDA $1F2E
08:CF9F   8  16   BEQ $08:CFA7      ; When the byte at $1F2E is zero, leave the extra actor word unchanged.
08:CFA1   8  16   REP #$20
08:CFA3  16  16   STZ $A7,X         ; A now spans two bytes. Clear actor +$A7..+$A8.
08:CFA5  16  16   SEP #$20          ; Restore an 8-bit accumulator.
08:CFA7   8  16   LDA #$01          ; Positive result sets the wall flag and stops the search.
08:CFA9   8  16   RTS
```

### 08:CFAA

Material $11 moves halfway toward saved X and reports a negative result.

```asm
; Source    M   X   Instruction       Interpretation
08:CFAA   8  16   REP #$20          ; Use 16-bit coordinate arithmetic with the already wide index registers.
08:CFAC  16  16   LDX $2C           ; Recover the actor base.
08:CFAE  16  16   LDY #$0001        ; Prepare to round upward.
08:CFB1  16  16   LDA $22,X
08:CFB3  16  16   CMP $05,X
08:CFB5  16  16   BCS $08:CFBA      ; Keep one when saved X is unsigned greater than or equal to current X.
08:CFB7  16  16   LDY #$0000        ; Otherwise round downward.
08:CFBA  16  16   STY $06           ; Store the selected zero or one as a word.
08:CFBC  16  16   CLC
08:CFBD  16  16   ADC $05,X         ; Add the integer positions modulo 65536. Carry out does not enter LSR.
08:CFBF  16  16   LSR A             ; Divide the wrapped sum by two and put its parity in carry.
08:CFC0  16  16   BCC $08:CFC5      ; Even sums need no adjustment.
08:CFC2  16  16   CLC
08:CFC3  16  16   ADC $06           ; For an odd sum, add one only when saved X is the larger coordinate.
08:CFC5  16  16   STA $05,X         ; Write the midpoint rounded toward saved X for nonwrapping coordinates.
08:CFC7  16  16   SEP #$20          ; Restore M=8 before setting flags.
08:CFC9   8  16   LDX $1F2E         ; The 16-bit LDX tests both $1F2E and $1F2F, unlike the byte tests in the solid paths.
08:CFCC   8  16   BEQ $08:CFD3      ; Skip the flag write only when both bytes are zero.
08:CFCE   8  16   LDA #$08
08:CFD0   8  16   TSB $0A56         ; Set bit 3 in $0A56 without disturbing other bits.
08:CFD3   8  16   LDA #$FF          ; Return $FF with N set. The caller clears the side bit and stops.
08:CFD5   8  16   RTS
```

### 08:CFD6

Material $3E selects the smaller conditional value.

```asm
; Source    M   X   Instruction       Interpretation
08:CFD6   8  16   LDA $1F2E
08:CFD9   8  16   BEQ $08:CFEC      ; Skip the write when the low byte of $1F2E is zero.
08:CFDB   8  16   LDA #$02
08:CFDD   8  16   STA $09FE         ; Write $02 to $09FE.
08:CFE0   8  16   BRA $08:CFEC      ; Join the shared solid response without passing through $3F.
```

### 08:CFE2

Material $3F selects the larger conditional value.

```asm
; Source    M   X   Instruction       Interpretation
08:CFE2   8  16   LDA $1F2E
08:CFE5   8  16   BEQ $08:CFEC      ; Skip the write on a zero gate.
08:CFE7   8  16   LDA #$7F
08:CFE9   8  16   STA $09FE         ; Write $7F to $09FE, then enter the same solid response.
```

### 08:CFEC

Separate the actor and conditionally invoke the bank-$08 service.

```asm
; Source    M   X   Instruction       Interpretation
08:CFEC   8  16   JSR $CF7D         ; Apply the ordinary side correction first. X again holds the actor and M=8.
08:CFEF   8  16   LDA $1F2E
08:CFF2   8  16   BEQ $08:D00B      ; The zero-gate path returns positive after correction.
08:CFF4   8  16   LDA $09E9
08:CFF7   8  16   AND #$40          ; Retain only bit 6 of $09E9.
08:CFF9   8  16   STA $1F2D         ; Write $00 or $40 to $1F2D.
08:CFFC   8  16   STZ $A7,X         ; Clear the first byte of actor +$A7 again.
08:CFFE   8  16   STZ $A8,X         ; Clear its high byte.
08:D000   8  16   LDA $0A62
08:D003   8  16   BNE $08:D00B      ; Nonzero $0A62 inhibits the long call without undoing the correction.
08:D005   8  16   JSL $08DBE4       ; Call the second entry at $08:DBE4. It saves P before SEP #$30 and restores P at $08:DC2D or $08:DC3A before RTL.
```

### 08:D009

Return a solid response for either special material.

```asm
; Source    M   X   Instruction       Interpretation
08:D009   8  16   REP #$10          ; Reassert 16-bit indexes on return from the long call.
08:D00B   8  16   LDA #$01          ; All paths through $3E and $3F return positive, including skipped calls.
08:D00D   8  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `docs/parity/x2-spin-wheel/README.md`
- `XSharp/Engine/Entities/Weapons/X2SpinWheelWeapon.cs`
- `XSharp.Tests/SpinWheelSlopeIntegrationTests.cs`

## Open questions

- The reviewed Spin Wheel adapter reports a combined wall boolean from BlockedLeft or BlockedRight and obtains floor material separately. That interface alone does not show how material $11 or the high-byte-only gate behaves. It does not establish a gameplay discrepancy.
- A targeted comparison could contrast $11 against $33 for saved/current X pairs 100/103 and 103/100. With restore disabled, $11 should write 101 and 102 respectively, clear the side bit and stop. Check $1F2E..$1F2F equal to $0100 to distinguish the word test from the byte test.
- This review covers the call conditions and restoration of processor widths at $08:DBE4. It does not establish all downstream effects, ownership of the $1F2E gate or the meaning of actor +$A7. The three samples and the zero-return handler are in the earlier terrain review. No new runtime capture was made.
