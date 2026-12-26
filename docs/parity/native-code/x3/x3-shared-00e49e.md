# X3 — Controller bindings, mapped held controls and fresh presses

X3 USA revision 00, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All three bank-$00 JSR sites reach $E49E. It saves the previous mapped word, repacks the current JOY1 sample through six configurable masks, then computes current AND NOT previous. This updates player +$36, +$38 and +$3A at base $09D8. The raw NMI edge word has a different clock. An update skipped by $1F24 leaves the mapped history untouched here. The first admitted update can therefore see a held button as fresh even when the raw edge has already passed. XSharp Player.PushKeys shifts its action history on accepted calls and PressedStart uses the same rising-edge predicate. Match update admission and logical actions before comparing these histories.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page $0000 | +$00 | 1 | Temporary low staging byte for the next-weapon and previous-weapon matches. Dash is inserted in A. | `00:E4DB`, `00:E4EE`, `00:E4FF`, `00:E501`, `00:E512`, `00:E514` |
| Direct page $0000 | +$01 | 1 | Temporary high staging byte for Start and Shot. Jump is inserted in A. The editor reuses this location for its one-bit candidate. | `00:E4DD`, `00:E527`, `00:E529`, `00:E53A`, `00:E54B`, `00:EB31` |
| Direct page $0000 | +$02 | 1 | Physical controls in decreasing bit order are B, Y, A, X, L, R, Select and Start. D-pad bits bypass this mask. | `00:E4AE`, `00:E4B4`, `00:E4BE`, `00:E4E8`, `00:E545` |
| Direct page $0000 | +$A8 | 2 | Filtered current JOY1 in SNES bit order. The upper byte low nibble is Right, Left, Down and Up in increasing bit order. | `08:85FF`, `00:E4A8`, `00:E4B0`, `00:E4B6`, `00:E4C0` |
| Direct page $0000 | +$AA | 2 | Previous accepted or zeroed JOY1 sample retained when the poll gate is active. | `08:85F1`, `08:8602` |
| Direct page $0000 | +$AC | 2 | Raw rising edges calculated in the poll. The editor reads this word. Gameplay computes separate edges after binding lookup. | `08:8606`, `00:EAE4`, `00:EAEC`, `00:EAF2` |
| Low WRAM | $0A0E | 2 | Player +$36. Mapped held low bits $80 Dash, $20 previous weapon, $10 next weapon. High bits $80 Jump, $40 Shot, $10 Start and $0F directions. Unused bits are cleared. | `00:E4A0`, `00:E4C4`, `00:E515`, `00:E54E`, `04:AFF5`, `00:9C6F` |
| Low WRAM | $0A10 | 2 | Player +$38. Held word from the last mapper invocation, saved before the direction-byte replacement. | `00:E4A3`, `00:E4CC`, `00:9C72` |
| Low WRAM | $0A12 | 2 | Player +$3A. Mapped rising edges in the same bit positions. Cleared with the two held words on the zero-HP route. | `00:E4D5`, `00:9C75`, `04:A999`, `04:AFEF`, `04:8305`, `04:8313`, `00:A323` |
| Low WRAM | $1F24 | 1 | Nonzero skips the normal gameplay conversion call. The two scripted call sites do not locally test this byte. | `00:9C40`, `00:9C43`, `00:9C86`, `00:9C8E`, `00:A342` |
| Low WRAM | $1F63 | 1 | Raw sampling gate. Although read as a word by the interrupt, only this low byte controls the skip. | `08:85E7`, `08:85EA`, `08:85ED` |
| Low WRAM | $1F37 | 1 | Pending transition route inspected after the optional conversion and written by pause admission. | `00:9C48`, `00:9C4B`, `00:9C9A`, `00:A33F` |
| WRAM bank $7E | $FFC0 | 1 | Shot, default $40 for Y, maps to $4000. | `00:E52B`, `00:E536`, `00:E53A`, `04:8307` |
| WRAM bank $7E | $FFC1 | 1 | Jump, default $80 for B, maps to $8000. | `00:E53C`, `00:E547`, `00:E54D`, `04:8315` |
| WRAM bank $7E | $FFC2 | 1 | Dash, default $20 for A, maps to $0080. | `00:E503`, `00:E50E`, `00:E514`, `04:A99B` |
| WRAM bank $7E | $FFC3 | 1 | Previous weapon, default $08 for L, maps to $0020. | `00:E4F0`, `00:E4FB`, `00:E4FF`, `04:AFFF` |
| WRAM bank $7E | $FFC4 | 1 | Next weapon, default $04 for R, maps to $0010. | `00:E4DF`, `00:E4EA`, `00:E4EE`, `04:B02D` |
| WRAM bank $7E | $FFC5 | 1 | Start, default $01 for Start, maps to $1000. | `00:E518`, `00:E523`, `00:E527`, `00:A326` |
| WRAM bank $7E | $FF80 | 1 | Selected row index for the binding editor. The conflict search checks six rows in descending order. | `00:EB06`, `00:EB55`, `00:EB63`, `00:EB6A` |
| ROM bank $06 | $E0E3 | 27 | Settings defaults copied in reverse offset order. The first six entries supply action masks at stride one. | `00:82FA`, `00:82FC`, `00:8300` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:82FD` | `E3 E0 06` | encoded | `06:E0E3` | `00:82FC` | Long indexed operand includes the bank of the settings defaults. |
| `00:E4C8` | `DB E4` | `00` | `00:E4DB` | `00:E4C7` | Pack the six held actions. No call to this inner helper alone updates the history. |
| `08:803B` | `DC 25` | `7E` | `7E:25DC` | `08:803A` | The short call at $7E:203A reaches $7E:25DC, copied from ROM $08:85DC. It returns M16/X16. |
| `00:EB6F` | `E0 EB` | `00` | `00:EBE0` | `00:EB6E` | Refresh the options display. |
| `00:EB72` | `62 81` | `00` | `00:8162` | `00:EB71` | Yield to the scheduler. |
| `00:EB75` | `2F EA` | `00` | `00:EA2F` | `00:EB74` | Return to the options loop. |
| `00:9C3E` | `99 9C` | `00` | `00:9C99` | `00:9C3D` | Otherwise return through $9C99 before testing $1F24. |
| `00:9C46` | `9E E4` | `00` | `00:E49E` | `00:9C45` | Refresh mapped controls and edges, with no caller branch on their flags. |
| `00:9C4E` | `35 BE 04` | encoded | `04:BE35` | `00:9C4D` | Advance the random generator. |
| `00:9C52` | `57 D9` | `00` | `00:D957` | `00:9C51` | Run the scene and object pass. |
| `00:9C55` | `3A DE` | `00` | `00:DE3A` | `00:9C54` | Run the follow-up service. |
| `00:9C58` | `FA A2` | `00` | `00:A2FA` | `00:9C57` | Test the mapped Start edge and other pause conditions. |
| `00:9C5B` | `59 DD` | `00` | `00:DD59` | `00:9C5A` | Finish the shared update. |
| `00:9CDC` | `CE C5` | `00` | `00:C5CE` | `00:9CDB` | Tail-call the pause handler. The mapper has already run unless inhibited. |
| `00:9ECE` | `9E E4` | `00` | `00:E49E` | `00:9ECD` | Read held controls and recompute fresh edges. |
| `00:9ED9` | `57 D9` | `00` | `00:D957` | `00:9ED8` | Run the scene pass. |
| `00:9EDC` | `59 DD` | `00` | `00:DD59` | `00:9EDB` | Update common state. |
| `00:9EE6` | `61 85` | `00` | `00:8561` | `00:9EE5` | Start cleanup. |
| `00:9EE9` | `41 86` | `00` | `00:8641` | `00:9EE8` | Complete the transition. |
| `00:9EEF` | `2B A5` | `00` | `00:A52B` | `00:9EEE` | Reset the scene. |
| `00:9EF2` | `EE EE` | `00` | `00:EEEE` | `00:9EF1` | Run the next setup service. |
| `00:A148` | `9E E4` | `00` | `00:E49E` | `00:A147` | Refresh both held and fresh controls. |
| `00:A153` | `57 D9` | `00` | `00:D957` | `00:A152` | Run the scene pass. |
| `00:A156` | `59 DD` | `00` | `00:DD59` | `00:A155` | Complete the update. |
| `00:A161` | `61 85` | `00` | `00:8561` | `00:A160` | Start cleanup. |
| `00:A164` | `41 86` | `00` | `00:8641` | `00:A163` | Complete the transition. |
| `00:A176` | `85 9A` | `00` | `00:9A85` | `00:A175` | Resume stage setup. |
| `00:A33B` | `79 85` | `00` | `00:8579` | `00:A33A` | Invoke transition setup with $F1. |
| `00:A346` | `70 A3` | `00` | `00:A370` | `00:A345` | Prepare the pause state. |
| `00:A349` | `59 DD` | `00` | `00:DD59` | `00:A348` | Complete the update. |
| `00:A34E` | `79 85` | `00` | `00:8579` | `00:A34D` | Reapply the transition service. |
| `00:A355` | `47 86` | `00` | `00:8647` | `00:A354` | Run the transition. |
| `00:A358` | `62 81` | `00` | `00:8162` | `00:A357` | Yield while $0040 is nonzero. |
| `00:A36A` | `55 85` | `00` | `00:8555` | `00:A369` | Invoke the final preparation service. |
| `00:A36D` | `BC C5` | `00` | `00:C5BC` | `00:A36C` | Enter the pause handler. |
| `04:8311` | `07 A4` | `04` | `04:A407` | `04:8310` | Run the shot handler. |
| `04:831A` | `88 C9 04` | encoded | `04:C988` | `04:8319` | Try the jump transition. |
| `04:8320` | `FE A6` | `04` | `04:A6FE` | `04:831F` | Continue on its clear-carry route. |
| `04:B004` | `A5 B0` | `04` | `04:B0A5` | `04:B003` | Prepare to leave the current selection. |
| `04:B022` | `A5 B0` | `04` | `04:B0A5` | `04:B021` | Prepare the old selection. |
| `04:B032` | `A5 B0` | `04` | `04:B0A5` | `04:B031` | Prepare the old selection. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:E49E

Bank-zero task entry. The listed callers use 8-bit registers and D zero.

```asm
; Source    M   X   Instruction       Interpretation
00:E49E   8   8   REP #$20          ; Widen only A to copy both bytes at once.
00:E4A0  16   8   LDA $0A0E         ; Read the last mapped held word, before changing either byte.
00:E4A3  16   8   STA $0A10         ; Snapshot it at $0A10.
00:E4A6  16   8   SEP #$30          ; Force both register widths to eight. No status restoration occurs on exit.
```

### 00:E4A8

Repack eight physical buttons into a one-byte scratch mask, leaving directions separate.

```asm
; Source    M   X   Instruction       Interpretation
00:E4A8   8   8   LDA $A8           ; Read current JOY1 low, not its NMI edge byte.
00:E4AA   8   8   LSR A
00:E4AB   8   8   LSR A
00:E4AC   8   8   AND #$3C          ; After two right shifts, keep A, X, L and R as $20, $10, $08 and $04.
00:E4AE   8   8   STA $02           ; Start scratch without old bits.
00:E4B0   8   8   LDA $A9
00:E4B2   8   8   AND #$C0          ; B and Y keep positions $80 and $40.
00:E4B4   8   8   TSB $02           ; OR those bits into the scratch byte.
00:E4B6   8   8   LDA $A9
00:E4B8   8   8   LSR A
00:E4B9   8   8   LSR A
00:E4BA   8   8   LSR A
00:E4BB   8   8   LSR A
00:E4BC   8   8   AND #$03          ; After four shifts, Select and Start occupy $02 and $01.
00:E4BE   8   8   TSB $02           ; Finish the compact byte.
00:E4C0   8   8   LDA $A9
00:E4C2   8   8   AND #$0F          ; Keep only Right, Left, Down and Up at $01, $02, $04 and $08.
00:E4C4   8   8   STA $0A0F         ; Replace the whole high byte before merging the bound actions.
00:E4C7   8   8   JSR $E4DB         ; Pack the six held actions. No call to this inner helper alone updates the history.
```

### 00:E4CA

Compute fresh mapped edges after binding resolution.

```asm
; Source    M   X   Instruction       Interpretation
00:E4CA   8   8   REP #$20
00:E4CC  16   8   LDA $0A10         ; Read the saved prior word in 16-bit mode.
00:E4CF  16   8   EOR #$FFFF        ; Invert all sixteen bits.
00:E4D2  16   8   AND $0A0E         ; Keep only newly set mapped controls. This sets N from bit 15 and Z from the entire result.
00:E4D5  16   8   STA $0A12         ; Publish edges separately from the current and previous words.
00:E4D8  16   8   SEP #$20          ; Return to byte A without changing the prior N and Z.
00:E4DA   8   8   RTS               ; A low contains the low edge byte. X and Y are untouched for byte callers. Carry remains clear from the final ROR.
```

### 00:E4DB

Begin low-byte packing with the next-weapon binding at $7E:FFC4.

```asm
; Source    M   X   Instruction       Interpretation
00:E4DB   8   8   STZ $00           ; Clear the low staging byte.
00:E4DD   8   8   STZ $01           ; Clear the high staging byte.
00:E4DF   8   8   LDA $7EFFC4       ; Read the binding itself.
00:E4E3   8   8   BNE $00:E4E8      ; A nonzero mask needs the compare path.
00:E4E5   8   8   CLC               ; A zero binding is disabled. Clear carry explicitly so an empty mask never matches.
00:E4E6   8   8   BRA $00:E4EE      ; Join the rotation with carry clear.
```

### 00:E4E8

Require every configured bit, then start the previous-weapon binding.

```asm
; Source    M   X   Instruction       Interpretation
00:E4E8   8   8   AND $02           ; Intersect mask and compact current input.
00:E4EA   8   8   CMP $7EFFC4       ; The subset cannot exceed its mask. Carry is set exactly on equality for a stable mask.
00:E4EE   8   8   ROR $00           ; Insert the $FFC4 match at bit 7 of +$00.
00:E4F0   8   8   LDA $7EFFC3       ; Read the $FFC3 binding.
00:E4F4   8   8   BNE $00:E4F9      ; Compare only a nonzero mask.
00:E4F6   8   8   CLC
00:E4F7   8   8   BRA $00:E4FF      ; Zero requests a clear bit at the merge.
```

### 00:E4F9

Pack the previous-weapon result, leave a gap and inspect Dash.

```asm
; Source    M   X   Instruction       Interpretation
00:E4F9   8   8   AND $02
00:E4FB   8   8   CMP $7EFFC3       ; Require the complete $FFC3 mask.
00:E4FF   8   8   ROR $00           ; Insert its carry over the first result.
00:E501   8   8   LSR $00           ; An extra right shift leaves final low bit 6 vacant.
00:E503   8   8   LDA $7EFFC2       ; Load the Dash binding.
00:E507   8   8   BNE $00:E50C      ; Nonzero goes to the all-bits test.
00:E509   8   8   CLC
00:E50A   8   8   BRA $00:E512      ; The zero path leaves carry clear through the following load.
```

### 00:E50C

Write the low action byte, then start the Start binding.

```asm
; Source    M   X   Instruction       Interpretation
00:E50C   8   8   AND $02
00:E50E   8   8   CMP $7EFFC2       ; Carry reports the Dash mask match.
00:E512   8   8   LDA $00           ; LDA preserves carry.
00:E514   8   8   ROR A             ; Insert Dash at bit 7 and move the switches to bits 5 and 4.
00:E515   8   8   STA $0A0E         ; Replace low byte $0A0E, including zeros in every unused position.
00:E518   8   8   LDA $7EFFC5       ; Read the Start binding.
00:E51C   8   8   BNE $00:E521      ; Compare a nonzero binding.
00:E51E   8   8   CLC
00:E51F   8   8   BRA $00:E527      ; Zero merges without activating Start.
```

### 00:E521

Pack Start with one vacant bit before the Shot result.

```asm
; Source    M   X   Instruction       Interpretation
00:E521   8   8   AND $02
00:E523   8   8   CMP $7EFFC5       ; Require every $FFC5 bit.
00:E527   8   8   ROR $01           ; Insert Start into +$01.
00:E529   8   8   LSR $01           ; This extra shift leaves final high bit 5 unused.
00:E52B   8   8   LDA $7EFFC0       ; Read the Shot binding.
00:E52F   8   8   BNE $00:E534      ; Compare a nonzero binding.
00:E531   8   8   CLC
00:E532   8   8   BRA $00:E53A      ; Skip the comparison for a disabled Shot button.
```

### 00:E534

Pack Shot and check the Jump binding.

```asm
; Source    M   X   Instruction       Interpretation
00:E534   8   8   AND $02
00:E536   8   8   CMP $7EFFC0       ; Require every $FFC0 bit.
00:E53A   8   8   ROR $01           ; Insert the Shot result above Start.
00:E53C   8   8   LDA $7EFFC1       ; Read the last mask, Jump.
00:E540   8   8   BNE $00:E545      ; Compare only a nonzero mask.
00:E542   8   8   CLC
00:E543   8   8   BRA $00:E54B      ; A disabled Jump button supplies carry clear.
```

### 00:E545

Merge Jump, Shot and Start over the existing direction nibble.

```asm
; Source    M   X   Instruction       Interpretation
00:E545   8   8   AND $02
00:E547   8   8   CMP $7EFFC1       ; Carry reports the Jump mask match.
00:E54B   8   8   LDA $01           ; Reload the staged high bits without changing carry.
00:E54D   8   8   ROR A             ; Jump becomes bit 7, Shot bit 6 and Start bit 4. The old bit zero was clear, so C=0.
00:E54E   8   8   TSB $0A0F         ; OR the action bits into $0A0F. For the normal direction-only input the overlap is zero and TSB sets Z.
00:E551   8   8   RTS               ; M8/X8 and C clear. The outer caller recomputes N and Z from the full edge word.
```

### 08:8032

NMI poll call from the relocated interrupt routine at $7E:2032.

Executed from `7E:2032` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8032  7E:2032   8   8   LDA #$FF          ; Signal a pending task update.
08:8034  7E:2034   8   8   STA $09CE
08:8037  7E:2037   8   8   STZ $09D0         ; Clear the inhibit byte before the poll.
08:803A  7E:203A   8   8   JSR $25DC         ; The short call at $7E:203A reaches $7E:25DC, copied from ROM $08:85DC. It returns M16/X16.
```

