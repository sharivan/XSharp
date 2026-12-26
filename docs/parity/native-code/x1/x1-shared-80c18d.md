# X1 — X1 stage-select window HDMA by progress mask

In the X1 USA stage selector, $80:C18D writes a six-record indirect HDMA list at $0B22. The count bytes span 224 lines. Two fixed edge runs surround four rows selected from an eight-bit progress mask. Only the two middle rows take an alternate address group for a completed regular selection in mode zero. All five near callers execute in bank $80 with D=$1E48 and M8/X8. The setup, per-visit refresh and publication to the live list are separate operations.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage select D=$1E48 | +$01 | 1 | Even index into $80:BCEF. Phases 0, 2, 4 and 6 initialize, open, navigate and confirm. | `80:BCDE`, `80:BCF9`, `80:BE2E`, `80:C05C` |
| Stage select D=$1E48 | +$02 | 1 | Confirmation displacement. The final two handlers have offsets $12 and $14. | `80:C060`, `80:BE6C`, `80:BED6`, `80:BF1A` |
| Stage select D=$1E48 | +$03 | 1 | Mode. Only zero allows the center-row modification. | `80:BD0B`, `80:C233`, `80:C257` |
| Stage select D=$1E48 | +$04 | 1 | Cursor column 0..3, snapshotted to +$22. | `80:BCD6`, `80:BF69`, `80:BF7F`, `80:BFB8` |
| Stage select D=$1E48 | +$07 | 1 | Cursor row 0..3, snapshotted to +$24. | `80:BCDA`, `80:BF9E`, `80:BFB4`, `80:BFBE` |
| Stage select D=$1E48 | +$0C | 1 | Delay byte. Rebuilding precedes decrement on phase 2 and the last two confirmation substates. | `80:BE13`, `80:BE19`, `80:BEFD`, `80:BF03`, `80:BF22` |
| Stage select D=$1E48 | +$0D | 1 | Progress mask at $1E55. Bits 0 through 7 represent stage IDs 1,8,3,4,5,7,6,2. Four successive pairs choose top to bottom rows. | `80:C13C`, `80:C14D`, `80:C19F`, `80:C1B1`, `80:C1C7`, `80:C1DF` |
| Stage select D=$1E48 | +$0E | 1 | Alternate offset at $1E56. Values 0 and $10 select groups of four indirect addresses starting at $9BB7 or $9BC7. | `80:C231`, `80:C247`, `80:C1B6`, `80:C1CE` |
| Stage select D=$1E48 | +$0F | 1 | Auxiliary transition step 0..7. Wide reads overlap this byte, but $C1B8 and $C1D0 remove it. | `80:BD09`, `80:BE26`, `80:BF31`, `80:C1B8`, `80:C1D0` |
| Stage select D=$1E48 | +$10 | 4 | Four byte displacements into the seven-byte descriptor array. Each auxiliary slot is cleared separately. | `80:C387`, `80:C3AE`, `80:C3D5`, `80:C3FC`, `80:BE35`, `80:BE3A`, `80:BE3F`, `80:BE44` |
| Stage select D=$1E48 | +$1D | 1 | Remembered stage code. Negative grid entries leave it alone. Code 9 skips the completed-stage lookup. | `80:BD25`, `80:BFD5`, `80:BFDF`, `80:C237` |
| Global WRAM | $1F88 | 15 | Eight byte flags, stride two through $1F96. Test bit 6 of each. The intervening bytes do not contribute. | `84:AA15`, `80:C140`, `80:C143`, `80:C95D` |
| Global WRAM | $0AA1 | 7 | First descriptor contains enable, DMAP=$44, BBAD=$26, table pointer $00:0AD2 and indirect data bank $86. | `80:C160`, `80:C165`, `80:C16A`, `80:C16F`, `80:C174`, `80:C179`, `80:C17E` |
| Global WRAM | $0B22 | 20 | Staging list. Each count precedes a little-endian indirect offset. Counts 16,48,48,48,48,16 cover 224 lines. All clear bit 7, so each band holds one register setting. | `80:C191`, `80:C19C`, `80:C1AE`, `80:C1C4`, `80:C1DC`, `80:C1F0`, `80:C1F9` |
| Global WRAM | $0B26 | 2 | Address for lines 16..63 in bank $86, $9BA7+4*(mask AND 3). | `80:C1A1`, `80:C1A9` |
| Global WRAM | $0B29 | 2 | Lines 64..111 use $9BB7+((mask AND $0C) OR modifier). | `80:C1B3`, `80:C1B6`, `80:C1BF` |
| Global WRAM | $0B2C | 2 | Lines 112..159 use $9BB7+(((mask AND $30)>>2) OR modifier). | `80:C1C9`, `80:C1CE`, `80:C1D7` |
| Global WRAM | $0B2F | 2 | Lines 160..207 use $9BA7+((mask AND $C0)>>4). Lines 0..15 and 208..223 both use $9BA3. | `80:C197`, `80:C1E1`, `80:C1EB`, `80:C1F6` |
| Global WRAM | $0AD2 | 80 | Live table buffer. The interrupt-side move copies all 80 bytes when the shared mask is nonzero. This builder owns only its first 20. | `80:C16F`, `80:8416`, `80:8419`, `80:841C` |
| Interrupt D=0 | +$C3 | 1 | Enable mask assembled by rotating carries and copied to $420C. The first descriptor sets channel 7. | `80:8283`, `80:82B6`, `80:82C5`, `80:840C` |
| Stage select D=$1E48 | +$1E | 1 | All-eight flag. Starts zero, increments on full completion, and permits code 9 to replace the remembered selection. | `80:BCFD`, `80:C18A`, `80:BFDB` |
| ROM bank $86 | $9B8B | 8 | One-hot remap indexed by ordinary stage minus one. Stage order 1 through 8 yields $01,$80,$04,$08,$10,$40,$20,$02. The paired row order matches the regular cells of $9B93. | `80:C14A`, `80:C23E`, `80:BFD2` |
| DMA register bank | $4370 | 8 | Control byte at $4370, destination at $4371, table address at $4372..74 and data bank at $4377. The descriptor loop leaves $4375 and $4376 alone. | `80:8294`, `80:829A`, `80:82A0`, `80:82A6`, `80:82AC`, `80:82B2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:BCEF` | `F7 BC` | `80` | `80:BCF7` | `80:BCE0` | Stage-select phase 0 from program bank $80. |
| `80:BCF1` | `16 BE` | `80` | `80:BE16` | `80:BCE0` | Stage-select phase 2 from program bank $80. |
| `80:BCF3` | `4A BE` | `80` | `80:BE4A` | `80:BCE0` | Stage-select phase 4 from program bank $80. |
| `80:BCF5` | `68 BE` | `80` | `80:BE68` | `80:BCE0` | Stage-select phase 6 from program bank $80. |
| `80:BE71` | `87 BE` | `80` | `80:BE87` | `80:BE6E` | Confirmation offset $00 in bank $80. |
| `80:BE73` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Confirmation offset $02 in bank $80. |
| `80:BE75` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Confirmation offset $04 in bank $80. |
| `80:BE77` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Confirmation offset $06 in bank $80. |
| `80:BE79` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Confirmation offset $08 in bank $80. |
| `80:BE7B` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Confirmation offset $0A in bank $80. |
| `80:BE7D` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Confirmation offset $0C in bank $80. |
| `80:BE7F` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Confirmation offset $0E in bank $80. |
| `80:BE81` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Confirmation offset $10 in bank $80. |
| `80:BE83` | `00 BF` | `80` | `80:BF00` | `80:BE6E` | Confirmation offset $12 in bank $80. |
| `80:BE85` | `1F BF` | `80` | `80:BF1F` | `80:BE6E` | Confirmation offset $14 in bank $80. |
| `80:BDB5` | `8D C1` | `80` | `80:C18D` | `80:BDB4` | First list before offset selection. JSR uses program bank $80. |
| `80:BE17` | `8D C1` | `80` | `80:C18D` | `80:BE16` | Phase 2 list. JSR uses program bank $80. |
| `80:BFE5` | `8D C1` | `80` | `80:C18D` | `80:BFE4` | Cursor refresh. JSR uses program bank $80. |
| `80:BF01` | `8D C1` | `80` | `80:C18D` | `80:BF00` | Confirmation hold. JSR uses program bank $80. |
| `80:BF20` | `8D C1` | `80` | `80:C18D` | `80:BF1F` | Confirmation close. JSR uses program bank $80. |
| `80:BD10` | `3C C1` | `80` | `80:C13C` | `80:BD0F` | Progress and base descriptor setup. |
| `80:BD13` | `FF C1` | `80` | `80:C1FF` | `80:BD12` | Display control setup. |
| `80:BDB8` | `75 C3` | `80` | `80:C375` | `80:BDB7` | Allocate auxiliary descriptors. |
| `80:BDBD` | `FF C2` | `80` | `80:C2FF` | `80:BDBC` | Auxiliary step 7. |
| `80:BDC3` | `31 C2` | `80` | `80:C231` | `80:BDC2` | Compute initial offset. |
| `80:BE4D` | `4C BF` | `80` | `80:BF4C` | `80:BE4C` | Cursor state. |
| `80:BFE2` | `31 C2` | `80` | `80:C231` | `80:BFE1` | Update the selected-stage offset. |
| `80:83EB` | `F1 83` | `80` | `80:83F1` | `80:83E8` | Service zero handles the live copy. |
| `80:8405` | `E3 81` | `80` | `80:81E3` | `80:8404` | Channel refresh routine ending at $80:82C7. |
| `80:C195` | `A3 9B` | `86` | `86:9BA3` | `80:C194` | First constant source word. The indirect bank comes from $0AA7. |
| `80:C1F4` | `A3 9B` | `86` | `86:9BA3` | `80:C1F3` | Last constant source word, again under indirect bank $86. |
| `80:9544` | `50 95` | `80` | `80:9550` | `80:9541` | Global state zero routes through the admission gate. |
| `80:955D` | `CB 8B` | `80` | `80:8BCB` | `80:955C` | Clear prior descriptors. |
| `80:9577` | `D1 BC` | `80` | `80:BCD1` | `80:9576` | Enter stage-select logic. |
| `80:BF0A` | `75 C3` | `80` | `80:C375` | `80:BF09` | Prepare auxiliary descriptors at confirmation expiry. |
| `80:BF0F` | `FF C2` | `80` | `80:C2FF` | `80:BF0E` | Reset auxiliary pointers to step zero. |
| `80:BF34` | `FF C2` | `80` | `80:C2FF` | `80:BF33` | Incremental close step. |
| `80:BE29` | `FF C2` | `80` | `80:C2FF` | `80:BE28` | Decremental opening step. |
| `80:94E5` | `3F 95` | `80` | `80:953F` | `80:94DB` | Outer offset 2. |
| `80:8186` | `D9 83` | `80` | `80:83D9` | `80:8185` | Interrupt-side service selector. |
| `00:FFA5` | `68 81 80` | encoded | `80:8168` | `00:FFA4` | Full three-byte interrupt target, establishing program bank $80. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:C18D

