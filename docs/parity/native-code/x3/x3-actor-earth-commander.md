# X3 — Earth Commander rotor loss, landing probes and wall reversal

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The normal enemy pass routes ID $06 to $07:995D. The primary X3 level packages contain 14 type 3 placements of this ID, two in 00, six in 03, four in 04 and two in 05, all with subtype zero. These are spawn records only. The body tests its terrain twice around the post-rotor movement step. A floor before but absent after the step can select the blast path while still falling. Landing seeds signed speed from integer X and defers wall reversal until the run routine. A repeat side contact during the three intervening protected updates flags a blast on the following run dispatch. These findings are static.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Earth Commander direct page | +$01 | 1 | Even mode offset. Zero initializes, two runs active behavior, four retires and $0A keeps the rotor linked during drill recovery. | `07:995F`, `07:99C2`, `07:99F8`, `07:99FF`, `07:9B57` |
| Earth Commander direct page | +$02 | 1 | Active substates 0 hover, 2 sweep, 4 fall, 6 run. In mode four these values instead select fragment defeat, blast or release. | `07:99D2`, `07:9A3F`, `07:9C52`, `07:9B1C`, `07:9B5B`, `07:9B5E` |
| Earth Commander direct page | +$03 | 1 | Sweep traversal latch, clear for increasing vector indices and nonzero for decreasing indices. | `07:99AD`, `07:9A33`, `07:9A73`, `07:9A7F`, `07:9A8D` |
| Earth Commander direct page | +$1A | 2 | Signed 8.8 horizontal speed. The rotor-loss transition clears only the low byte. A new landing overwrites the word and a wall flip negates it. | `07:9A66`, `07:9C62`, `07:9B03`, `07:9B10`, `07:9C40` |
| Earth Commander direct page | +$1C | 2 | Native signed 8.8 vertical speed, positive upward. The managed velocity uses the opposite Y convention. | `07:999C`, `07:9A49`, `07:9A6B`, `07:9B14`, `07:9B4D` |
| Earth Commander direct page | +$20 | 2 | Descriptor word $BCD3 under DB=$06. At offsets +5 and +6 the center is zero, +7 and +8 give extents eight, and +9 gives side inset four. | `07:99A7`, `04:C0FB`, `04:C1F2`, `04:C203`, `04:C21E`, `04:C222`, `04:C19A` |
| Earth Commander direct page | +$22 | 4 | Integer X and Y snapshots from the normal scheduler. Terrain decisions compare the current integer coordinates with these words. | `80:DD14`, `80:DD18`, `04:C1EA`, `04:C128` |
| Earth Commander direct page | +$2B | 1 | Contact bits 0 and 1 identify side contact. Bit 2 marks floor support and is recomputed before and after integration. | `04:C10C`, `04:C51F`, `04:C542`, `07:9BB7`, `07:9AEE`, `07:9B3B`, `07:9C1C` |
| Earth Commander direct page | +$2F | 1 | Nonzero suppresses the additional four or six pixels of floor sampling and excludes weapon record ID $12. Landing or a grounded run clears it before the weapon scan. | `07:9983`, `07:9B18`, `07:9B46`, `07:9B51`, `04:C188`, `04:CB9C` |
| Earth Commander direct page | +$35 | 1 | Flight phase 0 through 3. Reused as run reversal delay. A second contact with a positive remaining delay sets its sign bit. | `07:9A54`, `07:9A9B`, `07:9ADA`, `07:9C64`, `07:9B25`, `07:9C28`, `07:9C2E` |
| Earth Commander direct page | +$36 | 1 | Sweep vector index. Post-rotor movement instead writes one for initial floor support and zero for its absence. | `07:9A37`, `07:9A5C`, `07:9C66`, `07:9BB1`, `07:9BC1`, `07:9AF4` |
| Earth Commander direct page | +$37 | 1 | Flight vector timer. Zero advances the index and reloads six. | `07:9A3B`, `07:9A6F`, `07:9A9F`, `07:9AA3` |
| Earth Commander direct page | +$38 | 1 | Flight wait of 40, replaced by the run limit of 80 on rotor loss. The run gate decrements before movement. | `07:9A99`, `07:9ADE`, `07:9C6D`, `07:9C80` |
| Earth Commander direct page | +$39 | 1 | Volley countdown. Starts at eight and reloads to 23 after the zero test. | `07:9987`, `07:9BCC`, `07:9BDB`, `07:9BDF` |
| Earth Commander direct page | +$3A | 2 | Home integer Y used for two asymmetric height windows. | `07:99A2`, `07:9C89`, `07:9CA0` |
| Earth Commander direct page | +$3C | 2 | Word slot address of the rotor in the $1318 projectile pool. The flight copy and mode read use it directly. | `07:9CCB`, `07:9BE6`, `07:9C49` |
| Projectile record, stride $40 | +$3E | 2 | Reverse reference to the owning body. It is copied from D when the rotor or arc is created. | `07:9CC8`, `07:9D2C` |
| Flight vectors $06:E20E | +$00 | 4 | Each vector stores signed words VX then VY. All 32 pairs match the C# quadrant reconstruction after converting vertical sign. The code indexes the table by four times the angle. | `07:9A60`, `07:9A63`, `07:9A68` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA3B` | `25 FB` | `80` | `80:FB25` | `80:DD24` | ID $06 is byte offset $0C in the enemy table. |
| `80:FB26` | `5D 99 07` | encoded | `07:995D` | `80:FB25` | Long body entry. |
| `07:9965` | `71 99` | `07` | `07:9971` | `07:9961` | Initialize body. |
| `07:9967` | `CE 99` | `07` | `07:99CE` | `07:9961` | Run active behavior. |
| `07:9969` | `5E 9B` | `07` | `07:9B5E` | `07:9961` | Process defeat or release. |
| `07:996B` | `B3 99` | `07` | `07:99B3` | `07:9961` | Conditional countdown. |
| `07:996D` | `C0 99` | `07` | `07:99C0` | `07:9961` | Resume active behavior. |
| `07:996F` | `C6 99` | `07` | `07:99C6` | `07:9961` | Maintain rotor during drill recovery. |
| `07:9A04` | `0C 9A` | `07` | `07:9A0C` | `07:99D4` | Hover and gate the sweep. |
| `07:9A06` | `54 9A` | `07` | `07:9A54` | `07:99D4` | Traverse the vector table. |
| `07:9A08` | `E7 9A` | `07` | `07:9AE7` | `07:99D4` | Detect the first floor. |
| `07:9A0A` | `1F 9B` | `07` | `07:9B1F` | `07:99D4` | Run with wall and timeout checks. |
| `07:9AE8` | `A8 9B` | `07` | `07:9BA8` | `07:9AE7` | Fall calls the shared pre-probe and integrator. |
| `07:9AEB` | `F7 C0 04` | encoded | `04:C0F7` | `07:9AEA` | The post-step probe supplies the landing flag. |
| `07:9B28` | `7D 9C` | `07` | `07:9C7D` | `07:9B27` | Run timer gate. |
| `07:9B2D` | `86 9C` | `07` | `07:9C86` | `07:9B2C` | Run height gate. |
| `07:9B32` | `F4 9B` | `07` | `07:9BF4` | `07:9B31` | Signed horizontal acceleration. |
| `07:9B35` | `A8 9B` | `07` | `07:9BA8` | `07:9B34` | Run shares the pre-probe helper. |
| `07:9B38` | `F7 C0 04` | encoded | `04:C0F7` | `07:9B37` | Run checks terrain a second time. |
| `07:9B42` | `19 9C` | `07` | `07:9C19` | `07:9B41` | Handle side contact without a floor. |
| `07:9B4B` | `19 9C` | `07` | `07:9C19` | `07:9B4A` | Handle side contact with a floor. |
| `07:9BB4` | `F7 C0 04` | encoded | `04:C0F7` | `07:9BB3` | The first probe determines whether to apply gravity. |
| `07:9A11` | `9D 9C` | `07` | `07:9C9D` | `07:9A10` | Hover displacement gate. |
| `07:99B0` | `B4 9C` | `07` | `07:9CB4` | `07:99AF` | Initialize the independent rotor before any arc request. |
| `07:9CB6` | `DE D8 02` | encoded | `02:D8DE` | `07:9CB5` | Rotor competes for the projectile pool. |
| `07:9A4E` | `E3 9B` | `07` | `07:9BE3` | `07:9A4D` | Hover refreshes rotor coordinates. |
| `07:9AE1` | `E3 9B` | `07` | `07:9BE3` | `07:9AE0` | Sweep refreshes rotor coordinates. |
| `07:99C7` | `E3 9B` | `07` | `07:9BE3` | `07:99C6` | Stun mode also uses the same link. |
| `07:9A51` | `44 9C` | `07` | `07:9C44` | `07:9A50` | Hover checks rotor mode after copying position. |
| `07:9AE4` | `44 9C` | `07` | `07:9C44` | `07:9AE3` | Sweep checks the same rotor mode. |
| `07:9C69` | `04 9D` | `07` | `07:9D04` | `07:9C68` | Rotor loss triggers variants $80 and $81. |
| `07:99D8` | `C9 9B` | `07` | `07:9BC9` | `07:99D7` | Regular pair timer runs after the motion routine. |
| `07:9BD1` | `F1 9C` | `07` | `07:9CF1` | `07:9BD0` | Regular pair requests variants zero and one. |
| `07:9CF8` | `19 9D` | `07` | `07:9D19` | `07:9CF7` | First regular arc request. |
| `07:9D15` | `19 9D` | `07` | `07:9D19` | `07:9D14` | Second rotating arc request. |
| `07:9D1A` | `DE D8 02` | encoded | `02:D8DE` | `07:9D19` | Every arc requests an independent projectile slot. |
| `04:C10F` | `E5 C1` | `04` | `04:C1E5` | `04:C10E` | The horizontal test reads the scheduler's previous integer X. |
| `04:C112` | `26 C1` | `04` | `04:C126` | `04:C111` | Vertical classification follows horizontal processing. |
| `04:C1AC` | `F7 C4` | `04` | `04:C4F7` | `04:C1AB` | Center floor probe. |
| `04:C1C9` | `F7 C4` | `04` | `04:C4F7` | `04:C1C8` | Left floor probe. |
| `04:C1E0` | `F7 C4` | `04` | `04:C4F7` | `04:C1DF` | Right floor probe. |
| `07:9AB2` | `99 9B` | `07` | `07:9B99` | `07:9AB1` | Brake acceleration. |
| `07:9AC5` | `99 9B` | `07` | `07:9B99` | `07:9AC4` | Rise acceleration. |
| `07:99DF` | `74 CB 04` | encoded | `04:CB74` | `07:99DE` | The weapon gate reads +$2F after movement and before submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