### 08:803D

The interrupt restores saved state after the 16-bit poll.

Executed from `7E:203D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:803D  7E:203D  16  16   PLB               ; Restore DBR.
08:803E  7E:203E  16  16   PLD               ; Restore the interrupted direct page.
08:803F  7E:203F  16  16   PLY
08:8040  7E:2040  16  16   PLX
08:8041  7E:2041  16  16   PLA               ; Pull the word accumulator.
08:8042  7E:2042  16  16   RTI               ; RTI restores the interrupted status.
```

### 08:85DC

Source of the WRAM pad poll, executed at $7E:25DC.

Executed from `7E:25DC` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:85DC  7E:25DC   8   8   LDA $4212         ; Read automatic controller status.
08:85DF  7E:25DF   8   8   LSR A
08:85E0  7E:25E0   8   8   BCS $08:85DC      ; Bit zero remains set while busy.
08:85E2  7E:25E2   8   8   REP #$30          ; Switch both register classes to word width.
```

### 08:85E4

Produce the raw player-one sample and edges. The separate player-two path runs even if player one is held.

Executed from `7E:25E4` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:85E4  7E:25E4  16  16   LDA $4218         ; This first JOY1 read is superseded.
08:85E7  7E:25E7  16  16   LDA $1F63
08:85EA  7E:25EA  16  16   AND #$00FF        ; Only the low byte of the gate is tested.
08:85ED  7E:25ED  16  16   BNE $08:8608      ; Skip all player-one sample and history writes when $1F63 is nonzero.
08:85EF  7E:25EF  16  16   LDA $A8
08:85F1  7E:25F1  16  16   STA $AA           ; Store the prior filtered JOY1 word.
08:85F3  7E:25F3  16  16   LDA $4218         ; Read the sample used below.
08:85F6  7E:25F6  16  16   TAX
08:85F7  7E:25F7  16  16   AND #$000F
08:85FA  7E:25FA  16  16   BEQ $08:85FF      ; Accept only when the device nibble is zero.
08:85FC  7E:25FC  16  16   LDX #$0000        ; Otherwise replace the entire current word with zero.
08:85FF  7E:25FF  16  16   STX $A8           ; Publish current raw input to $A8.
08:8601  7E:2601  16  16   TXA
08:8602  7E:2602  16  16   EOR $AA
08:8604  7E:2604  16  16   AND $A8
08:8606  7E:2606  16  16   STA $AC           ; Publish raw edges to $AC. The gameplay mapper reads $A8 rather than $AC.
08:8608  7E:2608  16  16   LDA $AE           ; Player two uses a separate word set.
08:860A  7E:260A  16  16   STA $B0
08:860C  7E:260C  16  16   LDA $421A
08:860F  7E:260F  16  16   TAX
08:8610  7E:2610  16  16   AND #$000F
08:8613  7E:2613  16  16   BEQ $08:8618
08:8615  7E:2615  16  16   LDX #$0000
08:8618  7E:2618  16  16   STX $AE
08:861A  7E:261A  16  16   TXA
08:861B  7E:261B  16  16   EOR $B0
08:861D  7E:261D  16  16   AND $AE
08:861F  7E:261F  16  16   STA $B2           ; Write player-two edges.
08:8621  7E:2621  16  16   RTS               ; Return to the NMI register pulls in word mode.
```

