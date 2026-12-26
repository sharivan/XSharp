# X2 — Roaming Agile damage, award write and two routes to the farewell

Entry `$04:B91B` at file offset `$02391B` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $36 body or its indicated companion. The phase-two action returns through the attribute timer. Recompose orientation before the weapon sweep. Z exits to ordinary contact. N on a nonzero return selects the lethal branch. The fight flag changes immediately but the stage award waits until the next visit. A 60-visit hold then branches on the floor bit from the lethal sweep. An unsupported body continues its prior vertical speed and acceleration until landing.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $36 role 0 | +$01 | 1 | Even body phase. Lethal sweep directly installs four. | `04:B79A`, `04:B92D` |
| Type 3 ID $36 role 0 | +$02 | 1 | Action in combat, then even phase-four step. Submission stops at ten. | `04:B92F`, `04:BA7E`, `04:BA83`, `04:BAA8`, `04:BB0C`, `04:BB2A` |
| Type 3 ID $36 role 0 | +$11 | 1 | Composed display attributes, with palette bits one to three cleared on survival. | `04:B91B`, `04:B921`, `04:B946`, `04:BA89`, `04:BA8F`, `04:BAB6` |
| Type 3 ID $36 role 0 | +$1C | 2 | Upward velocity $0800 after the farewell poll. | `04:BB39` |
| Type 3 ID $36 role 0 | +$28 | 1 | Temporary damage row five. | `04:B94E` |
| Type 3 ID $36 role 0 | +$2B | 1 | Bit two is checked both after the hold and on each fall visit. | `04:BADD`, `04:BB04` |
| Type 3 ID $36 role 0 | +$33 | 1 | Hold timer starts at 60. | `04:BABA`, `04:BAC9` |
| Type 3 ID $36 role 0 | +$34 | 1 | Separate facing mask. | `04:B91F`, `04:BA8D` |
| Type 3 ID $36 role 0 | +$35 | 1 | Attribute timer set to 60 only on a nonlethal positive reply. | `04:B94A` |
| Low WRAM | $1F1D | 1 | Combat gate set in the lethal visit. | `04:B931` |
| Low WRAM | $1F25 | 2 | Adjacent hold bytes both set to one then cleared. | `04:BABE`, `04:BAC1`, `04:BACD`, `04:BAD0` |
| Low WRAM | $1F3F | 1 | Negative sign keeps the dialogue pending. | `04:BB23` |
| Low WRAM | $1FAD | 1 | Current stage copied to the first Hunter assignment. | `04:BAAA` |
| Low WRAM | $1FD6 | 1 | New assignment and award value stage OR $C0. | `04:BAAF` |
| Bank $7F | $8349 | 1 | Original attributes restored before the hold. | `04:BAB2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B7A1` | `06 B9` | `04` | `04:B906` | `04:B79C` | Body phase 2. |
| `04:B7A3` | `7E BA` | `04` | `04:BA7E` | `04:B79C` | Body phase 4. |
| `04:B7A5` | `E4 BB` | `04` | `04:BBE4` | `04:B79C` | Body phase 6. |
| `04:BA96` | `A6 BA` | `04` | `04:BAA6` | `04:BA80` | Defeat step offset $00. |
| `04:BA98` | `C9 BA` | `04` | `04:BAC9` | `04:BA80` | Defeat step offset $02. |
| `04:BA9A` | `FC BA` | `04` | `04:BAFC` | `04:BA80` | Defeat step offset $04. |
| `04:BA9C` | `23 BB` | `04` | `04:BB23` | `04:BA80` | Defeat step offset $06. |
| `04:BA9E` | `40 BB` | `04` | `04:BB40` | `04:BA80` | Defeat step offset $08. |
| `04:BAA0` | `60 BB` | `04` | `04:BB60` | `04:BA80` | Defeat step offset $0A. |
| `04:BAA2` | `86 BB` | `04` | `04:BB86` | `04:BA80` | Defeat step offset $0C. |
| `04:BAA4` | `99 BB` | `04` | `04:BB99` | `04:BA80` | Defeat step offset $0E. |
| `04:B924` | `9A D7 08` | encoded | `08:D79A` | `04:B923` | Sweep active player weapons on the standard descriptor. |
| `04:B935` | `5E CD 08` | encoded | `08:CD5E` | `04:B934` | Refresh support, with no ordinary contact or body submission. |
| `04:B93B` | `1E 85 00` | encoded | `00:851E` | `04:B93A` | Return through the positional command service. |
| `04:B941` | `1E 85 00` | encoded | `00:851E` | `04:B940` | Request the same positional command. |
| `04:B951` | `52 D7 08` | encoded | `08:D752` | `04:B950` | Sweep against the player. |
| `04:B955` | `5E CD 08` | encoded | `08:CD5E` | `04:B954` | Refresh terrain for the next action. |
| `04:B959` | `59 D8 00` | encoded | `00:D859` | `04:B958` | Submit only this continuation. |
| `04:BA92` | `59 D8 00` | encoded | `00:D859` | `04:BA91` | Submit the body while visible or held. |
| `04:BAC5` | `64 DC 08` | encoded | `08:DC64` | `04:BAC4` | Save player state and issue the freeze request. |
| `04:BAD4` | `9C DC 08` | encoded | `08:DC9C` | `04:BAD3` | Publish the saved player request. |
| `04:BAD8` | `DD DC 08` | encoded | `08:DCDD` | `04:BAD7` | Request the encounter pose, replacing the preceding command on this path. |
| `04:BAE6` | `2D BC` | `04` | `04:BC2D` | `04:BAE5` | Select animation zero. |
| `04:BAE9` | `BA BC 04` | encoded | `04:BCBA` | `04:BAE8` | Face the player, including equality on the right side. |
| `04:BAFD` | `19 D9 00` | encoded | `00:D919` | `04:BAFC` | Continue the two-axis integration. |
| `04:BB01` | `5E CD 08` | encoded | `08:CD5E` | `04:BB00` | Resolve terrain. |
| `04:BB3E` | `32 BC` | `04` | `04:BC32` | `04:BB3D` | Tail-call the animation tick and return to the phase dispatcher. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B79A

