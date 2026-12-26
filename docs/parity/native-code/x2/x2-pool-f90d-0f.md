# X2 — Giga Crush admission, deferred weapon $0F and receiver responses

X2 USA. This is a player weapon, with no stage-event family. An initial free-word probe precedes the full-meter check. Accepted selection $12 sets a pending player bit and increments the counter. Player state $58 separately requests ID $0F through a second allocation. Status one keeps the blast dormant until the normal pass resumes. The slot anchors once at camera center and alternates its suppression byte for 120 eligible updates. The aliases are functional. Initialization writes two, response $80 writes four, defeat writes six and a surviving direct hit writes eight. All four select the same handler. The hit scan at $08:D7B6 skips every nonzero weapon suppression byte, whereas XSharp CanDamage requires its low bit set. This is a difference at equal slot states. Zero player health schedules state ten in the ROM, while the managed control ends immediately. The common row one yields 48 damage but the Wheel Gator rows used at $03:B806 yield one, zero or a special response. In the full, airborne and no-body fixture cases, the weapon first appears on step 42, initializes on 153, shows state ten on 273 and is gone on 274. Each has 60 initialized records with suppression zero and 60 with one. Comparing just the counts hides the opposite phase.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current slot direct page | +$00 | 1 | Weapon status. The actual allocation writes one. The restricted pass updates only a status with bit seven set. | `08:A1BC`, `80:D0A8`, `80:D0CA`, `00:DB69` |
| Current slot direct page | +$01 | 1 | Even byte state. Two, four, six and eight all enter the same toggle loop. Weapon responses can write six or eight. | `01:9C7A`, `01:9C8D`, `08:DB13`, `08:DB31`, `01:9CC3` |
| Current slot direct page | +$02 | 2 | Two state bytes cleared on a surviving direct hit and on weapon retirement. | `08:DB16`, `08:DB19`, `00:DB6B` |
| Current slot direct page | +$05 | 2 | Integer X fixed at camera left plus 128 on initialization. Fraction at +$04 is retained. | `01:9C9D`, `80:D0F2` |
| Current slot direct page | +$08 | 2 | Integer Y fixed at camera top plus 112 on initialization. Fraction at +$07 is retained. | `01:9CA6`, `80:D0F6` |
| Current slot direct page | +$0A | 1 | Pool-local weapon ID $0F. Used as the damage table column. | `08:A1C1`, `80:D100`, `08:DAA0` |
| Current slot direct page | +$0E | 1 | Camera flags. Prior high bit cleared before dispatch. The contact scan checks the receiver flag, not this weapon flag. | `80:D0D5`, `80:D0FE` |
| Current slot direct page | +$20 | 2 | Word descriptor address $B7CE consumed through the gameplay data bank. | `01:9CAB`, `08:D7BB` |
| Current slot direct page | +$22 | 4 | Previous whole X and Y. Saved in the normal pass only. | `80:D0F4`, `80:D0F8` |
| Current slot direct page | +$2C | 2 | Additional word cleared by the weapon release routine. | `00:DB6F` |
| Current slot direct page | +$30 | 1 | Suppression byte. Zero admits the common overlap test. One and $0A both skip it. The selector $0F exception bypasses a further increment after direct damage. | `01:9C93`, `01:9CBB`, `01:9CC5`, `08:D7B6`, `08:DB21` |
| Current slot direct page | +$33 | 4 | Contact X and Y words written back after a receiver response. | `08:DB67`, `08:DB6D` |
| Current slot direct page | +$37 | 1 | Remaining active dispatches initialized to 120. Only the nonzero-health route consumes a count. | `01:9C91`, `01:9CBD` |
| Player direct page $09D8 | +$02 | 1 | Player state $58, distinct from weapon ID $0F and selection $12. | `08:C664`, `08:962F` |
| Player direct page $09D8 | +$03 | 1 | Player action phase. Offset $1A allocates the weapon and offset $10 can restore normal scheduling. | `08:C666`, `08:9E21`, `08:9E78`, `08:A142` |
| Player direct page $09D8 | +$27 | 1 | Health at $09FF. Only the low seven bits control attack lifetime. | `01:9CB0`, `01:9CB3` |
| Player direct page $09D8 | +$33 | 2 | Equipped weapon offset. The low byte is checked and the cost path loads a word index. | `08:B6F5`, `08:B88A` |
| Player direct page $09D8 | +$35 | 1 | Active weapon counter $0A0D. Incremented on admission and decremented when the weapon cleanup dispatch runs. | `08:B6EA`, `08:B91D`, `01:9CC8` |
| Player direct page $09D8 | +$4E | 1 | Action radius before release, then a timer loaded with sixty. | `08:9E83`, `08:A118`, `08:A146` |
| Player direct page $09D8 | +$87 | 1 | Bit 5 requests state $58. The player consumes it before changing state. | `08:B915`, `08:C522`, `08:C526` |
| Player direct page $09D8 | +$8B | 1 | Wait counter loaded with thirty and decremented before the allocation phase. | `08:9E68`, `08:9E72` |
| Low WRAM | $1F25 | 1 | Weapon pass selector. A nonzero value restricts updates while the owner runs its action. | `08:9EE1`, `08:A14F`, `80:D0AF` |
| Low WRAM | $1FCA | 2 | Energy for selection $12, with the high two flag bits excluded from the threshold comparison. | `08:B8A0`, `08:B8C6` |
| Low WRAM | $1F30 | 2 | Weapon address selected on the first accepted overlap. | `08:DA9D` |
| Receiver direct page during weapon scan | +$0E | 1 | Receiver must have a nonzero camera result. | `08:D7A8` |
| Receiver direct page during weapon scan | +$27 | 1 | Low seven bits give health. Direct responses set the high hit bit. | `08:D79C`, `08:DB09`, `08:DB28`, `08:DB36` |
| Receiver direct page during weapon scan | +$28 | 1 | Selects a word offset in DB:$F3A4. The resulting row is indexed by the weapon ID. | `08:DAB2`, `08:DAB9` |
| Receiver direct page during weapon scan | +$30 | 1 | A nonzero receiver gate prevents the entire weapon scan. | `08:D7A4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Normal snapshot and dispatch. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Restricted dispatch without snapshot. |
| `80:D0DA` | `59 D8 00` | encoded | `00:D859` | `80:D0D9` | Camera-only handling of a restricted record. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Find space before any cost is committed. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Check the shot class, debit and create a deferred request. |
| `08:B886` | `26 B9` | `08` | `08:B926` | `08:B885` | Use the ordinary result without a selected weapon. |
| `08:9606` | `20 C5` | `08` | `08:C520` | `08:9605` | Consume the deferred request. |
| `08:C52B` | `64 C6` | `08` | `08:C664` | `08:C52A` | Select state $58. |
| `08:9E70` | `C7 A1` | `08` | `08:A1C7` | `08:9E6F` | Issue auxiliary requests. |
| `08:9E7B` | `1F C6` | `08` | `08:C61F` | `08:9E7A` | Run the common player update. |
| `08:9F21` | `B6 A1` | `08` | `08:A1B6` | `08:9F20` | Find a slot for the blast. |
| `08:A161` | `C3 A5 08` | encoded | `08:A5C3` | `08:A160` | Restore the shared state. |
| `08:A184` | `E2 A1` | `08` | `08:A1E2` | `08:A183` | Run the auxiliary pair path. |
| `08:968C` | `21 9E` | `08` | `08:9E21` | `08:9631` | Player state $58 dispatches to the owner phase table in program bank $08. |
| `08:9E26` | `42 9E` | `08` | `08:9E42` | `08:9E23` | Owner phase $00. Initialize the action. |
| `08:9E3E` | `72 9E` | `08` | `08:9E72` | `08:9E23` | Owner phase $18. Run the wait. |
| `08:9E40` | `7D 9E` | `08` | `08:9E7D` | `08:9E23` | Owner phase $1A. Install restrictions and allocate the weapon. |
| `08:9E36` | `0D A1` | `08` | `08:A10D` | `08:9E23` | Owner phase $10. Test whether the normal pass can resume. |
| `08:A1B7` | `02 DB 00` | encoded | `00:DB02` | `08:A1B6` | Search again when creating the actual attack. |
| `01:9C7F` | `8B 9C` | `01` | `01:9C8B` | `01:9C7C` | Program-bank word for byte offset $00. Initialize and anchor. |
| `01:9C81` | `B0 9C` | `01` | `01:9CB0` | `01:9C7C` | Program-bank word for byte offset $02. Normal active state written by initialization. |
| `01:9C83` | `B0 9C` | `01` | `01:9CB0` | `01:9C7C` | Program-bank word for byte offset $04. Alias of the active handler. |
| `01:9C85` | `B0 9C` | `01` | `01:9CB0` | `01:9C7C` | Program-bank word for byte offset $06. Alias of the active handler. |
| `01:9C87` | `B0 9C` | `01` | `01:9CB0` | `01:9C7C` | Program-bank word for byte offset $08. Alias of the active handler. |
| `01:9C89` | `C8 9C` | `01` | `01:9CC8` | `01:9C7C` | Program-bank word for byte offset $0A. Perform delayed cleanup. |
| `01:9CCC` | `67 DB 00` | encoded | `00:DB67` | `01:9CCB` | Clear the weapon and return long. |
| `01:9CA9` | `CE B7` | `06` | `06:B7CE` | `01:9CA8` | Immediate descriptor word for +$20. Assuming the normal $06 data bank, the two signed offsets are zero and both half extents are 127. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Probe the receiver and weapon descriptors. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Resolve the damage route for the first overlapping weapon. |
| `08:DB5E` | `91 E1 08` | encoded | `08:E191` | `08:DB5D` | Compute contact coordinates after saving the weapon address. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Response $80 uses the special handler at offset zero. |
| `03:B807` | `9A D7 08` | encoded | `08:D79A` | `03:B806` | Wheel Gator invokes the common weapon scan. |
| `80:F92B` | `A4 F9` | `80` | `80:F9A4` | `80:D104` | Two-byte entry for selector $0F at $F90D plus twice the ID. The target is in program bank $80. |
| `80:F9A5` | `7A 9C 01` | encoded | `01:9C7A` | `80:F9A4` | The bridge uses a 24-bit program address. The local RTS consumes the caller return after the handler returns long. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Iterate the normal player weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20          ; Set word A to install direct page.
80:D0A2  16   8   LDA #$10D8        ; Start at the first weapon record.
80:D0A5  16   8   TCD
80:D0A6  16   8   SEP #$30          ; Every iteration enters the occupancy test with byte A and indexes.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Skip zero status.
80:D0AC   8   8   JSR $D0F0         ; Save the prior coordinates and dispatch the local ID.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A newly set mode flag changes which stride path runs.
80:D0B4   8   8   REP #$21          ; Clear carry and set word A.
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Add one $40-byte record to direct page.
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; Stop at $1318, exclusive. There are nine records.
80:D0BF  16   8   SEP #$30          ; Restore byte widths on exit.
80:D0C1   8   8   RTS
```

