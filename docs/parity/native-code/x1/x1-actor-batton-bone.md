# X1 — Batton Bone opening latch and shared effect countdown

X1 USA 1.0, header $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The bank $85 stage streams for $00..$0C contain 87 type-three records with ID $2D. Exactly 86 select Bone. Parameter $01 appears 61 times in stage $03, 12 in $0A and four in $0B. All nine stage $08 entries use $81, including index 14 at $85:9A87 (1637, 1104). The one zero-parameter sibling is at $85:8A90. The bit-7 vertical limit therefore distinguishes the stage $08 placements. Bone has an eight-count effect clock separate from its 20..23-update aim clock. It attempts an independent $10/$0C effect after movement, on timer expiry and during ascent. The range-exit update bypasses that clock. A full effect pool loses the attempt. On normal cooldown the local controller resets aim but retains the first-opening latch. Weapon contact tests the incoming +$0E byte after dispatch has cleared bit 7. The following visibility pass writes $81 or zero before a separate, wider live-area test. Queue saturation does not cancel $81. An actor that was visible can receive a last hit outside the live area, while a survivor already outside the smaller rectangle can skip contact on the next call. The placement counts describe ROM records, not simultaneous live actors. The USA 1.0 probe now reproduces 110 complete body records for the two cave approaches against the separate Rev 1 low-WRAM recording. The controlled approach to stage 03 marker 19 exercises both player-contact descriptors and a full effect pool.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Batton enemy direct page, $0E68 + $40*n | +$01 | 1 | Primary table byte offset. Even values $00, $02, $04 and $06 select initialization, waiting, pursuit and return. | `87:A07F`, `87:A130`, `87:A195`, `87:A0E5`, `87:A2A6`, `87:A395`, `87:A43C` |
| Batton enemy direct page, $0E68 + $40*n | +$02 | 1 | Secondary byte offset. Pursuit uses zero and two. Return uses zero, two and four. | `87:A197`, `87:A1AD`, `87:A1D2`, `87:A2BE`, `87:A334`, `87:A35F`, `87:A397` |
| Batton enemy direct page, $0E68 + $40*n | +$03 | 1 | Terrain-clear latch. A nonzero value skips the four probes until the exact ceiling transition clears it. | `87:A2EC`, `87:A326`, `87:A336` |
| Batton enemy direct page, $0E68 + $40*n | +$05 | 2 | Little-endian integer X. Used for home capture, distance comparisons and position copies to the effect pool. | `87:A164`, `87:A3DF`, `87:A3EE` |
| Batton enemy direct page, $0E68 + $40*n | +$08 | 2 | Little-endian integer Y. Fractional +$07 is excluded from the effect spawn coordinate and home distance. | `87:A168`, `87:A3E4`, `87:A413` |
| Batton enemy direct page, $0E68 + $40*n | +$0A | 1 | The parent ID is $2D. Do not confuse this field with child +$0A or the weapon attack column. | `80:D556` |
| Batton enemy direct page, $0E68 + $40*n | +$0B | 1 | Placed values are $00, $01 and $81. Bit 0 selects Bone setup and emission. The low nibble selects geometry. Bit 7 enables the vertical limit. The whole byte selects the lethal drop branch. | `87:A09E`, `87:A10D`, `87:A16C`, `87:A1BF`, `87:A1DF`, `87:A2AA`, `87:A2D7`, `87:A40B` |
| Batton enemy direct page, $0E68 + $40*n | +$0C | 2 | Placement state address in bank $7E. A zero word skips rearming. The common release leaves +$0B intact. | `82:838B`, `82:8394` |
| Batton enemy direct page, $0E68 + $40*n | +$0E | 1 | Before regular actor dispatch bit 7 is cleared. The weapon gate requires a nonzero remaining byte before the new presentation pass. | `80:D554`, `84:9B51`, `82:80D6`, `82:80DD` |
| Batton enemy direct page, $0E68 + $40*n | +$0F | 1 | Controller script flags. Bit 7 selects an opening or closing transition. Bit 1 can switch the script before a body-triggered return. | `87:A0D7`, `87:A1B7`, `87:A359`, `84:8F44` |
| Batton enemy direct page, $0E68 + $40*n | +$11 | 1 | Bits 1..3 are saved in +$36. Facing is bit 6, clear in the upper half of the direction table. | `87:A12A`, `87:A136`, `87:A0B3`, `87:A0BB`, `87:A261`, `87:A26A` |
| Batton enemy direct page, $0E68 + $40*n | +$13 | 1 | Script duration in controller advances. Selection writes it and the subsequent explicit advance decrements it. | `84:8F3E`, `84:8EEE` |
| Batton enemy direct page, $0E68 + $40*n | +$1A | 2 | Signed horizontal velocity in units of 1/256 pixel per update. Return after contact does not explicitly clear this word. | `87:A1F3`, `87:A24A`, `87:A27B`, `87:A29B`, `87:A446` |
| Batton enemy direct page, $0E68 + $40*n | +$1C | 2 | Signed upward velocity in units of 1/256 pixel per update. All three return causes load $0280 before the next vertical-only call. | `87:A0F2`, `87:A1F5`, `87:A28A`, `87:A2A0`, `87:A44B` |
| Batton enemy direct page, $0E68 + $40*n | +$20 | 2 | Bank $86 collision-record offset. Bone uses $CF0F while closed and $CF19 during flight. The first four bytes are signed X and Y offsets then unsigned radii. | `87:A17E`, `87:A1F1`, `87:A37A` |
| Batton enemy direct page, $0E68 + $40*n | +$26 | 1 | Contact damage initialized to one. | `87:A146` |
| Batton enemy direct page, $0E68 + $40*n | +$27 | 1 | Low seven bits are HP, initially two. After a lethal hit the high flag can remain set while these bits are zero. | `87:A084`, `87:A08E`, `87:A13E`, `84:9B49`, `84:9E94`, `84:9EA2` |
| Batton enemy direct page, $0E68 + $40*n | +$28 | 1 | Resistance row. Bone writes one at spawn, flight entry and ceiling contact. | `87:A134`, `87:A1D6`, `87:A34B`, `84:9E1E` |
| Batton enemy direct page, $0E68 + $40*n | +$30 | 1 | Nonzero suppresses the shared weapon scan. Bone clears the byte on initialization. | `87:A12C`, `84:9B4D` |
| Batton enemy direct page, $0E68 + $40*n | +$33 | 2 | Shared unsigned countdown word. One at initialization, 600 on flight entry and 60 on closing completion. | `87:A162`, `87:A1DD`, `87:A23A`, `87:A366`, `87:A38D` |
| Batton enemy direct page, $0E68 + $40*n | +$35 | 1 | Nonzero enables player contact handling. Stores the player low seven HP bits before the contact call. | `87:A142`, `87:A0BD`, `87:A0C6`, `87:A0D3` |
| Batton enemy direct page, $0E68 + $40*n | +$36 | 1 | Attribute mask saved from +$11 and merged back on the no-hit path. | `87:A13A`, `87:A0B7` |
| Batton enemy direct page, $0E68 + $40*n | +$37 | 1 | Aim update counter. Starts at one and is reloaded from +$38 each time a new direction is sampled. | `87:A158`, `87:A240`, `87:A246`, `87:A3A1` |
| Batton enemy direct page, $0E68 + $40*n | +$38 | 1 | Aim interval of 20..23 controller updates, calculated from the slot address shifted right by five plus the logic clock modulo four. | `87:A244`, `87:A3C3` |
| Batton enemy direct page, $0E68 + $40*n | +$39 | 1 | Current unscaled direction sector. The velocity index multiplies it by four. | `87:A254`, `87:A3C5` |
| Batton enemy direct page, $0E68 + $40*n | +$3A | 1 | Bone effect counter. Starts at eight. The pursuit and ascent paths share it. Neither the attempt outcome nor the cooldown reset seeds a fresh interval. | `87:A150`, `87:A2B0`, `87:A2B6`, `87:A2DD`, `87:A2E3` |
| Batton enemy direct page, $0E68 + $40*n | +$3B | 1 | Zero allows an initial extra opening. One remembers that opening across the local cooldown reset. $80 selects the terrain bypass on out-of-range return. | `87:A14C`, `87:A1BB`, `87:A1C7`, `87:A2E8`, `87:A442` |
| Batton enemy direct page, $0E68 + $40*n | +$3C | 2 | Saved integer home X used for the 296-pixel inclusive limit. | `87:A166`, `87:A218` |
| Batton enemy direct page, $0E68 + $40*n | +$3E | 2 | Saved integer home Y used for the 192-pixel inclusive limit if bit 7 is set. | `87:A16A`, `87:A223` |
| Effect record, $1928 + $20*n, n = 0..30 | +$00 | 2 | The first two bytes must be zero together. Allocation then increments the low activity byte and first dispatch increments the high phase byte. | `82:82D8`, `87:A3D0`, `82:EDA2` |
| Effect record, $1928 + $20*n, n = 0..30 | +$02 | 1 | Effect substate. Zero leads to the ordinary expiry handler. The shared retirement path clears this field. | `82:EDD2`, `82:839C` |
| Effect record, $1928 + $20*n, n = 0..30 | +$05 | 2 | Integer X copied from the parent at the moment of the attempt. | `87:A3E1` |
| Effect record, $1928 + $20*n, n = 0..30 | +$08 | 2 | Integer Y copied after vertical movement on the ascent path. | `87:A3E6` |
| Effect record, $1928 + $20*n, n = 0..30 | +$0A | 1 | Type $10, dispatched through a program-bank table distinct from the enemy directory. | `87:A3D5`, `80:D36B` |
| Effect record, $1928 + $20*n, n = 0..30 | +$0B | 1 | Parameter $0C. Multiplication by four selects metadata offset $30. | `87:A3DA`, `82:EDA4`, `82:EDA8` |
| Normal data bank $86, base $EE37 | +$00 | 4 | Direction record stride in bytes. Each record holds a signed horizontal word then a signed upward word. The 32 checked pairs range from -512 to 512 before halving. | `87:A256`, `87:A257`, `87:A26E`, `87:A27D` |
| Normal data bank $86, base $EF37 | +$02 | 2 | Row-one relative word $0046. Adding the attack column selects the damage byte starting at $86:EF7D. | `84:9E25`, `84:9E29`, `84:9E40` |
| Batton enemy direct page, $0E68 + $40*n | +$12 | 1 | Presentation queue byte offset. Bone initializes four, selecting the word at $82:80EE. | `87:A14A`, `82:80E1` |
| Low WRAM mirror | $00EA | 1 | Queue length in word entries. Capacity is 32. The count gates the list write, independently of the actor visibility byte. | `82:8135`, `82:8146` |
| Low WRAM mirror | $09E0 | 64 | Queue of up to 32 little-endian direct-page addresses for selector four. | `82:8141` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Parent selector $04 picks the queue with count $00EA. |
| `80:F94D` | `A8 FA` | `80` | `80:FAA8` | `80:D55A` | Enemy $2D word at $80:F8F3 + $5A. |
| `87:A105` | `0D A1` | `87` | `87:A10D` | `87:A081` | Primary offset $00 initializes the selected variant. |
| `87:A107` | `89 A1` | `87` | `87:A189` | `87:A081` | Offset $02 waits for horizontal proximity. |
| `87:A109` | `AD A1` | `87` | `87:A1AD` | `87:A081` | Offset $04 dispatches the pursuit phase. |
| `87:A10B` | `BE A2` | `87` | `87:A2BE` | `87:A081` | Offset $06 dispatches the return phase. |
| `87:A1B3` | `B7 A1` | `87` | `87:A1B7` | `87:A1AF` | Pursuit phase zero handles the opening latch. |
| `87:A1B5` | `07 A2` | `87` | `87:A207` | `87:A1AF` | Pursuit phase two handles active flight. |
| `87:A2C4` | `CA A2` | `87` | `87:A2CA` | `87:A2C0` | Return phase zero moves vertically and advances the effect timer. |
| `87:A2C6` | `59 A3` | `87` | `87:A359` | `87:A2C0` | Return phase two waits for the closing marker. |
| `87:A2C8` | `8B A3` | `87` | `87:A38B` | `87:A2C0` | Return phase four counts the cooldown. |
| `80:F3EF` | `A7 F4` | `80` | `80:F4A7` | `80:D36F` | Effect $10 indexes $80:F3CF plus $20. |
| `82:EDD7` | `DF ED` | `82` | `82:EDDF` | `82:EDD4` | Child +$02 zero selects the ordinary effect completion path. |
| `80:FAA9` | `7F A0 87` | encoded | `87:A07F` | `80:FAA8` | Shared Batton controller. |
| `87:A089` | `43 9B 84` | encoded | `84:9B43` | `87:A088` | Parent weapon pass. |
| `87:A099` | `87 83 82` | encoded | `82:8387` | `87:A098` | Lethal release preserves the parameter used for the drop. |
| `87:A0AA` | `7F A3 84` | encoded | `84:A37F` | `87:A0A9` | Invoke the row selected by the parameter. |
| `87:A0CB` | `03 9B 84` | encoded | `84:9B03` | `87:A0CA` | Player contact is separate from weapons. |
| `87:A0F7` | `B4 80 82` | encoded | `82:80B4` | `87:A0F6` | Update the narrower visibility gate before the wider retirement test. |
| `87:A0FB` | `6E 80 82` | encoded | `82:806E` | `87:A0FA` | Test the new origin after contact handling. |
| `87:A101` | `87 83 82` | encoded | `82:8387` | `87:A100` | Out-of-range release. |
| `87:A15B` | `AE A3` | `87` | `87:A3AE` | `87:A15A` | Initial aim cadence. |
| `87:A18E` | `41 FC 82` | encoded | `82:FC41` | `87:A18D` | Integer position proximity test with X set to two and Y to zero. |
| `87:A1A9` | `EA 8E 84` | encoded | `84:8EEA` | `87:A1A8` | Advance on the Bone wake pass. |
| `87:A1CA` | `07 8F 84` | encoded | `84:8F07` | `87:A1C9` | Select the first Bone opening script. |
| `87:A1CE` | `02 A2` | `87` | `87:A202` | `87:A1CD` | Opening selection immediately reaches the advance call. |
| `87:A203` | `EA 8E 84` | encoded | `84:8EEA` | `87:A202` | Advance the current script countdown. |
| `87:A22B` | `EC A3 87` | encoded | `87:A3EC` | `87:A22A` | Test optional vertical and mandatory horizontal limits. |
| `87:A22F` | `38 A4` | `87` | `87:A438` | `87:A22E` | Translate a nonzero distance result into terrain-bypassing return. |
| `87:A251` | `7C A0 84` | encoded | `84:A07C` | `87:A250` | Select a direction from the two integer positions. |
| `87:A28F` | `0A 82 82` | encoded | `82:820A` | `87:A28E` | Integrate the two signed velocity components. |
| `87:A297` | `AA A2` | `87` | `87:A2AA` | `87:A296` | A normal pursuit movement feeds the effect countdown. |
| `87:A2B9` | `C8 A3` | `87` | `87:A3C8` | `87:A2B8` | Attempt a child after the pursuit-side countdown expires. |
| `87:A2D4` | `5D 82 82` | encoded | `82:825D` | `87:A2D3` | Vertical motion only during return. |
| `87:A2E6` | `C8 A3` | `87` | `87:A3C8` | `87:A2E5` | Attempt the same child after ascent. |
| `87:A329` | `BE 91 84` | encoded | `84:91BE` | `87:A328` | World contact update after terrain clearance. |
| `87:A3A4` | `AE A3` | `87` | `87:A3AE` | `87:A3A3` | Cooldown exit recalculates the aim period. |
| `87:A3CB` | `D3 82 82` | encoded | `82:82D3` | `87:A3CA` | Choose the first free effect word. |
| `80:F4A8` | `9E ED 82` | encoded | `82:ED9E` | `80:F4A7` | Effect $10 initialization and continuation. |
| `82:EDE4` | `98 83 82` | encoded | `82:8398` | `82:EDE3` | Ordinary child retirement does not release a placement. |
| `82:EDF2` | `B4 80 82` | encoded | `82:80B4` | `82:EDF1` | Presentation for an active child with parameter $0C. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | First overlapping shot leaves the scan via this bank-local jump. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DD51` | `035D51` | `82:EDA9`, `82:EDC6`, `82:EDCB`, `82:EDC1` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:DD21`, first byte index 48. Small effect $10/$0C at $86:DD51 (file $035D51). Resource lookup index, script group, selector and presentation index. The observed fetch order is 0,3,1,2. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Ordinary enemy pass establishes the direct page used by the Batton controller.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD               ; D selects the enemy record.
80:D506  16   8   SEP #$30          ; Normalize register widths to eight bits before dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip an inactive record.
80:D50C   8   8   JSR $D546         ; Dispatch this actor before advancing the pool cursor.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; The stride is $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; The exclusive end at $1228 gives fifteen enemy slots.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Use the actor ID to reach the Batton veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the integer X word at +$22.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y at +$24.
80:D550  16   8   SEP #$20          ; Return to byte A. X and Y are already bytes on this pass.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of +$0E before the controller tests weapons.
80:D556   8   8   LDA $0A           ; Load the enemy selector from +$0A.
80:D558   8   8   ASL A             ; ID $2D gives byte offset $5A.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Indirect jump via the program-bank word at $80:F94D.
```

### 80:FAA8

Enemy $2D has one long call for both variants.

```asm
; Source    M   X   Instruction       Interpretation
80:FAA8   8   8   JSL $87A07F       ; The parameter in +$0B distinguishes the observed variants inside the controller.
80:FAAC   8   8   RTS               ; Return to the scanner. The next occupied slot starts with another width reset.
```

### 87:A07F

Run the current state, then resolve weapon contact before camera retirement.

```asm
; Source    M   X   Instruction       Interpretation
87:A07F   8   8   LDX $01           ; Load an unscaled even offset from the enemy record.
87:A081   8   8   JSR ($A105,X)     ; Four adjacent program-bank words select initialization, waiting, pursuit or return.
87:A084   8   8   LDA $27
87:A086   8   8   BEQ $87:A0F6      ; A zero HP byte bypasses both contact passes.
87:A088   8   8   JSL $849B43       ; The shared weapon service scans the moved actor before the current presentation and proximity calls.
87:A08C   8   8   BEQ $87:A0B7      ; A zero result goes to the ordinary attribute restoration path.
87:A08E   8   8   LDA $27
87:A090   8   8   AND #$7F          ; Test only the low seven HP bits after a reported hit.
87:A092   8   8   BNE $87:A0AF      ; Nonzero remaining HP reaches the surviving-hit path.
87:A094   8   8   JSL $84A4AB       ; Invoke the death-effect service.
87:A098   8   8   JSL $828387       ; Release the placement and clear the live slot. This helper returns with 16-bit indexes.
```

### 87:A09C

The drop selector is read after the slot clear.

```asm
; Source    M   X   Instruction       Interpretation
87:A09C   8  16   SEP #$10          ; Restore 8-bit indexes after the placement service.
87:A09E   8   8   LDA $0B           ; The service preserves +$0B. This test reads the whole parameter byte.
87:A0A0   8   8   BEQ $87:A0A7      ; Only a zero parameter selects the sibling row.
87:A0A2   8   8   LDA #$01          ; Both placed Bone values $01 and $81 select row one.
87:A0A4   8   8   JMP $A0A9         ; Jump to the shared drop call.
```

### 87:A0A7

Finish the lethal branch without a second camera retirement.

```asm
; Source    M   X   Instruction       Interpretation
87:A0A7   8   8   LDA #$06          ; The zero-parameter sibling enters here with row six.
87:A0A9   8   8   JSL $84A37F       ; Bone enters here with row one. A row selects a distribution, not a guaranteed item.
87:A0AD   8   8   BRA $87:A104      ; Bypass the later body contact and presentation path.
```

### 87:A0AF

Surviving hits clear the saved attribute bits for this pass.

```asm
; Source    M   X   Instruction       Interpretation
87:A0AF   8   8   LDA #$F1
87:A0B1   8   8   AND $11
87:A0B3   8   8   STA $11           ; Clear bits 1 through 3 of +$11 using mask $F1.
87:A0B5   8   8   BRA $87:A0BD      ; Continue at the common player contact gate.
```

### 87:A0B7

Compare player HP around the body-contact call.

```asm
; Source    M   X   Instruction       Interpretation
87:A0B7   8   8   LDA $36
87:A0B9   8   8   ORA $11
87:A0BB   8   8   STA $11           ; When no hit was reported, merge the saved bits in +$36 into +$11.
87:A0BD   8   8   LDA $35
87:A0BF   8   8   BEQ $87:A0F6      ; Zero at +$35 bypasses the body check.
87:A0C1   8   8   LDA $0BCF
87:A0C4   8   8   AND #$7F
87:A0C6   8   8   STA $35           ; Save the low seven bits of the current player HP byte.
87:A0C8   8   8   BEQ $87:A0D7      ; A zero snapshot enters the return setup directly.
87:A0CA   8   8   JSL $849B03       ; Run the player-contact helper separately from the weapon scan.
87:A0CE   8   8   LDA $0BCF
87:A0D1   8   8   AND #$7F
87:A0D3   8   8   CMP $35           ; Compare the new seven-bit HP value against the saved one.
87:A0D5   8   8   BPL $87:A0F6      ; A nonnegative difference bypasses the return setup. Both operands are in 0..127.
```

### 87:A0D7

Body-triggered return preserves the old horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
87:A0D7   8   8   LDA $0F
87:A0D9   8   8   AND #$02
87:A0DB   8   8   BEQ $87:A0E3      ; Skip the optional selector change if flag bit 1 is clear.
87:A0DD   8   8   LDA #$02
87:A0DF   8   8   JSL $848F07       ; Select script two on the flagged path.
87:A0E3   8   8   LDA #$06
87:A0E5   8   8   STA $01           ; Request return state $06.
87:A0E7   8   8   LDA #$01
87:A0E9   8   8   STA $37           ; Reset the aim countdown to one.
87:A0EB   8   8   STZ $02           ; Clear return phase, leaving the local opening latch and stored X velocity untouched.
87:A0ED   8   8   REP #$20          ; Use a word store for upward speed.
87:A0EF  16   8   LDA #$0280
87:A0F2  16   8   STA $1C           ; Set +$1C to $0280. The first vertical integration occurs on a later return dispatch.
87:A0F4  16   8   SEP #$20
```