### 00:82B4

Startup checks the six binding bytes before choosing whether to restore defaults.

```asm
; Source    M   X   Instruction       Interpretation
00:82B4   8   8   LDX #$05
00:82B6   8   8   LDA $7EFFC0
00:82BA   8   8   ORA $7EFFC0,X     ; OR slots five down to one into slot zero held in A.
00:82BE   8   8   DEX
00:82BF   8   8   BNE $00:82BA
00:82C1   8   8   STA $0000         ; Keep the union for the later sum check.
00:82C4   8   8   LDY #$00
00:82C6   8   8   LDX #$08          ; Count all eight bit positions.
00:82C8   8   8   CLC
00:82C9   8   8   LSR A
00:82CA   8   8   BCC $00:82CD
00:82CC   8   8   INY               ; Increment once per set bit.
00:82CD   8   8   DEX
00:82CE   8   8   BNE $00:82C9
00:82D0   8   8   CPY #$06
00:82D2   8   8   BNE $00:82FA      ; The union must contain exactly six bits.
00:82D4   8   8   LDX #$05
00:82D6   8   8   LDA $7EFFC0
00:82DA   8   8   CLC
00:82DB   8   8   ADC $7EFFC0,X     ; Sum the same masks starting from slot zero.
00:82DF   8   8   BCS $00:82FA      ; Reject an unsigned overflow.
00:82E1   8   8   DEX
00:82E2   8   8   BNE $00:82DA
00:82E4   8   8   CMP $0000
00:82E7   8   8   BNE $00:82FA      ; Reject when the sum differs from the union. This checks overlap but does not separately count bits in each mask.
00:82E9   8   8   LDX #$0F
00:82EB   8   8   LDA $7EFFCB
00:82EF   8   8   ORA $7EFFCB,X
00:82F3   8   8   DEX
00:82F4   8   8   BNE $00:82EF
00:82F6   8   8   AND #$F8          ; Also inspect unrelated settings at $7E:FFCB through $7E:FFDA.
00:82F8   8   8   BEQ $00:830C      ; Valid settings skip the copy.
```