### 80:D0C2

Apply the restricted weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8        ; Use the same base and stride.
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30          ; Set both widths to byte mode before loading status.
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD      ; Skip empty records.
80:D0CE   8   8   BPL $80:D0D5      ; Only status bit 7 set permits the restricted controller update.
80:D0D0   8   8   JSR $D0FA         ; Enter the common dispatch without the prior-position snapshot.
80:D0D3   8   8   BRA $80:D0DD      ; Skip the camera-only path after a dispatch.
```

### 80:D0D5

Test camera eligibility and advance the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; A clear high bit in the previous camera result skips camera processing.
80:D0D9   8   8   JSL $00D859       ; Process only the camera if that bit was set.
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; A cleared global mode rejoins the normal stride path.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040        ; Advance by $40.
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7      ; Keep iterating below $1318.
80:D0ED  16   8   SEP #$30          ; Return in M8/X8.
80:D0EF   8   8   RTS
```

### 80:D0F0

Snapshot whole weapon coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20          ; Use word A and byte indexes.
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Copy integer X to the prior X field.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Copy integer Y before the controller runs.
```

### 80:D0FA

Dispatch the pool-local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D0FA  16   8   SEP #$20          ; Normal path enters with word A, restricted path with byte A. Both have X8 and continue in M8/X8.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear the high camera flag before dispatch.
80:D100   8   8   LDA $0A           ; Load the byte weapon ID.
80:D102   8   8   ASL A             ; Double for the program-bank word table.
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; ID $0F uses the word at $80:F92B. The jump preserves the earlier short call return.
```

