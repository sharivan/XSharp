# X3 — Caterkiller patrol, tread scheduling and bomb capture

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Body ID $0B dispatches independently of the $27 tread and two $05 shots. The 32-update wait begins after initialization. A word write clears the hold command during setup and the next body update restores it. Dive motion crosses the speed threshold on the 77th unobstructed accelerating step. The late weapon scan can redirect normal action or defeat into a private reaction. The seven primary X3 packages listed here contain 31 type-three ID $0B records, including stage 05 index four at (816,1632), subtype $80. These are placement records, independent of runtime admission. In the ordinary passes the projectile loop precedes bodies, and helpers follow them. The tread can initialize in the body creation update. Newly requested enemy shots must wait for a later projectile pass. Receiver five and attack eight give response $84, linking the body and weapon without direct damage. The body enters mode $0A. The carrier bit selects a word coordinate copy. When the bit and linked submission byte are both clear, the body requests mode four with action zero, which routes through the ordinary defeat sequence.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Caterkiller direct page | +$01 | 1 | Primary mode byte used directly as a word-table offset. The ordinary main pass visits 15 slots at $0D18..$1098, stride $40. | `07:A2A5`, `07:A30A`, `07:A33F`, `07:A34B` |
| Caterkiller direct page | +$02 | 1 | Even offset for active actions. In mode four a zero value requests the defeat sequence and a nonzero value releases immediately. | `07:A317`, `07:A341`, `07:A34D`, `07:A392`, `07:A3A8`, `07:A43E`, `07:A450`, `07:A4E7`, `07:A516` |
| Caterkiller direct page | +$05 | 2 | Little-endian X pixel coordinate. The wall probe saves and restores only the integer word. | `07:A49F`, `07:A4B7`, `07:A4BE` |
| Caterkiller direct page | +$08 | 2 | Y pixel coordinate. Support is probed 32 pixels above or below the body. | `07:A48B`, `07:A496`, `07:A49D`, `07:A4C1` |
| Caterkiller direct page | +$0B | 1 | Placement bit 7 selects left support. The initialization path sets facing bit 6 for this orientation. | `07:A2C9`, `07:A4A2`, `07:A4C5` |
| Caterkiller direct page | +$0E | 1 | Submission flags. The normal loop clears bit 7 before the action. A zero result after the draw call sends the actor to non-effect retirement. | `00:DD1E`, `07:A339` |
| Caterkiller direct page | +$1C | 2 | Signed 8.8 velocity in subpixels per update with positive upward. Initial $FF40 descends by 192. | `07:A2E2`, `07:A37C`, `07:A380`, `07:A3EA`, `07:A40D`, `07:A430`, `07:A4DD` |
| Caterkiller direct page | +$1E | 1 | Dive acceleration of five subpixels per update squared, subtracted from signed Y speed. | `07:A2E6`, `07:A38A`, `07:A3FD` |
| Caterkiller direct page | +$1F | 1 | Desired helper motion. Zero is down, one is up and two holds the current frame. The word clear at +$1E supersedes the early byte setup. | `07:A2C7`, `07:A2E6`, `07:A360`, `07:A38E`, `07:A3A4`, `07:A3AE`, `07:A3E6`, `07:A3F5`, `07:A438`, `07:A4E3` |
| Caterkiller direct page | +$20 | 2 | DBR-relative descriptor offset $BD1B. The ten bytes at $06:BD1B describe centered half extents (12,18) and (15,18). | `07:A2EF`, `07:A4B9` |
| Caterkiller direct page | +$27 | 1 | HP. The special reaction sets 32, then writes one on each update that starts with a zero countdown. | `07:A447`, `07:A50E` |
| Caterkiller direct page | +$2B | 1 | Contact flags. Masks $01 and $02 test the right and left walls, $04 the floor and $08 the ceiling. | `07:A3B4`, `07:A3D7`, `07:A41D`, `07:A4C9`, `07:A4CF` |
| Caterkiller direct page | +$37 | 1 | Recovery latch. Set by terminating the moving dive and reset at the upper turn. | `07:A2C3`, `07:A3F7`, `07:A405`, `07:A434` |
| Caterkiller direct page | +$38 | 1 | Byte timer reused for 32 initial ticks, 40-tick dive and recovery pauses, 16 upper-turn ticks and the 48-tick special hit. | `07:A2C1`, `07:A362`, `07:A386`, `07:A3FB`, `07:A401`, `07:A43C`, `07:A44B`, `07:A512` |
| Caterkiller direct page | +$39 | 2 | Little-endian 288-update volley hold. Counts down without consulting child success. | `07:A39B`, `07:A3C5` |
| Caterkiller direct page | +$3B | 2 | Saved cruise velocity restored before reversal after a dive. | `07:A37E`, `07:A40B` |
| ROM data bank $06 | $E2C0 | 5 | Event $0B uses offset $32 from $E28E, stride five. The row supplies assembly $1F, lookup index $08, contact damage two, five HP and receiver five. | `07:A2B7` |
| Helper $27 | +$01 | 1 | Mode two follows an occupied owner. Mode four releases on its next dispatch. | `02:F93A`, `02:F951`, `02:F97A` |
| Helper $27 | +$02 | 1 | Tread action offsets zero, two and four select downward, upward and hold. | `02:F957`, `02:F97E`, `02:F9CC`, `02:F9D7`, `02:F9DC` |
| Helper $27 | +$1A | 2 | Raw low-WRAM body address stored by the allocating actor. No reciprocal helper pointer is written by this constructor. | `07:A585`, `02:F95E`, `02:F994`, `02:F9A6`, `02:F9B6` |
| Projectile $05 | +$35 | 2 | Raw body address copied from the caller direct page. Distinct from the tread link at +$1A. | `07:A542` |
| Low WRAM | $1F26 | 1 | Enemy projectile scan selector. Zero uses the ordinary occupied-slot loop before the body pass. | `00:D9B1` |
| Low WRAM | $1F27 | 1 | Enemy body scan selector. Zero uses the ordinary occupied-slot loop. | `00:D9CB` |
| Low WRAM | $1F29 | 1 | Helper scan selector. Zero permits new positive occupancy bytes to dispatch in the later helper loop. | `00:DA16` |
| Projectile $05 | +$0B | 1 | Oriented index. Zero and one select lower and upper leftward shots. Facing bit 6 converts them to two and three for the rightward pair. | `04:EDB9`, `04:EDBB`, `04:EEBE`, `04:EEDF` |
| Projectile $05 | +$20 | 2 | Data-bank-relative offset changing from $D18B to $D195 when charge ends. | `04:EDDF`, `04:EED8` |
| Projectile $05 | +$38 | 2 | Unsigned integer return anchor copied from X on initialization, before following or release offsets. | `04:EDD4`, `04:EE8D` |
| Projectile $05 | +$3A | 1 | First 67 outbound decrements, then 48 stationary decrements. | `04:EE50`, `04:EE5B`, `04:EE61`, `04:EE68` |
| ROM data bank $06 | $D19F | 4 | One-byte selection into the four-byte velocity table at $E20E. Verified signed pairs (X, upward Y) are (-425,-284), (-425,284), (425,-284) and (425,284) at $E262, $E27A, $E23A and $E222 respectively. Units are 1/256 pixel per update. | `04:EEE1`, `04:EEE9`, `04:EEEE` |
| ROM data bank $06 | $D1A3 | 16 | Four pairs of signed little-endian integer offsets at stride four. In order (-16,16), (-16,-16), (16,16), (16,-16), with horizontal carry also applied to Y. | `04:EEC7`, `04:EED0` |
| Caterkiller direct page | +$33 | 2 | When response $84 is accepted this stores the attacking player weapon slot address. In mode $0A the player selection must also be $04 for this field to be treated as a link. | `04:D028`, `02:DE63`, `02:DE69` |
| Player weapon record | +$38 | 2 | Reciprocal link to the captured body, installed from the receiver direct page. | `04:D02B` |
| Player weapon record | +$03 | 1 | Masked special response offset. Value four selects a stationary carrier after wrapping. | `04:D01D` |
| ROM data bank $06 | $E4AF | 2 | Receiver five offset $012A relative to $E4A5. Its column eight is $84, a control response. | `04:CEF3`, `04:CF0E` |
| Low WRAM | $0A0B | 1 | Current selected weapon. The linked path checks for $04 separately from the original attack column $08. | `02:DE07` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA45` | `3E FB` | `00` | `00:FB3E` | `00:DD24` | Enemy ID $0B doubles to offset $16 in $00:FA2F. |
| `00:FB3F` | `A3 A2 07` | encoded | `07:A2A3` | `00:FB3E` | Body mode dispatcher. |
| `07:A2AB` | `B7 A2` | `07` | `07:A2B7` | `07:A2A7` | Mode zero initializes the wall actor. |
| `07:A2AD` | `13 A3` | `07` | `07:A313` | `07:A2A7` | Mode two is the normal update. |
| `07:A2AF` | `4E A4` | `07` | `07:A44E` | `07:A2A7` | Mode four distinguishes defeat from retirement. |
| `07:A2B1` | `FB A2` | `07` | `07:A2FB` | `07:A2A7` | Mode six checks a countdown. |
| `07:A2B3` | `08 A3` | `07` | `07:A308` | `07:A2A7` | Mode eight immediately returns to normal dispatch. |
| `07:A2B5` | `0E A3` | `07` | `07:A30E` | `07:A2A7` | Mode $0A uses the shared linked or drill path. |
| `07:A350` | `5A A3` | `07` | `07:A35A` | `07:A319` | Action zero runs the wait or descent. |
| `07:A352` | `C3 A3` | `07` | `07:A3C3` | `07:A319` | Action two holds after a volley. |
| `07:A354` | `CF A3` | `07` | `07:A3CF` | `07:A319` | Action four shares the windup, moving dive and recovery. |
| `07:A356` | `15 A4` | `07` | `07:A415` | `07:A319` | Action six ascends. |
| `07:A358` | `41 A4` | `07` | `07:A441` | `07:A319` | Action eight maintains the long hit reaction. |
| `07:A2B8` | `5C E1 02` | encoded | `02:E15C` | `07:A2B7` | Initialize the actor from its five-byte row. |
| `07:A2F4` | `71 A5` | `07` | `07:A571` | `07:A2F3` | Attempt the single tread allocation. |
| `07:A30F` | `F6 DD 02` | encoded | `02:DDF6` | `07:A30E` | Linked and drill primary mode service. |
| `07:A31D` | `74 CB 04` | encoded | `04:CB74` | `07:A31C` | Check the previous receiver submission after the action. |
| `07:A325` | `EB A4` | `07` | `07:A4EB` | `07:A324` | Nonlethal reaction test. |
| `07:A345` | `EB A4` | `07` | `07:A4EB` | `07:A344` | Lethal reaction override. |
| `07:A3A0` | `1B A5` | `07` | `07:A51B` | `07:A39F` | Volley entry schedules two independent allocations. |
| `07:A3BB` | `94 A4` | `07` | `07:A494` | `07:A3BA` | Downward wall probe on ordinary descent. |
| `07:A3DE` | `94 A4` | `07` | `07:A494` | `07:A3DD` | Same probe before accelerated motion. |
| `07:A424` | `89 A4` | `07` | `07:A489` | `07:A423` | Upward wall probe. |
| `07:A4BA` | `F7 C0 04` | encoded | `04:C0F7` | `07:A4B9` | Displaced terrain contact service. |
| `00:F575` | `6D F6` | `00` | `00:F66D` | `00:DB1B` | ID $27 uses word offset $4E in the helper table at $F527. |
| `00:F66E` | `38 F9 02` | encoded | `02:F938` | `00:F66D` | Tread dispatch veneer. |
| `07:A522` | `2E A5` | `07` | `07:A52E` | `07:A521` | Lower charge allocation. |
| `07:A52A` | `2E A5` | `07` | `07:A52E` | `07:A529` | Upper charge allocation. |
| `07:A530` | `DE D8 02` | encoded | `02:D8DE` | `07:A52F` | Eight-slot enemy projectile allocator. |
| `07:A573` | `59 D8 02` | encoded | `02:D859` | `07:A572` | Forty-slot helper allocator. |
| `02:F93F` | `45 F9` | `02` | `02:F945` | `02:F93C` | Initialize and submit. |
| `02:F941` | `57 F9` | `02` | `02:F957` | `02:F93C` | Follow the owner and update the tread. |
| `02:F943` | `DF F9` | `02` | `02:F9DF` | `02:F93C` | Release the helper. |
| `02:F98C` | `92 F9` | `02` | `02:F992` | `02:F959` | Downward tread. |
| `02:F98E` | `A4 F9` | `02` | `02:F9A4` | `02:F959` | Upward tread. |
| `02:F990` | `B4 F9` | `02` | `02:F9B4` | `02:F959` | Frozen tread. |
| `00:F8E2` | `52 F9` | `00` | `00:F952` | `00:DCBD` | Projectile ID five uses offset ten from $F8D8. |
| `00:F953` | `8B ED 04` | encoded | `04:ED8B` | `00:F952` | Caterkiller shot handler. |
| `04:ED93` | `9F ED` | `04` | `04:ED9F` | `04:ED8F` | Mode zero initializes. |
| `04:ED95` | `F0 ED` | `04` | `04:EDF0` | `04:ED8F` | Mode two updates. |
| `04:ED97` | `A5 EE` | `04` | `04:EEA5` | `04:ED8F` | Mode four releases. |
| `04:ED99` | `EC ED` | `04` | `04:EDEC` | `04:ED8F` | Mode six resumes. |
| `04:ED9B` | `EC ED` | `04` | `04:EDEC` | `04:ED8F` | Mode eight resumes. |
| `04:ED9D` | `EC ED` | `04` | `04:EDEC` | `04:ED8F` | Mode $0A resumes. |
| `04:EE2F` | `37 EE` | `04` | `04:EE37` | `04:EDF6` | Phase zero charges. |
| `04:EE31` | `57 EE` | `04` | `04:EE57` | `04:EDF6` | Phase two moves outward. |
| `04:EE33` | `68 EE` | `04` | `04:EE68` | `04:EDF6` | Phase four pauses. |
| `04:EE35` | `85 EE` | `04` | `04:EE85` | `04:EDF6` | Phase six returns. |
| `04:EE38` | `AA EE` | `04` | `04:EEAA` | `04:EE37` | Copy integer coordinates. |
| `04:EE3F` | `BB EE` | `04` | `04:EEBB` | `04:EE3E` | Apply release offsets. |
| `04:EE42` | `DC EE` | `04` | `04:EEDC` | `04:EE41` | Install velocity. |
| `04:EEA6` | `33 D9 02` | encoded | `02:D933` | `04:EEA5` | Release projectile record. |
| `04:CFE8` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Response $84 masks to $04, indexing the third word at $04:CFE4. |
| `04:CF20` | `A3 CF` | `04` | `04:CFA3` | `04:CF1F` | Rejoin common impact processing after the high-bit handler. |
| `02:DE05` | `A7 DE` | `02` | `02:DEA7` | `02:DE04` | Refresh appearance flags before testing the weapon selection. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD10

Dispatch a body from the ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20          ; The normal loop at $00:DCC0 visits fifteen $40-byte slots from $0D18 through $1098. It narrows indices before calling.
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save the previous integer X and Y in +$22 and +$24.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear bit 7 of the prior submission byte before dispatch.
00:DD20   8   8   LDA $0A           ; Read the native enemy ID and double it to index words.
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Program-bank table $FA2F. ID $0B selects the word at $FA45.
```