The normal enemy pass snapshots integer position before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20          ; Enter from $80:DCCC with byte indexes and D in the $0D18 to $10D7 pool, stride $40.
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save X before movement.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save Y before movement.
80:DD1A  16   8   SEP #$20          ; Restore byte A.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear submission bit seven.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double the ID for a bank-local pointer.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Event $06 selects the word at $80:FA3B.
```

### 80:FB25

ID $06 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FB25   8   8   JSL $07995D       ; Enter the Earth Commander body with D unchanged.
80:FB29   8   8   RTS               ; Return to the enemy scheduler.
```

### 07:995D

Select a body mode by its even offset.

```asm
; Source    M   X   Instruction       Interpretation
07:995D   8   8   SEP #$30          ; Set byte accumulator and indexes.
07:995F   8   8   LDX $01           ; Read the primary mode.
07:9961   8   8   JSR ($9965,X)     ; Index six bank $07 words, offsets zero through $0A.
07:9964   8   8   RTL               ; Long return after the selected helper. No new operands depend on exit widths.
```

### 07:9971

Initialize the body and attempt the rotor once.

```asm
; Source    M   X   Instruction       Interpretation
07:9971   8   8   JSL $02E15C       ; The standard initializer uses a five-byte record for ID minus one. ID $06 selects $06:E2A7 with contact two, HP five and receiver three.
07:9975   8   8   LDA #$04
07:9977   8   8   STA $12           ; Record the body category.
07:9979   8   8   STZ $35           ; Clear phase and timers. This routine does not clear +$3C.
07:997B   8   8   STZ $37
07:997D   8   8   STZ $38
07:997F   8   8   STZ $30
07:9981   8   8   LDA #$01
07:9983   8   8   STA $2F           ; Set the flag that suppresses extra floor lookahead.
07:9985   8   8   LDA #$08
07:9987   8   8   STA $39           ; Seed eight countdown ticks before the first regular pair.
07:9989   8   8   JSL $02E13F       ; Derive horizontal facing from integer X.
07:998D   8   8   LDA $11
07:998F   8   8   STA $10           ; Retain the resulting attribute byte.
07:9991   8   8   LDA #$00
07:9993   8   8   JSL $04B967       ; Initialize the first selector.
07:9997   8   8   REP #$20
07:9999  16   8   LDA #$00D0
07:999C  16   8   STA $1C           ; Native +$00D0 moves up by 208/256 pixel.
07:999E  16   8   STZ $1A           ; Clear all of horizontal speed.
07:99A0  16   8   LDA $08
07:99A2  16   8   STA $3A           ; Save integer home Y.
07:99A4  16   8   LDA #$BCD3
07:99A7  16   8   STA $20           ; Use the collision descriptor at DB=$06, address $BCD3.
07:99A9  16   8   SEP #$20
07:99AB   8   8   STZ $02           ; Begin in hover with a clear direction latch.
07:99AD   8   8   STZ $03
07:99AF   8   8   JSR $9CB4         ; Attempt allocation without checking the result here.
07:99B2   8   8   RTS
```

### 07:99B3

Mode $06 branches into the active loop or the shared service.

```asm
; Source    M   X   Instruction       Interpretation
07:99B3   8   8   LDA $33
07:99B5   8   8   BMI $07:99BB      ; A negative +$33 skips the countdown.
07:99B7   8   8   DEC $30           ; Otherwise decrement +$30.
07:99B9   8   8   BNE $07:99CE      ; Run active behavior while the counter remains nonzero.
07:99BB   8   8   JSL $02DB3F       ; Use the common service after expiration or a negative flag.
07:99BF   8   8   RTS
```

### 07:99C0

Mode $08 resumes activity.

```asm
; Source    M   X   Instruction       Interpretation
07:99C0   8   8   LDA #$02
07:99C2   8   8   STA $01           ; Restore mode two.
07:99C4   8   8   BRA $07:99CE      ; Continue in the active loop immediately.
```

### 07:99C6

Mode $0A maintains the link before shared stun handling.

```asm
; Source    M   X   Instruction       Interpretation
07:99C6   8   8   JSR $9BE3         ; The rotor copy also runs during this mode.
07:99C9   8   8   JSL $02DDF6       ; Invoke the shared drill recovery service.
07:99CD   8   8   RTS
```

### 07:99CE

Active update orders movement, volley timing, contact and submission.

```asm
; Source    M   X   Instruction       Interpretation
07:99CE   8   8   LDA $10
07:99D0   8   8   TSB $11           ; Merge saved body attributes.
07:99D2   8   8   LDX $02
07:99D4   8   8   JSR ($9A04,X)     ; Choose hover, sweep, fall or run using even offsets.
07:99D7   8   8   JSR $9BC9         ; The regular volley helper runs after the selected state, including a queued run exit.
07:99DA   8   8   JSL $04B94A       ; Advance the pose.
07:99DE   8   8   JSL $04CB74       ; Check weapons after movement updates +$2F. This order lets a landing admit projectile ID $12 immediately.
07:99E2   8   8   BEQ $07:99EA      ; A zero result still permits player contact.
07:99E4   8   8   BMI $07:99FD      ; A negative result jumps straight to defeat.
07:99E6   8   8   LDA #$0E
07:99E8   8   8   TRB $11           ; Clear mask $0E on the nonzero surviving path.
07:99EA   8   8   JSL $04CB31       ; Check player contact.
07:99EE   8   8   JSL $02D636       ; Submit the body.
07:99F2   8   8   LDA $0E
07:99F4   8   8   BNE $07:99FC      ; A nonzero result keeps the current state.
07:99F6   8   8   LDA #$04
07:99F8   8   8   STA $01           ; A miss sets mode four and substate four for release only.
07:99FA   8   8   STA $02
07:99FC   8   8   RTS
```

