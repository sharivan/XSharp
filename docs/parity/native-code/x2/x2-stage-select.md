# X2 — Stage Select cursor, map movement and stage handoff

X2 USA uses a byte offset into ten nine-byte records. A two-row cursor wraps by row or column. A confirmation mask wins over directions. Eight bit-6 weapon flags change the initial offset, access to the lower middle slot and the map transition. The upper middle slot toggles a flag. The lower middle converts the variant to a stage. Map and cursor controllers run before input, so reproducing the order matters for XSharp. Static decode with the usual low WRAM mirrors, decimal mode clear and DBR $06 as set at $00:803B. The active path uses M8/X8, reinforced by SEP in the cursor wrappers and the two outcomes of the final helper. No live comparison.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $00AD | 1 | Selector input masks in priority order are $D0 for confirmation, then $08 up, $04 down, $02 left and $01 right. No repeat logic appears in this reader. | `2A:AB3F`, `2A:AB47` |
| WRAM | $00D1 | 1 | Even mode offset, incremented twice on exit from Stage Select. | `00:96AE`, `00:C08C`, `00:C08F` |
| WRAM | $00D2 | 1 | Mode substate. Nonzero skips initial setup. Cleared by the exit routine. | `00:96BF`, `00:96C3`, `00:C092` |
| Selector DP $1E58 | +$01 | 1 | Phase as even offset in the $00:BC8E word table. $0A processes input and $0C leaves the selector. | `00:BC6E`, `00:BEB2`, `00:BFCB` |
| Selector DP $1E58 | +$02 | 2 | Two separate byte substates, both reset on a phase change. The first indexes the exit table. | `00:BEB4`, `00:BEB6`, `00:BFCD`, `00:BFCF`, `00:BFF8` |
| Selector DP $1E58 | +$29 | 1 | Cursor offset at $1E81. Five columns in each of two rows, nine bytes per column and $2D per row. Offsets range from $00 to $51. | `00:BD23`, `2A:AB97`, `00:BF4F`, `00:BF91`, `2A:AD8B`, `2A:ADD3` |
| Selector DP $1E58 | +$2A | 1 | Previous accepted offset at $1E82. Initialized to $FF, then updated when the cursor changes or a confirmation latches an endpoint. | `00:BD3F`, `00:BF33`, `00:BF43`, `00:BF69` |
| Selector DP $1E58 | +$2B | 1 | Toggle at $1E83. Selector $80 complements this byte between $00 and $FF from its initialized state. | `00:BD43`, `00:BFA6`, `00:BFAA` |
| Selector DP $1E58 | +$2C | 1 | Cached count of acquired weapon flags at $1E84, from zero through eight. | `2A:ABB2`, `00:BF37`, `00:BF72`, `2A:AE34` |
| WRAM | $1FBB + 2*i | 1 | For i=0..7 the counter tests bit 6 of each weapon slot high byte. Other bits do not contribute. | `2A:ABA8`, `2A:ABAB` |
| ROM DBR $06 | $990D + 9*i | 9 | Ten records, i=0..9. Little-endian grid X and Y at +0 and +2, second marker X and Y at +4 and +6, selector byte at +8. Grid X starts at $20 and advances by $30, grid Y is $28 or $B8. | `2A:AD90`, `2A:AD95`, `2A:ADDD`, `2A:ADE2`, `2A:ADD6`, `00:BF93` |
| Map DP $1E98 | +$01 | 1 | Map phase at $1E99. Even offsets $00..$08 select initialization, wait, decrease, increase or forced endpoint. | `00:BF5F`, `2A:ADFD`, `2A:ADFF`, `2A:AE7D`, `2A:AEB0` |
| Map DP $1E98 | +$08 | 2 | Local map position at $1EA0. Moves by two per active update between $0100 and $0200. The shadow only takes bits 0..8. | `2A:AE06`, `2A:AE26`, `2A:AE6B`, `2A:AE9A`, `2A:AEC0`, `2A:AEC7` |
| Map DP $1E98 | +$27 | 1 | Latch at $1EBF. Zero permits travel, $01 forces $0200 and $FF forces $0100. The selector also uses it to gate confirmation and the second marker. | `00:BF62`, `00:BF78`, `00:BF89`, `2A:ADAC`, `2A:ADF7`, `2A:AEB7` |
| Map DP $1E98 | +$29 | 1 | Motion flag at $1EC1. Moving states set one. Arrival or a new latch clears it. | `00:BF8C`, `2A:AE53`, `2A:AE74`, `2A:AE82`, `2A:AEA3` |
| Map DP $1E98 | +$2A | 2 | Current and previous one-byte threshold bands at $1EC2 and $1EC3. Forcing the endpoint sets the previous byte to $FF. | `2A:AE55`, `2A:AE57`, `2A:AEB5`, `2A:AED9`, `2A:AEF5` |
| WRAM | $00B7 | 2 | Map position shadow holding the internal position modulo $0200. | `2A:AE0B`, `2A:AE1E` |
| WRAM | $1FAD | 1 | Selected stage ID. Ordinary entries supply it directly. The lower middle entry derives it from the variant. | `00:BF98`, `00:BFC6` |
| WRAM | $1FAE | 1 | Unsigned variant, separate from checkpoint. The $FF record maps 0..3 to stages 9..12 and higher values to stage 5. | `00:BFB8` |
| WRAM | $1FD5 | 1 | Saved cursor offset, carried between selections independently of the stage ID. | `00:BD20`, `00:BFD3` |
| WRAM $7F | $CD70 + 2*i | 2 | Dynamic pointer words for eight transient records. Exit clears the first four bytes of each target using DBR-relative indexed stores. | `00:C078`, `00:C080`, `00:C083` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:96B3` | `BF 96` | `00` | `00:96BF` | `00:96B0` | Mode $00 gate in the program-bank word table. |
| `00:96B5` | `F5 96` | `00` | `00:96F5` | `00:96B0` | Mode $02, the next dispatch after a normal selector exit. |
| `00:96F3` | `69 BC` | `00` | `00:BC69` | `00:96F2` | Direct selector entry jump. |
| `00:BC8E` | `9C BC` | `00` | `00:BC9C` | `00:BC70` | Initial setup containing the saved-offset restoration. |
| `00:BC98` | `11 BF` | `00` | `00:BF11` | `00:BC70` | Phase $0A handles map input. |
| `00:BC9A` | `E4 BF` | `00` | `00:BFE4` | `00:BC70` | Phase $0C handles the transition out. |
| `00:BD26` | `A2 AB 2A` | encoded | `2A:ABA2` | `00:BD25` | Long call to the eight-slot counter. |
| `00:BF14` | `62 AD 2A` | encoded | `2A:AD62` | `00:BF13` | Long call to grid cursor processing. |
| `00:BF18` | `A5 AD 2A` | encoded | `2A:ADA5` | `00:BF17` | Long call to the conditional map marker. |
| `00:BF1C` | `F2 AD 2A` | encoded | `2A:ADF2` | `00:BF1B` | Long call to the map transition dispatcher. |
| `00:BF2C` | `3F AB 2A` | encoded | `2A:AB3F` | `00:BF2B` | Long call to the priority input reader. |
| `2A:AD72` | `8B AD` | `2A` | `2A:AD8B` | `2A:AD6B` | Grid position handler for phase $02. |
| `2A:ADBA` | `D3 AD` | `2A` | `2A:ADD3` | `2A:ADB3` | Second marker position handler for phase $02. |
| `2A:AE12` | `1C AE` | `2A` | `2A:AE1C` | `2A:AE01` | Map phase $00 initializes the latch. |
| `2A:AE14` | `44 AE` | `2A` | `2A:AE44` | `2A:AE01` | Map phase $02 waits for lower center. |
| `2A:AE16` | `51 AE` | `2A` | `2A:AE51` | `2A:AE01` | Map phase $04 moves toward $0100 or reverses. |
| `2A:AE18` | `80 AE` | `2A` | `2A:AE80` | `2A:AE01` | Map phase $06 moves toward $0200 or reverses. |
| `2A:AE1A` | `B3 AE` | `2A` | `2A:AEB3` | `2A:AE01` | Map phase $08 forces a latched endpoint. |
| `00:C003` | `5F C0` | `00` | `00:C05F` | `00:BFFA` | Exit substate $06 in the four-word program-bank table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the data bank used to interpret the selector records.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; SEP makes both immediate loads and the accumulator stack push byte-sized.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; PLB takes $06. Later indexed absolute data accesses assume this convention. Program-bank jump tables remain separate.
```

