# X2 — Ostrich transfer and restart load the same base before selector two

X2 USA, $01:CC88 at headerless file offset $00CC88. B85 and B89. The rocket reaches the upper threshold after 64 visits in the selected post-braking state. Both palette calls complete before the first player or camera coordinate changes. Checkpoint three supplies the same effective inputs to the two writers despite different camera settings, object selector and checkpoint ID.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00A1 | 2 | Request counter. Only its low byte is reset by the first service. | `01:8069`, `00:B236` |
| Low WRAM | $0300 | 256 | Lower 128 entries, including the leading entry of each row. | `01:805A`, `00:B224` |
| Low WRAM | $1F1A | 1 | Dynamic selector. | `00:9D8A`, `01:CC8E`, `00:B1DF` |
| Low WRAM | $1FAD | 1 | Stage seven. | `00:9E66`, `00:B1EB` |
| Low WRAM | $1FB4 | 1 | Current checkpoint. The rocket uses a transient value of one. | `01:CC83` |
| Low WRAM | $09DD | 2 | Integer player X. | `01:CC97`, `01:CCA2` |
| Low WRAM | $09E0 | 2 | Integer player Y. | `01:CCA8` |
| Low WRAM | $1E5D | 2 | Camera left coordinate. | `01:CC9B`, `01:CCAE` |
| Low WRAM | $1E60 | 2 | Camera top coordinate. | `01:CCB1` |
| Low WRAM | $1E6E | 2 | Requested minimum left coordinate. | `01:CCB7` |
| Low WRAM | $1E66 | 2 | Current minimum left coordinate. | `01:CCBA` |
| Actor direct page | +$03 | 1 | Inner phase displacement. | `01:CC7B` |
| Actor direct page | +$33 | 1 | Two-visit countdown. | `01:CC61`, `01:CC67` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:CC89` | `11 80 01` | encoded | `01:8011` | `01:CC88` | The actor requests the complete base. |
| `01:CC92` | `A8 B1 00` | encoded | `00:B1A8` | `01:CC91` | Follow with the dynamic writer via its long wrapper. |
| `01:CCD8` | `10 CD 01` | encoded | `01:CD10` | `01:CCD7` | Common actor tail. |
| `00:9D79` | `90 E6` | `00` | `00:E690` | `00:9D78` | Compute the checkpoint offset. |
| `00:9E6F` | `11 80 01` | encoded | `01:8011` | `00:9E6E` | Use the same complete base on restart. |
| `00:9E83` | `E2 E5` | `00` | `00:E5E2` | `00:9E82` | Apply the checkpoint camera record. |
| `00:9F2B` | `B2 B1` | `00` | `00:B1B2` | `00:9F2A` | Apply the dynamic selector directly from the stage loader. |
| `00:B1AE` | `B2 B1` | `00` | `00:B1B2` | `00:B1AD` | Apply the same selector inside the actor call. |
| `06:81E8` | `8F 84` | `06` | `06:848F` | `01:8021` | Both callers dereference the same bank-six list. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:CC61

Finish the ascent, then rebase before leaving the rocket actor.

```asm
; Source    M   X   Instruction       Interpretation
01:CC61   8   8   DEC $33           ; The initial branch and its successor precede the first of 62 countdown visits.
01:CC63   8   8   BNE $01:CCD7      ; Every odd countdown visit reaches the common tail directly.
01:CC65   8   8   LDA #$02
01:CC67   8   8   STA $33
01:CC69   8   8   INC $00CB
01:CC6C   8   8   INC $00CC
01:CC6F   8   8   INC $00CD
01:CC72   8   8   LDA $00CB
01:CC75   8   8   CMP #$1F          ; The 31st increment reaches the transfer threshold.
01:CC77   8   8   BNE $01:CCD7
01:CC79   8   8   LDA #$06
01:CC7B   8   8   STA $03           ; Use inner offset six on the next visit.
01:CC7D   8   8   LDA #$40
01:CC7F   8   8   TSB $35
01:CC81   8   8   LDA #$01
01:CC83   8   8   STA $1FB4         ; Write checkpoint one before either call. The stage 07 body writes three in a separate path.
01:CC86   8   8   LDY #$6E          ; From X8 the resulting Y is $006E at the directory lookup.
01:CC88   8   8   JSL $018011       ; First restore all eight rows. This also replaces the low request byte with one.
01:CC8C   8   8   LDA #$02
01:CC8E   8   8   STA $1F1A         ; Assign selector two, independent of the last crossing in the silo.
01:CC91   8   8   JSL $00B1A8       ; Then overwrite rows one and six via the direct-page wrapper.
01:CC95   8   8   REP #$20
01:CC97  16   8   LDA $09DD
01:CC9A  16   8   SEC
01:CC9B  16   8   SBC $1E5D         ; Subtract the old left coordinate from player X. The tested displacement is 143.
01:CC9E  16   8   CLC
01:CC9F  16   8   ADC #$1760
01:CCA2  16   8   STA $09DD         ; The rebased player X is 6127.
01:CCA5  16   8   LDA #$0060
01:CCA8  16   8   STA $09E0         ; The transfer starts the player at Y 96.
01:CCAB  16   8   LDA #$1760
01:CCAE  16   8   STA $1E5D         ; The camera starts at X 5984.
01:CCB1  16   8   STZ $1E60         ; Initial Y is zero, well above the checkpoint view.
01:CCB4  16   8   LDA #$17A0
01:CCB7  16   8   STA $1E6E         ; Request minimum X 6048.
01:CCBA  16   8   STZ $1E66         ; The current minimum is still zero.
01:CCBD  16   8   LDA #$1E00
01:CCC0  16   8   STA $1E70         ; Request maximum X 7680.
01:CCC3  16   8   STA $1E68         ; Publish that maximum immediately.
01:CCC6  16   8   STZ $1E78
01:CCC9  16   8   STZ $1E6A
01:CCCC  16   8   LDA #$0318
01:CCCF  16   8   STA $1E7E         ; Request bottom Y 792.
01:CCD2  16   8   STA $1E6C         ; This maximum also takes effect immediately.
01:CCD5  16   8   SEP #$20
01:CCD7   8   8   JML $01CD10       ; Resume the common actor tail with byte registers.
```

### 00:9D6E

Compare records two and three at the stage loader.

```asm
; Source    M   X   Instruction       Interpretation
00:9D6E   8   8   REP #$10          ; The isolated checkpoint trial enters with byte indexes and widens them here.
00:9D70   8  16   LDA #$09
00:9D72   8  16   STA $00CF
00:9D75   8  16   STZ $09D1
00:9D78   8  16   JSR $E690         ; Resolve the physical record using stage and checkpoint.
00:9D7B   8  16   LDA $A4C5,X
00:9D7E   8  16   STA $1F18         ; Object selector nine in record two, zero in three.
00:9D81   8  16   LDA $A4C6,X
00:9D84   8  16   STA $1F19         ; Background selector zero in both.
00:9D87   8  16   LDA $A4C7,X       ; For record three this reads $06:AA18.
00:9D8A   8  16   STA $1F1A         ; Selector four in record two, two in three.
00:9D8D   8  16   LDA $A4C8,X
00:9D90   8  16   STA $1F1B         ; The fourth selector changes from two to zero.
00:9D93   8  16   SEP #$10          ; Restore byte indexes before the resource jobs.
```

### 00:9E66

A separate stage setup window computes the same base request.

```asm
; Source    M   X   Instruction       Interpretation
00:9E66   8   8   LDA $1FAD
00:9E69   8   8   ASL A             ; Double the stage, producing 14.
00:9E6A   8   8   CLC
00:9E6B   8   8   ADC #$60          ; Add 96 for the map palette group.
00:9E6D   8   8   TAY
00:9E6E   8   8   JSL $018011       ; The same service receives $006E with direct page zero.
```

### 00:9E82

Record three also supplies a distinct camera.

```asm
; Source    M   X   Instruction       Interpretation
00:9E82   8   8   JSR $E5E2         ; The separate camera check obtains left 6056, top 792, background (0,256) and mode $0C.
```

### 00:9F2A

The checkpoint writer enters directly with D zero.

```asm
; Source    M   X   Instruction       Interpretation
00:9F2A   8   8   JSR $B1B2         ; After the intervening resource work, apply the selector in $1F1A.
```

### 01:8011

The two callers use byte accumulator and index registers on entry.

```asm
; Source    M   X   Instruction       Interpretation
01:8011   8   8   PHP               ; Save the caller status.
01:8012   8   8   PHD               ; Save zero or the rocket page.
01:8013   8   8   SEP #$20
01:8015   8   8   REP #$10          ; Widen the already zero-extended Y.
01:8017   8  16   STZ $0002
01:801A   8  16   STZ $0003
01:801D   8  16   PEA $0000
01:8020   8  16   PLD               ; Switch to direct page zero.
01:8021   8  16   LDA $817A,Y       ; Read the pointer at $06:81E8 with DBR six.
01:8024   8  16   STA $10
01:8026   8  16   LDA $817B,Y
01:8029   8  16   STA $11
01:802B   8  16   LDA #$05          ; Use source bank five.
01:802D   8  16   STA $16
01:802F   8  16   STZ $01
01:8031   8  16   SEP #$30
01:8033   8   8   LDY #$00
01:8035   8   8   LDA ($10),Y       ; Fetch a count or the list terminator.
01:8037   8   8   BEQ $01:8067
01:8039   8   8   STA $00
01:803B   8   8   INY
01:803C   8   8   REP #$31          ; Switch to word reads and offsets without retaining carry.
01:803E  16  16   LDA ($10),Y
01:8040  16  16   STA $14
01:8042  16  16   INY
01:8043  16  16   INY
01:8044  16  16   LDA ($10),Y
01:8046  16  16   AND #$00FF        ; Use only the destination byte.
01:8049  16  16   ASL A
01:804A  16  16   CLC
01:804B  16  16   ADC $02           ; Include the zero offset set by this entry.
01:804D  16  16   TAX
01:804E  16  16   LDA $10
01:8050  16  16   ADC #$0004        ; Advance the descriptor cursor past four bytes.
01:8053  16  16   STA $10
01:8055  16  16   LDY #$0000
01:8058  16  16   LDA [$14],Y
01:805A  16  16   STA $0300,X       ; The stage 07 call makes 128 word stores at $0300 through $03FE.
01:805D  16  16   INY
01:805E  16  16   INY
01:805F  16  16   INX
01:8060  16  16   INX
01:8061  16  16   DEC $00
01:8063  16  16   BNE $01:8058      ; The word count reaches zero before checking the next descriptor.
01:8065  16  16   BRA $01:8031
```

### 01:8067

Mark the new base request even after several marker crossings.

```asm
; Source    M   X   Instruction       Interpretation
01:8067   8   8   LDA #$01
01:8069   8   8   STA $A1           ; Byte store. The test begins with request word four or five and now reaches one.
01:806B   8   8   PLD               ; Restore D before P.
01:806C   8   8   PLP
```

### 01:806D

Return from the first service.

```asm
; Source    M   X   Instruction       Interpretation
01:806D   8   8   RTL               ; Both selected callers restore M8 and X8.
```

### 00:B1A8

Only the actor uses the long wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:B1A8   8   8   PHD               ; Save the rocket slot.
00:B1A9   8   8   PEA $0000
00:B1AC   8   8   PLD               ; Use direct page zero as in the stage loader.
00:B1AD   8   8   JSR $B1B2         ; Common dynamic writer.
00:B1B0   8   8   PLD               ; Restore the slot before the coordinate changes.
00:B1B1   8   8   RTL
```