### 07:99FD

Weapon defeat.

```asm
; Source    M   X   Instruction       Interpretation
07:99FD   8   8   LDA #$04
07:99FF   8   8   STA $01           ; Queue mode four.
07:9A01   8   8   STZ $02           ; Zero selects the full fragment path.
07:9A03   8   8   RTS
```

### 07:9A0C

Hover integrates before deciding whether to turn.

```asm
; Source    M   X   Instruction       Interpretation
07:9A0C   8   8   JSL $02D78E       ; Move by current signed velocities.
07:9A10   8   8   JSR $9C9D         ; Test integer home Y minus current Y.
07:9A13   8   8   BCC $07:9A4B      ; Remain in hover while that difference lies in [-48,48).
07:9A15   8   8   REP #$20
07:9A17  16   8   LDA $1C
07:9A19  16   8   BMI $07:9A41      ; Negative native VY skips the player test.
07:9A1B  16   8   LDY #$40
07:9A1D  16   8   JSL $02DA99       ; Y=$40 tests integer player X minus body X in [-64,64).
07:9A21  16   8   BCS $07:9A41      ; Outside the window, only reverse vertical motion.
07:9A23  16   8   LDA $05
07:9A25  16   8   SEC
07:9A26  16   8   SBC $09DD
07:9A29  16   8   BPL $07:9A31      ; A nonnegative body-minus-player difference chooses the opposite sweep.
07:9A2B  16   8   SEP #$20
07:9A2D   8   8   LDA #$08
07:9A2F   8   8   BRA $07:9A37      ; Use vector eight if the body is left of the player.
```

### 07:9A31

Choose sweep direction and synchronize the rotor.

```asm
; Source    M   X   Instruction       Interpretation
07:9A31   8   8   SEP #$20
07:9A33   8   8   INC $03           ; Set the reverse traversal latch.
07:9A35   8   8   LDA #$18
07:9A37   8   8   STA $36           ; Store vector index $18 or $08.
07:9A39   8   8   LDA #$06
07:9A3B   8   8   STA $37           ; Set the initial delay to six.
07:9A3D   8   8   LDA #$02
07:9A3F   8   8   STA $02           ; Enter the sweep.
07:9A41   8   8   REP #$20          ; Widen A on all turn paths.
07:9A43  16   8   LDA $1C
07:9A45  16   8   EOR #$FFFF
07:9A48  16   8   INC A
07:9A49  16   8   STA $1C           ; Negate the entire signed VY word.
07:9A4B  16   8   SEP #$20          ; All branches converge to byte A before the two rotor calls.
07:9A4D   8   8   JSR $9BE3         ; Refresh the linked integer position.
07:9A50   8   8   JSR $9C44         ; Only then test the linked mode.
07:9A53   8   8   RTS
```

### 07:9A54

The sweep consumes the previous velocity before loading its next vector.

```asm
; Source    M   X   Instruction       Interpretation
07:9A54   8   8   LDA $35
07:9A56   8   8   BNE $07:9AA7      ; A nonzero phase enters braking, waiting or rising.
07:9A58   8   8   JSL $02D78E       ; Integrate before replacing either velocity.
07:9A5C   8   8   LDA $36
07:9A5E   8   8   ASL A
07:9A5F   8   8   ASL A
07:9A60   8   8   TAX               ; Vector index times four is the byte offset.
07:9A61   8   8   REP #$20
07:9A63  16   8   LDA $E20E,X       ; With DB=$06 select signed VX at $E20E plus offset.
07:9A66  16   8   STA $1A           ; Store signed horizontal speed.
07:9A68  16   8   LDA $E210,X       ; Read the adjacent native positive-up VY.
07:9A6B  16   8   STA $1C           ; Store signed vertical speed.
07:9A6D  16   8   SEP #$20
07:9A6F   8   8   LDA $37
07:9A71   8   8   BNE $07:9AA3      ; A nonzero delay only decrements.
07:9A73   8   8   LDA $03
07:9A75   8   8   BNE $07:9A83      ; Use the descending traversal for a nonzero direction latch.
07:9A77   8   8   LDA $36
07:9A79   8   8   INC $36           ; Advance the index while A retains its previous value.
07:9A7B   8   8   CMP #$10
07:9A7D   8   8   BNE $07:9A9D      ; Old index $10 ends this half.
07:9A7F   8   8   INC $03           ; Switch traversal direction.
07:9A81   8   8   BRA $07:9A97      ; Join the brake preparation.
```

### 07:9A83

Traverse the vector list in reverse.

```asm
; Source    M   X   Instruction       Interpretation
07:9A83   8   8   LDA $36
07:9A85   8   8   BEQ $07:9A91      ; Wrap zero to $1F.
07:9A87   8   8   DEC $36           ; Decrement before testing the previous index.
07:9A89   8   8   CMP #$10
07:9A8B   8   8   BNE $07:9A9D      ; Keep stepping unless the old index was $10.
07:9A8D   8   8   DEC $03           ; Restore forward traversal.
07:9A8F   8   8   BRA $07:9A97      ; Prepare braking.
```

### 07:9A91

Reverse traversal wraps at zero.

```asm
; Source    M   X   Instruction       Interpretation
07:9A91   8   8   LDA #$1F
07:9A93   8   8   STA $36           ; Select the last of 32 vector records.
07:9A95   8   8   BRA $07:9A9D      ; Reset the delay.
```

### 07:9A97

Set up the wait counter and reset the vector timer.

```asm
; Source    M   X   Instruction       Interpretation
07:9A97   8   8   LDA #$28
07:9A99   8   8   STA $38           ; Seed 40 for the later wait.
07:9A9B   8   8   INC $35           ; Enter brake phase one.
07:9A9D   8   8   LDA #$06
07:9A9F   8   8   STA $37           ; Six decrements plus the zero test give seven updates per vector.
07:9AA1   8   8   BRA $07:9AE0      ; Continue to the common rotor checks.
```

### 07:9AA3

Delay path.

```asm
; Source    M   X   Instruction       Interpretation
07:9AA3   8   8   DEC $37           ; Decrement without advancing the vector index.
07:9AA5   8   8   BRA $07:9AE0      ; Continue to rotor handling.
```

### 07:9AA7

Brake while native VY is negative.

```asm
; Source    M   X   Instruction       Interpretation
07:9AA7   8   8   LDA $35
07:9AA9   8   8   CMP #$03
07:9AAB   8   8   BEQ $07:9AC4      ; Phase three rises.
07:9AAD   8   8   CMP #$02
07:9AAF   8   8   BEQ $07:9ABC      ; Phase two waits.
07:9AB1   8   8   JSR $9B99         ; Apply +$10 native vertical acceleration before integration.
07:9AB4   8   8   LDA $1D
07:9AB6   8   8   BMI $07:9AE0      ; Remain in braking while the high byte is negative.
07:9AB8   8   8   INC $35           ; Nonnegative speed starts the wait.
07:9ABA   8   8   BRA $07:9AE0      ; Join the rotor checks.
```

### 07:9ABC

Wait until a separate zero observation.

```asm
; Source    M   X   Instruction       Interpretation
07:9ABC   8   8   LDA $38
07:9ABE   8   8   BNE $07:9ADE      ; A positive counter takes the decrement path.
07:9AC0   8   8   INC $35           ; After all 40 decrements enter phase three.
07:9AC2   8   8   BRA $07:9AE0      ; The first rise update occurs on the next call.
```

### 07:9AC4

