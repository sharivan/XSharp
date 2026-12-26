# X2 — Pause health updates and the shared transfer queue

Static X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. $00:CA79 appends one variable-length health record to the short inline queue at $0600. Its absolute scratch accesses reach low RAM with either pause D=$1ED8 or setup D=0. Let n be capacity divided by four, rounded down. The four-byte header announces 2n+4 payload bytes and the published end advances by 2n+8 bytes. X starts from $00A5 and finishes at its new value. Y survives. A and indices enter and leave in byte mode. The active reserve path handles input or advances the transfer first, then queues health followed by owned reserves. Opening builds reserves first and yields before and after the health call. A static arithmetic check of all 225 valid capacity and HP pairs in X2PauseMenuRaster.Begin matched the per-group consumption and final remainder logic in its Health case. The original service reads the entire HP byte, including bit 7. The nearby admission check masks that bit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09FF | 1 | Current HP with a possible high refresh bit. Admission masks it. The tick and the queued health record read the raw byte. | `00:C2A2`, `00:C2A5`, `00:C2D9`, `00:C2E2`, `00:CAAE` |
| Low WRAM | $1FD1 | 1 | Maximum HP. For example, 16 and 18 each give four groups and a 16-byte record, with different final-word logic. At 32 there are eight groups and a 24-byte record. | `00:966F`, `01:E4E7`, `00:CA91`, `00:CA99`, `00:CA9E` |
| Low WRAM | $0000 | 1 | Capacity bit 1, written and tested through absolute addressing. The next reserve routine reuses this byte. | `00:CA96`, `00:CAE0`, `00:CA0E` |
| Low WRAM | $0002 | 1 | Group count n = capacity >> 2. Decremented once per group. Distinct from pause section $1EDA. | `00:CA9E`, `00:CADB`, `00:CADE` |
| Low WRAM | $0004 | 1 | Raw remaining HP. Each iteration consumes min(remaining,4). The final variable position adds the leftover without another clamp. | `00:CAB1`, `00:CAB4`, `00:CABD`, `00:CACC`, `00:CAF4` |
| Low WRAM | $00A5 | 1 | Exclusive end offset of the $0600 inline queue in bytes. The health producer writes this only after the final word. A reserve adds 16. Interrupt consumption clears it on exact equality. | `00:CA79`, `00:CB01`, `00:CA14`, `00:CA75`, `08:827F`, `08:82C6`, `08:82CA` |
| Record at $0600 + old end | +$00 | 1 | Increment mode supplied to $2115. | `00:CA7E`, `08:8290`, `08:8293` |
| Record at $0600 + old end | +$01 | 2 | Little-endian destination word address $5912, also used by the XSharp Health case. | `00:CA83`, `00:CA86`, `08:8296`, `08:829C` |
| Record at $0600 + old end | +$03 | 1 | Payload byte count = 2n + 4. The consumer uses it for both the DMA count and the cursor advance. | `00:CAA1`, `00:CAA3`, `00:CAA5`, `08:82A2`, `08:82A5`, `08:82C0` |
| Record at $0600 + old end | +$04 | 2 | First word. Then n group words start at +$06 and the final word at +$06 + 2n. Each variable branch advances by the same two bytes. | `00:CA8C`, `00:CAD1`, `00:CAD6`, `00:CAE7`, `00:CAF7`, `00:CAFF` |
| Pause D=$1ED8 | +$01 | 1 | Phase 0 opens the page. Phase 2 routes active input. The phase table also contains phase 4 for closing. | `00:C0B8`, `00:C0BA` |
| Pause D=$1ED8 | +$02 | 1 | Opening step and later section offset. Section 2 selects the reserve path. | `00:C0C8`, `00:C1B4`, `00:C1B6`, `00:C280` |
| Pause D=$1ED8 | +$03 | 1 | Reserve substate, 0 for input or 2 for transfer. Both handlers return into the same queue calls. | `00:C23A`, `00:C23C`, `00:C2C8`, `00:C2FE` |
| Pause D=$1ED8 | +$2A | 1 | Transfer divider initialized to two and reloaded on every expiring tick. | `00:C2C2`, `00:C2CB`, `00:C2D1` |
| Pause D=$1ED8 | +$2B | 1 | Remaining ticks. A full reserve starts at 28 for 14 units and debits only on odd post-decrement values, matching the X2 branch in SubTanks.cs. | `00:C2BD`, `00:C2BE`, `00:C2E5`, `00:C2EB`, `00:C2F5` |
| Pause D=$1ED8 | +$2C | 1 | Latched zero-based reserve index from (cursor - $16) >> 1. X2PauseMenuController uses the equivalent logical cursor minus 11. | `00:C24F`, `00:C251`, `00:C2B5`, `00:C2F0` |
| Pause D=$1ED8 | +$2D | 1 | Full-tank latch. Zero debits one unit per tick. | `00:C2AC`, `00:C2BB`, `00:C2E7` |
| Pause D=$1ED8 | +$34 | 1 | Busy flag. A nonzero value bypasses Start while leaving the active reserve handler enabled. | `00:C188`, `00:C2C4`, `00:C2FC` |
| Low WRAM | $1FB6 | 4 | Four consecutive reserve bytes. The display loop stops at the first clear ownership bit 7 and clamps its low nibble to 14. Transfer admission reads the low five bits of the selected slot. | `00:C2AE`, `00:C2B1`, `00:C2F2`, `00:C9F6`, `00:C9F9`, `00:C9FB`, `00:CA09` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C0C2` | `C8 C0` | `00` | `00:C0C8` | `00:C0BA` | Opening selected by the raw even phase offset. |
| `00:C0C4` | `83 C1` | `00` | `00:C183` | `00:C0BA` | Active phase selected by the raw even phase offset. |
| `00:C0C6` | `31 C3` | `00` | `00:C331` | `00:C0BA` | Close selected by the raw even phase offset. |
| `00:C0CD` | `D1 C0` | `00` | `00:C0D1` | `00:C0CA` | Opening step zero reaches the page initializer. |
| `00:C0CF` | `6B C1` | `00` | `00:C16B` | `00:C0CA` | Step two is the alternate opening path. |
| `00:C118` | `C0 C3` | `00` | `00:C3C0` | `00:C117` | Opening setup and later health request. |
| `00:C45D` | `79 CA` | `00` | `00:CA79` | `00:C45C` | Opening call, following a scheduler suspension. |
| `00:C457` | `F4 C9` | `00` | `00:C9F4` | `00:C456` | Opening queues reserve updates before health. |
| `00:C45A` | `5F 81` | `00` | `00:815F` | `00:C459` | Yield before publishing health. |
| `00:C460` | `5F 81` | `00` | `00:815F` | `00:C45F` | Yield after publishing health. |
| `00:C1B9` | `BF C1` | `00` | `00:C1BF` | `00:C1B6` | Section 00 weapons. |
| `00:C1BB` | `3A C2` | `00` | `00:C23A` | `00:C1B6` | Section 02 reserves. |
| `00:C1BD` | `01 C3` | `00` | `00:C301` | `00:C1B6` | Section 04 exit. |
| `00:C248` | `4C C2` | `00` | `00:C24C` | `00:C23C` | Nested offset 0 selects navigation or activation. |
| `00:C24A` | `CB C2` | `00` | `00:C2CB` | `00:C23C` | Offset 2 continues a transfer. |
| `00:C240` | `79 CA` | `00` | `00:CA79` | `00:C23F` | Active call after the selected reserve handler returns. |
| `00:C243` | `F4 C9` | `00` | `00:C9F4` | `00:C242` | Queue the reserve entries after health in this path. |
| `00:C246` | `5C C6` | `00` | `00:C65C` | `00:C245` | Tail transfer for the window update after both queue producers. |
| `00:CA05` | `0E CA` | `00` | `00:CA0E` | `00:CA04` | Append two adjacent records for this reserve. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CA79

Begin the inline record with an unpublished byte cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:CA79   8   8   LDX $00A5         ; Load X from absolute $00A5. This is independent of the pause direct page.
00:CA7C   8   8   LDA #$80          ; Byte immediate on both caller paths.
00:CA7E   8   8   STA $0600,X       ; Set the transfer increment mode at record offset zero.
00:CA81   8   8   REP #$20          ; Widen A for two word writes, leaving both indices in byte mode.
00:CA83  16   8   LDA #$5912
00:CA86  16   8   STA $0601,X       ; Store the starting destination word address at offsets 1 and 2.
00:CA89  16   8   LDA #$2810
00:CA8C  16   8   STA $0604,X       ; Write the first fixed word of the payload. Offset 3 is filled next.
00:CA8F  16   8   SEP #$20          ; Return to byte A.
```