### 87:A0F6

Update presentation before testing the wider live area.

```asm
; Source    M   X   Instruction       Interpretation
87:A0F6   8   8   JSL $8280B4       ; Refresh the actor visibility byte and queue eligible presentation.
87:A0FA   8   8   JSL $82806E       ; Test the current integer origin against the foreground camera.
87:A0FE   8   8   BCC $87:A104      ; Carry clear stays live.
87:A100   8   8   JSL $828387       ; Carry set invokes the rearming release service.
```

### 87:A104

Common long return.

```asm
; Source    M   X   Instruction       Interpretation
87:A104   8   8   RTL               ; The in-range path has byte indexes. The release path can arrive with 16-bit indexes. RTL has no width-dependent operand.
```

### 87:A10D

Bit zero selects the Bone initialization path.

```asm
; Source    M   X   Instruction       Interpretation
87:A10D   8   8   LDA $0B
87:A10F   8   8   AND #$01          ; Test only the low bit. The observed parameters are $00, $01 and $81.
87:A111   8   8   BNE $87:A11C      ; An odd parameter selects the explicit Bone path at $87:A11C.
87:A113   8   8   JSL $82827D       ; The sibling loads the generic enemy record.
87:A117   8   8   STZ $28           ; Clear the closed sibling resistance selector.
87:A119   8   8   JMP $A136         ; Rejoin the common HP and timer setup.
```