### 00:FB3E

Call the controller in bank $07.

```asm
; Source    M   X   Instruction       Interpretation
00:FB3E   8   8   JSL $07A2A3       ; The long call returns to an RTS for the body loop.
00:FB42   8   8   RTS
```

### 07:A2A3

Select a Caterkiller primary mode.

```asm
; Source    M   X   Instruction       Interpretation
07:A2A3   8   8   SEP #$30          ; Normalize A and both index registers to bytes.
07:A2A5   8   8   LDX $01           ; Already scaled byte offset, with six words at $07:A2AB.
07:A2A7   8   8   JSR ($A2AB,X)     ; Call the selected mode. A child weapon can change the mode before the next dispatch.
07:A2AA   8   8   RTL
```

### 07:A2B7

Initialize motion, wall orientation and the independent tread.

```asm
; Source    M   X   Instruction       Interpretation
07:A2B7   8   8   JSL $02E15C       ; $02:E15C reads the five-byte row at $06:E28E + 5 * ($0B - 1), sets primary mode two and returns in byte mode.
07:A2BB   8   8   LDA #$06
07:A2BD   8   8   STA $12           ; Set the submission group to six.
07:A2BF   8   8   LDA #$20
07:A2C1   8   8   STA $38           ; Start the 32-update pause.
07:A2C3   8   8   STZ $37           ; Zero the recovery latch.
07:A2C5   8   8   LDA #$02
07:A2C7   8   8   STA $1F           ; Tell the tread to hold.
07:A2C9   8   8   LDA $0B
07:A2CB   8   8   BPL $07:A2D1      ; Bit 7 clear keeps the inherited direction.
07:A2CD   8   8   LDA #$40
07:A2CF   8   8   TSB $11           ; A left wall adds facing bit $40.
07:A2D1   8   8   LDA $11
07:A2D3   8   8   STA $10           ; Cache the inherited flags for active updates.
07:A2D5   8   8   STZ $30
07:A2D7   8   8   LDA #$02
07:A2D9   8   8   JSL $04B967       ; Start body selector two.
07:A2DD   8   8   REP #$20
07:A2DF  16   8   LDA #$FF40
07:A2E2  16   8   STA $1C           ; Set signed upward velocity to -192 subpixels per update.
07:A2E4  16   8   STZ $1A
07:A2E6  16   8   STZ $1E           ; This word clear covers both acceleration and the tread command. The first waiting update reasserts command two.
07:A2E8  16   8   STZ $3B           ; Clear saved velocity and the volley timer.
07:A2EA  16   8   STZ $39
07:A2EC  16   8   LDA #$BD1B
07:A2EF  16   8   STA $20           ; Set the descriptor offset to $BD1B under DBR $06.
07:A2F1  16   8   SEP #$20
07:A2F3   8   8   JSR $A571         ; Attempt one helper allocation after the command byte was cleared.
07:A2F6   8   8   STZ $02           ; Select descent regardless of allocation success.
07:A2F8   8   8   STZ $03
07:A2FA   8   8   RTS
```