### 00:CA91

Compute the payload length and copy the raw HP byte.

```asm
; Source    M   X   Instruction       Interpretation
00:CA91   8   8   LDA $1FD1
00:CA94   8   8   AND #$02          ; Isolate bit 1 of maximum HP for the final-word choice.
00:CA96   8   8   STA $0000         ; Save the test in absolute low RAM. Do not overwrite pause field +$00.
00:CA99   8   8   LDA $1FD1
00:CA9C   8   8   LSR A
00:CA9D   8   8   LSR A             ; Second shift completes unsigned division by four.
00:CA9E   8   8   STA $0002         ; Save n, the number of four-point groups.
00:CAA1   8   8   ASL A             ; Two bytes per group.
00:CAA2   8   8   CLC
00:CAA3   8   8   ADC #$04          ; Include four bytes for the two fixed positions.
00:CAA5   8   8   STA $0603,X       ; Length excludes the four-byte header.
00:CAA8   8   8   INX               ; Six single-byte increments skip the header and first word.
00:CAA9   8   8   INX
00:CAAA   8   8   INX
00:CAAB   8   8   INX
00:CAAC   8   8   INX
00:CAAD   8   8   INX
00:CAAE   8   8   LDA $09FF         ; Read current HP without clearing or masking bit 7.
00:CAB1   8   8   STA $0004         ; Use a private copy for all subtractions.
```

