# X1 — Stage 02 camera-relative spawner and subtype-zero enemy admission

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 0 ID $0D occurs twice in stage 02, records 20 and 32 at $85:8856 and $85:88B4. Their coordinates are (1472,616) and (3104,616). Initialization checks for another active spawner, then the first attempt occurs on update 30 including admission. The current camera determines X. Each attempt excludes the previous high nibble before checking terrain and searching the separate enemy pool. Generated type 3 ID $18 uses subtype zero and a second X and proximity filter. The adjacent placed subtype-one records at Y 608 use a different path. A controlled camera step loads each pair from the original stage 02 stream. Both visits enter $83:EF35 (file $01EF35) with D=$1628, M8/X8 and DBR $86, before the placed scanner in $0E68. The actor record is claimed first but runs second. An empty pool and seed $1234 yield excluded high nibble $60 and timer 29 after the first visit. The first attempt on call 30 stores zero as its new exclusion, then the common actor pass initializes the new $0EA8 record immediately. With player X held 256 pixels from the left on visit two and later, for column 46 and camera X=1536 after admission the rock stays at (1672,616). For column 97 and X=2848 the first probe at (2984,616) climbs four 16-pixel steps to Y=552. Keeping the centered player at X=2976 on the second path instead reaches the proximity gate and releases the candidate on that same call. In the first path the next attempt on 60 selects $F0, placing the second rock at X=1656. The original foreground ultimately receives the two adjacent solid cells detailed in x1-actor-18.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current object direct page | +$00 | 1 | Occupied when nonzero. The duplicate check uses the first byte rather than the activation and phase word tested by the enemy allocator. | `80:D31E`, `83:EF82`, `82:839A` |
| Current object direct page | +$01 | 1 | Even offset into two program-bank words. Zero initializes, 2 runs the countdown. | `83:EF5C`, `83:EF6F` |
| Current object direct page | +$05 | 2 | Integer X in pixels, reset every horizontal pass to (camera left AND $FFF0) plus 136. The original placement X is not the child origin. | `83:EF50`, `83:EFF6` |
| Current object direct page | +$08 | 2 | Integer placement Y, 616 for both records. Copied directly into the child. | `80:D34A`, `83:EFE3` |
| Current object direct page | +$0A | 1 | Type 0 ID $0D used for dispatch and duplicate rejection. | `80:D354`, `83:EF87` |
| Current object direct page | +$0B | 1 | Initial parameter zero is overwritten by a random high nibble. Holds the excluded choice for the next draw, even if the last attempt failed. | `83:EF77`, `83:EFBC`, `83:EFC0` |
| Current object direct page | +$0C | 2 | Optional bank $7E marker address. Cleared through the pointer only on the marker-aware retirement path. | `82:838B`, `82:8394` |
| Current object direct page | +$1A | 1 | Countdown. Starts at 30, falls through to 29 and reloads to 30 before every attempt. Later attempts are 30 eligible updates apart. | `83:EF7B`, `83:EFAE`, `83:EFB4` |
| Current object direct page | +$29 | 1 | Signed X displacement in pixels. Allowed multiples of 16 range from -128 to +112. The chosen X lies between 8 and 248 pixels after the aligned camera origin. | `83:EFC2`, `83:EFE8`, `83:EFED`, `84:90BC` |
| Current object direct page | +$2A | 1 | Signed probe Y displacement of 32 pixels. Both stage records therefore probe at Y 648. | `83:EFC6`, `84:90CF` |
| Low WRAM | $1F3F | 1 | A nonzero value selects direct slot retirement without resetting the optional bank $7E marker. The wider progression meaning remains unconfirmed. | `83:EF35` |
| Low WRAM | $1E4D | 2 | Unsigned camera left in pixels, accepted from 1088 through 3231. | `83:EF3C`, `83:EF3F`, `83:EF44` |
| Low WRAM | $1E50 | 2 | Unsigned camera top. A value of 320 or higher passes the vertical test. | `83:EF52`, `83:EF55` |
| Low WRAM | $0B92 | 3 | Base address of the material-byte table, assembled from the two source loads into the long pointer at direct page zero plus $10. | `84:90FE`, `84:9103`, `84:9108` |
| Allocated enemy | +$0A | 1 | Enemy ID $18 is independent of type 0 ID $0D. | `83:EFDB`, `80:D556`, `83:BBF3` |
| Allocated enemy | +$0B | 1 | Zero for generated enemies. Both neighboring placed records use 1 and enter mode 6 after the duplicate scan. | `83:EFDE`, `83:BBE3`, `83:BBFA`, `83:BC23` |
| Allocated enemy | +$05 | 2 | Child integer X. Its own update rejects values outside 1504 through 3103, even if the parent passed the camera checks. | `83:EFF8`, `83:BC3D`, `83:BC50` |
| Allocated enemy | +$08 | 2 | Child integer Y before climbing in 16-pixel steps. | `83:EFE5`, `83:BC86`, `83:BC8C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F350` | `9D F3` | `80` | `80:F39D` | `80:D358` | Word at directory $80:F336 plus $1A for type 0 ID $0D. |
| `83:EF69` | `6D EF` | `83` | `83:EF6D` | `83:EF5E` | Program-bank initialization word at offset zero. |
| `83:EF6B` | `AE EF` | `83` | `83:EFAE` | `83:EF5E` | Program-bank timed update word at offset two. |
| `80:F923` | `3F FA` | `80` | `80:FA3F` | `80:D55A` | Independent type 3 ID $18 word at $80:F8F3 plus $30. |
| `83:BBD7` | `DF BB` | `83` | `83:BBDF` | `83:BBD4` | Enemy phase zero resolves within program bank $83. |
| `80:D325` | `4E D3` | `80` | `80:D34E` | `80:D324` | Negative active bytes reach the dispatch directly. |
| `80:D32E` | `B4 80 82` | encoded | `82:80B4` | `80:D32D` | Invoke the common presentation service on the other path. |
| `80:F39E` | `35 EF 83` | encoded | `83:EF35` | `80:F39D` | Long-call the object controller through the verified bridge. |
| `83:EF62` | `87 83 82` | encoded | `82:8387` | `83:EF61` | Tail-call the marker-aware slot reset with a word accumulator. |
| `83:EF66` | `98 83 82` | encoded | `82:8398` | `83:EF65` | Skip the external marker reset and clear only the current slot fields. |
| `83:EF72` | `86 90 84` | encoded | `84:9086` | `83:EF71` | Consume an initial random result even if a duplicate will retire this slot. |
| `83:EF9A` | `87 83 82` | encoded | `82:8387` | `83:EF99` | Any other occupied matching slot retires this object and clears its optional marker. Neither position nor phase is compared. |
| `83:EFB7` | `86 90 84` | encoded | `84:9086` | `83:EFB6` | Draw a new byte. |
| `83:EFC9` | `A0 90 84` | encoded | `84:90A0` | `83:EFC8` | Sample the raw foreground collision material at the displaced point. |
| `83:EFD1` | `21 83 82` | encoded | `82:8321` | `83:EFD0` | Search fifteen 64-byte enemy slots from $0E68 to before $1228. The helper returns M8/X16 with Z set for success. |
| `84:90A1` | `A4 90` | `84` | `84:90A4` | `84:90A0` | Call the same-bank worker and return its byte result. |
| `84:90F7` | `6A 91` | `84` | `84:916A` | `84:90F6` | Compute the map word index from the staged point. |
| `80:D301` | `44 D3` | `80` | `80:D344` | `80:D300` | Call the position-saving path for each occupied record. |
| `80:FA40` | `D2 BB 83` | encoded | `83:BBD2` | `80:FA3F` | Enter the enemy root in bank $83 with the enemy direct page. |
| `83:BBE0` | `7D 82 82` | encoded | `82:827D` | `83:BBDF` | Shared enemy initialization sets the mode to 2. |
| `83:BC0B` | `87 83 82` | encoded | `82:8387` | `83:BC0A` | Retire on a distinct active nonzero subtype of ID $18. |
| `83:BC33` | `07 8F 84` | encoded | `84:8F07` | `83:BC32` | Select the initial animation. |
| `83:BC4A` | `98 83 82` | encoded | `82:8398` | `83:BC49` | Clear the slot. Also reached by a later byte-width draw rejection. |
| `83:BC61` | `86 90 84` | encoded | `84:9086` | `83:BC60` | Only a closer child consumes this additional random result. |
| `83:BC6D` | `CD 88 80` | encoded | `80:88CD` | `83:BC6C` | Call the shared notification service. |
| `83:BC73` | `33 A3 84` | encoded | `84:A333` | `83:BC72` | Call the shared effect service. |
| `83:BC7D` | `A0 90 84` | encoded | `84:90A0` | `83:BC7C` | Query the displaced material again for each step. |
| `83:BC97` | `98 83 82` | encoded | `82:8398` | `83:BC96` | The exact value $34 retires the child. |
| `83:BCA3` | `B4 80 82` | encoded | `82:80B4` | `83:BCA2` | Transfer to the common visibility service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D316

