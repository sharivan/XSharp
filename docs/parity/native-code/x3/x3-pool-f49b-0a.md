# X3 — Door-side player and pause flags

Static X3 USA, SHA1 B226F7EC59283B05C1E276E2F433893F45027CAC. The family 0 event at $01:CEDE updates flags through player overlap. All 54 packaged markers matched the placement inventory. Parameter zero occurs 25 times and sets bit 5 of $1F5D only with a nonzero player selector. The other 29 use parameter one and clear bit 7 outside actions $1C and $1E. Door entry sets that same bit. In 52 cases an ID $07 or $11 door lies in the same stage within 80 vertical pixels, with its X exactly 24 right of the parameter-zero marker or 32 left of the parameter-one marker. Stage $07 index 102 and stage $0A index 44 fail that test. This is a spatial association, not a link field. Counts by hex stage are 01=6, 02=4, 03=5, 04=6, 05=4, 06=5, 07=6, 08=6, 0A=6, 0B=2 and 0E=4. The slot has no movement, timer or child creation here. The regular and restricted item passes both establish byte widths. The descriptor uses the customary bank $06 with a program-bank $80 dispatch table.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Family zero pool | $1518 | 768 | Sixteen $30-byte slots end just before $1818. D is the current slot address. | `80:DAA2`, `80:DAA5`, `80:DAB7`, `80:DABA` |
| Item direct page | +$00 | 1 | Nonzero means active. The restricted pass needs bit 7. | `80:DAA8`, `80:DACA`, `02:D92A` |
| Item direct page | +$01 | 1 | Initialization flag incremented on the first update and cleared on retirement. | `01:CEDE`, `01:CEE2`, `02:D92A` |
| Item direct page | +$02 | 1 | Zero requires overlap. A nonzero value bypasses both overlap and mode selection. | `01:CEEC`, `01:CEEE`, `01:CF08`, `02:D92C` |
| Item direct page | +$0A | 1 | Local ID $0A for this directory only. | `80:DB00` |
| Item direct page | +$0B | 1 | Zero requests bit 5 with an alternate player. Any nonzero value tests the player action before clearing bit 7. | `01:CEFE`, `01:CF00` |
| Item direct page | +$0C | 2 | Little-endian WRAM source offset. The optional rearm byte lives at $7E plus this offset. | `02:D91B`, `02:D924` |
| Item direct page | +$20 | 2 | Pointer assembled by two byte stores. The data bank is implicit. | `01:CEE6`, `01:CEEA`, `04:CC5D` |
| Data bank $06 | $D82D | 4 | Four consumed bytes give centered signed offsets (0,0) and half extents (16,48) in pixels. Contact expands these by the player extents. | `01:CEE6`, `01:CEEA`, `04:CC9C`, `04:CCA7` |
| Low RAM | $09DA | 1 | Player action. $1C and $1E defer the marker release. The request consumer separately excludes $76. | `01:CF13`, `01:CF18`, `01:CF1C`, `00:A313` |
| Low RAM | $0A8E | 1 | Player selector. The parameter-zero marker tests the entire byte. The later selector gate tests bit 1 only. | `01:CF02`, `00:CBD3`, `00:CBD6` |
| Low RAM | $1F5D | 1 | Shared flags. Bit 5 is requested at overlap and later promoted to bit 6. Door opening sets bit 7, which the nonzero marker mode clears independently. | `01:CF0C`, `01:CF21`, `01:E0F7`, `00:A31A`, `00:A31E`, `00:CBCE` |
| Low RAM | $1F11 | 1 | Selector result 0, 2 or 4 on the three observed paths. A set door bit forces 4 when that test executes. | `00:CBE6`, `00:CBEF`, `00:CBF8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F4AF` | `FA F4` | `80` | `80:F4FA` | `80:DB04` | Word entry for local ID $0A at $F49B plus $14. |
| `80:F4FB` | `DE CE 01` | encoded | `01:CEDE` | `80:F4FA` | JSL operand of the marker bridge. |
| `80:DAAD` | `F0 DA` | `80` | `80:DAF0` | `80:DAAC` | Regular item update with a position snapshot. |
| `80:DAD1` | `FA DA` | `80` | `80:DAFA` | `80:DAD0` | Restricted item pass joins after the position snapshot. |
| `01:CEF6` | `5C CC 04` | encoded | `04:CC5C` | `01:CEF5` | Check overlap with the player. |
| `01:CF10` | `17 D9 02` | encoded | `02:D917` | `01:CF0F` | Retire after the bit-5 write. |
| `01:CF25` | `17 D9 02` | encoded | `02:D917` | `01:CF24` | Retire after the bit-7 clear. |
| `01:E0F2` | `E8 D0 04` | encoded | `04:D0E8` | `01:E0F1` | Player handoff in the associated door path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DAA0