### 00:CAB4

Select a group for zero, partial or at least four points.

```asm
; Source    M   X   Instruction       Interpretation
00:CAB4   8   8   LDA $0004
00:CAB7   8   8   BEQ $00:CAC5      ; No points left takes the empty branch.
00:CAB9   8   8   CMP #$04
00:CABB   8   8   BCS $00:CAC9      ; Carry set means the unsigned remainder is at least four.
00:CABD   8   8   STZ $0004         ; Consume the last one to three points. The old remainder stays in A.
00:CAC0   8   8   CLC
00:CAC1   8   8   ADC #$11          ; Adjust the partial-group selector by that saved amount.
00:CAC3   8   8   BRA $00:CAD1      ; Converge at the common two-byte store.
```

### 00:CAC5

Empty group.

```asm
; Source    M   X   Instruction       Interpretation
00:CAC5   8   8   LDA #$11          ; Use the empty selector without changing carry or the zero remainder.
00:CAC7   8   8   BRA $00:CAD1      ; Run the same store and countdown.
```

### 00:CAC9

Full group.

```asm
; Source    M   X   Instruction       Interpretation
00:CAC9   8   8   SEC               ; Set carry for binary subtraction.
00:CACA   8   8   SBC #$04          ; Consume four raw HP points.
00:CACC   8   8   STA $0004         ; Only the scratch copy changes.
00:CACF   8   8   LDA #$15          ; Choose a full group even if a later group is empty.
```

### 00:CAD1

Commit the group and repeat by capacity.

```asm
; Source    M   X   Instruction       Interpretation
00:CAD1   8   8   STA $0600,X       ; Write the variable byte at the current cursor.
00:CAD4   8   8   LDA #$28
00:CAD6   8   8   STA $0601,X       ; Complete the group word.
00:CAD9   8   8   INX               ; Advance by two bytes.
00:CADA   8   8   INX
00:CADB   8   8   DEC $0002         ; The first iteration happens before the count is tested.
00:CADE   8   8   BNE $00:CAB4      ; Continue until all n groups are written. Empty groups also advance X.
00:CAE0   8   8   LDA $0000         ; Reload capacity bit 1.
00:CAE3   8   8   BNE $00:CAF1      ; When set, include the remaining HP in the final position.
```

### 00:CAE5

Capacity divisible by four for even input.

```asm
; Source    M   X   Instruction       Interpretation
00:CAE5   8   8   LDA #$16
00:CAE7   8   8   STA $0600,X       ; Write the fixed final selector. This branch ignores leftover HP.
00:CAEA   8   8   LDA #$28
00:CAEC   8   8   STA $0601,X       ; Finish the word without changing carry.
00:CAEF   8   8   BRA $00:CAFF      ; Join publication.
```

### 00:CAF1

Extra two-point position for the other even capacities.

```asm
; Source    M   X   Instruction       Interpretation
00:CAF1   8   8   LDA #$17
00:CAF3   8   8   CLC               ; Do not carry a flag from the group loop into the addition.
00:CAF4   8   8   ADC $0004         ; Add the unmasked remainder. On valid inputs it is zero, one or two.
00:CAF7   8   8   STA $0600,X       ; Write the selected last low byte.
00:CAFA   8   8   LDA #$28
00:CAFC   8   8   STA $0601,X       ; Complete the last word.
```

### 00:CAFF

Publish once after all stores.