### 00:82FA

Restore 27 bytes from a bank-explicit ROM settings block.

```asm
; Source    M   X   Instruction       Interpretation
00:82FA   8   8   LDX #$1A          ; Indexes $1A through zero inclusive.
00:82FC   8   8   LDA $06E0E3,X     ; The first six bytes at $06:E0E3 are $40, $80, $20, $08, $04, $01.
00:8300   8   8   STA $7EFFC0,X     ; Write the matching offset into the WRAM settings block.
00:8304   8   8   DEX
00:8305   8   8   BPL $00:82FC      ; Stop after index zero underflows to $FF.
```

### 00:EAE4

The binding editor packs physical edges from $AC and $AD, unlike the gameplay held-input reader.

```asm
; Source    M   X   Instruction       Interpretation
00:EAE4   8   8   LDA $AC
00:EAE6   8   8   AND #$F0          ; Use the raw low-byte action nibble.
00:EAE8   8   8   LSR A
00:EAE9   8   8   LSR A
00:EAEA   8   8   STA $00           ; Store shifted A, X, L and R bits.
00:EAEC   8   8   LDA $AD
00:EAEE   8   8   AND #$C0
00:EAF0   8   8   TSB $00           ; Merge B and Y.
00:EAF2   8   8   LDA $AD
00:EAF4   8   8   LSR A
00:EAF5   8   8   LSR A
00:EAF6   8   8   LSR A
00:EAF7   8   8   LSR A
00:EAF8   8   8   AND #$03
00:EAFA   8   8   TSB $00           ; Merge Select and Start.
00:EAFC   8   8   LDA $00
00:EAFE   8   8   BNE $00:EB2F      ; Any compact press goes to the highest-bit selection.
00:EB00   8   8   LDA $AD
00:EB02   8   8   BIT #$03
00:EB04   8   8   BEQ $00:EB6E      ; If no action and no horizontal edge, skip the change.
00:EB06   8   8   LDA $7EFF80       ; Read the selected binding row.
00:EB0A   8   8   TAX
00:EB0B   8   8   LDA $7EFFC0,X
00:EB0F   8   8   BEQ $00:EB21      ; An unassigned row uses a separate starting mask.
00:EB11   8   8   STA $00
00:EB13   8   8   LDA $AD
00:EB15   8   8   BIT #$02
00:EB17   8   8   BEQ $00:EB1D      ; Right shifts down, Left shifts up.
00:EB19   8   8   ASL $00
00:EB1B   8   8   BRA $00:EB2F      ; Normalize the shifted result.
```