Visit the ordinary family-zero pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DAA0   8   8   REP #$20
80:DAA2  16   8   LDA #$1518        ; Start at $1518.
80:DAA5  16   8   TCD               ; Install the current slot as D.
80:DAA6  16   8   SEP #$30          ; Reset both register widths before the event.
80:DAA8   8   8   LDA $00
80:DAAA   8   8   BEQ $80:DAAF      ; Zero status skips dispatch.
80:DAAC   8   8   JSR $DAF0         ; Snapshot the position before dispatching.
80:DAAF   8   8   LDA $1F28
80:DAB2   8   8   BNE $80:DADD      ; A change to the update mask switches continuation.
80:DAB4   8   8   REP #$21          ; Widen A and clear carry. X can still be wide on return.
80:DAB6  16   8   TDC
80:DAB7  16   8   ADC #$0030        ; Advance by $30 bytes.
80:DABA  16   8   CMP #$1818        ; Exclusive end $1818 yields sixteen records.
80:DABD  16   8   BCC $80:DAA5      ; Repeat with the next D.
```

### 80:DAC8

Restricted pass selects only negative active bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:DAC8  16   8   SEP #$30          ; Normalize widths after TCD.
80:DACA   8   8   LDA $00
80:DACC   8   8   BEQ $80:DADD      ; Skip empty records.
80:DACE   8   8   BPL $80:DAD5      ; Positive active bytes skip the state call.
80:DAD0   8   8   JSR $DAFA         ; Use the shared dispatch without saving coordinates.
80:DAD3   8   8   BRA $80:DADD      ; Recheck the mask.
```

### 80:DAF0

Index the local item directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DAF0   8   8   REP #$20
80:DAF2  16   8   LDA $05
80:DAF4  16   8   STA $22           ; Save integer X for the ordinary pass.
80:DAF6  16   8   LDA $08
80:DAF8  16   8   STA $24           ; Save integer Y.
80:DAFA  16   8   SEP #$20          ; Restore byte A. A restricted call enters here with byte A already.
80:DAFC   8   8   LDA #$80
80:DAFE   8   8   TRB $0E           ; Clear the prior submission bit.
80:DB00   8   8   LDA $0A           ; Read the family-local ID.
80:DB02   8   8   ASL A             ; Double the byte ID.
80:DB03   8   8   TAX
80:DB04   8   8   JMP ($F49B,X)     ; Use the bank-local word at $F49B plus the scaled ID.
```

### 80:F4FA

Call the marker handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F4FA   8   8   JSL $01CEDE       ; ID $0A selects this long call.
80:F4FE   8   8   RTS               ; RTS accepts either return index width.
```

### 01:CEDE

Initialize the trigger rectangle and require overlap.