### 00:B1B2

There is no inventory-dependent adjustment in this entry.

```asm
; Source    M   X   Instruction       Interpretation
00:B1B2   8   8   PHP
00:B1B3   8   8   REP #$30          ; Use word accumulator and indexes.
00:B1B5  16  16   STZ $02
00:B1B7  16  16   BRA $00:B1DF      ; Skip the adjacent displacement calculation.
```

### 00:B1DF

Apply only the two descriptors selected for this arena.

```asm
; Source    M   X   Instruction       Interpretation
00:B1DF  16  16   LDA $1F1A         ; High byte can hold a different fourth selector.
00:B1E2  16  16   AND #$00FF
00:B1E5  16  16   ASL A             ; Twice selector two gives four.
00:B1E6  16  16   CLC
00:B1E7  16  16   ADC $02
00:B1E9  16  16   STA $00
00:B1EB  16  16   LDA $1FAD
00:B1EE  16  16   AND #$00FF
00:B1F1  16  16   ASL A
00:B1F2  16  16   TAY
00:B1F3  16  16   LDA $9DD1,Y       ; Stage seven uses the relative word at $06:9DDF.
00:B1F6  16  16   CLC
00:B1F7  16  16   ADC $00
00:B1F9  16  16   TAY
00:B1FA  16  16   LDA $9DD1,Y       ; The directory and list offsets have the same base.
00:B1FD  16  16   TAY
00:B1FE  16  16   LDA $9DD1,Y
00:B201  16  16   CMP #$FFFF
00:B204  16  16   BEQ $00:B236      ; A terminal word ends the loop after the two copies.
00:B206  16  16   STA $10
00:B208  16  16   LDA #$0005
00:B20B  16  16   STA $12
00:B20D  16  16   LDA $9DD3,Y       ; The effective destination indexes are 16 and 96.
00:B210  16  16   AND #$00FF
00:B213  16  16   ASL A
00:B214  16  16   TAX
00:B215  16  16   PEA $0605
00:B218  16  16   PLB               ; Switch DBR to five.
00:B219  16  16   PHY
00:B21A  16  16   LDA #$0010
00:B21D  16  16   STA $02           ; Count sixteen words per row.
00:B21F  16  16   LDY #$0000
00:B222  16  16   LDA ($10),Y
00:B224  16  16   STA $0300,X       ; Overwrite $0320 through $033F, then $03C0 through $03DF.
00:B227  16  16   INX
00:B228  16  16   INX
00:B229  16  16   INY
00:B22A  16  16   INY
00:B22B  16  16   DEC $02
00:B22D  16  16   BNE $00:B222
00:B22F  16  16   PLY
00:B230  16  16   INY
00:B231  16  16   INY
00:B232  16  16   INY
00:B233  16  16   PLB               ; Restore DBR six for the next descriptor.
00:B234  16  16   BRA $00:B1FE
```

### 00:B236

The second request sees the newly replaced low byte.

```asm
; Source    M   X   Instruction       Interpretation
00:B236  16  16   INC $00A1         ; Word increment to two. The high byte was zero in both trials.
00:B239  16  16   PLP
```

### 00:B23A

Return to the direct caller or the wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:B23A   8   8   RTS               ; Both selected calls restore byte registers.
```

## Sources

- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-dynamic-trigger.md`
- `docs/parity/native-code/x2/x2-shared-01cc61.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `tools/parity/native_stage_palettes.py`
- `tools/parity/test_x2_bank01_rocket.py`
- `tools/parity/test_x2_ostrich_transfer.py`

## Open questions

- The input controls use selected marker crossings and the measured post-braking state. All 64 subsequent visits run the actor. Other actors, interrupts, independent resource jobs, animated overlays, background page residency and presentation are outside the comparison.
- In the isolated projection from selectors six and seven, applying only the dynamic mask $42 leaves 70 and 80 mismatched nontransparent positions respectively. The CPU writes the complete base first and agrees with the checkpoint at all 128 projected positions.
