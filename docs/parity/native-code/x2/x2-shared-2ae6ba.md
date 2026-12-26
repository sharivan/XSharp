# X2 — Neo Sigma switches five contact and terrain descriptor pairs

Entry `$2A:E6BA` at file offset `$1566BA` in the unheadered image. Type 3 $67 at stage 05 record 50 uses eight near calls with D at the boss, DBR $06 and byte registers. Each adds an unsigned byte offset to $DC2D and replaces +$20 as a word. Five ten-byte rows provide separate body and terrain rectangles. The body can change before both contact passes in the same visit. The terrain row can become active before a side correction or survive until a floor test. The player pass also has an independent suppressor at +$36. Neither this gate nor the damage row at +$28 belongs to the rectangle.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Neo Sigma D | +$01 | 3 | Mode, action and substep. A zero substep at the end of an action can select a different descriptor immediately. | `2A:DF28`, `2A:E1BF`, `2A:E1C4`, `2A:E1C6`, `2A:E632`, `2A:E693`, `2A:E695`, `2A:E697` |
| Neo Sigma D | +$0F | 1 | First nonzero script marker moves the horizontal sequence to row $1E. | `2A:E34F`, `2A:E358` |
| Neo Sigma D | +$11 | 1 | Bit six mirrors both signed horizontal centers. During the countdown the display mask can also lose bits one through three. | `2A:E3AC`, `2A:E3B3`, `08:D8E5`, `08:CE5E`, `2A:E66F` |
| Neo Sigma D | +$20 | 2 | DBR-relative descriptor pair. The selector writes both bytes, leaving the surrounding actor fields alone. | `2A:E6C3`, `08:D89E`, `08:CE59` |
| Neo Sigma D | +$28 | 1 | Damage receiver row, zero, five or $1B in these paths. | `2A:E23B`, `2A:E2D3`, `2A:E311`, `2A:E344`, `2A:E658` |
| Neo Sigma D | +$2B | 1 | Terrain result. Bit two changes the row on landing. Bits zero and one contribute to side correction. | `2A:E4C3`, `2A:E4C5`, `2A:E627`, `2A:E632` |
| Neo Sigma D | +$36 | 1 | Nonzero skips the player pass. Approach increments even on a side-triggered retry. | `2A:E1C8`, `2A:E23D`, `2A:E270`, `2A:E2BC` |
| Neo Sigma D | +$37 | 1 | Positive hit countdown overwritten on entry to action six. | `2A:E30F`, `2A:E654`, `2A:E65E` |
| Low WRAM | $00CB | 2 | Paired bytes that gate the first descriptor change in action six. | `2A:E31C`, `2A:E31F`, `2A:E330`, `2A:E333`, `2A:E688` |
| Bank $06 | $DC2D | 10 | Horizontal setup, landing and fan. Body (1, 6, 18, 26), terrain (2, 5, 16, 27), each given as center X, center Y, half-width and half-height before mirroring. Both fifth bytes are zero. | `2A:E30C`, `2A:E4D5`, `2A:E503`, `2A:E6C0`, `08:D89E`, `08:CE59` |
| Bank $06 | $DC37 | 10 | Approach and paired entry. Body (0, 8, 11, 22), terrain (0, 8, 17, 22), each given as center X, center Y, half-width and half-height before mirroring. Both fifth bytes are zero. | `2A:E26D`, `2A:E3CF`, `2A:E6C0`, `08:D89E`, `08:CE59` |
| Bank $06 | $DC41 | 10 | Follow-through. Body (-26, 4, 24, 26), terrain (0, 8, 16, 22), each given as center X, center Y, half-width and half-height before mirroring. Both fifth bytes are zero. | `2A:E2D0`, `2A:E6C0`, `08:D89E`, `08:CE59` |
| Bank $06 | $DC4B | 10 | Horizontal marker. Body (-30, -1, 21, 33), terrain (2, 5, 16, 27), each given as center X, center Y, half-width and half-height before mirroring. Both fifth bytes are zero. | `2A:E355`, `2A:E6C0`, `08:D89E`, `08:CE59` |
| Bank $06 | $DC55 | 10 | Relocation until landing. Body (0, 0, 16, 54), terrain (0, 0, 8, 31), each given as center X, center Y, half-width and half-height before mirroring. Both fifth bytes are zero. | `2A:E471`, `2A:E6C0`, `08:D89E`, `08:CE59` |
| Neo Sigma D | +$33 | 1 | Cleared on the negative weapon-result route. | `2A:E680` |
| Low WRAM | $09CC | 1 | Clock bit one determines whether to clear mask $0E on a countdown visit. | `2A:E666` |
| Low WRAM | $1F1D | 1 | Set to one before the defeat reset. | `2A:E67D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:E6C1` | `2D DC` | `06` | `06:DC2D` | `2A:E6C0` | Base of five observed ten-byte descriptor pairs, interpreted by consumers in DBR $06. |
| `2A:DF2F` | `B0 E1` | `2A` | `2A:E1B0` | `2A:DF2A` | Combat mode of the first Sigma controller. |
| `2A:E1D3` | `DF E1` | `2A` | `2A:E1DF` | `2A:E1C1` | Action chooser. |
| `2A:E1D5` | `40 E2` | `2A` | `2A:E240` | `2A:E1C1` | Approach. |
| `2A:E1D7` | `BF E2` | `2A` | `2A:E2BF` | `2A:E1C1` | Approach follow-through. |
| `2A:E1D9` | `EF E2` | `2A` | `2A:E2EF` | `2A:E1C1` | Horizontal shot. |
| `2A:E1DB` | `8A E3` | `2A` | `2A:E38A` | `2A:E1C1` | Paired producers. |
| `2A:E1DD` | `EA E4` | `2A` | `2A:E4EA` | `2A:E1C1` | Fan. |
| `2A:E245` | `49 E2` | `2A` | `2A:E249` | `2A:E242` | Approach entry. |
| `2A:E247` | `7F E2` | `2A` | `2A:E27F` | `2A:E242` | Approach update. |
| `2A:E2C4` | `C8 E2` | `2A` | `2A:E2C8` | `2A:E2C1` | Follow-through entry. |
| `2A:E2F4` | `00 E3` | `2A` | `2A:E300` | `2A:E2F1` | Horizontal setup. |
| `2A:E2F6` | `18 E3` | `2A` | `2A:E318` | `2A:E2F1` | Increasing pair. |
| `2A:E2F8` | `2B E3` | `2A` | `2A:E32B` | `2A:E2F1` | Decreasing pair. |
| `2A:E2FA` | `4B E3` | `2A` | `2A:E34B` | `2A:E2F1` | First script marker. |
| `2A:E38F` | `9F E3` | `2A` | `2A:E39F` | `2A:E38C` | Paired producer setup. |
| `2A:E397` | `56 E4` | `2A` | `2A:E456` | `2A:E38C` | Relocation. |
| `2A:E399` | `A0 E4` | `2A` | `2A:E4A0` | `2A:E38C` | Wait for exactly two arrivals. |
| `2A:E39B` | `BB E4` | `2A` | `2A:E4BB` | `2A:E38C` | Landing test. |
| `2A:E4EF` | `F7 E4` | `2A` | `2A:E4F7` | `2A:E4EC` | Fan setup. |
| `2A:E1CD` | `52 D7 08` | encoded | `08:D752` | `2A:E1CC` | Test player contact with the last selected body. |
| `2A:E1D1` | `44 E6` | `2A` | `2A:E644` | `2A:E1D0` | Always reach the weapon receiver tail. |
| `2A:E268` | `90 C6 08` | encoded | `08:C690` | `2A:E267` | Select script four. |
| `2A:E26E` | `BA E6` | `2A` | `2A:E6BA` | `2A:E26D` | Install the second row, displacement ten. |
| `2A:E2A9` | `A2 E5` | `2A` | `2A:E5A2` | `2A:E2A8` | Otherwise request $30 subtype zero. |
| `2A:E2B3` | `5E CD 08` | encoded | `08:CD5E` | `2A:E2B2` | Use the terrain half of row $0A. |
| `2A:E2CB` | `90 C6 08` | encoded | `08:C690` | `2A:E2CA` | Select script five. |
| `2A:E2D1` | `BA E6` | `2A` | `2A:E6BA` | `2A:E2D0` | Install row $14, whose body center is 26 pixels left before mirroring. |
| `2A:E301` | `A8 81 04` | encoded | `04:81A8` | `2A:E300` | Face the player before choosing the script. |
| `2A:E307` | `90 C6 08` | encoded | `08:C690` | `2A:E306` | Select script eight. |
| `2A:E30D` | `BA E6` | `2A` | `2A:E6BA` | `2A:E30C` | Restore the initial row at offset zero. |
| `2A:E33F` | `A8 81 04` | encoded | `04:81A8` | `2A:E33E` | Face the player again. |
| `2A:E34C` | `73 C6 08` | encoded | `08:C673` | `2A:E34B` | Advance the already selected script. |
| `2A:E356` | `BA E6` | `2A` | `2A:E6BA` | `2A:E355` | Any nonzero marker selects $1E. |
| `2A:E3CA` | `90 C6 08` | encoded | `08:C690` | `2A:E3C9` | Select script four. |
| `2A:E3D0` | `BA E6` | `2A` | `2A:E6BA` | `2A:E3CF` | Share row $0A with the approach. There is no matching INC +$36 here. |
| `2A:E472` | `BA E6` | `2A` | `2A:E6BA` | `2A:E471` | Install the tall body before checking terrain or allocating the child. |
| `2A:E475` | `23 E6` | `2A` | `2A:E623` | `2A:E474` | Side correction already uses the narrower terrain radius of eight. |
| `2A:E624` | `5E CD 08` | encoded | `08:CD5E` | `2A:E623` | Sample terrain using the installed row. |
| `2A:E4BC` | `19 D9 00` | encoded | `00:D919` | `2A:E4BB` | Apply motion with the tall row still selected. |
| `2A:E4C0` | `5E CD 08` | encoded | `08:CD5E` | `2A:E4BF` | Use its terrain half before reading contact. |
| `2A:E4CA` | `A8 81 04` | encoded | `04:81A8` | `2A:E4C9` | Face the player. |
| `2A:E4D0` | `90 C6 08` | encoded | `08:C690` | `2A:E4CF` | Select script $0B. |
| `2A:E4D6` | `BA E6` | `2A` | `2A:E6BA` | `2A:E4D5` | Restore row zero before the outer contact passes. |
| `2A:E4F8` | `A8 81 04` | encoded | `04:81A8` | `2A:E4F7` | Face the player. |
| `2A:E4FE` | `90 C6 08` | encoded | `08:C690` | `2A:E4FD` | Select script $10. |
| `2A:E504` | `BA E6` | `2A` | `2A:E6BA` | `2A:E503` | Use row zero from entry. |
| `2A:E645` | `9A D7 08` | encoded | `08:D79A` | `2A:E644` | Test weapons even when the boss skipped its own player pass. |
| `2A:E64F` | `1E 85 00` | encoded | `00:851E` | `2A:E64E` | Submit command $21 on a positive result. |
| `08:CE7B` | `B5 CE` | `08` | `08:CEB5` | `08:CE7A` | Probe at that center first. |
| `2A:E672` | `59 D8 00` | encoded | `00:D859` | `2A:E671` | Tail-jump to the narrow camera gate in x2-service-00d834. A zero countdown on entry reaches this directly. |
| `2A:E678` | `1E 85 00` | encoded | `00:851E` | `2A:E677` | Submit the same command $21 as on the positive result. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:E6BA