Scan the X1 type 0 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D316   8   8   REP #$20
80:D318  16   8   LDA #$1628        ; First slot at $1628.
80:D31B  16   8   TCD               ; Transfer the current slot base to D.
80:D31C  16   8   SEP #$30          ; Force byte A, X and Y.
80:D31E   8   8   LDA $00
80:D320   8   8   BEQ $80:D331      ; Skip inactive slots.
80:D322   8   8   BPL $80:D329      ; Nonnegative active bytes follow a separate update route.
80:D324   8   8   JSR $D34E         ; Negative active bytes reach the dispatch directly.
80:D327   8   8   BRA $80:D331      ; Continue to the scheduling test.
```

### 80:D329

Test the alternate slot path.

```asm
; Source    M   X   Instruction       Interpretation
80:D329   8   8   LDA $0E
80:D32B   8   8   BPL $80:D331      ; A clear high bit in +$0E skips the alternate call.
80:D32D   8   8   JSL $8280B4       ; Invoke the common presentation service on the other path.
80:D331   8   8   LDA $1F16         ; Read a scheduling byte. The continuation can select a separate pass.
80:D334   8   8   BEQ $80:D303      ; Return to the shared scheduling test on zero.
```

### 80:D336

Advance in 48-byte steps.

```asm
; Source    M   X   Instruction       Interpretation
80:D336   8   8   REP #$21          ; Widen A and clear carry on the direct continuation.
80:D338  16   8   TDC
80:D339  16   8   ADC #$0030        ; Advance by $30 bytes.
80:D33C  16   8   CMP #$1928        ; The exclusive upper bound is $1928.
80:D33F  16   8   BCC $80:D31B      ; Repeat for a total of sixteen slots.
80:D341  16   8   SEP #$30          ; Restore byte registers.
80:D343   8   8   RTS
```

### 80:D34E

Index the object directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D34E   8   8   SEP #$20          ; Narrow A on the shared dispatch path.
80:D350   8   8   LDA #$80
80:D352   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:D354   8   8   LDA $0A           ; Read the local ID, here $0D.
80:D356   8   8   ASL A             ; Double it for the directory byte offset $1A.
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; Index a word in program bank $80 at $F336 plus the offset.
```