### 00:96AE

Select a game mode with DP zero.

```asm
; Source    M   X   Instruction       Interpretation
00:96AE   8   8   LDX $D1           ; Read the even mode offset.
00:96B0   8   8   JMP ($96B3,X)     ; Mode $00 enters the selector gate. Mode $02 goes to $96F5 after the exit.
```

### 00:96BF

Gate entry into Stage Select.

```asm
; Source    M   X   Instruction       Interpretation
00:96BF   8   8   LDX $D2           ; Inspect the mode substate.
00:96C1   8   8   BNE $00:96F2      ; A nonzero substate skips the setup helpers and continues to the selector.
00:96C3   8   8   INC $D2           ; Mark the first pass before the four setup calls.
00:96C5   8   8   JSR $859D
00:96C8   8   8   JSR $DA55
00:96CB   8   8   JSR $87FC
00:96CE   8   8   JSR $86CD
00:96D1   8   8   LDA $1FD2         ; Test the post-setup gate.
00:96D4   8   8   BNE $00:96F2      ; Nonzero takes the selector jump. Zero starts the separate stage-zero path.
00:96D6   8   8   STZ $1FAD         ; Clear the current stage on that alternate path.
```

### 00:96F2

Tail-call Stage Select.

```asm
; Source    M   X   Instruction       Interpretation
00:96F2   8   8   JMP $BC69         ; Both selector branches use this jump.
```

### 00:BC69