Existing phase dispatcher, following the remaining entries.

```asm
; Source    M   X   Instruction       Interpretation
04:B79A   8   8   LDX $01           ; Load the body phase as a byte displacement.
04:B79C   8   8   JMP ($B79F,X)     ; Jump in program bank four.
```

### 04:B91B

Action and attribute clock already ran. Resolve weapon return flags.

```asm
; Source    M   X   Instruction       Interpretation
04:B91B   8   8   LDA $11           ; Recompose the attribute byte from its low six bits.
04:B91D   8   8   AND #$3F
04:B91F   8   8   ORA $34           ; Add the separate facing field.
04:B921   8   8   STA $11
04:B923   8   8   JSL $08D79A       ; Sweep active player weapons on the standard descriptor.
04:B927   8   8   BEQ $04:B950      ; Z set takes the ordinary tail.
04:B929   8   8   BPL $04:B93E      ; Nonnegative and nonzero enters the survivor path.
04:B92B   8   8   LDA #$04
04:B92D   8   8   STA $01           ; Select the defeat lifetime.
04:B92F   8   8   STZ $02           ; Reset its step.
04:B931   8   8   STA $1F1D         ; Publish four to the fight gate.
04:B934   8   8   JSL $08CD5E       ; Refresh support, with no ordinary contact or body submission.
04:B938   8   8   LDA #$21
04:B93A   8   8   JML $00851E       ; Return through the positional command service.
```

### 04:B93E