No lookup or bounds test is performed here. Binary arithmetic with decimal mode clear.

```asm
; Source    M   X   Instruction       Interpretation
2A:E6BA   8   8   REP #$20          ; Widen only A.
2A:E6BC  16   8   AND #$00FF        ; Discard the previous high byte.
2A:E6BF  16   8   CLC               ; Ignore incoming carry.
2A:E6C0  16   8   ADC #$DC2D        ; Add the displacement exactly once, with no multiplication or alignment check.
2A:E6C3  16   8   STA $20           ; Write a bank-relative word at actor offsets $20 and $21.
2A:E6C5  16   8   SEP #$20          ; Return byte A. B:A still contains the word.
2A:E6C7   8   8   RTS               ; All byte displacements give N=1, Z=C=V=0. X, Y, D, DBR and index width survive.
```

### 2A:DF28

Controller entered through the $67 bridge.

```asm
; Source    M   X   Instruction       Interpretation
2A:DF28   8   8   LDX $01
2A:DF2A   8   8   JMP ($DF2D,X)     ; The active combat mode uses byte offset two.
```

### 2A:E1B0

Shared combat loop. The selected action returns with byte widths.

```asm
; Source    M   X   Instruction       Interpretation
2A:E1B0   8   8   LDA $09FF
2A:E1B3   8   8   AND #$7F          ; Test player HP without bit seven.
2A:E1B5   8   8   BNE $2A:E1BB
2A:E1B7   8   8   LDA #$01
2A:E1B9   8   8   STA $30           ; Zero sets the weapon suppression byte.
2A:E1BB   8   8   LDA $33
2A:E1BD   8   8   TSB $11
2A:E1BF   8   8   LDX $02
2A:E1C1   8   8   JSR ($E1D3,X)     ; Use the action byte without scaling.
2A:E1C4   8   8   LDA $03
2A:E1C6   8   8   BEQ $2A:E1BF      ; Zero substep redispatches immediately. Only the final action reaches either contact service.
2A:E1C8   8   8   LDA $36
2A:E1CA   8   8   BNE $2A:E1D0      ; A nonzero suppressor bypasses player or ride contact only.
2A:E1CC   8   8   JSL $08D752       ; Test player contact with the last selected body.
2A:E1D0   8   8   JMP $E644         ; Always reach the weapon receiver tail.
```

