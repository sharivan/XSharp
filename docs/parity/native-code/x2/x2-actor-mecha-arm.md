# X2 — Mecha Arm chain construction, target priority and reverse teardown

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The ordinary enemy and effect dispatchers normalize A and indices to bytes. REP and SEP widen the slot operations locally. The claw entry is $07:8C58. The next byte belongs to its LDX operand. A walk of the 13 bank $29 streams found one type 3 anchor $05 in stage 0 at (6344,856) with parameter 0 and two in stage 9 at (1000,1328) and (1432,1296) with parameter 1. Neither claw $07 nor alternate target $13 was a direct type 3 placement. The anchor counts effect $04 globally and attempts the claw when the returned list length equals ten bytes. Each link points backward to the preceding slot and the claw points to the tail. Selection prefers the player within 48 pixels on both axes and otherwise scans matching $13 slots from highest to lowest address. Actual grip still requires contact. Teardown sends a byte backward through the same chain. An offscreen $FF bypasses the per-piece countdown. A negative result from the weapon pass sends $01 and uses the delay. The ten-count path decrements on its setup visit, so propagation happens on the tenth admitted teardown visit. A link first switches to teardown and returns before that count begins. The anchor sees the final byte, switches state and retires on its following visit. These are controller visits, not a frame trace.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Anchor direct page | +$01 | 1 | Even main state offset. A received reason requests state four for the next visit. | `07:8AAE`, `07:8AFD`, `07:8B25` |
| Anchor direct page | +$1D | 1 | Incoming relay byte. Zero continues normally, $FF skips the optional final response and $01 requests it. | `07:8AF7`, `07:8B0A`, `07:8C0A` |
| Anchor direct page | +$36 | 1 | Count of links created by this anchor. Distinct from the pool-wide list length. | `07:8AF9`, `07:8B67`, `07:8B89` |
| Anchor direct page | +$37 | 2 | Backward chain tail. Starts with the anchor slot and is replaced by each successfully allocated link. | `07:8ADE`, `07:8B73`, `07:8B78`, `07:8BB0` |
| Link direct page | +$1A | 2 | Predecessor address. Link one points to the anchor. Subsequent links point to the previous effect. | `07:8B6E`, `07:8B75`, `01:E7C4` |
| Link direct page | +$1C | 1 | Twice the ordinal indexes the high byte of a shared steering command. | `07:8B8C`, `01:E765` |
| Link direct page | +$0B | 1 | One-based ordinal added to the initial three-visit delay. | `07:8B90`, `01:E742` |
| Link direct page | +$1D | 1 | A nonzero reason from the next joint is propagated unchanged after the selected delay. | `01:E746`, `01:E759`, `01:E78B`, `01:E7C6`, `01:E7C8` |
| Link direct page | +$1F | 1 | Initial steering countdown, then the reused ten-visit teardown timer. | `01:E744`, `01:E75D`, `01:E763`, `01:E7B5`, `01:E7BB` |
| Claw direct page | +$33 | 2 | Address of the last allocated predecessor. Used to initialize position and return the teardown reason. | `07:8BB2`, `07:8C99`, `07:8E5B` |
| Claw direct page | +$3B | 1 | Exit reason sent to the final link. $FF follows a camera rejection and $01 follows a negative weapon result. | `07:8CD5`, `07:8CF3`, `07:8E5D`, `07:8E5F` |
| Claw direct page | +$39 | 1 | Three-visit arming countdown reused for the delayed exit. | `07:8C95`, `07:8D50`, `07:8E4C`, `07:8E52` |
| Claw direct page | +$02 | 1 | Active phase or teardown offset according to main state. Delayed exit uses zero then two, direct relay uses four. | `07:8CC4`, `07:8CD1`, `07:8CF5`, `07:8E35`, `07:8E50` |
| Claw direct page | +$0B | 1 | The anchor forces zero on creation. Only the player release branch consults the subtype after comparing target identity. | `07:8BC6`, `07:8C7D`, `07:8DF8` |
| WRAM bank $7F | $CD50 | 12 | Six cumulative 8.8 angle words. Link ordinal one uses the second word and ordinal five uses the sixth. | `07:8C4D`, `01:E769` |
| WRAM bank $7F | $CD60 | 2 | Signed bend limited to plus or minus three angular steps in 8.8. | `07:8C3B`, `07:8C49` |
| WRAM bank $7F | $CD63 | 1 | Shared build, center, track or carry offset. | `07:8B03`, `07:8B1A`, `07:8BE8`, `07:8D47`, `07:8DA1`, `07:8E2C` |
| WRAM bank $7F | $CD64 | 1 | Arming gate shared by acquisition and contact. | `07:8C8F`, `07:8D64`, `07:8F3B`, `07:8F6A` |
| WRAM bank $7F | $CD65 | 2 | Integer drop-point X, anchor X plus or minus 80. | `07:8AD9`, `07:8C03`, `07:8DBD` |
| WRAM bank $7F | $CD69 | 1 | Hold countdown decremented by the anchor and tested before each active link checks its termination byte. | `07:8B0E`, `07:8B15`, `07:8D9B`, `01:E753` |
| WRAM bank $7F | $CD6A | 2 | Selected target slot address, including $09D8 for the player. Zero means no candidate. | `07:8EDB`, `07:8EE6`, `07:8EEA`, `07:8BF6`, `07:8F88`, `07:8E1A` |
| WRAM bank $7F | $CD6C | 1 | Grip latch independent of the range test. | `07:8CB5`, `07:8D84`, `07:8F70`, `07:8DD8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FB98` | `7B FC` | `00` | `00:FC7B` | `00:D225` | Enemy ID $05 at $FB8E plus ten. |
| `00:FB9C` | `85 FC` | `00` | `00:FC85` | `00:D225` | Enemy ID $07 at $FB8E plus fourteen. |
| `00:F65B` | `EF F6` | `00` | `00:F6EF` | `00:D01C` | Effect $04 at $F653 plus eight. |
| `07:8AB4` | `BA 8A` | `07` | `07:8ABA` | `07:8AB0` | Bank 07 byte offset 0 selects anchor setup. |
| `07:8AB6` | `08 8B` | `07` | `07:8B08` | `07:8AB0` | Bank 07 byte offset 2 selects anchor active. |
| `07:8AB8` | `0A 8C` | `07` | `07:8C0A` | `07:8AB0` | Bank 07 byte offset 4 selects anchor retirement. |
| `07:8B28` | `30 8B` | `07` | `07:8B30` | `07:8B1F` | Bank 07 byte offset 0 selects construction. |
| `07:8B2A` | `ED 8B` | `07` | `07:8BED` | `07:8B1F` | Bank 07 byte offset 2 selects recenter. |
| `07:8B2C` | `F4 8B` | `07` | `07:8BF4` | `07:8B1F` | Bank 07 byte offset 4 selects track selected target. |
| `07:8B2E` | `01 8C` | `07` | `07:8C01` | `07:8B1F` | Bank 07 byte offset 6 selects steer toward destination. |
| `07:8C5D` | `63 8C` | `07` | `07:8C63` | `07:8C5A` | Bank 07 byte offset 0 selects claw setup. |
| `07:8C5F` | `C0 8C` | `07` | `07:8CC0` | `07:8C5A` | Bank 07 byte offset 2 selects claw active. |
| `07:8C61` | `35 8E` | `07` | `07:8E35` | `07:8C5A` | Bank 07 byte offset 4 selects claw retirement. |
| `07:8D1C` | `24 8D` | `07` | `07:8D24` | `07:8CC6` | Bank 07 byte offset 0 selects wait. |
| `07:8D1E` | `69 8D` | `07` | `07:8D69` | `07:8CC6` | Bank 07 byte offset 2 selects select and grip. |
| `07:8D20` | `AA 8D` | `07` | `07:8DAA` | `07:8CC6` | Bank 07 byte offset 4 selects carry. |
| `07:8D22` | `E1 8D` | `07` | `07:8DE1` | `07:8CC6` | Bank 07 byte offset 6 selects release. |
| `07:8E3A` | `40 8E` | `07` | `07:8E40` | `07:8E37` | Bank 07 byte offset 0 selects claw delay setup. |
| `07:8E3C` | `52 8E` | `07` | `07:8E52` | `07:8E37` | Bank 07 byte offset 2 selects claw countdown. |
| `07:8E3E` | `57 8E` | `07` | `07:8E57` | `07:8E37` | Bank 07 byte offset 4 selects claw relay. |
| `01:E72D` | `33 E7` | `01` | `01:E733` | `01:E72A` | Bank 01 byte offset 0 selects link initialization. |
| `01:E72F` | `53 E7` | `01` | `01:E753` | `01:E72A` | Bank 01 byte offset 2 selects link active. |
| `01:E731` | `9C E7` | `01` | `01:E79C` | `01:E72A` | Bank 01 byte offset 4 selects link retirement. |
| `01:E7A3` | `A9 E7` | `01` | `01:E7A9` | `01:E7A0` | Bank 01 byte offset 0 selects link delay setup. |
| `01:E7A5` | `BB E7` | `01` | `01:E7BB` | `01:E7A0` | Bank 01 byte offset 2 selects link countdown. |
| `01:E7A7` | `C0 E7` | `01` | `01:E7C0` | `01:E7A0` | Bank 01 byte offset 4 selects link relay. |
| `00:FC7C` | `AE 8A 07` | encoded | `07:8AAE` | `00:FC7B` | The long call preserves a local return to the actor scheduler. |
| `00:FC86` | `58 8C 07` | encoded | `07:8C58` | `00:FC85` | The target is $07:8C58, one byte before the previous review span. |
| `00:F6F0` | `28 E7 01` | encoded | `01:E728` | `00:F6EF` | Each link has its own direct page and controller invocation. |
| `07:8B39` | `B4 DE 08` | encoded | `08:DEB4` | `07:8B38` | Build a list of matching effect addresses. Y returns a byte count. |
| `07:8B45` | `97 DA 00` | encoded | `00:DA97` | `07:8B44` | The effect allocator returns word X and byte A. |
| `07:8B9F` | `15 DE 08` | encoded | `08:DE15` | `07:8B9E` | Count the entire enemy pool, excluding the caller. |
| `07:8BAB` | `E5 DA 00` | encoded | `00:DAE5` | `07:8BAA` | Request an enemy slot. Unlike the link path no branch tests the allocator result before initialization. |
| `07:8BF2` | `17 8C` | `07` | `07:8C17` | `07:8BF1` | Use the common six-word command builder. |
| `07:8BFF` | `17 8C` | `07` | `07:8C17` | `07:8BFE` | Enter the common command builder. |
| `07:8C08` | `17 8C` | `07` | `07:8C17` | `07:8C07` | Enter the common command builder. |
| `07:8C13` | `4B DB 00` | encoded | `00:DB4B` | `07:8C12` | Rearm the linked placement and clear the anchor header. |
| `07:8CCA` | `13 D8 00` | encoded | `00:D813` | `07:8CC9` | Test camera bounds before the new position is calculated. This helper forces word A and restores byte A. |
| `07:8CE7` | `38 8F` | `07` | `07:8F38` | `07:8CE6` | Test overlap after committing the position. |
| `07:8D3B` | `7D 8E` | `07` | `07:8E7D` | `07:8D3A` | Search the player first and then other eligible slots. |
| `07:8D6C` | `7D 8E` | `07` | `07:8E7D` | `07:8D6B` | Selection can replace the previous slot address. |
| `07:8E83` | `B6 8E` | `07` | `07:8EB6` | `07:8E82` | Test the two integer deltas. |
| `07:8E8E` | `15 DE 08` | encoded | `08:DE15` | `07:8E8D` | Build the ascending list of matching other enemies. |
| `07:8EA6` | `B6 8E` | `07` | `07:8EB6` | `07:8EA5` | Repeat the strict two-axis test. |
| `07:8E65` | `5C DB 00` | encoded | `00:DB5C` | `07:8E64` | Retire this slot without following a placement link. |
| `01:E7CC` | `5C DB 00` | encoded | `00:DB5C` | `01:E7CB` | Retire this link only after the write. |
| `07:8D82` | `38 8F` | `07` | `07:8F38` | `07:8D81` | Test actual overlap with the chosen slot. |
| `07:8F51` | `65 D8 08` | encoded | `08:D865` | `07:8F50` | Compare the actual descriptors with X at the selected slot. |
| `07:8DB5` | `85 8F` | `07` | `07:8F85` | `07:8DB4` | Pin either selected slot through the shared pointer. |
| `07:8DCD` | `85 8F` | `07` | `07:8F85` | `07:8DCC` | Continue pinning the target otherwise. |
| `07:8DE6` | `85 8F` | `07` | `07:8F85` | `07:8DE5` | Position the current target once more. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D21B

