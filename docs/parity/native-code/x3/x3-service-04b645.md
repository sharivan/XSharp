# X3 — Player entry, stage coordinates and contact descriptor pairs

The active player direct page at $09D8 is initialized through outer slot zero. The common route uses a two-level table of byte offsets for the start position, then installs a 16-bit descriptor at +$20. $04:B645 selects the ordinary record and $04:B658 the dash record. Each selects between two characters using +$B6. Under DBR $06, the four ten-byte records change the actor overlap geometry while leaving the last five terrain-probe bytes identical for the same character. With ordinary vertical orientation the lower overlap edge stays at +13 pixels for X and +21 for the other character. The wall probe therefore has the same offset in both poses of each character, despite the change in actor hitbox.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page ($09D8) | +$01 | 1 | Outer phase, with $00 for initialization and $02 for the active pass. | `04:8054`, `04:80FD` |
| Player direct page ($09D8) | +$02 | 1 | Initial action byte. The ordinary seed is $22. Stage and entrance can change it directly or through the common action setter. | `04:8101`, `04:8121` |
| Player direct page ($09D8) | +$04 | 1 | Horizontal position fraction in 1/256 pixel units. Cleared before loading integer position. | `04:80EF` |
| Player direct page ($09D8) | +$05 | 2 | Little-endian integer horizontal position in pixels. The loader does not overwrite the preceding fraction. | `00:E5E3`, `04:8188` |
| Player direct page ($09D8) | +$07 | 1 | Vertical position fraction in 1/256 pixel units. | `04:80F1` |
| Player direct page ($09D8) | +$08 | 2 | Little-endian integer vertical position in pixels. | `00:E5E8`, `04:818C` |
| Player direct page ($09D8) | +$16 | 1 | Player byte selected as $00 or $18 by bit zero of $1FD1 at the end of the common initialization. | `04:B5BD`, `04:B5CA` |
| Player direct page ($09D8) | +$20 | 2 | Descriptor offset in the active data bank. The selectors load one of four immediate offsets spaced ten bytes apart. At DBR $06 the ordinary pair is $B404 and $B40E, the dash pair $B418 and $B422. No bank byte is stored. | `04:B653`, `04:B666`, `04:B517` |
| Player direct page ($09D8) | +$22 | 2 | Copy of the initialized integer X position. | `04:818A` |
| Player direct page ($09D8) | +$24 | 2 | Copy of the initialized integer Y position. | `04:818E` |
| Player direct page ($09D8) | +$29 | 1 | Signed horizontal sample offset in pixels. +14 for +$4F bit 6 set, otherwise -14. | `04:B529` |
| Player direct page ($09D8) | +$2A | 1 | Signed vertical sample offset, +8 or +16 pixels depending on character. | `04:B536` |
| Player direct page ($09D8) | +$4F | 1 | In this wall path, bit 6 chooses the direction of the terrain sample. Other controller states use the same byte differently. | `04:B51E` |
| Player direct page ($09D8) | +$5F | 2 | Signed Q8 vertical limit initialized to $FA80. This is separate from velocities +$1A and +$1C. | `04:8193` |
| Player direct page ($09D8) | +$64 | 1 | Additional byte from entrance offset plus $A901. The first stage and entrance select $12. Its downstream use is outside this review. | `04:80E9`, `00:E5D7` |
| Player direct page ($09D8) | +$69 | 1 | Facing flags loaded from the byte at entrance offset plus $A902. Bit 6 is set in the first stage and entrance. | `00:E5DC` |
| Player direct page ($09D8) | +$7E | 1 | Bit 4 suppresses the conditional wall map lookup. | `04:B5AD` |
| Player direct page ($09D8) | +$B6 | 1 | Character selector. Zero selects X. Any nonzero byte selects the second record in each pair. Both routines rely on an 8-bit Y load at the reviewed call sites. | `04:80C3`, `04:80D6`, `04:8199`, `04:B647`, `04:B65A` |
| Descriptor selected through player +$20 | +$00 | 4 | Overlap center X and Y as signed bytes, then unsigned horizontal and vertical half-extents in pixels. Their interpretation follows the independent $04:CC5C overlap reader. X uses (0,-1,6,14) or (0,5,6,8). The alternate character uses (0,3,6,18) or (0,10,6,11). | `04:B64B`, `04:B650`, `04:B65E`, `04:B663` |
| Descriptor selected through player +$20 | +$05 | 1 | Signed horizontal terrain center in pixels, zero in all four records. | `04:B526` |
| Descriptor selected through player +$20 | +$06 | 1 | Signed vertical terrain center in pixels, -1 for X and +3 for the other character. | `04:B52B` |
| Descriptor selected through player +$20 | +$07 | 1 | Horizontal terrain extent, six pixels in all four records. | `04:B519` |
| Descriptor selected through player +$20 | +$08 | 1 | Vertical terrain extent, seventeen pixels for X and twenty-one for the other character. | `04:B52F` |
| Descriptor selected through player +$20 | +$09 | 1 | Inset of eight pixels subtracted for this wall probe. | `04:B533` |
| Low WRAM | +$1FAE | 1 | Stage byte. A masked 16-bit load doubles it to index the first word table. | `04:8115`, `04:8168`, `00:E60D` |
| Low WRAM | +$1FB5 | 1 | Entrance byte. The masked and doubled value indexes the second word list relative to the stage-specific base. | `04:811A`, `04:8148`, `00:E603` |
| Low WRAM | +$1FD1 | 1 | Bit zero selects +$16. Bits one through three select three related $20-byte records. | `04:B5BF` |
| Low WRAM | +$1FD2 | 1 | Computed value $10 plus twice the population count of $1FD4. | `04:DBC1` |
| Low WRAM | +$1FD4 | 1 | Eight source flags counted without inspecting any neighboring bytes. | `04:DBAE` |
| Low WRAM $0AE8 + $20 times ordinal 0 through 2 | +$00 | 1 | Leading byte incremented only on a selected equipment slot. | `04:B5D7` |
| Low WRAM $0AE8 + $20 times ordinal 0 through 2 | +$0B | 1 | Zero-based slot ordinal from Y. | `04:B5E1` |
| Low WRAM $0AE8 + $20 times ordinal 0 through 2 | +$10 | 1 | Constant $5D for the selected slot. | `04:B5E6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:80BF` | `C3 80` | `04` | `04:80C3` | `04:8056` | Outer phase zero indexes this bank-$04 initialization word. |
| `04:80C6` | `A6 DB 04` | encoded | `04:DBA6` | `04:80C5` | Long call to the eight-bit population count. |
| `04:8183` | `CC E5 00` | encoded | `00:E5CC` | `04:8182` | Long call to populate entrance-dependent player fields. |
| `04:81B0` | `45 B6` | `04` | `04:B645` | `04:81AF` | Ordinary descriptor install during common initialization. |
| `04:81CE` | `BB B5` | `04` | `04:B5BB` | `04:81CD` | Tail call to the four equipment-bit tests. |
| `04:8A55` | `58 B6` | `04` | `04:B658` | `04:8A54` | Grounded dash uses the active descriptor. |
| `04:8AEC` | `58 B6` | `04` | `04:B658` | `04:8AEB` | Horizontal air dash uses the active descriptor. |
| `04:8C31` | `58 B6` | `04` | `04:B658` | `04:8C30` | Upward dash uses the active descriptor. |
| `04:8B87` | `45 B6` | `04` | `04:B645` | `04:8B86` | Horizontal recovery restores the ordinary descriptor. |
| `04:8BD7` | `45 B6` | `04` | `04:B645` | `04:8BD6` | Upward recovery restores the ordinary descriptor. |
| `04:89FB` | `13 B5` | `04` | `04:B513` | `04:89FA` | Wall path calls the descriptor-based sample. |
| `04:B539` | `AD B5` | `04` | `04:B5AD` | `04:B538` | Conditional map sample at the computed point. |
| `04:B5B4` | `4F BE 04` | encoded | `04:BE4F` | `04:B5B3` | Long call to the bank-$04 map reader veneer. |
| `00:E5D2` | `01 E6` | `00` | `00:E601` | `00:E5D1` | Program-bank-relative resolver for the two levels of stage and entrance offsets. |
| `04:B64C` | `0E B4` | `06` | `06:B40E` | `04:B64B` | Ordinary alternate descriptor. This 16-bit immediate is stored at player +$20 and later used by $04:B517 with absolute indexed reads in DBR $06. |
| `04:B651` | `04 B4` | `06` | `06:B404` | `04:B650` | Ordinary X descriptor. This 16-bit immediate is stored at player +$20 and later used by $04:B517 with absolute indexed reads in DBR $06. |
| `04:B65F` | `22 B4` | `06` | `06:B422` | `04:B65E` | Dash alternate descriptor. This 16-bit immediate is stored at player +$20 and later used by $04:B517 with absolute indexed reads in DBR $06. |
| `04:B664` | `18 B4` | `06` | `06:B418` | `04:B663` | Dash X descriptor. This 16-bit immediate is stored at player +$20 and later used by $04:B517 with absolute indexed reads in DBR $06. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B3A2` | `0333A2` | `04:816B` | 15 | 1 | 1 | 15 | Stage priority at file $0333A2. A8/X8, DBR $06 and D=$09D8. Stage numbers 0 through 14 directly index fifteen bytes, each $20. The sampled $04:815F path writes $20 at +$A2 before the appearance merge at $04:80B2 retains base $02 and facing $40 if set. This excludes the stage $0C entrance-seven bypass. No byte beyond index 14 is included. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8054

Enter player initialization through outer offset zero.

```asm
; Source    M   X   Instruction       Interpretation
04:8054   8   8   LDX $01           ; The prologue at $04:8002 sets byte registers and PLD installs $09D8. This X load reads an unscaled byte offset.
04:8056   8   8   JSR ($80BF,X)     ; Offset $00 reads the first word at $04:80BF. Offset $02 goes to the active handler documented separately.
```

### 04:80C3

Select X by default and initialize player bytes.

```asm
; Source    M   X   Instruction       Interpretation
04:80C3   8   8   STZ $B6           ; Clear the character selector before the ordinary descriptor is installed.
04:80C5   8   8   JSL $04DBA6       ; Recompute $1FD2 from the bits in $1FD4. The long call restores the caller status.
04:80C9   8   8   STZ $1FFF         ; Clear the global selector mirror.
04:80CC   8   8   STZ $8E
04:80CE   8   8   STZ $8F
04:80D0   8   8   STZ $B7
04:80D2   8   8   STZ $BF           ; Clear the two recovery counter bytes individually.
04:80D4   8   8   STZ $C0
04:80D6   8   8   LDA $B6
04:80D8   8   8   TSB $1FFF         ; OR +$B6 into the cleared mirror.
04:80DB   8   8   STZ $B8
04:80DD   8   8   LDA #$FF
04:80DF   8   8   STA $10           ; Write $FF to +$10. The same store recurs at $80E7.
04:80E1   8   8   STZ $18
04:80E3   8   8   STZ $73           ; Clear the idle pose variant.
04:80E5   8   8   LDA #$FF
04:80E7   8   8   STA $10
04:80E9   8   8   STZ $64
04:80EB   8   8   LDA #$04
04:80ED   8   8   STA $78           ; Initialize +$78 to four.
04:80EF   8   8   STZ $04           ; Clear the horizontal fraction.
04:80F1   8   8   STZ $07           ; Clear the vertical fraction. Integer coordinates are loaded later on the common path.
04:80F3   8   8   LDA #$50
04:80F5   8   8   STA $6F           ; Use the $50 pose base.
04:80F7   8   8   LDA #$00
04:80F9   8   8   STA $B2
04:80FB   8   8   LDA #$02
04:80FD   8   8   STA $01           ; Use active outer phase $02 on the next pass.
04:80FF   8   8   LDA #$22
04:8101   8   8   STA $02           ; Seed action $22 before the stage-specific overrides.
```

### 04:8103

Set up the initial pose and branch by stage and entrance.

```asm
; Source    M   X   Instruction       Interpretation
04:8103   8   8   JSR $A63C         ; Prepare the ordinary player pose. This service enforces 8-bit A and indexes.
04:8106   8   8   LDA #$7D
04:8108   8   8   JSR $B8F4         ; Install selector $7D.
04:810B   8   8   INC $0E           ; Increment +$0E. A later exception can clear it again.
04:810D   8   8   INC $1F45
04:8110   8   8   INC $1F4F
04:8113   8   8   INC $7D
04:8115   8   8   LDA $1FAE         ; Check the stage selector before the entrance selector.
04:8118   8   8   BNE $04:8144      ; For nonzero stages the accumulator still contains the stage at $8144.
04:811A   8   8   LDA $1FB5
04:811D   8   8   BNE $04:8127      ; A nonzero entrance for stage zero reaches the next comparison.
04:811F   8   8   LDA #$5A
04:8121   8   8   STA $02           ; Stage and entrance both zero select action $5A by direct store.
04:8123   8   8   STZ $0E           ; Suppress +$0E for this branch.
04:8125   8   8   BRA $04:815F      ; Continue to common setup.
```

### 04:8127

Choose the action for stage zero, entrance four.

```asm
; Source    M   X   Instruction       Interpretation
04:8127   8   8   CMP #$04
04:8129   8   8   BNE $04:8144      ; All other nonzero entrance values reach $8144 with the entrance still in A.
04:812B   8   8   LDA $1FB3
04:812E   8   8   CMP #$01
04:8130   8   8   BNE $04:813D      ; A value other than one at $1FB3 selects action $64.
04:8132   8   8   LDA #$30
04:8134   8   8   STA $A2           ; Write $30 to +$A2. Common setup later replaces this byte.
04:8136   8   8   LDA #$7A
04:8138   8   8   JSR $B900         ; Select action $7A and clear its substate.
04:813B   8   8   BRA $04:815F      ; Continue to common setup.
```

### 04:813D

Alternative action at stage zero, entrance four.

```asm
; Source    M   X   Instruction       Interpretation
04:813D   8   8   LDA #$64
04:813F   8   8   JSR $B900         ; Install action $64 with substate zero.
04:8142   8   8   BRA $04:815F      ; Continue to common setup.
```

### 04:8144

Handle the stage $0C, entrance seven exception.

```asm
; Source    M   X   Instruction       Interpretation
04:8144   8   8   CMP #$0C
04:8146   8   8   BNE $04:815F      ; Only $0C warrants a second check. A stage-zero entrance of $0C cannot also match seven below.
04:8148   8   8   LDA $1FB5
04:814B   8   8   CMP #$07
04:814D   8   8   BNE $04:815F      ; Other entrances continue to ordinary position initialization.
04:814F   8   8   STZ $0E           ; Clear +$0E and increment +$6E.
04:8151   8   8   INC $6E
04:8153   8   8   LDA #$04
04:8155   8   8   STA $1F22         ; Write four to $1F22.
04:8158   8   8   INC $7C
04:815A   8   8   LDA #$18
04:815C   8   8   JMP $B900         ; Tail-call the action setter with $18. This branch skips the common coordinate and descriptor setup.
```

### 04:815F

Seed flags and call the position loader.

```asm
; Source    M   X   Instruction       Interpretation
04:815F   8   8   LDA $1FAE
04:8162   8   8   BNE $04:8164      ; This branch targets its own fallthrough.
04:8164   8   8   LDA #$02
04:8166   8   8   STA $11           ; Initialize +$11 to two.
04:8168   8   8   LDX $1FAE
04:816B   8   8   LDA $B3A2,X       ; Index a byte by stage in the current data bank. The first fifteen entries at $06:B3A2 are $20.
04:816E   8   8   STA $A2           ; Overwrite +$A2 with the stage value.
04:8170   8   8   STZ $5B
04:8172   8   8   STZ $5A
04:8174   8   8   LDA #$FF
04:8176   8   8   STA $66           ; Set +$66 to $FF.
04:8178   8   8   STZ $82
04:817A   8   8   LDA $1FAE
04:817D   8   8   ASL A
04:817E   8   8   ASL A
04:817F   8   8   TAX               ; Transfer four times the stage byte to X. The position helper recomputes X from the two selectors.
04:8180   8   8   REP #$20          ; Widen A before the long call.
04:8182  16   8   JSL $00E5CC       ; The helper saves and restores status. This call returns with A wide and byte indexes.
```

### 04:8186

Capture position, set the falling limit and handle the alternate character branch.

```asm
; Source    M   X   Instruction       Interpretation
04:8186  16   8   STZ $79           ; Clear a full word at +$79.
04:8188  16   8   LDA $05
04:818A  16   8   STA $22           ; Copy integer horizontal position to +$22.
04:818C  16   8   LDA $08
04:818E  16   8   STA $24           ; Copy integer vertical position to +$24.
04:8190  16   8   LDA #$FA80
04:8193  16   8   STA $5F           ; Seed the native signed limit with $FA80, or -5.5 pixels per update in Q8.
04:8195  16   8   STZ $A7           ; Clear the words at +$A7 and +$B4.
04:8197  16   8   STZ $B4
04:8199  16   8   LDY $B6           ; Y remains byte-sized here, so only +$B6 is tested.
04:819B  16   8   BEQ $04:81A9      ; For the default character, skip the additional service.
04:819D  16   8   REP #$10          ; Widen indexes on the nonzero variant path.
04:819F  16  16   LDX #$0030
04:81A2  16  16   LDY #$00D2
04:81A5  16  16   JSL $01804A       ; Long call with X=$0030 and Y=$00D2. The next service explicitly normalizes the widths.
```

### 04:81A9

Join both paths at the pose service.

```asm
; Source    M   X   Instruction       Interpretation
04:81A9  16   8   JSR $A63C         ; The listed widths are those of the default path. The alternate arm entered its preceding call with wide indexes. $04:A63C begins with SEP #$30 and returns with both registers byte-sized.
```

### 04:81AC

Install the ordinary contact descriptor before initializing associated slots.

```asm
; Source    M   X   Instruction       Interpretation
04:81AC   8   8   JSR $B6D6         ; The setup service at $04:B6D6 exits through SEP #$30 at $04:B71A.
04:81AF   8   8   JSR $B645         ; Install the ordinary descriptor using the byte-sized character selector.
04:81B2   8   8   SEP #$20          ; Reassert byte A after the selector has already restored it.
04:81B4   8   8   STZ $30
04:81B6   8   8   STZ $88
04:81B8   8   8   STZ $8A           ; Clear +$8A, used by the wall-probe gate.
04:81BA   8   8   STZ $7F
04:81BC   8   8   STZ $80
04:81BE   8   8   STZ $AB
04:81C0   8   8   LDA $33
04:81C2   8   8   LSR A             ; Use the high seven bits of +$33 as an unsigned byte-table index.
04:81C3   8   8   TAX
04:81C4   8   8   LDA $B380,X       ; Read the selected byte from DBR:$B380+X. No local range clamp is present.
04:81C7   8   8   STA $67           ; Store the value at +$67.
04:81C9   8   8   LDA #$08
04:81CB   8   8   STA $2F           ; Initialize +$2F to eight.
04:81CD   8   8   JMP $B5BB         ; Tail call the three-slot setup using $1FD1.
```

### 04:DBA6

Compute a base of 16 plus twice the number of set bits.

```asm
; Source    M   X   Instruction       Interpretation
04:DBA6   8   8   PHP               ; Save caller status before narrowing the registers.
04:DBA7   8   8   SEP #$30
04:DBA9   8   8   LDX #$08          ; Count exactly eight rotations.
04:DBAB   8   8   STZ $0000         ; Clear the byte accumulator in absolute scratch.
04:DBAE   8   8   LDA $1FD4
04:DBB1   8   8   ROL A             ; ROL exports each original bit to carry. An incoming carry cannot reach carry-out within the eight iterations.
04:DBB2   8   8   BCC $04:DBB7      ; Only a set bit increments the count.
04:DBB4   8   8   INC $0000
04:DBB7   8   8   DEX
04:DBB8   8   8   BNE $04:DBB1      ; Repeat for the remaining original bits.
04:DBBA   8   8   LDA $0000
04:DBBD   8   8   ASL A             ; Double the count and add $10 after clearing carry.
04:DBBE   8   8   CLC
04:DBBF   8   8   ADC #$10
04:DBC1   8   8   STA $1FD2         ; Write an even value in the inclusive range $10 through $20.
04:DBC4   8   8   PLP               ; Restore the incoming status.
```

### 04:DBC5

Return to initialization after restoring its byte-sized status.

```asm
; Source    M   X   Instruction       Interpretation
04:DBC5   8   8   RTL               ; Return from the long call.
```

### 00:E5CC

Temporarily use byte A and wide indexes to obtain the entrance offset.

```asm
; Source    M   X   Instruction       Interpretation
00:E5CC  16   8   PHP               ; Save the status from the call at $04:8182.
00:E5CD  16   8   SEP #$20          ; Narrow A.
00:E5CF   8   8   REP #$10          ; Widen both indexes.
00:E5D1   8  16   JSR $E601         ; Use the shared two-level offset resolver.
```

### 00:E5D4

Load two player bytes and two integer coordinate words.

```asm
; Source    M   X   Instruction       Interpretation
00:E5D4   8  16   LDA $A901,X       ; Read DBR:$A901+X. For stage and entrance zero, offset $0088 gives $06:A989 = $12.
00:E5D7   8  16   STA $64           ; Install the selected byte at +$64.
00:E5D9   8  16   LDA $A902,X       ; The adjacent byte at $06:A98A is $40 in the same example.
00:E5DC   8  16   STA $69           ; Load the facing byte.
00:E5DE   8  16   REP #$20          ; Widen A for both coordinate reads.
00:E5E0  16  16   LDA $A8E8,X       ; The horizontal source is DBR:$A8E8+X, not the table origin.
00:E5E3  16  16   STA $05           ; Write the integer part of the Q8 horizontal position.
00:E5E5  16  16   LDA $A8EA,X       ; Read the vertical word two bytes later.
00:E5E8  16  16   STA $08           ; Write the integer part of the Q8 vertical position.
00:E5EA  16  16   PLP               ; Restore the saved caller flags.
```

### 00:E5EB

Return with the caller widths restored.

```asm
; Source    M   X   Instruction       Interpretation
00:E5EB  16   8   RTL               ; At $04:8186 the accumulator is 16-bit and indexes are 8-bit.
```

### 00:E601

Resolve byte offsets relative to the data bank table at $A8E4.

```asm
; Source    M   X   Instruction       Interpretation
00:E601   8  16   REP #$20          ; Use wide A and the caller's wide indexes.
00:E603  16  16   LDA $1FB5
00:E606  16  16   AND #$00FF        ; Keep only the low byte of the entrance word.
00:E609  16  16   ASL A
00:E60A  16  16   STA $0000         ; Save twice the entrance as a byte offset into a word list.
00:E60D  16  16   LDA $1FAE
00:E610  16  16   AND #$00FF        ; Keep only the stage byte.
00:E613  16  16   ASL A
00:E614  16  16   TAX
00:E615  16  16   LDA $A8E4,X       ; Load the stage-relative list offset. Stage zero points $001E bytes forward to $06:A902.
00:E618  16  16   CLC
00:E619  16  16   ADC $0000         ; Add twice the entrance to that relative list offset.
00:E61C  16  16   TAX
00:E61D  16  16   LDA $A8E4,X       ; Read the second relative offset. For stage zero, entrance zero, it is $0088. Integer X=$0180 and Y=$0100 are then read from $06:A970 and $06:A972.
00:E620  16  16   TAX               ; Return this offset in 16-bit X. It is not itself the coordinate.
00:E621  16  16   SEP #$20          ; Restore byte A for the two single-byte lookups.
00:E623   8  16   RTS
```

### 04:B5BB

Apply four equipment bits, with three related records at a $20-byte stride.

```asm
; Source    M   X   Instruction       Interpretation
04:B5BB   8   8   REP #$10          ; Widen indexes and retain byte A for the control bits.
04:B5BD   8  16   STZ $16
04:B5BF   8  16   LDA $1FD1
04:B5C2   8  16   LSR A             ; Shift bit zero into carry and save the remaining bits.
04:B5C3   8  16   STA $0000
04:B5C6   8  16   BCC $04:B5CC      ; When clear leave +$16 zero.
04:B5C8   8  16   LDA #$18
04:B5CA   8  16   STA $16           ; When set choose $18 for +$16.
04:B5CC   8  16   LDX #$0AE8        ; Start at $0AE8. The two further record bases are $0B08 and $0B28.
04:B5CF   8  16   LDY #$0000
04:B5D2   8  16   LSR $0000         ; For Y=0,1,2 test original bits 1,2,3 in order.
04:B5D5   8  16   BCC $04:B5E9      ; Skip writes to an unselected record.
04:B5D7   8  16   INC $0000,X       ; Increment its leading byte rather than forcing a fixed value.
04:B5DA   8  16   STZ $000A,X       ; Clear offsets $0A and $01.
04:B5DD   8  16   STZ $0001,X
04:B5E0   8  16   TYA
04:B5E1   8  16   STA $000B,X       ; Store the zero-based slot ordinal.
04:B5E4   8  16   LDA #$5D
04:B5E6   8  16   STA $0010,X       ; Write $5D at offset $10.
04:B5E9   8  16   REP #$21          ; Widen A and clear carry for the pointer increment.
04:B5EB  16  16   TXA
04:B5EC  16  16   ADC #$0020        ; Advance the absolute base by $0020.
04:B5EF  16  16   TAX
04:B5F0  16  16   SEP #$20          ; Restore byte A before the next record.
04:B5F2   8  16   INY
04:B5F3   8  16   CPY #$0003
04:B5F6   8  16   BNE $04:B5D2      ; Stop at exactly three iterations.
04:B5F8   8  16   SEP #$30          ; Restore both register widths to eight bits.
04:B5FA   8   8   RTS
```

### 04:B645

Select the ordinary descriptor, alternate character arm.

```asm
; Source    M   X   Instruction       Interpretation
04:B645   8   8   REP #$20          ; Always widen A for the pointer load, whether entered from byte setup or a wide recovery call. Index width is inherited.
04:B647  16   8   LDY $B6           ; With byte indexes, load only +$B6 into Y.
04:B649  16   8   BEQ $04:B650      ; A zero selector chooses the X entry.
04:B64B  16   8   LDA #$B40E        ; Load the alternate ordinary offset $B40E. Its first four bytes are signed center (0,+3) and half-extents (6,18).
04:B64E  16   8   BRA $04:B653      ; Skip the X immediate and share the word store.
```

### 04:B650

Select the ordinary X record and store the chosen pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:B650  16   8   LDA #$B404        ; Use $B404 for X, with center (0,-1) and half-extents (6,14).
04:B653  16   8   STA $20           ; Write the chosen word to +$20. The bank is supplied by the descriptor reader.
04:B655  16   8   SEP #$20          ; Return byte A even to callers that used a wide accumulator. Y still holds the selector.
04:B657   8   8   RTS
```