### 00:EB1D

Right direction on an assigned row.

```asm
; Source    M   X   Instruction       Interpretation
00:EB1D   8   8   LSR $00           ; Shift the old mask one position right.
00:EB1F   8   8   BRA $00:EB2F      ; Enter the shared bit selection.
```

### 00:EB21

Left direction on a previously empty row.

```asm
; Source    M   X   Instruction       Interpretation
00:EB21   8   8   LDA $AD
00:EB23   8   8   BIT #$02
00:EB25   8   8   BEQ $00:EB2B      ; A clear Left bit selects the opposite starting value.
00:EB27   8   8   LDA #$01
00:EB29   8   8   BRA $00:EB2D      ; Begin with $01 for Left.
```

### 00:EB2B

Keep the highest set compact bit. The bounded search falls back to $01.

```asm
; Source    M   X   Instruction       Interpretation
00:EB2B   8   8   LDA #$80          ; Right starts an empty row at $80.
00:EB2D   8   8   STA $00
00:EB2F   8   8   LDA #$80          ; Begin normalization at the highest bit.
00:EB31   8   8   STA $01
00:EB33   8   8   LDA $00
00:EB35   8   8   LDX #$00
00:EB37   8   8   ASL A
00:EB38   8   8   BCS $00:EB43      ; A set bit selects the current candidate.
00:EB3A   8   8   LSR $01           ; Move the candidate one position right on a miss.
00:EB3C   8   8   INX
00:EB3D   8   8   CPX #$07
00:EB3F   8   8   BCS $00:EB43      ; Stop after seven misses with candidate one, including a shifted-out mask.
00:EB41   8   8   BRA $00:EB37      ; Test the next bit.
```

### 00:EB43

Scan all six rows for an existing assignment of that bit.

```asm
; Source    M   X   Instruction       Interpretation
00:EB43   8   8   LDX #$05
00:EB45   8   8   LDA $7EFFC0,X     ; Scan from index five through zero.
00:EB49   8   8   BEQ $00:EB4F      ; Ignore empty rows.
00:EB4B   8   8   CMP $01
00:EB4D   8   8   BEQ $00:EB54      ; An exact match goes to the swap.
00:EB4F   8   8   DEX
00:EB50   8   8   BPL $00:EB45
00:EB52   8   8   BRA $00:EB63      ; No match writes only the selected row.
```

### 00:EB54

Swap a conflicting binding, then commit the selected mask.

```asm
; Source    M   X   Instruction       Interpretation
00:EB54   8   8   PHX               ; Save the row that already has the new mask.
00:EB55   8   8   LDA $7EFF80
00:EB59   8   8   TAX
00:EB5A   8   8   LDA $7EFFC0,X     ; Fetch the prior binding of the selected row.
00:EB5E   8   8   PLX
00:EB5F   8   8   STA $7EFFC0,X     ; Move it to the conflicting row.
00:EB63   8   8   LDA $7EFF80       ; This is also the no-conflict entry.
00:EB67   8   8   TAX
00:EB68   8   8   LDA $01
00:EB6A   8   8   STA $7EFFC0,X     ; Write the normalized bit to the selected row.
00:EB6E   8   8   JSR $EBE0         ; Refresh the options display.
00:EB71   8   8   JSR $8162         ; Yield to the scheduler.
00:EB74   8   8   JMP $EA2F         ; Return to the options loop.
```