### 80:F9A4

Enter the Giga Crush weapon controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F9A4   8   8   JSL $019C7A       ; The three-byte operand selects $01:9C7A on this X2 revision.
80:F9A8   8   8   RTS               ; Return to the appropriate pool loop after the long call.
```

### 08:B6E2

Cancel a blocked request before allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E2   8   8   SEP #$10          ; Normalize X and Y to byte mode.
08:B6E4   8   8   STZ $59           ; Clear the shot request byte and return.
08:B6E6   8   8   RTS
```

### 08:B6E7

Gate shooting before probing the weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000
08:B6EA   8   8   LDA $35           ; Check player weapon count against the limit.
08:B6EC   8   8   CMP $67
08:B6EE   8   8   BCS $08:B6E2      ; Reject equality or a larger count.
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2      ; A nonzero global request gate blocks another shot.
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711      ; The unselected route bypasses the equipment checks.
08:B6F9   8   8   LDA $A5
08:B6FB   8   8   BIT #$04
08:B6FD   8   8   BNE $08:B6E2      ; For an equipped weapon, bit 2 of +$A5 can reject it.
08:B6FF   8   8   LDA $33
08:B701   8   8   CMP #$02
08:B703   8   8   BEQ $08:B711
08:B705   8   8   CMP #$06
08:B707   8   8   BEQ $08:B711
08:B709   8   8   CMP #$0C
08:B70B   8   8   BEQ $08:B711      ; Only selections $02, $06 and $0C bypass the last byte test here.
08:B70D   8   8   LDA $7D
08:B70F   8   8   BNE $08:B6E2      ; Selection $12 requires +$7D clear.
08:B711   8   8   JSL $00DB02       ; Test for a free weapon word before spending. The allocator returns M8/X16.
```

### 08:B715

Distinguish generic spawning from a player-state request.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; No free word skips the ammo helper.
08:B717   8  16   JSR $B837         ; The helper can set a pending player-state bit even when it returns zero.
08:B71A   8  16   BEQ $08:B795      ; The accepted $20 sentinel and a rejection both skip generic weapon initialization.
```

### 08:B795

End the generic firing path.

```asm
; Source    M   X   Instruction       Interpretation
08:B795   8  16   SEP #$10          ; Restore byte indexes on an exhausted pool or helper return zero.
08:B797   8   8   STZ $59           ; Clear the outgoing shot request. The separate pending bit survives.
08:B799   8   8   RTS
```

### 08:B837

Check additional restrictions on the shot class.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856      ; Classes zero and one skip the extra gate.
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856
08:B847   8  16   CMP #$0E
08:B849   8  16   BEQ $08:B856      ; Selections zero, four and $0E bypass the remaining tests.
08:B84B   8  16   LDA $35
08:B84D   8  16   BNE $08:B853      ; For other charged requests, reject a nonzero active count.
08:B84F   8  16   LDA $7D
08:B851   8  16   BEQ $08:B856      ; Admit the request when +$7D is also zero.
08:B853   8  16   LDA #$00          ; Return zero without debiting the meter.
08:B855   8  16   RTS
```

### 08:B856

Prepare the free candidate and select the ammo path.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862      ; Only selection two tests the extra +$AA limit.
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853
08:B862   8  16   TXY               ; Keep the candidate address in word Y.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X
08:B86A   8  16   STA $000A,Y       ; Write a provisional ID without setting the occupancy word.
08:B86D   8  16   BNE $08:B87C
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y       ; An alternate provisional ID is possible for a zero selector.
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y       ; Clear the candidate priority byte.
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Equipped weapons proceed to the cost table.
08:B885   8  16   JMP $B926         ; Skip the debit for selection zero.
```

### 08:B888

Require full energy for selection $12.