Install the Stage Select direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:BC69   8   8   PHD
00:BC6A   8   8   PEA $1E58         ; Stack the selector base $1E58.
00:BC6D   8   8   PLD               ; Direct offset $01 now means $1E59.
00:BC6E   8   8   LDX $01           ; Use the phase byte directly as a word-table offset.
00:BC70   8   8   JSR ($BC8E,X)     ; Seven handlers occupy offsets $00 through $0C. Calls return to the common cleanup.
00:BC73   8   8   PLD               ; Restore the prior direct page.
```

### 00:BD20

Restore a saved cursor unless all eight flags are set.

```asm
; Source    M   X   Instruction       Interpretation
00:BD20   8   8   LDA $1FD5         ; Fetch the previous record offset, not the stage ID.
00:BD23   8   8   STA $29           ; Install the cursor in $1E81.
00:BD25   8   8   JSL $2AABA2       ; Return with Z set only for a count of eight.
00:BD29   8   8   BEQ $00:BD33      ; Override the cursor when all flags are set.
00:BD2B   8   8   LDA #$1D
00:BD2D   8   8   JSL $008457       ; Call the setup helper with $1D.
00:BD31   8   8   BRA $00:BD3D      ; Join the initialization at $BD3D.
```

### 00:BD33

Set the alternate initial cursor and force the first comparison to differ.

```asm
; Source    M   X   Instruction       Interpretation
00:BD33   8   8   LDA #$3F          ; $3F is the lower row center record.
00:BD35   8   8   STA $29           ; Replace the restored offset.
00:BD37   8   8   LDA #$23
00:BD39   8   8   JSL $008457       ; Use the other setup request, $23.
00:BD3D   8   8   LDA #$FF
00:BD3F   8   8   STA $2A           ; $FF cannot be one of the ten offsets.
00:BD41   8   8   STZ $2E           ; Reset local byte $2E.
00:BD43   8   8   STZ $2B           ; Start the upper center toggle at zero.
```

### 2A:ABA2

Count the eight acquisition bits once during initialization.

```asm
; Source    M   X   Instruction       Interpretation
2A:ABA2   8   8   SEP #$30          ; Force byte registers.
2A:ABA4   8   8   LDA #$00
2A:ABA6   8   8   LDX #$0E          ; Start at offset $0E and step backwards in twos.
2A:ABA8   8   8   BIT $1FBB,X       ; Memory BIT puts bit 6 of the slot byte into V.
2A:ABAB   8   8   BVC $2A:ABAE      ; Skip the increment if this bit is clear.
2A:ABAD   8   8   INC A
2A:ABAE   8   8   DEX
2A:ABAF   8   8   DEX
2A:ABB0   8   8   BPL $2A:ABA8      ; Include offset zero before underflow.
2A:ABB2   8   8   STA $2C           ; Cache the count in $1E84.
2A:ABB4   8   8   CMP #$08          ; Return equality for all eight without changing A.
2A:ABB6   8   8   RTL
```

### 00:BEA4

Move from the preceding wait into active input.

```asm
; Source    M   X   Instruction       Interpretation
00:BEA4   8   8   DEC $26           ; Decrement the local delay.
00:BEA6   8   8   BNE $00:BEB8      ; Remain in this phase until zero.
00:BEA8   8   8   LDA #$01
00:BEAA   8   8   STA $1F57         ; Write one to both $1F57 and $1F58.
00:BEAD   8   8   STA $1F58
00:BEB0   8   8   LDA #$0A
00:BEB2   8   8   STA $01           ; Select the $BF11 handler for the next dispatch.
00:BEB4   8   8   STZ $02           ; Clear both secondary states.
00:BEB6   8   8   STZ $03
00:BEB8   8   8   RTS
```

### 00:BF11

Run the map components before reading input and filtering the new offset.

```asm
; Source    M   X   Instruction       Interpretation
00:BF11   8   8   SEP #$20          ; Select an eight-bit accumulator. The first cursor helper selects eight-bit indices too.
00:BF13   8   8   JSL $2AAD62       ; Update the grid cursor.
00:BF17   8   8   JSL $2AADA5       ; Process the conditional map marker.
00:BF1B   8   8   JSL $2AADF2       ; Update map travel and the $00B7 shadow before polling.
00:BF1F   8   8   JSL $2AAF38       ; Call the $0D98 component.
00:BF23   8   8   JSL $2AB1EA       ; Call the $0DD8 component.
00:BF27   8   8   JSL $2AB275       ; Service the $0E18 component. Its handlers return with byte indices on this path.
00:BF2B   8   8   JSL $2AAB3F       ; Poll $00AD. Z distinguishes movement or idle from confirmation.
00:BF2F   8   8   BNE $00:BF72      ; Z clear enters the confirmation path before any cursor filtering.
00:BF31   8   8   LDA $29
00:BF33   8   8   CMP $2A
00:BF35   8   8   BEQ $00:BF6B      ; An unchanged cursor still updates both downstream copies.
00:BF37   8   8   LDA $2C
00:BF39   8   8   CMP #$08
00:BF3B   8   8   BCS $00:BF53      ; With all eight flags, movement instead arms a map transition.
00:BF3D   8   8   LDA $29
00:BF3F   8   8   CMP #$3F
00:BF41   8   8   BNE $00:BF65      ; Before eight, only offset $3F needs to be skipped.
00:BF43   8   8   CMP $2A           ; Compare against the previous numeric offset. This also handles a vertical arrival.
00:BF45   8   8   BCS $00:BF4C      ; If the previous value was smaller or equal, add one slot.
00:BF47   8   8   SEC
00:BF48   8   8   SBC #$09          ; Otherwise back up by one slot.
00:BF4A   8   8   BRA $00:BF4F      ; Store the adjusted destination.
```

### 00:BF4C

Complete the forward skip or store the backward skip.

```asm
; Source    M   X   Instruction       Interpretation
00:BF4C   8   8   CLC
00:BF4D   8   8   ADC #$09          ; Advance from $3F to $48.
00:BF4F   8   8   STA $29           ; Commit $36 or $48 in place of $3F.
00:BF51   8   8   BRA $00:BF65      ; Share the cursor-change bookkeeping.
```

### 00:BF53

Choose the map state after an all-eight movement.

```asm
; Source    M   X   Instruction       Interpretation
00:BF53   8   8   LDA $29
00:BF55   8   8   CMP #$3F          ; Compare the destination with the lower center.
00:BF57   8   8   BNE $00:BF5D      ; All other destinations request state $04.
00:BF59   8   8   LDA #$02          ; The lower center requests $02.
00:BF5B   8   8   BRA $00:BF5F      ; Share the write at $BF5F.
```

### 00:BF5D

Reset the transition latch when appropriate and publish the cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:BF5D   8   8   LDA #$04
00:BF5F   8   8   STA $1E99         ; Write the map subcontroller state at $1E98 + 1.
00:BF62   8   8   STZ $1EBF         ; Clear the latch so the next all-eight confirmation can set it.
00:BF65   8   8   STZ $26           ; Changed or newly latched selections reset the local timer.
00:BF67   8   8   LDA $29
00:BF69   8   8   STA $2A           ; Remember the accepted offset for the next comparison.
00:BF6B   8   8   STA $0DCB         ; Copy the cursor into the $0D98 component at +$33.
00:BF6E   8   8   STA $0E0D         ; Copy it into the $0DD8 component at +$35.
00:BF71   8   8   RTS
```