### 2A:E235

Action chooser tail in x2-pool-fa37-30.

```asm
; Source    M   X   Instruction       Interpretation
2A:E235   8   8   STX $02
2A:E237   8   8   STZ $03           ; Force immediate dispatch of the new action.
2A:E239   8   8   LDA #$1B
2A:E23B   8   8   STA $28           ; Restore row $1B before the action can change it.
2A:E23D   8   8   STZ $36           ; Reset the player contact suppressor.
2A:E23F   8   8   RTS
```

### 2A:E240

Action subtable. Only entries relevant to descriptor changes are indexed here.

```asm
; Source    M   X   Instruction       Interpretation
2A:E240   8   8   LDX $03
2A:E242   8   8   JMP ($E245,X)     ; Use the even byte at +$03.
```

### 2A:E2BF

Action subtable. Only entries relevant to descriptor changes are indexed here.

```asm
; Source    M   X   Instruction       Interpretation
2A:E2BF   8   8   LDX $03
2A:E2C1   8   8   JMP ($E2C4,X)     ; Use the even byte at +$03.
```

### 2A:E2EF

Action subtable. Only entries relevant to descriptor changes are indexed here.

```asm
; Source    M   X   Instruction       Interpretation
2A:E2EF   8   8   LDX $03
2A:E2F1   8   8   JMP ($E2F4,X)     ; Use the even byte at +$03.
```