Rise until the velocity reaches the restart threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:9AC4   8   8   JSR $9B99         ; Apply the same signed acceleration step.
07:9AC7   8   8   REP #$20
07:9AC9  16   8   LDA $1C
07:9ACB  16   8   CMP #$01D0
07:9ACE  16   8   SEP #$20
07:9AD0   8   8   BMI $07:9AE0      ; Continue below $01D0 in the reachable speed range.
07:9AD2   8   8   LDA #$00
07:9AD4   8   8   STA $36           ; Reset the vector index to zero.
07:9AD6   8   8   LDA #$06
07:9AD8   8   8   STA $37           ; Restore the six-count delay.
07:9ADA   8   8   STZ $35           ; Return to the table-driven sweep.
07:9ADC   8   8   BRA $07:9AE0      ; Synchronize the rotor.
```

### 07:9ADE

Wait decrement and common flight tail.

```asm
; Source    M   X   Instruction       Interpretation
07:9ADE   8   8   DEC $38           ; Only the nonzero wait path decrements +$38.
07:9AE0   8   8   JSR $9BE3         ; Copy the integer position before testing the rotor.
07:9AE3   8   8   JSR $9C44         ; A linked mode four ends flight.
07:9AE6   8   8   RTS
```

### 07:9AE7

The first falling state distinguishes terrain before and after the movement step.

```asm
; Source    M   X   Instruction       Interpretation
07:9AE7   8   8   JSR $9BA8         ; Probe the old support, select gravity and integrate.
07:9AEA   8   8   JSL $04C0F7       ; Run terrain resolution again at the new position.
07:9AEE   8   8   LDA $2B
07:9AF0   8   8   BIT #$04
07:9AF2   8   8   BNE $07:9AFE      ; A final floor hit enters the landing code immediately.
07:9AF4   8   8   LDA $36
07:9AF6   8   8   BNE $07:9B55      ; If support existed before movement but is gone now, queue the blast path.
07:9AF8   8   8   LDA #$01
07:9AFA   8   8   STA $2F           ; Keep zero extra floor reach on a continued fall.
07:9AFC   8   8   BRA $07:9B1E      ; Return without entering the run.
```

### 07:9AFE

Landing seeds motion and returns before testing the wall flag.

```asm
; Source    M   X   Instruction       Interpretation
07:9AFE   8   8   REP #$20
07:9B00  16   8   LDA #$0020
07:9B03  16   8   STA $1A           ; Default to positive $0020 in signed 8.8.
07:9B05  16   8   LDA $05
07:9B07  16   8   SEC
07:9B08  16   8   SBC $09DD         ; Subtract the player's integer coordinate. Neither fraction participates.
07:9B0B  16   8   BMI $07:9B12      ; An integer position left of the player retains positive speed.
07:9B0D  16   8   LDA #$FFE0
07:9B10  16   8   STA $1A           ; Equality or a greater integer X chooses -$0020.
07:9B12  16   8   SEP #$20
07:9B14   8   8   STZ $1C           ; Clear the two vertical speed bytes.
07:9B16   8   8   STZ $1D
07:9B18   8   8   STZ $2F           ; Enable the extra floor probe distance.
07:9B1A   8   8   LDA #$06
07:9B1C   8   8   STA $02           ; Enter run substate six. No wall check occurs in this branch.
07:9B1E   8   8   RTS
```

### 07:9B1F

Run checks the previous wall result, timeout and height before any movement.

```asm
; Source    M   X   Instruction       Interpretation
07:9B1F   8   8   LDA $35
07:9B21   8   8   BMI $07:9B55      ; A marked repeat impact exits before decrementing either counter.
07:9B23   8   8   BEQ $07:9B27      ; A clear lock skips decrement.
07:9B25   8   8   DEC $35           ; Decrease the lock before checking this update's new contact.
07:9B27   8   8   JSR $9C7D         ; Subtract one from the 80-count run limit.
07:9B2A   8   8   BCS $07:9B55      ; Zero skips movement, permitting at most 79 moving run calls.
07:9B2C   8   8   JSR $9C86         ; Test integer home Y minus current Y.
07:9B2F   8   8   BCS $07:9B55      ; Exit outside [-128,128).
07:9B31   8   8   JSR $9BF4         ; Accelerate signed X before the terrain step.
07:9B34   8   8   JSR $9BA8         ; Perform the first terrain probe and integrate.
07:9B37   8   8   JSL $04C0F7       ; Refresh contact flags after movement.
07:9B3B   8   8   LDA $2B
07:9B3D   8   8   BIT #$04
07:9B3F   8   8   BNE $07:9B4A      ; Floor and nonfloor paths both call the wall response.
07:9B41   8   8   JSR $9C19         ; Apply wall response while airborne.
07:9B44   8   8   LDA #$01
07:9B46   8   8   STA $2F           ; Disable extra floor reach for the next probe.
07:9B48   8   8   BRA $07:9B5D      ; Return through the common exit.
```

### 07:9B4A

Grounded run contacts.

```asm
; Source    M   X   Instruction       Interpretation
07:9B4A   8   8   JSR $9C19         ; Check wall flags before clearing VY.
07:9B4D   8   8   STZ $1C           ; Zero both speed bytes.
07:9B4F   8   8   STZ $1D
07:9B51   8   8   STZ $2F           ; Allow the wider floor probe.
07:9B53   8   8   BRA $07:9B5D      ; Keep the run active.
```

### 07:9B55

Deferred blast request.

```asm
; Source    M   X   Instruction       Interpretation
07:9B55   8   8   LDA #$04
07:9B57   8   8   STA $01           ; Select primary mode four.
07:9B59   8   8   LDA #$02
07:9B5B   8   8   STA $02           ; Substate two skips fragments and enters the blast on the next body dispatch.
07:9B5D   8   8   RTS               ; Return to the active caller, which still executes its volley and contact tail.
```

### 07:9B5E

Death dispatch distinguishes full defeat, blast only and release only.

```asm
; Source    M   X   Instruction       Interpretation
07:9B5E   8   8   LDA $02
07:9B60   8   8   CMP #$04
07:9B62   8   8   BEQ $07:9B94      ; Substate four goes directly to slot retirement.
07:9B64   8   8   CMP #$02
07:9B66   8   8   BEQ $07:9B8A      ; Substate two skips fragment requests.
07:9B68   8   8   LDA #$02
07:9B6A   8   8   STA $0000         ; Set the shared fragment arguments.
07:9B6D   8   8   LDA #$2B
07:9B6F   8   8   STA $0001
07:9B72   8   8   LDA #$08
07:9B74   8   8   JSL $02D9C0       ; Request the first fragment.
07:9B78   8   8   LDA #$08
07:9B7A   8   8   JSL $02D9C0       ; Repeat the first selector.
07:9B7E   8   8   LDA #$09
07:9B80   8   8   JSL $02D9C0       ; Request the second selector.
07:9B84   8   8   LDA #$09
07:9B86   8   8   JSL $02D9C0       ; Repeat it for four independent requests total.
07:9B8A   8   8   LDA #$04
07:9B8C   8   8   STA $02           ; Queue release for the next dispatch.
07:9B8E   8   8   JSL $04D6E0       ; Request the shared blast.
07:9B92   8   8   BRA $07:9B98      ; Return without freeing the record in this path.
```

### 07:9B94

Retire the body slot.

```asm
; Source    M   X   Instruction       Interpretation
07:9B94   8   8   JSL $02D917       ; Release through the source-marker aware helper, which returns M8 and X16.
```

### 07:9B98

Shared exit.

```asm
; Source    M   X   Instruction       Interpretation
07:9B98   8  16   RTS               ; RTS is width-independent. Release arrives with X16 and the blast path with byte indexes.
```

### 07:9BA8

Capture support before selecting gravity.

```asm
; Source    M   X   Instruction       Interpretation
07:9BA8   8   8   PHP
07:9BA9   8   8   SEP #$20
07:9BAB   8   8   STZ $1E           ; Clear vertical and horizontal acceleration bytes.
07:9BAD   8   8   STZ $1F
07:9BAF   8   8   LDA #$01
07:9BB1   8   8   STA $36           ; Assume support and remember it in the former angle field.
07:9BB3   8   8   JSL $04C0F7       ; Resolve terrain ahead of integration.
07:9BB7   8   8   LDA $2B
07:9BB9   8   8   BIT #$04
07:9BBB   8   8   BNE $07:9BC3      ; An existing floor keeps both accelerations at zero.
07:9BBD   8   8   LDA #$40
07:9BBF   8   8   STA $1E           ; Otherwise subtract $40 from native VY in the integrator.
07:9BC1   8   8   STZ $36           ; Remember that the pre-step floor test failed.
07:9BC3   8   8   JSL $02D6F8       ; Integrate velocity after applying acceleration.
07:9BC7   8   8   PLP               ; Restore the incoming byte widths.
```

### 07:9BC8

Return from integration.

```asm
; Source    M   X   Instruction       Interpretation
07:9BC8   8   8   RTS               ; The fall and run callers now recheck terrain.
```

### 07:9BF4

Accelerate positive or zero horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
07:9BF4   8   8   PHP
07:9BF5   8   8   REP #$20
07:9BF7  16   8   LDA $1A
07:9BF9  16   8   BMI $07:9C09      ; Branch by the sign of the entire 8.8 word.
07:9BFB  16   8   CLC
07:9BFC  16   8   ADC #$0020        ; Add 32 subpixels per update.
07:9BFF  16   8   CMP #$0200
07:9C02  16   8   BCC $07:9C15      ; Below $0200 keep the sum.
07:9C04  16   8   LDA #$0200
07:9C07  16   8   BRA $07:9C15      ; Cap the positive result at two pixels per update.
```