### 87:A11C

Initialize Bone and the persistent per-slot countdowns.

```asm
; Source    M   X   Instruction       Interpretation
87:A11C   8   8   LDA #$4B
87:A11E   8   8   STA $16           ; Use assembly selector $4B.
87:A120   8   8   LDA $7F824A
87:A124   8   8   STA $18           ; Copy the resident resource slot byte for index $4A.
87:A126   8   8   LDA $7F834A
87:A12A   8   8   STA $11           ; Copy the matching attribute byte.
87:A12C   8   8   STZ $30           ; Clear the contact-inhibit byte.
87:A12E   8   8   LDA #$02
87:A130   8   8   STA $01           ; Select waiting state $02.
87:A132   8   8   LDA #$01
87:A134   8   8   STA $28           ; Use resistance row one while still closed.
87:A136   8   8   LDA $11
87:A138   8   8   AND #$0E
87:A13A   8   8   STA $36           ; Save bits 1..3 for the no-hit path.
87:A13C   8   8   LDA #$02
87:A13E   8   8   STA $27           ; Both variants start with two HP.
87:A140   8   8   LDA #$FF
87:A142   8   8   STA $35           ; Seed the body check with a nonzero sentinel.
87:A144   8   8   LDA #$01
87:A146   8   8   STA $26           ; Set contact damage to one.
87:A148   8   8   LDA #$04
87:A14A   8   8   STA $12
87:A14C   8   8   STZ $3B           ; Clear the opening latch only on this initialization path in the reviewed controller.
87:A14E   8   8   LDA #$08
87:A150   8   8   STA $3A           ; Seed the Bone effect countdown with eight.
87:A152   8   8   LDA #$01
87:A154   8   8   STA $2F
87:A156   8   8   LDA #$01
87:A158   8   8   STA $37           ; Seed the independent aim countdown with one.
87:A15A   8   8   JSR $A3AE         ; Compute the interval from the direct-page address and logic counter.
```

### 87:A15D

Store the integer home position and select the closed collision record.