```asm
; Source    M   X   Instruction       Interpretation
00:CAFF   8   8   INX               ; Step past the last word using byte X.
00:CB00   8   8   INX               ; The final increment sets N and Z from the new end.
00:CB01   8   8   STX $00A5         ; Store the exclusive byte end. Neither STX nor RTS changes flags.
00:CB04   8   8   RTS               ; A=$28, X=new end, Y unchanged, M8 X8. Carry and V reflect prior arithmetic. Neither caller branches on them.
```

### 00:C0B0

Pause program-bank dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:C0B0   8   8   PHP
00:C0B1   8   8   PHD
00:C0B2   8   8   SEP #$30          ; Establish byte A and byte indices for pause logic.
00:C0B4   8   8   PEA $1ED8
00:C0B7   8   8   PLD               ; Install D=$1ED8.
00:C0B8   8   8   LDX $01           ; Read the phase offset directly.
00:C0BA   8   8   JSR ($C0C2,X)     ; Three two-byte words in program bank $00.
00:C0BD   8   8   PLD               ; Recover the previous D.
00:C0BE   8   8   PLP               ; Restore caller status.
```

### 00:C0C8

Opening step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:C0C8   8   8   LDX $02           ; The byte later used as a section selects the opening step here.
00:C0CA   8   8   JMP ($C0CD,X)     ; Two words in bank $00.
```

### 00:C102

Opening call from the pause record.

```asm
; Source    M   X   Instruction       Interpretation
00:C102  16  16   SEP #$30          ; Restore byte registers after the earlier coordinate operations.
00:C104   8   8   JSR $C6C0
00:C107   8   8   JSR $C718
00:C10A   8   8   LDA #$04
00:C10C   8   8   STA $1F22
00:C10F   8   8   STA $1F23
00:C112   8   8   LDA #$06
00:C114   8   8   STA $1F21
00:C117   8   8   JSR $C3C0         ; Call page setup with pause D still installed.
00:C11A   8   8   LDA $0A0B
00:C11D   8   8   STA $0A           ; Copy the equipped offset after the setup returns.
00:C11F   8   8   STA $35
00:C121   8   8   STZ $34           ; Clear the busy byte.
00:C123   8   8   STZ $2E           ; Reset the window selector.
```

### 00:C3C0

Switch from pause-relative state to low-page setup.

```asm
; Source    M   X   Instruction       Interpretation
00:C3C0   8   8   PHB               ; Stack DBR, D and processor status.
00:C3C1   8   8   PHD
00:C3C2   8   8   PHP
00:C3C3   8   8   REP #$20
00:C3C5  16   8   LDA #$0000
00:C3C8  16   8   TCD               ; The word zero becomes D before page work.
00:C3C9  16   8   SEP #$20          ; Resume with byte A.
```

### 00:C435

Opening order, including the first verified local call.

```asm
; Source    M   X   Instruction       Interpretation
00:C435  16  16   SEP #$30          ; Both widths return to eight bits here.
00:C437   8   8   JSR $815F         ; Yield before page work.
00:C43A   8   8   LDA #$80
00:C43C   8   8   STA $2100
00:C43F   8   8   JSL $08E484
00:C443   8   8   STZ $420C
00:C446   8   8   JSR $C838
00:C449   8   8   JSR $C8C8
00:C44C   8   8   JSR $C9C0
00:C44F   8   8   JSR $C8E7
00:C452   8   8   JSL $08E47B       ; Restore interrupt enables.
00:C456   8   8   JSR $C9F4         ; Queue the reserve updates first.
00:C459   8   8   JSR $815F         ; Yield between reserve and health requests.
00:C45C   8   8   JSR $CA79         ; JSR $CA79 uses program bank $00 and D=0.
00:C45F   8   8   JSR $815F         ; Yield again without testing a result flag.
00:C462   8   8   LDX #$00          ; Replace the returned X with zero for the next update.
00:C464   8   8   JSR $C96C
00:C467   8   8   JSR $815F
00:C46A   8   8   PLP               ; Restore the saved status before recovering D and DBR.
```

### 00:C46B

Return to $00:C11A.

```asm
; Source    M   X   Instruction       Interpretation
00:C46B   8   8   PLD               ; Recover D=$1ED8.
00:C46C   8   8   PLB               ; Recover the incoming data bank.
00:C46D   8   8   RTS               ; Return with byte widths from the reviewed opening caller.
```

### 00:C183

Active pause controls.