### 07:9C09

Accelerate negative horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
07:9C09  16   8   SEC
07:9C0A  16   8   SBC #$0020        ; Subtract 32 subpixels.
07:9C0D  16   8   CMP #$FE00
07:9C10  16   8   BCS $07:9C15      ; Unsigned results at least $FE00 are within the negative cap here.
07:9C12  16   8   LDA #$FE00
07:9C15  16   8   STA $1A           ; Write the clamped word from either path.
07:9C17  16   8   PLP               ; Restore the caller's status.
```

### 07:9C18

Return after acceleration.

```asm
; Source    M   X   Instruction       Interpretation
07:9C18   8   8   RTS               ; The next body call is the pre-movement terrain helper.
```

### 07:9C19

Mark a repeated wall impact during the nonzero cooldown.

```asm
; Source    M   X   Instruction       Interpretation
07:9C19   8   8   PHP
07:9C1A   8   8   SEP #$20
07:9C1C   8   8   LDA $2B
07:9C1E   8   8   BIT #$03          ; Test either wall bit in the current contact byte.
07:9C20   8   8   BEQ $07:9C42      ; No side contact preserves velocity.
07:9C22   8   8   LDA $35
07:9C24   8   8   BEQ $07:9C2C      ; Zero lock permits a fresh reversal.
07:9C26   8   8   ORA #$80
07:9C28   8   8   STA $35           ; A repeat sets bit seven while preserving the remaining delay.
07:9C2A   8   8   BRA $07:9C42      ; Return without reversing. The next run call reads the marked byte as negative.
```

### 07:9C2C

Reverse facing and horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
07:9C2C   8   8   LDA #$04
07:9C2E   8   8   STA $35           ; Set four. The next three run calls decrement to three, two and one before the wall test.
07:9C30   8   8   LDA $11
07:9C32   8   8   EOR #$40          ; Toggle horizontal facing only.
07:9C34   8   8   STA $11           ; Store both live and saved attributes.
07:9C36   8   8   STA $10
07:9C38   8   8   REP #$20          ; Negate both speed bytes together.
07:9C3A  16   8   LDA $1A
07:9C3C  16   8   EOR #$FFFF
07:9C3F  16   8   INC A
07:9C40  16   8   STA $1A           ; Write the reversed velocity.
07:9C42  16   8   PLP               ; PLP also serves the M8 early exits and restores the byte caller.
```

### 07:9C43

Wall response exit.

```asm
; Source    M   X   Instruction       Interpretation
07:9C43   8   8   RTS               ; Return with the caller's widths.
```

### 07:9C7D

Test the countdown before run movement.

```asm
; Source    M   X   Instruction       Interpretation
07:9C7D   8   8   PHP
07:9C7E   8   8   SEP #$20
07:9C80   8   8   DEC $38           ; Decrease the remaining time first.
07:9C82   8   8   BEQ $07:9C9A      ; A transition from one to zero sets carry through the shared exit.
07:9C84   8   8   BRA $07:9C97      ; Otherwise clear carry.
```

### 07:9C86

The run height check uses a biased unsigned comparison.

```asm
; Source    M   X   Instruction       Interpretation
07:9C86   8   8   PHP
07:9C87   8   8   REP #$20
07:9C89  16   8   LDA $3A
07:9C8B  16   8   SEC
07:9C8C  16   8   SBC $08           ; Subtract the current integer Y from the home word.
07:9C8E  16   8   CLC
07:9C8F  16   8   ADC #$0080        ; Bias by 128 pixels.
07:9C92  16   8   CMP #$0100
07:9C95  16   8   BCS $07:9C9A      ; An unsigned value of 256 or more rejects the movement.
07:9C97  16   8   PLP               ; Restore the caller. The countdown can also enter this PLP in byte mode.
```

### 07:9C98

Successful run gates.

```asm
; Source    M   X   Instruction       Interpretation
07:9C98   8   8   CLC               ; Clear carry to permit the next test or movement.
07:9C99   8   8   RTS
```

### 07:9C9A

A run gate failed.

```asm
; Source    M   X   Instruction       Interpretation
07:9C9A  16   8   PLP               ; Restore status from the height test or the byte-mode timer.
```

### 07:9C9B

Run stop signal.

```asm
; Source    M   X   Instruction       Interpretation
07:9C9B   8   8   SEC               ; Return carry set.
07:9C9C   8   8   RTS
```

### 07:9C9D

The hover gate uses the same subtraction with a narrower interval.

```asm
; Source    M   X   Instruction       Interpretation
07:9C9D   8   8   PHP
07:9C9E   8   8   REP #$20
07:9CA0  16   8   LDA $3A
07:9CA2  16   8   SEC
07:9CA3  16   8   SBC $08           ; Subtract current integer Y after movement.
07:9CA5  16   8   CLC
07:9CA6  16   8   ADC #$0030        ; Add 48 pixels.
07:9CA9  16   8   CMP #$0060
07:9CAC  16   8   BCS $07:9CB1      ; Reject values at or above 96 after biasing.
07:9CAE  16   8   PLP               ; Restore status before reporting success.
```

### 07:9CAF

Hover continues.

```asm
; Source    M   X   Instruction       Interpretation
07:9CAF   8   8   CLC               ; Carry clear permits another unmodified hover step.
07:9CB0   8   8   RTS
```

### 07:9CB1

Hover hit an edge.

```asm
; Source    M   X   Instruction       Interpretation
07:9CB1  16   8   PLP               ; Restore status first.
```

### 07:9CB2

Turn signal.

```asm
; Source    M   X   Instruction       Interpretation
07:9CB2   8   8   SEC               ; Carry set enters the velocity-reversal path.
07:9CB3   8   8   RTS
```

### 07:9CB4

Attempt one rotor allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:9CB4   8   8   PHP               ; Save caller widths.
07:9CB5   8   8   JSL $02D8DE       ; Find a projectile slot. Both results return byte A with word indexes.
```

### 07:9CB9

Create a bidirectional body and rotor link only after successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:9CB9   8  16   BNE $07:9CEF      ; Failure branches to the saved-status return without writing body +$3C.
07:9CBB   8  16   REP #$30          ; Use words for integer positions and links.
07:9CBD  16  16   LDA $08
07:9CBF  16  16   STA $0008,X       ; Copy integer Y.
07:9CC2  16  16   LDA $05
07:9CC4  16  16   STA $0005,X       ; Copy integer X.
07:9CC7  16  16   TDC
07:9CC8  16  16   STA $003E,X       ; Store the body's direct page in rotor +$3E.
07:9CCB  16  16   STX $3C           ; Store the rotor slot address in body +$3C.
07:9CCD  16  16   SEP #$20
07:9CCF   8  16   LDA #$03
07:9CD1   8  16   STA $000A,X       ; Set projectile ID three.
07:9CD4   8  16   INC $0000,X       ; Activate the slot and clear its three mode bytes.
07:9CD7   8  16   STZ $0001,X
07:9CDA   8  16   STZ $0002,X
07:9CDD   8  16   STZ $0003,X
07:9CE0   8  16   LDA $16
07:9CE2   8  16   STA $0016,X       ; Copy the actor resource index.
07:9CE5   8  16   LDA $11
07:9CE7   8  16   STA $0011,X       ; Copy the body attributes.
07:9CEA   8  16   LDA $18
07:9CEC   8  16   STA $0018,X       ; Copy the remaining resource byte.
07:9CEF   8  16   PLP               ; Restore the parent widths.
```