### 2A:E38A

Action subtable. Only entries relevant to descriptor changes are indexed here.

```asm
; Source    M   X   Instruction       Interpretation
2A:E38A   8   8   LDX $03
2A:E38C   8   8   JMP ($E38F,X)     ; Use the even byte at +$03.
```

### 2A:E4EA

Action subtable. Only entries relevant to descriptor changes are indexed here.

```asm
; Source    M   X   Instruction       Interpretation
2A:E4EA   8   8   LDX $03
2A:E4EC   8   8   JMP ($E4EF,X)     ; Use the even byte at +$03.
```

### 2A:E265

Approach entry after setting signed horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
2A:E265   8   8   LDA #$04
2A:E267   8   8   JSL $08C690       ; Select script four.
2A:E26B   8   8   LDA #$0A
2A:E26D   8   8   JSR $E6BA         ; Install the second row, displacement ten.
2A:E270   8   8   INC $36           ; Increment the suppressor as a byte, without saturation.
2A:E272   8   8   STZ $35           ; Reset the producer alternation.
```

### 2A:E29B

Approach update with absolute X distance in A.

```asm
; Source    M   X   Instruction       Interpretation
2A:E29B  16   8   CMP #$0028        ; Compare integer distance to 40.
2A:E29E  16   8   SEP #$20
2A:E2A0   8   8   BCS $2A:E2B2      ; Equality still takes the terrain path.
2A:E2A2   8   8   LDA #$30
2A:E2A4   8   8   LDX #$00
2A:E2A6   8   8   LDY #$00
2A:E2A8   8   8   JSR $E5A2         ; Otherwise request $30 subtype zero.
2A:E2AB   8   8   LDA #$04
2A:E2AD   8   8   STA $02           ; Select the follow-through even on allocation failure.
2A:E2AF   8   8   STZ $03           ; Redispatch with +$36 still set on an ordinary transition.
2A:E2B1   8   8   RTS
```

### 2A:E2B2

Approach at distance 40 or greater.

```asm
; Source    M   X   Instruction       Interpretation
2A:E2B2   8   8   JSL $08CD5E       ; Use the terrain half of row $0A.
2A:E2B6   8   8   LDA $2B
2A:E2B8   8   8   BIT #$03          ; Test either side result.
2A:E2BA   8   8   BEQ $2A:E2BE
2A:E2BC   8   8   STZ $03           ; Repeat approach entry, including the INC, without going through the chooser.
2A:E2BE   8   8   RTS
```

### 2A:E2C8

Action four entry.

```asm
; Source    M   X   Instruction       Interpretation
2A:E2C8   8   8   LDA #$05
2A:E2CA   8   8   JSL $08C690       ; Select script five.
2A:E2CE   8   8   LDA #$14
2A:E2D0   8   8   JSR $E6BA         ; Install row $14, whose body center is 26 pixels left before mirroring.
2A:E2D3   8   8   STZ $28           ; Select damage row zero independently of +$36.
```

### 2A:E300

Action six entry.

```asm
; Source    M   X   Instruction       Interpretation
2A:E300   8   8   JSL $0481A8       ; Face the player before choosing the script.
2A:E304   8   8   LDA #$08
2A:E306   8   8   JSL $08C690       ; Select script eight.
2A:E30A   8   8   LDA #$00
2A:E30C   8   8   JSR $E6BA         ; Restore the initial row at offset zero.
2A:E30F   8   8   STZ $37           ; Cancel the flash countdown.
2A:E311   8   8   STZ $28           ; Hold damage row zero through the preliminary pair of counters.
2A:E313   8   8   LDA #$02
2A:E315   8   8   STA $03
2A:E317   8   8   RTS
```

### 2A:E318

Horizontal sequence, step two.

```asm
; Source    M   X   Instruction       Interpretation
2A:E318   8   8   LDA $00CB
2A:E31B   8   8   INC A             ; Increment both shadows from the current $CB.
2A:E31C   8   8   STA $00CB
2A:E31F   8   8   STA $00CC
2A:E322   8   8   CMP #$1F
2A:E324   8   8   BNE $2A:E32A      ; Advance only at exactly 31.
2A:E326   8   8   LDA #$04
2A:E328   8   8   STA $03
2A:E32A   8   8   RTS
```

### 2A:E32B

Horizontal sequence, step four.

```asm
; Source    M   X   Instruction       Interpretation
2A:E32B   8   8   LDA $00CB
2A:E32E   8   8   DEC A             ; Subtract two per visit.
2A:E32F   8   8   DEC A
2A:E330   8   8   STA $00CB
2A:E333   8   8   STA $00CC
2A:E336   8   8   BPL $2A:E34A      ; Stop on the first negative result and clear both bytes.
2A:E338   8   8   STZ $00CB
2A:E33B   8   8   STZ $00CC
2A:E33E   8   8   JSL $0481A8       ; Face the player again.
2A:E342   8   8   LDA #$1B
2A:E344   8   8   STA $28           ; Restore damage row $1B before animation starts to advance.
2A:E346   8   8   LDA #$06
2A:E348   8   8   STA $03
2A:E34A   8   8   RTS
```

### 2A:E34B

Action six, step six.

```asm
; Source    M   X   Instruction       Interpretation
2A:E34B   8   8   JSL $08C673       ; Advance the already selected script.
2A:E34F   8   8   LDA $0F
2A:E351   8   8   BEQ $2A:E35E      ; Zero retains the first pair.
2A:E353   8   8   LDA #$1E
2A:E355   8   8   JSR $E6BA         ; Any nonzero marker selects $1E.
2A:E358   8   8   STZ $0F           ; Consume the marker so the next step cannot reuse it.
2A:E35A   8   8   LDA #$08
2A:E35C   8   8   STA $03           ; The shot-producing step keeps the new shape.
2A:E35E   8   8   RTS
```

### 2A:E39F

Action eight, first setup.

```asm
; Source    M   X   Instruction       Interpretation
2A:E39F   8   8   REP #$30
2A:E3A1  16  16   LDA $05
2A:E3A3  16  16   CMP #$0E80        ; Use the unsigned boss X threshold $0E80.
2A:E3A6  16  16   SEP #$20
2A:E3A8   8  16   LDA #$40
2A:E3AA   8  16   BCS $2A:E3B3      ; Equality sets bit six.
2A:E3AC   8  16   TRB $11           ; Below it clear bit six and choose negative speed.
2A:E3AE   8  16   LDX #$FC00
2A:E3B1   8  16   BRA $2A:E3B8
```

### 2A:E3B3

Action eight entry, continuing at $E3B8 from either speed selection.

```asm
; Source    M   X   Instruction       Interpretation
2A:E3B3   8  16   TSB $11           ; Set the facing bit and speed $0400.
2A:E3B5   8  16   LDX #$0400
2A:E3B8   8  16   STX $1A           ; Store horizontal speed as a word.
2A:E3BA   8  16   LDX #$0380
2A:E3BD   8  16   STX $1C
2A:E3BF   8  16   SEP #$10          ; Return to byte indices.
2A:E3C1   8   8   STZ $1F
2A:E3C3   8   8   LDA #$1C
2A:E3C5   8   8   STA $1E
2A:E3C7   8   8   LDA #$04
2A:E3C9   8   8   JSL $08C690       ; Select script four.
2A:E3CD   8   8   LDA #$0A
2A:E3CF   8   8   JSR $E6BA         ; Share row $0A with the approach. There is no matching INC +$36 here.
2A:E3D2   8   8   LDA #$02
2A:E3D4   8   8   STA $03
2A:E3D6   8   8   RTS
```

### 2A:E456

Step eight, after the delay from x2-pool-fa37-2f.

```asm
; Source    M   X   Instruction       Interpretation
2A:E456   8   8   DEC $34
2A:E458   8   8   BNE $2A:E49F      ; Post-decrement zero samples player X.
2A:E45A   8   8   REP #$20
2A:E45C  16   8   LDA $09DD
2A:E45F  16   8   STA $05
2A:E461  16   8   LDA #$0D40
2A:E464  16   8   STA $08           ; Move to Y=$0D40.
2A:E466  16   8   STZ $1A
2A:E468  16   8   LDA #$FB80
2A:E46B  16   8   STA $1C
2A:E46D  16   8   SEP #$20
2A:E46F   8   8   LDA #$28
2A:E471   8   8   JSR $E6BA         ; Install the tall body before checking terrain or allocating the child.
2A:E474   8   8   JSR $E623         ; Side correction already uses the narrower terrain radius of eight.
2A:E477   8   8   STZ $1F
2A:E479   8   8   LDA #$40
2A:E47B   8   8   STA $1E           ; Set the low acceleration byte to $40.
```

### 2A:E623

One caller-local adjustment. The second BIT uses direct page, with mode two in +$01.

```asm
; Source    M   X   Instruction       Interpretation
2A:E623   8   8   JSL $08CD5E       ; Sample terrain using the installed row.
2A:E627   8   8   LDA $2B
2A:E629   8   8   BIT #$03          ; Only the two low result bits can enter.
2A:E62B   8   8   BEQ $2A:E643
2A:E62D   8   8   REP #$10
2A:E62F   8  16   LDX #$FFF0        ; Default to minus sixteen.
2A:E632   8  16   BIT $01           ; Test the side result against mode two. Either two or three selects positive correction.
2A:E634   8  16   BEQ $2A:E639
2A:E636   8  16   LDX #$0010        ; Choose plus sixteen.
2A:E639   8  16   REP #$20
2A:E63B  16  16   TXA
2A:E63C  16  16   CLC
2A:E63D  16  16   ADC $05           ; Adjust the X word and leave its fraction intact.
2A:E63F  16  16   STA $05
2A:E641  16  16   SEP #$30          ; Restore both byte widths.
2A:E643   8   8   RTS
```

### 2A:E4BB

Step twelve, after the separate two-arrival gate.

```asm
; Source    M   X   Instruction       Interpretation
2A:E4BB   8   8   JSL $00D919       ; Apply motion with the tall row still selected.
2A:E4BF   8   8   JSL $08CD5E       ; Use its terrain half before reading contact.
2A:E4C3   8   8   LDA $2B
2A:E4C5   8   8   BIT #$04
2A:E4C7   8   8   BEQ $2A:E4DC      ; No floor leaves the row as is even on a side result.
2A:E4C9   8   8   JSL $0481A8       ; Face the player.
2A:E4CD   8   8   LDA #$0B
2A:E4CF   8   8   JSL $08C690       ; Select script $0B.
2A:E4D3   8   8   LDA #$00
2A:E4D5   8   8   JSR $E6BA         ; Restore row zero before the outer contact passes.
2A:E4D8   8   8   LDA #$0E
2A:E4DA   8   8   STA $03           ; Enter step $0E.
2A:E4DC   8   8   RTS
```

### 2A:E4F7

Fan setup.

```asm
; Source    M   X   Instruction       Interpretation
2A:E4F7   8   8   JSL $0481A8       ; Face the player.
2A:E4FB   8   8   LDA #$10
2A:E4FD   8   8   JSL $08C690       ; Select script $10.
2A:E501   8   8   LDA #$00
2A:E503   8   8   JSR $E6BA         ; Use row zero from entry.
2A:E506   8   8   LDA #$02
2A:E508   8   8   STA $03
2A:E50A   8   8   RTS
```

### 2A:E644

Weapon tail. Both player contact paths reach it.

```asm
; Source    M   X   Instruction       Interpretation
2A:E644   8   8   JSL $08D79A       ; Test weapons even when the boss skipped its own player pass.
2A:E648   8   8   BEQ $2A:E65A
2A:E64A   8   8   BMI $2A:E675      ; Negative branches to defeat.
2A:E64C   8   8   LDA #$21
2A:E64E   8   8   JSL $00851E       ; Submit command $21 on a positive result.
2A:E652   8   8   LDA #$3C
2A:E654   8   8   STA $37           ; Start 60, including a decrement in this dispatch.
2A:E656   8   8   LDA #$05
2A:E658   8   8   STA $28           ; Change the damage row only.
2A:E65A   8   8   LDA $37
2A:E65C   8   8   BEQ $2A:E671
2A:E65E   8   8   DEC $37           ; Immediate decrement gives 59 on entry.
2A:E660   8   8   BNE $2A:E666
2A:E662   8   8   LDA #$1B
2A:E664   8   8   STA $28           ; Restore row $1B at expiration.
```

### 2A:E666

Countdown display mask and normal long return path. Byte registers and D on the actor.

```asm
; Source    M   X   Instruction       Interpretation
2A:E666   8   8   LDA $09CC         ; A countdown nonzero before DEC reaches this load even if it just expired.
2A:E669   8   8   LSR A
2A:E66A   8   8   LSR A             ; The second shift places clock bit one into C.
2A:E66B   8   8   BCC $2A:E671      ; If clear, preserve all bits of +$11.
2A:E66D   8   8   LDA #$0E
2A:E66F   8   8   TRB $11           ; Clear mask $0E, preserving the facing bit and all other bits.
2A:E671   8   8   JML $00D859       ; Tail-jump to the narrow camera gate in x2-service-00d834. A zero countdown on entry reaches this directly.
```

### 2A:E675

Negative weapon result bypasses the countdown and admission.

```asm
; Source    M   X   Instruction       Interpretation
2A:E675   8   8   LDA #$21
2A:E677   8   8   JSL $00851E       ; Submit the same command $21 as on the positive result.
2A:E67B   8   8   LDA #$01
2A:E67D   8   8   STA $1F1D         ; Post one to the global control byte.
2A:E680   8   8   STZ $33           ; Clear actor +$33.
2A:E682   8   8   STZ $00C9         ; Clear the five consecutive low WRAM shadows through $00CD.
2A:E685   8   8   STZ $00CA
2A:E688   8   8   STZ $00CB
2A:E68B   8   8   STZ $00CC
2A:E68E   8   8   STZ $00CD
2A:E691   8   8   LDA #$04
2A:E693   8   8   STA $01           ; Select outer offset four.
2A:E695   8   8   STZ $02           ; Clear the two lower-level action bytes.
2A:E697   8   8   STZ $03
2A:E699   8   8   RTL               ; Return by RTL, bypassing the admission marker entirely.
```

### 08:D89B

Overlap reader in x2-service-08d865. This applies separately to both player and weapon candidates.

```asm
; Source    M   X   Instruction       Interpretation
08:D89B   8  16   LDY $0020,X
08:D89E   8  16   LDX $20           ; X receives the selected boss pointer under DBR $06.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD
08:D8A5   8  16   LDA $0002,X       ; Body horizontal half-size at displacement two.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Body vertical half-size at displacement three.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
```

### 08:D8D7

Horizontal body center, D now zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D8D7  16  16   LDA $0000,X
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080        ; Extend the X offset from a signed byte.
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08           ; The high byte of this word contains the saved actor flags.
08:D8E7  16  16   BVC $08:D8ED
08:D8E9  16  16   EOR #$FFFF        ; Bit six negates the signed center.
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C
```