### 00:BF72

Test whether confirmation must first latch the selected side of the map.

```asm
; Source    M   X   Instruction       Interpretation
00:BF72   8   8   LDA $2C
00:BF74   8   8   CMP #$08
00:BF76   8   8   BNE $00:BF91      ; Any count below eight bypasses the latch test.
00:BF78   8   8   LDA $1EBF
00:BF7B   8   8   BNE $00:BF91      ; An existing nonzero latch permits immediate decoding.
00:BF7D   8   8   LDA $29
00:BF7F   8   8   CMP #$3F
00:BF81   8   8   BEQ $00:BF87      ; Unlatched lower center chooses $FF.
00:BF83   8   8   LDA #$01          ; Other unlatched positions choose $01.
00:BF85   8   8   BRA $00:BF89      ; Join the latch write without decoding a stage.
```

### 00:BF87

Latch a map endpoint without committing a stage.

```asm
; Source    M   X   Instruction       Interpretation
00:BF87   8   8   LDA #$FF
00:BF89   8   8   STA $1EBF         ; Write $FF for lower center or $01 elsewhere.
00:BF8C   8   8   STZ $1EC1         ; Clear the map motion flag.
00:BF8F   8   8   BRA $00:BF65      ; Return through the cursor-copy path. This confirmation does not write $1FAD.
```

### 00:BF91

Read the ninth byte of the current record.

```asm
; Source    M   X   Instruction       Interpretation
00:BF91   8   8   LDX $29           ; X is one of $00,$09,...,$51.
00:BF93   8   8   LDA $9915,X       ; Under DBR $06, read $990D + X + 8. Entries in row order are $02,$01,$80,$04,$05 then $07,$03,$FF,$08,$06.
00:BF96   8   8   BMI $00:BFA2      ; The two negative selectors have separate behavior.
00:BF98   8   8   STA $1FAD         ; A nonnegative selector becomes the stage ID unchanged.
00:BF9B   8   8   LDA #$01
00:BF9D   8   8   STA $1EBF         ; Latch the regular endpoint.
00:BFA0   8   8   BRA $00:BFC9      ; Proceed to the shared exit.
```

### 00:BFA2

Distinguish the two negative selectors.

```asm
; Source    M   X   Instruction       Interpretation
00:BFA2   8   8   CMP #$FF
00:BFA4   8   8   BEQ $00:BFB3      ; $FF follows the variant path.
00:BFA6   8   8   LDA $2B
00:BFA8   8   8   EOR #$FF          ; The other negative selector, $80, complements every bit.
00:BFAA   8   8   STA $2B           ; Store the toggle with no stage write and no phase change.
00:BFAC   8   8   LDA #$1F
00:BFAE   8   8   JSL $008549       ; Queue request $1F and return to the selector.
00:BFB2   8   8   RTS
```

### 00:BFB3

Translate the lower center selector using the variant byte.

```asm
; Source    M   X   Instruction       Interpretation
00:BFB3   8   8   LDA #$FF
00:BFB5   8   8   STA $1EBF         ; Latch the negative endpoint.
00:BFB8   8   8   LDA $1FAE         ; Load variant, distinct from checkpoint $1FB4.
00:BFBB   8   8   CMP #$04
00:BFBD   8   8   BCC $00:BFC3      ; Values 0 through 3 become stages 9 through 12.
00:BFBF   8   8   LDA #$05          ; Values at or above 4 choose stage 5.
00:BFC1   8   8   BRA $00:BFC6      ; Skip the addition.
```

### 00:BFC3

Select the variant stage or finish either valid stage choice.

```asm
; Source    M   X   Instruction       Interpretation
00:BFC3   8   8   CLC
00:BFC4   8   8   ADC #$09          ; Add nine to the unsigned low variant.
00:BFC6   8   8   STA $1FAD         ; Write the resulting stage.
00:BFC9   8   8   LDA #$0C
00:BFCB   8   8   STA $01           ; Both valid paths enter phase $0C.
00:BFCD   8   8   STZ $02           ; Clear the two substate bytes at $1E5A and $1E5B.
00:BFCF   8   8   STZ $03
00:BFD1   8   8   LDA $29
00:BFD3   8   8   STA $1FD5         ; Preserve the cursor offset separately from $1FAD.
00:BFD6   8   8   LDA #$1D
00:BFD8   8   8   JSL $008549       ; Queue request $1D.
00:BFDC   8   8   RTS
```