### 80:F39D

Enter the stage 02 spawner.

```asm
; Source    M   X   Instruction       Interpretation
80:F39D   8   8   JSL $83EF35       ; Long-call the object controller through the verified bridge.
80:F3A1   8   8   RTS               ; Return to the pool caller. RTS does not depend on the returned widths.
```

### 83:EF35

Check camera limits and compute a moving X reference.

```asm
; Source    M   X   Instruction       Interpretation
83:EF35   8   8   LDA $1F3F
83:EF38   8   8   BNE $83:EF65      ; A nonzero global byte skips the placement-marker clear on retirement.
83:EF3A   8   8   REP #$20          ; Widen A for unsigned integer camera comparisons.
83:EF3C  16   8   LDA $1E4D
83:EF3F  16   8   CMP #$0440
83:EF42  16   8   BCC $83:EF61      ; Retire below left coordinate 1088.
83:EF44  16   8   CMP #$0CA0
83:EF47  16   8   BCS $83:EF61      ; Retire at or above 3232.
83:EF49  16   8   AND #$FFF0        ; Round left down to a 16-pixel multiple.
83:EF4C  16   8   CLC
83:EF4D  16   8   ADC #$0088        ; Add 136 pixels to reach the center of a 16-pixel column.
83:EF50  16   8   STA $05           ; Replace the integer X of the object on every qualifying horizontal update.
83:EF52  16   8   LDA $1E50
83:EF55  16   8   CMP #$0140
83:EF58  16   8   BCC $83:EF61      ; Retire if camera top is below 320 numerically. There is no upper Y bound in this handler.
83:EF5A  16   8   SEP #$20
83:EF5C   8   8   LDX $01           ; Read the phase as an unscaled byte offset.
83:EF5E   8   8   JMP ($EF69,X)     ; Offsets zero and two select initialization and the timed attempt.
```