```asm
; Source    M   X   Instruction       Interpretation
87:A15D   8   8   REP #$20          ; Use word loads and stores while indexes remain bytes.
87:A15F  16   8   LDA #$0001
87:A162  16   8   STA $33           ; Initialize the shared timer word to one.
87:A164  16   8   LDA $05
87:A166  16   8   STA $3C           ; Copy the integer X word into the home field.
87:A168  16   8   LDA $08
87:A16A  16   8   STA $3E           ; Copy the integer Y word.
87:A16C  16   8   LDA $0B
87:A16E  16   8   AND #$000F        ; Here the test uses the low nibble rather than bit zero alone.
87:A171  16   8   BNE $87:A17B      ; A nonzero low nibble selects the Bone closed record.
87:A173  16   8   LDA #$CEFB
87:A176  16   8   STA $20           ; The zero-nibble sibling uses $CEFB.
87:A178  16   8   JMP $A180         ; Skip the Bone pointer write.
```

### 87:A17B

Closed Bone uses record $86:CF0F.

```asm
; Source    M   X   Instruction       Interpretation
87:A17B  16   8   LDA #$CF0F
87:A17E  16   8   STA $20           ; Store $CF0F in +$20 on initialization. Under DBR $86 the first four bytes give center (0,−4) and half extents (7,12). Previous visibility gates contact until the next visit.
87:A180  16   8   SEP #$20          ; Restore byte A.
87:A182   8   8   LDA #$00
87:A184   8   8   JSL $848F07       ; Select the closed script without an explicit advance in this initialization branch.
87:A188   8   8   RTS
```

### 87:A189

Waiting compares horizontal integer separation only.

```asm
; Source    M   X   Instruction       Interpretation
87:A189   8   8   LDX #$02          ; X is the word-table byte offset two, selecting 128 at $86:E47D.
87:A18B   8   8   LDY #$00          ; Y zero suppresses the second distance test.
87:A18D   8   8   JSL $82FC41       ; The proximity helper subtracts integer X words and tests the absolute difference.
87:A191   8   8   BNE $87:A1A8      ; Separation at least 128 advances the existing script without changing state.
87:A193   8   8   LDA #$04
87:A195   8   8   STA $01           ; Inside the threshold request state four.
87:A197   8   8   STZ $02           ; Start the opening phase at zero.
87:A199   8   8   LDA $0B
87:A19B   8   8   AND #$01
87:A19D   8   8   BNE $87:A1A8      ; Odd parameters reach the existing-script advance even on a successful wake.
87:A19F   8   8   LDA #$01
87:A1A1   8   8   JSL $848F07       ; Only the sibling selects script one here.
87:A1A5   8   8   JMP $A1AC         ; The sibling skips the advance.
```

### 87:A1A8

Bone wake advances the outgoing script.

```asm
; Source    M   X   Instruction       Interpretation
87:A1A8   8   8   JSL $848EEA       ; This call runs for a successful Bone wake as well as an unsuccessful proximity test.
87:A1AC   8   8   RTS               ; Return to the common weapon gate.
```

### 87:A1AD

Pursuit is split into opening and active flight.

```asm
; Source    M   X   Instruction       Interpretation
87:A1AD   8   8   LDX $02
87:A1AF   8   8   JSR ($A1B3,X)     ; Use +$02 as an unscaled byte offset into two program-bank words.
87:A1B2   8   8   RTS
```

### 87:A1B7

The first Bone opening selects script one and immediately advances it.

```asm
; Source    M   X   Instruction       Interpretation
87:A1B7   8   8   LDA $0F
87:A1B9   8   8   BPL $87:A202      ; While flag bit 7 is clear, advance the current script.
87:A1BB   8   8   LDA $3B
87:A1BD   8   8   BNE $87:A1D0      ; Any nonzero +$3B skips this extra opening, even if it was left over from an earlier cycle.
87:A1BF   8   8   LDA $0B
87:A1C1   8   8   AND #$01
87:A1C3   8   8   BEQ $87:A1D0      ; The sibling also skips the Bone-only branch.
87:A1C5   8   8   LDA #$01
87:A1C7   8   8   STA $3B           ; Latch the first opening with value one.
87:A1C9   8   8   JSL $848F07       ; A still holds one when selecting the new script.
87:A1CD   8   8   JMP $A202         ; Jump to the advance call at $87:A202 on the same pass.
```

### 87:A1D0

Start active flight and install a 600-update timer.

```asm
; Source    M   X   Instruction       Interpretation
87:A1D0   8   8   LDA #$02
87:A1D2   8   8   STA $02           ; Set pursuit phase two.
87:A1D4   8   8   LDA #$01
87:A1D6   8   8   STA $28           ; Select resistance row one.
87:A1D8   8   8   REP #$20          ; Use word A for the timer and collision pointer.
87:A1DA  16   8   LDA #$0258
87:A1DD  16   8   STA $33           ; Write $0258. The first decrement comes on an active pursuit pass.
87:A1DF  16   8   LDA $0B
87:A1E1  16   8   AND #$000F
87:A1E4  16   8   BNE $87:A1EE      ; A nonzero low nibble selects the Bone flight box.
87:A1E6  16   8   LDA #$CF05
87:A1E9  16   8   STA $20           ; Zero selects the sibling flight record.
87:A1EB  16   8   JMP $A1F3         ; Both variants then clear both velocity words.
```

### 87:A1EE

Bone changes to the flight record before the first movement.

```asm
; Source    M   X   Instruction       Interpretation
87:A1EE  16   8   LDA #$CF19
87:A1F1  16   8   STA $20           ; Store $CF19 in +$20. Center (0,−7) and half extents (7,10) are used during the same visit, 29 in the mine or 186 and 273 in the cave.
87:A1F3  16   8   STZ $1A           ; Clear horizontal velocity.
87:A1F5  16   8   STZ $1C           ; Clear vertical velocity.
87:A1F7  16   8   SEP #$20          ; Return to byte A.
87:A1F9   8   8   LDA #$02
87:A1FB   8   8   JSL $848F07       ; Select script two.
87:A1FF   8   8   JMP $A206         ; Skip $87:A202. No flight movement or effect countdown occurs in this entry branch.
```

### 87:A202

Advance the current opening script or return after flight entry.

```asm
; Source    M   X   Instruction       Interpretation
87:A202   8   8   JSL $848EEA       ; The script service decrements the remaining byte immediately, including after the first Bone selector-one call.
87:A206   8   8   RTS               ; Flight entry joins here after selecting script two.
```

### 87:A207

Pursuit checks home distance before timer, aim and emission.

```asm
; Source    M   X   Instruction       Interpretation
87:A207   8   8   LDA $0B
87:A209   8   8   AND #$01
87:A20B   8   8   BNE $87:A210      ; Bone parameters skip the sibling callback.
87:A20D   8   8   JSR $A452
87:A210   8   8   REP #$20
87:A212  16   8   LDA #$0128
87:A215  16   8   STA $0000         ; Write the horizontal distance threshold, $0128 or 296 integer pixels.
87:A218  16   8   LDA $3C
87:A21A  16   8   STA $0002         ; Pass the saved home X.
87:A21D  16   8   LDA #$00C0
87:A220  16   8   STA $0004         ; Set the optional vertical distance threshold to $00C0 or 192 pixels.
87:A223  16   8   LDA $3E
87:A225  16   8   STA $0008         ; Pass home Y.
87:A228  16   8   SEP #$20
87:A22A   8   8   JSL $87A3EC       ; Return zero for in-range, one for a crossed limit.
87:A22E   8   8   JSR $A438         ; Call the return helper with the distance result still in Z.
87:A231   8   8   BEQ $87:A238      ; A zero result reaches the 16-bit timer.
87:A233   8   8   REP #$20          ; The limit exit widens A and goes straight to the width cleanup.
87:A235  16   8   JMP $A2BB         ; This exit skips movement and also skips the +$3A decrement.
```

### 87:A238

Count pursuit updates and retarget on expiration of an independent byte.