### 2A:AB3F

Test the confirmation bits first.

```asm
; Source    M   X   Instruction       Interpretation
2A:AB3F   8   8   LDA $00AD         ; Absolute access to $00AD even though direct page is $1E58.
2A:AB42   8   8   BIT #$D0          ; Mask $D0 has priority over all four directional bits.
2A:AB44   8   8   BEQ $2A:AB47      ; Only a zero intersection continues to movement.
2A:AB46   8   8   RTL               ; Return with Z clear to the caller at $00:BF2F.
```

### 2A:AB47

Move up by one row.

```asm
; Source    M   X   Instruction       Interpretation
2A:AB47   8   8   LDA $00AD
2A:AB4A   8   8   BIT #$08          ; Bit $08 is first among the directions.
2A:AB4C   8   8   BEQ $2A:AB5A      ; Try down if clear.
2A:AB4E   8   8   LDA $29
2A:AB50   8   8   SEC
2A:AB51   8   8   SBC #$2D          ; Subtract five nine-byte records.
2A:AB53   8   8   BPL $2A:AB97      ; A nonnegative result is already in range.
2A:AB55   8   8   CLC
2A:AB56   8   8   ADC #$5A          ; Add the full $5A span to wrap underflow.
2A:AB58   8   8   BRA $2A:AB97      ; Commit the result.
```

### 2A:AB5A

Move down by one row.

```asm
; Source    M   X   Instruction       Interpretation
2A:AB5A   8   8   BIT #$04
2A:AB5C   8   8   BEQ $2A:AB6B      ; Try left when bit $04 is clear.
2A:AB5E   8   8   LDA $29
2A:AB60   8   8   CLC
2A:AB61   8   8   ADC #$2D          ; Add five record strides.
2A:AB63   8   8   CMP #$5A
2A:AB65   8   8   BCC $2A:AB97      ; Use the new offset directly below $5A.
2A:AB67   8   8   SBC #$5A          ; Carry from CMP is set, so subtract exactly $5A.
2A:AB69   8   8   BRA $2A:AB97      ; Join the common store.
```

### 2A:AB6B

Move left within the same row.

```asm
; Source    M   X   Instruction       Interpretation
2A:AB6B   8   8   BIT #$02
2A:AB6D   8   8   BEQ $2A:AB81      ; Try right when bit $02 is clear.
2A:AB6F   8   8   LDA $29
2A:AB71   8   8   BEQ $2A:AB7C      ; The first top-row slot wraps.
2A:AB73   8   8   CMP #$2D
2A:AB75   8   8   BEQ $2A:AB7C      ; The first bottom-row slot also wraps.
2A:AB77   8   8   SEC
2A:AB78   8   8   SBC #$09          ; Otherwise move left by one record.
2A:AB7A   8   8   BRA $2A:AB97      ; Commit the destination.
```

### 2A:AB7C

Wrap a first column to the last.

```asm
; Source    M   X   Instruction       Interpretation
2A:AB7C   8   8   CLC
2A:AB7D   8   8   ADC #$24          ; Add four strides, $00 to $24 or $2D to $51.
2A:AB7F   8   8   BRA $2A:AB97      ; Store the wrapped offset.
```

### 2A:AB81

Move right within the same row.

```asm
; Source    M   X   Instruction       Interpretation
2A:AB81   8   8   BIT #$01
2A:AB83   8   8   BEQ $2A:AB9F      ; No bit $01 means idle. Skip the write and request.
2A:AB85   8   8   LDA $29
2A:AB87   8   8   CMP #$24
2A:AB89   8   8   BEQ $2A:AB94      ; The last top-row slot wraps.
2A:AB8B   8   8   CMP #$51
2A:AB8D   8   8   BEQ $2A:AB94      ; The last bottom-row slot wraps.
2A:AB8F   8   8   CLC
2A:AB90   8   8   ADC #$09          ; Otherwise add one stride.
2A:AB92   8   8   BRA $2A:AB97      ; Commit the destination.
```

### 2A:AB94

Wrap the final column or publish any accepted movement.

```asm
; Source    M   X   Instruction       Interpretation
2A:AB94   8   8   SEC
2A:AB95   8   8   SBC #$24          ; Subtract four strides from the last slot of the row.
2A:AB97   8   8   STA $29           ; Write the candidate offset. The bank-zero caller may still skip $3F.
2A:AB99   8   8   LDA #$1C
2A:AB9B   8   8   JSL $008549       ; Queue request $1C for directional input.
2A:AB9F   8   8   SEP #$02          ; SEP #$02 sets only Z, returning the same status for idle and movement.
2A:ABA1   8   8   RTL
```

### 2A:AD62

Dispatch the grid cursor with its own direct page.