### 00:9C28

An earlier gameplay gate can leave all three mapped control words untouched.

```asm
; Source    M   X   Instruction       Interpretation
00:9C28   8   8   LDA $1F32
00:9C2B   8   8   BPL $00:9C40      ; A clear sign bit bypasses this rate test.
00:9C2D   8   8   INC $1F32
00:9C30   8   8   LDA #$80
00:9C32   8   8   TSB $1F32         ; After increment force the top bit back on.
00:9C35   8   8   LDA $1F32
00:9C38   8   8   AND $1F33
00:9C3B   8   8   BEQ $00:9C40      ; Only a zero intersection with $1F33 reaches the local mapper gate.
00:9C3D   8   8   JMP $9C99         ; Otherwise return through $9C99 before testing $1F24.
```

### 00:9C40

Normal gameplay conditionally converts input, runs the update and clears mapped history on the zero-HP path.

```asm
; Source    M   X   Instruction       Interpretation
00:9C40   8   8   LDA $1F24
00:9C43   8   8   BNE $00:9C48      ; Nonzero $1F24 skips this conversion only.
00:9C45   8   8   JSR $E49E         ; Refresh mapped controls and edges, with no caller branch on their flags.
00:9C48   8   8   LDA $1F37         ; Reload A from a distinct transition byte.
00:9C4B   8   8   BNE $00:9C9A      ; Any pending route bypasses the update and HP test below.
00:9C4D   8   8   JSL $04BE35       ; Advance the random generator.
00:9C51   8   8   JSR $D957         ; Run the scene and object pass.
00:9C54   8   8   JSR $DE3A         ; Run the follow-up service.
00:9C57   8   8   JSR $A2FA         ; Test the mapped Start edge and other pause conditions.
00:9C5A   8   8   JSR $DD59         ; Finish the shared update.
00:9C5D   8   8   STZ $1F71
00:9C60   8   8   LDA $09FF
00:9C63   8   8   BNE $00:9C7B      ; Any nonzero $09FF skips the local clear.
00:9C65   8   8   LDA #$06
00:9C67   8   8   STA $D2           ; Set task phase six.
00:9C69   8   8   LDA #$F0
00:9C6B   8   8   STA $D6           ; Seed the countdown with $F0.
00:9C6D   8   8   REP #$20
00:9C6F  16   8   STZ $0A0E         ; Clear the current word in M16.
00:9C72  16   8   STZ $0A10         ; Clear previous mapped controls.
00:9C75  16   8   STZ $0A12         ; Clear fresh mapped controls as well.
00:9C78  16   8   SEP #$20          ; Return to byte mode.
00:9C7A   8   8   RTS
```

### 00:9C7B

The nonzero-HP continuation distinguishes zero, positive and negative scene status.

```asm
; Source    M   X   Instruction       Interpretation
00:9C7B   8   8   LDA $1F36
00:9C7E   8   8   BEQ $00:9C99      ; Zero goes directly to RTS.
00:9C80   8   8   BPL $00:9C8A      ; Positive takes the delayed transition.
00:9C82   8   8   LDA #$0E
00:9C84   8   8   STA $D2           ; A sign-set value selects phase $0E.
00:9C86   8   8   STZ $1F24         ; Release the conversion inhibit.
00:9C89   8   8   RTS
```

### 00:9C8A

The positive continuation also releases the conversion gate.

```asm
; Source    M   X   Instruction       Interpretation
00:9C8A   8   8   LDA #$08
00:9C8C   8   8   STA $D2           ; Set phase eight.
00:9C8E   8   8   STZ $1F24         ; Clear the inhibit.
00:9C91   8   8   LDA #$E0
00:9C93   8   8   STA $D6
00:9C95   8   8   LDA #$01
00:9C97   8   8   STA $D7           ; Complete the $01E0 timer.
00:9C99   8   8   RTS               ; Earlier no-work branches share this return.
```

### 00:9C9A

A transition request is evaluated after the conditional mapper call.

```asm
; Source    M   X   Instruction       Interpretation
00:9C9A   8   8   LDA $1F37
00:9C9D   8   8   BPL $00:9CDB      ; A pending positive value uses the pause route.
00:9C9F   8   8   LDA $1F37
00:9CA2   8   8   LSR A
00:9CA3   8   8   BCC $00:9CAF      ; A sign-set value with bit zero clear takes a different transition.
00:9CA5   8   8   LDA #$0A
00:9CA7   8   8   STA $D2           ; A sign-set odd value selects phase $0A.
00:9CA9   8   8   STZ $D3
00:9CAB   8   8   STA $1FD5
00:9CAE   8   8   RTS
```

### 00:9CDB

Positive request route.

```asm
; Source    M   X   Instruction       Interpretation
00:9CDB   8   8   JMP $C5CE         ; Tail-call the pause handler. The mapper has already run unless inhibited.
```

### 00:9ECA

Stage transition task always remaps in this block before assigning its scene gates.

```asm
; Source    M   X   Instruction       Interpretation
00:9ECA   8   8   INC $09CC         ; Increment the scene byte.
00:9ECD   8   8   JSR $E49E         ; Read held controls and recompute fresh edges.
00:9ED0   8   8   LDA #$01          ; Discard A and ignore the returned flags.
00:9ED2   8   8   STA $1F45
00:9ED5   8   8   STA $1F4F         ; The two update gates are now one.
00:9ED8   8   8   JSR $D957         ; Run the scene pass.
00:9EDB   8   8   JSR $DD59         ; Update common state.
00:9EDE   8   8   LDA $1F36
00:9EE1   8   8   BPL $00:9F1A      ; The sign of $1F36 controls cleanup, independent of the mapper flags.
00:9EE3   8   8   LDY #$02
00:9EE5   8   8   JSR $8561         ; Start cleanup.
00:9EE8   8   8   JSR $8641         ; Complete the transition.
00:9EEB   8   8   STZ $09D1
00:9EEE   8   8   JSR $A52B         ; Reset the scene.
00:9EF1   8   8   JSR $EEEE         ; Run the next setup service.
00:9EF4   8   8   STZ $D1
00:9EF6   8   8   STZ $D2           ; Clear the second task byte.
00:9EF8   8   8   RTS
```