### 07:9CF0

Rotor allocation exit.

```asm
; Source    M   X   Instruction       Interpretation
07:9CF0   8   8   RTS               ; The initializer does not branch on a returned result.
```

### 07:9BE3

Copy the two integer coordinates through the saved rotor link.

```asm
; Source    M   X   Instruction       Interpretation
07:9BE3   8   8   PHP
07:9BE4   8   8   REP #$30
07:9BE6  16  16   LDX $3C           ; Use +$3C directly, without a validity or ownership test.
07:9BE8  16  16   LDA $08
07:9BEA  16  16   STA $0008,X       ; Leave rotor Y fraction at +$07 intact.
07:9BED  16  16   LDA $05
07:9BEF  16  16   STA $0005,X       ; Leave rotor X fraction at +$04 intact.
07:9BF2  16  16   PLP               ; Restore caller widths.
```

### 07:9BF3

Link-copy return.

```asm
; Source    M   X   Instruction       Interpretation
07:9BF3   8   8   RTS               ; Both active flight and drill recovery use this helper.
```

### 07:9C44

Switch from flight to fall when the linked rotor enters mode four.

```asm
; Source    M   X   Instruction       Interpretation
07:9C44   8   8   PHP
07:9C45   8   8   SEP #$20
07:9C47   8   8   REP #$10          ; Widen indexes only for the slot address.
07:9C49   8  16   LDX $3C
07:9C4B   8  16   LDA $0001,X       ; Read the linked primary mode, without testing its ID or reverse link.
07:9C4E   8  16   CMP #$04
07:9C50   8  16   BNE $07:9C7B      ; Only mode four ends flight.
07:9C52   8  16   STA $02           ; Use that same four as the body movement substate.
07:9C54   8  16   INC $26           ; Raise contact damage from two to three.
07:9C56   8  16   JSL $02E13F       ; Resolve facing from the player and actor integer X words.
07:9C5A   8  16   LDA $11
07:9C5C   8  16   EOR #$40          ; Reverse the resulting direction.
07:9C5E   8  16   STA $11
07:9C60   8  16   STA $10           ; Cache the flipped attribute byte.
07:9C62   8  16   STZ $1A           ; A is eight bits. Clear the low VX byte only, retaining the signed high byte.
07:9C64   8  16   STZ $35           ; Reset the wall delay and pre-step support scratch.
07:9C66   8  16   STZ $36
07:9C68   8  16   JSR $9D04         ; Attempt the rotating pair while the old rotor may still occupy a slot.
07:9C6B   8  16   LDA #$50
07:9C6D   8  16   STA $38           ; Start the run budget at 80. Falling does not decrement it.
07:9C6F   8  16   LDA #$13
07:9C71   8  16   JSL $018000       ; Submit the shared feedback request even if no arc was allocated.
07:9C75   8  16   LDA #$02
07:9C77   8  16   JSL $04B967       ; Select the falling pose.
07:9C7B   8  16   PLP               ; Restore the incoming byte widths.
```

### 07:9C7C

Rotor test exit.

```asm
; Source    M   X   Instruction       Interpretation
07:9C7C   8   8   RTS               ; Return to the flight tail.
```

### 07:9BC9

The regular pair timer is tested before decrement.

```asm
; Source    M   X   Instruction       Interpretation
07:9BC9   8   8   PHP
07:9BCA   8   8   SEP #$20
07:9BCC   8   8   LDA $39
07:9BCE   8   8   BNE $07:9BDF      ; Nonzero countdown bypasses firing.
07:9BD0   8   8   JSR $9CF1         ; Attempt two allocations independently.
07:9BD3   8   8   LDA #$13
07:9BD5   8   8   JSL $018000       ; Submit the request regardless of availability.
07:9BD9   8   8   LDA #$17
07:9BDB   8   8   STA $39           ; Reload 23 for a 24-call cycle.
07:9BDD   8   8   BRA $07:9BE1      ; Skip decrement on the firing call.
```

### 07:9BDF

Ordinary timer tick.

```asm
; Source    M   X   Instruction       Interpretation
07:9BDF   8   8   DEC $39           ; Count down to zero.
07:9BE1   8   8   PLP               ; Restore the caller's status.
```

### 07:9BE2

Return to the active loop.

```asm
; Source    M   X   Instruction       Interpretation
07:9BE2   8   8   RTS               ; Continue with animation and contact.
```

### 07:9CF1

Regular pair begins with variant zero.

```asm
; Source    M   X   Instruction       Interpretation
07:9CF1   8   8   PHP
07:9CF2   8   8   SEP #$20
07:9CF4   8   8   STZ $0000         ; Clear the scratch variant.
07:9CF7   8   8   JSR $9D19         ; The first attempt leaves byte A and word indexes.
```

### 07:9CFA

Regular pair attempts variant one even when the first attempt failed.

```asm
; Source    M   X   Instruction       Interpretation
07:9CFA   8  16   LDA #$01
07:9CFC   8  16   STA $0000         ; Load the other side into scratch.
07:9CFF   8  16   JSR $9D19         ; Call the same allocator.
07:9D02   8  16   PLP               ; Restore the regular caller's byte widths.
```

### 07:9D03

Regular pair return.

```asm
; Source    M   X   Instruction       Interpretation
07:9D03   8   8   RTS               ; No free-slot count is returned.
```

### 07:9D04

Rotating pair uses the same independent allocation helper with bit seven set.

```asm
; Source    M   X   Instruction       Interpretation
07:9D04   8  16   PHP
07:9D05   8  16   SEP #$20
07:9D07   8  16   LDA #$80
07:9D09   8  16   STA $0000         ; Store variant $80.
07:9D0C   8  16   JSR $9D19         ; Try the first member.
07:9D0F   8  16   LDA #$81
07:9D11   8  16   STA $0000         ; Store variant $81.
07:9D14   8  16   JSR $9D19         ; Try the second member independently.
07:9D17   8  16   PLP               ; Restore the rotor-loss caller's M8 and X16.
```

### 07:9D18

Rotating pair return.

```asm
; Source    M   X   Instruction       Interpretation
07:9D18   8  16   RTS               ; Continue the rotor-loss transition.
```

### 07:9D19

Common arc slot request.

```asm
; Source    M   X   Instruction       Interpretation
07:9D19   8   8   JSL $02D8DE       ; The first regular request arrives with X8, later calls can have X16. The allocator normalizes both widths internally.
```

### 07:9D1D

Set up the allocated child with an owner link and variant-specific facing.

```asm
; Source    M   X   Instruction       Interpretation
07:9D1D   8  16   BNE $07:9D65      ; A failed request reaches RTS without writing the child.
07:9D1F   8  16   REP #$30
07:9D21  16  16   LDA $08
07:9D23  16  16   STA $0008,X       ; Copy the integer Y coordinate.
07:9D26  16  16   LDA $05
07:9D28  16  16   STA $0005,X       ; Copy the integer X coordinate.
07:9D2B  16  16   TDC
07:9D2C  16  16   STA $003E,X       ; Save the body direct page in projectile +$3E.
07:9D2F  16  16   SEP #$20
07:9D31   8  16   LDA #$04
07:9D33   8  16   STA $000A,X       ; Select projectile four.
07:9D36   8  16   INC $0000,X       ; Activate the child.
07:9D39   8  16   LDA $0000
07:9D3C   8  16   STA $000B,X       ; Copy the full variant byte.
07:9D3F   8  16   STZ $0001,X       ; Reset all three child mode bytes.
07:9D42   8  16   STZ $0002,X
07:9D45   8  16   STZ $0003,X
07:9D48   8  16   LDA $16
07:9D4A   8  16   STA $0016,X       ; Copy the resource bytes from the owner.
07:9D4D   8  16   LDA $18
07:9D4F   8  16   STA $0018,X
07:9D52   8  16   LDA $11
07:9D54   8  16   STA $0011,X       ; Copy the facing and other attributes.
07:9D57   8  16   LDA $0000
07:9D5A   8  16   BIT #$01
07:9D5C   8  16   BNE $07:9D65      ; Odd variants keep the owner facing.
07:9D5E   8  16   LDA $11
07:9D60   8  16   EOR #$40
07:9D62   8  16   STA $0011,X       ; Even variants store the toggled horizontal facing.
07:9D65   8  16   RTS
```