### 04:B658

Select the dash descriptor, alternate character arm.

```asm
; Source    M   X   Instruction       Interpretation
04:B658  16   8   REP #$20          ; The shown callers enter with wide A. REP also accepts a byte A caller. It leaves index width unchanged.
04:B65A  16   8   LDY $B6           ; Read the same character selector using byte Y.
04:B65C  16   8   BEQ $04:B663      ; Zero selects the X dash entry.
04:B65E  16   8   LDA #$B422        ; Use $B422 for the alternate character, with center (0,+10) and half-extents (6,11).
04:B661  16   8   BRA $04:B666      ; Join the common dash store.
```

### 04:B663

Select the X dash record and store the chosen pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:B663  16   8   LDA #$B418        ; Use $B418 for X, with center (0,+5) and half-extents (6,8).
04:B666  16   8   STA $20           ; Replace the whole pointer. The terrain bytes at offsets five through nine match the ordinary record for that character.
04:B668  16   8   SEP #$20          ; Restore byte A while retaining byte indexes.
04:B66A   8   8   RTS
```

### 04:8A4D

Install the dash descriptor during grounded dash setup.

```asm
; Source    M   X   Instruction       Interpretation
04:8A4D   8   8   REP #$20          ; Temporarily widen A for the speed word.
04:8A4F  16   8   LDA #$0375
04:8A52  16   8   STA $5C           ; Store $0375 as the dash speed reference.
04:8A54  16   8   JSR $B658         ; Choose the active descriptor. The helper returns in byte mode.
```

### 04:8A57

Resume byte-sized grounded setup after the selector.

```asm
; Source    M   X   Instruction       Interpretation
04:8A57   8   8   SEP #$20          ; The caller also enforces byte A.
04:8A59   8   8   LDA #$20
04:8A5B   8   8   STA $52           ; Store $20 in +$52 before the next service.
```

### 04:8ADB

Install the same descriptor during horizontal air dash setup.

```asm
; Source    M   X   Instruction       Interpretation
04:8ADB   8   8   REP #$20          ; Widen A while retaining byte indexes.
04:8ADD  16   8   LDA #$0375
04:8AE0  16   8   STA $5C           ; Keep the positive magnitude at +$5C.
04:8AE2  16   8   BIT $68
04:8AE4  16   8   BVS $04:8AE9      ; Keep it for right-facing movement, or load the negative counterpart for left.
04:8AE6  16   8   LDA #$FC8B
04:8AE9  16   8   STA $1A           ; Store signed horizontal speed.
04:8AEB  16   8   JSR $B658         ; Select the dash record, also returning with byte A.
```

### 04:8C24

Install the same descriptor during the upward dash setup.

```asm
; Source    M   X   Instruction       Interpretation
04:8C24   8   8   REP #$20          ; Prepare a pair of word stores.
04:8C26  16   8   LDA #$0375
04:8C29  16   8   STA $5C           ; Save the common dash speed reference.
04:8C2B  16   8   LDA #$D334
04:8C2E  16   8   STA $31           ; Store the pose word separately from the collision pointer.
04:8C30  16   8   JSR $B658         ; Use the same selector as horizontal and grounded dash.
```

### 04:8B80

Restore the ordinary descriptor during horizontal air dash recovery.

```asm
; Source    M   X   Instruction       Interpretation
04:8B80   8   8   REP #$20          ; Widen A to clear velocity words.
04:8B82  16   8   STZ $1A           ; Clear both components before collision selection.
04:8B84  16   8   STZ $1C
04:8B86  16   8   JSR $B645         ; Select the ordinary record with A wide. The selector restores byte mode.
```

### 04:8BD0

Restore the ordinary descriptor during upward dash recovery.

```asm
; Source    M   X   Instruction       Interpretation
04:8BD0   8   8   REP #$20          ; Widen A before the velocity reset.
04:8BD2  16   8   STZ $1A           ; Clear both components before the next descriptor change.
04:8BD4  16   8   STZ $1C
04:8BD6  16   8   JSR $B645         ; Use the same ordinary record as initialization.
```

### 04:89F6

Wall path interprets the returned sample after checking its own gate.

```asm
; Source    M   X   Instruction       Interpretation
04:89F6   8   8   LDA $8A
04:89F8   8   8   BNE $04:8A11      ; Nonzero +$8A skips the probe.
04:89FA   8   8   JSR $B513         ; Call the descriptor-based probe and receive the sample in A.
04:89FD   8   8   CMP #$3E          ; The caller overwrites the helper's comparison flags, checking $3E independently.
04:89FF   8   8   BNE $04:8A0A      ; Other values proceed to a $3F check.
04:8A01   8   8   LDA #$02
04:8A03   8   8   STA $26           ; Set +$26 to two before the special handler.
04:8A05   8   8   JSL $04D06F       ; Pass control to the separate $3E response.
04:8A09   8   8   RTS
```

### 04:8A0A

Separate the $3F action from ordinary wall continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:8A0A   8   8   CMP #$3F
04:8A0C   8   8   BNE $04:8A11      ; A different sample continues at $8A11.
04:8A0E   8   8   JMP $A85D         ; A $3F sample tail-calls $04:A85D.
```