### 00:9F1A

Return for nonnegative stage status.

```asm
; Source    M   X   Instruction       Interpretation
00:9F1A   8   8   RTS               ; No cleanup on this path.
```

### 00:A144

Stage 00 scripted task also updates mapped history unconditionally in its active block.

```asm
; Source    M   X   Instruction       Interpretation
00:A144   8   8   INC $09CC         ; Increment the scene byte.
00:A147   8   8   JSR $E49E         ; Refresh both held and fresh controls.
00:A14A   8   8   LDA #$01          ; Replace A with one before setting the scene gates.
00:A14C   8   8   STA $1F45
00:A14F   8   8   STA $1F4F
00:A152   8   8   JSR $D957         ; Run the scene pass.
00:A155   8   8   JSR $DD59         ; Complete the update.
00:A158   8   8   LDA $1F36
00:A15B   8   8   BMI $00:A15E      ; Use the newly loaded $1F36 sign bit for the restore decision.
00:A15D   8   8   RTS               ; Nonnegative status returns directly.
```

### 00:A15E

Only the sign-set branch restores the saved stage and checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
00:A15E   8   8   LDY #$02
00:A160   8   8   JSR $8561         ; Start cleanup.
00:A163   8   8   JSR $8641         ; Complete the transition.
00:A166   8   8   STZ $09D1
00:A169   8   8   LDA $00E0
00:A16C   8   8   STA $1FAE         ; Restore the saved stage from $00E0.
00:A16F   8   8   LDA $00E1
00:A172   8   8   STA $1FB5         ; Restore the saved checkpoint from $00E1.
00:A175   8   8   JMP $9A85         ; Resume stage setup.
```

### 00:A2FA

Gameplay checks whether pause can use the mapped Start press.

```asm
; Source    M   X   Instruction       Interpretation
00:A2FA   8   8   LDA $1F4F
00:A2FD   8   8   BNE $00:A36F      ; Nonzero update gate denies entry.
00:A2FF   8   8   LDA $0A56
00:A302   8   8   LSR A
00:A303   8   8   BCS $00:A36F      ; Player status bit zero also inhibits.
00:A305   8   8   LDA $09FF
00:A308   8   8   AND #$7F
00:A30A   8   8   BEQ $00:A36F      ; Require at least one of the seven HP bits.
00:A30C   8   8   LDA $1F5D
00:A30F   8   8   AND #$20
00:A311   8   8   BEQ $00:A323      ; Absent the separate $1F5D bit request, check Start normally.
00:A313   8   8   LDX $09DA
00:A316   8   8   CPX #$76
00:A318   8   8   BEQ $00:A323      ; Player state $76 uses that same Start test.
00:A31A   8   8   TRB $1F5D
00:A31D   8   8   ASL A
00:A31E   8   8   TSB $1F5D
00:A321   8   8   BRA $00:A338      ; An alternate request bypasses the button test.
```

### 00:A323

Consumer of $FFC5 via bit $1000 in the mapped edge word.

```asm
; Source    M   X   Instruction       Interpretation
00:A323   8   8   LDA $0A13
00:A326   8   8   AND #$10          ; Isolate the fresh Start bit in the high byte.
00:A328   8   8   BEQ $00:A36F      ; No edge returns without opening pause.
00:A32A   8   8   LDA $1FAE
00:A32D   8   8   CMP #$02
00:A32F   8   8   BNE $00:A338      ; Only stage two saves the display nibble here.
00:A331   8   8   LDA $B4
00:A333   8   8   AND #$0F
00:A335   8   8   STA $1F5B
00:A338   8   8   LDA #$F1
00:A33A   8   8   JSR $8579         ; Invoke transition setup with $F1.
00:A33D   8   8   LDA #$01
00:A33F   8   8   STA $1F37         ; Set the pending route.
00:A342   8   8   STZ $1F24         ; Release the mapper gate.
00:A345   8   8   JSR $A370         ; Prepare the pause state.
00:A348   8   8   JSR $DD59         ; Complete the update.
00:A34B   8   8   LDA #$F1
00:A34D   8   8   JSR $8579         ; Reapply the transition service.
00:A350   8   8   LDX #$01
00:A352   8   8   LDY #$02
00:A354   8   8   JSR $8647         ; Run the transition.
00:A357   8   8   JSR $8162         ; Yield while $0040 is nonzero.
00:A35A   8   8   LDA $0040
00:A35D   8   8   BNE $00:A357      ; Loop to the yield if still pending.
00:A35F   8   8   LDA $09D1
00:A362   8   8   STA $D6
00:A364   8   8   STZ $09D1
00:A367   8   8   LDY #$80
00:A369   8   8   JSR $8555         ; Invoke the final preparation service.
00:A36C   8   8   JMP $C5BC         ; Enter the pause handler.
```

### 00:A36F

Rejected pause request.

```asm
; Source    M   X   Instruction       Interpretation
00:A36F   8   8   RTS               ; Return without consuming an additional input sample.
```

### 04:8002

Player-local aliases for the mapped globals.

```asm
; Source    M   X   Instruction       Interpretation
04:8002   8   8   SEP #$30          ; Use 8-bit registers.
04:8004   8   8   PEA $09D8         ; Push the player base as an immediate word.
04:8007   8   8   PLD               ; With D=$09D8, +$36 maps to $0A0E and +$3B to $0A13.
```

### 04:8305

Shot and Jump consumers on the player update path.

```asm
; Source    M   X   Instruction       Interpretation
04:8305   8   8   LDA $3B
04:8307   8   8   BIT #$40          ; Fresh Shot is high byte $40.
04:8309   8   8   BEQ $04:8313      ; No shot skips to the Jump check.
04:830B   8   8   LDA #$00
04:830D   8   8   CLC
04:830E   8   8   ADC $73
04:8310   8   8   JSR $A407         ; Run the shot handler.
04:8313   8   8   LDA $3B
04:8315   8   8   BIT #$80          ; Fresh Jump is high byte $80.
04:8317   8   8   BEQ $04:8322      ; Skip the jump service if absent.
04:8319   8   8   JSL $04C988       ; Try the jump transition.
04:831D   8   8   BCS $04:8322      ; The branch tests the jump service outcome.
04:831F   8   8   JMP $A6FE         ; Continue on its clear-carry route.
```

### 04:A993

Dash eligibility rejection.

```asm
; Source    M   X   Instruction       Interpretation
04:A993   8   8   RTS               ; Shared return when the status gate or edge test fails.
```

### 04:A994

Dash consumer checks fresh low bit 7.

```asm
; Source    M   X   Instruction       Interpretation
04:A994   8   8   LDA $1F36
04:A997   8   8   BNE $04:A993      ; Global status must be zero.
04:A999   8   8   LDA $3A           ; Read the mapped fresh low byte.
04:A99B   8   8   BIT #$80
04:A99D   8   8   BEQ $04:A993      ; Without Dash return immediately.
04:A99F   8   8   LDA $02           ; Further player state checks follow.
```

### 04:AFEF

Weapon switch consumer distinguishes simultaneous holds from a fresh previous-weapon press.

```asm
; Source    M   X   Instruction       Interpretation
04:AFEF   8   8   LDA $3A
04:AFF1   8   8   BIT #$30
04:AFF3   8   8   BEQ $04:AFFD      ; Only a fresh switch triggers the two-held test.
04:AFF5   8   8   LDA $36
04:AFF7   8   8   AND #$30          ; Mask the held low byte to both switches.
04:AFF9   8   8   CMP #$30
04:AFFB   8   8   BEQ $04:B021      ; If both are down, reset to selection zero.
04:AFFD   8   8   LDA $3A
04:AFFF   8   8   BIT #$20          ; Fresh low $20 selects the descending search.
04:B001   8   8   BEQ $04:B02D      ; Otherwise test $10.
04:B003   8   8   JSR $B0A5         ; Prepare to leave the current selection.
04:B006   8   8   LDA $33
04:B008   8   8   BEQ $04:B01B      ; Wrap zero to $14.
04:B00A   8   8   CMP #$02
04:B00C   8   8   BEQ $04:B021      ; The predecessor of $02 is the base selection.
04:B00E   8   8   DEC $33
04:B010   8   8   DEC $33           ; Subtract two from the even selector.
04:B012   8   8   LDX $33
04:B014   8   8   BIT $1FBA,X
04:B017   8   8   BVS $04:B045      ; Accept a candidate with bit 6 of its high meter byte set.
04:B019   8   8   BRA $04:B006      ; Otherwise continue descending.
```

### 04:B01B

Previous-weapon wrap.

```asm
; Source    M   X   Instruction       Interpretation
04:B01B   8   8   LDA #$14
04:B01D   8   8   STA $33           ; Start from $14.
04:B01F   8   8   BRA $04:B012      ; Test the wrapped candidate.
```

### 04:B021

Two held switches with a new switch edge can select the base weapon.

```asm
; Source    M   X   Instruction       Interpretation
04:B021   8   8   JSR $B0A5         ; Prepare the old selection.
04:B024   8   8   STZ $33           ; Clear the selector.
04:B026   8   8   LDA #$04
04:B028   8   8   STA $1F23
04:B02B   8   8   BRA $04:B06E      ; Join common completion.
```

### 04:B02D

The next-weapon edge drives the ascending search.

```asm
; Source    M   X   Instruction       Interpretation
04:B02D   8   8   BIT #$10          ; Test low $10 in the same fresh byte.
04:B02F   8   8   BEQ $04:B096      ; Neither edge returns.
04:B031   8   8   JSR $B0A5         ; Prepare the old selection.
04:B034   8   8   LDA $33
04:B036   8   8   CMP #$14
04:B038   8   8   BEQ $04:B021      ; Wrap $14 to zero.
04:B03A   8   8   INC $33
04:B03C   8   8   INC $33           ; Add two to the even selector.
04:B03E   8   8   LDX $33
04:B040   8   8   BIT $1FBA,X
04:B043   8   8   BVC $04:B034      ; Keep advancing while the candidate lacks bit 6 of its high meter byte.
```

### 04:B096

Neither switch was freshly pressed.

```asm
; Source    M   X   Instruction       Interpretation
04:B096   8   8   RTS               ; Leave selection unchanged on this route.
```

## Sources

- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-12.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-service-04ca52.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `XSharp/Engine/Keys.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Input/JoystickInputMapper.cs`
- `XSharp/Engine/Input/GamepadLayout.cs`

## Open questions

- Static review only. Check a press that persists across $1F24 inhibition, a release entirely inside that gap, and a press held after the three-word death reset. The NMI gate $1F63 controls a different sample history. The number of interrupts between task calls is not established here.
- The six ROM defaults and displayed switch behavior do not guarantee the current settings. Verify simultaneous switches, changed bindings and all-bits-required masks independently. The shown options editor creates one-bit choices. Reachability of composite masks through normal editing is unproven.
- XSharp Keys has its own numbering. JoystickInputMapper maps SHOT, JUMP, DASH, LWS, RWS and START through separate button indexes. Player.PushKeys skips the buffer shift during death and applies input effects. Locks, forced presses, dash commands and the outer update gates can change observable results. These local correspondences do not establish runtime parity.