```asm
; Source    M   X   Instruction       Interpretation
2A:AD62   8   8   SEP #$30          ; Set M and X to eight bits.
2A:AD64   8   8   PHD
2A:AD65   8   8   PEA $0D18
2A:AD68   8   8   PLD               ; Use $0D18 as the local base.
2A:AD69   8   8   LDX $01
2A:AD6B   8   8   JSR ($AD70,X)     ; Handler offset $02 applies the first coordinate pair.
2A:AD6E   8   8   PLD               ; Restore the selector base.
2A:AD6F   8   8   RTL
```

### 2A:AD8B

Position the grid cursor from the first pair of words.

```asm
; Source    M   X   Instruction       Interpretation
2A:AD8B   8   8   LDX $1E81         ; Load the byte offset before widening only the accumulator.
2A:AD8E   8   8   REP #$20
2A:AD90  16   8   LDA $990D,X       ; Read the grid X word from the start of a record in bank $06.
2A:AD93  16   8   STA $05           ; Write it at $0D1D.
2A:AD95  16   8   LDA $990F,X       ; Read grid Y from record +2.
2A:AD98  16   8   STA $08           ; Write it at $0D20.
2A:AD9A  16   8   SEP #$20
2A:AD9C   8   8   JSL $08C673       ; Service the positioned component in byte mode.
2A:ADA0   8   8   JSL $00D859       ; Finish its update.
2A:ADA4   8   8   RTS
```

### 2A:ADA5

Gate the second marker on the map latch.

```asm
; Source    M   X   Instruction       Interpretation
2A:ADA5   8   8   SEP #$30          ; Force both widths to eight.
2A:ADA7   8   8   PHD
2A:ADA8   8   8   PEA $0D58
2A:ADAB   8   8   PLD               ; Use direct page $0D58.
2A:ADAC   8   8   LDA $1EBF
2A:ADAF   8   8   BEQ $2A:ADB6      ; A clear latch bypasses this component entirely.
2A:ADB1   8   8   LDX $01
2A:ADB3   8   8   JSR ($ADB8,X)     ; Offset $02 selects the coordinate update.
2A:ADB6   8   8   PLD               ; Restore direct page.
2A:ADB7   8   8   RTL
```

### 2A:ADD3

Position the second marker only on ordinary stage records.

```asm
; Source    M   X   Instruction       Interpretation
2A:ADD3   8   8   LDX $1E81         ; Use the same record byte offset as the grid.
2A:ADD6   8   8   LDA $9915,X       ; Inspect record byte eight first.
2A:ADD9   8   8   BMI $2A:ADF1      ; Either negative selector returns without applying a map position.
2A:ADDB   8   8   REP #$20
2A:ADDD  16   8   LDA $9911,X       ; Read the second X word, record +4.
2A:ADE0  16   8   STA $05           ; Store at $0D5D.
2A:ADE2  16   8   LDA $9913,X       ; Read the second Y word, record +6.
2A:ADE5  16   8   STA $08           ; Store at $0D60.
2A:ADE7  16   8   SEP #$20
2A:ADE9   8   8   JSL $08C673       ; Call the same component helper as the grid.
2A:ADED   8   8   JSL $00D859       ; Finish the marker update.
2A:ADF1   8   8   RTS
```

### 2A:ADF2

Dispatch the map transition and publish the low nine bits.

```asm
; Source    M   X   Instruction       Interpretation
2A:ADF2   8   8   PHD
2A:ADF3   8   8   PEA $1E98
2A:ADF6   8   8   PLD               ; The map uses DP $1E98, so +$27 aliases the selector latch at $1EBF.
2A:ADF7   8   8   LDA $27
2A:ADF9   8   8   BEQ $2A:ADFF      ; A zero latch retains the phase selected by cursor movement.
2A:ADFB   8   8   LDA #$08
2A:ADFD   8   8   STA $01           ; Either nonzero sign forces phase $08.
2A:ADFF   8   8   LDX $01
2A:AE01   8   8   JSR ($AE12,X)     ; Index the five-entry table by even state.
2A:AE04   8   8   REP #$20
2A:AE06  16   8   LDA $08           ; Read the word at $1EA0.
2A:AE08  16   8   AND #$01FF        ; Wrap $0200 to zero in the shadow, preserving the full local value.
2A:AE0B  16   8   STA $00B7         ; Store a word at $00B7.
2A:AE0E  16   8   SEP #$20
2A:AE10   8   8   PLD               ; Restore selector DP.
2A:AE11   8   8   RTL
```

### 2A:AE1C

Initialize the map endpoint and local state.

```asm
; Source    M   X   Instruction       Interpretation
2A:AE1C   8   8   REP #$20
2A:AE1E  16   8   STZ $00B7         ; Clear the shadow and local +5 word.
2A:AE21  16   8   STZ $05
2A:AE23  16   8   LDA #$0200
2A:AE26  16   8   STA $08           ; Seed the internal value to $0200.
2A:AE28  16   8   SEP #$20
2A:AE2A   8   8   LDA #$01
2A:AE2C   8   8   STA $27           ; Default to the positive latch.
2A:AE2E   8   8   STZ $29           ; Clear motion and the two threshold bytes.
2A:AE30   8   8   STZ $2A
2A:AE32   8   8   STZ $2B
2A:AE34   8   8   LDA $1E84         ; Read the count through its absolute address.
2A:AE37   8   8   CMP #$08
2A:AE39   8   8   BCC $2A:AE3F      ; Leave the default for fewer than eight.
2A:AE3B   8   8   LDA #$FF
2A:AE3D   8   8   STA $27           ; Use the negative latch with all eight.
2A:AE3F   8   8   LDA #$02
2A:AE41   8   8   STA $01           ; Choose state $02.
2A:AE43   8   8   RTS
```