### 83:EF61

Retire on camera rejection.

```asm
; Source    M   X   Instruction       Interpretation
83:EF61  16   8   JML $828387       ; Tail-call the marker-aware slot reset with a word accumulator.
```

### 83:EF65

Retire on global suppression.

```asm
; Source    M   X   Instruction       Interpretation
83:EF65   8   8   JML $828398       ; Skip the external marker reset and clear only the current slot fields.
```

### 83:EF6D

Seed an exclusion value and reject active duplicates.

```asm
; Source    M   X   Instruction       Interpretation
83:EF6D   8   8   LDA #$02
83:EF6F   8   8   STA $01           ; Select phase 2 before the pool scan.
83:EF71   8   8   JSL $849086       ; Consume an initial random result even if a duplicate will retire this slot.
83:EF75   8   8   AND #$F0          ; Retain the upper nibble in place.
83:EF77   8   8   STA $0B           ; Overwrite the supplied parameter with the initial excluded offset.
83:EF79   8   8   LDA #$1E
83:EF7B   8   8   STA $1A           ; Load a byte timer with 30.
83:EF7D   8   8   REP #$10          ; Widen X and Y for the pool walk.
83:EF7F   8  16   LDX #$1628        ; Start at the first of sixteen 48-byte records.
83:EF82   8  16   LDA $0000,X
83:EF85   8  16   BEQ $83:EF9D      ; Skip records with a zero first byte.
83:EF87   8  16   LDA $000A,X
83:EF8A   8  16   CMP #$0D
83:EF8C   8  16   BNE $83:EF9D      ; Only compare addresses for another ID $0D.
83:EF8E   8  16   REP #$20
83:EF90  16  16   TDC
83:EF91  16  16   STA $0000         ; Store the current direct page for a full-word comparison.
83:EF94  16  16   CPX $0000
83:EF97  16  16   BEQ $83:EF9D      ; Skip the current object itself.
83:EF99  16  16   JML $828387       ; Any other occupied matching slot retires this object and clears its optional marker. Neither position nor phase is compared.
```

### 83:EF9D

Advance the duplicate scan and fall into the timer.

```asm
; Source    M   X   Instruction       Interpretation
83:EF9D   8  16   REP #$20          ; Normalize A to a word after either a byte test or the wide self comparison.
83:EF9F  16  16   TXA
83:EFA0  16  16   CLC
83:EFA1  16  16   ADC #$0030        ; Advance by 48 bytes.
83:EFA4  16  16   TAX
83:EFA5  16  16   SEP #$20          ; Restore byte A while X stays wide.
83:EFA7   8  16   CPX #$1928        ; Compare against exclusive end $1928.
83:EFAA   8  16   BCC $83:EF82      ; Continue through the last slot at $18F8.
83:EFAC   8  16   SEP #$10          ; Narrow the indices and fall through to the first decrement.
```

### 83:EFAE

Resample a different horizontal offset and gate the attempt by material.

```asm
; Source    M   X   Instruction       Interpretation
83:EFAE   8   8   DEC $1A           ; Decrement immediately on initialization. The first surviving update ends at 29.
83:EFB0   8   8   BNE $83:EFFD      ; Return while nonzero.
83:EFB2   8   8   LDA #$1E
83:EFB4   8   8   STA $1A           ; Reload 30 before drawing. Material rejection and allocation failure keep this reload.
83:EFB6   8   8   JSL $849086       ; Draw a new byte.
83:EFBA   8   8   AND #$F0          ; Keep the high nibble, yielding sixteen multiples of 16 from signed -128 through +112.
83:EFBC   8   8   CMP $0B
83:EFBE   8   8   BEQ $83:EFB6      ; Redraw on equality with the previous offset. The retry does not tick the timer again.
83:EFC0   8   8   STA $0B           ; Record the new exclusion value even for a rejected attempt.
83:EFC2   8   8   STA $29           ; Use the same value as a signed horizontal probe offset.
83:EFC4   8   8   LDA #$20
83:EFC6   8   8   STA $2A           ; Probe 32 pixels below object Y.
83:EFC8   8   8   JSL $8490A0       ; Sample the raw foreground collision material at the displaced point.
83:EFCC   8   8   CMP #$34
83:EFCE   8   8   BCS $83:EFFD      ; Reject unsigned material $34 and above.
83:EFD0   8   8   JSL $828321       ; Search fifteen 64-byte enemy slots from $0E68 to before $1228. The helper returns M8/X16 with Z set for success.
```