```asm
; Source    M   X   Instruction       Interpretation
00:C183   8   8   JSR $C4EC         ; Run maintenance before navigation.
00:C186   8   8   LDA $34
00:C188   8   8   BNE $00:C1B4      ; A busy transfer skips the Start test and still reaches section dispatch.
00:C18A   8   8   LDA $0A13
00:C18D   8   8   BIT #$10
00:C18F   8   8   BEQ $00:C1B4      ; No Start edge also reaches section dispatch.
```

### 00:C1B4

Active section dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:C1B4   8   8   LDX $02           ; Read the section byte at $1EDA.
00:C1B6   8   8   JMP ($C1B9,X)     ; Three program-bank words, indexed by even offset.
```

### 00:C23A

Active reserve order, including the second verified local call.

```asm
; Source    M   X   Instruction       Interpretation
00:C23A   8   8   LDX $03           ; Read the nested state at $1EDB.
00:C23C   8   8   JSR ($C248,X)     ; Run navigation or the transfer tick before sampling HP.
00:C23F   8   8   JSR $CA79         ; JSR $CA79 uses program bank $00 with D=$1ED8. It executes even on an idle countdown tick.
00:C242   8   8   JSR $C9F4         ; The reserve builder reads the end just published and resets X internally.
00:C245   8   8   JMP $C65C         ; Tail-jump into the window update. No intervening scheduler call in this sequence.
```

### 00:C24C

Derive the tank index and prioritize vertical input.

```asm
; Source    M   X   Instruction       Interpretation
00:C24C   8   8   LDA $0A
00:C24E   8   8   SEC
00:C24F   8   8   SBC #$16
00:C251   8   8   LSR A             ; X receives (cursor - $16) / 2.
00:C252   8   8   TAX
00:C253   8   8   LDA $0A13
00:C256   8   8   BIT #$0C
00:C258   8   8   BEQ $00:C260      ; Without vertical input, inspect horizontal input.
00:C25A   8   8   TXA
00:C25B   8   8   EOR #$02          ; Toggle index bit 1 for the other row.
00:C25D   8   8   TAX
00:C25E   8   8   BRA $00:C28B      ; Validate the prospective index.
```

### 00:C260

Check one horizontal direction.

```asm
; Source    M   X   Instruction       Interpretation
00:C260   8   8   BIT #$02
00:C262   8   8   BEQ $00:C271      ; No matching edge continues to the opposite test.
00:C264   8   8   DEX
00:C265   8   8   TXA
00:C266   8   8   LSR A
00:C267   8   8   BCC $00:C28B      ; The decremented index is even on an in-row move.
00:C269   8   8   LDA $28
00:C26B   8   8   STA $0A           ; Otherwise return to the saved weapon cursor.
00:C26D   8   8   LDA #$00
00:C26F   8   8   BRA $00:C280
```

### 00:C271

Opposite direction or activation.

```asm
; Source    M   X   Instruction       Interpretation
00:C271   8   8   BIT #$01
00:C273   8   8   BEQ $00:C29E      ; With neither horizontal direction, enter the activation test.
00:C275   8   8   INX
00:C276   8   8   TXA
00:C277   8   8   LSR A
00:C278   8   8   BCS $00:C28B      ; An odd incremented index stays in the row. The other path goes to Exit.
```

### 00:C27A

Exit or saved weapon section selection.

```asm
; Source    M   X   Instruction       Interpretation
00:C27A   8   8   LDA #$1E
00:C27C   8   8   STA $0A           ; Install the Exit cursor.
00:C27E   8   8   LDA #$04
00:C280   8   8   STA $02           ; The saved-weapon branch enters here with section zero.
00:C282   8   8   STZ $03           ; Reset the nested state.
00:C284   8   8   LDX #$00
00:C286   8   8   JSR $C96C
00:C289   8   8   BRA $00:C297      ; Finish movement feedback before returning to the health request.
```

### 00:C28B

Ownership gate and movement return.

```asm
; Source    M   X   Instruction       Interpretation
00:C28B   8   8   LDA $1FB6,X
00:C28E   8   8   BPL $00:C27A      ; An unowned target uses the Exit transition.
00:C290   8   8   TXA
00:C291   8   8   ASL A
00:C292   8   8   CLC
00:C293   8   8   ADC #$16
00:C295   8   8   STA $0A           ; Commit an owned target as an even cursor offset.
00:C297   8   8   LDA #$1C
00:C299   8   8   JSL $008549       ; Issue a control request. The helper saves and restores P and both indices.
00:C29D   8   8   RTS               ; Return to the shared request at $C23F.
```

### 00:C29E

Transfer admission masks the HP refresh flag.

```asm
; Source    M   X   Instruction       Interpretation
00:C29E   8   8   BIT #$40
00:C2A0   8   8   BEQ $00:C2CA      ; Skip activation without the mapped bit 6 edge.
00:C2A2   8   8   LDA $09FF
00:C2A5   8   8   AND #$7F          ; Compare only low seven HP bits here.
00:C2A7   8   8   CMP $1FD1
00:C2AA   8   8   BEQ $00:C2CA      ; Deny at capacity.
00:C2AC   8   8   STZ $2D
00:C2AE   8   8   LDA $1FB6,X
00:C2B1   8   8   AND #$1F
00:C2B3   8   8   BEQ $00:C2CA      ; Zero stored energy also returns.
00:C2B5   8   8   STX $2C           ; Latch the source index.
00:C2B7   8   8   CMP #$0E
00:C2B9   8   8   BNE $00:C2BE      ; Only value 14 doubles the number of ticks.
00:C2BB   8   8   INC $2D           ; Record a full tank.
00:C2BD   8   8   ASL A
00:C2BE   8   8   STA $2B           ; Store the transfer budget.
00:C2C0   8   8   LDA #$02
00:C2C2   8   8   STA $2A           ; Start the two-update countdown.
00:C2C4   8   8   STA $34           ; Mark the operation busy.
00:C2C6   8   8   LDA #$02
00:C2C8   8   8   STA $03           ; Select offset 2 for future updates.
00:C2CA   8   8   RTS               ; All exits return to $C23F.
```

### 00:C2CB

Transfer tick preceding the active request.

```asm
; Source    M   X   Instruction       Interpretation
00:C2CB   8   8   DEC $2A
00:C2CD   8   8   BNE $00:C300      ; A nonzero countdown still returns to the shared health call.
00:C2CF   8   8   LDA #$02
00:C2D1   8   8   STA $2A           ; Reload two on expiration.
00:C2D3   8   8   LDA #$15
00:C2D5   8   8   JSL $008549
00:C2D9   8   8   LDA $09FF         ; Compare raw HP to capacity.
00:C2DC   8   8   CMP $1FD1
00:C2DF   8   8   BEQ $00:C2E5      ; Equality skips the HP increment but still consumes a tick.
00:C2E1   8   8   INC A
00:C2E2   8   8   STA $09FF         ; The queued sample will see the new HP value.
00:C2E5   8   8   DEC $2B           ; Consume one remaining tick.
00:C2E7   8   8   LDA $2D
00:C2E9   8   8   BEQ $00:C2F0      ; Partial tanks debit each tick.
00:C2EB   8   8   LDA $2B
00:C2ED   8   8   LSR A
00:C2EE   8   8   BCC $00:C2F5      ; For full tanks, even remaining counts skip the debit.
00:C2F0   8   8   LDX $2C
00:C2F2   8   8   DEC $1FB6,X       ; Debit the latched reserve.
00:C2F5   8   8   LDA $2B
00:C2F7   8   8   BNE $00:C300      ; A remaining budget returns immediately.
00:C2F9   8   8   JSR $C5DA         ; Finish with the reserve redistribution helper.
00:C2FC   8   8   STZ $34           ; Clear busy.
00:C2FE   8   8   STZ $03           ; Return to navigation.
00:C300   8   8   RTS               ; Always resume at $C23F on this return path.
```

### 00:C9F4

Adjacent reserve builder shares the byte cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:C9F4   8   8   LDX #$00          ; Discard any incoming X and start at reserve index zero.
00:C9F6   8   8   LDA $1FB6,X
00:C9F9   8   8   BPL $00:CA0D      ; The first nonnegative ownership byte ends the scan, even if later bytes exist.
00:C9FB   8   8   AND #$0F
00:C9FD   8   8   CMP #$0F
00:C9FF   8   8   BCC $00:CA03      ; Display uses the low nibble. Values below 15 pass unchanged.
00:CA01   8   8   LDA #$0E          ; Clamp 15 to 14.
00:CA03   8   8   PHX
00:CA04   8   8   JSR $CA0E         ; Append a pair of fixed-size records, preserving the slot index on the stack.
00:CA07   8   8   PLX
00:CA08   8   8   INX
00:CA09   8   8   CPX #$04
00:CA0B   8   8   BNE $00:C9F6      ; Process at most four slots.
00:CA0D   8   8   RTS
```