### 02:D8DE

Shared projectile pool search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8   8   REP #$30          ; Force both widths to 16.
02:D8E0  16  16   LDX #$1318        ; The first slot is $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; A zero header word is available.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Step by $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; The exclusive limit $1518 permits eight records.
02:D8F3  16  16   SEP #$20          ; Restore only byte A.
02:D8F5   8  16   LDA #$01          ; Nonzero means exhaustion.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return an available projectile index.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20          ; Keep X wide.
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Initialize the child receiver byte to three.
02:D8FF   8  16   SEP #$22          ; Set Z for success.
02:D901   8  16   RTL
```

### 04:C0F7

The body calls this service twice on both falling and running steps.

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP               ; Preserve caller status and direct page.
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30
04:C0FB  16  16   LDA $20           ; Use the word at body +$20, here $BCD3.
04:C0FD  16  16   BEQ $04:C114      ; A zero descriptor skips both axes.
04:C0FF  16  16   TDC
04:C100  16  16   TAX               ; Transfer the body address from D to X.
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD               ; Set D to zero for solver scratch.
04:C105  16  16   STZ $14           ; Clear the shared contact scratch word.
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00        ; Preserve the adjacent byte while clearing +$2B.
04:C10C  16  16   STA $2B,X
04:C10E  16  16   JSR $C1E5         ; Resolve horizontal motion first.
04:C111  16  16   JSR $C126         ; Then check the vertical direction or stationary support.
04:C114  16  16   PLD               ; Restore the body direct page.
04:C115  16  16   PLP               ; Restore entry widths. The stationary early exit can arrive with M8/X8.
```

### 04:C116

Terrain return.

```asm
; Source    M   X   Instruction       Interpretation
04:C116   8   8   RTL               ; These body callers regain byte A and byte indexes.
```

### 04:C1E5

Use the descriptor side extent only after an integer X change.

```asm
; Source    M   X   Instruction       Interpretation
04:C1E5  16  16   REP #$30
04:C1E7  16  16   LDA $05,X
04:C1E9  16  16   SEC
04:C1EA  16  16   SBC $22,X         ; Subtract the integer X saved by the normal enemy scheduler.
04:C1EC  16  16   STA $00           ; Keep the displacement in solver scratch.
04:C1EE  16  16   SEP #$20
04:C1F0   8  16   BEQ $04:C23E      ; An unchanged integer X skips all side probes even with nonzero VX.
04:C1F2   8  16   LDY $20,X         ; Body descriptor $06:BCD3 uses zero X and Y center offsets.
04:C1F4   8  16   LDA $0005,Y
04:C1F7   8  16   BIT $11,X
04:C1F9   8  16   BVC $04:C1FE      ; Optionally mirror the center, which is zero for this body.
04:C1FB   8  16   EOR #$FF
04:C1FD   8  16   INC A
04:C1FE   8  16   BIT $00
04:C200   8  16   BPL $04:C208      ; Choose the side using bit seven of the displacement low byte.
04:C202   8  16   SEC
04:C203   8  16   SBC $0007,Y       ; Subtract the eight-pixel side extent for motion left.
04:C206   8  16   BRA $04:C20C      ; Continue at the side sample.
```

### 04:C208

The side probe order is center, four above and four below.

```asm
; Source    M   X   Instruction       Interpretation
04:C208   8  16   CLC
04:C209   8  16   ADC $0007,Y       ; Add eight pixels for motion right.
04:C20C   8  16   STA $29,X         ; Store signed horizontal offset at actor +$29.
04:C20E   8  16   LDA $0006,Y
04:C211   8  16   STA $2A,X         ; Start with Y offset zero.
04:C213   8  16   JSR $C24E         ; Check the leading edge center.
04:C216   8  16   BNE $04:C23E      ; Stop after a nonzero material response.
04:C218   8  16   LDY $20,X
04:C21A   8  16   LDA $0006,Y
04:C21D   8  16   SEC
04:C21E   8  16   SBC $0008,Y       ; Subtract half-height eight.
04:C221   8  16   CLC
04:C222   8  16   ADC $0009,Y       ; Add the inset four, giving -4.
04:C225   8  16   STA $2A,X         ; Store the second sample height.
04:C227   8  16   JSR $C24E         ; Probe the upper side point.
04:C22A   8  16   BNE $04:C23E      ; Stop on a nonzero response.
04:C22C   8  16   LDY $20,X
04:C22E   8  16   LDA $0006,Y
04:C231   8  16   CLC
04:C232   8  16   ADC $0008,Y
04:C235   8  16   SEC
04:C236   8  16   SBC $0009,Y       ; The last offset is half-height minus inset, or +4.
04:C239   8  16   STA $2A,X         ; Save the lower side offset.
04:C23B   8  16   JSR $C24E         ; Check the lower side point.
04:C23E   8  16   REP #$30          ; Restore both word widths before the vertical solver.
04:C240  16  16   RTS
```

### 04:C117

Stationary vertical state.

```asm
; Source    M   X   Instruction       Interpretation
04:C117  16  16   LDA $14
04:C119  16  16   BEQ $04:C17B      ; Zero scratch $14 still allows a support probe.
04:C11B  16  16   SEP #$30          ; Otherwise take the short return with byte widths.
04:C11D   8   8   RTS
```

### 04:C11E

Resolve the no-integer-Y-change case from native VY.

```asm
; Source    M   X   Instruction       Interpretation
04:C11E  16  16   LDA $1C,X
04:C120  16  16   BEQ $04:C117      ; Zero speed selects the stationary check.
04:C122  16  16   BPL $04:C12E      ; Positive native velocity selects the ceiling route.
04:C124  16  16   BRA $04:C17B      ; Negative native velocity checks the floor.
```

### 04:C126

Classify the integer Y delta.

```asm
; Source    M   X   Instruction       Interpretation
04:C126  16  16   LDA $08,X
04:C128  16  16   CMP $24,X         ; Compare against scheduler snapshot +$24.
04:C12A  16  16   BEQ $04:C11E      ; When Y did not change, consult velocity.
04:C12C  16  16   BPL $04:C17B      ; An increasing integer Y selects floor handling.
```

### 04:C17B

The floor probe uses +$2F to distinguish falling and grounded reach.

```asm
; Source    M   X   Instruction       Interpretation
04:C17B  16  16   SEP #$20
04:C17D   8  16   LDY #$0004        ; Default to four extra vertical pixels.
04:C180   8  16   LDA $1F2E
04:C183   8  16   BEQ $04:C188      ; A zero global $1F2E keeps four.
04:C185   8  16   LDY #$0006        ; A nonzero global raises the extension to six.
04:C188   8  16   LDA $2F,X
04:C18A   8  16   BEQ $04:C18F      ; A zero body +$2F permits this extension.
04:C18C   8  16   LDY #$0000        ; A nonzero body +$2F removes the extension entirely.
04:C18F   8  16   TYA
04:C190   8  16   ORA #$80
04:C192   8  16   STA $08           ; Keep the extension in scratch and mark the first probe with bit seven.
04:C194   8  16   LDY $20,X
04:C196   8  16   LDA $0006,Y
04:C199   8  16   CLC
04:C19A   8  16   ADC $0008,Y       ; The body has center Y zero and half-height eight.
04:C19D   8  16   STA $2A,X         ; Save nominal bottom offset eight.
04:C19F   8  16   LDA $0005,Y
04:C1A2   8  16   BIT $11,X
04:C1A4   8  16   BVC $04:C1A9      ; Mirror the center as needed.
04:C1A6   8  16   EOR #$FF
04:C1A8   8  16   INC A
04:C1A9   8  16   STA $29,X         ; Store center X offset zero.
04:C1AB   8  16   JSR $C4F7         ; First sample the bottom center.
04:C1AE   8  16   BNE $04:C1E2      ; Stop on the first nonzero result.
04:C1B0   8  16   LDA $08
04:C1B2   8  16   AND #$7F
04:C1B4   8  16   STA $08           ; Clear the center marker for both outer probes.
04:C1B6   8  16   LDY $20,X
04:C1B8   8  16   LDA $0005,Y
04:C1BB   8  16   BIT $11,X
04:C1BD   8  16   BVC $04:C1C2      ; Use the same optional center mirroring.
04:C1BF   8  16   EOR #$FF
04:C1C1   8  16   INC A
04:C1C2   8  16   SEC
04:C1C3   8  16   SBC $0007,Y       ; Subtract eight to get the left edge.
04:C1C6   8  16   STA $29,X         ; Store signed X offset -8.
04:C1C8   8  16   JSR $C4F7         ; Test the left bottom corner.
04:C1CB   8  16   BNE $04:C1E2      ; Stop on a nonzero result.
04:C1CD   8  16   LDY $20,X
04:C1CF   8  16   LDA $0005,Y
04:C1D2   8  16   BIT $11,X
04:C1D4   8  16   BVC $04:C1D9      ; Apply facing to the center offset before adding the right extent.
04:C1D6   8  16   EOR #$FF
04:C1D8   8  16   INC A
04:C1D9   8  16   CLC
04:C1DA   8  16   ADC $0007,Y       ; Add eight for the right edge.
04:C1DD   8  16   STA $29,X         ; Store signed X offset +8.
04:C1DF   8  16   JSR $C4F7         ; Check the right bottom corner last.
04:C1E2   8  16   REP #$30          ; Restore word widths for the caller.
04:C1E4  16  16   RTS
```