### 2A:AE44

Wait until the cursor points to lower center.

```asm
; Source    M   X   Instruction       Interpretation
2A:AE44   8   8   LDA $1E81
2A:AE47   8   8   CMP #$3F
2A:AE49   8   8   BEQ $2A:AE4C      ; Only offset $3F advances to the decreasing path.
2A:AE4B   8   8   RTS
```

### 2A:AE4C

Begin travel toward $0100.

```asm
; Source    M   X   Instruction       Interpretation
2A:AE4C   8   8   LDA #$04
2A:AE4E   8   8   STA $01           ; Select state $04 for the next dispatch.
2A:AE50   8   8   RTS
```

### 2A:AE51

Move toward the lower center endpoint.

```asm
; Source    M   X   Instruction       Interpretation
2A:AE51   8   8   LDA #$01
2A:AE53   8   8   STA $29           ; Mark movement in progress.
2A:AE55   8   8   LDA $2A
2A:AE57   8   8   STA $2B           ; Save the preceding threshold index.
2A:AE59   8   8   LDA $1E81
2A:AE5C   8   8   CMP #$3F
2A:AE5E   8   8   BNE $2A:AE7B      ; If the cursor left lower center, reverse to state $06.
2A:AE60   8   8   REP #$20
2A:AE62  16   8   LDA $08
2A:AE64  16   8   CMP #$0100
2A:AE67  16   8   BEQ $2A:AE72      ; At $0100 stop without another subtraction.
2A:AE69  16   8   DEC A             ; Decrement twice, in 16-bit mode.
2A:AE6A  16   8   DEC A
2A:AE6B  16   8   STA $08           ; Write back the new value.
2A:AE6D  16   8   SEP #$20
2A:AE6F   8   8   JMP $AECE         ; Tail-call the threshold calculation.
```

### 2A:AE72

Finish the decreasing transition.

```asm
; Source    M   X   Instruction       Interpretation
2A:AE72  16   8   SEP #$20
2A:AE74   8   8   STZ $29           ; Clear motion.
2A:AE76   8   8   LDA #$FF
2A:AE78   8   8   STA $27           ; A negative latch will force $0100 on the next update.
2A:AE7A   8   8   RTS
```

### 2A:AE7B

Reverse direction after leaving the center.

```asm
; Source    M   X   Instruction       Interpretation
2A:AE7B   8   8   LDA #$06
2A:AE7D   8   8   STA $01           ; Request state $06.
2A:AE7F   8   8   RTS
```

### 2A:AE80

Move back toward the regular endpoint.

```asm
; Source    M   X   Instruction       Interpretation
2A:AE80   8   8   LDA #$01
2A:AE82   8   8   STA $29           ; Mark movement in progress.
2A:AE84   8   8   LDA $2A
2A:AE86   8   8   STA $2B           ; Remember the preceding threshold index.
2A:AE88   8   8   LDA $1E81
2A:AE8B   8   8   CMP #$3F
2A:AE8D   8   8   BEQ $2A:AEAE      ; Selecting lower center again reverses direction.
2A:AE8F   8   8   REP #$20
2A:AE91  16   8   LDA $08
2A:AE93  16   8   CMP #$0200
2A:AE96  16   8   BEQ $2A:AEA1      ; At $0200 finish without incrementing.
2A:AE98  16   8   INC A             ; Increment twice as a word.
2A:AE99  16   8   INC A
2A:AE9A  16   8   STA $08           ; Save the new value.
2A:AE9C  16   8   SEP #$20
2A:AE9E   8   8   JMP $AECE         ; Tail-call the shared threshold calculation.
```

### 2A:AEA1

Finish the increasing transition.

```asm
; Source    M   X   Instruction       Interpretation
2A:AEA1  16   8   SEP #$20
2A:AEA3   8   8   STZ $29           ; Clear motion.
2A:AEA5   8   8   LDA #$01
2A:AEA7   8   8   STA $27           ; A positive latch forces $0200.
2A:AEA9   8   8   LDA #$02
2A:AEAB   8   8   STA $01           ; Return the local phase to $02.
2A:AEAD   8   8   RTS
```

### 2A:AEAE

Reverse direction after entering lower center.

```asm
; Source    M   X   Instruction       Interpretation
2A:AEAE   8   8   LDA #$04
2A:AEB0   8   8   STA $01           ; Select the decreasing phase.
2A:AEB2   8   8   RTS
```

### 2A:AEB3

Force one endpoint based on latch sign.

```asm
; Source    M   X   Instruction       Interpretation
2A:AEB3   8   8   LDA #$FF
2A:AEB5   8   8   STA $2B           ; Force the previous threshold byte to $FF.
2A:AEB7   8   8   LDA $27           ; Set N from the byte latch before widening A.
2A:AEB9   8   8   REP #$20
2A:AEBB  16   8   BMI $2A:AEC4      ; REP #$20 leaves N intact. Negative goes to the $0100 endpoint.
2A:AEBD  16   8   LDA #$0200
2A:AEC0  16   8   STA $08           ; The positive latch writes $0200.
2A:AEC2  16   8   BRA $2A:AEC9      ; Return to byte mode before computing thresholds.
```

### 2A:AEC4

Force the alternate endpoint and rejoin the common calculation.