### 00:CA0E

Two reserve headers, each eight bytes including payload.

```asm
; Source    M   X   Instruction       Interpretation
00:CA0E   8   8   STA $0000         ; Reuse the absolute scratch byte after the health builder has finished with it.
00:CA11   8   8   TXA
00:CA12   8   8   ASL A             ; Double the reserve index for a word table.
00:CA13   8   8   TAX
00:CA14   8   8   LDY $00A5         ; Reload the published end as byte Y.
00:CA17   8   8   LDA #$80
00:CA19   8   8   STA $0600,Y
00:CA1C   8   8   STA $0608,Y       ; Both headers use the same mode.
00:CA1F   8   8   REP #$20
00:CA21  16   8   LDA $9C7E,X       ; Read a destination from the data bank using the doubled index.
00:CA24  16   8   STA $0601,Y
00:CA27  16   8   CLC
00:CA28  16   8   ADC #$0020        ; The second address is 32 words beyond the first.
00:CA2B  16   8   STA $0609,Y
00:CA2E  16   8   SEP #$20
00:CA30   8   8   LDA #$04
00:CA32   8   8   STA $0603,Y
00:CA35   8   8   STA $060B,Y       ; Each length byte is four.
```

### 00:CA71

Reserve record publication.

```asm
; Source    M   X   Instruction       Interpretation
00:CA71   8   8   TYA               ; Read the saved base offset in Y.
00:CA72   8   8   CLC
00:CA73   8   8   ADC #$10          ; Advance by 16 bytes per processed reserve.
00:CA75   8   8   STA $00A5         ; Publish the same absolute byte cursor as the health helper.
00:CA78   8   8   RTS
```