### 07:A2FB

Handle primary mode six.

```asm
; Source    M   X   Instruction       Interpretation
07:A2FB   8   8   LDA $33
07:A2FD   8   8   BMI $07:A303      ; A negative +$33 bypasses the countdown.
07:A2FF   8   8   DEC $30
07:A301   8   8   BNE $07:A313      ; A nonzero decremented timer runs the ordinary action.
07:A303   8   8   JSL $02DB3F       ; Otherwise call the shared special-mode service.
07:A307   8   8   RTS
```

### 07:A308

Resume the ordinary action in mode eight.

```asm
; Source    M   X   Instruction       Interpretation
07:A308   8   8   LDA #$02
07:A30A   8   8   STA $01           ; Switch to mode two.
07:A30C   8   8   BRA $07:A313      ; Run the action immediately.
```

### 07:A30E

Use the shared linked or drill handler in mode $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:A30E   8   8   JSL $02DDF6       ; Jump through $02:DDF6 instead of the ordinary AI. Selection $04 reaches the carrier logic at $02:DE63.
07:A312   8   8   RTS
```

### 07:A313

Order action, weapon pass, animation, player contact and submission.

```asm
; Source    M   X   Instruction       Interpretation
07:A313   8   8   LDA $10
07:A315   8   8   TSB $11           ; Merge saved flags into +$11.
07:A317   8   8   LDX $02
07:A319   8   8   JSR ($A350,X)     ; Dispatch an even action byte through five words.
07:A31C   8   8   JSL $04CB74       ; Scan player weapons after the action and before advancing the body script.
07:A320   8   8   BEQ $07:A32D      ; Z set skips the private reaction check. The $84 link route also returns zero.
07:A322   8   8   BMI $07:A344      ; Negative result enters lethal processing.
07:A324   8   8   JSR $A4EB         ; Try the private reaction on a surviving hit.
07:A327   8   8   BCS $07:A32D      ; Carry set preserves the flags.
07:A329   8   8   LDA #$0E
07:A32B   8   8   TRB $11           ; Otherwise clear bits 1 through 3.
07:A32D   8   8   JSL $04B94A       ; Advance the current selector, including a newly installed reaction.
07:A331   8   8   JSL $04CB31       ; Check player contact before generating the new submission.
07:A335   8   8   JSL $02D636       ; Update the submission byte.
07:A339   8   8   LDA $0E
07:A33B   8   8   BNE $07:A343      ; A nonzero submission returns immediately.
07:A33D   8   8   LDA #$04
07:A33F   8   8   STA $01           ; Select primary mode four.
07:A341   8   8   STA $02           ; Set the action to four as well so retirement skips the defeat effects.
07:A343   8   8   RTS
```

### 07:A344

Handle negative weapon results.

```asm
; Source    M   X   Instruction       Interpretation
07:A344   8   8   JSR $A4EB         ; A qualifying hit can still replace defeat.
07:A347   8   8   BCS $07:A32D      ; Carry set rejoins the animation and player pass.
07:A349   8   8   LDA #$04
07:A34B   8   8   STA $01           ; Otherwise schedule mode four.
07:A34D   8   8   STZ $02           ; Zero action selects the effect-producing defeat path.
07:A34F   8   8   RTS
```

### 07:A35A

Wait before descending.

```asm
; Source    M   X   Instruction       Interpretation
07:A35A   8   8   LDA $38
07:A35C   8   8   BEQ $07:A366      ; A zero counter at entry allows motion.
07:A35E   8   8   LDA #$02
07:A360   8   8   STA $1F           ; Command a held tread even on the last waiting tick.
07:A362   8   8   DEC $38           ; Decrement and return. Motion begins next time.
07:A364   8   8   BRA $07:A3C2
```

### 07:A366

Move before measuring the player.

```asm
; Source    M   X   Instruction       Interpretation
07:A366   8   8   JSL $02D78E       ; Integrate signed motion before the two integer range checks.
07:A36A   8   8   LDY #$40
07:A36C   8   8   JSL $02DAB8       ; Use player Y minus actor Y in [-64,64).
07:A370   8   8   BCS $07:A3AC      ; Outside that band, test the wall.
07:A372   8   8   LDY #$30
07:A374   8   8   JSL $02DA99       ; Use player X minus actor X in [-48,48).
07:A378   8   8   BCS $07:A396      ; Outside the horizontal band request a volley.
07:A37A   8   8   REP #$20
07:A37C  16   8   LDA $1C
07:A37E  16   8   STA $3B           ; Save cruise speed for recovery and clear live Y speed.
07:A380  16   8   STZ $1C
07:A382  16   8   SEP #$20
07:A384   8   8   LDA #$28
07:A386   8   8   STA $38           ; Pause for forty updates.
07:A388   8   8   LDA #$05
07:A38A   8   8   STA $1E           ; Subtract five subpixels from native Y velocity on each moving dive update.
07:A38C   8   8   LDA #$02
07:A38E   8   8   STA $1F           ; Hold the tread.
07:A390   8   8   LDA #$04
07:A392   8   8   STA $02           ; Select action four.
07:A394   8   8   BRA $07:A3C2      ; The attack transition bypasses the normal wall probe.
```

### 07:A396

Enter the paired-shot hold.

```asm
; Source    M   X   Instruction       Interpretation
07:A396   8   8   REP #$20
07:A398  16   8   LDA #$0120
07:A39B  16   8   STA $39           ; Seed a 16-bit timer of 288 updates.
07:A39D  16   8   SEP #$20
07:A39F   8   8   JSR $A51B         ; Make both allocation attempts.
07:A3A2   8   8   LDA #$02
07:A3A4   8   8   STA $1F           ; Hold the tread even with an empty projectile pool.
07:A3A6   8   8   LDA #$02
07:A3A8   8   8   STA $02           ; Enter action two without checking how many shots succeeded.
07:A3AA   8   8   BRA $07:A3C2
```

### 07:A3AC

Check floor and support after ordinary descent.

```asm
; Source    M   X   Instruction       Interpretation
07:A3AC   8   8   SEP #$20
07:A3AE   8   8   STZ $1F           ; Command downward tread movement.
07:A3B0   8   8   JSL $04C0F7       ; Compute contact at the current position.
07:A3B4   8   8   LDA $2B
07:A3B6   8   8   BIT #$04
07:A3B8   8   8   BNE $07:A3BF      ; A floor contact skips the displaced probe.
07:A3BA   8   8   JSR $A494         ; Otherwise probe 32 pixels below.
07:A3BD   8   8   BNE $07:A3C2      ; Nonzero wall support keeps the current direction.
07:A3BF   8   8   JSR $A4D4         ; Reverse to ascent on floor contact or missing support.
07:A3C2   8   8   RTS
```

### 07:A3C3

Count the stationary volley interval.

```asm
; Source    M   X   Instruction       Interpretation
07:A3C3   8   8   REP #$20
07:A3C5  16   8   DEC $39           ; Decrement the full word.
07:A3C7  16   8   BNE $07:A3CC
07:A3C9  16   8   JSR $A4D4         ; At zero reverse the retained cruise speed. This call enters and leaves with 16-bit A.
07:A3CC  16   8   SEP #$20
07:A3CE   8   8   RTS
```

### 07:A3CF

Test wall geometry before accelerating a dive.

```asm
; Source    M   X   Instruction       Interpretation
07:A3CF   8   8   LDA $38
07:A3D1   8   8   BNE $07:A401      ; A pending initial or recovery pause bypasses both terrain and movement.
07:A3D3   8   8   JSL $04C0F7
07:A3D7   8   8   LDA $2B
07:A3D9   8   8   BIT #$04
07:A3DB   8   8   BNE $07:A3F1      ; Floor contact starts recovery immediately.
07:A3DD   8   8   JSR $A494
07:A3E0   8   8   BEQ $07:A3F1      ; Missing wall support also starts recovery.
07:A3E2   8   8   JSL $02D76C       ; Apply acceleration, then integrate position.
07:A3E6   8   8   STZ $1F           ; Command downward tread movement only after motion.
07:A3E8   8   8   REP #$20
07:A3EA  16   8   LDA $1C
07:A3EC  16   8   CMP #$FE80
07:A3EF  16   8   BCS $07:A412      ; Unsigned word comparison keeps $FE80 itself. From zero the 77th five-unit step reaches -385 and triggers recovery after displacement if unobstructed.
07:A3F1  16   8   SEP #$20          ; Normalize A on all stop paths.
07:A3F3   8   8   LDA #$02
07:A3F5   8   8   STA $1F           ; Hold the tread.
07:A3F7   8   8   INC $37           ; Mark the second pause as recovery.
07:A3F9   8   8   LDA #$28
07:A3FB   8   8   STA $38           ; Reload forty updates and clear acceleration.
07:A3FD   8   8   STZ $1E
07:A3FF   8   8   BRA $07:A412
```

### 07:A401

Distinguish the dive windup from recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:A401   8   8   DEC $38
07:A403   8   8   BNE $07:A412      ; Continue waiting until zero.
07:A405   8   8   LDA $37
07:A407   8   8   BEQ $07:A412      ; A zero recovery latch leaves the dive armed for the next update.
07:A409   8   8   REP #$20
07:A40B  16   8   LDA $3B
07:A40D  16   8   STA $1C           ; Restore the saved downward cruise velocity.
07:A40F  16   8   JSR $A4D4         ; Negate that value to begin ascent.
07:A412  16   8   SEP #$20          ; Normalize A after the word path or either byte countdown branch.
07:A414   8   8   RTS
```