Resolve the type 3 ID in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
00:D21B  16   8   SEP #$20          ; Restore byte A after copying position words. The ordinary pass sets byte indices at $00:D1C7.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear the high latch bit.
00:D221   8   8   LDA $0A           ; Read the enemy ID.
00:D223   8   8   ASL A             ; Double it for a word offset.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Jump through bank $00 words at $FB8E.
```

### 00:D00E

Resolve effect IDs in the ordinary effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D00E  16   8   SEP #$30          ; Normalize both widths before reading the slot.
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; An inactive byte skips the callback.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear the high latch bit.
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A             ; Double the effect ID for the two-byte directory stride.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Call the selected bank $00 veneer.
```

### 00:FC7B

Forward enemy $05 to the anchor.

```asm
; Source    M   X   Instruction       Interpretation
00:FC7B   8   8   JSL $078AAE       ; The long call preserves a local return to the actor scheduler.
00:FC7F   8   8   RTS
```

### 00:FC85

Forward enemy $07 to the claw.

```asm
; Source    M   X   Instruction       Interpretation
00:FC85   8   8   JSL $078C58       ; The target is $07:8C58, one byte before the previous review span.
00:FC89   8   8   RTS
```

### 00:F6EF

Forward effect $04 to the link.

```asm
; Source    M   X   Instruction       Interpretation
00:F6EF   8   8   JSL $01E728       ; Each link has its own direct page and controller invocation.
00:F6F3   8   8   RTS
```

### 07:8AAE

Dispatch anchor state through three program-bank words.

```asm
; Source    M   X   Instruction       Interpretation
07:8AAE   8   8   LDX $01           ; Read the unscaled even state byte.
07:8AB0   8   8   JSR ($8AB4,X)     ; Call setup, active logic or final retirement.
07:8AB3   8   8   RTL               ; Return to the enemy veneer.
```

### 07:8ABA

Seed the drop destination, predecessor and shared state.

```asm
; Source    M   X   Instruction       Interpretation
07:8ABA   8   8   JSL $00DA22       ; Common initialization clears the velocity words including the byte later used as +$1D.
07:8ABE   8   8   REP #$20
07:8AC0  16   8   LDA #$0050
07:8AC3  16   8   STA $0000         ; Default to an offset of plus 80 pixels.
07:8AC6  16   8   LDA $0B
07:8AC8  16   8   AND #$00FF        ; Test only the placement parameter byte.
07:8ACB  16   8   BEQ $07:8AD3      ; Zero retains the positive offset.
07:8ACD  16   8   LDA #$FFB0
07:8AD0  16   8   STA $0000         ; Nonzero selects minus 80.
07:8AD3  16   8   LDA $05
07:8AD5  16   8   CLC
07:8AD6  16   8   ADC $0000
07:8AD9  16   8   STA $7FCD65       ; Store anchor X plus the offset as an integer word.
07:8ADD  16   8   TDC
07:8ADE  16   8   STA $37           ; Seed the local tail pointer with the current slot address.
07:8AE0  16   8   LDA #$0000
07:8AE3  16   8   STA $7FCD60       ; Clear the bend word.
07:8AE7  16   8   STA $7FCD62       ; Clear both bytes ending at the shared phase.
07:8AEB  16   8   SEP #$20
07:8AED   8   8   LDA #$00
07:8AEF   8   8   STA $7FCD69       ; Clear the shared hold timer.
07:8AF3   8   8   LDA #$02
07:8AF5   8   8   STA $39
07:8AF7   8   8   STZ $1D           ; Clear the local termination byte.
07:8AF9   8   8   STZ $36           ; No links have been created by this anchor.
07:8AFB   8   8   LDA #$02
07:8AFD   8   8   STA $01           ; Enter active state two.
07:8AFF   8   8   STZ $03
07:8B01   8   8   LDA #$00
07:8B03   8   8   STA $7FCD63       ; Select chain construction for the shared phase.
07:8B07   8   8   RTS
```