### 00:C65C

Separate window update after both active requests.

```asm
; Source    M   X   Instruction       Interpretation
00:C65C   8   8   LDA $2E           ; Load the pause record's window selector, replacing the accumulator.
00:C65E   8   8   REP #$30
00:C660  16  16   BNE $00:C678      ; Choose the alternate window using the load's Z flag. REP changed only the widths.
```

### 00:C68C

Window update return.

```asm
; Source    M   X   Instruction       Interpretation
00:C68C  16  16   SEP #$30          ; Reestablish byte widths.
00:C68E   8   8   LDA $2E
00:C690   8   8   EOR #$01          ; Toggle the selector for the next call.
00:C692   8   8   STA $2E
00:C694   8   8   RTS               ; Return via the enclosing phase call.
```

### 00:815F

Opening scheduler helper.

```asm
; Source    M   X   Instruction       Interpretation
00:815F   8   8   PHX               ; Save X, Y and P before changing widths.
00:8160   8   8   PHY
00:8161   8   8   PHP
00:8162   8   8   REP #$20
00:8164  16   8   SEP #$10
00:8166  16   8   LDA #$0102        ; Select the one-pass wait record.
00:8169  16   8   BRA $00:8175      ; Continue in the scheduler with the word argument.
```

### 00:8175

Suspend the current task.

```asm
; Source    M   X   Instruction       Interpretation
00:8175  16   8   LDX $A0
00:8177  16   8   STA $30,X         ; Store the request in the active task record.
00:8179  16   8   TSC
00:817A  16   8   STA $34,X         ; Save the stack pointer for resumption.
00:817C  16   8   SEP #$30
00:817E   8   8   BRA $00:8118      ; Transfer control back to the scheduler.
```

### 08:827F

Inline consumer, ROM $08:827F executing at $7E:227F.

Executed from `7E:227F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:827F  7E:227F   8   8   LDA $A5           ; In the interrupt copy D=0. Read the same byte the producers publish through absolute $00A5.
08:8281  7E:2281   8   8   BEQ $08:82CC      ; An empty queue skips to runtime $7E:22CC.
08:8283  7E:2283   8   8   LDA #$01
08:8285  7E:2285   8   8   STA $4300         ; Use incrementing-source mode 1 on channel zero.
08:8288  7E:2288   8   8   LDA #$18
08:828A  7E:228A   8   8   STA $4301         ; Select the adjacent destination port pair.
08:828D  7E:228D   8   8   CLC               ; Start the first byte cursor addition with carry clear.
08:828E  7E:228E   8   8   LDX #$00          ; Read records from offset zero.
```

### 08:8290

Header consumption and exact end comparison in the relocated routine.