```asm
; Source    M   X   Instruction       Interpretation
01:CEDE   8   8   LDA $01           ; This is a zero versus nonzero initialization flag, not a word offset.
01:CEE0   8   8   BNE $01:CEEC      ; Skip pointer setup after the first dispatch.
01:CEE2   8   8   INC $01           ; Advance the initialization flag to one.
01:CEE4   8   8   LDA #$2D
01:CEE6   8   8   STA $20           ; Install low byte $2D of the rectangle address.
01:CEE8   8   8   LDA #$D8
01:CEEA   8   8   STA $21           ; Install high byte $D8 for DB:$D82D.
01:CEEC   8   8   LDA $02           ; Test a separate phase byte.
01:CEEE   8   8   BNE $01:CF13      ; Any nonzero phase branches directly to the player-action test.
01:CEF0   8   8   REP #$10          ; Widen X and Y, keeping A in byte mode.
01:CEF2   8  16   LDX #$09D8        ; Use the player record at $09D8.
01:CEF5   8  16   JSL $04CC5C       ; The shared contact test returns carry and preserves word indexes.
01:CEF9   8  16   BCS $01:CEFC      ; Carry set reaches the parameter gate.
01:CEFB   8  16   RTL               ; On a miss, leave the record active and return with X still wide.
```

### 01:CEFC

Choose the marker mode, then inspect the player selector.

```asm
; Source    M   X   Instruction       Interpretation
01:CEFC   8  16   SEP #$10          ; Narrow indexes again before the mode test.
01:CEFE   8   8   LDA $0B
01:CF00   8   8   BNE $01:CF13      ; Every nonzero parameter selects the door-side release check.
01:CF02   8   8   LDA $0A8E         ; Parameter zero tests the full player selector byte.
01:CF05   8   8   BNE $01:CF08      ; A nonzero byte admits the request.
01:CF07   8   8   RTL               ; Zero leaves the trigger eligible for another update.
```

### 01:CF08

Request the alternate pause path.

```asm
; Source    M   X   Instruction       Interpretation
01:CF08   8   8   INC $02           ; Increment the phase just before retirement.
01:CF0A   8   8   LDA #$20
01:CF0C   8   8   TSB $1F5D         ; OR $20 into $1F5D without clearing the other flags.
01:CF0F   8   8   JML $02D917       ; Jump to source rearm and slot release.
```

### 01:CF13

Defer release while the player is crossing or held.

```asm
; Source    M   X   Instruction       Interpretation
01:CF13   8   8   LDA $09DA         ; Load the player action byte.
01:CF16   8   8   CMP #$1C
01:CF18   8   8   BEQ $01:CF1E      ; Keep the marker for action $1C.
01:CF1A   8   8   CMP #$1E
01:CF1C   8   8   BNE $01:CF1F      ; Every value other than $1C or $1E takes the release path.
01:CF1E   8   8   RTL               ; No phase write occurs. A normal phase-zero placement must still overlap next time.
```

### 01:CF1F

Remove the door-side restriction.

```asm
; Source    M   X   Instruction       Interpretation
01:CF1F   8   8   LDA #$80
01:CF21   8   8   TRB $1F5D         ; Clear bit 7 only. This branch does not undo a bit-5 request.
01:CF24   8   8   JML $02D917       ; Rearm the source before freeing this record.
```

### 04:CC5C

Require the actor descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:CC5C   8  16   PHY
04:CC5D   8  16   LDY $20           ; Get the local word at +$20.
04:CC5F   8  16   BNE $04:CC64      ; A nonzero pointer allows a check of the player rectangle.
04:CC61   8  16   PLY
04:CC62   8  16   CLC               ; Null returns a miss.
04:CC63   8  16   RTL
```

### 04:CC64

Require the player descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:CC64   8  16   LDY $0020,X       ; Read the target's rectangle pointer from $09F8.
04:CC67   8  16   BNE $04:CC6C      ; Only a nonzero address reaches coordinate comparison.
04:CC69   8  16   PLY
04:CC6A   8  16   CLC               ; Otherwise return carry clear.
04:CC6B   8  16   RTL
```

### 04:CC92

Resolve the marker and player half extents.