### 07:8B08

Handle a returned termination byte before the shared hold timer.

```asm
; Source    M   X   Instruction       Interpretation
07:8B08   8   8   SEP #$30          ; Normalize both widths for the state tests.
07:8B0A   8   8   LDA $1D
07:8B0C   8   8   BNE $07:8B23      ; A nonzero byte bypasses hold handling and selects retirement.
07:8B0E   8   8   LDA $7FCD69
07:8B12   8   8   BEQ $07:8B1A      ; A zero timer permits the shared phase dispatch.
07:8B14   8   8   DEC A
07:8B15   8   8   STA $7FCD69       ; Write the decremented timer and return even when it becomes zero.
07:8B19   8   8   RTS
```

### 07:8B1A

Dispatch one of four shared chain phases.

```asm
; Source    M   X   Instruction       Interpretation
07:8B1A   8   8   LDA $7FCD63       ; Read the even shared offset from bank $7F.
07:8B1E   8   8   TAX
07:8B1F   8   8   JMP ($8B28,X)     ; Jump through four bank $07 words for build, center, track and carry.
```

### 07:8B23

Defer anchor retirement until its next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:8B23   8   8   LDA #$04
07:8B25   8   8   STA $01           ; Select anchor state four and return immediately.
07:8B27   8   8   RTS
```

### 07:8B30

Count all matching effects before each allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:8B30   8   8   SEP #$20
07:8B32   8   8   SEP #$10          ; Force byte indices. First entry already has byte indices and the successful allocation loop reenters with word indices.
07:8B34   8   8   LDA #$04
07:8B36   8   8   STA $0A           ; Temporarily use ID $04 as the effect search key.
07:8B38   8   8   JSL $08DEB4       ; Build a list of matching effect addresses. Y returns a byte count.
07:8B3C   8   8   LDA #$05
07:8B3E   8   8   STA $0A           ; Restore the anchor ID.
07:8B40   8   8   CPY #$0A          ; Compare against ten bytes, equivalent to five addresses.
07:8B42   8   8   BEQ $07:8B98      ; Only exact equality advances to the claw check.
07:8B44   8   8   JSL $00DA97       ; The effect allocator returns word X and byte A.
```

### 07:8B48

Initialize a link slot and select its predecessor.

```asm
; Source    M   X   Instruction       Interpretation
07:8B48   8  16   BNE $07:8B95      ; Allocation failure exits without rolling back earlier links or advancing the shared phase.
07:8B4A   8  16   LDA #$01
07:8B4C   8  16   STA $0000,X       ; Activate the link.
07:8B4F   8  16   LDA #$04
07:8B51   8  16   STA $000A,X       ; Set effect ID $04.
07:8B54   8  16   LDA $11
07:8B56   8  16   STA $0011,X       ; Copy the anchor flag byte.
07:8B59   8  16   LDA $18
07:8B5B   8  16   STA $0018,X       ; Copy the anchor field at +$18.
07:8B5E   8  16   STZ $0001,X       ; Clear state and the following two phase bytes.
07:8B61   8  16   STZ $0002,X
07:8B64   8  16   STZ $0003,X
07:8B67   8  16   LDA $36           ; Read the number already created by this anchor.
07:8B69   8  16   REP #$20
07:8B6B  16  16   BNE $07:8B73      ; REP changed M without changing Z. A nonzero count uses the previous tail.
07:8B6D  16  16   TDC
07:8B6E  16  16   STA $001A,X       ; Store the anchor direct page as the first predecessor.
07:8B71  16  16   BRA $07:8B78      ; Join the new-tail update.
```

### 07:8B73

Append a link and preserve its local ordinal.

```asm
; Source    M   X   Instruction       Interpretation
07:8B73  16  16   LDA $37           ; Fetch the previous tail word.
07:8B75  16  16   STA $001A,X       ; Store the prior link as the new predecessor.
07:8B78  16  16   STX $37           ; Make the new slot the tail.
07:8B7A  16  16   LDA $05
07:8B7C  16  16   STA $0005,X       ; Seed X at the anchor rather than the final extended pose.
07:8B7F  16  16   LDA $08
07:8B81  16  16   STA $0008,X       ; Seed integer Y at the anchor.
07:8B84  16  16   SEP #$20
07:8B86   8  16   LDA $36
07:8B88   8  16   INC A
07:8B89   8  16   STA $36           ; Retain the incremented local count.
07:8B8B   8  16   ASL A
07:8B8C   8  16   STA $001C,X       ; Store twice the ordinal for the command word offset.
07:8B8F   8  16   LSR A
07:8B90   8  16   STA $000B,X       ; Store the one-based ordinal itself in the subtype byte.
07:8B93   8  16   BRA $07:8B32      ; Recount the occupied effect records before another attempt.
```

### 07:8B95

Return with a partial chain intact.

```asm
; Source    M   X   Instruction       Interpretation
07:8B95   8  16   SEP #$30          ; Restore byte widths. No counter reset occurs here.
07:8B97   8   8   RTS
```

### 07:8B98

Avoid creating a second claw if any $07 is already listed.

```asm
; Source    M   X   Instruction       Interpretation
07:8B98   8   8   SEP #$30
07:8B9A   8   8   LDA #$07
07:8B9C   8   8   STA $0A           ; Set the search key to $07.
07:8B9E   8   8   JSL $08DE15       ; Count the entire enemy pool, excluding the caller.
07:8BA2   8   8   LDA #$05
07:8BA4   8   8   STA $0A           ; Restore anchor ID $05.
07:8BA6   8   8   CPY #$00
07:8BA8   8   8   BNE $07:8BE4      ; Any matching claw skips creation and still advances the shared phase.
07:8BAA   8   8   JSL $00DAE5       ; Request an enemy slot. Unlike the link path no branch tests the allocator result before initialization.
```

### 07:8BAE

Give the claw a backward link to the current tail.

```asm
; Source    M   X   Instruction       Interpretation
07:8BAE   8  16   REP #$30          ; Widen A and indices immediately after the allocator.
07:8BB0  16  16   LDA $37
07:8BB2  16  16   STA $0033,X       ; Copy the tail slot address to claw +$33.
07:8BB5  16  16   LDA $05
07:8BB7  16  16   STA $0005,X       ; Copy anchor X.
07:8BBA  16  16   LDA $08
07:8BBC  16  16   STA $0008,X       ; Copy anchor Y.
07:8BBF  16  16   SEP #$20
07:8BC1   8  16   LDA #$07
07:8BC3   8  16   STA $000A,X       ; Set the child ID to $07.
07:8BC6   8  16   STZ $000B,X       ; Force subtype zero independently of the anchor placement parameter.
07:8BC9   8  16   LDA #$01
07:8BCB   8  16   STA $0000,X       ; Set the low header byte to one.
07:8BCE   8  16   LDA $11
07:8BD0   8  16   STA $0011,X       ; Copy the parent flags.
07:8BD3   8  16   LDA $18
07:8BD5   8  16   STA $0018,X       ; Copy the parent field at +$18.
07:8BD8   8  16   STZ $001D,X       ; Reset +$1D before clearing the three state bytes.
07:8BDB   8  16   STZ $0001,X
07:8BDE   8  16   STZ $0002,X
07:8BE1   8  16   STZ $0003,X
```