```asm
; Source    M   X   Instruction       Interpretation
2A:AEC4  16   8   LDA #$0100
2A:AEC7  16   8   STA $08           ; Write $0100 for a negative latch.
2A:AEC9  16   8   SEP #$20
2A:AECB   8   8   JMP $AECE         ; Both paths jump to $AECE.
```

### 2A:AECE

Quantize the distance from $0100 into five bands.

```asm
; Source    M   X   Instruction       Interpretation
2A:AECE   8   8   REP #$20
2A:AED0  16   8   LDA $08
2A:AED2  16   8   SEC
2A:AED3  16   8   SBC #$0100        ; Subtract the lower endpoint as a word.
2A:AED6  16   8   LSR A             ; Halve the nonnegative difference before switching to byte mode.
2A:AED7  16   8   SEP #$20
2A:AED9   8   8   STZ $2A           ; Start at band zero.
2A:AEDB   8   8   CMP #$50
2A:AEDD   8   8   BCS $2A:AEF3      ; Stop at zero if the halved distance is at least $50.
2A:AEDF   8   8   INC $2A
2A:AEE1   8   8   CMP #$40
2A:AEE3   8   8   BCS $2A:AEF3      ; Stop at one for $40 through $4F.
2A:AEE5   8   8   INC $2A
2A:AEE7   8   8   CMP #$30
2A:AEE9   8   8   BCS $2A:AEF3      ; Stop at two for $30 through $3F.
2A:AEEB   8   8   INC $2A
2A:AEED   8   8   CMP #$20
2A:AEEF   8   8   BCS $2A:AEF3      ; Stop at three for $20 through $2F. Lower values reach four.
2A:AEF1   8   8   INC $2A
2A:AEF3   8   8   LDA $2A
2A:AEF5   8   8   CMP $2B
2A:AEF7   8   8   BNE $2A:AEFA      ; A changed band takes the downstream path at $AEFA. Equal bands return.
2A:AEF9   8   8   RTS
```

### 00:BFE4

Dispatch the exit phase after servicing the remaining components.

```asm
; Source    M   X   Instruction       Interpretation
00:BFE4   8   8   JSL $2AAD62       ; Keep the first and second markers active.
00:BFE8   8   8   JSL $2AADA5
00:BFEC   8   8   JSL $2AADF2       ; Continue processing the map latch.
00:BFF0   8   8   JSL $2AAF38       ; Service the $0D98 component.
00:BFF4   8   8   JSL $2AB275       ; Service the $0E18 component.
00:BFF8   8   8   LDX $02           ; Load the phase-local substate.
00:BFFA   8   8   JMP ($BFFD,X)     ; The final entry at offset $06 leads to the countdown.
```

### 00:C05F

Throttle the final step.

```asm
; Source    M   X   Instruction       Interpretation
00:C05F   8   8   DEC $26           ; Decrement the local timer.
00:C061   8   8   BEQ $00:C064      ; Only zero advances the step.
00:C063   8   8   RTS
```

### 00:C064

Publish the last transition value before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
00:C064   8   8   LDA #$02
00:C066   8   8   STA $26           ; Reload two for the next delay.
00:C068   8   8   LDA $28
00:C06A   8   8   STA $00B4         ; Copy the current value to $00B4 before changing it.
00:C06D   8   8   DEC A
00:C06E   8   8   STA $28           ; Store the decremented byte.
00:C070   8   8   BMI $00:C073      ; A negative result, including $00 wrapping to $FF, exits.
00:C072   8   8   RTS
```

### 00:C073

Clear eight pointed records and advance the main mode.

```asm
; Source    M   X   Instruction       Interpretation
00:C073   8   8   REP #$30          ; Use 16-bit A and index registers.
00:C075  16  16   LDX #$000E        ; Visit word offsets $0E through $00.
00:C078  16  16   LDA $7FCD70,X     ; Load each dynamic pointer from WRAM, not a ROM jump table.
00:C07C  16  16   TAY
00:C07D  16  16   LDA #$0000
00:C080  16  16   STA $0000,Y       ; Zero two words at the pointed address and +2.
00:C083  16  16   STA $0002,Y
00:C086  16  16   DEX
00:C087  16  16   DEX
00:C088  16  16   BPL $00:C078      ; Loop until X underflows.
00:C08A  16  16   SEP #$30          ; Restore both widths to eight bits.
00:C08C   8   8   INC $00D1         ; Two increments advance the selector mode from zero to two.
00:C08F   8   8   INC $00D1
00:C092   8   8   STZ $00D2         ; Reset the next four substate bytes.
00:C095   8   8   STZ $00D3
00:C098   8   8   STZ $00D4
00:C09B   8   8   STZ $00D5
00:C09E   8   8   LDA #$51
00:C0A0   8   8   STA $2107         ; Write $51 to the BG1 screen configuration register.
00:C0A3   8   8   RTS
```

## Sources

- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `docs/native-pause-menus.md`
- `docs/x2-runtime-research.md`

## Open questions

- No emulator trace. Confirm the input latch origin, button edge or repeat semantics and DBR at runtime. The decoded routine consumes masks in $00AD.
- The map scroll register shadow, coordinate pairs and queue calls are documented by their data flow. Screen composition, timing against the display and downstream processing are unverified.
- The menu setup, fade phases and next mode are only partly covered. No claim about a complete route through progression or the conditions that produce every variant.