### 07:A415

Move upward until the ceiling or wall edge.

```asm
; Source    M   X   Instruction       Interpretation
07:A415   8   8   JSL $02D78E       ; Move before probing, unlike the dive.
07:A419   8   8   JSL $04C0F7
07:A41D   8   8   LDA $2B
07:A41F   8   8   BIT #$08
07:A421   8   8   BNE $07:A428      ; Ceiling contact turns immediately.
07:A423   8   8   JSR $A489         ; Otherwise probe 32 pixels above.
07:A426   8   8   BNE $07:A440      ; A nonzero support bit continues the climb.
07:A428   8   8   REP #$20
07:A42A  16   8   LDA $1C
07:A42C  16   8   EOR #$FFFF
07:A42F  16   8   INC A
07:A430  16   8   STA $1C           ; Negate Y speed in 16 bits.
07:A432  16   8   SEP #$20
07:A434   8   8   STZ $37           ; Reset the recovery latch.
07:A436   8   8   LDA #$02
07:A438   8   8   STA $1F           ; Hold the tread.
07:A43A   8   8   LDA #$10
07:A43C   8   8   STA $38           ; Use a shorter 16-update pause before resuming descent.
07:A43E   8   8   STZ $02           ; Select action zero.
07:A440   8   8   RTS
```

### 07:A441

Keep the special reaction active after countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
07:A441   8   8   LDA $38
07:A443   8   8   BNE $07:A44B      ; A nonzero timer only decrements.
07:A445   8   8   LDA #$01
07:A447   8   8   STA $27           ; Every update starting at zero writes HP one, with no action change.
07:A449   8   8   BRA $07:A44D
```

### 07:A44B

Count one reaction update.

```asm
; Source    M   X   Instruction       Interpretation
07:A44B   8   8   DEC $38           ; Reaching zero does not write HP until the next call.
07:A44D   8   8   RTS
```

### 07:A44E

Request effects only on the first defeat update.

```asm
; Source    M   X   Instruction       Interpretation
07:A44E   8   8   SEP #$30
07:A450   8   8   LDA $02
07:A452   8   8   BNE $07:A484      ; A nonzero action skips the effect requests and releases the slot.
07:A454   8   8   INC $02           ; Increment action so the next mode-four call releases.
07:A456   8   8   LDA #$0A
07:A458   8   8   JSL $04D5E5       ; Request drop row $0A.
07:A45C   8   8   LDA #$02
07:A45E   8   8   STA $0000         ; Set shared fragment group two.
07:A461   8   8   LDA #$2B
07:A463   8   8   STA $0001         ; Supply the secondary fragment argument $2B.
07:A466   8   8   LDA #$06
07:A468   8   8   JSL $02D9C0       ; Request fragment selector six, followed by seven, eight and ten via the same helper.
07:A46C   8   8   LDA #$07
07:A46E   8   8   JSL $02D9C0
07:A472   8   8   LDA #$08
07:A474   8   8   JSL $02D9C0
07:A478   8   8   LDA #$0A
07:A47A   8   8   JSL $02D9C0
07:A47E   8   8   JSL $04D6E0       ; Request the small explosion after the four fragment attempts.
07:A482   8   8   BRA $07:A488      ; Return without running slot release on this update.
```

### 07:A484

Release the body record.

```asm
; Source    M   X   Instruction       Interpretation
07:A484   8   8   JSL $02D917       ; The slot release service clears the optional placement byte and local record words. It returns with 16-bit indices.
```

### 07:A488

Return from defeat or offscreen retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:A488   8  16   RTS               ; Shown after slot release. The effects-only branch also reaches this width-independent return with byte indices.
```

### 07:A489

Save the original integer Y and probe upward.

```asm
; Source    M   X   Instruction       Interpretation
07:A489   8   8   REP #$20
07:A48B  16   8   LDA $08
07:A48D  16   8   PHA               ; Save the Y word, leaving the fractional byte untouched.
07:A48E  16   8   SEC
07:A48F  16   8   SBC #$0020        ; Subtract 32 pixels.
07:A492  16   8   BRA $07:A49D      ; Join the displaced wall check.
```

### 07:A494

Save integer Y and test the wall below.

```asm
; Source    M   X   Instruction       Interpretation
07:A494   8   8   REP #$20
07:A496  16   8   LDA $08
07:A498  16   8   PHA               ; Save integer Y.
07:A499  16   8   CLC
07:A49A  16   8   ADC #$0020        ; Add 32 pixels.
07:A49D  16   8   STA $08           ; The upward entry joins here.
07:A49F  16   8   LDA $05
07:A4A1  16   8   PHA               ; Push integer X above Y.
07:A4A2  16   8   LDA $0B
07:A4A4  16   8   AND #$0080        ; Mask only placement bit 7 despite the word load.
07:A4A7  16   8   BNE $07:A4B1      ; Set means left wall.
07:A4A9  16   8   LDA $05
07:A4AB  16   8   CLC
07:A4AC  16   8   ADC #$0008        ; Otherwise shift eight pixels right.
07:A4AF  16   8   BRA $07:A4B7
```

### 07:A4B1

Run terrain resolution at the displaced point.

```asm
; Source    M   X   Instruction       Interpretation
07:A4B1  16   8   LDA $05
07:A4B3  16   8   SEC
07:A4B4  16   8   SBC #$0008        ; For left support shift eight pixels left.
07:A4B7  16   8   STA $05
07:A4B9  16   8   JSL $04C0F7       ; Compute contacts, preserving caller status through the terrain helper.
07:A4BD  16   8   PLA
07:A4BE  16   8   STA $05           ; Pop the original X word first.
07:A4C0  16   8   PLA
07:A4C1  16   8   STA $08           ; Restore the Y word. The displaced contact result remains in +$2B.
07:A4C3  16   8   SEP #$20
07:A4C5   8   8   LDA $0B
07:A4C7   8   8   BMI $07:A4CF      ; Placement sign selects the side bit.
07:A4C9   8   8   LDA $2B
07:A4CB   8   8   BIT #$01          ; Test bit zero for right support and return its Z flag.
07:A4CD   8   8   BRA $07:A4D3
```

### 07:A4CF

Return the left support condition.

```asm
; Source    M   X   Instruction       Interpretation
07:A4CF   8   8   LDA $2B
07:A4D1   8   8   BIT #$02          ; Test bit one for left support.
07:A4D3   8   8   RTS               ; Return the final BIT flags to the caller.
```

### 07:A4D4

Reverse velocity and command ascent.

```asm
; Source    M   X   Instruction       Interpretation
07:A4D4   8   8   PHP               ; Save the status. Both byte and word accumulator callers use this helper.
07:A4D5   8   8   REP #$20
07:A4D7  16   8   LDA $1C
07:A4D9  16   8   EOR #$FFFF
07:A4DC  16   8   INC A
07:A4DD  16   8   STA $1C           ; Negate the Y velocity word.
07:A4DF  16   8   SEP #$20
07:A4E1   8   8   LDA #$01
07:A4E3   8   8   STA $1F           ; Select upward tread movement.
07:A4E5   8   8   LDA #$06
07:A4E7   8   8   STA $02           ; Select action six.
07:A4E9   8   8   PLP               ; Restore the calling width before returning.
```

### 07:A4EA

Return to the reversal caller.

```asm
; Source    M   X   Instruction       Interpretation
07:A4EA   8   8   RTS               ; The descent path uses byte A. Volley and dive recovery reach this same RTS with word A.
```

### 07:A4EB

Filter the weapon column for the special reaction.

```asm
; Source    M   X   Instruction       Interpretation
07:A4EB   8   8   PHP
07:A4EC   8   8   SEP #$20
07:A4EE   8   8   LDA $02
07:A4F0   8   8   CMP #$08
07:A4F2   8   8   BEQ $07:A503      ; Do not restart action eight.
07:A4F4   8   8   LDA $1F2F         ; Read the global player weapon column.
07:A4F7   8   8   CMP #$07
07:A4F9   8   8   BEQ $07:A506      ; Column $07 qualifies.
07:A4FB   8   8   CMP #$10
07:A4FD   8   8   BEQ $07:A506      ; Column $10 qualifies.
07:A4FF   8   8   CMP #$18
07:A501   8   8   BEQ $07:A506      ; Column $18 also qualifies.
07:A503   8   8   PLP               ; Restore caller flags before explicitly returning failure.
```

### 07:A504

Reject the private reaction.

```asm
; Source    M   X   Instruction       Interpretation
07:A504   8   8   CLC               ; Carry clear allows ordinary damage handling.
07:A505   8   8   RTS
```

### 07:A506

Replace the hit with a timed reaction.

```asm
; Source    M   X   Instruction       Interpretation
07:A506   8   8   LDA #$0B
07:A508   8   8   JSL $04B967       ; Install selector $0B before the ordinary animation tick.
07:A50C   8   8   LDA #$20
07:A50E   8   8   STA $27           ; Set HP to 32 even after a lethal result.
07:A510   8   8   LDA #$30
07:A512   8   8   STA $38           ; Start 48 updates.
07:A514   8   8   LDA #$08
07:A516   8   8   STA $02           ; Select action eight. This leaves the prior tread command intact.
07:A518   8   8   PLP               ; Restore flags before explicitly returning acceptance.
```