```asm
; Source    M   X   Instruction       Interpretation
08:B888   8  16   REP #$20
08:B88A  16  16   LDX $33           ; The index is a word read from +$33. The selected path uses $0012.
08:B88C  16  16   LDA $AF28,X       ; The ordinary debit at DB:$AF28 plus $12 is $3800.
08:B88F  16  16   STA $0002
08:B892  16  16   LDA $1FD0
08:B895  16  16   AND #$0005
08:B898  16  16   CMP #$0005
08:B89B  16  16   BNE $08:B8A0      ; Both equipment bits in mask five are needed to halve the first debit.
08:B89D  16  16   LSR $0002         ; Halving $3800 gives the full normal capacity $1C00.
08:B8A0  16  16   LDA $1FB8,X
08:B8A3  16  16   BIT #$3F00
08:B8A6  16  16   BEQ $08:B8B8      ; Skip a meter without whole units.
08:B8A8  16  16   AND #$3FFF        ; Strip the two high flags.
08:B8AB  16  16   CPX #$0012        ; Only selection $12 applies the extra threshold.
08:B8AE  16  16   BNE $08:B8BA
08:B8B0  16  16   CMP #$1C00
08:B8B3  16  16   BCS $08:B8BA      ; Accept a masked value at or above $1C00.
08:B8B5  16  16   LDA #$0000
08:B8B8  16  16   BRA $08:B92D      ; Return through the byte-width exit on failure.
```

### 08:B8BA

Debit the meter before requesting the special state.

```asm
; Source    M   X   Instruction       Interpretation
08:B8BA  16  16   SEC
08:B8BB  16  16   SBC $0002         ; Subtract the first cost.
08:B8BE  16  16   BPL $08:B8C3
08:B8C0  16  16   LDA #$0000        ; Clamp a negative result to zero.
08:B8C3  16  16   ORA #$C000
08:B8C6  16  16   STA $1FB8,X       ; Store the remainder with both high flags set.
08:B8C9  16  16   STZ $0004         ; Default to the first selector list.
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; Only charge class four uses the second cost and selector list.
08:B8D6  16  16   LDA $AF3E,X       ; At index $12 this second cost is zero.
08:B8D9  16  16   STA $0002
08:B8DC  16  16   LDA $1FD0
08:B8DF  16  16   BIT #$0001
08:B8E2  16  16   BEQ $08:B8E7
08:B8E4  16  16   LSR $0002
08:B8E7  16  16   LDA $1FB8,X
08:B8EA  16  16   AND #$3FFF
08:B8ED  16  16   SEC
08:B8EE  16  16   SBC $0002
08:B8F1  16  16   BPL $08:B8F6
08:B8F3  16  16   LDA #$0000
08:B8F6  16  16   ORA #$C000
08:B8F9  16  16   STA $1FB8,X       ; Commit the extra debit.
08:B8FC  16  16   LDA #$000B
08:B8FF  16  16   STA $0004         ; Offset the selector list by eleven bytes.
```

### 08:B902

Turn selector code $20 into a pending player action.

```asm
; Source    M   X   Instruction       Interpretation
08:B902  16  16   SEP #$20
08:B904   8  16   LDA $33
08:B906   8  16   LSR A             ; Halve selection $12 to nine.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004         ; Add zero or eleven.
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; With data bank $06 both $AF6A and $AF75 contain $20.
08:B90F   8  16   BMI $08:B92D
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; A different nonnegative result takes the ordinary weapon path.
08:B915   8  16   TSB $87           ; Set bit 5 of player +$87.
08:B917   8  16   INC $1F1D         ; Increment the shared lock byte twice.
08:B91A   8  16   INC $1F1D
08:B91D   8  16   INC $35           ; Increment player +$35 before actual creation of weapon $0F.
08:B91F   8  16   LDA #$00
08:B921   8  16   BRA $08:B92D      ; Return zero to prevent an immediate generic spawn.
```

### 08:B923

Restore the ordinary shot result or return the special zero.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Ordinary selectors write the candidate ID here. The pending $20 path skips this instruction.
08:B926   8  16   STZ $0012,X
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; Restore X from the candidate address on the generic path.
08:B92D   8  16   SEP #$20          ; The energy rejection and the pending-action exit can have different A widths. Both leave M8/X16.
08:B92F   8  16   RTS
```

### 08:9605

Consume the pending request in the player controller.

```asm
; Source    M   X   Instruction       Interpretation
08:9605   8   8   JSR $C520         ; Invoke the action request handler. Other player processing can still change state before dispatch.
```

### 08:C520

Convert pending bit 5 into player state $58.

```asm
; Source    M   X   Instruction       Interpretation
08:C520   8   8   LDA #$20
08:C522   8   8   BIT $87
08:C524   8   8   BEQ $08:C52D      ; No request skips the state change.
08:C526   8   8   TRB $87           ; Clear the consumed bit.
08:C528   8   8   LDA #$58
08:C52A   8   8   JSR $C664         ; Apply $58 and reset the phase.
08:C52D   8   8   RTS
```

### 08:C664

Reset the player state and phase.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Store the player state byte.
08:C666   8   8   STZ $03           ; Clear the player phase for its first dispatch.
08:C668   8   8   RTS
```

### 08:962F

