# X2 — Building row and column transfers for the large inline queue

Entry `$00:B441` at file offset `$003441` in the unheadered image. The row entry and its column companion at $00:B439 (file $003439) take D=0, coordinates in $00/$02 and the layer snapshot at $1FDE..$1FEE. Both save P, widen the registers and use binary arithmetic. The shared address calculation is in x2-service-01de92. Each cell selects four 16-bit words from a banked definition. A row visits 18 cells, emits paired horizontal transfers per page and uses 160 bytes or 168 when starting in the last cell of a page. A column visits 16 cells and emits two 64-byte vertical payloads plus eight header bytes. Both leave DBR on the definition bank. Normal callers provide a bank with the low WRAM mirror and restore DBR outside these two entries.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page zero | $00 | 2 | Selected X, advanced to a page boundary by each row crossing. | `00:B4B8`, `00:B563`, `00:B5D6`, `00:B679`, `00:B67F` |
| Direct page zero | $02 | 2 | Selected Y, advanced only on a column page crossing. | `00:B484`, `00:B4C5`, `00:B543`, `00:B54C`, `00:B5E3` |
| Direct page zero | $04 | 2 | Current group countdown. | `00:B4A0`, `00:B526`, `00:B574`, `00:B5B7`, `00:B638`, `00:B656`, `00:B65A` |
| Direct page zero | $06 | 2 | Column total remaining or row cells after this group. | `00:B49B`, `00:B522`, `00:B57C`, `00:B63C`, `00:B651`, `00:B65C` |
| Direct page zero | $0E | 2 | Temporary offset in bytes or masked layout column. | `00:B48C`, `00:B4B6`, `00:B4C3`, `00:B5D4`, `00:B5E1`, `00:B66E` |
| Direct page zero | $10 | 2 | VRAM word. Horizontal crossings toggle bit ten and clear bits zero through four. | `00:B449`, `00:B44C`, `00:B560`, `00:B5A9`, `00:B681`, `00:B689` |
| Direct page zero | $14 | 2 | Layout pointer in bank $7E. | `00:B4A8`, `00:B530`, `00:B541`, `00:B5C6`, `00:B668`, `00:B677` |
| Direct page zero | $18 | 2 | Word-cell address in $7E, stepping by $20 down or by two across. | `00:B4CE`, `00:B4D8`, `00:B520`, `00:B5EC`, `00:B5F6`, `00:B634` |
| Direct page zero | $1C | 2 | Definition pointer in the bank from $1FEC. Four consecutive words per cell. | `00:B4E2`, `00:B4EE`, `00:B4F8`, `00:B504`, `00:B50E`, `00:B600`, `00:B60C`, `00:B616`, `00:B620`, `00:B62A` |
| Direct page zero | $20 | 3 | First long row destination. | `00:B588`, `00:B598`, `00:B5A2`, `00:B612`, `00:B644` |
| Direct page zero | $24 | 3 | Second long row destination. | `00:B593`, `00:B59A`, `00:B5A4`, `00:B626`, `00:B666`, `00:B690` |
| Low WRAM | $00A6 | 2 | Exclusive byte cursor. Rows mask the entry, columns use all bits. | `00:B455`, `00:B553`, `00:B55A`, `00:B57E`, `00:B696` |
| Low WRAM | $1FE8 | 2 | Layer cell base in $7E. | `00:B4B2`, `00:B5D0` |
| Low WRAM | $1FEA | 3 | Definition base. The bank byte selects DBR for the four word reads. | `00:B4DE`, `00:B4E6`, `00:B5FC`, `00:B604` |
| Low WRAM | $1FED | 2 | Layer layout base used for vertical wrapping. | `00:B533`, `00:B53E` |
| Inline record in $7E:F000 queue | +$00 | 1 | VMAIN. $80 for horizontal and $81 for vertical. | `00:B46C`, `00:B470`, `00:B5A2`, `00:B5A4` |
| Inline record in $7E:F000 queue | +$01 | 2 | Destination in VRAM words. | `00:B458`, `00:B45D`, `00:B462`, `00:B466`, `00:B5AB`, `00:B5B1` |
| Inline record in $7E:F000 queue | +$03 | 1 | Payload length, 4 through 64 bytes in multiples of four. | `00:B476`, `00:B47A`, `00:B5BB`, `00:B5BD` |
| Inline record in $7E:F000 queue | +$04 | 4 | One cell contributes two words per record in the orientation selected by VMAIN. | `00:B4F4`, `00:B4FE`, `00:B50A`, `00:B514`, `00:B612`, `00:B61C`, `00:B626`, `00:B630` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:E05D` | `83 B3` | `00` | `00:B383` | `00:E05C` | Select the background layer and append one row. |
| `00:B38D` | `03 B8` | `00` | `00:B803` | `00:B38C` | Snapshot background pointers and coordinates without replacing the selected $00/$02. |
| `00:B390` | `41 B4` | `00` | `00:B441` | `00:B38F` | Append the row through the common wrapper. |
| `00:B3A0` | `03 B8` | `00` | `00:B803` | `00:B39F` | Snapshot background pointers and coordinates without replacing the selected $00/$02. |
| `00:B3A3` | `39 B4` | `00` | `00:B439` | `00:B3A2` | Append the column through the common wrapper. |
| `00:B43D` | `49 B4` | `00` | `00:B449` | `00:B43C` | Build the column with M16/X16. |
| `00:B445` | `60 B5` | `00` | `00:B560` | `00:B444` | Build the row with M16/X16. |
| `00:B44A` | `8E B7` | `00` | `00:B78E` | `00:B449` | Use $00/$02 to compute VRAM word $10 and layout address $14. |
| `00:B54F` | `A2 B4` | `00` | `00:B4A2` | `00:B54E` | Resolve the next layout byte. |
| `00:B561` | `8E B7` | `00` | `00:B78E` | `00:B560` | Resolve VRAM destination and layout address as for the column. |
| `00:B68C` | `9C B5` | `00` | `00:B59C` | `00:B68B` | Restart the paired headers for this page. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:E04F

Direct background row caller with D=$1E98.

```asm
; Source    M   X   Instruction       Interpretation
00:E04F  16   8   LDA $0E           ; Load saved X from the private page.
00:E051  16   8   STA $0000         ; Stage it in absolute low RAM.
00:E054  16   8   CLC
00:E055  16   8   LDA $10
00:E057  16   8   ADC $1C           ; Add the displacement to saved Y.
00:E059  16   8   STA $0002         ; Install Y in the next absolute word.
00:E05C  16   8   JSR $B383         ; Select the background layer and append one row.
```

### 00:B383

Background row adapter using coordinates already staged in low RAM.

```asm
; Source    M   X   Instruction       Interpretation
00:B383  16   8   PHB               ; Save DBR, D and P before forcing word widths.
00:B384  16   8   PHD
00:B385  16   8   PHP
00:B386  16   8   REP #$30
00:B388  16  16   LDA #$0000
00:B38B  16  16   TCD               ; Use D=0, preserving the caller scratch outside this page.
00:B38C  16  16   JSR $B803         ; Snapshot background pointers and coordinates without replacing the selected $00/$02.
00:B38F  16  16   JSR $B441         ; Append the row through the common wrapper.
00:B392  16  16   PLP               ; Restore the incoming status before D and DBR.
```

### 00:B393

Finish restoring the background row caller.

```asm
; Source    M   X   Instruction       Interpretation
00:B393  16   8   PLD               ; PLD and PLB update N and Z. The final flags reflect DBR.
00:B394  16   8   PLB
00:B395  16   8   RTS               ; The normal bank $06 clears N and Z.
```

### 00:B396

Background column adapter using coordinates already staged in low RAM.

```asm
; Source    M   X   Instruction       Interpretation
00:B396  16   8   PHB               ; Save DBR, D and P before forcing word widths.
00:B397  16   8   PHD
00:B398  16   8   PHP
00:B399  16   8   REP #$30
00:B39B  16  16   LDA #$0000
00:B39E  16  16   TCD               ; Use D=0, preserving the caller scratch outside this page.
00:B39F  16  16   JSR $B803         ; Snapshot background pointers and coordinates without replacing the selected $00/$02.
00:B3A2  16  16   JSR $B439         ; Append the column through the common wrapper.
00:B3A5  16  16   PLP               ; Restore the incoming status before D and DBR.
```

### 00:B3A6

Finish restoring the background column caller.

```asm
; Source    M   X   Instruction       Interpretation
00:B3A6  16   8   PLD               ; PLD and PLB update N and Z. The final flags reflect DBR.
00:B3A7  16   8   PLB
00:B3A8  16   8   RTS               ; The normal bank $06 clears N and Z.
```

### 00:B439

Common column entry.

```asm
; Source    M   X   Instruction       Interpretation
00:B439  16  16   PHP               ; Preserve P, including both widths. D and DBR are not stacked here.
00:B43A  16  16   REP #$30
00:B43C  16  16   JSR $B449         ; Build the column with M16/X16.
```

### 00:B43F

Restore status after the builder.

```asm
; Source    M   X   Instruction       Interpretation
00:B43F  16  16   PLP               ; PLP discards the temporary widths and all arithmetic flags.
```

### 00:B440

Return to the layer caller.

```asm
; Source    M   X   Instruction       Interpretation
00:B440  16  16   RTS               ; A and the indexes are scratch. The layer caller must handle DBR.
```

### 00:B441

Common row entry.

```asm
; Source    M   X   Instruction       Interpretation
00:B441  16  16   PHP               ; Preserve P, including both widths. D and DBR are not stacked here.
00:B442  16  16   REP #$30
00:B444  16  16   JSR $B560         ; Build the row with M16/X16.
```

### 00:B447

Restore status after the builder.

```asm
; Source    M   X   Instruction       Interpretation
00:B447  16   8   PLP               ; PLP discards the temporary widths and all arithmetic flags.
```

### 00:B448

Return to the layer caller.

```asm
; Source    M   X   Instruction       Interpretation
00:B448  16  16   RTS               ; A and the indexes are scratch. The layer caller must handle DBR.
```

### 00:B449

Column headers and rotation. Register X indexes the output byte stream.

```asm
; Source    M   X   Instruction       Interpretation
00:B449  16  16   JSR $B78E         ; Use $00/$02 to compute VRAM word $10 and layout address $14.
00:B44C  16  16   LDA $10
00:B44E  16  16   AND #$FC1F        ; Clear the vertical row bits so both columns begin at the top of the VRAM page.
00:B451  16  16   SEP #$20
00:B453   8  16   REP #$10
00:B455   8  16   LDX $00A6         ; Read all sixteen cursor bits. There is no row-style mask.
00:B458   8  16   STA $7EF001,X     ; Low byte of the left destination.
00:B45C   8  16   INC A
00:B45D   8  16   STA $7EF045,X     ; Right destination is the next VRAM word. The column number cannot carry into the high byte.
00:B461   8  16   XBA
00:B462   8  16   STA $7EF002,X     ; Install the common high byte via XBA.
00:B466   8  16   STA $7EF046,X
00:B46A   8  16   LDA #$81
00:B46C   8  16   STA $7EF000,X     ; VMAIN $81 increments the VRAM word address by 32 on the high-byte write.
00:B470   8  16   STA $7EF044,X     ; The second header follows 4+64 bytes after the first.
00:B474   8  16   LDA #$40
00:B476   8  16   STA $7EF003,X     ; Both payloads contain 64 bytes.
00:B47A   8  16   STA $7EF047,X
00:B47E   8  16   INX               ; Skip the first header.
00:B47F   8  16   INX
00:B480   8  16   INX
00:B481   8  16   INX
00:B482   8  16   REP #$30
00:B484  16  16   LDA $02
00:B486  16  16   AND #$00F0
00:B489  16  16   LSR A
00:B48A  16  16   LSR A
00:B48B  16  16   PHA               ; Keep four times the starting cell row for payload rotation.
00:B48C  16  16   STA $0E
00:B48E  16  16   TXA
00:B48F  16  16   CLC
00:B490  16  16   ADC $0E
00:B492  16  16   TAX               ; Start the first payload at four bytes per skipped row.
00:B493  16  16   PLA
00:B494  16  16   LSR A
00:B495  16  16   LSR A
00:B496  16  16   STA $04           ; Recover the starting cell row from the byte displacement.
00:B498  16  16   LDA #$0010
00:B49B  16  16   STA $06           ; Process sixteen cells total.
00:B49D  16  16   SEC
00:B49E  16  16   SBC $04
00:B4A0  16  16   STA $04           ; Cells remaining before the page boundary equal sixteen minus the starting row.
```

### 00:B4A2

Vertical source lookup, repeated if the column crosses a page.

```asm
; Source    M   X   Instruction       Interpretation
00:B4A2  16  16   SEP #$20
00:B4A4   8  16   LDA #$7E
00:B4A6   8  16   PHA
00:B4A7   8  16   PLB               ; Use DBR=$7E to read the layout byte selected by $14.
00:B4A8   8  16   LDA ($14)
00:B4AA   8  16   REP #$20
00:B4AC  16  16   AND #$00FF
00:B4AF  16  16   XBA               ; The masked byte moves to the high half and doubles, yielding 512 bytes per page.
00:B4B0  16  16   ASL A
00:B4B1  16  16   CLC
00:B4B2  16  16   ADC $001FE8       ; Add the layer cell-table base via an explicit bank-zero operand.
00:B4B6  16  16   STA $0E
00:B4B8  16  16   LDA $00
00:B4BA  16  16   AND #$00F0        ; Extract the local 16-pixel column.
00:B4BD  16  16   LSR A
00:B4BE  16  16   LSR A
00:B4BF  16  16   LSR A
00:B4C0  16  16   CLC
00:B4C1  16  16   ADC $0E           ; Add twice the local column to the page base.
00:B4C3  16  16   STA $0E
00:B4C5  16  16   LDA $02
00:B4C7  16  16   AND #$00F0        ; Extract the local row.
00:B4CA  16  16   ASL A
00:B4CB  16  16   CLC
00:B4CC  16  16   ADC $0E
00:B4CE  16  16   STA $18           ; Set $18 to the local word address using a 32-byte row stride.
```

### 00:B4D0

Read one definition and route left and right words to the two vertical payloads.

```asm
; Source    M   X   Instruction       Interpretation
00:B4D0  16  16   SEP #$20
00:B4D2   8  16   LDA #$7E
00:B4D4   8  16   PHA
00:B4D5   8  16   PLB               ; Switch to $7E before each cell lookup.
00:B4D6   8  16   REP #$20
00:B4D8  16  16   LDA ($18)         ; Read a 16-bit cell ID.
00:B4DA  16  16   ASL A
00:B4DB  16  16   ASL A
00:B4DC  16  16   ASL A
00:B4DD  16  16   CLC
00:B4DE  16  16   ADC $001FEA       ; Add the low definition base to ID times eight. There is no bank carry.
00:B4E2  16  16   STA $1C
00:B4E4  16  16   SEP #$20
00:B4E6   8  16   LDA $001FEC
00:B4EA   8  16   PHA
00:B4EB   8  16   PLB               ; Use the staged definition bank as DBR.
00:B4EC   8  16   REP #$20
00:B4EE  16  16   LDA ($1C)         ; Read the first quadrant at the current 16-bit pointer.
00:B4F0  16  16   INC $1C
00:B4F2  16  16   INC $1C
00:B4F4  16  16   STA $7EF000,X     ; Top left goes to the first payload.
00:B4F8  16  16   LDA ($1C)
00:B4FA  16  16   INC $1C
00:B4FC  16  16   INC $1C
00:B4FE  16  16   STA $7EF044,X     ; Top right goes to the second, $44 bytes later.
00:B502  16  16   INX
00:B503  16  16   INX
00:B504  16  16   LDA ($1C)
00:B506  16  16   INC $1C
00:B508  16  16   INC $1C
00:B50A  16  16   STA $7EF000,X     ; Bottom left advances two bytes within the first payload.
00:B50E  16  16   LDA ($1C)
00:B510  16  16   INC $1C
00:B512  16  16   INC $1C
00:B514  16  16   STA $7EF044,X     ; Bottom right advances two bytes within the second.
00:B518  16  16   INX
00:B519  16  16   INX
00:B51A  16  16   LDA $18
00:B51C  16  16   CLC
00:B51D  16  16   ADC #$0020        ; Advance the cell pointer by one 32-byte row.
00:B520  16  16   STA $18
00:B522  16  16   DEC $06
00:B524  16  16   BEQ $00:B551      ; Stop immediately on the sixteenth cell, before the page check.
00:B526  16  16   DEC $04
00:B528  16  16   BNE $00:B4D0      ; Remain within this page while the first-run countdown is positive.
00:B52A  16  16   TXA
00:B52B  16  16   SEC
00:B52C  16  16   SBC #$0040        ; Subtract one payload size to rotate X back to its first byte.
00:B52F  16  16   TAX
00:B530  16  16   LDA $14
00:B532  16  16   SEC
00:B533  16  16   SBC $1FED         ; Remove the layout base using the definition bank low RAM mirror.
00:B536  16  16   CLC
00:B537  16  16   ADC #$0020        ; Move down by one 32-entry page row.
00:B53A  16  16   AND #$03FF        ; Wrap the layout index modulo 1024.
00:B53D  16  16   CLC
00:B53E  16  16   ADC $1FED
00:B541  16  16   STA $14           ; Restore the layer base and save the new layout pointer.
00:B543  16  16   LDA $02
00:B545  16  16   AND #$FF00
00:B548  16  16   CLC
00:B549  16  16   ADC #$0100        ; Round Y down to a page and advance one page, wrapping as a word.
00:B54C  16  16   STA $02
00:B54E  16  16   JMP $B4A2         ; Resolve the next layout byte.
```

### 00:B551

Publish both column records at once.

```asm
; Source    M   X   Instruction       Interpretation
00:B551  16  16   REP #$20
00:B553  16  16   LDA $00A6         ; Reload the original unmasked end.
00:B556  16  16   CLC
00:B557  16  16   ADC #$0088        ; Two 68-byte records add $88.
00:B55A  16  16   STA $00A6         ; Publish the new end without a capacity check.
00:B55D  16  16   REP #$20
00:B55F  16  16   RTS               ; Return M16/X16 to the PLP wrapper.
```

### 00:B560

Initialize an 18-cell row and a pair of long output pointers.

```asm
; Source    M   X   Instruction       Interpretation
00:B560  16  16   JSR $B78E         ; Resolve VRAM destination and layout address as for the column.
00:B563  16  16   LDA $00
00:B565  16  16   AND #$00F0
00:B568  16  16   LSR A
00:B569  16  16   LSR A
00:B56A  16  16   LSR A
00:B56B  16  16   LSR A
00:B56C  16  16   STA $04           ; Start column within a page, zero through fifteen.
00:B56E  16  16   LDA #$0010
00:B571  16  16   SEC
00:B572  16  16   SBC $04
00:B574  16  16   STA $04           ; First group length n is sixteen minus that column.
00:B576  16  16   LDA #$0012
00:B579  16  16   SEC
00:B57A  16  16   SBC $04
00:B57C  16  16   STA $06           ; Save 18 minus n for later pages. At least two cells remain.
00:B57E  16  16   LDA $00A6
00:B581  16  16   AND #$07FF        ; Mask only the starting cursor to eleven bits.
00:B584  16  16   CLC
00:B585  16  16   ADC #$F000
00:B588  16  16   STA $20           ; First header at $7E:F000 plus the masked offset.
00:B58A  16  16   LDA $04
00:B58C  16  16   ASL A
00:B58D  16  16   ASL A
00:B58E  16  16   ADC #$0004        ; Compute 4*n+4. The prior small shifts have left carry clear.
00:B591  16  16   ADC $20
00:B593  16  16   STA $24           ; Position the second header just beyond the first payload.
00:B595  16  16   LDA #$007E
00:B598  16  16   STA $22           ; Install $7E as the bank of both long pointers. Each word store also clears a padding byte.
00:B59A  16  16   STA $26
```

### 00:B59C

Headers for each horizontal pair and the first cell pointer on the page.

```asm
; Source    M   X   Instruction       Interpretation
00:B59C  16  16   SEP #$30          ; Use byte indexes. Y is a displacement within each record.
00:B59E   8   8   LDY #$00
00:B5A0   8   8   LDA #$80
00:B5A2   8   8   STA [$20],Y       ; Both records use VMAIN $80, increment one word after the high byte.
00:B5A4   8   8   STA [$24],Y
00:B5A6   8   8   INY
00:B5A7   8   8   REP #$20
00:B5A9  16   8   LDA $10
00:B5AB  16   8   STA [$20],Y       ; First VRAM word already includes page and local cell position.
00:B5AD  16   8   CLC
00:B5AE  16   8   ADC #$0020        ; Second payload is one tile row lower, 32 words away.
00:B5B1  16   8   STA [$24],Y
00:B5B3  16   8   INY
00:B5B4  16   8   INY
00:B5B5  16   8   SEP #$20
00:B5B7   8   8   LDA $04
00:B5B9   8   8   ASL A
00:B5BA   8   8   ASL A
00:B5BB   8   8   STA [$20],Y       ; Record length is 4*n bytes. The header itself is excluded.
00:B5BD   8   8   STA [$24],Y
00:B5BF   8   8   INY               ; Y=4 at the first payload byte.
00:B5C0   8   8   SEP #$20
00:B5C2   8   8   LDA #$7E
00:B5C4   8   8   PHA
00:B5C5   8   8   PLB               ; Switch to the layout bank.
00:B5C6   8   8   LDA ($14)         ; Resolve one layout byte per page segment.
00:B5C8   8   8   REP #$20
00:B5CA  16   8   AND #$00FF
00:B5CD  16   8   XBA
00:B5CE  16   8   ASL A
00:B5CF  16   8   CLC
00:B5D0  16   8   ADC $001FE8       ; Add the cell-table base to 512 times the layout byte.
00:B5D4  16   8   STA $0E
00:B5D6  16   8   LDA $00
00:B5D8  16   8   AND #$00F0
00:B5DB  16   8   LSR A
00:B5DC  16   8   LSR A
00:B5DD  16   8   LSR A
00:B5DE  16   8   CLC
00:B5DF  16   8   ADC $0E           ; Add twice the local column.
00:B5E1  16   8   STA $0E
00:B5E3  16   8   LDA $02
00:B5E5  16   8   AND #$00F0
00:B5E8  16   8   ASL A
00:B5E9  16   8   CLC
00:B5EA  16   8   ADC $0E
00:B5EC  16   8   STA $18           ; Add 32 times the local row. The same $18 addressing is used for columns.
```

### 00:B5EE

Read the four definition words and build two horizontal payloads in parallel.

```asm
; Source    M   X   Instruction       Interpretation
00:B5EE  16   8   SEP #$20
00:B5F0   8   8   LDA #$7E
00:B5F2   8   8   PHA
00:B5F3   8   8   PLB               ; Return to DBR=$7E for the next cell.
00:B5F4   8   8   REP #$20
00:B5F6  16   8   LDA ($18)         ; Read a word cell ID from the page.
00:B5F8  16   8   ASL A
00:B5F9  16   8   ASL A
00:B5FA  16   8   ASL A
00:B5FB  16   8   CLC
00:B5FC  16   8   ADC $001FEA       ; Add ID times eight to the definition base, retaining only the low word.
00:B600  16   8   STA $1C
00:B602  16   8   SEP #$20
00:B604   8   8   LDA $001FEC
00:B608   8   8   PHA
00:B609   8   8   PLB               ; Load the explicit definition bank.
00:B60A   8   8   REP #$20
00:B60C  16   8   LDA ($1C)
00:B60E  16   8   INC $1C
00:B610  16   8   INC $1C
00:B612  16   8   STA [$20],Y       ; First record receives the two upper words in order.
00:B614  16   8   INY
00:B615  16   8   INY
00:B616  16   8   LDA ($1C)
00:B618  16   8   INC $1C
00:B61A  16   8   INC $1C
00:B61C  16   8   STA [$20],Y       ; Write the upper right at Y+2.
00:B61E  16   8   DEY               ; Rewind Y by two for the second record.
00:B61F  16   8   DEY
00:B620  16   8   LDA ($1C)
00:B622  16   8   INC $1C
00:B624  16   8   INC $1C
00:B626  16   8   STA [$24],Y       ; Lower left goes to the second payload at the original Y.
00:B628  16   8   INY
00:B629  16   8   INY
00:B62A  16   8   LDA ($1C)
00:B62C  16   8   INC $1C
00:B62E  16   8   INC $1C
00:B630  16   8   STA [$24],Y       ; Lower right completes this cell.
00:B632  16   8   INY
00:B633  16   8   INY
00:B634  16   8   INC $18           ; Advance $18 by one word horizontally.
00:B636  16   8   INC $18
00:B638  16   8   DEC $04
00:B63A  16   8   BNE $00:B5EE      ; Repeat until this page group is exhausted.
00:B63C  16   8   LDA $06
00:B63E  16   8   BEQ $00:B68E      ; A zero remainder ends the row.
00:B640  16   8   TYA
00:B641  16   8   CLC
00:B642  16   8   ADC $24
00:B644  16   8   STA $20           ; Advance the first pointer beyond the second payload using Y=4+4*n.
00:B646  16   8   LDA $06
00:B648  16   8   CMP #$0010        ; A remainder of 16 or 17 goes through the full-page path.
00:B64B  16   8   BCC $00:B65A
00:B64D  16   8   SEC
00:B64E  16   8   SBC #$0010
00:B651  16   8   STA $06           ; The largest possible remainder after this subtraction is one.
00:B653  16   8   LDA #$0010
00:B656  16   8   STA $04           ; Use sixteen cells for the next group.
00:B658  16   8   BRA $00:B65E      ; Recompute pointers and change pages.
```

### 00:B65A

Finish the remainder and select the adjacent page.

```asm
; Source    M   X   Instruction       Interpretation
00:B65A  16   8   STA $04           ; Take the entire remaining group if shorter than sixteen.
00:B65C  16   8   STZ $06           ; Mark it as final.
00:B65E  16   8   ASL A
00:B65F  16   8   ASL A
00:B660  16   8   CLC
00:B661  16   8   ADC #$0004
00:B664  16   8   ADC $20
00:B666  16   8   STA $24           ; Set the next second header to first plus 4+4*n.
00:B668  16   8   LDA $14
00:B66A  16   8   INC A
00:B66B  16   8   AND #$001F        ; Increment only the low five layout bits. Page column 31 wraps to zero in the same row.
00:B66E  16   8   STA $0E
00:B670  16   8   LDA $14
00:B672  16   8   AND #$FFE0
00:B675  16   8   ORA $0E
00:B677  16   8   STA $14           ; Save the new layout pointer.
00:B679  16   8   LDA $00
00:B67B  16   8   ORA #$00FF        ; Set all low X bits before incrementing to the next $100 boundary.
00:B67E  16   8   INC A
00:B67F  16   8   STA $00
00:B681  16   8   LDA $10
00:B683  16   8   EOR #$0400        ; Toggle VRAM page bit ten on each horizontal crossing.
00:B686  16   8   AND #$FFE0        ; Clear local column bits but retain the tile row.
00:B689  16   8   STA $10
00:B68B  16   8   JMP $B59C         ; Restart the paired headers for this page.
```

### 00:B68E

Publish the row end.

```asm
; Source    M   X   Instruction       Interpretation
00:B68E  16   8   TYA
00:B68F  16   8   CLC
00:B690  16   8   ADC $24           ; Add the final Y displacement to the second header pointer.
00:B692  16   8   SEC
00:B693  16   8   SBC #$F000        ; Remove $F000 without a second mask.
00:B696  16   8   STA $00A6         ; Publish through the low WRAM mirror of the last definition bank.
00:B699  16   8   RTS               ; Return M16/X8. The wrapper restores the entry status.
```

## Sources

- `docs/parity/native-code/x2/x2-service-01de92.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-event-0c.md`
- `docs/parity/native-code/x2/x2-event-0f.md`
- `docs/parity/native-code/x2/x2-actor-64.md`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `XSharp.Tests/X2NormalNmiWorkPlannerTests.cs`
- `XSharp/Engine/Graphics/Tilemap.cs`
- `tools/parity/test_x2_bank00_services.py`

## Open questions

- X2NormalNmiWorkPlanner.Run rejects an aggregate inline size at or above $0800. The producers do not check the final sum. An artificial queue ending at $0760 plus one ordinary row reaches exactly $0800. The copied consumer completes the last DMA request, then remains at $7E:245D. The test bounds that loop without claiming this occupancy occurs during normal play.
- Tilemap indexes managed maps directly. Producing the native transfers additionally requires the page seam, four-word quadrants, VRAM word stride and circular column order. A diagonal motion at X=$01F0 in the regression yields payload byte counts 64,64,4,4,64,64,4,4, for a total of 304 bytes including headers. The reset copy verifies each requested source, destination, mode and count. No actual DMA or rendering occurs.
- The tests use synthetic layouts, cell tables and arbitrary words in a low-RAM mirror. They check page 31 wrap on each axis and entry offsets above $07FF to separate row masking from the unmasked column path. The companion at $B396 is exercised in isolation. A live caller for that wrapper and the maximum legal aggregate queue occupancy remain unverified.