### 07:A519

Accept the private reaction.

```asm
; Source    M   X   Instruction       Interpretation
07:A519   8   8   SEC               ; Carry set redirects both the lethal and nonlethal callers.
07:A51A   8   8   RTS
```

### 00:D9B1

Choose the earlier enemy-shot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B1   8   8   LDA $1F26
00:D9B4   8   8   BEQ $00:D9BB      ; Zero $1F26 selects the ordinary shot loop.
00:D9B6   8   8   JSR $DC7B         ; The alternate loop at $00:DC7B only dispatches records with bit 7 of +$00 set.
00:D9B9   8   8   BRA $00:D9BE      ; Both shot passes precede the ordinary body and helper passes.
```

### 00:D9BB

Run the ordinary enemy-shot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9BB   8   8   JSR $DC59         ; Visit $1318 through $14D8 at stride $40. A new Caterkiller volley created later in this frame misses the pass.
```

### 00:D9CB

Choose the body pass after enemy shots.

```asm
; Source    M   X   Instruction       Interpretation
00:D9CB   8   8   LDA $1F27
00:D9CE   8   8   BEQ $00:D9D5      ; Zero $1F27 selects the unrestricted loop.
00:D9D0   8   8   JSR $DCE2         ; The other loop checks the record sign before dispatch.
00:D9D3   8   8   BRA $00:D9D8      ; The helper scan is later in this frame routine.
```

### 00:D9D5

Process ordinary bodies.

```asm
; Source    M   X   Instruction       Interpretation
00:D9D5   8   8   JSR $DCC0         ; The body can allocate its tread before the helper scan starts.
```

### 00:DA16

Choose the later helper pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DA16   8   8   LDX $1F29
00:DA19   8   8   BEQ $00:DA20      ; Zero $1F29 selects the ordinary helper loop.
00:DA1B   8   8   JSR $DB2C         ; $00:DB2C dispatches only negative occupancy bytes. A new helper with +$00 equal to one will not initialize through that path.
00:DA1E   8   8   BRA $00:DA23
```

### 00:DA20

Process all occupied helpers.

```asm
; Source    M   X   Instruction       Interpretation
00:DA20   8   8   JSR $DB07         ; Ordinary scheduling permits the tread to initialize on the same update as its body.
```

### 00:DB07

Dispatch helpers from forty independent slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; Start at $1818.
00:DB0C  16   8   TCD               ; Set direct page to the current helper record.
00:DB0D  16   8   SEP #$30
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip vacant slots.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear the prior submission high bit.
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A             ; Double helper ID $27 to obtain $4E.
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; The word at $00:F575 selects the tread veneer.
00:DB1E   8   8   REP #$21
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Each helper record is $20 bytes.
00:DB24  16   8   CMP #$1D18
00:DB27  16   8   BCC $00:DB0C      ; Continue up to but excluding $1D18.
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:F66D

Bridge helper ID $27 to bank $02.

```asm
; Source    M   X   Instruction       Interpretation
00:F66D   8   8   JSL $02F938       ; The helper has its own dispatcher and independent lifetime.
00:F671   8   8   RTS
```

### 07:A51B

Attempt the lower and upper projectiles in order.

```asm
; Source    M   X   Instruction       Interpretation
07:A51B   8   8   PHP
07:A51C   8   8   SEP #$20
07:A51E   8   8   STZ $0000         ; Set the argument byte to zero.
07:A521   8   8   JSR $A52E         ; Attempt the lower charge first.
07:A524   8   8   LDA #$01
07:A526   8   8   STA $0000         ; Set one for the upper charge.
07:A529   8   8   JSR $A52E         ; Attempt it unconditionally. There is no reservation of both records.
07:A52C   8   8   PLP               ; Restore the byte widths from the volley call.
```

### 07:A52D

Return to the volley action.

```asm
; Source    M   X   Instruction       Interpretation
07:A52D   8   8   RTS               ; No success count is returned.
```

### 07:A52E

Acquire an enemy projectile record.

```asm
; Source    M   X   Instruction       Interpretation
07:A52E   8   8   PHP
07:A52F   8   8   JSL $02D8DE       ; $02:D8DE examines eight $40-byte records starting at $1318. It returns byte A and word indices, explicitly setting Z with SEP #$22 after a successful search.
```

### 07:A533

Publish the projectile and its owner.

```asm
; Source    M   X   Instruction       Interpretation
07:A533   8  16   BNE $07:A56F      ; Z clear means failure. Skip all writes.
07:A535   8  16   REP #$30
07:A537  16  16   LDA $08
07:A539  16  16   STA $0008,X       ; Copy only integer Y.
07:A53C  16  16   LDA $05
07:A53E  16  16   STA $0005,X       ; Copy only integer X. Neither fractional byte is initialized here.
07:A541  16  16   TDC
07:A542  16  16   STA $0035,X       ; Save the caller direct page as the projectile owner address.
07:A545  16  16   SEP #$20
07:A547   8  16   LDA #$05
07:A549   8  16   STA $000A,X       ; Set projectile ID five.
07:A54C   8  16   LDA #$01
07:A54E   8  16   STA $0000,X       ; Set occupancy to one.
07:A551   8  16   LDA $0000
07:A554   8  16   STA $000B,X       ; Store the lower or upper argument from absolute scratch $0000.
07:A557   8  16   STZ $0001,X       ; Zero primary and secondary state and the tertiary byte.
07:A55A   8  16   STZ $0002,X
07:A55D   8  16   STZ $0003,X
07:A560   8  16   LDA $16
07:A562   8  16   STA $0016,X       ; Copy the owner assembly.
07:A565   8  16   LDA $11
07:A567   8  16   STA $0011,X       ; Copy facing and flags.
07:A56A   8  16   LDA $18
07:A56C   8  16   STA $0018,X       ; Copy the companion attribute byte.
07:A56F   8  16   PLP               ; Both exits restore the caller status.
```

### 07:A570

Finish one allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
07:A570   8   8   RTS               ; Return in the byte mode of the volley wrapper.
```

### 07:A571

Try the tread pool once.

```asm
; Source    M   X   Instruction       Interpretation
07:A571   8   8   PHP
07:A572   8   8   JSL $02D859       ; $02:D859 searches $1818 through $1CF8 at stride $20 and returns byte A with word indices.
```

### 07:A576

Initialize a tread child independently of the body record.

```asm
; Source    M   X   Instruction       Interpretation
07:A576   8  16   BNE $07:A5B1      ; Z clear means the pool was exhausted. There is no retry in any active body action.
07:A578   8  16   REP #$30
07:A57A  16  16   LDA $08
07:A57C  16  16   STA $0008,X       ; Copy only integer Y.
07:A57F  16  16   LDA $05
07:A581  16  16   STA $0005,X       ; Copy only integer X.
07:A584  16  16   TDC
07:A585  16  16   STA $001A,X       ; Store the body direct page in helper +$1A, a different link field from the projectile.
07:A588  16  16   SEP #$20
07:A58A   8  16   LDA #$27
07:A58C   8  16   STA $000A,X       ; Set ID $27.
07:A58F   8  16   LDA #$01
07:A591   8  16   STA $0000,X       ; Set occupancy to one.
07:A594   8  16   LDA $0B
07:A596   8  16   STA $000B,X       ; Copy the placement parameter.
07:A599   8  16   STZ $0001,X       ; Initialize the three state bytes.
07:A59C   8  16   STZ $0002,X
07:A59F   8  16   STZ $0003,X
07:A5A2   8  16   LDA $16
07:A5A4   8  16   STA $0016,X       ; Copy assembly, flags and attribute bytes from the owner.
07:A5A7   8  16   LDA $11
07:A5A9   8  16   STA $0011,X
07:A5AC   8  16   LDA $18
07:A5AE   8  16   STA $0018,X
07:A5B1   8  16   PLP               ; Restore caller status on success and failure.
```

### 07:A5B2