### 07:8BE4

Continue with the shared centering phase.

```asm
; Source    M   X   Instruction       Interpretation
07:8BE4   8  16   SEP #$30          ; Normalize X on both paths. A newly initialized claw leaves word indices and the already-present branch arrives with byte indices.
07:8BE6   8   8   LDA #$02
07:8BE8   8   8   STA $7FCD63       ; Publish phase two and return.
07:8BEC   8   8   RTS
```

### 07:8BED

Supply the anchor X for recentering.

```asm
; Source    M   X   Instruction       Interpretation
07:8BED   8   8   REP #$20
07:8BEF  16   8   LDA $05           ; Read the integer anchor X.
07:8BF1  16   8   JMP $8C17         ; Use the common six-word command builder.
```

### 07:8BF4

Track the selected target through the shared slot address.

```asm
; Source    M   X   Instruction       Interpretation
07:8BF4   8   8   REP #$30
07:8BF6  16  16   LDA $7FCD6A       ; Read the candidate slot pointer.
07:8BFA  16  16   TAX
07:8BFB  16  16   LDA $0005,X       ; Sample its integer X at the time of steering.
07:8BFE  16  16   JMP $8C17         ; Enter the common command builder.
```

### 07:8C01

Steer toward the stored release coordinate.

```asm
; Source    M   X   Instruction       Interpretation
07:8C01   8   8   REP #$20
07:8C03  16   8   LDA $7FCD65       ; Read the shared drop-point X.
07:8C07  16   8   JMP $8C17         ; Enter the common command builder.
```

### 07:8C0A

Finish the backward cascade at the anchor.

```asm
; Source    M   X   Instruction       Interpretation
07:8C0A   8   8   LDA $1D
07:8C0C   8   8   BMI $07:8C12      ; A negative termination byte bypasses the optional helper.
07:8C0E   8   8   JSL $08DFF5       ; Nonnegative termination runs the extra response first.
07:8C12   8   8   JSL $00DB4B       ; Rearm the linked placement and clear the anchor header.
07:8C16   8   8   RTS
```

### 07:8C17

Compute a signed bend using 16-bit shifts.

```asm
; Source    M   X   Instruction       Interpretation
07:8C17  16   8   PHP               ; Save status before REP. Center and carry enter with byte indices and tracking enters with word indices.
07:8C18  16   8   REP #$30
07:8C1A  16  16   SEC
07:8C1B  16  16   SBC $05           ; Subtract anchor X from the supplied integer target.
07:8C1D  16  16   LDX #$0003
07:8C20  16  16   ASL A             ; Shift three times with word wrap.
07:8C21  16  16   DEX
07:8C22  16  16   BNE $07:8C20
07:8C24  16  16   CMP #$0000
07:8C27  16  16   BMI $07:8C33      ; Negative results use the lower clamp.
07:8C29  16  16   CMP #$0300
07:8C2C  16  16   BCC $07:8C3B      ; Keep a nonnegative result below $0300.
07:8C2E  16  16   LDA #$0300        ; Clamp larger positive values to $0300.
07:8C31  16  16   BRA $07:8C3B      ; Join the common store.
```

### 07:8C33

Generate six cumulative angle words.

```asm
; Source    M   X   Instruction       Interpretation
07:8C33  16  16   CMP #$FD00
07:8C36  16  16   BCS $07:8C3B      ; Unsigned values at least $FD00 represent the accepted negative range here.
07:8C38  16  16   LDA #$FD00        ; Limit larger negative magnitudes to minus $0300.
07:8C3B  16  16   STA $7FCD60       ; Publish the signed 8.8 step.
07:8C3F  16  16   LDX #$0000
07:8C42  16  16   LDY #$0006        ; Generate six words starting at byte offset zero.
07:8C45  16  16   LDA #$2000        ; Start each sequence at angle 32 in 8.8 units.
07:8C48  16  16   SEC
07:8C49  16  16   SBC $7FCD60       ; Subtract one more step from the running angle.
07:8C4D  16  16   STA $7FCD50,X     ; Write consecutive words at $7F:CD50 through $7F:CD5B.
07:8C51  16  16   INX
07:8C52  16  16   INX
07:8C53  16  16   DEY
07:8C54  16  16   BNE $07:8C48      ; Stop after six iterations.
07:8C56  16  16   PLP               ; Restore the incoming status. Tracking entered with wide X, the other paths with byte X.
```

### 07:8C57

Return to the anchor state caller.

```asm
; Source    M   X   Instruction       Interpretation
07:8C57  16   8   RTS               ; RTS is independent of the restored index width.
```

### 08:DEB4

Build the effect address list in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
08:DEB4   8   8   REP #$30          ; Switch to word indices and header reads.
08:DEB6  16  16   LDY #$0000
08:DEB9  16  16   LDX #$1818        ; Start at $1818.
08:DEBC  16  16   LDA $0000,X
08:DEBF  16  16   BEQ $08:DEDB      ; Empty words skip the comparison.
08:DEC1  16  16   SEP #$20
08:DEC3   8  16   LDA $000A,X
08:DEC6   8  16   CMP $0A           ; Compare the candidate ID byte against the current search key.
08:DEC8   8  16   REP #$20
08:DECA  16  16   BNE $08:DEDB      ; A mismatch skips the append.
08:DECC  16  16   TXA
08:DECD  16  16   STA $0000,Y       ; Store the candidate word at absolute scratch plus Y.
08:DED0  16  16   TDC
08:DED1  16  16   STA $002C         ; Save the direct page for the self comparison.
08:DED4  16  16   CPX $002C
08:DED7  16  16   BEQ $08:DEDB      ; Do not advance Y for the caller itself.
08:DED9  16  16   INY               ; Advance Y twice per counted slot.
08:DEDA  16  16   INY
08:DEDB  16  16   TXA
08:DEDC  16  16   CLC
08:DEDD  16  16   ADC #$0020        ; Walk by $20 bytes.
08:DEE0  16  16   TAX
08:DEE1  16  16   CMP #$1D18        ; The exclusive end $1D18 gives forty slots.
08:DEE4  16  16   BCC $08:DEBC      ; Continue while below the end.
08:DEE6  16  16   SEP #$30          ; Return byte indices with Y equal to twice the match count.
08:DEE8   8   8   RTL
```

### 08:DE15

Build the enemy address list used by claw creation and target search.

```asm
; Source    M   X   Instruction       Interpretation
08:DE15   8   8   REP #$30          ; Use word indices for the slot addresses.
08:DE17  16  16   LDY #$0000
08:DE1A  16  16   LDX #$0D18        ; Start at $0D18.
08:DE1D  16  16   LDA $0000,X
08:DE20  16  16   BEQ $08:DE3C      ; Skip empty headers.
08:DE22  16  16   SEP #$20
08:DE24   8  16   LDA $000A,X
08:DE27   8  16   CMP $0A           ; Compare the candidate ID byte with the current actor search key.
08:DE29   8  16   REP #$20
08:DE2B  16  16   BNE $08:DE3C      ; Ignore mismatches.
08:DE2D  16  16   TXA
08:DE2E  16  16   STA $0000,Y       ; Append a word at absolute scratch plus Y.
08:DE31  16  16   TDC
08:DE32  16  16   STA $002C         ; Hold the caller direct page for exclusion.
08:DE35  16  16   CPX $002C
08:DE38  16  16   BEQ $08:DE3C      ; A self match does not increase the logical list length.
08:DE3A  16  16   INY               ; Count two bytes per address.
08:DE3B  16  16   INY
08:DE3C  16  16   TXA
08:DE3D  16  16   CLC
08:DE3E  16  16   ADC #$0040        ; Advance by the $40-byte enemy stride.
08:DE41  16  16   TAX
08:DE42  16  16   CMP #$10D8        ; The exclusive bound $10D8 gives fifteen enemy slots.
08:DE45  16  16   BCC $08:DE1D      ; Scan in ascending address order.
08:DE47  16  16   SEP #$30          ; Return with byte A and indices.
08:DE49   8   8   RTL
```

### 00:DA97

Acquire a free effect record.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Force word widths.
00:DA99  16  16   LDX #$1818        ; Start at the first effect.
00:DA9C  16  16   LDA $0000,X       ; Test the two-byte header.
00:DA9F  16  16   BEQ $00:DAFF      ; Zero selects the common success exit.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by 32 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Continue below $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Report failure with Z clear and X at the exclusive end.
00:DAB0   8  16   RTL
```