Route the current player state.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Player direct page is $09D8. State is an even byte offset.
08:9631   8   8   JMP ($9634,X)     ; Word $08:968C resolves state $58 to the phase selector.
```

### 08:9E21

Select the owner phase.

```asm
; Source    M   X   Instruction       Interpretation
08:9E21   8   8   LDX $03           ; Read player +$03 as a byte offset.
08:9E23   8   8   JMP ($9E26,X)     ; Selected words in the 14-entry table cover preparation, allocation and release of the restricted mode.
```

### 08:9E42

Initialize the player action and choose the wait phase.

```asm
; Source    M   X   Instruction       Interpretation
08:9E42   8   8   LDA #$18
08:9E44   8   8   STA $03           ; Set phase $18.
08:9E46   8   8   INC $1F4F
08:9E49   8   8   STZ $64
08:9E4B   8   8   LDA #$10
08:9E4D   8   8   TSB $87           ; Set bit 4 of the action flags.
08:9E4F   8   8   REP #$20
08:9E51  16   8   LDA #$0040
08:9E54  16   8   BIT $68
08:9E56  16   8   BVS $08:9E5B      ; Choose horizontal velocity sign from the facing-related bit.
08:9E58  16   8   LDA #$FFC0
08:9E5B  16   8   STA $1A
08:9E5D  16   8   LDA #$0080
08:9E60  16   8   STA $1C           ; Set upward speed to $0080.
08:9E62  16   8   STZ $A7
08:9E64  16   8   SEP #$20
08:9E66   8   8   LDA #$1E
08:9E68   8   8   STA $8B           ; Seed thirty admitted wait calls.
08:9E6A   8   8   LDA #$79
08:9E6C   8   8   JSR $C65A
08:9E6F   8   8   JMP $A1C7         ; The initial auxiliary requests use a different pool from the blast.
```

### 08:9E72

Wait before creating the weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:9E72   8   8   DEC $8B           ; Predecrement the thirty-count wait.
08:9E74   8   8   BNE $08:9E7A
08:9E76   8   8   LDA #$1A
08:9E78   8   8   STA $03           ; On expiry set phase $1A.
08:9E7A   8   8   JMP $C61F         ; Run the common update. The actual request occurs in the next phase.
```

### 08:9E7D

Begin the allocation phase.

```asm
; Source    M   X   Instruction       Interpretation
08:9E7D   8   8   LDA #$02
08:9E7F   8   8   STA $03           ; Advance to phase two before the later request, so the next dispatch will not retry.
08:9E81   8   8   LDA #$7E
08:9E83   8   8   STA $4E           ; Initialize the owner control byte to $7E.
```

### 08:9EDC

Install the restricted loop flags before the actual spawn.

```asm
; Source    M   X   Instruction       Interpretation
08:9EDC   8   8   REP #$31          ; Use word A and indexes for several flag pairs.
08:9EDE  16  16   LDA #$0101
08:9EE1  16  16   STA $1F25         ; Write $0101 at $1F25. Its low byte selects the restricted weapon pass.
08:9EE4  16  16   STA $1F27
08:9EE7  16  16   STA $1F29         ; Also restrict the small-object and controller passes.
08:9EEA  16  16   STA $1F2A         ; The overlapping word write extends the group through $1F2B.
08:9EED  16  16   LDA $0300
08:9EF0  16  16   STA $9A           ; Save a shared word for later restoration.
08:9EF2  16  16   STZ $0300         ; Clear that word while the action is restricted.
08:9EF5  16  16   INC $00A1
```

### 08:9F10

Call the deferred spawner after the shared setup.

```asm
; Source    M   X   Instruction       Interpretation
08:9F10  16  16   JSR $A236         ; The helper leaves M16/X16 and restores DB=$06 via PLB at $08:A254.
08:9F13  16  16   SEP #$30          ; Normalize to byte widths after setup.
08:9F15   8   8   LDA #$04
08:9F17   8   8   TSB $87           ; Set player action bit 2.
08:9F19   8   8   PLB               ; Restore the data bank saved earlier in the phase.
08:9F1A   8   8   LDA #$56
08:9F1C   8   8   JSL $008549       ; Post one cue request. The service restores both widths.
08:9F20   8   8   JMP $A1B6         ; Tail-jump to the second allocator check.
```

### 08:A10D

Restore the normal weapon loop after two horizontal boundary crossings.

```asm
; Source    M   X   Instruction       Interpretation
08:A10D   8   8   LDA #$00
08:A10F   8   8   STA $212B
08:A112   8   8   STZ $0000         ; Reset the crossing count.
08:A115   8   8   LDA $91
08:A117   8   8   CLC
08:A118   8   8   ADC $4E
08:A11A   8   8   BCC $08:A121      ; Count overflow on center plus radius.
08:A11C   8   8   INC $0000
08:A11F   8   8   LDA #$FF
08:A121   8   8   STA $0954
08:A124   8   8   STA $0957
08:A127   8   8   LDA $91
08:A129   8   8   SEC
08:A12A   8   8   SBC $4E
08:A12C   8   8   BCS $08:A133      ; Count borrow on center minus radius.
08:A12E   8   8   INC $0000
08:A131   8   8   LDA #$00
08:A133   8   8   STA $0953
08:A136   8   8   STA $0956
08:A139   8   8   LDA $0000
08:A13C   8   8   CMP #$02
08:A13E   8   8   BNE $08:A168      ; Keep expanding until both sides overflow their range in this pass.
08:A140   8   8   LDA #$12
08:A142   8   8   STA $03           ; Select phase $12.
08:A144   8   8   LDA #$3C
08:A146   8   8   STA $4E           ; Start a sixty-count owner interval.
08:A148   8   8   REP #$20
08:A14A  16   8   LDA $9A
08:A14C  16   8   STA $0300         ; Restore the saved shared word.
08:A14F  16   8   STZ $1F25         ; Clear the word starting at $1F25. The normal pass now admits a weapon with status one.
08:A152  16   8   STZ $1F27
08:A155  16   8   STZ $1F29         ; Restore the adjacent small-object and controller passes too.
08:A158  16   8   SEP #$20
08:A15A   8   8   STZ $1F2B         ; Clear the final flag as a byte.
08:A15D   8   8   INC $00A1
08:A160   8   8   JSL $08A5C3       ; Restore shared setup state.
08:A164   8   8   JSR $A4D0
08:A167   8   8   RTS
```