### 83:EFD4

Create an enemy in the separate type 3 pool.

```asm
; Source    M   X   Instruction       Interpretation
83:EFD4   8  16   BNE $83:EFFB      ; A failed allocation skips all child writes.
83:EFD6   8  16   INC $0000,X       ; Increment the selected inactive byte to one.
83:EFD9   8  16   LDA #$18
83:EFDB   8  16   STA $000A,X       ; Set enemy ID $18.
83:EFDE   8  16   STZ $000B,X       ; Set subtype zero, unlike the separately placed subtype-one records.
83:EFE1   8  16   REP #$20
83:EFE3  16  16   LDA $08
83:EFE5  16  16   STA $0008,X       ; Copy the original integer Y. The +32 offset belongs to the probe only.
83:EFE8  16  16   LDA $29
83:EFEA  16  16   AND #$00FF        ; Mask off the adjacent Y offset byte.
83:EFED  16  16   BIT #$0080
83:EFF0  16  16   BEQ $83:EFF5      ; Positive offsets bypass sign extension.
83:EFF2  16  16   ORA #$FF00        ; Sign-extend bit 7 to a word.
83:EFF5  16  16   CLC
83:EFF6  16  16   ADC $05           ; Add the moving X reference.
83:EFF8  16  16   STA $0005,X       ; Store only the child integer X. No owner link or fraction copy occurs in this path.
83:EFFB  16  16   SEP #$30          ; Restore both widths on success or failed allocation.
83:EFFD   8   8   RTL               ; Return without retiring the spawner.
```

### 82:8387

Clear the optional external placement marker.

```asm
; Source    M   X   Instruction       Interpretation
82:8387  16   8   SEP #$20
82:8389   8   8   REP #$10          ; Widen X and Y.
82:838B   8  16   LDX $0C           ; Read the offset at object +$0C.
82:838D   8  16   BEQ $82:8398      ; Skip the external write when the offset is zero.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Switch to bank $7E.
82:8394   8  16   STZ $0000,X       ; Clear exactly one byte at the supplied WRAM address.
82:8397   8  16   PLB               ; Restore DBR.
```

### 82:8398