Build six three-byte records, one terminating zero byte and one padding zero.

```asm
; Source    M   X   Instruction       Interpretation
80:C18D   8   8   REP #$20          ; Widen A without touching the 8-bit indices. The short X immediates and one-byte STX stores require X8.
80:C18F  16   8   LDX #$10
80:C191  16   8   STX $0B22         ; First count $10 at $0B22.
80:C194  16   8   LDA #$9BA3
80:C197  16   8   STA $0B23         ; Write the low address $9BA3 immediately after the count.
80:C19A  16   8   LDX #$30
80:C19C  16   8   STX $0B25         ; Four interior records each have a $30 count.
80:C19F  16   8   LDA $0D
80:C1A1  16   8   AND #$0003        ; Isolate the first two-bit field of direct-page +$0D.
80:C1A4  16   8   ASL A
80:C1A5  16   8   ASL A             ; The second word shift leaves carry clear for ADC because the masked input is 0..3.
80:C1A6  16   8   ADC #$9BA7
80:C1A9  16   8   STA $0B26         ; Store $9BA7 plus four times field 0.
80:C1AC  16   8   LDX #$30
80:C1AE  16   8   STX $0B28
80:C1B1  16   8   LDA $0D
80:C1B3  16   8   AND #$000C        ; Bits 2..3 are already scaled by four.
80:C1B6  16   8   ORA $0E           ; Word OR includes +$0F in the high byte. The next mask discards it.
80:C1B8  16   8   AND #$00FF
80:C1BB  16   8   CLC
80:C1BC  16   8   ADC #$9BB7        ; Carry was explicitly cleared. Add the low-byte union to $9BB7.
80:C1BF  16   8   STA $0B29
80:C1C2  16   8   LDX #$30
80:C1C4  16   8   STX $0B2B
80:C1C7  16   8   LDA $0D
80:C1C9  16   8   AND #$0030        ; Isolate bits 4..5, then shift down twice to retain the same four-byte spacing.
80:C1CC  16   8   LSR A
80:C1CD  16   8   LSR A
80:C1CE  16   8   ORA $0E           ; Combine with the same +$0E offset, using OR rather than arithmetic addition.
80:C1D0  16   8   AND #$00FF
80:C1D3  16   8   CLC
80:C1D4  16   8   ADC #$9BB7
80:C1D7  16   8   STA $0B2C         ; Write the second interior address using the $9BB7 base.
80:C1DA  16   8   LDX #$30
80:C1DC  16   8   STX $0B2E
80:C1DF  16   8   LDA $0D
80:C1E1  16   8   AND #$00C0        ; Mask bits 6..7 and shift down four times. The fourth outgoing bit is guaranteed zero.
80:C1E4  16   8   LSR A
80:C1E5  16   8   LSR A
80:C1E6  16   8   LSR A
80:C1E7  16   8   LSR A
80:C1E8  16   8   ADC #$9BA7
80:C1EB  16   8   STA $0B2F         ; Store $9BA7 plus four times field 3.
80:C1EE  16   8   LDX #$10
80:C1F0  16   8   STX $0B31         ; End with $10 and the initial address again.
80:C1F3  16   8   LDA #$9BA3
80:C1F6  16   8   STA $0B32         ; Repeat $9BA3. On return the accumulator low byte is $A3 and the hidden high byte $9B. With binary arithmetic N=1 and Z,C,V=0. Y, D and DB are unchanged.
80:C1F9  16   8   STZ $0B34         ; A is still wide. Clear both $0B34 and $0B35.
80:C1FC  16   8   SEP #$20          ; Return with A8, X8 and X=$10. The routine does not restore an arbitrary incoming M.
80:C1FE   8   8   RTS
```

### 80:BCD1

Stage-select dispatch installs direct page $1E48.