### 08:A168

Continue expansion when either side has yet to cross.

```asm
; Source    M   X   Instruction       Interpretation
08:A168   8   8   LDA $4E
08:A16A   8   8   CLC
08:A16B   8   8   ADC $99
08:A16D   8   8   BCC $08:A171      ; Saturate radius addition on carry.
08:A16F   8   8   LDA #$FF
08:A171   8   8   STA $4E
08:A173   8   8   LDA $99
08:A175   8   8   CLC
08:A176   8   8   ADC #$02
08:A178   8   8   CMP #$10          ; Limit the next increment to sixteen.
08:A17A   8   8   BCC $08:A17E
08:A17C   8   8   LDA #$10
08:A17E   8   8   STA $99
08:A180   8   8   JSR $C65F
08:A183   8   8   JMP $A1E2         ; Continue with auxiliary requests, not a second blast allocation.
```

### 08:A1B6

Request an actual weapon during the player sequence.

```asm
; Source    M   X   Instruction       Interpretation
08:A1B6   8   8   JSL $00DB02       ; Repeat the free-word search. This is a new call made at a later point than ammo admission, with M8/X8 at entry.
```

### 08:A1BA

Activate only a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:A1BA   8  16   BNE $08:A1C4      ; A nonzero result skips all slot writes. There is no local refund, retry or owner-counter decrement.
08:A1BC   8  16   INC $0000,X       ; Increment the low byte of the zero status word. The main state is therefore zero.
08:A1BF   8  16   LDA #$0F          ; Use weapon selector $0F, distinct from the earlier special request code.
08:A1C1   8  16   STA $000A,X       ; Write the ID without initializing position, descriptor, suppression or timer.
08:A1C4   8  16   SEP #$10          ; Restore byte indexes on both outcomes.
08:A1C6   8   8   RTS               ; Return to the owner of the player phase call.
```

### 00:DB02

Find the first free weapon word.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30          ; Both registers become words independently of caller mode.
00:DB04  16  16   LDX #$10D8        ; Start at the bottom of the player weapon pool.
00:DB07  16  16   LDA $0000,X       ; The entire status and main-state pair must be zero.
00:DB0A  16  16   BEQ $00:DAFF      ; Success returns via $00:DAFF. No reservation byte is written in this helper.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Advance by a full weapon record.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07      ; Nine candidates, ending before $1318.
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Exhaustion returns one, zero flag clear, M8/X16.
00:DB1B   8  16   RTL
```

### 00:DAFF

Return a free candidate.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set the zero flag and narrow A only. X still contains the full slot address.
00:DB01   8  16   RTL               ; The caller must mark the slot itself.
```

### 01:9C7A

Use the main state as an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
01:9C7A   8   8   LDX $01           ; M8/X8 from the weapon iterator. No doubling occurs in this state dispatch.
01:9C7C   8   8   JMP ($9C7F,X)     ; Six words end before $01:9C8B. Four distinct offsets alias the same active handler.
```

### 01:9C8B

Arm the attack without consuming a timer count.

```asm
; Source    M   X   Instruction       Interpretation
01:9C8B   8   8   LDA #$02
01:9C8D   8   8   STA $01           ; Set main offset two for the next admitted call.
01:9C8F   8   8   LDA #$78
01:9C91   8   8   STA $37           ; Set the byte lifetime to 120.
01:9C93   8   8   STZ $30           ; Clear the collision suppression byte immediately.
01:9C95   8   8   REP #$21          ; Set word A and clear carry before reading camera coordinates.
```

### 01:9C97

Anchor the contact box to the current camera center once.

```asm
; Source    M   X   Instruction       Interpretation
01:9C97  16   8   LDA $1E5D         ; Read whole camera left.
01:9C9A  16   8   ADC #$0080
01:9C9D  16   8   STA $05           ; Add 128 pixels and store integer X.
01:9C9F  16   8   LDA $1E60
01:9CA2  16   8   CLC               ; Discard any carry from the X addition.
01:9CA3  16   8   ADC #$0070
01:9CA6  16   8   STA $08           ; Add 112 to camera top and store integer Y.
01:9CA8  16   8   LDA #$B7CE        ; The immediate word contains no bank byte.
01:9CAB  16   8   STA $20           ; Install the contact descriptor. Neither coordinate is rewritten by the active branch.
01:9CAD  16   8   SEP #$20          ; Restore byte A for the long return.
```

### 01:9CAF

End initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:9CAF   8   8   RTL               ; Return to the bridge in M8/X8 without checking health or decrementing the counter.
```

### 01:9CB0

Toggle suppression, count down and schedule release.

```asm
; Source    M   X   Instruction       Interpretation
01:9CB0   8   8   LDA $09FF         ; Read player health.
01:9CB3   8   8   AND #$7F          ; Ignore its high flag bit.
01:9CB5   8   8   BEQ $01:9CC1      ; Zero health skips the toggle and decrement, entering the same delayed end path.
01:9CB7   8   8   LDA $30
01:9CB9   8   8   EOR #$01          ; Invert bit zero of the existing suppression byte.
01:9CBB   8   8   STA $30           ; Store the result before the decrement.
01:9CBD   8   8   DEC $37           ; Consume one active call. Zero at entry would wrap to $FF.
01:9CBF   8   8   BNE $01:9CC7      ; Keep the current state while the decremented count is nonzero.
01:9CC1   8   8   LDA #$0A
01:9CC3   8   8   STA $01           ; Set main offset ten on timeout or zero health.
01:9CC5   8   8   STA $30           ; Overwrite the toggle with the same nonzero $0A. The terminal update cannot expose a zero suppression byte.
01:9CC7   8   8   RTL               ; The record is still occupied. Release is a separate dispatch.
```

### 01:9CC8

Decrement the shared weapon counter and free the record.

```asm
; Source    M   X   Instruction       Interpretation
01:9CC8   8   8   DEC $0A0D         ; Subtract one from the player counter byte with no local zero guard.
01:9CCB   8   8   JML $00DB67       ; Tail-call the weapon clear helper. The slot is reusable only after this path.
```

### 00:DB67

Clear a weapon record selectively.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20          ; Set word A, leaving X unchanged.
00:DB69  16   8   STZ $00           ; Clear status and main state together.
00:DB6B  16   8   STZ $02           ; Clear the other two state bytes.
00:DB6D  16   8   STZ $0E           ; Clear both camera and marker bytes.
00:DB6F  16   8   STZ $2C           ; Clear +$2C and +$2D. The word at +$20, suppression +$30, and timer +$37 are not cleared here.
00:DB71  16   8   SEP #$20          ; Restore byte A.
00:DB73   8   8   RTL               ; Return directly to the bridge in M8/X8.
```

### 08:D79A

Gate a receiver before scanning weapons.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Widen indexes while keeping byte A. Receiver direct page stays installed throughout.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F          ; Remove the high health flag from the receiver.
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; Zero health skips the scan.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Any nonzero suppression byte on the receiver blocks this path.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; The receiver also needs a nonzero camera result.
08:D7AC   8  16   LDX #$10D8        ; Start at the first weapon slot.
```

### 08:D7AF

Screen a candidate weapon before the overlap test.

```asm
; Source    M   X   Instruction       Interpretation
08:D7AF   8  16   SEP #$20          ; Initial entry has byte A. The stride loop returns with word A. Both use word indexes.
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip empty weapon slots.
08:D7B6   8  16   LDA $0030,X       ; Read the weapon suppression byte, distinct from the receiver direct-page field.
08:D7B9   8  16   BNE $08:D7C4      ; Any nonzero byte skips overlap, including one and the terminal $0A.
08:D7BB   8  16   JSL $08D865       ; Probe both contact descriptors. X retains the weapon address and A returns in byte mode.
08:D7BF   8  16   BCC $08:D7C4      ; A miss advances by one record.
08:D7C1   8  16   JMP $DA9B         ; The first overlap enters the damage selector with the weapon address still in X.
```

### 08:D7C4

Continue inside the nine-record weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21          ; Set word A and clear carry.
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Advance by $40 bytes.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Loop below the exclusive upper bound $1318. The no-hit path falls through with word A.
```

### 08:DA9B

Resolve a receiver row and the weapon column.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Publish the overlapping weapon slot.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF        ; Isolate the weapon ID from the adjacent byte.
08:DAA6  16  16   STA $0000
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Only weapon seven takes the special receiver-link store.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF        ; Isolate the receiver row byte.
08:DAB7  16  16   ASL A             ; Double that byte for a word offset directory.
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Read a relative row offset in the inherited data bank.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the weapon ID as a byte column.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20          ; Return to byte A, keeping word indexes.
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Record the source selector, $0F for this attack.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read the indexed response byte. The common row gives $30 for column $0F.
08:DAD7   8  16   BPL $08:DAE7      ; Nonnegative entries take direct damage handling. High-bit entries use a special response outside this common-row review.
```

### 08:DAE7

Apply the direct damage entry and recognize selector $0F.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC      ; Zero response clears a scratch flag before the subtraction.
08:DAE9   8  16   STZ $0004
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD      ; The Giga selector bypasses the $19 and $1A request.
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F          ; Keep seven bits of receiver health.
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the selected byte. A $30 response removes 48 health.
08:DB05   8  16   BMI $08:DB28      ; A negative result takes the defeat path.
08:DB07   8  16   BEQ $08:DB28      ; Exact zero also takes the defeat path.
08:DB09   8  16   STA $27           ; Store remaining health on survival.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Write main offset eight into the weapon. Its table entry aliases the active code.
08:DB16   8  16   STZ $0002,X       ; Clear the next state byte.
08:DB19   8  16   STZ $0003,X       ; Clear the following byte as well.
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34      ; Selector $0F takes its own branch after the main-state write.
08:DB23   8  16   INC $0030,X       ; Other weapon IDs increment their suppression byte on the survival path. Giga skips this increment.
08:DB26   8  16   BRA $08:DB34
```

### 08:D7D0