```asm
; Source    M   X   Instruction       Interpretation
87:A238   8   8   REP #$20
87:A23A  16   8   DEC $33           ; Decrement the word timer before testing the aim byte.
87:A23C  16   8   SEP #$20
87:A23E   8   8   BEQ $87:A299      ; Zero selects timeout return. SEP changed the width without replacing Z.
87:A240   8   8   DEC $37           ; Decrement the current aim countdown.
87:A242   8   8   BNE $87:A28E      ; A nonzero remainder integrates the previous velocities.
87:A244   8   8   LDA $38
87:A246   8   8   STA $37           ; Reload the period of 20..23 from +$38.
87:A248   8   8   REP #$20
87:A24A  16   8   STZ $1A           ; Clear both velocity words before calculating a new sector.
87:A24C  16   8   STZ $1C
87:A24E  16   8   SEP #$20
87:A250   8   8   JSL $84A07C       ; Use the integer actor-to-player aim helper at $84:A07C.
87:A254   8   8   STA $39           ; Save the unscaled sector.
87:A256   8   8   ASL A
87:A257   8   8   ASL A
87:A258   8   8   TAX               ; Two shifts give a four-byte velocity-record offset.
87:A259   8   8   CMP #$40
87:A25B   8   8   BMI $87:A266      ; For a sector below sixteen, set facing bit $40.
87:A25D   8   8   LDA $11
87:A25F   8   8   AND #$BF
87:A261   8   8   STA $11           ; For the upper half clear that bit.
87:A263   8   8   JMP $A26C         ; Both paths read the same velocity table.
```

### 87:A266

Read the horizontal signed velocity for the selected sector.

```asm
; Source    M   X   Instruction       Interpretation
87:A266   8   8   LDA $11
87:A268   8   8   ORA #$40
87:A26A   8   8   STA $11           ; Set facing bit $40 for the lower half.
87:A26C   8   8   REP #$20          ; Use word A with byte X.
87:A26E  16   8   LDA $EE37,X       ; Read the signed horizontal component at $86:EE37 + 4*sector under the normal data bank.
87:A271  16   8   BPL $87:A27A      ; Nonnegative words need only a logical shift.
87:A273  16   8   LSR A
87:A274  16   8   ORA #$F000        ; For the checked range -512..512, the OR after LSR produces signed floor division by two.
87:A277  16   8   JMP $A27B         ; Join the word store.
```

### 87:A27A

Read the vertical component two bytes after the horizontal word.

```asm
; Source    M   X   Instruction       Interpretation
87:A27A  16   8   LSR A             ; Halve a nonnegative horizontal value.
87:A27B  16   8   STA $1A           ; Store the signed X speed.
87:A27D  16   8   LDA $EE39,X       ; Read the signed upward component.
87:A280  16   8   BPL $87:A289      ; A nonnegative word uses the single shift branch.
87:A282  16   8   LSR A
87:A283  16   8   ORA #$F000        ; Supply high bits after shifting negative values.
87:A286  16   8   JMP $A28A         ; Join the Y velocity store.
```

### 87:A289

Integrate and then run the Bone countdown.

```asm
; Source    M   X   Instruction       Interpretation
87:A289  16   8   LSR A             ; Shift the nonnegative vertical component.
87:A28A  16   8   STA $1C           ; Store upward speed.
87:A28C  16   8   SEP #$20          ; Use byte A on both movement paths.
87:A28E   8   8   JSL $82820A       ; Integrate both coordinates. The no-retarget branch also joins here.
87:A292   8   8   JSL $848EEA       ; Advance the current script.
87:A296   8   8   JMP $A2AA         ; The next countdown sees the updated integer position.
```

### 87:A299

Pursuit timeout requests upward return without integrating it yet.

```asm
; Source    M   X   Instruction       Interpretation
87:A299   8   8   REP #$20          ; Enter from the timer check with byte A, then widen for word velocities.
87:A29B  16   8   STZ $1A           ; Clear horizontal speed.
87:A29D  16   8   LDA #$0280
87:A2A0  16   8   STA $1C           ; Use positive $0280 as upward speed.
87:A2A2  16   8   SEP #$20
87:A2A4   8   8   LDA #$06
87:A2A6   8   8   STA $01           ; Select return state six.
87:A2A8   8   8   STZ $02           ; Clear the phase. Fall through to the same Bone countdown as a movement update.
```

### 87:A2AA

One Bone-only countdown runs after movement or pursuit timeout.

```asm
; Source    M   X   Instruction       Interpretation
87:A2AA   8   8   LDA $0B
87:A2AC   8   8   AND #$01
87:A2AE   8   8   BEQ $87:A2BB      ; Even parameters bypass this clock.
87:A2B0   8   8   DEC $3A           ; Decrement the same +$3A used during ascent.
87:A2B2   8   8   BNE $87:A2BB      ; A nonzero remainder skips allocation.
87:A2B4   8   8   LDA #$08
87:A2B6   8   8   STA $3A           ; Reload eight before attempting allocation, including when the pool will be full.
87:A2B8   8   8   JSR $A3C8         ; Attempt one type $10, parameter $0C effect.
87:A2BB   8   8   SEP #$20          ; The range exit arrives here with 16-bit A. This block reaches it with 8-bit A. SEP normalizes both.
87:A2BD   8   8   RTS
```

### 87:A2BE

Return selects upward motion, closing or cooldown.

```asm
; Source    M   X   Instruction       Interpretation
87:A2BE   8   8   LDX $02
87:A2C0   8   8   JSR ($A2C4,X)     ; Dispatch phase bytes $00, $02 and $04 via the words at $87:A2C4..A2C9.
87:A2C3   8   8   RTS
```

### 87:A2CA

Return continues the existing Bone clock after moving vertically.

```asm
; Source    M   X   Instruction       Interpretation
87:A2CA   8   8   LDA $0B
87:A2CC   8   8   AND #$01
87:A2CE   8   8   BNE $87:A2D3      ; Odd parameters bypass the sibling callback.
87:A2D0   8   8   JSR $A452
87:A2D3   8   8   JSL $82825D       ; Integrate only the vertical velocity. No horizontal displacement is applied by this helper.
87:A2D7   8   8   LDA $0B
87:A2D9   8   8   AND #$01
87:A2DB   8   8   BEQ $87:A2E8      ; Even parameters skip the spawn countdown.
87:A2DD   8   8   DEC $3A           ; Decrement the same byte without reloading it on state entry.
87:A2DF   8   8   BNE $87:A2E8      ; A nonzero result skips the attempt.
87:A2E1   8   8   LDA #$08
87:A2E3   8   8   STA $3A           ; Reset the period before requesting a slot.
87:A2E5   8   8   JSR $A3C8         ; Copy the position after vertical movement and before the world-contact decision.
```

### 87:A2E8

Normal return requires four empty samples before testing for an exact ceiling result.

```asm
; Source    M   X   Instruction       Interpretation
87:A2E8   8   8   LDA $3B
87:A2EA   8   8   BMI $87:A354      ; A negative +$3B bypasses terrain but does not suppress the preceding Bone countdown.
87:A2EC   8   8   LDA $03
87:A2EE   8   8   BNE $87:A328      ; A nonzero +$03 goes straight to the world response.
87:A2F0   8   8   LDA #$F0
87:A2F2   8   8   STA $2A
87:A2F4   8   8   STZ $29
87:A2F6   8   8   JSL $8490A0       ; Sample (0,-16) relative to the actor.
87:A2FA   8   8   CMP #$00
87:A2FC   8   8   BNE $87:A354      ; A nonzero result keeps the actor rising.
87:A2FE   8   8   LDA #$10
87:A300   8   8   STA $2A
87:A302   8   8   JSL $8490A0       ; Sample (0,+16).
87:A306   8   8   CMP #$00
87:A308   8   8   BNE $87:A354      ; Stop on a nonzero material.
87:A30A   8   8   LDA #$10
87:A30C   8   8   STA $29
87:A30E   8   8   STZ $2A
87:A310   8   8   JSL $8490A0       ; Sample (+16,0).
87:A314   8   8   CMP #$00
87:A316   8   8   BNE $87:A354      ; Stop on a nonzero material.
87:A318   8   8   LDA #$F0
87:A31A   8   8   STA $29
87:A31C   8   8   JSL $8490A0       ; Sample (-16,0).
87:A320   8   8   CMP #$00
87:A322   8   8   BNE $87:A354      ; Only four zero values allow the latch to change.
87:A324   8   8   LDA #$01
87:A326   8   8   STA $03           ; Remember clear terrain for later calls.
87:A328   8   8   JSL $8491BE       ; Run the world response using the active collision record.
87:A32C   8   8   LDA $2B
87:A32E   8   8   CMP #$08          ; Compare the entire contact byte with $08.
87:A330   8   8   BNE $87:A354      ; A combination such as $09 does not satisfy this equality.
87:A332   8   8   LDA #$02
87:A334   8   8   STA $02           ; Enter closing phase two.
87:A336   8   8   STZ $03           ; Clear the terrain latch.
87:A338   8   8   LDA $0B
87:A33A   8   8   AND #$01
87:A33C   8   8   BNE $87:A349      ; An odd parameter selects the Bone branch.
87:A33E   8   8   LDA #$03
87:A340   8   8   JSL $848F07
87:A344   8   8   STZ $28           ; The sibling clears resistance after its selector change.
87:A346   8   8   JMP $A358         ; Return without an extra advance.
```