```asm
; Source    M   X   Instruction       Interpretation
04:CC92   8  16   LDY $0020,X       ; Y holds the target descriptor.
04:CC95   8  16   LDX $20           ; X now holds the trigger descriptor.
04:CC97   8  16   PHD
04:CC98   8  16   PEA $0000
04:CC9B   8  16   PLD               ; Move direct page to scratch RAM after saving D.
04:CC9C   8  16   LDA $0002,X       ; Offset 2 is the trigger half-width.
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y       ; Add the player half-width as a byte.
04:CCA3   8  16   STA $00           ; Store the horizontal total.
04:CCA5   8  16   STZ $01           ; Zero-extend it.
04:CCA7   8  16   LDA $0003,X       ; Offset 3 supplies the trigger half-height.
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y       ; Add the player half-height.
04:CCAE   8  16   STA $02           ; Store the vertical total.
04:CCB0   8  16   STZ $03           ; Zero-extend this total too.
```

### 04:CCF4

Horizontal contact includes exact edge equality.

```asm
; Source    M   X   Instruction       Interpretation
04:CCF4  16  16   STA $04           ; Store the absolute horizontal separation.
04:CCF6  16  16   LDA $00
04:CCF8  16  16   SEC
04:CCF9  16  16   SBC $04           ; Subtract it from the half-width sum.
04:CCFB  16  16   INC A             ; Depth gains one without changing carry.
04:CCFC  16  16   STA $04
04:CCFE  16  16   BIT $0F
04:CD00  16  16   BMI $04:CD06
04:CD02  16  16   EOR #$FFFF
04:CD05  16  16   INC A
04:CD06  16  16   STA $00           ; Record the directed correction.
04:CD08  16  16   BCC $04:CD5F      ; A borrow rejects overlap before the Y test.
```

### 04:CD4B

Return the vertical carry result.

```asm
; Source    M   X   Instruction       Interpretation
04:CD4B  16  16   STA $06           ; Store the absolute vertical separation.
04:CD4D  16  16   LDA $02
04:CD4F  16  16   SEC
04:CD50  16  16   SBC $06           ; Equality leaves carry set.
04:CD52  16  16   INC A             ; The extra one affects depth only.
04:CD53  16  16   STA $06
04:CD55  16  16   BIT $0F
04:CD57  16  16   BMI $04:CD5D
04:CD59  16  16   EOR #$FFFF
04:CD5C  16  16   INC A
04:CD5D  16  16   STA $02           ; Save the signed correction.
04:CD5F  16  16   SEP #$20          ; Restore byte A.
04:CD61   8  16   PLD               ; Restore D and both word indexes.
04:CD62   8  16   PLX
04:CD63   8  16   PLY
04:CD64   8  16   RTL               ; The caller branches on carry.
```

### 02:D917