Clear the current object record selectively.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8  16   REP #$20          ; Also entered directly on global suppression. Normalize A to a word.
82:839A  16  16   STZ $00           ; Clear active and phase bytes.
82:839C  16  16   STZ $02           ; Clear offsets 2 and 3.
82:839E  16  16   STZ $0E           ; Clear offsets $0E and $0F. No coordinates are erased here.
82:83A0  16  16   SEP #$20          ; Restore byte A before the long return.
82:83A2   8  16   RTL
```

### 84:90A0

Enter the point material query.

```asm
; Source    M   X   Instruction       Interpretation
84:90A0   8   8   JSR $90A4         ; Call the same-bank worker and return its byte result.
84:90A3   8   8   RTL
```

### 84:90A4

Borrow direct page zero for the signed offsets.

```asm
; Source    M   X   Instruction       Interpretation
84:90A4   8   8   PHD               ; Save the object direct page.
84:90A5   8   8   PHX
84:90A6   8   8   PHP               ; Preserve status before changing widths.
84:90A7   8   8   REP #$30
84:90A9  16  16   TDC
84:90AA  16  16   TAX               ; Transfer the original slot base to X.
84:90AB  16  16   LDA #$0000
84:90AE  16  16   TCD               ; Install direct page zero for scratch.
84:90AF  16  16   SEP #$20
84:90B1   8  16   BRA $84:90BA      ; Join the common probe calculation.
```

### 84:90BA

Resolve the displaced probe position.

```asm
; Source    M   X   Instruction       Interpretation
84:90BA   8  16   STZ $01
84:90BC   8  16   LDA $29,X         ; Read object +$29 using X as its base.
84:90BE   8  16   BPL $84:90C2      ; Nonnegative horizontal offsets need zero extension.
84:90C0   8  16   DEC $01           ; Form $FF for negative offsets.
84:90C2   8  16   CLC
84:90C3   8  16   ADC $05,X
84:90C5   8  16   STA $00           ; Store the low X sum.
84:90C7   8  16   LDA $06,X
84:90C9   8  16   ADC $01
84:90CB   8  16   STA $01           ; Propagate carry and sign into the high X byte.
84:90CD   8  16   STZ $03
84:90CF   8  16   LDA $2A,X         ; Read object +$2A, here $20.
84:90D1   8  16   BPL $84:90D5      ; Nonnegative vertical offset skips the sign fix.
84:90D3   8  16   DEC $03
84:90D5   8  16   CLC
84:90D6   8  16   ADC $08,X
84:90D8   8  16   STA $02           ; Store the low Y sum.
84:90DA   8  16   AND #$F0
84:90DC   8  16   STA $0A           ; Cache the aligned low byte.
84:90DE   8  16   LDA $09,X
84:90E0   8  16   ADC $03
84:90E2   8  16   STA $03           ; Complete the vertical word.
84:90E4   8  16   STA $0B           ; Preserve its high byte for other collision consumers.
```

### 84:90E6

Read the material for the selected foreground map.

```asm
; Source    M   X   Instruction       Interpretation
84:90E6   8  16   LDA $00
84:90E8   8  16   AND #$0F
84:90EA   8  16   INC A
84:90EB   8  16   STA $0C           ; Record the one-based X position within the 16-pixel cell.
84:90ED   8  16   LDA $02
84:90EF   8  16   AND #$0F
84:90F1   8  16   INC A
84:90F2   8  16   STA $0E           ; Record the corresponding Y position.
84:90F4   8  16   REP #$20
84:90F6  16  16   JSR $916A         ; Compute the map word index from the staged point.
84:90F9  16  16   LDA $7E2000,X     ; Load the word from WRAM and use its value as a byte offset in Y.
84:90FD  16  16   TAY
84:90FE  16  16   LDA $0B92
84:9101  16  16   STA $10           ; Copy the source pointer low word.
84:9103  16  16   LDA $0B94
84:9106  16  16   STA $12           ; Supply the bank from the next source byte.
84:9108  16  16   LDA [$10],Y       ; Read a word through the constructed long pointer plus Y.
84:910A  16  16   AND #$00FF        ; Only the low byte is the returned material code.
84:910D  16  16   PLP               ; Restore caller status, here M8/X8.
```

### 84:910E

Return from the probe worker.

```asm
; Source    M   X   Instruction       Interpretation
84:910E   8   8   PLX               ; Restore the saved byte X.
84:910F   8   8   PLD               ; Restore the original object direct page.
84:9110   8   8   RTS
```

### 80:D2F9

Alternate pass with position snapshots.

```asm
; Source    M   X   Instruction       Interpretation
80:D2F9  16   8   TCD               ; Put the candidate address into D.
80:D2FA  16   8   SEP #$30          ; Normalize both widths to bytes.
80:D2FC   8   8   LDA $00
80:D2FE   8   8   BEQ $80:D303      ; Skip a zero active byte.
80:D300   8   8   JSR $D344         ; Call the position-saving path for each occupied record.
80:D303   8   8   LDA $1F16         ; Read the scheduling byte. Both scanning paths can reach this test.
80:D306   8   8   BNE $80:D331      ; A nonzero byte uses the shared increment path at $80:D331.
```

### 80:D308

Advance the alternate scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D308   8   8   REP #$21          ; Clear carry and widen A.
80:D30A  16   8   TDC
80:D30B  16   8   ADC #$0030        ; Step by $30 bytes.
80:D30E  16   8   CMP #$1928
80:D311  16   8   BCC $80:D2F9      ; Repeat below the same $1928 limit.
80:D313  16   8   SEP #$30          ; Narrow both widths on exit.
80:D315   8   8   RTS
```

### 80:D344