### 87:A349

Bone remains vulnerable while closing.

```asm
; Source    M   X   Instruction       Interpretation
87:A349   8   8   LDA #$01
87:A34B   8   8   STA $28           ; Set resistance row one at the exact ceiling transition.
87:A34D   8   8   JSL $848F07       ; Use the same accumulator value for selector one.
87:A351   8   8   JMP $A358         ; Skip the ordinary script advance on this transition.
```

### 87:A354

Continue ascent or return after a selector change.

```asm
; Source    M   X   Instruction       Interpretation
87:A354   8   8   JSL $848EEA       ; Advance while waiting for terrain or on the range-exit path.
87:A358   8   8   RTS               ; The two closing transitions enter directly here.
```

### 87:A359

Closing ends when script flag bit 7 is set.

```asm
; Source    M   X   Instruction       Interpretation
87:A359   8   8   LDA $0F
87:A35B   8   8   BPL $87:A386      ; While clear, advance at $87:A386.
87:A35D   8   8   LDA #$04
87:A35F   8   8   STA $02           ; Select cooldown phase four.
87:A361   8   8   REP #$20
87:A363  16   8   LDA #$003C
87:A366  16   8   STA $33           ; Set the word timer to sixty.
87:A368  16   8   LDA $0B
87:A36A  16   8   AND #$000F
87:A36D  16   8   BNE $87:A377      ; A nonzero low nibble reinstalls the Bone closed record.
87:A36F  16   8   LDA #$CEFB
87:A372  16   8   STA $20           ; The sibling reinstalls its own closed record.
87:A374  16   8   JMP $A384         ; Join the width cleanup.
```

### 87:A377

Restore closed Bone geometry and advance the selected script.

```asm
; Source    M   X   Instruction       Interpretation
87:A377  16   8   LDA #$CF0F
87:A37A  16   8   STA $20           ; Write $CF0F at the start of cooldown.
87:A37C  16   8   SEP #$20          ; Restore byte A.
87:A37E   8   8   LDA #$00
87:A380   8   8   JSL $848F07       ; Select script zero for Bone.
87:A384   8   8   SEP #$20          ; The sibling can arrive here with word A. This path has byte A.
87:A386   8   8   JSL $848EEA       ; Advance the current script, including immediately after Bone selected zero.
87:A38A   8   8   RTS
```

### 87:A38B

Cooldown resets the aim clock without clearing the opening latch.

```asm
; Source    M   X   Instruction       Interpretation
87:A38B   8   8   REP #$20
87:A38D  16   8   DEC $33           ; Decrement the shared word timer on each cooldown pass.
87:A38F  16   8   SEP #$20
87:A391   8   8   BNE $87:A3A9      ; Continue advancing while nonzero.
87:A393   8   8   LDA #$02
87:A395   8   8   STA $01           ; Return to waiting state two.
87:A397   8   8   STZ $02           ; Clear the local phase.
87:A399   8   8   LDA #$00
87:A39B   8   8   JSL $848F07       ; Restart script zero.
87:A39F   8   8   LDA #$01
87:A3A1   8   8   STA $37           ; Seed the next aim countdown to one.
87:A3A3   8   8   JSR $A3AE         ; Recalculate +$38 and clear +$39. The helper writes neither +$3A nor +$3B.
87:A3A6   8   8   JMP $A3AD         ; Skip the advance on this last pass. The local path retains the nonzero opening latch.
```

### 87:A3A9

Ordinary cooldown progress.

```asm
; Source    M   X   Instruction       Interpretation
87:A3A9   8   8   JSL $848EEA       ; Advance until the timer expires.
87:A3AD   8   8   RTS               ; Return to the common contact logic.
```

### 87:A3AE

Aim cadence depends on the enemy slot and logic counter.

```asm
; Source    M   X   Instruction       Interpretation
87:A3AE   8   8   REP #$20
87:A3B0  16   8   TDC               ; Read the enemy direct-page address as a word.
87:A3B1  16   8   LSR A             ; Five logical shifts divide the address by 32.
87:A3B2  16   8   LSR A
87:A3B3  16   8   LSR A
87:A3B4  16   8   LSR A
87:A3B5  16   8   LSR A
87:A3B6  16   8   CLC
87:A3B7  16   8   ADC $0B9C         ; Add the logic counter word.
87:A3BA  16   8   AND #$0003        ; Keep the low two bits. A $40 slot stride changes the contribution by two modulo four.
87:A3BD  16   8   CLC
87:A3BE  16   8   ADC #$0014        ; Add twenty, giving a period in 20..23.
87:A3C1  16   8   SEP #$20
87:A3C3   8   8   STA $38           ; Store a byte, leaving the separate effect timer at +$3A intact.
87:A3C5   8   8   STZ $39           ; Forget the preceding aim sector.
87:A3C7   8   8   RTS
```

### 87:A3C8

Allocate a short-lived effect without retaining a parent reference.

```asm
; Source    M   X   Instruction       Interpretation
87:A3C8   8   8   REP #$10          ; Widen indexes for access to the low WRAM slot pool.
87:A3CA   8  16   JSL $8282D3       ; Request a free $20-byte record. Returns byte A, 16-bit indexes and Z set on success.
87:A3CE   8  16   BNE $87:A3E9      ; Pool exhaustion skips all child writes. The caller already reloaded eight.
87:A3D0   8  16   INC $0000,X       ; Activate the vacant slot by incrementing its low byte.
87:A3D3   8  16   LDA #$10
87:A3D5   8  16   STA $000A,X       ; Set effect ID $10 at child +$0A.
87:A3D8   8  16   LDA #$0C
87:A3DA   8  16   STA $000B,X       ; Set child parameter $0C.
87:A3DD   8  16   REP #$20          ; Use word operations for the coordinate copies.
87:A3DF  16  16   LDA $05
87:A3E1  16  16   STA $0005,X       ; Copy the integer X word, excluding fractional +$04.
87:A3E4  16  16   LDA $08
87:A3E6  16  16   STA $0008,X       ; Copy integer Y. No velocity, owner pointer or +$02 reset is written by this routine.
```

### 87:A3E9

Normalize both effect allocation outcomes.

```asm
; Source    M   X   Instruction       Interpretation
87:A3E9  16  16   SEP #$30          ; Success arrives with 16-bit A and indexes. Failure arrives with 8-bit A and 16-bit indexes. Both return with byte registers.
87:A3EB   8   8   RTS
```

### 87:A3EC

Use unsigned magnitude for the horizontal home limit.

```asm
; Source    M   X   Instruction       Interpretation
87:A3EC   8   8   REP #$20
87:A3EE  16   8   LDA $05
87:A3F0  16   8   SEC
87:A3F1  16   8   SBC $0002         ; Subtract saved X from current integer X with 16-bit A.
87:A3F4  16   8   BCC $87:A3FE      ; A borrow selects the negation path.
87:A3F6  16   8   CMP $0000
87:A3F9  16   8   BCS $87:A433      ; An unsigned magnitude of 296 or greater returns one.
87:A3FB  16   8   JMP $A409         ; A smaller nonnegative delta reaches the vertical gate.
```

### 87:A3FE

Check vertical distance only for bit-7 placements.

```asm
; Source    M   X   Instruction       Interpretation
87:A3FE  16   8   REP #$20
87:A400  16   8   EOR #$FFFF        ; Complement and increment to obtain the horizontal magnitude after borrow.
87:A403  16   8   INC A
87:A404  16   8   CMP $0000
87:A407  16   8   BCS $87:A433      ; Reject the negative side at the same inclusive threshold.
87:A409  16   8   SEP #$20          ; Restore byte A to test the subtype.
87:A40B   8   8   LDA $0B
87:A40D   8   8   AND #$80
87:A40F   8   8   BEQ $87:A42E      ; Bit 7 clear returns zero without testing Y. The nine stage $08 Bone records all set it.
87:A411   8   8   REP #$20          ; Use word A for integer Y.
87:A413  16   8   LDA $08
87:A415  16   8   SEC
87:A416  16   8   SBC $0008         ; Subtract home Y.
87:A419  16   8   BCC $87:A423      ; Borrow uses the opposite-side magnitude.
87:A41B  16   8   CMP $0004
87:A41E  16   8   BCS $87:A433      ; A nonnegative delta of at least 192 exits pursuit.
87:A420  16   8   JMP $A42E         ; Otherwise report an in-range actor.
```

### 87:A423

Apply the symmetric vertical limit or return zero.