Return to body initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:A5B2   8   8   RTS               ; The caller continues even if no tread exists.
```

### 02:F938

Dispatch the tread primary state.

```asm
; Source    M   X   Instruction       Interpretation
02:F938   8   8   SEP #$30          ; Select 8-bit A and indices.
02:F93A   8   8   LDX $01
02:F93C   8   8   JMP ($F93F,X)     ; Offsets zero, two and four select the three local words.
```

### 02:F945

Initialize and submit the tread.

```asm
; Source    M   X   Instruction       Interpretation
02:F945   8   8   LDA #$06
02:F947   8   8   STA $12           ; Use the same submission group as the body.
02:F949   8   8   LDA #$01
02:F94B   8   8   JSL $04B967       ; Select script one before consulting the parent command.
02:F94F   8   8   LDA #$02
02:F951   8   8   STA $01           ; Activate the helper for its next turn.
02:F953   8   8   JML $02D636       ; Submit immediately without advancing the script.
```

### 02:F957

Process the tread command before checking the owner lifetime.

```asm
; Source    M   X   Instruction       Interpretation
02:F957   8   8   LDX $02
02:F959   8   8   JSR ($F98C,X)     ; The local action first reads owner +$1F and may change the script.
02:F95C   8   8   REP #$30
02:F95E  16  16   LDX $1A           ; Reload the owner pointer from the helper record.
02:F960  16  16   LDA $0008,X
02:F963  16  16   STA $08           ; Copy integer Y before validating the owner.
02:F965  16  16   LDA $0005,X
02:F968  16  16   STA $05           ; Copy integer X.
02:F96A  16  16   SEP #$20
02:F96C   8  16   LDA $0000,X
02:F96F   8  16   BEQ $02:F9DF      ; Zero owner occupancy releases the helper immediately. No owner ID or generation is compared.
02:F971   8  16   LDA $0001,X
02:F974   8  16   CMP #$04
02:F976   8  16   BNE $02:F97C      ; Any occupied owner mode except four retains the active helper. Mode $0A is included.
02:F978   8  16   LDA #$04
02:F97A   8  16   STA $01           ; Owner mode four schedules cleanup without skipping the remaining submission work.
02:F97C   8  16   SEP #$10
02:F97E   8   8   LDA $02
02:F980   8   8   CMP #$04
02:F982   8   8   BEQ $02:F988      ; Only tread action four freezes the current frame.
02:F984   8   8   JSL $04B94A       ; A newly chosen moving script also advances on this call.
02:F988   8   8   JML $02D636       ; Submit after following the owner, including the update that scheduled cleanup.
```

### 02:F992

Maintain the downward tread action.

```asm
; Source    M   X   Instruction       Interpretation
02:F992   8   8   REP #$10
02:F994   8  16   LDX $1A
02:F996   8  16   LDA $001F,X       ; Read the command from the linked body with a word index.
02:F999   8  16   SEP #$10
02:F99B   8   8   CMP #$01
02:F99D   8   8   BEQ $02:F9CF      ; One selects the upward script.
02:F99F   8   8   CMP #$02
02:F9A1   8   8   BEQ $02:F9DA      ; Two freezes the existing frame. Other commands leave downward motion unchanged.
02:F9A3   8   8   RTS
```

### 02:F9A4

Maintain the upward tread action.

```asm
; Source    M   X   Instruction       Interpretation
02:F9A4   8   8   REP #$10
02:F9A6   8  16   LDX $1A
02:F9A8   8  16   LDA $001F,X       ; Load the body command.
02:F9AB   8  16   SEP #$10
02:F9AD   8   8   BEQ $02:F9C4      ; Zero selects downward motion. SEP #$10 leaves the zero flag from the load intact.
02:F9AF   8   8   CMP #$02
02:F9B1   8   8   BEQ $02:F9DA      ; Two selects hold.
02:F9B3   8   8   RTS
```

### 02:F9B4

Keep a held frame or resume movement.

```asm
; Source    M   X   Instruction       Interpretation
02:F9B4   8   8   REP #$10
02:F9B6   8  16   LDX $1A
02:F9B8   8  16   LDA $001F,X       ; Consult the body despite the frozen animation.
02:F9BB   8  16   SEP #$10
02:F9BD   8   8   BEQ $02:F9C4      ; Zero restarts downward movement.
02:F9BF   8   8   CMP #$01
02:F9C1   8   8   BEQ $02:F9CF      ; One restarts upward movement. Otherwise remain frozen.
02:F9C3   8   8   RTS
```

### 02:F9C4

Restart the downward script.

```asm
; Source    M   X   Instruction       Interpretation
02:F9C4   8   8   LDA #$01
02:F9C6   8   8   JSL $04B967       ; Select script one.
02:F9CA   8   8   LDA #$00
02:F9CC   8   8   STA $02           ; Return to action zero.
02:F9CE   8   8   RTS
```

### 02:F9CF

Restart the upward script.

```asm
; Source    M   X   Instruction       Interpretation
02:F9CF   8   8   LDA #$00
02:F9D1   8   8   JSL $04B967       ; Select script zero.
02:F9D5   8   8   LDA #$02
02:F9D7   8   8   STA $02           ; Enter action two.
02:F9D9   8   8   RTS
```

### 02:F9DA

Freeze without changing scripts.

```asm
; Source    M   X   Instruction       Interpretation
02:F9DA   8   8   LDA #$04
02:F9DC   8   8   STA $02           ; Set action four without calling the selector service.
02:F9DE   8   8   RTS
```

### 02:F9DF

Release the tread only.

```asm
; Source    M   X   Instruction       Interpretation
02:F9DF   8   8   JML $02D928       ; Enter $02:D928 after the optional placement-marker clear. Direct dispatch uses byte indices and owner loss can arrive with word indices.
```

### 00:DCA9

Resolve the projectile produced by the body.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20          ; The ordinary $00:DC59 loop calls with 8-bit indices. Widen A to preserve the previous integer coordinates.
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24
00:DCB3  16   8   SEP #$20
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; Clear bit 7 of the prior submission.
00:DCB9   8   8   LDA $0A           ; Double the projectile ID to index program-bank words.
00:DCBB   8   8   ASL A
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; ID five selects the word at $00:F8E2.
```

### 00:F952

Enter the charged projectile controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F952   8   8   JSL $04ED8B       ; Long-call projectile five. The body and tread use other tables.
00:F956   8   8   RTS
```

### 04:ED8B

Dispatch the projectile primary state.

```asm
; Source    M   X   Instruction       Interpretation
04:ED8B   8   8   SEP #$30          ; Force byte registers.
04:ED8D   8   8   LDX $01
04:ED8F   8   8   JSR ($ED93,X)     ; Six words select initialization, action dispatch, release and three identical reentry targets.
04:ED92   8   8   RTL
```

### 04:ED9F

Initialize a charge without taking an active tick.

```asm
; Source    M   X   Instruction       Interpretation
04:ED9F   8   8   LDA #$02
04:EDA1   8   8   STA $12           ; Set submission group two.
04:EDA3   8   8   LDA #$03
04:EDA5   8   8   STA $26           ; Default contact damage to three.
04:EDA7   8   8   LDA #$20
04:EDA9   8   8   STA $27           ; Set HP 32 and clear the inhibition byte.
04:EDAB   8   8   STZ $30
04:EDAD   8   8   LDA #$01
04:EDAF   8   8   STA $28           ; Choose receiver one.
04:EDB1   8   8   LDA $11
04:EDB3   8   8   STA $10           ; Cache inherited facing and flags.
04:EDB5   8   8   BIT #$40
04:EDB7   8   8   BEQ $04:EDBD      ; If bit 6 is set, increment the lower or upper index twice to select the other orientation.
04:EDB9   8   8   INC $0B
04:EDBB   8   8   INC $0B
04:EDBD   8   8   REP #$10
04:EDBF   8  16   LDX $35           ; Read the full owner address.
04:EDC1   8  16   LDA $0026,X
04:EDC4   8  16   CMP #$02
04:EDC6   8  16   BEQ $04:EDCA      ; Owner contact two retains three damage. Other values raise it to four.
04:EDC8   8  16   INC $26
04:EDCA   8  16   LDA #$03
04:EDCC   8  16   JSL $04B967       ; Start charge script three. The selector service preserves the word index width.
04:EDD0   8  16   REP #$20
04:EDD2  16  16   LDA $05
04:EDD4  16  16   STA $38           ; Save the initial integer X as the return anchor before any release offset.
04:EDD6  16  16   STZ $1C           ; Clear velocity and acceleration words.
04:EDD8  16  16   STZ $1A
04:EDDA  16  16   STZ $1E
04:EDDC  16  16   LDA #$D18B
04:EDDF  16  16   STA $20           ; Set the charge descriptor offset to $D18B.
04:EDE1  16  16   SEP #$30
04:EDE3   8   8   LDA #$02
04:EDE5   8   8   STA $01           ; Enter mode two.
04:EDE7   8   8   STZ $02
04:EDE9   8   8   STZ $03           ; Clear the remaining state and return without advancing the animation.
04:EDEB   8   8   RTS
```

### 04:EDEC

Resume from any of the three alternate modes.

```asm
; Source    M   X   Instruction       Interpretation
04:EDEC   8   8   LDA #$02
04:EDEE   8   8   STA $01           ; Return to mode two and fall through immediately.
```

### 04:EDF0

Order the attack phase, animation and two ranges before testing the owner.

```asm
; Source    M   X   Instruction       Interpretation
04:EDF0   8   8   LDA $10
04:EDF2   8   8   STA $11           ; Restore the cached flags.
04:EDF4   8   8   LDX $02
04:EDF6   8   8   JSR ($EE2F,X)     ; Run one phase before advancing the script.
04:EDF9   8   8   JSL $04B94A       ; Advance even on the release or return-crossing update.
04:EDFD   8   8   JSL $02D58A       ; Check the outer 64-pixel margin.
04:EE01   8   8   BCS $04:EE2A      ; Outside this margin skip both contact passes.
04:EE03   8   8   LDA $02
04:EE05   8   8   BNE $04:EE11      ; Only phase zero can receive weapons. Release changed the phase already.
04:EE07   8   8   JSL $04CB74       ; Scan against receiver one while charging.
04:EE0B   8   8   BEQ $04:EE11
04:EE0D   8   8   LDA #$20
04:EE0F   8   8   STA $27           ; Restore HP 32 after a nonzero weapon result.
04:EE11   8   8   JSL $04CB31       ; Player contact precedes the inner submission test.
04:EE15   8   8   JSL $02D636       ; Use the ordinary 32-pixel margin.
04:EE19   8   8   LDA $0E
04:EE1B   8   8   BEQ $04:EE2A      ; A zero submission schedules cleanup.
04:EE1D   8   8   REP #$10
04:EE1F   8  16   LDX $35           ; Read the raw owner address after all contact work.
04:EE21   8  16   LDA $0001,X       ; Read only the owner mode here. There is no owner ID or occupancy validation in this tail.
04:EE24   8  16   SEP #$10
04:EE26   8   8   CMP #$04
04:EE28   8   8   BCC $04:EE2E      ; An unsigned mode below four continues. This includes active mode two and excludes linked or drill mode $0A.
04:EE2A   8   8   LDA #$04
04:EE2C   8   8   STA $01           ; Request release on a later dispatch.
04:EE2E   8   8   RTS
```

### 04:EE37

Follow the owner until the current charge has a terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
04:EE37   8   8   JSR $EEAA         ; Copy the owner integer coordinates first.
04:EE3A   8   8   LDA $0F
04:EE3C   8   8   BPL $04:EE56      ; Bit 7 clear leaves the shot charging.
04:EE3E   8   8   JSR $EEBB         ; Apply offsets and shrink the descriptor.
04:EE41   8   8   JSR $EEDC         ; Install the signed velocity pair.
04:EE44   8   8   LDA #$04
04:EE46   8   8   JSL $04B967       ; Select script four before the common animation tick.
04:EE4A   8   8   LDA #$01
04:EE4C   8   8   STA $30           ; Set inhibition to one.
04:EE4E   8   8   LDA #$43
04:EE50   8   8   STA $3A           ; Seed 67 outbound updates.
04:EE52   8   8   LDA #$02
04:EE54   8   8   STA $02           ; Select phase two. No outbound motion occurs on the release update.
04:EE56   8   8   RTS
```