Snapshot integer coordinates before alternate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D344   8   8   REP #$20          ; Use a word accumulator.
80:D346  16   8   LDA $05
80:D348  16   8   STA $22           ; Save integer X before the handler recomputes it.
80:D34A  16   8   LDA $08
80:D34C  16   8   STA $24           ; Save integer Y and continue to the common directory.
```

### 80:D556

Resolve spawned ID $18 in the enemy directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; In the enemy update context read the newly assigned ID.
80:D558   8   8   ASL A             ; This time the doubled offset is $30.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use the program-bank word at $80:F923, independent of the type 0 directory.
```

### 80:FA3F

Bridge to the generated or placed enemy.

```asm
; Source    M   X   Instruction       Interpretation
80:FA3F   8   8   JSL $83BBD2       ; Enter the enemy root in bank $83 with the enemy direct page.
80:FA43   8   8   RTS               ; Return to the enemy caller.
```

### 83:BBD2

Resolve the initial enemy mode.

```asm
; Source    M   X   Instruction       Interpretation
83:BBD2   8   8   LDX $01           ; The allocated enemy has phase zero because its first word was free.
83:BBD4   8   8   JMP ($BBD7,X)     ; Use a program-bank word. The zero entry points to the subtype discriminator.
```

### 83:BBDF

Separate the emitted subtype from the nearby placed records.

```asm
; Source    M   X   Instruction       Interpretation
83:BBDF   8   8   JSL $82827D       ; Shared enemy initialization sets the mode to 2.
83:BBE3   8   8   LDA $0B
83:BBE5   8   8   BEQ $83:BC26      ; The emitted subtype 0 skips the placed-actor duplicate scan.
83:BBE7   8   8   REP #$10
83:BBE9   8  16   LDX #$0E68        ; Nonzero subtypes start their own search in the enemy pool.
83:BBEC   8  16   SEP #$20
83:BBEE   8  16   LDA $0000,X
83:BBF1   8  16   BEQ $83:BC0E      ; Skip inactive slots.
83:BBF3   8  16   LDA $000A,X
83:BBF6   8  16   CMP #$18
83:BBF8   8  16   BNE $83:BC0E      ; Ignore other enemy IDs.
83:BBFA   8  16   LDA $000B,X
83:BBFD   8  16   BEQ $83:BC0E      ; Ignore generated subtype-zero instances as well.
83:BBFF   8  16   REP #$20
83:BC01  16  16   TDC
83:BC02  16  16   STA $0000         ; Store the current enemy direct page.
83:BC05  16  16   CPX $0000
83:BC08  16  16   BEQ $83:BC0E      ; Ignore the querying slot.
83:BC0A  16  16   JML $828387       ; Retire on a distinct active nonzero subtype of ID $18.
```

### 83:BC0E

Finish the nonzero-subtype path.

```asm
; Source    M   X   Instruction       Interpretation
83:BC0E   8  16   REP #$21          ; Normalize A and clear carry.
83:BC10  16  16   TXA
83:BC11  16  16   ADC #$0040        ; Advance 64 bytes per enemy record.
83:BC14  16  16   TAX
83:BC15  16  16   CMP #$1228
83:BC18  16  16   BCC $83:BBEC      ; Repeat until the exclusive end at $1228.
83:BC1A  16  16   LDA #$CAA6
83:BC1D  16  16   STA $20           ; Install the nonzero-subtype reference.
83:BC1F  16  16   SEP #$30
83:BC21   8   8   LDA #$06
83:BC23   8   8   STA $01           ; Phase 6 distinguishes these stage placements from a new subtype-zero child.
83:BC25   8   8   RTL
```

### 83:BC26

Reject generated enemies outside a stricter world-X interval.

```asm
; Source    M   X   Instruction       Interpretation
83:BC26   8   8   LDA #$04
83:BC28   8   8   STA $12           ; Initialize the auxiliary byte.
83:BC2A   8   8   LDA #$01
83:BC2C   8   8   STA $27           ; Set 1 HP.
83:BC2E   8   8   STA $26           ; Set contact damage 1.
83:BC30   8   8   LDA #$00
83:BC32   8   8   JSL $848F07       ; Select the initial animation.
83:BC36   8   8   REP #$20
83:BC38  16   8   LDA #$CA9C
83:BC3B  16   8   STA $20           ; Set the reference word to $CA9C.
83:BC3D  16   8   LDA $05
83:BC3F  16   8   CMP #$0C20
83:BC42  16   8   BCS $83:BC49      ; Reject X at or above 3104.
83:BC44  16   8   CMP #$05E0
83:BC47  16   8   BCS $83:BC4D      ; Retain X at or above 1504 after the upper test. Otherwise retire.
83:BC49  16   8   JML $828398       ; Clear the slot. Also reached by a later byte-width draw rejection.
```