```asm
; Source    M   X   Instruction       Interpretation
80:BCD1   8   8   PHD               ; Push the earlier direct page.
80:BCD2   8   8   PEA $1E48
80:BCD5   8   8   PLD               ; PEA and PLD select $1E48 for all the stage-select fields below.
80:BCD6   8   8   LDA $04
80:BCD8   8   8   STA $22           ; Snapshot cursor column to +$22 and row to +$24.
80:BCDA   8   8   LDA $07
80:BCDC   8   8   STA $24
80:BCDE   8   8   LDX $01
80:BCE0   8   8   JSR ($BCEF,X)     ; The even phase byte indexes program-bank $80 words at $BCEF. Each handler returns with RTS.
80:BCE3   8   8   JSR $C262
80:BCE6   8   8   PLD               ; Restore D before the next long call.
80:BCE7   8   8   JSL $81808F
80:BCEB   8   8   JSR $D585
80:BCEE   8   8   RTS
```

### 80:BCF7

Phase zero initializes progress, cursor and the window mode.

```asm
; Source    M   X   Instruction       Interpretation
80:BCF7   8   8   LDA #$02
80:BCF9   8   8   STA $01           ; Set the next phase to 2.
80:BCFB   8   8   STZ $15
80:BCFD   8   8   STZ $1E           ; Clear the all-complete flag and the center-row offset.
80:BCFF   8   8   STZ $0E
80:BD01   8   8   STZ $18
80:BD03   8   8   STZ $16
80:BD05   8   8   STZ $17
80:BD07   8   8   LDA #$07
80:BD09   8   8   STA $0F           ; Start transition step at 7. Mode +$03 starts at zero.
80:BD0B   8   8   STZ $03
80:BD0D   8   8   STZ $14
80:BD0F   8   8   JSR $C13C         ; Read eight high-byte flags, set up the base HDMA channel and detect completion.
80:BD12   8   8   JSR $C1FF         ; Separate display control initializer. It follows the builder in ROM, without sharing an entry.
80:BD15   8   8   LDA $1F7A
80:BD18   8   8   BNE $80:BD1F      ; A zero stage is replaced by 1.
80:BD1A   8   8   LDA #$01
80:BD1C   8   8   STA $1F7A
80:BD1F   8   8   LDX $1E
80:BD21   8   8   BEQ $80:BD25
80:BD23   8   8   LDA #$09          ; All eight bits set overrides the initial selection with 9.
80:BD25   8   8   STA $1D           ; Record the last valid stage. Decrement to index DB:$9B79 and DB:$9B82 for column and row.
80:BD27   8   8   DEC A
80:BD28   8   8   TAX
80:BD29   8   8   LDA $9B79,X
80:BD2C   8   8   STA $04
80:BD2E   8   8   LDA $9B82,X
80:BD31   8   8   STA $07
80:BD33   8   8   LDX #$40
80:BD35   8   8   LDY #$CA
80:BD37   8   8   JSL $828000
80:BD3B   8   8   LDY #$18
80:BD3D   8   8   JSL $828011
80:BD41   8   8   LDA #$04
80:BD43   8   8   STA $1F11
80:BD46   8   8   STA $1F12
80:BD49   8   8   REP #$20
80:BD4B  16   8   STZ $05
80:BD4D  16   8   STZ $08
80:BD4F  16   8   STZ $00B6
80:BD52  16   8   STZ $00B4
80:BD55  16   8   PHD               ; Temporarily save $1E48. The following push and PLD select D=0 for intervening setup.
80:BD56  16   8   LDA #$0000
80:BD59  16   8   PHA
80:BD5A  16   8   PLD
80:BD5B  16   8   SEP #$20
```

### 80:BD98

An additional fifth call occurs during initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:BD98   8   8   PLD               ; Restore the stage-select direct page after temporary D=0.
80:BD99   8   8   LDY #$CE
80:BD9B   8   8   JSL $828011
80:BD9F   8   8   LDY #$00
80:BDA1   8   8   JSL $808BE4
80:BDA5   8   8   LDY #$06
80:BDA7   8   8   JSL $808BE4
80:BDAB   8   8   JSR $8100
80:BDAE   8   8   LDY #$0A
80:BDB0   8   8   JSL $808BE4
80:BDB4   8   8   JSR $C18D         ; Build with +$0E still zero before calculating the selected-stage variant.
80:BDB7   8   8   JSR $C375         ; Reserve four separate auxiliary descriptors.
80:BDBA   8   8   LDA #$07
80:BDBC   8   8   JSR $C2FF         ; Use transition step 7 for the auxiliary lists.
80:BDBF   8   8   JSR $8100
80:BDC2   8   8   JSR $C231         ; Only now update +$0E. A later builder visit consumes the change.
```

### 80:BE07

End of initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:BE07   8   8   LDA #$0F
80:BE09   8   8   STA $00B3
80:BE0C   8   8   LDA #$07
80:BE0E   8   8   STA $00C0         ; Set the display-control shadow to 7.
80:BE11   8   8   LDA #$03
80:BE13   8   8   STA $0C           ; Prime the three-visit interval.
80:BE15   8   8   RTS
```

### 80:BE16

Phase 2 rebuilds the list before testing its transition timer.

```asm
; Source    M   X   Instruction       Interpretation
80:BE16   8   8   JSR $C18D         ; Do this even when +$0C will remain nonzero.
80:BE19   8   8   DEC $0C           ; DEC supplies the branch flags, so the helper's Z is irrelevant.
80:BE1B   8   8   BNE $80:BE49
80:BE1D   8   8   LDA #$03
80:BE1F   8   8   STA $0C           ; Every third visit reload 3.
80:BE21   8   8   LDA $0F
80:BE23   8   8   BEQ $80:BE2C      ; When the pre-decrement step is zero, leave this phase.
80:BE25   8   8   DEC A
80:BE26   8   8   STA $0F           ; Otherwise reduce the step and update the other lists.
80:BE28   8   8   JSR $C2FF
80:BE2B   8   8   RTS
```

### 80:BE2C