Executed from `7E:2290` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8290  7E:2290   8   8   LDA $0600,X
08:8293  7E:2293   8   8   STA $2115         ; Use record offset 0 as the increment mode.
08:8296  7E:2296   8   8   LDA $0601,X
08:8299  7E:2299   8   8   STA $2116         ; Install the destination low byte.
08:829C  7E:229C   8   8   LDA $0602,X
08:829F  7E:229F   8   8   STA $2117         ; Install its high byte.
08:82A2  7E:22A2   8   8   LDA $0603,X
08:82A5  7E:22A5   8   8   STA $4305         ; Use offset 3 as the transfer byte count.
08:82A8  7E:22A8   8   8   STZ $4306         ; Clear the high count byte.
08:82AB  7E:22AB   8   8   INX               ; Four increments advance X to the start of the payload.
08:82AC  7E:22AC   8   8   INX
08:82AD  7E:22AD   8   8   INX
08:82AE  7E:22AE   8   8   INX
08:82AF  7E:22AF   8   8   STX $4302         ; Use X as the source low byte.
08:82B2  7E:22B2   8   8   LDA #$06
08:82B4  7E:22B4   8   8   STA $4303         ; The source page is $06.
08:82B7  7E:22B7   8   8   STZ $4304         ; Bank zero mirrors this section of WRAM.
08:82BA  7E:22BA   8   8   LDA #$01
08:82BC  7E:22BC   8   8   STA $420B         ; Submit the payload on channel zero.
08:82BF  7E:22BF   8   8   TXA
08:82C0  7E:22C0   8   8   ADC $05FF,X       ; Add its byte length from one byte behind the payload cursor. A valid continuation has C clear from CPX below.
08:82C3  7E:22C3   8   8   BCS $08:82C3      ; A carry repeats this branch. Well-formed records stay within the byte cursor.
08:82C5  7E:22C5   8   8   TAX
08:82C6  7E:22C6   8   8   CPX $A5           ; Compare with the exact published end.
08:82C8  7E:22C8   8   8   BNE $08:8290      ; Continue at runtime $7E:2290 if unequal.
08:82CA  7E:22CA   8   8   STZ $A5           ; Clear the byte cursor only after reaching the end.
08:82CC  7E:22CC   8   8   JMP $2408         ; The short jump executes in bank $7E and continues at $7E:2408.
```

### 00:966D

Initial maximum HP.

```asm
; Source    M   X   Instruction       Interpretation
00:966D   8   8   LDA #$10
00:966F   8   8   STA $1FD1         ; Start at 16 points. The health request then occupies 16 bytes including the header.
```

### 01:E4CA

Capacity rises in single-point grants.

```asm
; Source    M   X   Instruction       Interpretation
01:E4CA   8   8   LDA $09FF
01:E4CD   8   8   AND #$7F
01:E4CF   8   8   BEQ $01:E4FC      ; Zero masked HP bypasses a grant.
01:E4D1   8   8   DEC $26
01:E4D3   8   8   BNE $01:E500      ; Wait while the divider is nonzero.
01:E4D5   8   8   LDA #$04
01:E4D7   8   8   STA $26           ; Reload four on expiration.
01:E4D9   8   8   LDA $1FD1
01:E4DC   8   8   INC A             ; Advance the capacity by one.
01:E4DD   8   8   CMP #$20
01:E4DF   8   8   BCC $01:E4E7      ; A result below 32 skips the clamp.
01:E4E1   8   8   LDA #$06
01:E4E3   8   8   STA $03
01:E4E5   8   8   LDA #$20          ; Limit the new capacity to 32.
01:E4E7   8   8   STA $1FD1         ; Store the updated maximum.
01:E4EA   8   8   INC $09FF         ; Increment HP alongside capacity, as in NativeX2HeartTank.ApplyX2HeartTankTick.
```

## Sources

- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x2/x2-sub-tanks.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `XSharpShared/Engine/Menus/X2PauseMenuRaster.cs`
- `XSharpShared/Engine/Menus/X2PauseMenuController.cs`
- `XSharp/Engine/SubTanks.cs`
- `XSharp/Engine/NativeX2HeartTank.cs`

## Open questions

- Comparison used the source expressions and valid view inputs only. No engine or cartridge execution established queue timing, screen output or reachability of a tagged HP byte during pause.
- The service performs no validation of capacity, HP or queue space. The post-decrement group loop assumes at least one group. XSharp accepts even capacities from 16 through 32 and HP from zero through capacity. Odd intermediate capacities and raw status bits are outside that comparison.
- The consumer excerpt uses ROM addresses for the interrupt copy. Its runtime PC lies in bank $7E. The scheduling calls allow other work to run and do not prove a particular interrupt drained the queue before either routine resumed.