### 83:BC4D

Test proximity and move the generated enemy up toward terrain.

```asm
; Source    M   X   Instruction       Interpretation
83:BC4D  16   8   LDA $05
83:BC4F  16   8   SEC
83:BC50  16   8   SBC $0BAD         ; Compute integer enemy X minus player X.
83:BC53  16   8   BCS $83:BC59      ; Skip negation if the difference is already nonnegative.
83:BC55  16   8   EOR #$FFFF
83:BC58  16   8   INC A             ; Complete the absolute distance.
83:BC59  16   8   CMP #$0018
83:BC5C  16   8   SEP #$20
83:BC5E   8   8   BCS $83:BC6A      ; At 24 pixels or more skip the proximity draw.
83:BC60   8   8   JSL $849086       ; Only a closer child consumes this additional random result.
83:BC64   8   8   AND #$0F
83:BC66   8   8   CMP #$0A
83:BC68   8   8   BCC $83:BC49      ; Nibbles 0 through 9 retire the child. Values 10 through 15 continue.
83:BC6A   8   8   LDA #$20
83:BC6C   8   8   JSL $8088CD       ; Call the shared notification service.
83:BC70   8   8   LDA #$14
83:BC72   8   8   JSL $84A333       ; Call the shared effect service.
83:BC76   8   8   STZ $29           ; Probe at the current X.
83:BC78   8   8   LDA #$F7
83:BC7A   8   8   STA $2A           ; Use signed Y offset -9.
83:BC7C   8   8   JSL $8490A0       ; Query the displaced material again for each step.
83:BC80   8   8   CMP #$34
83:BC82   8   8   BCS $83:BC92      ; Stop moving upward when the code reaches $34 or higher.
83:BC84   8   8   REP #$20
83:BC86  16   8   LDA $08
83:BC88  16   8   SEC
83:BC89  16   8   SBC #$0010
83:BC8C  16   8   STA $08           ; Subtract 16 from integer Y.
83:BC8E  16   8   SEP #$20
83:BC90   8   8   BRA $83:BC7C      ; Repeat the probe without consuming another parent timer tick.
```

### 83:BC92

Distinguish material $34 from larger values.

```asm
; Source    M   X   Instruction       Interpretation
83:BC92   8   8   CMP #$34
83:BC94   8   8   BNE $83:BC9A      ; Larger values continue to motion setup.
83:BC96   8   8   JML $828398       ; The exact value $34 retires the child.
```

### 83:BC9A

Finish the generated child initialization.

```asm
; Source    M   X   Instruction       Interpretation
83:BC9A   8   8   LDA #$40
83:BC9C   8   8   STA $1E           ; Set the motion parameter to $40.
83:BC9E   8   8   LDA #$FF
83:BCA0   8   8   STA $2F           ; Write $FF to the auxiliary byte.
83:BCA2   8   8   JML $8280B4       ; Transfer to the common visibility service.
```

## Sources

- `docs/parity/native-code/x1/x1-drop-motion.md`
- `docs/parity/native-code/x1/x1-event-02.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel`
- `tools/parity/test_x1_cave.py`
- `tools/parity/native_x1_cave.py`

## Open questions

- The raw package preserves the two records. The inspected type 0 exporter switch does not have a matching X1 $0D case, and the two nearby exported original_object entities are subtype-one enemies. Other host admission paths and runtime coverage remain unconfirmed.
- Regression case. Admit indices 19 and 20 at left 1216, run one sweep, then force the next crossing at left 2848 with the first pair still active. The scanner admits 31 and 32 into $0EA8 and $1658. The two duplicate searches release the new item first, then the new scanner. The previous $1628 and $0E68 stay active. This does not establish natural traversal timing.
- Both controllers survive horizontal camera X in [1088,3232). Only the item requires top at least 320 and releases on nonzero $1F3F. The story source of that flag remains unresolved. The test loads set 2 object metadata, holds the player and camera after entry and omits any live display transfer.