Finish opening on the eighth timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
80:BE2C   8   8   LDA #$04
80:BE2E   8   8   STA $01           ; From step 7 the first seven expiries reduce to zero. The eighth selects phase 4, after 24 admitted phase-2 visits.
80:BE30   8   8   LDA #$17
80:BE32   8   8   STA $00C0
80:BE35   8   8   LDX $10
80:BE37   8   8   STZ $0AA1,X       ; Clear the four auxiliary enables at the saved byte displacements. Do not clear the base record.
80:BE3A   8   8   LDX $11
80:BE3C   8   8   STZ $0AA1,X
80:BE3F   8   8   LDX $12
80:BE41   8   8   STZ $0AA1,X
80:BE44   8   8   LDX $13
80:BE46   8   8   STZ $0AA1,X
80:BE49   8   8   RTS
```

### 80:BE4A

Phase 4 updates the cursor and then handles confirmation.

```asm
; Source    M   X   Instruction       Interpretation
80:BE4A   8   8   STZ $0A
80:BE4C   8   8   JSR $BF4C         ; The cursor routine always reaches the builder, even without movement.
80:BE4F   8   8   LDA $00AC
80:BE52   8   8   AND #$40
80:BE54   8   8   BNE $80:BE5D
80:BE56   8   8   LDA $00AC
80:BE59   8   8   AND #$80
80:BE5B   8   8   BEQ $80:BE60
80:BE5D   8   8   JSR $BFE8         ; Only after the rebuild, test the command associated with the current cell.
80:BE60   8   8   JSR $C0C9         ; Apply any remaining selection-dependent update.
80:BE63   8   8   JSL $818000
80:BE67   8   8   RTS
```

### 80:BE68

Phase 6 branches through an eleven-word confirmation table.

```asm
; Source    M   X   Instruction       Interpretation
80:BE68   8   8   JSL $818000
80:BE6C   8   8   LDX $02           ; Read +$02 as an even offset.
80:BE6E   8   8   JMP ($BE71,X)     ; Tail jump in program bank $80 keeps the dispatch return intact.
```

### 80:BE87

Confirmation substate 0.

```asm
; Source    M   X   Instruction       Interpretation
80:BE87   8   8   LDA #$02
80:BE89   8   8   STA $02           ; Move to substate 2.
80:BE8B   8   8   LDA #$2D
80:BE8D   8   8   JSL $8088CD
80:BE91   8   8   LDY #$04
80:BE93   8   8   JSR $8873
80:BE96   8   8   LDA #$04
80:BE98   8   8   STA $0C           ; Seed the first hold with four visits.
80:BE9A   8   8   RTS
```

### 80:BE9B

Odd-numbered entries in the first four pairs.

```asm
; Source    M   X   Instruction       Interpretation
80:BE9B   8   8   DEC $0C
80:BE9D   8   8   BNE $80:BED1      ; Wait until +$0C expires.
80:BE9F   8   8   INC $02           ; Advance the substate by two and set the next interval to one.
80:BEA1   8   8   INC $02
80:BEA3   8   8   LDA #$01
80:BEA5   8   8   STA $0C
80:BEA7   8   8   PHB               ; Preserve DB across the wide block transfers.
80:BEA8   8   8   REP #$30
80:BEAA  16  16   LDA #$01FF
80:BEAD  16  16   LDX #$0300
80:BEB0  16  16   LDY #$E000
80:BEB3  16  16   MVN $00,$7F
80:BEB6  16  16   LDA #$FFFF
80:BEB9  16  16   STA $000300
80:BEBD  16  16   LDA #$01FE
80:BEC0  16  16   LDX #$0300
80:BEC3  16  16   LDY #$0301
80:BEC6  16  16   MVN $00,$00
80:BEC9  16  16   SEP #$30
80:BECB   8   8   PLB               ; Restore DB and return in byte mode.
80:BECC   8   8   LDA #$01
80:BECE   8   8   STA $00A1
80:BED1   8   8   RTS
```

### 80:BED2

Alternating confirmation substate, repeated four times.

```asm
; Source    M   X   Instruction       Interpretation
80:BED2   8   8   DEC $0C
80:BED4   8   8   BNE $80:BEFF      ; Return while the one-visit delay is nonzero.
80:BED6   8   8   INC $02           ; Advance +$02 by two and normally reload four.
80:BED8   8   8   INC $02
80:BEDA   8   8   LDA #$04
80:BEDC   8   8   STA $0C
80:BEDE   8   8   PHB
80:BEDF   8   8   REP #$30
80:BEE1  16  16   LDA #$01FF
80:BEE4  16  16   LDX #$E000
80:BEE7  16  16   LDY #$0300
80:BEEA  16  16   MVN $7F,$00
80:BEED  16  16   SEP #$30
80:BEEF   8   8   PLB               ; Restore DB after the transfer.
80:BEF0   8   8   LDA #$01
80:BEF2   8   8   STA $00A1
80:BEF5   8   8   LDA $02
80:BEF7   8   8   CMP #$12          ; At the final transition to $12 replace the reload with 24.
80:BEF9   8   8   BCC $80:BEFF
80:BEFB   8   8   LDA #$18
80:BEFD   8   8   STA $0C
80:BEFF   8   8   RTS
```

### 80:BF00

Confirmation substate $12 waits 24 visits.

```asm
; Source    M   X   Instruction       Interpretation
80:BF00   8   8   JSR $C18D         ; Rebuild before every decrement.
80:BF03   8   8   DEC $0C
80:BF05   8   8   BNE $80:BF1E      ; On the expiry visit reset the auxiliary step and reserve auxiliary descriptors.
80:BF07   8   8   STZ $0F
80:BF09   8   8   JSR $C375
80:BF0C   8   8   LDA #$00
80:BF0E   8   8   JSR $C2FF
80:BF11   8   8   LDA #$07
80:BF13   8   8   STA $00C0
80:BF16   8   8   LDA #$03
80:BF18   8   8   STA $0C           ; Load 3 for the next substate, $14.
80:BF1A   8   8   INC $02
80:BF1C   8   8   INC $02
80:BF1E   8   8   RTS
```

### 80:BF1F

Confirmation substate $14 closes the transition.

```asm
; Source    M   X   Instruction       Interpretation
80:BF1F   8   8   JSR $C18D         ; Rebuild again before every timer check.
80:BF22   8   8   DEC $0C
80:BF24   8   8   BNE $80:BF4B
80:BF26   8   8   LDA #$03
80:BF28   8   8   STA $0C           ; Reload 3 and step up until 7.
80:BF2A   8   8   LDA $0F
80:BF2C   8   8   CMP #$07
80:BF2E   8   8   BCS $80:BF37      ; The expiry after attaining 7 is the transition visit.
80:BF30   8   8   INC A
80:BF31   8   8   STA $0F
80:BF33   8   8   JSR $C2FF         ; Other lists receive step values 1 through 7. +$0F cannot affect the masked center address.
80:BF36   8   8   RTS
```

### 80:BF37

Finish on the eighth substate-$14 expiry.

```asm
; Source    M   X   Instruction       Interpretation
80:BF37   8   8   INC $00D2         ; Increment global $00D2 twice, independent of the local state byte.
80:BF3A   8   8   INC $00D2
80:BF3D   8   8   STZ $00D3         ; Reset the next two global bytes.
80:BF40   8   8   STZ $00D4
80:BF43   8   8   LDA #$17
80:BF45   8   8   STA $00C0
80:BF48   8   8   STZ $00B3         ; Clear $00B3 on exit.
80:BF4B   8   8   RTS
```

### 80:C13C

Pack stage progress and test the initial HDMA descriptor.

```asm
; Source    M   X   Instruction       Interpretation
80:C13C   8   8   STZ $0D           ; Clear the complete packed mask, independent of the selected stage.
80:C13E   8   8   LDX #$0E
80:C140   8   8   LDA $1F88,X       ; Offsets $0E,$0C,...,0 give $1F96 down to $1F88 in steps of two.
80:C143   8   8   AND #$40
80:C145   8   8   BEQ $80:C14F      ; Only bit 6 of each byte contributes.
80:C147   8   8   TXA
80:C148   8   8   LSR A
80:C149   8   8   TAY
80:C14A   8   8   LDA $9B8B,Y       ; Lookup DB:$9B8B by X/2, ordered by stage number minus one.
80:C14D   8   8   TSB $0D           ; TSB accumulates the bit assigned to that stage.
80:C14F   8   8   DEX
80:C150   8   8   DEX
80:C151   8   8   BPL $80:C140
80:C153   8   8   LDX #$00          ; Start X at zero.
80:C155   8   8   LDA $0AA1,X
80:C158   8   8   BEQ $80:C160
80:C15A   8   8   TXA
80:C15B   8   8   CLC
80:C15C   8   8   ADC #$07          ; A becomes X+7. No TAX follows here.
80:C15E   8   8   BRA $80:C155      ; The branch reloads at unchanged X. $80:955C normally clears the first enable before initialization.
```

### 80:C160

Enable the base descriptor and detect completion.

```asm
; Source    M   X   Instruction       Interpretation
80:C160   8   8   INC $0AA1         ; Increment absolute $0AA1, consistent with X=0 on this path.
80:C163   8   8   LDA #$44
80:C165   8   8   STA $0AA2,X       ; $44 selects indirect HDMA mode 4.
80:C168   8   8   LDA #$26
80:C16A   8   8   STA $0AA3,X       ; Target $26 selects four consecutive window-position registers $2126..$2129.
80:C16D   8   8   LDA #$D2
80:C16F   8   8   STA $0AA4,X       ; Compose the live list pointer $00:0AD2 with three byte stores.
80:C172   8   8   LDA #$0A
80:C174   8   8   STA $0AA5,X
80:C177   8   8   LDA #$00
80:C179   8   8   STA $0AA6,X
80:C17C   8   8   LDA #$86
80:C17E   8   8   STA $0AA7,X       ; $86 supplies the separate data bank for every indirect word in the list.
80:C181   8   8   STZ $0B22         ; Clear the first count byte before the builder fills it.
80:C184   8   8   LDA $0D
80:C186   8   8   CMP #$FF
80:C188   8   8   BNE $80:C18C
80:C18A   8   8   INC $1E           ; Only mask $FF increments the all-complete flag.
80:C18C   8   8   RTS
```

### 80:C1FF

Neighboring display-control initializer.

```asm
; Source    M   X   Instruction       Interpretation
80:C1FF   8   8   LDA #$17
80:C201   8   8   STA $00C0         ; Initialize the layer-control shadow and then clear its companion.
80:C204   8   8   STZ $00C1
80:C207   8   8   STZ $2123
80:C20A   8   8   STZ $2124
80:C20D   8   8   STZ $00C6
80:C210   8   8   STZ $00C7
80:C213   8   8   LDA #$A0
80:C215   8   8   STA $2125         ; Write $A0 to $2125 and mirror it to $00C8.
80:C218   8   8   STA $00C8
80:C21B   8   8   LDA #$10
80:C21D   8   8   STA $00C9
80:C220   8   8   LDA #$83
80:C222   8   8   STA $00CA         ; Prepare the second color-math shadow. This entry does not regenerate the six-record list.
80:C225   8   8   LDA #$08
80:C227   8   8   STA $00CB
80:C22A   8   8   STA $00CC
80:C22D   8   8   STA $00CD
80:C230   8   8   RTS
```

### 80:C231

Select the alternate group for the two center bands.

```asm
; Source    M   X   Instruction       Interpretation
80:C231   8   8   STZ $0E           ; Always default the modifier to zero.
80:C233   8   8   LDA $03
80:C235   8   8   BNE $80:C249      ; Only mode zero can set the modifier.
80:C237   8   8   LDX $1D
80:C239   8   8   CPX #$09
80:C23B   8   8   BEQ $80:C249      ; Stage code 9 bypasses the bit lookup.
80:C23D   8   8   DEX
80:C23E   8   8   LDA $9B8B,X       ; For a regular remembered stage, lookup the same one-hot bit by stage minus one.
80:C241   8   8   AND $0D
80:C243   8   8   BEQ $80:C249      ; If the bit is absent leave the modifier zero.
80:C245   8   8   LDA #$10
80:C247   8   8   STA $0E           ; Set $10 when it is present. The builder ORs this into two offsets only.
80:C249   8   8   RTS
```

### 80:BF4C

Cursor horizontal input.

```asm
; Source    M   X   Instruction       Interpretation
80:BF4C   8   8   LDA $00AC
80:BF4F   8   8   BIT #$03
80:BF51   8   8   BEQ $80:BF84      ; No horizontal input skips to the vertical test.
80:BF53   8   8   AND #$01
80:BF55   8   8   BEQ $80:BF6D
80:BF57   8   8   LDA $04
80:BF59   8   8   INC A
80:BF5A   8   8   AND #$03          ; Increment and wrap the column modulo four.
80:BF5C   8   8   CMP #$02
80:BF5E   8   8   BNE $80:BF69
80:BF60   8   8   LDX $07
80:BF62   8   8   BEQ $80:BF69
80:BF64   8   8   CPX #$03
80:BF66   8   8   BEQ $80:BF69
80:BF68   8   8   INC A             ; Skip column 2 on a rightward crossing of an interior row.
80:BF69   8   8   STA $04
80:BF6B   8   8   BRA $80:BF81
```

### 80:BF6D

Left and upward movement.

```asm
; Source    M   X   Instruction       Interpretation
80:BF6D   8   8   LDA $04
80:BF6F   8   8   DEC A
80:BF70   8   8   AND #$03
80:BF72   8   8   CMP #$01
80:BF74   8   8   BNE $80:BF7F
80:BF76   8   8   LDX $07
80:BF78   8   8   BEQ $80:BF7F
80:BF7A   8   8   CPX #$03
80:BF7C   8   8   BEQ $80:BF7F
80:BF7E   8   8   DEC A             ; Skip column 1 on an interior row moving left.
80:BF7F   8   8   STA $04
80:BF81   8   8   LDA $00AC
80:BF84   8   8   AND #$0C          ; The no-horizontal branch still has the input byte in A.
80:BF86   8   8   BEQ $80:BFB6
80:BF88   8   8   AND #$08
80:BF8A   8   8   BEQ $80:BFA2
80:BF8C   8   8   LDA $07
80:BF8E   8   8   DEC A
80:BF8F   8   8   AND #$03
80:BF91   8   8   CMP #$01
80:BF93   8   8   BNE $80:BF9E
80:BF95   8   8   LDX $04
80:BF97   8   8   BEQ $80:BF9E
80:BF99   8   8   CPX #$03
80:BF9B   8   8   BEQ $80:BF9E
80:BF9D   8   8   DEC A             ; Wrap upward and skip row 1 in the interior columns.
80:BF9E   8   8   STA $07
80:BFA0   8   8   BRA $80:BFB6
```

### 80:BFA2

Downward movement and common cursor refresh.

```asm
; Source    M   X   Instruction       Interpretation
80:BFA2   8   8   LDA $07
80:BFA4   8   8   INC A
80:BFA5   8   8   AND #$03
80:BFA7   8   8   CMP #$02
80:BFA9   8   8   BNE $80:BFB4
80:BFAB   8   8   LDX $04
80:BFAD   8   8   BEQ $80:BFB4
80:BFAF   8   8   CPX #$03
80:BFB1   8   8   BEQ $80:BFB4
80:BFB3   8   8   INC A             ; Skip row 2 when moving down an interior column.
80:BFB4   8   8   STA $07
80:BFB6   8   8   LDA $04
80:BFB8   8   8   CMP $22
80:BFBA   8   8   BNE $80:BFC2
80:BFBC   8   8   LDA $07
80:BFBE   8   8   CMP $24
80:BFC0   8   8   BEQ $80:BFE1      ; Unchanged coordinates still reach both $C231 and $C18D.
80:BFC2   8   8   LDA #$2C
80:BFC4   8   8   JSL $8088CD
80:BFC8   8   8   INC $0A
80:BFCA   8   8   LDA $07
80:BFCC   8   8   ASL A
80:BFCD   8   8   ASL A
80:BFCE   8   8   CLC
80:BFCF   8   8   ADC $04
80:BFD1   8   8   TAX
80:BFD2   8   8   LDA $9B93,X       ; Use 4*row+column to read DB:$9B93. Regular stage pairs are 1/8, 3/4, 5/7 and 6/2 from top to bottom.
80:BFD5   8   8   BMI $80:BFE1      ; A negative entry retains the prior stage. Code 9 also requires +$1E.
80:BFD7   8   8   CMP #$09
80:BFD9   8   8   BNE $80:BFDF
80:BFDB   8   8   LDX $1E
80:BFDD   8   8   BEQ $80:BFE1
80:BFDF   8   8   STA $1D           ; Remember the eligible stage code.
80:BFE1   8   8   JSR $C231         ; Calculate the modifier before building, unlike the first setup call.
80:BFE4   8   8   JSR $C18D         ; Rebuild on every phase-4 cursor update.
80:BFE7   8   8   RTS
```

### 80:C24A

Neighboring mode switch.

```asm
; Source    M   X   Instruction       Interpretation
80:C24A   8   8   PHA
80:C24B   8   8   LDA $03
80:C24D   8   8   STA $14           ; Keep the prior mode in +$14.
80:C24F   8   8   INC A
80:C250   8   8   ASL A
80:C251   8   8   TAY
80:C252   8   8   JSL $808BE4
80:C256   8   8   PLA
80:C257   8   8   STA $03           ; Set the new mode from the caller's saved argument. The modifier is recalculated on a later cursor pass.
80:C259   8   8   ASL A
80:C25A   8   8   TAY
80:C25B   8   8   JSL $808BE4
80:C25F   8   8   STZ $16
80:C261   8   8   RTS
```

### 80:8281

End of $80:81E3. Prepare seven descriptor slots.

```asm
; Source    M   X   Instruction       Interpretation
80:8281   8  16   SEP #$30          ; Restore byte A and indices for the slot loop.
80:8283   8   8   STZ $C3           ; Start the HDMA enable mask at zero.
80:8285   8   8   LDX #$00
80:8287   8   8   LDY #$70          ; Y starts at $70, selecting channel 7 for descriptor zero.
80:8289   8   8   LDA $0AA1,X
80:828C   8   8   BNE $80:8291
80:828E   8   8   CLC               ; Inactive contributes a clear carry.
80:828F   8   8   BRA $80:82B6
```

### 80:8291

Copy active descriptor bytes to channel registers.

```asm
; Source    M   X   Instruction       Interpretation
80:8291   8   8   LDA $0AA2,X
80:8294   8   8   STA $4300,Y       ; First active descriptor writes DMAP7 at $4370.
80:8297   8   8   LDA $0AA3,X
80:829A   8   8   STA $4301,Y       ; BBAD7 receives $26 for the stage-select descriptor.
80:829D   8   8   LDA $0AA4,X
80:82A0   8   8   STA $4302,Y       ; Write the live table address low, high and bank to channel offsets 2, 3, 4.
80:82A3   8   8   LDA $0AA5,X
80:82A6   8   8   STA $4303,Y
80:82A9   8   8   LDA $0AA6,X
80:82AC   8   8   STA $4304,Y
80:82AF   8   8   LDA $0AA7,X
80:82B2   8   8   STA $4307,Y       ; Write the indirect bank to channel offset 7.
80:82B5   8   8   SEC
80:82B6   8   8   ROL $C3           ; Rotate activity into the mask.
80:82B8   8   8   TXA
80:82B9   8   8   CLC
80:82BA   8   8   ADC #$07
80:82BC   8   8   TAX               ; Advance descriptor X by 7 while channel Y descends by $10.
80:82BD   8   8   TYA
80:82BE   8   8   SEC
80:82BF   8   8   SBC #$10
80:82C1   8   8   TAY
80:82C2   8   8   BNE $80:8289
80:82C4   8   8   CLC
80:82C5   8   8   ROL $C3           ; A final clear carry leaves channel 0 disabled. Descriptor zero now occupies bit 7.
80:82C7   8   8   RTS
```

### 80:83D9

Interrupt-side service selection.

```asm
; Source    M   X   Instruction       Interpretation
80:83D9   8   8   LDX #$04
80:83DB   8   8   LDA $0BA5
80:83DE   8   8   BNE $80:83E8      ; A nonzero override forces index 4. Otherwise use $0BA1.
80:83E0   8   8   LDA $C2
80:83E2   8   8   STA $4200
80:83E5   8   8   LDX $0BA1
80:83E8   8   8   JMP ($83EB,X)     ; Index zero reads program-bank word $83EB.
```

### 80:83F1

Publish the staged descriptors to the live window list.

```asm
; Source    M   X   Instruction       Interpretation
80:83F1   8   8   STZ $0BA2
80:83F4   8   8   LDA #$60
80:83F6   8   8   STA $4207
80:83F9   8   8   STA $4209
80:83FC   8   8   LDA $0B9D
80:83FF   8   8   ORA $0BA0
80:8402   8   8   BNE $80:8421      ; If either $0B9D or $0BA0 is nonzero skip the channel refresh and copy.
80:8404   8   8   JSR $81E3         ; Install channel settings and form the enable mask.
80:8407   8   8   JSR $82C8
80:840A   8   8   LDA $C3
80:840C   8   8   STA $420C         ; Write the mask to $420C.
80:840F   8   8   BEQ $80:8421      ; When the mask is zero, skip the live copy.
80:8411   8   8   REP #$30
80:8413  16  16   LDX #$0B22        ; Block move source $00:0B22, destination $00:0AD2.
80:8416  16  16   LDY #$0AD2
80:8419  16  16   LDA #$004F        ; $004F means 80 bytes, larger than the builder's 20-byte write range.
80:841C  16  16   MVN $00,$00       ; MVN uses bank zero at both ends. The builder's terminator reaches $00:0AE4 and $00:0AE5.
80:841F  16  16   SEP #$30
80:8421   8   8   LDA $B3
80:8423   8   8   STA $2100
80:8426   8   8   BRA $80:844D
```

### 80:801B

Baseline data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Startup sets DB=$86 for absolute ROM lookups. The $80 JSR targets and indexed jumps use PBR.
```