### 04:C4F7

Apply the lookahead to the terrain read, then restore the true bottom offset.

```asm
; Source    M   X   Instruction       Interpretation
04:C4F7   8  16   LDA $2A,X
04:C4F9   8  16   PHA               ; Save the original +$2A.
04:C4FA   8  16   LDA $08
04:C4FC   8  16   AND #$7F          ; Discard the first-probe marker bit.
04:C4FE   8  16   CLC
04:C4FF   8  16   ADC $2A,X
04:C501   8  16   STA $2A,X         ; Temporarily use +8, +12 or +14 for this body's bottom sample.
04:C503   8  16   JSR $BE62         ; Query the material at the extended probe.
04:C506   8  16   STA $2E,X         ; Record the material at body +$2E.
04:C508   8  16   STA $18
04:C50A   8  16   AND #$3F          ; The low six material bits select a two-byte dispatch index.
04:C50C   8  16   ASL A
04:C50D   8  16   XBA
04:C50E   8  16   LDA #$00
04:C510   8  16   XBA
04:C511   8  16   TAY
04:C512   8  16   STY $28           ; Save the doubled offset.
04:C514   8  16   STX $2C           ; Save the actor base before indexing the handler table.
04:C516   8  16   PLA
04:C517   8  16   STA $2A,X         ; Restore the nominal +8 before resolving the material.
04:C519   8  16   LDX $2C
04:C51B   8  16   LDA #$FB
04:C51D   8  16   AND $2B,X
04:C51F   8  16   STA $2B,X         ; Clear the floor bit before this sample.
04:C521   8  16   STZ $01
04:C523   8  16   STZ $03
04:C525   8  16   LDA $2A,X
04:C527   8  16   STA $02           ; Store the unextended vertical offset in scratch.
04:C529   8  16   BPL $04:C52D      ; A nonnegative offset needs no sign extension.
04:C52B   8  16   DEC $03
04:C52D   8  16   LDY $05,X
04:C52F   8  16   STY $10           ; Snapshot the current integer position for resolution.
04:C531   8  16   LDY $08,X
04:C533   8  16   STY $12           ; Save integer Y.
04:C535   8  16   LDX $28
04:C537   8  16   JSR ($C553,X)     ; Call the selected material routine in bank $04.
04:C53A   8  16   BEQ $04:C54D      ; A zero result takes the miss path.
04:C53C   8  16   LDX $2C           ; Restore X to the actor base on success.
04:C53E   8  16   LDA #$04
04:C540   8  16   ORA $2B,X
04:C542   8  16   STA $2B,X         ; Set bit two in the contact byte read by Earth Commander.
04:C544   8  16   JSR $C97C         ; Continue the common contact response.
04:C547   8  16   JSR $C241         ; Apply the common coordinate restore rule.
04:C54A   8  16   LDA #$01          ; A successful probe returns one to skip the later samples.
04:C54C   8  16   RTS
```

### 04:C54D

Floor miss path.

```asm
; Source    M   X   Instruction       Interpretation
04:C54D   8  16   LDX $2C           ; Restore the actor base.
04:C54F   8  16   JSR $C241         ; Use the same coordinate restore service before returning.
04:C552   8  16   RTS
```

### 07:9B99

Acceleration used during both brake and rise phases.

```asm
; Source    M   X   Instruction       Interpretation
07:9B99   8   8   PHP
07:9B9A   8   8   SEP #$20
07:9B9C   8   8   LDA #$10
07:9B9E   8   8   STA $1E           ; Set the positive native Y increment to $10.
07:9BA0   8   8   STZ $1F           ; Zero the horizontal increment.
07:9BA2   8   8   JSL $02D736       ; Update native vertical speed before integrating the step.
07:9BA6   8   8   PLP               ; Restore caller status.
```

### 07:9BA7

Flight acceleration return.

```asm
; Source    M   X   Instruction       Interpretation
07:9BA7   8   8   RTS               ; The caller tests the updated vertical velocity.
```

### 04:CB74

The same +$2F flag controls the ID $12 branch of the shared weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Use word indexes and keep the caller's byte accumulator.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Keep the low seven HP bits.
04:CB7C   8  16   BEQ $04:CBBF      ; Reject a zero-HP target.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; Skip during the target's nonzero damage timer.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; Test the previous submission before the new one at $07:99EE.
04:CB86   8  16   LDX #$10D8        ; Begin with the first weapon record.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Skip empty records.
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip records with nonzero +$30.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2      ; Other IDs follow separate filters.
04:CB9C   8  16   LDA $2F           ; Read the body's current flag, not the weapon's.
04:CB9E   8  16   BNE $04:CBB3      ; A nonzero flag advances to the next record before overlap testing.
04:CBA0   8  16   BRA $04:CBAA      ; A clear flag permits the ordinary overlap test.
```

### 04:CBB3

Advance one weapon record and test the exclusive end.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21          ; Widen A and clear carry.
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Weapon stride is $40.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318
04:CBBD  16  16   BCC $04:CB89      ; Scan nine records from $10D8 to below $1318, then return zero.
```

### 04:CBBF

No eligible weapon result.

```asm
; Source    M   X   Instruction       Interpretation
04:CBBF  16  16   SEP #$30          ; Normalize to byte widths for both loop exhaustion and early rejection.
04:CBC1   8   8   LDA #$00          ; A zero result continues toward the player check.
04:CBC3   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-EarthCommander.md`
- `docs/enemies/native/conversion-progress.json`
- `docs/enemies/native/projectile-source.json`
- `XSharp.Enemies.X3/Enemies/Functional/EarthCommander.cs`
- `XSharp.Enemies.X3/Enemies/Functional/EarthCommanderParts.cs`
- `XSharp.Tests/X3EarthCommanderReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/05.xlevel`

## Open questions

- EarthCommander.MoveOnGround compares full positions on landing. At body X=100.25 and player X=100.75, the managed test chooses +32 subpixels per update. The native integer comparison sees a tie and chooses -32. Reachability of this pair was not tested.
- MoveOnGround can check BlockedLeft or BlockedRight immediately after changing Fall to Run. Native +$02=$04 returns after landing without calling the wall helper. The C# method also has no explicit fall-exit test for a floor hit before movement followed by a miss. A corner or ledge replay would be needed to measure either effect.
- A failed rotor allocation leaves +$3C untouched in this initializer. Later flight code copies to the indexed slot and tests only its mode. XSharp uses a typed reference. The actual previous slot contents on allocation failure are unresolved.
- No live input, controller test or frame comparison was run. The general terrain material handlers, alternate scheduler passes, projectile internals and special attack linkage were not revalidated.