Exit a blocked or exhausted scan.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0  16  16   SEP #$30          ; Early rejection has M8/X16. Pool exhaustion has M16/X16. Restore both widths before loading the return byte.
08:D7D2   8   8   LDA #$00          ; Return zero to the receiver.
08:D7D4   8   8   RTL
```

### 08:DB28

Record defeat and request the weapon defeat state.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear receiver health before setting the shared hit flag.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Record the defeat result $FF.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Write weapon main offset six. For selector $0F this again aliases the active handler.
```

### 08:DB34

Mark the receiver and derive a contact side.

```asm
; Source    M   X   Instruction       Interpretation
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set the high receiver health bit on both direct responses.
08:DB38   8  16   LDA #$00
08:DB3A   8  16   STA $1F2D         ; Default the side byte to zero.
08:DB3D   8  16   LDY $001A,X       ; Use the weapon horizontal velocity word when nonzero.
08:DB40   8  16   BEQ $08:DB4B      ; Zero velocity falls back to relative X.
08:DB42   8  16   BPL $08:DB54
08:DB44   8  16   LDA #$40
08:DB46   8  16   STA $1F2D         ; Negative horizontal speed chooses $40.
08:DB49   8  16   BRA $08:DB54
```

### 08:DB4B

Resolve zero horizontal speed by position.

```asm
; Source    M   X   Instruction       Interpretation
08:DB4B   8  16   LDY $0005,X
08:DB4E   8  16   CPY $05           ; Compare weapon X against receiver X.
08:DB50   8  16   BCC $08:DB54      ; A weapon strictly to the left keeps zero.
08:DB52   8  16   BRA $08:DB44      ; Equality and greater X select $40.
```

### 08:DB54

Return the hit result after writing contact coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA               ; Save the response and auxiliary byte across contact calculation.
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX               ; Keep the weapon address on the stack.
08:DB5D   8  16   JSL $08E191       ; The common contact helper saves status and restores it at $08:E29A. PLX needs word indexes.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Write the first contact coordinate into the weapon record.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X       ; Write the second coordinate. This ends immediately before the lifetime byte.
08:DB70  16  16   SEP #$30          ; Restore M8/X8.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40          ; A nonzero auxiliary byte sets overflow.
08:DB77   8   8   PLA               ; Return the saved response in A.
08:DB78   8   8   RTL
```

### 08:DAD9

Dispatch a special response in bank $08.

```asm
; Source    M   X   Instruction       Interpretation
08:DAD9   8  16   STX $0000         ; Save the weapon address before reusing X.
08:DADC   8  16   AND #$7F          ; Response $80 becomes offset zero. The earlier XBA cleared the high accumulator byte.
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Call the program-bank response word. The offset-zero case returns M8/X16.
```

### 08:DAE2

Rejoin the common contact path.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE2   8  16   LDX $0000         ; Restore the saved weapon index.
08:DAE5   8  16   BRA $08:DB38      ; Skip the ordinary health subtraction.
```

### 08:DB7D

Write the fourth active-state alias on response $80.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000         ; Recover the weapon address.
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Set main offset four. It still runs the alternating handler.
08:DB85   8  16   STZ $0002,X       ; Clear the secondary state.
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96      ; Like ID four, Giga bypasses the suppression increment.
08:DB93   8  16   INC $0030,X
08:DB96   8  16   STZ $0004         ; Clear the main result.
08:DB99   8  16   INC $0005         ; Increment the auxiliary response byte.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E       ; Post a cue request with saved indexes and status.
08:DBA2   8  16   RTS
```

### 03:B7F2

Choose a Wheel Gator response row.

```asm
; Source    M   X   Instruction       Interpretation
03:B7F2   8   8   LDA $02
03:B7F4   8   8   CMP #$0E
03:B7F6   8   8   BEQ $03:B7FC      ; Substate $0E selects row $10.
03:B7F8   8   8   LDA #$0F          ; Other substates select $0F.
03:B7FA   8   8   BRA $03:B7FE      ; Proceed to the override.
```

### 03:B7FC

Apply the receiver override and scan weapons.

```asm
; Source    M   X   Instruction       Interpretation
03:B7FC   8   8   LDA #$10          ; Row $10 gives response $80 in the Giga column.
03:B7FE   8   8   LDX $35
03:B800   8   8   BEQ $03:B804      ; Keep the selected row when +$35 is zero.
03:B802   8   8   LDA #$05          ; Otherwise row five gives zero in the Giga column.
03:B804   8   8   STA $28           ; Store the row index. Row $0F gives only one damage.
03:B806   8   8   JSL $08D79A       ; Call the shared scan for this receiver.
```

## Sources

- `docs/parity/x2-giga-crush-source.json`
- `docs/physics-weapon-timing.md`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `XSharpShared/Engine/Players/X2/X2GigaCrushControl.cs`
- `XSharp/Engine/Entities/Weapons/X2GigaCrushWeapon.cs`
- `XSharp.Tests/X2GigaCrushTests.cs`
- `XSharp.Tests/PlayerGigaCrushTests.cs`
- `XSharp.Tests/Fixtures/Armor/x2-giga-crush.csv`
- `docs/bosses/review/X2-WheelGator.md`

## Open questions

- Static analysis and existing fixture reads only. Common scanner eligibility does not prove a hit in any running scene. Host contact ordering versus the native receiver pass needs a dedicated comparison. No live run, rendering or audio review.
- Data bank $06 is supported by $00:8038 and $08:800D, the owner bank restore at $08:9F19 and pinned descriptor bytes. Program-bank branches and table words were checked separately. The owner listing follows the relevant allocation and release phases. Other phases, special responses and failure recovery outside the helper remain open.