### 04:EE57

Move for 67 outbound updates.

```asm
; Source    M   X   Instruction       Interpretation
04:EE57   8   8   JSL $02D78E       ; Integrate before decrementing.
04:EE5B   8   8   DEC $3A
04:EE5D   8   8   BNE $04:EE67      ; Nonzero remaining time continues flight.
04:EE5F   8   8   LDA #$30
04:EE61   8   8   STA $3A           ; Seed 48 stationary updates.
04:EE63   8   8   LDA #$04
04:EE65   8   8   STA $02           ; Select phase four.
04:EE67   8   8   RTS
```

### 04:EE68

Reverse both velocity components at pause expiry.

```asm
; Source    M   X   Instruction       Interpretation
04:EE68   8   8   DEC $3A
04:EE6A   8   8   BNE $04:EE84      ; Stay still while time remains.
04:EE6C   8   8   REP #$20
04:EE6E  16   8   LDA $1C
04:EE70  16   8   EOR #$FFFF
04:EE73  16   8   INC A
04:EE74  16   8   STA $1C           ; Negate the Y word.
04:EE76  16   8   LDA $1A
04:EE78  16   8   EOR #$FFFF
04:EE7B  16   8   INC A
04:EE7C  16   8   STA $1A           ; Negate the X word.
04:EE7E  16   8   SEP #$20
04:EE80   8   8   LDA #$06
04:EE82   8   8   STA $02           ; Return motion begins on the next dispatch.
04:EE84   8   8   RTS
```

### 04:EE85

Compare returning integer X against the saved anchor.

```asm
; Source    M   X   Instruction       Interpretation
04:EE85   8   8   JSL $02D78E       ; Move before comparing.
04:EE89   8   8   REP #$20
04:EE8B  16   8   LDA $05
04:EE8D  16   8   CMP $38           ; Compare the unsigned integer X word to the original anchor.
04:EE8F  16   8   SEP #$20
04:EE91   8   8   PHP               ; Preserve the comparison while choosing the facing.
04:EE92   8   8   LDA $11
04:EE94   8   8   BIT #$40
04:EE96   8   8   BNE $04:EE9D      ; Bit 6 set uses the right-facing crossing rule.
04:EE98   8   8   PLP               ; Restore the original carry for the left-facing test.
```

### 04:EE99

Use inclusive crossing for left launch.

```asm
; Source    M   X   Instruction       Interpretation
04:EE99   8   8   BCC $04:EEA4      ; Stay active while current X is less than the anchor. Equality retires the left-launched shot.
04:EE9B   8   8   BRA $04:EEA0      ; Join the retirement request.
```

### 04:EE9D

Recover the compare result for right launch.

```asm
; Source    M   X   Instruction       Interpretation
04:EE9D   8   8   PLP               ; Restore byte widths and the saved carry.
```

### 04:EE9E

Use strict crossing for right launch.

```asm
; Source    M   X   Instruction       Interpretation
04:EE9E   8   8   BCS $04:EEA4      ; Stay active at or above the anchor. A right-launched shot retires strictly below it.
04:EEA0   8   8   LDA #$04
04:EEA2   8   8   STA $01           ; Set mode four but return to the active contact tail first.
04:EEA4   8   8   RTS
```

### 04:EEA5

Release a projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
04:EEA5   8   8   JSL $02D933       ; The common projectile release clears words at +$00, +$02, +$0E and +$2C. It leaves the position fractions intact.
04:EEA9   8   8   RTS
```

### 04:EEAA

Follow only the two integer words.

```asm
; Source    M   X   Instruction       Interpretation
04:EEAA   8   8   PHP
04:EEAB   8   8   REP #$30
04:EEAD  16  16   LDX $35           ; Load owner pointer +$35 as a word.
04:EEAF  16  16   LDA $0008,X
04:EEB2  16  16   STA $08           ; Copy Y, retaining the current fraction.
04:EEB4  16  16   LDA $0005,X
04:EEB7  16  16   STA $05           ; Copy X, retaining the current fraction.
04:EEB9  16  16   PLP               ; Restore byte widths.
```

### 04:EEBA

Return from the follow operation.

```asm
; Source    M   X   Instruction       Interpretation
04:EEBA   8   8   RTS               ; Resume the charge marker check.
```

### 04:EEBB

Offset the release point and change the collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:EEBB   8   8   PHP
04:EEBC   8   8   SEP #$30
04:EEBE   8   8   LDA $0B
04:EEC0   8   8   ASL A
04:EEC1   8   8   ASL A
04:EEC2   8   8   TAX               ; X is four times the oriented shot index.
04:EEC3   8   8   REP #$21          ; Widen A and clear carry before adding X.
04:EEC5  16   8   LDA $05
04:EEC7  16   8   ADC $D1A3,X       ; Add the signed horizontal integer offset. For X at least 16, adding $FFF0 sets carry.
04:EECA  16   8   STA $05
04:EECC  16   8   INX
04:EECD  16   8   INX
04:EECE  16   8   LDA $08
04:EED0  16   8   ADC $D1A3,X       ; Add vertical offset with the carry from the horizontal sum. Neither INX nor LDA clears carry.
04:EED3  16   8   STA $08
04:EED5  16   8   LDA #$D195
04:EED8  16   8   STA $20           ; Change descriptor to $D195, reducing the half extents from 15 to 9.
04:EEDA  16   8   PLP               ; Restore byte widths.
```

### 04:EEDB

Return from offset setup.

```asm
; Source    M   X   Instruction       Interpretation
04:EEDB   8   8   RTS               ; Continue to velocity selection.
```

### 04:EEDC

Translate the oriented index into a velocity pair.

```asm
; Source    M   X   Instruction       Interpretation
04:EEDC   8   8   PHP
04:EEDD   8   8   SEP #$30
04:EEDF   8   8   LDX $0B           ; Read index zero through three from the projectile.
04:EEE1   8   8   LDA $D19F,X       ; The DBR $06 lookup returns $15, $1B, $0B or $05.
04:EEE4   8   8   ASL A
04:EEE5   8   8   ASL A
04:EEE6   8   8   TAX               ; Multiply by four to reach adjacent velocity words.
04:EEE7   8   8   REP #$20
04:EEE9  16   8   LDA $E20E,X
04:EEEC  16   8   STA $1A           ; Store signed X velocity, negative on indices zero and one.
04:EEEE  16   8   LDA $E210,X
04:EEF1  16   8   STA $1C           ; Store signed positive-up Y velocity, negative on lower charges.
04:EEF3  16   8   PLP               ; Restore the caller status.
```

### 04:EEF4

Return from velocity selection.

```asm
; Source    M   X   Instruction       Interpretation
04:EEF4   8   8   RTS               ; The release caller now selects the flight animation.
```

### 04:CEDC