### 80:953F

Select stage-selection versus later scene states.

```asm
; Source    M   X   Instruction       Interpretation
80:953F   8   8   LDX $D2
80:9541   8   8   JMP ($9544,X)     ; Read the program-bank word using the global displacement $D2.
```

### 80:9550

Stage-select route first-entry gate.

```asm
; Source    M   X   Instruction       Interpretation
80:9550   8   8   LDX $D3
80:9552   8   8   BNE $80:9576      ; A nonzero $D3 goes directly to the selector.
80:9554   8   8   INC $D3
80:9556   8   8   JSR $891B
80:9559   8   8   JSR $DB55
80:955C   8   8   JSR $8BCB         ; On first entry clear all HDMA descriptor enables.
80:955F   8   8   JSR $8A45
80:9562   8   8   LDA $1F9B
80:9565   8   8   BNE $80:9576      ; If $1F9B is nonzero, enter the selector. Otherwise the route below moves to global offset 2.
80:9567   8   8   STZ $1F7A
80:956A   8   8   STZ $1F99
80:956D   8   8   LDA #$02
80:956F   8   8   STA $D2
80:9571   8   8   STZ $D3
80:9573   8   8   STZ $D4
80:9575   8   8   RTS
```

### 80:9576

Stage-select route tail.

```asm
; Source    M   X   Instruction       Interpretation
80:9576   8   8   JMP $BCD1         ; Jump within bank $80 to the direct-page setup.
```