```asm
; Source    M   X   Instruction       Interpretation
87:A423  16   8   REP #$20
87:A425  16   8   EOR #$FFFF        ; Negate the wrapped difference after borrow.
87:A428  16   8   INC A
87:A429  16   8   CMP $0004
87:A42C  16   8   BCS $87:A433      ; An upward displacement of at least 192 also exits.
87:A42E  16   8   SEP #$20          ; The no-Y branch arrives with byte A. The arithmetic branches have word A.
87:A430   8   8   LDA #$00          ; Return zero and set Z for the caller.
87:A432   8   8   RTL
```

### 87:A433

Report a crossed home limit.

```asm
; Source    M   X   Instruction       Interpretation
87:A433  16   8   SEP #$20          ; Restore byte A.
87:A435   8   8   LDA #$01          ; Return one with Z clear.
87:A437   8   8   RTL
```

### 87:A438

Range exit combines an upward return with a terrain bypass.

```asm
; Source    M   X   Instruction       Interpretation
87:A438   8   8   BEQ $87:A451      ; An in-range result returns immediately without disturbing Z.
87:A43A   8   8   LDA #$06
87:A43C   8   8   STA $01           ; Set state six.
87:A43E   8   8   STZ $02           ; Select return phase zero.
87:A440   8   8   LDA #$80
87:A442   8   8   STA $3B           ; Write $80 to the same byte used as the opening latch. Its sign suppresses terrain resolution.
87:A444   8   8   REP #$20
87:A446  16   8   STZ $1A           ; Clear the horizontal velocity word.
87:A448  16   8   LDA #$0280
87:A44B  16   8   STA $1C           ; Write positive $0280 upward speed.
87:A44D  16   8   SEP #$20
87:A44F   8   8   LDA #$01          ; Return nonzero so the caller bypasses the movement and effect counter.
87:A451   8   8   RTS               ; The unchanged in-range result uses this return too.
```

### 82:82D3

The effect pool is separate from the parent enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; The Bone caller already widened indexes. Use word A for the free test.
82:82D5  16  16   LDX #$1928        ; Search from $1928 upward.
82:82D8  16  16   LDA $0000,X       ; Both activity and phase must be zero. This test does not include child +$02.
82:82DB  16  16   BEQ $82:833B      ; A zero word selects this record without writing it.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Exclusive limit $1D08 gives 31 records.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return one with Z clear on exhaustion.
82:82EC   8  16   RTL
```

### 82:833B

Return a free effect record.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while retaining the selected address in 16-bit X.
82:833D   8  16   RTL
```

### 80:D35B

The ordinary effect pass dispatches the new record independently.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at the first effect address.
80:D360  16   8   TCD               ; D now refers to the effect rather than the enemy.
80:D361  16   8   SEP #$30          ; Select byte widths.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive slots.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear flag bit 7 before dispatch.
80:D36B   8   8   LDA $0A           ; Read the effect type.
80:D36D   8   8   ASL A             ; Double type $10 to $20.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The word at $80:F3EF selects $80:F4A7.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by $20 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Use the same exclusive limit as the allocator.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F4A7

Effect type $10 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F4A7   8   8   JSL $82ED9E       ; Call the common effect routine with child direct page.
80:F4AB   8   8   RTS               ; Return to the effect pass.
```

### 82:ED9E

Parameter $0C selects a four-byte metadata record on first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:ED9E   8   8   LDA $01
82:EDA0   8   8   BNE $82:EDD2      ; A nonzero child phase skips setup.
82:EDA2   8   8   INC $01           ; Mark the effect initialized.
82:EDA4   8   8   LDA $0B           ; Read the child parameter supplied by the Bone.
82:EDA6   8   8   ASL A
82:EDA7   8   8   ASL A
82:EDA8   8   8   TAY               ; After two shifts, $0C selects byte offset $30.
82:EDA9   8   8   LDA $DD21,Y       ; With Y=$30 and DBR $86, read resource key $4A from $86:DD51. The four cave sets independently install $00 and $2B at $7F:824A and $7F:834A.
82:EDAC   8   8   TAX
82:EDAD   8   8   LDA $7F8200,X
82:EDB1   8   8   STA $18           ; Set child +$18 using the resident resource lookup.
82:EDB3   8   8   LDA $11
82:EDB5   8   8   AND #$70
82:EDB7   8   8   STA $11           ; Retain only bits 4..6 before merging attributes.
82:EDB9   8   8   LDA $7F8300,X
82:EDBD   8   8   AND #$0F
82:EDBF   8   8   TSB $11           ; Merge the low attribute nibble.
82:EDC1   8   8   LDA $DD24,Y
82:EDC4   8   8   STA $12           ; Set the presentation index from record byte three.
82:EDC6   8   8   LDA $DD22,Y
82:EDC9   8   8   STA $16           ; Copy record byte one to +$16.
82:EDCB   8   8   LDA $DD23,Y
82:EDCE   8   8   JML $848F07       ; Tail-call the script initializer using record byte two. No collision or movement pass runs here.
```

### 82:EDD2

Subsequent effect dispatch uses child +$02.

```asm
; Source    M   X   Instruction       Interpretation
82:EDD2   8   8   LDX $02
82:EDD4   8   8   JMP ($EDD7,X)     ; For a zero phase offset, the first word at $82:EDD7 selects $82:EDDF. The Bone spawner does not force +$02 to zero.
```

### 82:EDDF

The ordinary effect path tests completion before advancing.

```asm
; Source    M   X   Instruction       Interpretation
82:EDDF   8   8   LDA $0F
82:EDE1   8   8   BPL $82:EDE7      ; A clear sign bit on +$0F keeps the effect active.
82:EDE3   8   8   JML $828398       ; A set sign bit retires directly. The child has no tracked placement to rearm in this spawner.
```

### 82:EDE7

Ordinary child progress does not follow the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:EDE7   8   8   JSL $848EEA       ; Advance the effect script once.
82:EDEB   8   8   LDA $0B
82:EDED   8   8   CMP #$1D
82:EDEF   8   8   BEQ $82:EDF5      ; Only parameter $1D takes the alternate branch.
82:EDF1   8   8   JML $8280B4       ; The Bone parameter $0C reaches the ordinary presentation service at its own stored position.
```

### 82:8398

Effect completion and rearming actor retirement share a final clear.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; The direct child call enters with byte A and indexes. The actor rearm route instead reaches this instruction with 16-bit indexes.
82:839A  16   8   STZ $00           ; Zero activity and phase together.
82:839C  16   8   STZ $02           ; Zero substate and the next byte. A reused record retired here starts with +$02 clear.
82:839E  16   8   STZ $0E           ; Clear flags +$0E and +$0F.
82:83A0  16   8   SEP #$20          ; Return with byte A. X width is unchanged.
82:83A2   8   8   RTL
```

### 82:8387

Both lethal and out-of-range parent exits can rearm the placement.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Use 16-bit X for a bank-local address.
82:838B   8  16   LDX $0C           ; Read the parent placement pointer.
82:838D   8  16   BEQ $82:8398      ; An unlinked actor jumps directly to the final clear.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Select bank $7E for the claim byte.
82:8394   8  16   STZ $0000,X       ; Clear only that byte before clearing the actor record.
82:8397   8  16   PLB               ; Restore DBR. The following common clear leaves parameter +$0B intact.
```

### 84:9B43

The weapon pass stops at the first accepted overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10          ; Use 16-bit indexes while A remains a byte.
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Remove the high HP flag.
84:9B4B   8  16   BEQ $84:9B79      ; No remaining HP returns zero.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Nonzero receiver +$30 also returns zero.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; A zero receiver +$0E skips all shot records.
84:9B55   8  16   LDX #$1228        ; The first player shot starts at $1228.
84:9B58   8  16   SEP #$20          ; The first probe arrives with byte A and loop-back arrives with word A. SEP selects byte A for both.
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip inactive records.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip shots with a nonzero +$30 byte.
84:9B64   8  16   JSL $849C0E       ; Test the two collision records.
84:9B68   8  16   BCC $84:9B6D      ; Carry clear advances to the next candidate.
84:9B6A   8  16   JMP $9E10         ; Carry set transfers directly to damage resolution. This is a jump rather than a call that resumes the scan.
```

### 84:9B6D

Advance through eight candidate player slots.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21          ; Use word A and clear carry.
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Each shot record occupies $40 bytes.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Repeat below $1428. At $84:9B58 SEP restores the byte accumulator.
```

### 84:9B79

Return zero after exhaustion or an early receiver rejection.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79  16  16   SEP #$30          ; The exhausted loop has word A. Early gates have byte A. SEP normalizes both and narrows X.
84:9B7B   8   8   LDA #$00          ; Return zero for the no-hit branch at $87:A08C.
84:9B7D   8   8   RTL
```

### 84:9E10