Rearm the source and reset the local record.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Use word indexes to read the source offset.
02:D91B   8  16   LDX $0C
02:D91D   8  16   BEQ $02:D928      ; Null skips the source write.
02:D91F   8  16   PHB               ; Save DB.
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Install bank $7E.
02:D924   8  16   STZ $0000,X       ; Zero one byte at the placement's saved offset.
02:D927   8  16   PLB               ; Restore DB.
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear status and initialization flag together.
02:D92C  16  16   STZ $02           ; Clear phase and its neighbor.
02:D92E  16  16   STZ $0E           ; Clear both presentation flags.
02:D930  16  16   SEP #$20          ; Only A is restored to byte width.
02:D932   8  16   RTL
```

### 01:E0F1

Trace the bit-7 writer in the door sequence.

```asm
; Source    M   X   Instruction       Interpretation
01:E0F1   8   8   JSL $04D0E8       ; The separate door handler requests the held player action.
01:E0F5   8   8   LDA #$80
01:E0F7   8   8   TSB $1F5D         ; Set the same bit that this marker clears.
```

### 00:A2FA

Follow bit 5 to the alternate pause request.

```asm
; Source    M   X   Instruction       Interpretation
00:A2FA   8   8   LDA $1F4F
00:A2FD   8   8   BNE $00:A36F      ; Skip this pass when $1F4F is nonzero.
00:A2FF   8   8   LDA $0A56
00:A302   8   8   LSR A
00:A303   8   8   BCS $00:A36F      ; Bit zero of $0A56 inhibits it as well.
00:A305   8   8   LDA $09FF
00:A308   8   8   AND #$7F
00:A30A   8   8   BEQ $00:A36F      ; Require nonzero low seven health bits.
00:A30C   8   8   LDA $1F5D
00:A30F   8   8   AND #$20          ; Keep the marker request mask in A.
00:A311   8   8   BEQ $00:A323      ; When absent, use the ordinary input test.
00:A313   8   8   LDX $09DA
00:A316   8   8   CPX #$76
00:A318   8   8   BEQ $00:A323      ; Action $76 also takes that path without consuming this bit.
00:A31A   8   8   TRB $1F5D         ; Clear bit 5.
00:A31D   8   8   ASL A             ; Shift the request to bit 6.
00:A31E   8   8   TSB $1F5D         ; Set the alternate-opening bit in the same byte.
00:A321   8   8   BRA $00:A338      ; Bypass the ordinary $0A13 input test.
```

### 00:CBB2

Verify that the door bit affects a separate selector.

```asm
; Source    M   X   Instruction       Interpretation
00:CBB2   8   8   LDA $09DA
00:CBB5   8   8   CMP #$2C
00:CBB7   8   8   BEQ $00:CBF6      ; Player action $2C chooses the restricted result.
00:CBB9   8   8   CMP #$76
00:CBBB   8   8   BEQ $00:CBF6      ; So does action $76.
00:CBBD   8   8   LDA $1FAE
00:CBC0   8   8   BEQ $00:CBF6      ; Stage zero selects the restricted result.
00:CBC2   8   8   CMP #$09
00:CBC4   8   8   BEQ $00:CBF6      ; Also exclude stage $09.
00:CBC6   8   8   CMP #$0C
00:CBC8   8   8   BEQ $00:CBF6      ; Exclude stage $0C.
00:CBCA   8   8   CMP #$0D
00:CBCC   8   8   BEQ $00:CBF6      ; Exclude stage $0D.
00:CBCE   8   8   BIT $1F5D         ; BIT obtains N directly from bit 7.
00:CBD1   8   8   BMI $00:CBF6      ; If set choose result 4 before testing $0A8E.
00:CBD3   8   8   LDA $0A8E
00:CBD6   8   8   BIT #$02
00:CBD8   8   8   BNE $00:CBED      ; Selector bit 1 chooses result 2.
00:CBDA   8   8   LDA $1FE1
00:CBDD   8   8   BIT #$01
00:CBDF   8   8   BNE $00:CBF6      ; Test a separate restriction at $1FE1.
00:CBE1   8   8   BIT $1FB2
00:CBE4   8   8   BVS $00:CBF6      ; Bit 6 of $1FB2 can still force result 4.
00:CBE6   8   8   STZ $1F11         ; The remaining path stores zero.
00:CBE9   8   8   LDY #$94
00:CBEB   8   8   BRA $00:CBFD      ; Join the common consumer.
```

### 00:CBED

Alternate selector result.

```asm
; Source    M   X   Instruction       Interpretation
00:CBED   8   8   LDA #$02
00:CBEF   8   8   STA $1F11         ; Store two in $1F11.
00:CBF2   8   8   LDY #$92
00:CBF4   8   8   BRA $00:CBFD      ; Join the common consumer.
```

### 00:CBF6

Restricted selector result.

```asm
; Source    M   X   Instruction       Interpretation
00:CBF6   8   8   LDA #$04
00:CBF8   8   8   STA $1F11         ; Store four in $1F11.
00:CBFB   8   8   LDY #$96
```

## Sources

- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/bosses/review/x3-room-doors/Rooms.md`
- `docs/bosses/review/x3-room-doors/Timing.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel`
- `XSharp/Engine/IO/LevelEntityLoader.cs`

## Open questions

- The 15 original event streams were checked statically. This does not establish frame timing, marker activation or which nearby door each row serves. No official actor name or direct door pointer was found.
- A preexisting nonzero +$02 would bypass the overlap test. The observed write increments it immediately before clearing the slot, so a persistent latch cannot be inferred.
- The companion pause research reports character switching disabled in XSharp. Runtime parity of these marker writes, the switch UI and other writers of $1F5D has not been verified.