### 80:8BCB

Descriptor reset preceding normal stage-select setup.

```asm
; Source    M   X   Instruction       Interpretation
80:8BCB   8   8   STZ $0AA1         ; Clear the first enable before $C155 can test it. The remaining six enables are seven bytes apart.
80:8BCE   8   8   STZ $0AA8
80:8BD1   8   8   STZ $0AAF
80:8BD4   8   8   STZ $0AB6
80:8BD7   8   8   STZ $0ABD
80:8BDA   8   8   STZ $0AC4
80:8BDD   8   8   STZ $0ACB
80:8BE0   8   8   STZ $420C         ; Disable all hardware HDMA channels.
80:8BE3   8   8   RTS
```

### 84:AA06

Independent completion writer for ordinary stages.

```asm
; Source    M   X   Instruction       Interpretation
84:AA06   8   8   LDA $1F7A
84:AA09   8   8   CMP #$09
84:AA0B   8   8   BCS $84:AA3E      ; Stage values at least 9 branch elsewhere.
84:AA0D   8   8   DEC A             ; For stage s from 1 through 8, X=2*(s-1).
84:AA0E   8   8   ASL A
84:AA0F   8   8   TAX
84:AA10   8   8   LDA #$40
84:AA12   8   8   ORA $1F88,X
84:AA15   8   8   STA $1F88,X       ; Set bit 6 of the high byte that $80:C140 later tests. Preserve the other bits.
```