### 00:DAE5

Acquire a free enemy record.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; Force both word widths.
00:DAE7  16  16   LDX #$0D18        ; Start at the first enemy slot.
00:DAEA  16  16   LDA $0000,X       ; Test the two-byte header.
00:DAED  16  16   BEQ $00:DAFF      ; Zero selects the success exit.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by 64 bytes.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Continue below $10D8.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Report failure with Z clear. The return index is no longer a slot in this pool.
00:DAFE   8  16   RTL
```

### 00:DAFF

Common allocation success exit.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z while leaving X wide at the selected address.
00:DB01   8  16   RTL
```

### 07:8C58

Claw dispatch begins at the LDX opcode.

```asm
; Source    M   X   Instruction       Interpretation
07:8C58   8   8   LDX $01           ; Read the main state byte at +$01.
07:8C5A   8   8   JMP ($8C5D,X)     ; Jump through three program-bank words for setup, active and teardown.
```

### 07:8C63

Initialize the claw at its predecessor and clear the shared target.

```asm
; Source    M   X   Instruction       Interpretation
07:8C63   8   8   JSL $00DA22       ; Run common enemy setup.
07:8C67   8   8   LDA $11
07:8C69   8   8   STA $3A           ; Cache flags for the active handler.
07:8C6B   8   8   LDA #$00
07:8C6D   8   8   JSL $08C690       ; Select the initial pose.
07:8C71   8   8   LDA #$02
07:8C73   8   8   STA $12
07:8C75   8   8   LDA #$FF
07:8C77   8   8   STA $26
07:8C79   8   8   LDA #$10
07:8C7B   8   8   STA $27           ; Establish the nonzero variant value before testing subtype.
07:8C7D   8   8   LDA $0B
07:8C7F   8   8   BNE $07:8C89      ; Only a nonzero subtype bypasses the spawned-claw overrides.
07:8C81   8   8   LDA #$FF
07:8C83   8   8   STA $27           ; The created child receives $FF at +$27.
07:8C85   8   8   LDA #$00
07:8C87   8   8   STA $28           ; Set the spawned receiver selector to zero.
07:8C89   8   8   LDA #$20
07:8C8B   8   8   STA $35           ; Set angle 32.
07:8C8D   8   8   LDA #$00
07:8C8F   8   8   STA $7FCD64       ; Clear the arming gate.
07:8C93   8   8   LDA #$03
07:8C95   8   8   STA $39           ; Start the three-visit timer.
07:8C97   8   8   REP #$30
07:8C99  16  16   LDX $33           ; Follow the saved predecessor slot.
07:8C9B  16  16   LDA $0005,X
07:8C9E  16  16   STA $05           ; Use its integer X.
07:8CA0  16  16   LDA $0008,X
07:8CA3  16  16   STA $08           ; Use its integer Y.
07:8CA5  16  16   LDA #$C0E9
07:8CA8  16  16   STA $20           ; Install the descriptor offset $C0E9.
07:8CAA  16  16   LDA #$0000
07:8CAD  16  16   STA $7FCD6A       ; Clear both bytes of the selected slot pointer.
07:8CB1  16  16   SEP #$30
07:8CB3   8   8   LDA #$00
07:8CB5   8   8   STA $7FCD6C       ; Clear the grip latch.
07:8CB9   8   8   LDA #$02
07:8CBB   8   8   STA $01           ; Enter the active state.
07:8CBD   8   8   STZ $02           ; Start with the waiting substate.
07:8CBF   8   8   RTL
```

### 07:8CC0

Run the active phase, then check the previous claw origin for retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:8CC0   8   8   LDA $3A
07:8CC2   8   8   TSB $11           ; Merge cached flags into the live byte.
07:8CC4   8   8   LDX $02
07:8CC6   8   8   JSR ($8D1C,X)     ; Dispatch waiting, acquisition, carry or release by even offset.
07:8CC9   8   8   JSL $00D813       ; The phase may return byte or word indices. The camera helper uses no index register and forces word A before checking the previous origin.
07:8CCD   8   8   BCC $07:8CD9      ; An in-range claw continues to the pose and weapon path.
07:8CCF   8   8   LDA #$04
07:8CD1   8   8   STA $02           ; Select the immediate teardown substate.
07:8CD3   8   8   LDA #$FF
07:8CD5   8   8   STA $3B           ; Publish negative termination reason $FF locally.
07:8CD7   8   8   BRA $07:8D15      ; Skip the new pose and weapon check.
```

### 07:8CD9

Onscreen motion precedes a second grip test and the weapon result.

```asm
; Source    M   X   Instruction       Interpretation
07:8CD9   8   8   JSR $8EF1         ; Recompute the pose from the predecessor. The pose helper saves status and selects its own index widths.
07:8CDC   8   8   LDA $0F
07:8CDE   8   8   BMI $07:8CE4      ; Skip the animation step on the terminal marker.
07:8CE0   8   8   JSL $08C673
07:8CE4   8   8   SEP #$20
07:8CE6   8   8   JSR $8F38         ; Test overlap after committing the position.
07:8CE9   8   8   JSL $08D79A       ; Query the weapon contact path. Its final result exits restore byte indices.
07:8CED   8   8   BEQ $07:8D07      ; A zero result continues without retirement.
07:8CEF   8   8   BPL $07:8CF9      ; Positive results use the ordinary hit side path.
07:8CF1   8   8   LDA #$01
07:8CF3   8   8   STA $3B           ; Store reason one on a negative result.
07:8CF5   8   8   STZ $02           ; Use the countdown teardown entry.
07:8CF7   8   8   BRA $07:8D15      ; Commit teardown for the next visit.
```

### 07:8D15

Defer both teardown routes to the next claw dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:8D15   8   8   SEP #$20
07:8D17   8   8   LDA #$04
07:8D19   8   8   STA $01           ; Set main state four, retaining the reason and chosen phase.
07:8D1B   8   8   RTL
```

### 00:D813