Compute the response for a weapon overlapping receiver five.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33           ; The weapon scan enters with byte A, word indices and X pointing to a player weapon record. Reset the receiver scratch byte.
04:CEDE   8  16   REP #$20
04:CEE0  16  16   STX $1F30         ; Preserve the attacking weapon offset.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF        ; Extract its low type byte. For the ordinary bomb this is eight.
04:CEE9  16  16   STA $0000
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF
04:CEF1  16  16   ASL A             ; Double the receiver byte to index little-endian row offsets.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Under DBR $06 the word at $E4AF is $012A. Adding the column and indexing $E4A5 reaches $E5D7 for this case.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Publish the attack column before interpreting the response.
```

### 04:CF06

Dispatch a high-bit response before the ordinary HP path.

```asm
; Source    M   X   Instruction       Interpretation
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004         ; Initialize the ordinary result to one.
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA               ; Clear the hidden accumulator high byte before a later transfer into word X.
04:CF0E   8  16   LDA $E4A5,Y       ; Receiver five, column eight gives $84 at $06:E5D7.
04:CF11   8  16   BPL $04:CF22      ; Positive or zero responses take a different damage path.
04:CF13   8  16   STX $0000         ; Save the attacking slot in absolute scratch.
04:CF16   8  16   AND #$7F          ; Mask $84 to byte offset four. There is no extra shift.
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; Call the word at $04:CFE8 with X equal to four.
04:CF1C   8  16   LDX $0000         ; Recover the weapon address.
04:CF1F   8  16   JMP $CFA3         ; Join the common impact tail.
```

### 04:D00E

Link Caterkiller to the normal Parasitic Bomb without subtracting HP.

```asm
; Source    M   X   Instruction       Interpretation
04:D00E   8  16   TXY               ; Preserve the masked response offset in Y.
04:D00F   8  16   LDX $0000         ; Recover the attacking slot from scratch.
04:D012   8  16   LDA #$06
04:D014   8  16   STA $0001,X       ; Set weapon mode six.
04:D017   8  16   LDA #$FF
04:D019   8  16   STA $0002,X       ; Write $FF to the weapon substate.
04:D01C   8  16   TYA
04:D01D   8  16   STA $0003,X       ; Weapon +$03 receives four, selecting the stationary carrier after wrapping.
04:D020   8  16   LDA #$0A
04:D022   8  16   STA $01           ; Receiver +$01 becomes $0A, the same primary branch also used by drill logic.
04:D024   8  16   REP #$20
04:D026  16  16   STA $33           ; The temporary word at receiver +$33 is immediately overwritten.
04:D028  16  16   STX $33           ; Install the weapon address as a 16-bit link at receiver +$33.
04:D02A  16  16   TDC
04:D02B  16  16   STA $0038,X       ; Store the reciprocal receiver address at weapon +$38.
04:D02E  16  16   SEP #$20
04:D030   8  16   STZ $0004         ; Return a zero result via scratch, without entering the ordinary HP subtraction path.
04:D033   8  16   RTS
```

### 04:CFBF

Preserve the scanner result through the shared impact tail.

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004         ; The direction paths after $04:CFA3 rejoin here. Save the zero result of the link case.
04:CFC2   8  16   PHA
04:CFC3   8  16   LDA $0005         ; Save the secondary result separately.
04:CFC6   8  16   PHA
04:CFC7   8  16   PHX
04:CFC8   8  16   JSL $04D781       ; Call the common impact helper with X saved.
04:CFCC   8  16   PLX
04:CFCD   8  16   REP #$20
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Write the returned X position to the weapon. This is unrelated to receiver +$33.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; Write the Y position to the weapon.
04:CFDB  16  16   SEP #$30          ; Return both register widths to byte mode.
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA               ; The final PLA restores A zero for the link. The BEQ at $07:A320 therefore takes the animation and player-contact path on this update.
04:CFE3   8   8   RTL
```

### 02:DDF6

Enter the shared mode $0A handler as a body.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Clear the draw suppression byte for this entry.
02:DDFC   8   8   BRA $02:DE04      ; Continue to the player selection test.
```

### 02:DE04

Distinguish a linked bomb from the drill path.

```asm
; Source    M   X   Instruction       Interpretation
02:DE04   8   8   JSR $DEA7         ; Refresh the receiver appearance flags through the common helper.
02:DE07   8   8   LDA $0A0B         ; Inspect the current player selection at $0A0B. The response byte alone does not select this branch.
02:DE0A   8   8   CMP #$10
02:DE0C   8   8   BEQ $02:DE3B      ; Selection $10 branches to the drill-specific path.
02:DE0E   8   8   CMP #$04
02:DE10   8   8   BEQ $02:DE63      ; Selection $04 reaches the link test at $02:DE63.
```

### 02:DE63

Validate the link and select the coordinate copy width.

```asm
; Source    M   X   Instruction       Interpretation
02:DE63   8   8   LDA $33           ; The first test reads only the low byte of the receiver link. All nine normal player weapon offsets $10D8..$12D8 at stride $40 have nonzero low bytes.
02:DE65   8   8   BEQ $02:DE2F      ; A zero low byte clears inhibition and restores mode two through $02:DE2F.
02:DE67   8   8   REP #$30
02:DE69  16  16   LDX $33           ; Now load both bytes of the raw weapon address.
02:DE6B  16  16   LDA $0000,X
02:DE6E  16  16   AND #$0040
02:DE71  16  16   BNE $02:DE7E      ; Bit 6 set in the linked occupancy byte goes straight to the copy with word A.
02:DE73  16  16   SEP #$20          ; Bit 6 clear takes an alternate path with byte A.
02:DE75   8  16   LDA #$00
02:DE77   8  16   EOR $000E,X
02:DE7A   8  16   STA $02           ; Overwrite the body action byte with the linked submission byte only on this alternate path.
02:DE7C   8  16   BEQ $02:DE9C      ; If zero, select mode four with action zero. That combination enters the defeat effects path at $07:A44E.
```

### 02:DE7E

Follow the carrier in the linked state.

```asm
; Source    M   X   Instruction       Interpretation
02:DE7E  16  16   LDA $0005,X       ; Shown for the bit-6-set carrier, where A and X are both 16-bit. The alternate nonzero submission path reaches these same opcodes with byte A.
02:DE81  16  16   STA $05           ; Copy integer X for the linked carrier. The alternate path writes only the low byte.
02:DE83  16  16   LDA $0008,X
02:DE86  16  16   STA $08           ; Copy integer Y with the same width. Neither path copies position fractions.
```

### 02:DE88

Submit a captured body and check its outer boundary.

```asm
; Source    M   X   Instruction       Interpretation
02:DE88  16  16   SEP #$30          ; Restore byte registers after either copy width.
02:DE8A   8   8   LDA $7FCFE0
02:DE8E   8   8   BNE $02:DEA0      ; The body entry cleared this flag so the normal draw path remains enabled.
02:DE90   8   8   JSL $02D636       ; Submit the body independently of its tread.
02:DE94   8   8   JSL $02D58A       ; Check the outer 64-pixel margin.
02:DE98   8   8   BCC $02:DEA0      ; In-range bodies keep their mode.
02:DE9A   8   8   INC $01
02:DE9C   8   8   LDA #$04          ; Outside the margin, or after a zero linked submission on the alternate path, request mode four. This assignment leaves the existing action byte intact.
02:DE9E   8   8   STA $01
02:DEA0   8   8   SEP #$10          ; Restore byte indices even when arriving from the word-index link check.
02:DEA2   8   8   RTL
```

### 02:DE2F

Resume normal logic on the missing-link branch.

```asm
; Source    M   X   Instruction       Interpretation
02:DE2F   8   8   LDA #$40
02:DE31   8   8   TRB $27           ; Clear bit 6 in the HP byte.
02:DE33   8   8   STZ $30           ; Clear the inhibition byte.
02:DE35   8   8   LDA #$02
02:DE37   8   8   STA $01           ; Set mode two.
02:DE39   8   8   BRA $02:DE88      ; Join submission without a fresh action dispatch.
```

## Sources

- `docs/enemies/native/review/X3-Caterkiller.md`
- `docs/enemies/native/x3-weapon-scan.md`
- `docs/parity/x3-parasitic-bomb/README.md`
- `XSharp.Enemies.X3/Enemies/Functional/Caterkiller.cs`
- `XSharp.Enemies.X3/Enemies/Functional/CaterkillerShot.cs`
- `XSharp.Enemies.X3/X3EnemyDamage.cs`
- `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`
- `XSharp.Tests/X3CaterkillerReviewTests.cs`
- `XSharp.Tests/X3EnemyVolleySlotTests.cs`
- `XSharp.Tests/ParasiticBombTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/05.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/08.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel`

## Open questions

- Static review only. Dynamic slot reuse, visual ordering and the exact terrain responses on slopes or special tiles have not been measured. The package count uses only primary events/native.json streams.
- The ordinary data-bank references assume DBR $06. The $00 dispatch addresses use the low ROM mirror. The call order does not establish the visible ordering of submitted sprites.
- Caterkiller.SyncFrames always shows a second animation on the body. Native helper allocation can fail, and an occupied mode-four owner allows one more helper submission before cleanup. This identifies lifecycle differences, without establishing visible frame order.
- CaterkillerShot.ThinkOriginalControl checks the managed owner reference before motion. Native charge following reads a raw address and the later test only compares the owner mode to four. Whether a reused record produces an observable difference needs a controlled capture.
- X3EnemyDamage.TryReceiver05 returns zero for $84, while Caterkiller declares BombReaction.Anchor and X3ParasiticBombWeapon.TryAttach maintains a managed captive reference. The zero damage lookup alone cannot establish missing capture behavior. The ordering of attachment, suppression of owned parts and release relative to the native tread and projectile passes remains unverified.