Survivor flash and ordinary continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:B93E   8   8   LDA #$21
04:B940   8   8   JSL $00851E       ; Request the same positional command.
04:B944   8   8   LDA #$0E
04:B946   8   8   TRB $11           ; Clear the three palette bits.
04:B948   8   8   LDA #$3C
04:B94A   8   8   STA $35           ; Arm 60 visits of the attribute service.
04:B94C   8   8   LDA #$05
04:B94E   8   8   STA $28           ; Substitute row five.
04:B950   8   8   JSL $08D752       ; Sweep against the player.
04:B954   8   8   JSL $08CD5E       ; Refresh terrain for the next action.
04:B958   8   8   JML $00D859       ; Submit only this continuation.
```

### 04:BA7E

Defeat dispatch tests the new step on return.

```asm
; Source    M   X   Instruction       Interpretation
04:BA7E   8   8   LDX $02           ; Read the old step.
04:BA80   8   8   JSR ($BA96,X)     ; Call the matching phase-four subroutine.
04:BA83   8   8   LDA $02           ; Read the resulting step again.
04:BA85   8   8   CMP #$0A
04:BA87   8   8   BCS $04:BA95      ; Unsigned ten or higher suppresses submission on this very visit.
04:BA89   8   8   LDA $11
04:BA8B   8   8   AND #$3F
04:BA8D   8   8   ORA $34           ; Reapply facing to the low six bits.
04:BA8F   8   8   STA $11
04:BA91   8   8   JML $00D859       ; Submit the body while visible or held.
```

### 04:BA95

After the ascent.

```asm
; Source    M   X   Instruction       Interpretation
04:BA95   8   8   RTL               ; Return without submitting the body.
```

### 04:BAA6

First defeat visit.

```asm
; Source    M   X   Instruction       Interpretation
04:BAA6   8   8   LDA #$02
04:BAA8   8   8   STA $02           ; Set the wait step.
04:BAAA   8   8   LDA $1FAD
04:BAAD   8   8   ORA #$C0          ; Set both high bits on the current stage byte.
04:BAAF   8   8   STA $1FD6         ; Overwrite the first assignment byte.
04:BAB2   8   8   LDA $7F8349       ; Fetch the original display attributes.
04:BAB6   8   8   STA $11
04:BAB8   8   8   LDA #$3C
04:BABA   8   8   STA $33           ; Count 60 following visits.
04:BABC   8   8   LDA #$01
04:BABE   8   8   STA $1F25         ; Set both hold bytes.
04:BAC1   8   8   STA $1F26
04:BAC4   8   8   JSL $08DC64       ; Save player state and issue the freeze request.
04:BAC8   8   8   RTS               ; Return to the new-step test.
```

### 04:BAC9

Countdown and immediate grounded path.

```asm
; Source    M   X   Instruction       Interpretation
04:BAC9   8   8   DEC $33           ; Return to submission until the decrement gives zero.
04:BACB   8   8   BNE $04:BAFB
04:BACD   8   8   STZ $1F25         ; Clear the pair of hold flags.
04:BAD0   8   8   STZ $1F26
04:BAD3   8   8   JSL $08DC9C       ; Publish the saved player request.
04:BAD7   8   8   JSL $08DCDD       ; Request the encounter pose, replacing the preceding command on this path.
04:BADB   8   8   LDX #$04          ; Tentatively select the airborne step.
04:BADD   8   8   LDA $2B
04:BADF   8   8   BIT #$04          ; BIT tests the support bit left by the lethal terrain call.
04:BAE1   8   8   BEQ $04:BAF9      ; Z set keeps step four and skips the message.
04:BAE3   8   8   LDA #$00
04:BAE5   8   8   JSR $BC2D         ; Select animation zero.
04:BAE8   8   8   JSL $04BCBA       ; Face the player, including equality on the right side.
```

### 04:BAFC

Airborne visits retain prior velocity and gravity.

```asm
; Source    M   X   Instruction       Interpretation
04:BAFC   8   8   JSL $00D919       ; Continue the two-axis integration.
04:BB00   8   8   JSL $08CD5E       ; Resolve terrain.
04:BB04   8   8   LDA $2B
04:BB06   8   8   BIT #$04          ; Test for support after movement.
04:BB08   8   8   BEQ $04:BB22      ; Defer until support.
04:BB0A   8   8   LDA #$06
04:BB0C   8   8   STA $02           ; Select the dialogue poll before the existing message-first landing sequence.
```

### 04:BB22

Unsupported return.

```asm
; Source    M   X   Instruction       Interpretation
04:BB22   8   8   RTS               ; Keep step four.
```

### 04:BB23

Farewell poll before the existing two lagged-role requests.

```asm
; Source    M   X   Instruction       Interpretation
04:BB23   8   8   LDA $1F3F         ; Test the dialogue byte for a negative sign.
04:BB26   8   8   BMI $04:BB3D      ; A pending message permits animation only.
04:BB28   8   8   LDA #$08
04:BB2A   8   8   STA $02           ; Select ascent before requesting the roles and resetting history.
```

### 04:BB34

Launch or continue ticking while busy.

```asm
; Source    M   X   Instruction       Interpretation
04:BB34   8   8   REP #$20          ; Widen A only.
04:BB36  16   8   LDA #$0800
04:BB39  16   8   STA $1C           ; Set positive 8.8 velocity for upward subtraction.
04:BB3B  16   8   SEP #$20          ; Restore byte A.
04:BB3D   8   8   JMP $BC32         ; Tail-call the animation tick and return to the phase dispatcher.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-hunter-rotation.md`
- `docs/parity/native-code/x2/x2-shared-04bc6b.md`
- `docs/parity/native-code/x2/x2-shared-04bbe8.md`
- `docs/parity/native-code/x2/x2-shared-04bc3c.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-pool-fa37-18.md`
- `docs/parity/native-code/x2/x2-shared-04bcd1.md`
- `tools/parity/test_x2_bank04_hunters.py`

## Open questions

- Use active(image,1) for the first action after the room arrival. Restart the scan clock at zero with $09CC=t. Supply HP one, place the rightward Buster at (4048,676) using $00:CEAB and scan the enemy pool. The weapon path reaches $08:DA9B then $08:DB28. The body returns $80 HP, phase four, step zero, $1F1D=4 and only the terrain sweep. $1FD6 is still $21. With HP 32 it returns $9F, sets +$35 to 60 and +$28 to five before ordinary contact, terrain and submission. Moving the shot 78 pixels left keeps HP one and row seven.
- At t1 the first defeat step overwrites the entire assignment with $C1, including clearing bit five. It requests player command $98 and sets both hold bytes. The fixture consumes pending player commands before enemy scans. t2 enters player action 24. At t61 the restore command is immediately superseded by $9E and t62 observes player action 30 substep four. The grounded case has already requested message $1B on t61. A preexisting negative $1F3F delays the next step.
- In stage 05 raise the released body by 40 pixels without changing speed. The lethal scan removes support. At t61 step four is selected. From t62 movement and terrain execute every visit until t65. On landing the message request precedes facing and animation. In the grounded path it follows both. The test controls reader delays and the player position. It verifies a WRAM award write, with campaign persistence and attainability of the raised pose still open.
- The X2 module lacks this fight. Unlike the standard Maverick victory timing, these encounters leave $1F36 clear and eventually release the room. The death of a linked $56 or $5A uses its own handler. This note covers the $36 body.