### 80:C952

Compare the X1 pause-exit test with stage-select progress.

```asm
; Source    M   X   Instruction       Interpretation
80:C952   8   8   LDA $1F7A
80:C955   8   8   BEQ $80:C965      ; Zero and values at least 9 take the failure path.
80:C957   8   8   CMP #$09
80:C959   8   8   BCS $80:C965
80:C95B   8   8   ASL A
80:C95C   8   8   TAX
80:C95D   8   8   LDA $1F86,X       ; $1F86+2*stage equals $1F88+2*(stage-1).
80:C960   8   8   AND #$40
80:C962   8   8   BEQ $80:C965      ; Bit 6 identifies ownership. Exit does not require a nonempty energy count.
80:C964   8   8   RTS
```

### 80:C965

Pause-exit rejection.

```asm
; Source    M   X   Instruction       Interpretation
80:C965   8   8   LDA #$74
80:C967   8   8   JSL $8088CD
80:C96B   8   8   LDA #$00          ; Return zero after the feedback request.
80:C96D   8   8   RTS
```

### 80:C059

Commit the chosen stage.

```asm
; Source    M   X   Instruction       Interpretation
80:C059   8   8   STA $1F7A         ; Write the chosen stage to $1F7A. The list builder itself never changes the stage.
80:C05C   8   8   INC $01           ; Advance phase 4 to 6, clear its substate and increment +$15.
80:C05E   8   8   INC $01
80:C060   8   8   STZ $02
80:C062   8   8   INC $15
80:C064   8   8   RTS
```

### 80:C2FF

Neighboring auxiliary pointer update uses a separate step index.

```asm
; Source    M   X   Instruction       Interpretation
80:C2FF   8   8   REP #$20
80:C301  16   8   PHB
80:C302  16   8   LDX #$7F
80:C304  16   8   PHX
80:C305  16   8   PLB               ; Temporarily set DB=$7F and preserve the input step.
80:C306  16   8   PHA
80:C307  16   8   AND #$00FF
80:C30A  16   8   ASL A
80:C30B  16   8   ASL A
80:C30C  16   8   ASL A
80:C30D  16   8   ASL A
80:C30E  16   8   ASL A
80:C30F  16   8   ADC #$9EA2        ; $9EA2 plus 32 times the step, stored in fourteen strided word positions starting at $7F:D001.
80:C312  16   8   STA $D001
80:C315  16   8   STA $D004
80:C318  16   8   STA $D007
80:C31B  16   8   STA $D00A
80:C31E  16   8   STA $D00D
80:C321  16   8   STA $D010
80:C324  16   8   STA $D013
80:C327  16   8   STA $D016
80:C32A  16   8   STA $D019
80:C32D  16   8   STA $D01C
80:C330  16   8   STA $D01F
80:C333  16   8   STA $D022
80:C336  16   8   STA $D025
80:C339  16   8   STA $D028
80:C33C  16   8   PLA
80:C33D  16   8   AND #$00FF
80:C340  16   8   ASL A
80:C341  16   8   ASL A
80:C342  16   8   ASL A
80:C343  16   8   ASL A
80:C344  16   8   ADC #$9FA2        ; $9FA2 plus 16 times the step for the second list at $7F:D101.
80:C347  16   8   STA $D101
80:C34A  16   8   STA $D104
80:C34D  16   8   STA $D107
80:C350  16   8   STA $D10A
80:C353  16   8   STA $D10D
80:C356  16   8   STA $D110
80:C359  16   8   STA $D113
80:C35C  16   8   STA $D116
80:C35F  16   8   STA $D119
80:C362  16   8   STA $D11C
80:C365  16   8   STA $D11F
80:C368  16   8   STA $D122
80:C36B  16   8   STA $D125
80:C36E  16   8   STA $D128
80:C371  16   8   PLB               ; Restore DB and return with byte registers.
80:C372  16   8   SEP #$30
80:C374   8   8   RTS
```

### 80:C375

Auxiliary descriptor search, first iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:C375   8   8   PHP
80:C376   8   8   PHB
80:C377   8   8   SEP #$30
80:C379   8   8   LDX #$00
80:C37B   8   8   LDA $0AA1,X
80:C37E   8   8   BEQ $80:C387      ; A free slot reaches allocation.
80:C380   8   8   TXA
80:C381   8   8   CLC
80:C382   8   8   ADC #$07
80:C384   8   8   TAX               ; Unlike $C15E, this path copies X+7 back to X before retrying.
80:C385   8   8   BRA $80:C37B
```

### 80:C387

Keep the first auxiliary offset and scan for the second.

```asm
; Source    M   X   Instruction       Interpretation
80:C387   8   8   STX $10           ; Remember the byte offset in +$10. The other iterations write +$11 through +$13.
80:C389   8   8   INC $0AA1,X
80:C38C   8   8   REP #$30
80:C38E  16  16   TXA
80:C38F  16  16   CLC
80:C390  16  16   ADC #$0AA1
80:C393  16  16   INC A
80:C394  16  16   TAY
80:C395  16  16   LDX #$A022
80:C398  16  16   LDA #$0005
80:C39B  16  16   MVN $86,$00       ; Copy six control bytes from bank $86 after the enable field.
80:C39E  16  16   SEP #$30
80:C3A0   8   8   LDX #$00
80:C3A2   8   8   LDA $0AA1,X
80:C3A5   8   8   BEQ $80:C3AE
80:C3A7   8   8   TXA
80:C3A8   8   8   CLC
80:C3A9   8   8   ADC #$07
80:C3AB   8   8   TAX
80:C3AC   8   8   BRA $80:C3A2
```

### 80:C3AE

Second auxiliary allocation and third search.

```asm
; Source    M   X   Instruction       Interpretation
80:C3AE   8   8   STX $11           ; Save +$11 for later release.
80:C3B0   8   8   INC $0AA1,X
80:C3B3   8   8   REP #$30
80:C3B5  16  16   TXA
80:C3B6  16  16   CLC
80:C3B7  16  16   ADC #$0AA1
80:C3BA  16  16   INC A
80:C3BB  16  16   TAY
80:C3BC  16  16   LDX #$A028
80:C3BF  16  16   LDA #$0005
80:C3C2  16  16   MVN $86,$00
80:C3C5  16  16   SEP #$30
80:C3C7   8   8   LDX #$00
80:C3C9   8   8   LDA $0AA1,X
80:C3CC   8   8   BEQ $80:C3D5
80:C3CE   8   8   TXA
80:C3CF   8   8   CLC
80:C3D0   8   8   ADC #$07
80:C3D2   8   8   TAX
80:C3D3   8   8   BRA $80:C3C9
```

### 80:C3D5

Third auxiliary allocation and fourth search.

```asm
; Source    M   X   Instruction       Interpretation
80:C3D5   8   8   STX $12           ; Save +$12 for later release.
80:C3D7   8   8   INC $0AA1,X
80:C3DA   8   8   REP #$30
80:C3DC  16  16   TXA
80:C3DD  16  16   CLC
80:C3DE  16  16   ADC #$0AA1
80:C3E1  16  16   INC A
80:C3E2  16  16   TAY
80:C3E3  16  16   LDX #$A02E
80:C3E6  16  16   LDA #$0005
80:C3E9  16  16   MVN $86,$00
80:C3EC  16  16   SEP #$30
80:C3EE   8   8   LDX #$00
80:C3F0   8   8   LDA $0AA1,X
80:C3F3   8   8   BEQ $80:C3FC
80:C3F5   8   8   TXA
80:C3F6   8   8   CLC
80:C3F7   8   8   ADC #$07
80:C3F9   8   8   TAX
80:C3FA   8   8   BRA $80:C3F0
```

### 80:C3FC

Final auxiliary allocation and count initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:C3FC   8   8   STX $13           ; Save +$13. All four searches assume an available descriptor.
80:C3FE   8   8   INC $0AA1,X
80:C401   8   8   REP #$30
80:C403  16  16   TXA
80:C404  16  16   CLC
80:C405  16  16   ADC #$0AA1
80:C408  16  16   INC A
80:C409  16  16   TAY
80:C40A  16  16   LDX #$A034
80:C40D  16  16   LDA #$0005
80:C410  16  16   MVN $86,$00
80:C413  16  16   SEP #$30
80:C415   8   8   LDA #$7F
80:C417   8   8   PHA
80:C418   8   8   PLB               ; Use WRAM bank $7F for two lists with fourteen $90 counts each.
80:C419   8   8   LDA #$90
80:C41B   8   8   LDX #$27
80:C41D   8   8   STA $D000,X
80:C420   8   8   STA $D100,X
80:C423   8   8   DEX
80:C424   8   8   DEX
80:C425   8   8   DEX
80:C426   8   8   BPL $80:C41D
80:C428   8   8   STZ $D02A         ; Terminate both lists at offset $2A.
80:C42B   8   8   STZ $D12A
80:C42E   8   8   PLB
80:C42F   8   8   PLP               ; Restore flags after DB.
```