Test the claw against the expanded camera rectangle.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20          ; Force word A for wrapped differences.
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract the camera left from integer X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Bias by 64.
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Carry set rejects X outside the half-open interval from minus 64 to 320.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract camera top from integer Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; The same bias gives the Y interval from minus 64 to 288.
00:D831  16   8   SEP #$20          ; Restore byte A while keeping the comparison carry.
00:D833   8   8   RTL
```

### 07:8D24

Start tracking only after the centering and arming gates.

```asm
; Source    M   X   Instruction       Interpretation
07:8D24   8   8   LDA $0F
07:8D26   8   8   BPL $07:8D2E      ; A nonterminal marker skips the pose reset.
07:8D28   8   8   LDA #$00
07:8D2A   8   8   JSL $08C690
07:8D2E   8   8   LDA $7FCD64
07:8D32   8   8   BEQ $07:8D50      ; Disarmed claws wait.
07:8D34   8   8   LDA $35
07:8D36   8   8   CMP #$20
07:8D38   8   8   BNE $07:8D50      ; A nonvertical angle takes the timer path.
07:8D3A   8   8   JSR $8E7D         ; Search the player first and then other eligible slots.
```

### 07:8D3D

Request tracking after a successful search.

```asm
; Source    M   X   Instruction       Interpretation
07:8D3D   8  16   BNE $07:8D50      ; The successful branch has word indices. A miss can also return byte Y for an empty enemy list. Z clear takes the timer path.
07:8D3F   8  16   LDA #$01
07:8D41   8  16   JSL $08C690
07:8D45   8  16   LDA #$04
07:8D47   8  16   STA $7FCD63       ; Set shared steering to the target phase.
07:8D4B   8  16   LDA #$02
07:8D4D   8  16   STA $02           ; Select claw tracking for its next update.
07:8D4F   8  16   RTS
```

### 07:8D69

Re-evaluate the candidate while tracking.

```asm
; Source    M   X   Instruction       Interpretation
07:8D69   8   8   SEP #$30          ; Force byte widths before repeating selection.
07:8D6B   8   8   JSR $8E7D         ; Selection can replace the previous slot address.
```

### 07:8D6E

Keep tracking or return to center after rechecking candidates.

```asm
; Source    M   X   Instruction       Interpretation
07:8D6E   8  16   BEQ $07:8D81      ; Z set identifies a qualifying candidate with word X. The empty-list miss can return with byte indices. Neither branch indexes before another width selection.
07:8D70   8  16   LDA #$00
07:8D72   8  16   JSL $08C690
07:8D76   8  16   LDA #$00
07:8D78   8  16   STA $02           ; Return to waiting if no candidate remains.
07:8D7A   8  16   LDA #$02
07:8D7C   8  16   STA $7FCD63       ; Request recentering.
07:8D80   8  16   RTS
```

### 07:8E7D

Prefer the player before any other candidate.

```asm
; Source    M   X   Instruction       Interpretation
07:8E7D   8   8   REP #$30
07:8E7F  16  16   LDX #$09D8        ; Select the player slot at $09D8.
07:8E82  16  16   JSR $8EB6         ; Test the two integer deltas.
```

### 07:8E85

Use the explicit Z result from the player test.

```asm
; Source    M   X   Instruction       Interpretation
07:8E85   8  16   BEQ $07:8EB3      ; The range helper returns byte A and word indices. A match bypasses all other candidates.
```

### 07:8E87

Search other targets from highest slot address to lowest.

```asm
; Source    M   X   Instruction       Interpretation
07:8E87   8  16   SEP #$30          ; Restore byte widths after the player miss.
07:8E89   8   8   LDA #$13
07:8E8B   8   8   STA $0A           ; Temporarily use $13 as the enemy search key.
07:8E8D   8   8   JSL $08DE15       ; Build the ascending list of matching other enemies.
07:8E91   8   8   LDA #$07
07:8E93   8   8   STA $0A           ; Restore the claw ID.
07:8E95   8   8   CPY #$00
07:8E97   8   8   BEQ $07:8EAE      ; An empty list signals failure.
07:8E99   8   8   REP #$30
07:8E9B  16  16   TYA
07:8E9C  16  16   AND #$00FF        ; Zero-extend the returned list length.
07:8E9F  16  16   DEC A             ; Subtract two bytes to address the last pointer.
07:8EA0  16  16   DEC A
07:8EA1  16  16   TAY
07:8EA2  16  16   LDX $0000,Y       ; Load the candidate slot from the word list.
07:8EA5  16  16   JSR $8EB6         ; Repeat the strict two-axis test.
```

### 07:8EA8

Inspect the range result for each enemy.

```asm
; Source    M   X   Instruction       Interpretation
07:8EA8   8  16   BEQ $07:8EB3      ; A match stops the descending scan. Failure leaves Y wide for the two decrements.
07:8EAA   8  16   DEY
07:8EAB   8  16   DEY
07:8EAC   8  16   BPL $07:8EA2      ; Continue backward by two until Y becomes negative.
```

### 07:8EAE

Report no qualifying target.

```asm
; Source    M   X   Instruction       Interpretation
07:8EAE   8   8   REP #$02          ; Explicitly clear Z. An empty list enters with byte Y and a drained list with word Y. No index-dependent operation follows here.
07:8EB0   8   8   SEP #$20
07:8EB2   8   8   RTS
```

### 07:8EB3

Report a selected target.

```asm
; Source    M   X   Instruction       Interpretation
07:8EB3   8  16   SEP #$22          ; Set M and Z while leaving word indices intact.
07:8EB5   8  16   RTS
```

### 07:8EB6

Check strict magnitude limits and save the candidate pointer.

```asm
; Source    M   X   Instruction       Interpretation
07:8EB6  16  16   REP #$30          ; Normalize both widths for integer position subtraction.
07:8EB8  16  16   LDA $05
07:8EBA  16  16   SEC
07:8EBB  16  16   SBC $0005,X       ; Subtract candidate X from claw X.
07:8EBE  16  16   BPL $07:8EC4      ; Nonnegative values skip the two-step negation.
07:8EC0  16  16   EOR #$FFFF
07:8EC3  16  16   INC A
07:8EC4  16  16   CMP #$0030
07:8EC7  16  16   BCS $07:8EE2      ; Reject absolute X differences of 48 or more.
07:8EC9  16  16   LDA $08
07:8ECB  16  16   SEC
07:8ECC  16  16   SBC $0008,X       ; Subtract candidate Y from claw Y.
07:8ECF  16  16   BPL $07:8ED5      ; Nonnegative values already have their magnitude.
07:8ED1  16  16   EOR #$FFFF
07:8ED4  16  16   INC A
07:8ED5  16  16   CMP #$0030
07:8ED8  16  16   BCS $07:8EE2      ; Reject absolute Y differences of 48 or more.
07:8EDA  16  16   TXA
07:8EDB  16  16   STA $7FCD6A       ; Record the selected slot address in shared WRAM.
07:8EDF  16  16   SEP #$22          ; Return with byte A and Z set.
07:8EE1   8  16   RTS
```

### 07:8EE2

Clear stale target bytes on every failed candidate.

```asm
; Source    M   X   Instruction       Interpretation
07:8EE2  16  16   SEP #$20
07:8EE4   8  16   LDA #$00
07:8EE6   8  16   STA $7FCD6A       ; Clear the low pointer byte.
07:8EEA   8  16   STA $7FCD6B       ; Clear the high pointer byte.
07:8EEE   8  16   REP #$02          ; Explicitly signal failure by clearing Z.
07:8EF0   8  16   RTS
```

### 07:8E35

Dispatch claw teardown.

```asm
; Source    M   X   Instruction       Interpretation
07:8E35   8   8   LDX $02           ; Read the teardown phase selected by the exit cause.
07:8E37   8   8   JMP ($8E3A,X)     ; Offsets zero, two and four select setup, countdown and direct relay.
```

### 07:8E40

Start and immediately tick the claw delay.

```asm
; Source    M   X   Instruction       Interpretation
07:8E40   8   8   JSL $08E0F0       ; Request the common effect before the delay.
07:8E44   8   8   LDA #$23
07:8E46   8   8   JSL $00851E
07:8E4A   8   8   LDA #$0A
07:8E4C   8   8   STA $39           ; Store ten in the reused claw timer.
07:8E4E   8   8   LDA #$02
07:8E50   8   8   STA $02           ; Select the countdown entry on subsequent visits.
07:8E52   8   8   DEC $39           ; Fall through on setup, reducing ten to nine immediately.
07:8E54   8   8   BEQ $07:8E57      ; Relay on the visit that decrements to zero.
07:8E56   8   8   RTL
```

### 07:8E57

Relay the reason to the last link before clearing the claw.

```asm
; Source    M   X   Instruction       Interpretation
07:8E57   8   8   SEP #$20
07:8E59   8   8   REP #$10
07:8E5B   8  16   LDX $33           ; Load the predecessor address from claw +$33.
07:8E5D   8  16   LDA $3B           ; Read the saved termination reason.
07:8E5F   8  16   STA $001D,X       ; Write it to predecessor +$1D.
07:8E62   8  16   SEP #$10
07:8E64   8   8   JML $00DB5C       ; Retire this slot without following a placement link.
```

### 01:E728

Dispatch an independently allocated link.

```asm
; Source    M   X   Instruction       Interpretation
01:E728   8   8   LDX $01           ; Read the effect main state byte.
01:E72A   8   8   JMP ($E72D,X)     ; Jump through three words for setup, motion or teardown.
```

### 01:E733

Initialize link timing and clear its relay byte.

```asm
; Source    M   X   Instruction       Interpretation
01:E733   8   8   LDA #$04
01:E735   8   8   STA $12
01:E737   8   8   LDA #$20
01:E739   8   8   STA $1E           ; Start at angle 32.
01:E73B   8   8   LDA #$03
01:E73D   8   8   STA $16
01:E73F   8   8   LDA #$03
01:E741   8   8   CLC
01:E742   8   8   ADC $0B           ; Add one-based ordinal to the initial delay of three.
01:E744   8   8   STA $1F           ; Initial waits are four through eight in a freshly built chain.
01:E746   8   8   STZ $1D           ; No pending termination on initialization.
01:E748   8   8   LDA #$05
01:E74A   8   8   JSL $08C690
01:E74E   8   8   LDA #$02
01:E750   8   8   STA $01           ; Switch to active state two.
01:E752   8   8   RTL
```

### 01:E753

The hold gate precedes the link termination check.

```asm
; Source    M   X   Instruction       Interpretation
01:E753   8   8   LDA $7FCD69
01:E757   8   8   BNE $01:E787      ; A nonzero shared hold bypasses both termination and steering.
01:E759   8   8   LDA $1D
01:E75B   8   8   BNE $01:E78B      ; A termination byte redirects the link before its motion timer changes.
01:E75D   8   8   DEC $1F           ; Decrement the steering timer.
01:E75F   8   8   BNE $01:E777      ; A nonzero timer still allows position recomputation.
01:E761   8   8   LDA #$03
01:E763   8   8   STA $1F           ; Reload three on expiration.
01:E765   8   8   LDX $1C           ; Load twice the one-based ordinal.
01:E767   8   8   LDA $1E
01:E769   8   8   CMP $7FCD51,X     ; Compare against the high byte at $7F:CD51 plus the index. Ordinal five reads $7F:CD5B.
01:E76D   8   8   BEQ $01:E775      ; Equality keeps the angle.
01:E76F   8   8   BPL $01:E774      ; A positive difference selects a decrease.
01:E771   8   8   INC A             ; Otherwise increase one step.
01:E772   8   8   BRA $01:E775      ; Commit the new angle.
```

### 01:E787

Keep the visibility update during a shared hold.

```asm
; Source    M   X   Instruction       Interpretation
01:E787   8   8   JML $00D859       ; Tail-call the ordinary visibility update.
```

### 01:E78B

Choose the immediate route for a negative termination byte.

```asm
; Source    M   X   Instruction       Interpretation
01:E78B   8   8   LDA $1D
01:E78D   8   8   BPL $01:E795      ; A nonnegative reason takes the delayed path.
01:E78F   8   8   LDA #$04
01:E791   8   8   STA $02           ; Select relay offset four.
01:E793   8   8   BRA $01:E797      ; Join the state change.
```

### 01:E795

Enter link teardown without ticking it yet.

```asm
; Source    M   X   Instruction       Interpretation
01:E795   8   8   STZ $02           ; For a positive reason select countdown setup at offset zero.
01:E797   8   8   LDA #$04
01:E799   8   8   STA $01           ; Set main state four and return.
01:E79B   8   8   RTL
```

### 01:E79C

Dispatch link teardown.

```asm
; Source    M   X   Instruction       Interpretation
01:E79C   8   8   SEP #$30          ; Normalize byte widths.
01:E79E   8   8   LDX $02
01:E7A0   8   8   JMP ($E7A3,X)     ; Use the phase offset for setup, countdown or relay.
```

### 01:E7A9

Initialize and immediately decrement the per-link delay.

```asm
; Source    M   X   Instruction       Interpretation
01:E7A9   8   8   JSL $08E0F0       ; Request the common effect.
01:E7AD   8   8   LDA #$23
01:E7AF   8   8   JSL $00851E
01:E7B3   8   8   LDA #$0A
01:E7B5   8   8   STA $1F           ; Replace the steering timer with ten.
01:E7B7   8   8   LDA #$02
01:E7B9   8   8   STA $02           ; Select countdown offset two.
01:E7BB   8   8   DEC $1F           ; The setup visit also executes the first decrement.
01:E7BD   8   8   BEQ $01:E7C0      ; Relay at zero, otherwise return.
01:E7BF   8   8   RTL
```

### 01:E7C0

Propagate the reason one predecessor toward the anchor.

```asm
; Source    M   X   Instruction       Interpretation
01:E7C0   8   8   SEP #$20
01:E7C2   8   8   REP #$10
01:E7C4   8  16   LDX $1A           ; Read the predecessor address as a word.
01:E7C6   8  16   LDA $1D           ; Preserve the incoming reason byte unchanged.
01:E7C8   8  16   STA $001D,X       ; Write to predecessor +$1D, including the anchor for the first link.
01:E7CB   8  16   JML $00DB5C       ; Retire this link only after the write.
```

### 07:8D50

Use the idle timer before arming.

```asm
; Source    M   X   Instruction       Interpretation
07:8D50   8   8   DEC $39           ; A failed search can leave different index widths. This timer code uses only byte A before a return or a width-independent jump.
07:8D52   8   8   BEQ $07:8D55      ; Reload only at zero.
07:8D54   8   8   RTS
```

### 07:8D55

Check the vertical angle.

```asm
; Source    M   X   Instruction       Interpretation
07:8D55   8   8   LDA #$03
07:8D57   8   8   STA $39           ; Restore the three-visit countdown.
07:8D59   8   8   LDA $35
07:8D5B   8   8   CMP #$20
07:8D5D   8   8   BEQ $07:8D62      ; Exact angle 32 allows arming.
07:8D5F   8   8   JMP $8E68         ; Any other angle takes a steering step.
```

### 07:8D62

Publish the arming byte.

```asm
; Source    M   X   Instruction       Interpretation
07:8D62   8   8   LDA #$01
07:8D64   8   8   STA $7FCD64       ; The next waiting visit can search for a candidate.
07:8D68   8   8   RTS
```

### 07:8D81

Separate range selection from contact.

```asm
; Source    M   X   Instruction       Interpretation
07:8D81   8  16   JSR $8F38         ; Test actual overlap with the chosen slot.
07:8D84   8  16   LDA $7FCD6C
07:8D88   8  16   BNE $07:8D8D      ; Only a set grip latch begins the hold.
07:8D8A   8  16   JMP $8E68         ; Otherwise take a steering step.
```

### 07:8D8D

Enter the hold and switch steering to the destination.

```asm
; Source    M   X   Instruction       Interpretation
07:8D8D   8  16   LDA #$73
07:8D8F   8  16   JSL $00851E
07:8D93   8  16   LDA #$02
07:8D95   8  16   JSL $08C690       ; Select the held pose.
07:8D99   8  16   LDA #$32
07:8D9B   8  16   STA $7FCD69       ; Set the shared hold to fifty.
07:8D9F   8  16   LDA #$06
07:8DA1   8  16   STA $7FCD63       ; Select the drop coordinate for steering.
07:8DA5   8  16   LDA #$04
07:8DA7   8  16   STA $02           ; Advance to carry.
07:8DA9   8  16   RTS
```

### 07:8F38

Apply the contact gate to either a player or a selected enemy.

```asm
; Source    M   X   Instruction       Interpretation
07:8F38   8  16   PHP               ; Preserve caller status.
07:8F39   8  16   SEP #$30
07:8F3B   8   8   LDA $7FCD64
07:8F3F   8   8   BEQ $07:8F83      ; Skip an unarmed claw.
07:8F41   8   8   LDA $7FCD6C
07:8F45   8   8   BNE $07:8F83      ; Skip a previously latched grip.
07:8F47   8   8   REP #$30
07:8F49  16  16   LDA $7FCD6A
07:8F4D  16  16   BEQ $07:8F83      ; Reject a null candidate pointer.
07:8F4F  16  16   TAX
07:8F50  16  16   JSL $08D865       ; Compare the actual descriptors with X at the selected slot.
```

### 07:8F54

Interpret the descriptor comparison and apply the player-only veto.

```asm
; Source    M   X   Instruction       Interpretation
07:8F54   8  16   BCC $07:8F83      ; A completed comparison returns byte A. A null descriptor can leave word A and clear carry. Both miss paths jump to PLP.
07:8F56   8  16   REP #$20
07:8F58  16  16   LDA $7FCD6A
07:8F5C  16  16   CMP #$09D8        ; Distinguish player slot $09D8.
07:8F5F  16  16   SEP #$20
07:8F61   8  16   BNE $07:8F68      ; An enemy target skips the additional player check.
07:8F63   8  16   LDA $0A62
07:8F66   8  16   BNE $07:8F83      ; A nonzero player byte at $0A62 vetoes this contact.
07:8F68   8  16   LDA #$00
07:8F6A   8  16   STA $7FCD64       ; Disarm after acceptance.
07:8F6E   8  16   LDA #$01
07:8F70   8  16   STA $7FCD6C       ; Set the shared grip latch.
07:8F74   8  16   REP #$30
07:8F76  16  16   LDA $7FCD6A
07:8F7A  16  16   CMP #$09D8
07:8F7D  16  16   BNE $07:8F83      ; An enemy target skips the player-specific capture call.
07:8F7F  16  16   JSL $08DBAC       ; Enter player capture only for $09D8.
07:8F83  16  16   PLP               ; Restore the incoming status on every branch.
```

### 07:8F84

Return from contact evaluation.

```asm
; Source    M   X   Instruction       Interpretation
07:8F84   8  16   RTS               ; Width-independent return after status restoration.
```

### 07:8F85

Pin either kind of selected target to the claw.

```asm
; Source    M   X   Instruction       Interpretation
07:8F85   8  16   PHP
07:8F86   8  16   REP #$30          ; Switch to word A and indices.
07:8F88  16  16   LDA $7FCD6A
07:8F8C  16  16   BEQ $07:8FA6      ; A null address bypasses all writes.
07:8F8E  16  16   TAX
07:8F8F  16  16   LDA #$0000
07:8F92  16  16   STA $001A,X       ; Clear both bytes of horizontal velocity.
07:8F95  16  16   STA $001C,X       ; Clear both bytes of vertical velocity.
07:8F98  16  16   LDA $05
07:8F9A  16  16   STA $0005,X       ; Copy the claw integer X.
07:8F9D  16  16   LDA $08
07:8F9F  16  16   CLC
07:8FA0  16  16   ADC #$0008        ; Add eight pixels to the stored claw Y.
07:8FA3  16  16   STA $0008,X       ; Apply that integer Y to the selected target.
07:8FA6  16  16   PLP               ; Restore incoming status.
```

### 07:8FA7

Return after positioning the target.

```asm
; Source    M   X   Instruction       Interpretation
07:8FA7   8  16   RTS               ; Both carry and release can use the same positioning helper.
```

### 07:8DAA

While the hold is active, pin the target and return.

```asm
; Source    M   X   Instruction       Interpretation
07:8DAA   8   8   SEP #$20
07:8DAC   8   8   REP #$10
07:8DAE   8  16   LDA $7FCD69       ; Read the shared hold count.
07:8DB2   8  16   BEQ $07:8DB8      ; Zero allows the release-distance test.
07:8DB4   8  16   JSR $8F85         ; Pin either selected slot through the shared pointer.
07:8DB7   8  16   RTS
```

### 07:8DB8

After the hold, test the stored claw X before steering.

```asm
; Source    M   X   Instruction       Interpretation
07:8DB8   8  16   REP #$20
07:8DBA  16  16   LDA $05
07:8DBC  16  16   SEC
07:8DBD  16  16   SBC $7FCD65       ; Subtract the shared destination X from the claw X.
07:8DC1  16  16   BPL $07:8DC7      ; Skip the magnitude conversion for a nonnegative result.
07:8DC3  16  16   EOR #$FFFF
07:8DC6  16  16   INC A
07:8DC7  16  16   CMP #$0018
07:8DCA  16  16   BCC $07:8DD4      ; Only a distance strictly below 24 queues release.
07:8DCC  16  16   JSR $8F85         ; Continue pinning the target otherwise.
07:8DCF  16  16   SEP #$20
07:8DD1   8  16   JMP $8E68         ; Turn after the target write.
```

### 07:8DD4

Queue release without another target placement on this branch.

```asm
; Source    M   X   Instruction       Interpretation
07:8DD4  16  16   SEP #$20
07:8DD6   8  16   LDA #$00
07:8DD8   8  16   STA $7FCD6C       ; Clear the latched contact bit.
07:8DDC   8  16   LDA #$06
07:8DDE   8  16   STA $02           ; Select release for the next admitted claw update.
07:8DE0   8  16   RTS
```

### 07:8DE1

Apply the final target position before the player-specific release.

```asm
; Source    M   X   Instruction       Interpretation
07:8DE1   8   8   SEP #$20
07:8DE3   8   8   REP #$10
07:8DE5   8  16   JSR $8F85         ; Position the current target once more.
07:8DE8   8  16   JSR $8E68         ; Advance the claw angle.
07:8DEB   8  16   REP #$20
07:8DED  16  16   LDA $7FCD6A
07:8DF1  16  16   CMP #$09D8
07:8DF4  16  16   BNE $07:8E15      ; A nonplayer target skips both player release branches.
07:8DF6  16  16   SEP #$20
07:8DF8   8  16   LDA $0B
07:8DFA   8  16   BNE $07:8E0C      ; A nonzero claw subtype uses a different player response.
07:8DFC   8  16   REP #$20
07:8DFE  16  16   STZ $09F2         ; Zero player horizontal velocity.
07:8E01  16  16   STZ $09F4         ; Zero player vertical velocity.
07:8E04  16  16   SEP #$20
07:8E06   8  16   JSL $08DC3C       ; Run player release for the spawned subtype.
07:8E0A   8  16   BRA $07:8E15      ; Join common cleanup.
```

### 07:8E0C

Handle the nonzero subtype player response.

```asm
; Source    M   X   Instruction       Interpretation
07:8E0C   8  16   LDA #$04
07:8E0E   8  16   STA $09FE         ; Store four in player +$26.
07:8E11   8  16   JSL $08DBE4       ; Run the alternate player response.
```

### 07:8E15

Finish release for player and nonplayer targets.

```asm
; Source    M   X   Instruction       Interpretation
07:8E15   8  16   REP #$20
07:8E17  16  16   LDA #$0000
07:8E1A  16  16   STA $7FCD6A       ; Clear the two-byte shared slot pointer.
07:8E1E  16  16   SEP #$20
07:8E20   8  16   LDA #$01
07:8E22   8  16   JSL $08C690       ; Select the release pose.
07:8E26   8  16   LDA #$03
07:8E28   8  16   STA $39           ; Reset the three-visit claw timer.
07:8E2A   8  16   LDA #$02
07:8E2C   8  16   STA $7FCD63       ; Resume centering commands.
07:8E30   8  16   LDA #$00
07:8E32   8  16   STA $02           ; Return to waiting.
07:8E34   8  16   RTS
```

## Sources

- `docs/enemies/native/review/X2-MechaArm.md`
- `XSharp.Enemies.X2/Enemies/Functional/MechaArm.cs`
- `XSharp.Tests/X2MechaArmReviewTests.cs`
- `docs/levels/native-spatial-triggers.md`

## Open questions

- MechaArm.OnSpawn starts with a complete single-entity chain and UpdateController chooses only the player. Native code allocates independent records and shares command and hold bytes across the actor group. OnDeath releases the player directly. The tests cover managed capture and removal without proving native allocation order, alternative targets or the staged teardown.
- No live capture here establishes simultaneous anchors, the presence of a dynamically created $13, or a full enemy pool at claw creation. The claw allocation call has no success branch before the indexed stores. The link allocation path checks failure explicitly. The review does not assume that either pool actually fills during play.
- The camera test uses the previous stored claw position before its pose update. Carry state, property changes during player restoration and whether normal weapon contacts reach the delayed teardown for a zero-variant claw require separate runtime evidence.