### 08:D925

Vertical body center.

```asm
; Source    M   X   Instruction       Interpretation
08:D925  16  16   LDA $0001,X       ; Use the signed byte at displacement one, with no facing adjustment.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
08:D934  16  16   ADC $0E
```

### 08:CE59

Lateral terrain reader in x2-terrain-slopes, D zero and X the actor address.

```asm
; Source    M   X   Instruction       Interpretation
08:CE59   8  16   LDY $20,X         ; Use the same pointer as the body test.
08:CE5B   8  16   LDA $0005,Y       ; Read the second horizontal center.
08:CE5E   8  16   BIT $11,X
08:CE60   8  16   BVC $08:CE65      ; Apply the actor facing bit independently.
08:CE62   8  16   EOR #$FF
08:CE64   8  16   INC A
08:CE65   8  16   BIT $00           ; Use the sign of the low movement byte.
08:CE67   8  16   BPL $08:CE6F
08:CE69   8  16   SEC
08:CE6A   8  16   SBC $0007,Y       ; Subtract the terrain radius for the negative side.
08:CE6D   8  16   BRA $08:CE73
```

### 08:CE6F

First two terrain samples.

```asm
; Source    M   X   Instruction       Interpretation
08:CE6F   8  16   CLC
08:CE70   8  16   ADC $0007,Y       ; Add the radius on the positive side.
08:CE73   8  16   STA $29,X
08:CE75   8  16   LDA $0006,Y       ; Read the terrain Y center.
08:CE78   8  16   STA $2A,X
08:CE7A   8  16   JSR $CEB5         ; Probe at that center first.
08:CE7D   8  16   BNE $08:CEA5
08:CE7F   8  16   LDY $20,X
08:CE81   8  16   LDA $0006,Y
08:CE84   8  16   SEC
08:CE85   8  16   SBC $0008,Y       ; Then subtract the terrain half-height.
08:CE88   8  16   CLC
08:CE89   8  16   ADC $0009,Y       ; Add the side inset, zero for these five rows.
08:CE8C   8  16   STA $2A,X
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-30.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `docs/parity/native-code/x2/x2-pool-fa37-24.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/bosses/X2.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/NeoSigma.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagContact.cs`
- `tools/parity/test_x2_shared_services.py`
- `tools/parity/test_x2_bank00_high.py`
- `docs/parity/native-code/x2/x2-service-00d834.md`

## Open questions

- The probe tries all 256 selectors, including nonrows. For all five actual rows it checks both facings against a synthetic point at both inclusive body corners, then one pixel beyond X or Y. Separate terrain probes force side misses and stop at the first vertical sample. Row $28 has body radii 16 and 54 but terrain radii 8 and 31.
- With $00CB initially zero, action six spends 31 increments and 16 double decrements before its script wait. The 27th advance of sheet $94 script eight then selects $1E before player contact, 74 further visits after setup. In action eight, side results 0,1,2,3 adjust X by 0,-16,+16,+16 in mode two. The test supplies the contacts. Capture their natural distribution and map corrections separately.
- NeoSigma.cs is empty and XSharp.Bosses.X2 has no matching registration. FlameStagContact provides an example of separating body and terrain but uses one terrain box across shapes. Here both rectangles and the horizontal center depend on the active row. Preserve the suppressor independently. A synthetic +$36=$FF on approach entry wraps to zero and admits the player pass. Successive side collisions can reenter setup without rerunning the action chooser, but that many repeats in play are unconfirmed.
- The fifth byte of each body description is zero. These overlap reads do not assign it a meaning. The last terrain byte is a verified side inset, also zero in every row. The scalar selector accepts arbitrary offsets but the eight direct callers use aligned values only.
- The terminal jump at $2A:E671 (file $156671) reaches the admission service even on the countdown expiry visit. With a nonzero countdown on entry and $09CC bit one set, the code clears bits one through three of +$11 first. Tests fix the weapon flags and intercept the CPU command, then exercise the real admission boundary. A negative result exits through the separate defeat transition with no camera test. The emulator timing and visible blink remain unmeasured.