### 80:C430

Return to the transition caller.

```asm
; Source    M   X   Instruction       Interpretation
80:C430   8   8   RTS               ; Byte widths restored for both call sites.
```

### 80:94D1

Outer control loop.

```asm
; Source    M   X   Instruction       Interpretation
80:94D1   8   8   STZ $D1
80:94D3   8   8   STZ $D2
80:94D5   8   8   STZ $D3
80:94D7   8   8   STZ $D4
80:94D9   8   8   LDX $D1
80:94DB   8   8   JSR ($94E3,X)     ; Index 2 reads $80:94E5 and reaches the $D2 dispatch.
80:94DE   8   8   JSR $8100
80:94E1   8   8   BRA $80:94D9      ; Each pass returns to the outer index read.
```

### 80:8168

Interrupt entry and register context.

```asm
; Source    M   X   Instruction       Interpretation
80:8168   8   8   REP #$38          ; Force wide registers and binary arithmetic before saving the interrupted context.
80:816A  16  16   PHA
80:816B  16  16   PHX
80:816C  16  16   PHY
80:816D  16  16   PHD
80:816E  16  16   PHB
80:816F  16  16   LDA #$0000
80:8172  16  16   TCD               ; D=0 during the HDMA channel pass.
80:8173  16  16   PHK
80:8174  16  16   PLB               ; Set DB from PBR, then force byte widths.
80:8175  16  16   SEP #$30
80:8177   8   8   STZ $1E08
80:817A   8   8   INC $0B9E
80:817D   8   8   LDA $4210
80:8180   8   8   LDA #$80
80:8182   8   8   STA $2100
80:8185   8   8   JSR $83D9         ; Call the interrupt-side selector.
```

### 80:81E3

Preceding part of the same channel update.

```asm
; Source    M   X   Instruction       Interpretation
80:81E3   8   8   REP #$10          ; The first phase uses 16-bit indices and byte A.
80:81E5   8  16   STZ $4300
80:81E8   8  16   STZ $4304
80:81EB   8  16   STZ $2102
80:81EE   8  16   STZ $2103
80:81F1   8  16   LDA #$04
80:81F3   8  16   STA $4301
80:81F6   8  16   LDY #$0700
80:81F9   8  16   STY $4302
80:81FC   8  16   LDY #$0220
80:81FF   8  16   STY $4305
80:8202   8  16   LDA #$01
80:8204   8  16   STA $420B
80:8207   8  16   LDA $A1
80:8209   8  16   BEQ $80:8226      ; Both paths reach the register-shadow copies at $8226.
80:820B   8  16   STZ $2121
80:820E   8  16   LDA #$22
80:8210   8  16   STA $4301
80:8213   8  16   LDY #$0300
80:8216   8  16   STY $4302
80:8219   8  16   LDY #$0200
80:821C   8  16   STY $4305
80:821F   8  16   LDA #$01
80:8221   8  16   STA $420B
80:8224   8  16   STZ $A1
80:8226   8  16   LDA $B4
80:8228   8  16   STA $210D
80:822B   8  16   LDA $B5
80:822D   8  16   STA $210D
80:8230   8  16   LDA $B6
80:8232   8  16   STA $210E
80:8235   8  16   LDA $B7
80:8237   8  16   STA $210E
80:823A   8  16   LDA $B8
80:823C   8  16   STA $210F
80:823F   8  16   LDA $B9
80:8241   8  16   STA $210F
80:8244   8  16   LDA $BA
80:8246   8  16   STA $2110
80:8249   8  16   LDA $BB
80:824B   8  16   STA $2110
80:824E   8  16   LDA $BC
80:8250   8  16   STA $2111
80:8253   8  16   LDA $BD
80:8255   8  16   STA $2111
80:8258   8  16   LDA $BE
80:825A   8  16   STA $2112
80:825D   8  16   LDA $BF
80:825F   8  16   STA $2112
80:8262   8  16   LDA $C9
80:8264   8  16   STA $2130         ; Apply shadow $C9 before the descriptor pass.
80:8267   8  16   LDA $CA
80:8269   8  16   STA $2131
80:826C   8  16   LDA $CB
80:826E   8  16   ORA #$20
80:8270   8  16   STA $2132
80:8273   8  16   LDA $CC
80:8275   8  16   ORA #$40
80:8277   8  16   STA $2132
80:827A   8  16   LDA $CD
80:827C   8  16   ORA #$80
80:827E   8  16   STA $2132         ; Fall through into SEP #$30 at $8281.
```

### 00:FFA4

NMI vector trampoline at native vector $00:FFEA.

```asm
; Source    M   X   Instruction       Interpretation
00:FFA4   8   8   JML $808168       ; The vector word is $FFA4. This bank-zero mirror jumps long to bank $80. Widths shown are illustrative because JML is fixed length.
```

## Sources

- `docs/parity/native-code/x1/x1-stage-route.md`
- `tools/bizhawk/tests/test_mmx1_stage_route.py`
- `XSharpShared/Graphics/Snes/SnesHdmaTable.cs`
- `XSharpShared/Engine/Menus/X1PauseMenuRaster.cs`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp.Tests/NativeStageExitTests.cs`
- `docs/native-pause-menus.md`

## Open questions

- Static X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The existing route review in XSharp and HunterBaseStudio lists four $C18D callers. The fifth at $80:BDB4 builds with a cleared modifier before $80:BDC2 computes it. Visibility of that first version depends on the interrupt schedule. Visit counts here are not measured frames.
- XSharp's SnesHdmaTable.Decode consumes direct data bytes and X1PauseMenuRaster passes two bytes per transfer. This stage-select list has indirect pointers with four-byte targets. Treating its two-byte words as inline window values would lose the bank and the transfer mode. No underlying window payloads were extracted.
- NativeStageExitRules.RequiredWeaponSlot matches the stage-to-weapon identity for stages 1 through 8. The selector applies an additional row permutation after testing ownership. The route fixture's cursor grid supports this ordering, without verifying hardware window publication. No live display, host parity or exceptional occupied-base behavior is asserted.
- Static arithmetic over 256 masks and both modifier values gives 512 distinct interior-address tuples. These are input combinations for the helper. Some require a modifier the ordinary stage-selection gate would never generate.