Resolve a Bone hit using the selected resistance row and attack column.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20          ; Use word A and the 16-bit shot index.
84:9E12  16  16   STX $1F1E         ; Save the selected shot address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF        ; Mask the shot field at +$0A to one column byte.
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF        ; Keep the low resistance row byte from +$28.
84:9E23  16  16   ASL A             ; Multiply the row by two to index relative words.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Row one reads $0046 at $86:EF39 with DBR $86.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the selected attack column to the row displacement.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20          ; Switch to byte loads.
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Keep the attack column in $1F1D.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read the value at $86:EF7D plus the column for Bone. Column zero returns two.
84:9E43   8  16   BPL $84:9E53      ; A clear sign bit selects the ordinary damage path. Special entries are outside this review.
```

### 84:9E69

The ordinary path subtracts damage from masked HP.

```asm
; Source    M   X   Instruction       Interpretation
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F          ; Keep the low seven HP bits.
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the byte from the same resistance row.
84:9E71   8  16   BMI $84:9E94      ; A negative result follows the lethal path.
84:9E73   8  16   BEQ $84:9E94      ; Zero also follows that path, including a two-HP Bone hit by column zero.
84:9E75   8  16   STA $27           ; A positive result is stored as remaining HP.
```

### 84:9E94

A lethal result leaves a flag in the high HP bit.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear the entire HP byte first.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Set the hit result byte to $FF.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Write six to the shot phase.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Set bit 7 in receiver HP. The caller masks it when distinguishing lethal from surviving hits.
```

### 82:806E

The final live-area test uses the actor origin and unsigned comparisons.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20          ; Widen A for integer coordinates.
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract foreground X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; Adding 64 before comparing with 384 accepts ordinary relative X in [-64,320).
82:807D  16   8   BCS $82:808C      ; Reject immediately if the horizontal bound fails.
82:807F  16   8   SEC
82:8080  16   8   LDA $08           ; Repeat for integer Y.
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; The vertical range is [-64,288). Carry set indicates an out-of-range origin.
82:808C  16   8   SEP #$20          ; Restore byte A without changing carry.
82:808E   8   8   RTL
```

### 84:8EEA

A direct script advance consumes one count immediately.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30          ; Save caller context and select byte registers for the countdown.
84:8EEE   8   8   DEC $13           ; Decrement the current duration, including when Bone has just selected its opening script.
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero result skips the cursor advance.
```

### 84:8F38

The selector service installs the duration before that explicit advance.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Store the script cursor as a word. Selector setup arrives with word indexes. The separate script advance can also reach this instruction with byte indexes.
84:8F3A  16  16   SEP #$30          ; Select byte A and byte indexes.
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Copy the current duration to +$13.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Load the associated flags into +$0F.
```

### 82:80B4

Visibility refresh uses a smaller rectangle than actor retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20          ; Use the current integer actor origin in word A.
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract foreground integer X.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; After adding 32 the unsigned threshold $0140 accepts relative X in [-32,288).
82:80C3  16   8   BCS $82:80D4      ; Horizontal rejection clears the visibility byte immediately.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Subtract foreground integer Y.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Adding 16 before comparing to 256 accepts relative Y in [-16,240).
82:80D2  16   8   BCC $82:80D9      ; Only an in-range actor reaches the visibility write.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear the whole byte. An actor can still be inside the wider retirement rectangle here.
82:80D8   8   8   RTL
```

### 82:80D9

A visible Bone becomes eligible for the next ordinary weapon pass before queue admission.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20          ; The successful coordinate test arrives with word A and byte indexes.
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Store $81 before checking capacity. The next ordinary enemy dispatch clears bit 7 and can leave bit 0 for the weapon gate.
82:80DF   8   8   SEP #$30          ; Set both widths to eight bits.
82:80E1   8   8   LDX $12           ; Read the presentation selector. Initialization set it to $04.
82:80E3   8   8   BPL $82:80E7      ; A nonnegative byte is used unchanged. Negative selectors instead use $0A.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Selector four indexes the word at $82:80EE.
```

### 82:8135

Presentation queue saturation does not undo the visibility write.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA         ; This queue uses the byte count at $00EA.
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; A count of 32 or more leaves the list alone. The $81 already stored at +$0E remains.
82:813C   8   8   ASL A             ; Scale the entry count by two.
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Store the actor direct-page address at $09E0 plus the scaled index.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Increment the count only for an admitted entry.
82:8149   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X1-BattonBone.md`
- `XSharp.Enemies.X1/Roster.cs`
- `XSharp.Enemies.X1/Enemies/Functional/BattonBone.cs`
- `XSharp.Enemies.X1/Enemies/Functional/BattonControl.cs`
- `XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs`
- `XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp.Tests/BattonPlacementTests.cs`
- `XSharp.Tests/X1BattonBoneReviewTests.cs`
- `XSharp.Tests/X1BattonLemonContactTests.cs`
- `docs/enemies/native/batton-damage-source.json`
- `docs/enemies/native/review/X1-BattonM501.md`
- `tools/parity/test_x1_batton_opening.py`
- `tools/parity/native_batton_opening.py`
- `docs/parity/penguin-stage-cave/native/metadata.json`

## Open questions

- The .NET 9 actor probe native_batton_opening calls PreThink, DoFrame and PostThink on the spawn visit or one visit later. In the first alignment all 181 sampled Bone positions and flight phases match. Cave frame 260 is the single pose mismatch, 0 in the ROM and 1 in the engine. The ROM advances on a successful Bone wake while BattonControl leaves the closed program untouched there. Durations converge on wake. On first unfolding the ROM produces remaining duration 7 and the engine 8. Flight starts on the next visit in both. Delaying the first managed call instead shifts first movement by one visit in all three trials. This is a controller comparison with supplied target paths, outside a complete engine tick. A second pursuit after cooldown remains open. BattonControl clears unfolding while $87:A38B..A3C7 leave +$3B alone.
- The reviewed BattonControl has no corresponding +$3A countdown or $10/$0C allocation in flight or ascent. This comparison is local to that class. Independent engine effects and runtime slot contention were not established. The normal zero-substate child was traced through retirement. Other inherited child substates and external writes were not exhaustively reviewed.
- BattonControl.ThinkOriginalControl has no explicit test of the previous visibility rectangle around CheckOriginalWeapons. Other engine or weapon predicates may still filter a shot. Compare consecutive passes with relative X 287, 288 and 289 then test a jump directly from 287 to 320, keeping Y centered. The existing retirement fixture controls one overlap rather than reconstructing the incoming visibility latch.
- The native shot scan exits on its first accepted overlap. Bone uses CheckOriginalWeapons() when its ownership conditions hold. Enemy.ResolveOriginalWeapons can continue after a hit if HP does not change and the actor is neither removed nor held. A zero-damage first shot followed by a damaging second shot needs a controlled comparison. The existing one-probe retirement test and cave lemon fixture do not settle multi-shot order.
- For cave markers 14 and 15 the right-edge passes claim $0E68 using camera and player coordinates from local frames 157 and 244. Eleven stale bytes in the vacant slot are supplied from 156 and 243. The second actor retains X and Y fractions 1 and 118. Each update uses the prior camera, current integer player coordinates and logic clock. End-of-sweep bytes +$00..3F match the Rev 1 recording at frames 158..204 and 245..307. This exercises USA 1.0 code against recorded WRAM. It neither executes Rev 1 code nor recreates player control, projectile scheduling or the lethal contacts.
- With X=2 and Y=0 at $87:A18D (file $03A18D), $82:FC4F fetches 128 at $86:E47D. Distances 128 then 127 separate frames 160 and 161 and frames 260 and 261. The corresponding latch, flight and first movement visits are 185/186/187 and 272/273/274. The first changes in screen subpixels are (−229,+114) and (−229,−114). See x1-actor-batton-m501 for both threshold words.
- After the actor writes the child coordinates at $87:A3E1 and $87:A3E6, the same sweep enters $82:ED9E. It reads the $10/$0C record in order 0,3,1,2. Resource $4A selects resident offset and attribute values. The following fields give group $4B, program 3 and presentation 6. Cave effects at 194,202 and 281,289,297,305 match the recorded slot identities and integer positions. The last uses $1928 again.
- In test_mine_sibling_stores_then_contacts, stage 03 marker 19 at $85:8A9F starts at (1360,571). The same controlled approach as marker 17 gives wake 3, latch 28, flight 29 and first movement 30. Two artificial overlaps vary only the player center on visits 2 and 29. The closed and flight descriptors are fetched without a pointer override at $84:9C4E/59/80 and $84:9CCE before reaching $84:9D07. Stop before damage. The normal distant target gives effect attempts at 37,45,53,61,69. With 30 slots busy, the child uses $1CE8. Marking all 31 slots busy before the first attempt blocks the child stores while +$3A still reloads eight. No synthetic occupant is dispatched.
