# X3 — Player palette wrapper, effect reset and restored object lists

X3 USA $04:B6D0 preserves the processor status across the near palette call. The door and capsule pass M16/X16 while the station and another actor use M8/X8. Restoring the width bits does not recover register values. Some callers first clear seven player bytes at $04:8E81. The bank-zero restore path instead tests $0A66, conditionally refreshes the palette and clears five bytes, then always resets four global bytes and moves selected objects beyond the camera. This path filters pointers in four restored lists, without scanning every live slot. All listed routines execute at their ROM bus addresses. The bank $7F copies supply data, not relocated code.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Restored WRAM | $0740 | 64 | 32 little-endian object offsets. Both eligible pointer intervals are half-open. Other values skip the position write. | `00:A3FB`, `00:A417` |
| Restored WRAM | $0780 | 64 | 32 little-endian object offsets. Both eligible pointer intervals are half-open. Other values skip the position write. | `00:A421`, `00:A43D` |
| Restored WRAM | $07C0 | 64 | 32 little-endian object offsets. Both eligible pointer intervals are half-open. Other values skip the position write. | `00:A447`, `00:A463` |
| Restored WRAM | $0800 | 64 | 32 little-endian object offsets. Both eligible pointer intervals are half-open. Other values skip the position write. | `00:A46D`, `00:A489` |
| Player WRAM | $0A30 | 2 | Two separate state bytes zeroed by the full reset. The conditional post-restore reset omits both. | `04:8E83`, `04:8E95` |
| Player WRAM | $0A32 | 2 | Adjacent state bytes cleared individually, high address first, by both reset paths. | `04:8E86`, `04:8E89`, `00:A508`, `00:A50B` |
| Player WRAM | $0A66 | 1 | A nonzero byte suppresses the bank-zero refresh and subset reset, without suppressing the list pass. | `04:8E8C`, `00:A4FD`, `00:A50E` |
| Player WRAM | $0A67 | 1 | Second adjacent byte cleared on both reset paths, without a branch test here. | `04:8E8F`, `00:A511` |
| Player WRAM | $0A8F | 1 | Separate effect byte reset by either path. | `04:8E92`, `00:A514` |
| Player WRAM | $0A54 | 1 | Byte incremented before the station refresh but after the other actor refreshes. The station cancellation path guards against underflow. | `03:D7AE`, `03:AA8C`, `05:C85C`, `03:D93B`, `03:D940` |
| Player WRAM | $0A0B | 1 | Weapon selection. At the station $12 bypasses both preparation and player palette refresh. | `03:D7A7`, `03:D7AA` |
| Palette buffer | $0300 | 4 | Four bytes cleared by separate byte stores on either station admission path. | `03:D7BB`, `03:D7BE`, `03:D7C1`, `03:D7C4` |
| Global WRAM | $1F37 | 1 | Bit 6 gates the post-copy reset service at both bank-zero sites. | `00:8DC4`, `00:9CB7` |
| Global WRAM | $1FAE | 1 | Unsigned stage index used to look up a one-byte capsule reward and to adjust actor facing in stages $06 and $0A. | `13:C376`, `05:C873` |
| ROM bank $06 | $CCFA | 11 | Stage reward entries through index $0A inclusive. Entry $0A contains $08. This caller does not check the index bound. | `13:C37D`, `13:C380` |
| Bank $7F | $B40C | 384 | Saved block copied to $00:0700. Four contiguous 64-byte pointer lists occupy offsets $40 through $13F within the restored block. | `00:A39E`, `00:A3A7` |
| Direct page | $00 | 2 | Scratch word storing camera X plus 384, then reused by all four passes. | `00:A3F6`, `00:A415`, `00:A43B`, `00:A461`, `00:A487` |
| Listed object | +$05 | 2 | Integer X word replaced for every accepted list entry. This loop does not clear the active flag. | `00:A417`, `00:A43D`, `00:A463`, `00:A489` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B6D2` | `D6 B6` | `04` | `04:B6D6` | `04:B6D1` | Program-bank near call to the common selector. Only the wrapper preserves the incoming status. |
| `04:8E9B` | `2B 80 01` | encoded | `01:802B` | `04:8E9A` | CPU command request after clearing the player effect bytes. |
| `01:E104` | `D0 B6 04` | encoded | `04:B6D0` | `01:E103` | Word-width door refresh after the velocity save. |
| `03:D7B2` | `81 8E 04` | encoded | `04:8E81` | `03:D7B1` | Station preparation when selection differs from $12. |
| `03:D7B6` | `D0 B6 04` | encoded | `04:B6D0` | `03:D7B5` | Refresh after the seven-byte reset. |
| `03:AA74` | `5C CC 04` | encoded | `04:CC5C` | `03:AA73` | Overlap with the object addressed by the word index. |
| `03:AA85` | `81 8E 04` | encoded | `04:8E81` | `03:AA84` | Narrow the index and clear the player effect bytes. |
| `03:AA89` | `D0 B6 04` | encoded | `04:B6D0` | `03:AA88` | Byte-width wrapper after the linked-object store. |
| `00:FCD4` | `37 C8 05` | encoded | `05:C837` | `00:FCD3` | Long dispatch into the object phase table. |
| `05:C83C` | `42 C8` | `05` | `05:C842` | `05:C839` | Offset zero initializes the actor and restores player effects. |
| `05:C83E` | `96 C8` | `05` | `05:C896` | `05:C839` | Offset two reaches the secondary dispatch. |
| `05:C840` | `07 CA` | `05` | `05:CA07` | `05:C839` | Offset four selects a separate handler outside this review. |
| `05:C843` | `5C E1 02` | encoded | `02:E15C` | `05:C842` | Common object initialization and descriptor lookup. |
| `05:C849` | `5B 80 01` | encoded | `01:805B` | `05:C848` | First load the actor resource, then restore the player separately. |
| `05:C855` | `81 8E 04` | encoded | `04:8E81` | `05:C854` | Full effect reset immediately before the player refresh. |
| `05:C859` | `D0 B6 04` | encoded | `04:B6D0` | `05:C858` | Player refresh before the local stage-dependent facing calculation. |
| `13:C391` | `5B 80 01` | encoded | `01:805B` | `13:C390` | Load the final beam resource selected in word Y. |
| `13:C395` | `D0 B6 04` | encoded | `04:B6D0` | `13:C394` | Restore the player palette separately from the beam. |
| `00:8DC2` | `8F A3` | `00` | `00:A38F` | `00:8DC1` | Near call restores saved data from bank $7F. |
| `00:9CB5` | `8F A3` | `00` | `00:A38F` | `00:9CB4` | Near call restores saved data from bank $7F. |
| `00:8DCA` | `FD A4` | `00` | `00:A4FD` | `00:8DC9` | Near call after the bit 6 test. |
| `00:9CBD` | `FD A4` | `00` | `00:A4FD` | `00:9CBC` | Near call after the bit 6 test. |
| `00:A503` | `D0 B6 04` | encoded | `04:B6D0` | `00:A502` | Refresh only when the saved effect-state byte is zero. |
| `00:A529` | `EE A3` | `00` | `00:A3EE` | `00:A528` | Near tail jump to four bounded pointer-list passes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B6D0

Save the caller status for a cross-bank palette refresh. The byte form is shown. The same three instructions also accept word widths.

```asm
; Source    M   X   Instruction       Interpretation
04:B6D0   8   8   PHP               ; Save P before the near routine changes widths. Neither A nor the indexes are saved here.
04:B6D1   8   8   JSR $B6D6         ; The selector sets M8/X16 at entry and reaches SEP #$30 at $04:B71A before RTS.
04:B6D4   8   8   PLP               ; Restore caller flags, including M and X. The high halves of the indexes were cleared when the selector narrowed them.
```

### 04:B6D5

Return to the long caller with its original widths.

```asm
; Source    M   X   Instruction       Interpretation
04:B6D5   8   8   RTL               ; Shown for M8/X8. On the door and capsule paths this same RTL executes with M16/X16.
```

### 04:8E81

Clear seven player bytes before selected external refreshes.

```asm
; Source    M   X   Instruction       Interpretation
04:8E81   8   8   SEP #$30          ; Force M8/X8 even if the caller was using a word index. There is no status save here.
04:8E83   8   8   STZ $0A30         ; Clear $0A30. The conditional bank-zero reset omits this byte.
04:8E86   8   8   STZ $0A33         ; Clear $0A33 before its lower neighbor.
04:8E89   8   8   STZ $0A32         ; Clear $0A32.
04:8E8C   8   8   STZ $0A66         ; Clear the byte which independently guards the bank-zero palette refresh.
04:8E8F   8   8   STZ $0A67         ; Clear $0A67.
04:8E92   8   8   STZ $0A8F         ; Also clear the separate byte $0A8F.
04:8E95   8   8   STZ $0A31         ; Clear $0A31 last. This byte is also absent from the bank-zero reset.
04:8E98   8   8   LDA #$03
04:8E9A   8   8   JSL $01802B       ; Issue the shared CPU command request. Its status restore returns the already narrowed widths.
04:8E9E   8   8   RTL               ; Return with byte indexes regardless of entry width.
```

### 01:E0FA

Door caller uses a word-sized velocity save and a word-width refresh.

```asm
; Source    M   X   Instruction       Interpretation
01:E0FA   8   8   REP #$20          ; Widen A for the horizontal velocity.
01:E0FC  16   8   LDA $09F2
01:E0FF  16   8   STA $1C           ; Keep both velocity bytes at door +$1C.
01:E101  16   8   REP #$30          ; Widen the indexes too.
01:E103  16  16   JSL $04B6D0       ; Call the status wrapper as M16/X16 without the seven-byte reset.
01:E107  16  16   SEP #$30          ; Normalize back to byte widths explicitly for the following player flag.
01:E109   8   8   LDA #$01
01:E10B   8   8   TSB $09E6         ; Set only bit 0 after the refresh.
```

### 03:D7A7

Ride Armor station admits a conditional refresh, then unconditionally clears two palette-buffer words.

```asm
; Source    M   X   Instruction       Interpretation
03:D7A7   8   8   LDA $0A0B         ; $04:D4C9 has returned M8/X8. Read the selected weapon byte.
03:D7AA   8   8   CMP #$12
03:D7AC   8   8   BEQ $03:D7B9      ; Selection $12 skips the increment and both long calls.
03:D7AE   8   8   INC $0A54         ; Increment before either call, unlike $05:C85C.
03:D7B1   8   8   JSL $048E81       ; Clear the effect bytes.
03:D7B5   8   8   JSL $04B6D0       ; Request the player palette with byte indexes.
03:D7B9   8   8   SEP #$20          ; Both paths join with an eight-bit accumulator.
03:D7BB   8   8   STZ $0300         ; Zero the first four bytes of the buffer even when the refresh was skipped.
03:D7BE   8   8   STZ $0301
03:D7C1   8   8   STZ $0302
03:D7C4   8   8   STZ $0303         ; Last of four separate byte stores.
03:D7C7   8   8   LDA #$14
03:D7C9   8   8   STA $35           ; Preload the station countdown with 20.
03:D7CB   8   8   JMP $DAA4         ; Jump to the station tail.
```

### 03:D93B

Station cancellation conditionally releases the player counter.

```asm
; Source    M   X   Instruction       Interpretation
03:D93B   8   8   LDA $0A54         ; Read the current count, independent of the earlier weapon comparison.
03:D93E   8   8   BEQ $03:D943      ; Zero bypasses decrement.
03:D940   8   8   DEC $0A54         ; Subtract one from a nonzero count.
03:D943   8   8   LDA #$80
03:D945   8   8   TRB $1F3F         ; Clear bit 7 of the separate hold field.
```

### 03:AA71

Linked-object overlap uses a word index through the first indexed store.

```asm
; Source    M   X   Instruction       Interpretation
03:AA71   8  16   LDX $0C           ; REP #$10 at $03:AA6F enables the word pointer at +$0C. The accumulator remains a byte.
03:AA73   8  16   JSL $04CC5C       ; Test overlap while X identifies the linked object.
03:AA77   8  16   BCC $03:AAE6      ; A miss bypasses this reset path.
03:AA79   8  16   LDA #$0D
03:AA7B   8  16   JSL $01802B       ; The CPU request saves X and restores it after restoring P.
03:AA7F   8  16   LDA #$04
03:AA81   8  16   STA $0001,X       ; Write $04 at the linked object +$01 with X16.
03:AA84   8  16   JSL $048E81       ; The first instruction of this helper forces X8, truncating the linked pointer.
```

### 03:AA88

The next indexed store has the same operand but a different register contract.

```asm
; Source    M   X   Instruction       Interpretation
03:AA88   8   8   JSL $04B6D0       ; The preceding reset returned M8/X8. The selector is allowed to overwrite X.
03:AA8C   8   8   INC $0A54         ; Here $0A54 increments after both calls.
03:AA8F   8   8   LDA #$04
03:AA91   8   8   STA $0001,X       ; No new REP or LDX intervenes. The effective offset is $0001 plus an eight-bit index, bounded by $0100.
03:AA94   8   8   INC $02           ; Advance the direct-page substate twice.
03:AA96   8   8   INC $02
03:AA98   8   8   LDA #$78
03:AA9A   8   8   STA $3C           ; Set a local timer to $78.
```

### 00:FCD3

Route a byte-width object update through a bank-zero stub.

```asm
; Source    M   X   Instruction       Interpretation
00:FCD3   8   8   JSL $05C837       ; The handler uses a single-byte phase. The immediate operands after initialization confirm byte widths.
00:FCD7   8   8   RTS               ; Return to the near caller after the long object routine.
```

### 05:C837

Select one of three object phases.

```asm
; Source    M   X   Instruction       Interpretation
05:C837   8   8   LDX $01           ; Read the even phase as an unscaled byte offset.
05:C839   8   8   JMP ($C83C,X)     ; Program-bank words begin at $05:C83C. No local index bound.
```

### 05:C842

Initialize the object, then switch the player palette before testing the stage.

```asm
; Source    M   X   Instruction       Interpretation
05:C842   8   8   JSL $02E15C       ; The common initializer ends with SEP #$30 at $02:E1A9.
05:C846   8   8   LDY #$E4
05:C848   8   8   JSL $01805B       ; Apply the actor palette with an eight-bit Y. The loader restores P.
05:C84C   8   8   LDA #$0E
05:C84E   8   8   TRB $11           ; Clear bits 1 through 3 of the object attribute byte.
05:C850   8   8   LDA #$01
05:C852   8   8   TSB $11           ; Set bit zero without touching facing.
05:C854   8   8   JSL $048E81       ; Reset player effects first.
05:C858   8   8   JSL $04B6D0       ; Refresh the player palette with M8/X8.
05:C85C   8   8   INC $0A54         ; Increment the player-side counter after both calls.
05:C85F   8   8   LDA #$89
05:C861   8   8   STA $10           ; Set local +$10 to $89.
05:C863   8   8   LDA #$80
05:C865   8   8   STA $18           ; Set +$18 to $80.
05:C867   8   8   LDA #$04
05:C869   8   8   STA $12           ; Select local value $04 at +$12.
05:C86B   8   8   LDA #$03
05:C86D   8   8   STA $35           ; Seed +$35 with three, then clear +$36 and +$38.
05:C86F   8   8   STZ $36
05:C871   8   8   STZ $38
05:C873   8   8   LDA $1FAE
05:C876   8   8   CMP #$0A
05:C878   8   8   BEQ $05:C87E      ; Stage $0A joins the facing inversion.
05:C87A   8   8   CMP #$06
05:C87C   8   8   BNE $05:C884      ; Only stage $06 also takes the inversion.
05:C87E   8   8   LDA $11
05:C880   8   8   EOR #$40
05:C882   8   8   STA $11           ; Toggle bit 6 without changing other attributes.
05:C884   8   8   LDA $11
05:C886   8   8   AND #$40
05:C888   8   8   EOR #$40
05:C88A   8   8   STA $0A41         ; Store the complement of the resulting facing bit, either zero or $40.
05:C88D   8   8   LDY #$02
05:C88F   8   8   LDA #$F6
05:C891   8   8   JSL $00856D       ; Issue the outgoing request after the actor state is complete.
05:C895   8   8   RTL               ; Return from initialization.
```

### 13:C374

At capsule overlay completion use the stage reward to choose the final beam resource.

```asm
; Source    M   X   Instruction       Interpretation
13:C374   8  16   REP #$30          ; The previous byte stores selected substate $08 and a 30-update wait. Widen both registers.
13:C376  16  16   LDA $1FAE
13:C379  16  16   AND #$00FF        ; Keep the low byte of $1FAE as a stage index.
13:C37C  16  16   TAX
13:C37D  16  16   LDA $CCFA,X       ; The $06:CCFA table uses a byte stride, despite the word read.
13:C380  16  16   AND #$00FF        ; Discard the next entry before comparing.
13:C383  16  16   CMP #$0004
13:C386  16  16   BMI $13:C38D      ; For a zero-extended byte the negative result means reward 0 through 3.
13:C388  16  16   LDY #$00D6        ; Higher values, including Hyper Chip reward 8, use this selector.
13:C38B  16  16   BRA $13:C390      ; Join the lower-reward path at the resource loader.
```

### 13:C38D

Select the lower reward group.

```asm
; Source    M   X   Instruction       Interpretation
13:C38D  16  16   LDY #$0162        ; Word Y is required for this selector.
```

### 13:C390

Keep the beam request and the player refresh in their native order.

```asm
; Source    M   X   Instruction       Interpretation
13:C390  16  16   JSL $01805B       ; The loader saves P at $01:805B and restores it at $01:80B6.
13:C394  16  16   JSL $04B6D0       ; Refresh the player after the beam load. Both calls see M16/X16.
13:C398  16  16   SEP #$30          ; Restore byte widths for the capsule state dispatcher.
13:C39A   8   8   RTS
```

### 00:8DB7

Gate the post-restore service with bit 6 of a shared flag.

```asm
; Source    M   X   Instruction       Interpretation
00:8DB7   8   8   LDA $1F37
00:8DBA   8   8   BPL $00:8DDE      ; This path first requires bit 7.
00:8DBC   8   8   LDA #$01
00:8DBE   8   8   STA $1F71         ; Set $1F71 before restoring the saved data.
00:8DC1   8   8   JSR $A38F         ; Restore both WRAM ranges and normalize M/X.
00:8DC4   8   8   BIT $1F37         ; Memory BIT places bit 6 in V independently of the accumulator value.
00:8DC7   8   8   BVC $00:8DCC      ; Skip the refresh and object-list pass if bit 6 is clear.
00:8DC9   8   8   JSR $A4FD         ; Run the conditional refresh and common object-list pass.
```

### 00:9CAF

A second bank-zero path uses the same pair of services.

```asm
; Source    M   X   Instruction       Interpretation
00:9CAF   8   8   LDA #$01
00:9CB1   8   8   STA $1F71         ; Set the same byte before copying.
00:9CB4   8   8   JSR $A38F         ; Restore the two ranges with byte widths on return.
00:9CB7   8   8   BIT $1F37
00:9CBA   8   8   BVC $00:9CBF      ; Only bit 6 of the memory BIT result controls this call.
00:9CBC   8   8   JSR $A4FD         ; Dispatch the same post-restore routine.
```

### 00:A38F

Restore two saved WRAM ranges, including the four pointer lists.

```asm
; Source    M   X   Instruction       Interpretation
00:A38F   8   8   PHB               ; Preserve the caller data bank because block moves change it.
00:A390   8   8   REP #$30          ; Use 16-bit source, destination and length-minus-one registers.
00:A392  16  16   LDX #$B400
00:A395  16  16   LDY #$00E2
00:A398  16  16   LDA #$000B
00:A39B  16  16   MVN $7F,$00       ; MVN encodes destination bank first. Copy 12 bytes from $7F:B400 to $00:00E2.
00:A39E  16  16   LDX #$B40C
00:A3A1  16  16   LDY #$0700
00:A3A4  16  16   LDA #$017F
00:A3A7  16  16   MVN $7F,$00       ; Copy $180 bytes from $7F:B40C to $00:0700 through $00:087F. The middle $100 bytes are examined below.
00:A3AA  16  16   SEP #$30          ; Return with M8/X8 in both callers.
00:A3AC   8   8   PLB               ; Restore the previous data bank.
00:A3AD   8   8   RTS
```

### 00:A4FD

Conditionally refresh and clear a subset of effects, then always invalidate listed object positions.

```asm
; Source    M   X   Instruction       Interpretation
00:A4FD   8   8   LDA $0A66         ; Both entry sites arrive with M8/X8 from the copy helper.
00:A500   8   8   BNE $00:A517      ; Any nonzero $0A66 skips the palette call and all five player-byte clears.
00:A502   8   8   JSL $04B6D0       ; Refresh before the five clears. This order differs from the station.
00:A506   8   8   SEP #$30          ; Normalize the widths after the wrapper.
00:A508   8   8   STZ $0A33         ; Clear $0A33 then $0A32. Neither $0A30 nor $0A31 is cleared here.
00:A50B   8   8   STZ $0A32
00:A50E   8   8   STZ $0A66         ; Zero $0A66 and $0A67 on the admitted path.
00:A511   8   8   STZ $0A67
00:A514   8   8   STZ $0A8F         ; Clear $0A8F last.
00:A517   8   8   STZ $1F45         ; The shared tail clears $1F45, $1F32, $1F64 and $1F35 even when refresh was skipped.
00:A51A   8   8   STZ $1F32
00:A51D   8   8   STZ $1F64
00:A520   8   8   STZ $1F35
00:A523   8   8   LDA #$04
00:A525   8   8   TRB $0A7D         ; Clear bit 2 of $0A7D only.
00:A528   8   8   JMP $A3EE         ; Tail-call the list filter. Its RTS returns directly to the original JSR.
```

### 00:A3EE

Compute the replacement horizontal position once.

```asm
; Source    M   X   Instruction       Interpretation
00:A3EE   8   8   REP #$31          ; REP #$31 selects M16/X16 and clears carry.
00:A3F0  16  16   LDA $1E5D         ; Read integer camera X.
00:A3F3  16  16   ADC #$0180
00:A3F6  16  16   STA $00           ; Keep camera X plus 384 pixels modulo 65536 as a direct-page word.
```

### 00:A3F8

List 1 at $0740 checks the first eligible interval.

```asm
; Source    M   X   Instruction       Interpretation
00:A3F8  16  16   LDX #$003E        ; Start at byte offset $3E, the last of 32 word entries.
00:A3FB  16  16   LDA $0740,X       ; Read the unsigned object offset from $0740 plus X.
00:A3FE  16  16   CMP #$10D8
00:A401  16  16   BCC $00:A40A      ; Values below $10D8 need the lower range test.
00:A403  16  16   CMP #$1318
00:A406  16  16   BCS $00:A40A      ; Values at or above $1318 also fail this interval.
00:A408  16  16   BRA $00:A414      ; Accept [$10D8,$1318) directly.
```

### 00:A40A

List 1 applies the lower interval and advances in reverse order.

```asm
; Source    M   X   Instruction       Interpretation
00:A40A  16  16   CMP #$0B48
00:A40D  16  16   BCC $00:A41A      ; Below $0B48 skips the write.
00:A40F  16  16   CMP #$0CC8
00:A412  16  16   BCS $00:A41A      ; At or above $0CC8 skips it too.
00:A414  16  16   TAY               ; Convert the accepted pointer word to Y, with no alignment check.
00:A415  16  16   LDA $00
00:A417  16  16   STA $0005,Y       ; Overwrite integer X at pointer +$05, leaving the fractional byte untouched.
00:A41A  16  16   DEX
00:A41B  16  16   DEX
00:A41C  16  16   BPL $00:A3FB      ; Two decrements step to the previous word. Terminate after offset zero underflows.
```

### 00:A41E

List 2 at $0780 checks the first eligible interval.

```asm
; Source    M   X   Instruction       Interpretation
00:A41E  16  16   LDX #$003E        ; Start at byte offset $3E, the last of 32 word entries.
00:A421  16  16   LDA $0780,X       ; Read the unsigned object offset from $0780 plus X.
00:A424  16  16   CMP #$10D8
00:A427  16  16   BCC $00:A430      ; Values below $10D8 need the lower range test.
00:A429  16  16   CMP #$1318
00:A42C  16  16   BCS $00:A430      ; Values at or above $1318 also fail this interval.
00:A42E  16  16   BRA $00:A43A      ; Accept [$10D8,$1318) directly.
```

### 00:A430

List 2 applies the lower interval and advances in reverse order.

```asm
; Source    M   X   Instruction       Interpretation
00:A430  16  16   CMP #$0B48
00:A433  16  16   BCC $00:A440      ; Below $0B48 skips the write.
00:A435  16  16   CMP #$0CC8
00:A438  16  16   BCS $00:A440      ; At or above $0CC8 skips it too.
00:A43A  16  16   TAY               ; Convert the accepted pointer word to Y, with no alignment check.
00:A43B  16  16   LDA $00
00:A43D  16  16   STA $0005,Y       ; Overwrite integer X at pointer +$05, leaving the fractional byte untouched.
00:A440  16  16   DEX
00:A441  16  16   DEX
00:A442  16  16   BPL $00:A421      ; Two decrements step to the previous word. Terminate after offset zero underflows.
```

### 00:A444

List 3 at $07C0 checks the first eligible interval.

```asm
; Source    M   X   Instruction       Interpretation
00:A444  16  16   LDX #$003E        ; Start at byte offset $3E, the last of 32 word entries.
00:A447  16  16   LDA $07C0,X       ; Read the unsigned object offset from $07C0 plus X.
00:A44A  16  16   CMP #$10D8
00:A44D  16  16   BCC $00:A456      ; Values below $10D8 need the lower range test.
00:A44F  16  16   CMP #$1318
00:A452  16  16   BCS $00:A456      ; Values at or above $1318 also fail this interval.
00:A454  16  16   BRA $00:A460      ; Accept [$10D8,$1318) directly.
```

### 00:A456

List 3 applies the lower interval and advances in reverse order.

```asm
; Source    M   X   Instruction       Interpretation
00:A456  16  16   CMP #$0B48
00:A459  16  16   BCC $00:A466      ; Below $0B48 skips the write.
00:A45B  16  16   CMP #$0CC8
00:A45E  16  16   BCS $00:A466      ; At or above $0CC8 skips it too.
00:A460  16  16   TAY               ; Convert the accepted pointer word to Y, with no alignment check.
00:A461  16  16   LDA $00
00:A463  16  16   STA $0005,Y       ; Overwrite integer X at pointer +$05, leaving the fractional byte untouched.
00:A466  16  16   DEX
00:A467  16  16   DEX
00:A468  16  16   BPL $00:A447      ; Two decrements step to the previous word. Terminate after offset zero underflows.
```

### 00:A46A

List 4 at $0800 checks the first eligible interval.

```asm
; Source    M   X   Instruction       Interpretation
00:A46A  16  16   LDX #$003E        ; Start at byte offset $3E, the last of 32 word entries.
00:A46D  16  16   LDA $0800,X       ; Read the unsigned object offset from $0800 plus X.
00:A470  16  16   CMP #$10D8
00:A473  16  16   BCC $00:A47C      ; Values below $10D8 need the lower range test.
00:A475  16  16   CMP #$1318
00:A478  16  16   BCS $00:A47C      ; Values at or above $1318 also fail this interval.
00:A47A  16  16   BRA $00:A486      ; Accept [$10D8,$1318) directly.
```

### 00:A47C

List 4 applies the lower interval and advances in reverse order.

```asm
; Source    M   X   Instruction       Interpretation
00:A47C  16  16   CMP #$0B48
00:A47F  16  16   BCC $00:A48C      ; Below $0B48 skips the write.
00:A481  16  16   CMP #$0CC8
00:A484  16  16   BCS $00:A48C      ; At or above $0CC8 skips it too.
00:A486  16  16   TAY               ; Convert the accepted pointer word to Y, with no alignment check.
00:A487  16  16   LDA $00
00:A489  16  16   STA $0005,Y       ; Overwrite integer X at pointer +$05, leaving the fractional byte untouched.
00:A48C  16  16   DEX
00:A48D  16  16   DEX
00:A48E  16  16   BPL $00:A46D      ; Two decrements step to the previous word. Terminate after offset zero underflows.
```

### 00:A490

Finish the near tail call.

```asm
; Source    M   X   Instruction       Interpretation
00:A490  16  16   SEP #$30          ; Restore byte widths after the fourth 32-word pass.
00:A492   8   8   RTS               ; Return through the stack entry from the original $A4FD call.
```

## Sources

- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/parity/x3-hyper-chip.md`
- `docs/parity/armor-capsules.md`
- `XSharp/Engine/Entities/Objects/RideArmorStation.cs`

## Open questions

- The native station conditionally increments $0A54 and resets player effects before the palette refresh. The station entity enters Centering without an explicit counterpart to that sequence in its admission method. Other host systems may handle part of this work. This is a comparison point, not an observed gameplay failure.
- At $03:AA91 the second indexed write uses an eight-bit X after palette processing. Its precise destination depends on the palette path. Do not infer a second write to the same linked object from identical instruction operands.
- The restored word entries are range-tested without validating alignment, ownership or active state. The code does not identify all producers of these lists or assign a full gameplay meaning to $0A66. Absolute low addresses assume the usual WRAM mirror, and the capsule reward table assumes data bank $06.
- Static CPU control flow only. No test of color output, timing, actor visibility or event frequency. The palette selector and copy loop are separate services.