### 04:B513

Compute a terrain point from the back half of the descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:B513   8   8   SEP #$20          ; Use byte A for the signed sample offsets.
04:B515   8   8   REP #$11          ; Widen both indexes and clear carry before the addition.
04:B517   8  16   LDX $20           ; Read the full data-bank-relative descriptor into X.
04:B519   8  16   LDA $0007,X       ; Fetch the horizontal extent at offset seven, equal to six for all four records.
04:B51C   8  16   ADC #$08          ; Add eight for a reach of fourteen pixels.
04:B51E   8  16   BIT $4F           ; Use bit 6 of +$4F for this wall path, independently of +$69.
04:B520   8  16   BVS $04:B525      ; Set keeps positive reach. Clear takes its 8-bit negative.
04:B522   8  16   EOR #$FF
04:B524   8  16   INC A
04:B525   8  16   CLC
04:B526   8  16   ADC $0005,X       ; Add the center at offset five, zero in these records.
04:B529   8  16   STA $29           ; Store the signed horizontal offset at +$29.
04:B52B   8  16   LDA $0006,X       ; Load the vertical center at offset six.
04:B52E   8  16   CLC
04:B52F   8  16   ADC $0008,X       ; Add the vertical extent at offset eight.
04:B532   8  16   SEC
04:B533   8  16   SBC $0009,X       ; Subtract the inset at offset nine.
04:B536   8  16   STA $2A           ; Write +8 pixels for X or +16 for the alternate character in either pose.
04:B538   8  16   JSR $B5AD         ; Obtain the map result or forced zero.
04:B53B   8  16   CMP #$3C          ; Compare against $3C without modifying A.
04:B53D   8  16   SEP #$10          ; Return with byte indexes and comparison flags intact.
04:B53F   8   8   RTS
```

### 04:B5AD

Admit the terrain sample only if the suppression bit is clear.

```asm
; Source    M   X   Instruction       Interpretation
04:B5AD   8  16   LDA $7E
04:B5AF   8  16   BIT #$10          ; Test bit 4 of +$7E.
04:B5B1   8  16   BNE $04:B5B8      ; The set bit bypasses the map service.
04:B5B3   8  16   JSL $04BE4F       ; Read the map through $04:BE4F, whose inner routine preserves the input status.
04:B5B7   8  16   RTS
```

### 04:B5B8

Return the suppressed sample.

```asm
; Source    M   X   Instruction       Interpretation
04:B5B8   8  16   LDA #$00          ; Return zero in the same byte-sized accumulator.
04:B5BA   8  16   RTS
```

## Sources

- `XSharpShared/Engine/Consts.cs`
- `XSharpShared/Engine/PlayerPhysicsProfile.cs`
- `XSharp/Engine/Entities/Player.cs`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-blizzard-buffalo.md`
- `docs/parity/native-code/x3/x3-vertical-dash.md`
- `docs/parity/native-code/x3/x3-air-dash.md`
- `tools/parity/test_x3_sigma_priority.py`

## Open questions

- Static review of the pinned X3 image. Data addresses use DBR $06 as established at startup ($00:8038 through $00:803B). No bank byte is encoded by the descriptor immediates. Alternate data-bank contexts, nonstandard index widths and external character-switch callers were not validated.
- The two-level entrance offsets do not encode full pointers. No local selector bounds check was found. The stage-zero, entrance-zero example was read directly. Legal stage and entrance ranges and the meanings of all other entrance bytes remain unresolved. The exceptional $18 route bypasses common initialization.
- The player records contain zero at offset four. Neither the wall sample nor the separately reviewed actor overlap establishes its meaning. The descriptor change does not by itself prove that both characters can reach every dash type.
- XSharpShared/Engine/Consts.cs defines HITBOX and DASHING_HITBOX with the same centers and half-extents as the two X records. Player.GetHitbox chooses these by movement or armor pose, while GetCollisionBox uses the profile. The base profile returns CollisionBox for GroundDashCollisionBox. These facts do not establish identical switch timing, alternate-character coverage, terrain sweep or runtime overlap results. No emulator or engine runs were made.
