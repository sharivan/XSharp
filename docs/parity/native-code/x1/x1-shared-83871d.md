# X1 — Ride Armor air punch direction, walk and jump speeds

X1 USA v1.0, $83:871D at headerless file offset $01871D. The air punch computes horizontal velocity from the held direction without changing the facing byte. Walk and ordinary aerial steering use a separate turn helper. Both opposing inputs favor Left. Compare the fixed walk speed, inherited jump magnitude, early jump release and the order of the falling-speed clamp. This extends the punch producer in x1-pool-f6a5-19.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0E18 | +$02 | 2 | Action offset and entry latch. | `83:80E1`, `83:83A2`, `83:857C` |
| D = $0E18 | +$0A | 1 | Overheat, occupied and recoil flags. | `83:81B6`, `83:8375`, `83:85D4`, `83:85D8` |
| D = $0E18 | +$0F | 1 | Marker. The sign bit ends the punch. | `83:823A`, `83:8396` |
| D = $0E18 | +$1A | 2 | Signed horizontal velocity in 8.8 units. | `83:837B`, `83:8702`, `83:8718`, `83:8730` |
| D = $0E18 | +$1C | 2 | Vertical velocity. Positive moves upward. | `83:827C`, `83:8392`, `83:83AE`, `83:85F7` |
| D = $0E18 | +$1E | 2 | Gravity and horizontal acceleration bytes. | `83:8281`, `83:858B` |
| D = $0E18 | +$2B | 1 | Mask four floor, eight ceiling. | `83:82BF`, `83:836A`, `83:8382`, `83:85AE` |
| D = $0E18 | +$33 | 1 | Facing bit six. STZ selects Left. | `83:86FB`, `83:8710`, `83:873B`, `83:8744` |
| D = $0E18 | +$34 | 2 | Magnitude inherited by both air paths. | `83:81E9`, `83:870E`, `83:8726` |
| D = $0E18 | +$37 | 1 | Held horizontal pair and Jump high bit. | `83:838C`, `83:871D`, `83:8735` |
| D = $0E18 | +$3B | 1 | New Jump and Shot. | `83:81C8`, `83:821B`, `83:829D`, `83:85DC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:8111` | `88 81` | `83` | `83:8188` | `83:80E3` | Action $02. Standing. |
| `83:8113` | `DD 81` | `83` | `83:81DD` | `83:80E3` | Action $04. Walk. |
| `83:8117` | `6F 82` | `83` | `83:826F` | `83:80E3` | Action $08. Jump. |
| `83:8119` | `D9 82` | `83` | `83:82D9` | `83:80E3` | Action $0A. Landing. |
| `83:811B` | `50 83` | `83` | `83:8350` | `83:80E3` | Action $0C. Air punch. |
| `83:8127` | `7C 85` | `83` | `83:857C` | `83:80E3` | Action $18. Fall. |
| `83:81B4` | `F1 86` | `83` | `83:86F1` | `83:81B3` | Losing support takes priority over the ordinary action checks. |
| `83:81BF` | `35 87` | `83` | `83:8735` | `83:81BE` | Turn from held input before checking jump or shot. |
| `83:81C6` | `F1 86` | `83` | `83:86F1` | `83:81C5` | Walk on either direction. |
| `83:81D1` | `F1 86` | `83` | `83:86F1` | `83:81D0` | New jump. |
| `83:81DA` | `F1 86` | `83` | `83:86F1` | `83:81D9` | New shot. |
| `83:81EE` | `EA 86` | `83` | `83:86EA` | `83:81ED` | Rider selector. |
| `83:81F3` | `07 8F 84` | encoded | `84:8F07` | `83:81F2` | Body pose one. |
| `83:81F7` | `DF 86` | `83` | `83:86DF` | `83:81F6` | Exit before checking the floor. |
| `83:81FE` | `F1 86` | `83` | `83:86F1` | `83:81FD` | Commit action. |
| `83:8209` | `F1 86` | `83` | `83:86F1` | `83:8208` | Change to falling. |
| `83:8212` | `35 87` | `83` | `83:8735` | `83:8211` | Turn or return to standing. |
| `83:8219` | `F1 86` | `83` | `83:86F1` | `83:8218` | Losing direction precedes jump or shot. |
| `83:8224` | `F1 86` | `83` | `83:86F1` | `83:8223` | Jump. |
| `83:822D` | `F1 86` | `83` | `83:86F1` | `83:822C` | Punch. |
| `83:8230` | `F6 86` | `83` | `83:86F6` | `83:822F` | Choose fixed signed $0178. |
| `83:8233` | `3E 82 82` | encoded | `82:823E` | `83:8232` | Integrate X only. |
| `83:8237` | `EA 8E 84` | encoded | `84:8EEA` | `83:8236` | Advance pose before reading its low marker bits. |
| `83:8243` | `CD 88 80` | encoded | `80:88CD` | `83:8242` | CPU request. |
| `83:8288` | `18 CD` | `83` | `83:CD18` | `83:8287` | Request the linked effect. |
| `83:828F` | `CD 88 80` | encoded | `80:88CD` | `83:828E` | CPU request. |
| `83:8295` | `EA 86` | `83` | `83:86EA` | `83:8294` | Rider selector. |
| `83:829A` | `07 8F 84` | encoded | `84:8F07` | `83:8299` | Body pose three. |
| `83:82A6` | `F1 86` | `83` | `83:86F1` | `83:82A5` | Select air punch. |
| `83:82A9` | `DF 86` | `83` | `83:86DF` | `83:82A8` | Exit chord. |
| `83:82B0` | `F1 86` | `83` | `83:86F1` | `83:82AF` | Dismount on the chord. |
| `83:82BD` | `07 87` | `83` | `83:8707` | `83:82BC` | Pick the retained magnitude and turn. |
| `83:82D2` | `F1 86` | `83` | `83:86F1` | `83:82D1` | Change to fall without a motion step. |
| `83:82D5` | `74 81 82` | encoded | `82:8174` | `83:82D4` | Subtract gravity first. Initial $0553 becomes $0513. |
| `83:830F` | `DF 86` | `83` | `83:86DF` | `83:830E` | Exit chord. |
| `83:8316` | `F1 86` | `83` | `83:86F1` | `83:8315` | Exit before the marker. |
| `83:831F` | `F1 86` | `83` | `83:86F1` | `83:831E` | Standing on terminal marker. |
| `83:8332` | `F1 86` | `83` | `83:86F1` | `83:8331` | No ground selects falling. |
| `83:833D` | `F1 86` | `83` | `83:86F1` | `83:833C` | Shot before turning. |
| `83:8340` | `35 87` | `83` | `83:8735` | `83:833F` | Turn. |
| `83:8345` | `F6 86` | `83` | `83:86F6` | `83:8344` | Fixed walk speed. |
| `83:8348` | `3E 82 82` | encoded | `82:823E` | `83:8347` | Horizontal movement. |
| `83:834C` | `EA 8E 84` | encoded | `84:8EEA` | `83:834B` | Advance even without motion. |
| `83:8373` | `F1 86` | `83` | `83:86F1` | `83:8372` | Floor contact selects landing before horizontal adjustment. |
| `83:8380` | `1D 87` | `83` | `83:871D` | `83:837F` | Read horizontal input without turning. |
| `83:83B3` | `74 81 82` | encoded | `82:8174` | `83:83B2` | Gravity can lower the stored value to minus $05C0. |
| `83:83B7` | `EA 8E 84` | encoded | `84:8EEA` | `83:83B6` | Advance only on this or the recoil path. |
| `83:8598` | `EA 86` | `83` | `83:86EA` | `83:8597` | Rider selector. |
| `83:859D` | `07 8F 84` | encoded | `84:8F07` | `83:859C` | Body pose three. |
| `83:85A5` | `DF 86` | `83` | `83:86DF` | `83:85A4` | Exit chord. |
| `83:85AC` | `F1 86` | `83` | `83:86F1` | `83:85AB` | Select dismount. |
| `83:85C1` | `3C A3 84` | encoded | `84:A33C` | `83:85C0` | An empty vehicle requests the vertical shake. |
| `83:85C7` | `F1 86` | `83` | `83:86F1` | `83:85C6` | Select the dismount branch for the empty body. |
| `83:85CC` | `F1 86` | `83` | `83:86F1` | `83:85CB` | Select landing. |
| `83:85E5` | `F1 86` | `83` | `83:86F1` | `83:85E4` | Shot requests air punch. |
| `83:85EC` | `07 87` | `83` | `83:8707` | `83:85EB` | Steer after zeroing both bytes. |
| `83:85FA` | `74 81 82` | encoded | `82:8174` | `83:85F9` | Movement helper preserves M16 here. |
| `83:8708` | `35 87` | `83` | `83:8735` | `83:8707` | Test and update facing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:80E1

Fixed vehicle call. D = $0E18, DBR $86, M8/X8 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
83:80E1   8   8   LDX $02
83:80E3   8   8   JSR ($810F,X)     ; Dispatch by even byte offset.
```

### 83:81AB

Standing after the exit test in x1-ride-armor.

```asm
; Source    M   X   Instruction       Interpretation
83:81AB   8   8   LDA $2B
83:81AD   8   8   BIT #$04
83:81AF   8   8   BNE $83:81B6
83:81B1   8   8   LDA #$18
83:81B3   8   8   JMP $86F1         ; Losing support takes priority over the ordinary action checks.
```

### 83:81B6

Standing controls.

```asm
; Source    M   X   Instruction       Interpretation
83:81B6   8   8   LDA $0A
83:81B8   8   8   BMI $83:81DC
83:81BA   8   8   BIT #$02
83:81BC   8   8   BNE $83:81DC      ; Inhibit on overheat or recoil.
83:81BE   8   8   JSR $8735         ; Turn from held input before checking jump or shot.
83:81C1   8   8   BEQ $83:81C8
83:81C3   8   8   LDA #$04
83:81C5   8   8   JMP $86F1         ; Walk on either direction.
```

### 83:81C8

Standing jump.

```asm
; Source    M   X   Instruction       Interpretation
83:81C8   8   8   LDA $3B
83:81CA   8   8   BIT #$80
83:81CC   8   8   BEQ $83:81D3
83:81CE   8   8   LDA #$08
83:81D0   8   8   JMP $86F1         ; New jump.
```

### 83:81D3

Standing punch.

```asm
; Source    M   X   Instruction       Interpretation
83:81D3   8   8   BIT #$40
83:81D5   8   8   BEQ $83:81DC
83:81D7   8   8   LDA #$06
83:81D9   8   8   JMP $86F1         ; New shot.
```

### 83:81DC

Stay still.

```asm
; Source    M   X   Instruction       Interpretation
83:81DC   8   8   RTS               ; No motion or script tick.
```

### 83:81DD

Walking.

```asm
; Source    M   X   Instruction       Interpretation
83:81DD   8   8   LDX $03
83:81DF   8   8   BNE $83:81F6
83:81E1   8   8   INC $03
83:81E3   8   8   LDA #$78
83:81E5   8   8   STA $34
83:81E7   8   8   LDA #$01
83:81E9   8   8   STA $35           ; Magnitude $0178.
83:81EB   8   8   LDA #$01
83:81ED   8   8   JSR $86EA
83:81F0   8   8   LDA #$01
83:81F2   8   8   JSL $848F07       ; Body pose one.
83:81F6   8   8   JSR $86DF         ; Exit before checking the floor.
83:81F9   8   8   BEQ $83:8200
83:81FB   8   8   LDA #$16
83:81FD   8   8   JMP $86F1
```

### 83:8200

Walk floor.

```asm
; Source    M   X   Instruction       Interpretation
83:8200   8   8   LDA $2B
83:8202   8   8   BIT #$04
83:8204   8   8   BNE $83:820B
83:8206   8   8   LDA #$18
83:8208   8   8   JMP $86F1         ; Change to falling.
```

### 83:820B

Walk direction.

```asm
; Source    M   X   Instruction       Interpretation
83:820B   8   8   LDA $0A
83:820D   8   8   BIT #$02
83:820F   8   8   BNE $83:8236      ; During recoil only the script continues.
83:8211   8   8   JSR $8735         ; Turn or return to standing.
83:8214   8   8   BNE $83:821B
83:8216   8   8   LDA #$02
83:8218   8   8   JMP $86F1         ; Losing direction precedes jump or shot.
```

### 83:821B

Walk jump.

```asm
; Source    M   X   Instruction       Interpretation
83:821B   8   8   LDA $3B
83:821D   8   8   BIT #$80
83:821F   8   8   BEQ $83:8226
83:8221   8   8   LDA #$08
83:8223   8   8   JMP $86F1         ; Jump.
```

### 83:8226

Walk shot.

```asm
; Source    M   X   Instruction       Interpretation
83:8226   8   8   BIT #$40
83:8228   8   8   BEQ $83:822F
83:822A   8   8   LDA #$06
83:822C   8   8   JMP $86F1         ; Punch.
```

### 83:822F

Walk step.

```asm
; Source    M   X   Instruction       Interpretation
83:822F   8   8   JSR $86F6         ; Choose fixed signed $0178.
83:8232   8   8   JSL $82823E       ; Integrate X only.
83:8236   8   8   JSL $848EEA       ; Advance pose before reading its low marker bits.
83:823A   8   8   LDA $0F
83:823C   8   8   AND #$03
83:823E   8   8   BEQ $83:8246
83:8240   8   8   ORA #$38          ; Nonzero low pair selects CPU request $39 through $3B.
83:8242   8   8   JSL $8088CD
83:8246   8   8   RTS
```

### 83:826F

Jump.

```asm
; Source    M   X   Instruction       Interpretation
83:826F   8   8   LDX $03
83:8271   8   8   BNE $83:829D
83:8273   8   8   INC $03
83:8275   8   8   REP #$20
83:8277  16   8   STZ $1A
83:8279  16   8   LDA #$0553
83:827C  16   8   STA $1C           ; Start upward at $0553.
83:827E  16   8   LDA #$0040
83:8281  16   8   STA $1E           ; Gravity $40 and horizontal acceleration zero.
83:8283  16   8   SEP #$20
83:8285   8   8   LDA #$0C
83:8287   8   8   JSR $CD18         ; Request the linked effect.
83:828A   8   8   INC $2F
83:828C   8   8   LDA #$38
83:828E   8   8   JSL $8088CD
83:8292   8   8   LDA #$03
83:8294   8   8   JSR $86EA
83:8297   8   8   LDA #$03
83:8299   8   8   JSL $848F07       ; Body pose three.
83:829D   8   8   LDA $3B
83:829F   8   8   BIT #$40
83:82A1   8   8   BEQ $83:82A8      ; Shot edge beats the exit chord.
83:82A3   8   8   LDA #$0C
83:82A5   8   8   JMP $86F1         ; Select air punch.
```

### 83:82A8

Jump exit.

```asm
; Source    M   X   Instruction       Interpretation
83:82A8   8   8   JSR $86DF
83:82AB   8   8   BEQ $83:82B2
83:82AD   8   8   LDA #$16
83:82AF   8   8   JMP $86F1         ; Dismount on the chord.
```

### 83:82B2

Jump continuation.

```asm
; Source    M   X   Instruction       Interpretation
83:82B2   8   8   LDA $0A
83:82B4   8   8   BIT #$02
83:82B6   8   8   BNE $83:82D8      ; Recoil bypasses input and motion.
83:82B8   8   8   STZ $1A           ; Zero both velocity bytes before steering.
83:82BA   8   8   STZ $1B
83:82BC   8   8   JSR $8707         ; Pick the retained magnitude and turn.
83:82BF   8   8   LDA $2B
83:82C1   8   8   BIT #$08
83:82C3   8   8   BNE $83:82CF      ; Ceiling forces fall.
83:82C5   8   8   LDA $1D
83:82C7   8   8   BMI $83:82CF      ; Already descending also forces fall.
83:82C9   8   8   LDA $37
83:82CB   8   8   BIT #$80
83:82CD   8   8   BNE $83:82D4      ; Continue only if Jump is held.
83:82CF   8   8   LDA #$18
83:82D1   8   8   JMP $86F1         ; Change to fall without a motion step.
```

### 83:82D4

Jump motion.

```asm
; Source    M   X   Instruction       Interpretation
83:82D4   8   8   JSL $828174       ; Subtract gravity first. Initial $0553 becomes $0513.
83:82D8   8   8   RTS
```

### 83:830E

Landing after the entry effects in x1-shared-83cd41.

```asm
; Source    M   X   Instruction       Interpretation
83:830E   8   8   JSR $86DF
83:8311   8   8   BEQ $83:8318
83:8313   8   8   LDA #$16
83:8315   8   8   JMP $86F1         ; Exit before the marker.
```

### 83:8318

Landing marker.

```asm
; Source    M   X   Instruction       Interpretation
83:8318   8   8   LDA $0F
83:831A   8   8   BPL $83:8321
83:831C   8   8   LDA #$02
83:831E   8   8   JMP $86F1         ; Standing on terminal marker.
```

### 83:8321

Landing contact.

```asm
; Source    M   X   Instruction       Interpretation
83:8321   8   8   LDA $0A
83:8323   8   8   BMI $83:834B
83:8325   8   8   BIT #$02
83:8327   8   8   BNE $83:834B      ; Recoil and overheat skip to the script tick.
83:8329   8   8   LDA $2B
83:832B   8   8   BIT #$04
83:832D   8   8   BNE $83:8334
83:832F   8   8   LDA #$18
83:8331   8   8   JMP $86F1         ; No ground selects falling.
```

### 83:8334

Landing punch.

```asm
; Source    M   X   Instruction       Interpretation
83:8334   8   8   LDA $3B
83:8336   8   8   BIT #$40
83:8338   8   8   BEQ $83:833F
83:833A   8   8   LDA #$06
83:833C   8   8   JMP $86F1         ; Shot before turning.
```

### 83:833F

Landing step.

```asm
; Source    M   X   Instruction       Interpretation
83:833F   8   8   JSR $8735         ; Turn.
83:8342   8   8   BEQ $83:834B      ; Skip movement if no direction.
83:8344   8   8   JSR $86F6         ; Fixed walk speed.
83:8347   8   8   JSL $82823E
83:834B   8   8   JSL $848EEA       ; Advance even without motion.
83:834F   8   8   RTS
```

### 83:836A

Air punch after initial weapon setup from x1-pool-f6a5-19.

```asm
; Source    M   X   Instruction       Interpretation
83:836A   8   8   LDA $2B
83:836C   8   8   BIT #$04
83:836E   8   8   BEQ $83:8375
83:8370   8   8   LDA #$0A
83:8372   8   8   JMP $86F1         ; Floor contact selects landing before horizontal adjustment.
```

### 83:8375

Air punch with the current pose.

```asm
; Source    M   X   Instruction       Interpretation
83:8375   8   8   LDA $0A
83:8377   8   8   BIT #$02
83:8379   8   8   BNE $83:83B6      ; Recoil goes to the animation tick only.
83:837B   8   8   STZ $1A           ; Clear both bytes first.
83:837D   8   8   STZ $1B
83:837F   8   8   JSR $871D         ; Read horizontal input without turning.
83:8382   8   8   LDA $2B
83:8384   8   8   BIT #$08
83:8386   8   8   BNE $83:8392      ; Ceiling contact zeroes upward-positive velocity even on descent.
83:8388   8   8   LDA $1D
83:838A   8   8   BMI $83:8396      ; Otherwise keep a negative value.
83:838C   8   8   LDA $37
83:838E   8   8   BIT #$80
83:8390   8   8   BNE $83:8396
83:8392   8   8   STZ $1C           ; Releasing Jump with nonnegative velocity stops ascent.
83:8394   8   8   STZ $1D
83:8396   8   8   LDA $0F
83:8398   8   8   BPL $83:83A5      ; A negative marker returns without motion.
83:839A   8   8   LDX #$08
83:839C   8   8   LDA $1D
83:839E   8   8   BPL $83:83A2
83:83A0   8   8   LDX #$18
83:83A2   8   8   STX $02           ; Return to jump for nonnegative speed or fall for negative speed, without clearing +$03.
83:83A4   8   8   RTS
```

### 83:83A5

Nonterminal air punch.

```asm
; Source    M   X   Instruction       Interpretation
83:83A5   8   8   REP #$20
83:83A7  16   8   LDA #$FA80
83:83AA  16   8   CMP $1C
83:83AC  16   8   BMI $83:83B0      ; The sign of $FA80 minus velocity decides whether to keep the old velocity.
83:83AE  16   8   STA $1C           ; Clamp at minus $0580 before the acceleration call for ordinary speeds.
83:83B0  16   8   SEP #$20
83:83B2   8   8   JSL $828174       ; Gravity can lower the stored value to minus $05C0.
83:83B6   8   8   JSL $848EEA       ; Advance only on this or the recoil path.
83:83BA   8   8   RTS
```

### 83:857C

Fall.

```asm
; Source    M   X   Instruction       Interpretation
83:857C   8   8   LDX $03
83:857E   8   8   BNE $83:85A0
83:8580   8   8   INC $03
83:8582   8   8   REP #$20
83:8584  16   8   STZ $1A           ; Reset both speeds on ordinary entry.
83:8586  16   8   STZ $1C
83:8588  16   8   LDA #$0040
83:858B  16   8   STA $1E           ; Gravity $40 and zero horizontal acceleration.
83:858D  16   8   SEP #$20
83:858F   8   8   INC $2F
83:8591   8   8   BIT $0A
83:8593   8   8   BVC $83:859A      ; Rider selector only while occupied.
83:8595   8   8   LDA #$03
83:8597   8   8   JSR $86EA
83:859A   8   8   LDA #$03
83:859C   8   8   JSL $848F07       ; Body pose three.
83:85A0   8   8   BIT $0A
83:85A2   8   8   BVC $83:85AE      ; Only the mounted action can request exit.
83:85A4   8   8   JSR $86DF
83:85A7   8   8   BEQ $83:85AE
83:85A9   8   8   LDA #$16
83:85AB   8   8   JMP $86F1         ; Select dismount.
```

### 83:85AE

Ground contact while falling.

```asm
; Source    M   X   Instruction       Interpretation
83:85AE   8   8   LDA $2B
83:85B0   8   8   BIT #$04
83:85B2   8   8   BEQ $83:85CE
83:85B4   8   8   BIT $0A
83:85B6   8   8   BVS $83:85C9      ; Occupied lands directly.
83:85B8   8   8   STZ $2F
83:85BA   8   8   LDX #$02
83:85BC   8   8   LDY #$01
83:85BE   8   8   LDA #$0A
83:85C0   8   8   JSL $84A33C       ; An empty vehicle requests the vertical shake.
83:85C4   8   8   LDA #$16
83:85C6   8   8   JMP $86F1         ; Select the dismount branch for the empty body.
```

### 83:85C9

Mounted landing.

```asm
; Source    M   X   Instruction       Interpretation
83:85C9   8   8   LDA #$0A
83:85CB   8   8   JMP $86F1         ; Select landing.
```

### 83:85CE

Airborne.

```asm
; Source    M   X   Instruction       Interpretation
83:85CE   8   8   LDA $0A
83:85D0   8   8   BIT #$02
83:85D2   8   8   BNE $83:85FD      ; Recoil bypasses gravity here.
83:85D4   8   8   LDA $0A
83:85D6   8   8   BMI $83:85EE
83:85D8   8   8   BIT $0A
83:85DA   8   8   BVC $83:85EE      ; Empty or overheating skips steering only.
83:85DC   8   8   LDA $3B
83:85DE   8   8   BIT #$40
83:85E0   8   8   BEQ $83:85E7
83:85E2   8   8   LDA #$0C
83:85E4   8   8   JMP $86F1         ; Shot requests air punch.
```

### 83:85E7

Fall motion.

```asm
; Source    M   X   Instruction       Interpretation
83:85E7   8   8   STZ $1A
83:85E9   8   8   STZ $1B
83:85EB   8   8   JSR $8707         ; Steer after zeroing both bytes.
83:85EE   8   8   REP #$20
83:85F0  16   8   LDA #$FA80
83:85F3  16   8   CMP $1C
83:85F5  16   8   BMI $83:85F9      ; Same pre-gravity clamp.
83:85F7  16   8   STA $1C
83:85F9  16   8   JSL $828174       ; Movement helper preserves M16 here.
83:85FD  16   8   SEP #$20          ; Normalize even on the M8 recoil bypass.
83:85FF   8   8   RTS
```

### 83:86F6

Constant walk speed.

```asm
; Source    M   X   Instruction       Interpretation
83:86F6   8   8   REP #$20
83:86F8  16   8   LDA #$0178
83:86FB  16   8   BIT $32           ; V comes from high-byte facing bit six.
83:86FD  16   8   BVS $83:8702
83:86FF  16   8   LDA #$FE88
83:8702  16   8   STA $1A           ; Right plus $0178, left minus $0178.
83:8704  16   8   SEP #$20
83:8706   8   8   RTS
```

### 83:8707

Jump and fall steering.

```asm
; Source    M   X   Instruction       Interpretation
83:8707   8   8   JSR $8735         ; Test and update facing.
83:870A   8   8   BEQ $83:871C      ; Z set leaves the caller's prior zero.
83:870C   8   8   REP #$20
83:870E  16   8   LDA $34           ; The magnitude may be $0400 from a dash.
83:8710  16   8   BIT $32
83:8712  16   8   BVS $83:8718      ; V set keeps the positive word.
83:8714  16   8   EOR #$FFFF
83:8717  16   8   INC A
83:8718  16   8   STA $1A           ; Write signed speed.
83:871A  16   8   SEP #$20
83:871C   8   8   RTS
```

### 83:871D

Air punch speed only.

```asm
; Source    M   X   Instruction       Interpretation
83:871D   8   8   LDA $37
83:871F   8   8   AND #$03          ; Right one and Left two.
83:8721   8   8   BEQ $83:8734      ; No direction returns with Z set, no store and X untouched.
83:8723   8   8   TAX
83:8724   8   8   REP #$20
83:8726  16   8   LDA $34
83:8728  16   8   CPX #$01          ; X holds one, two or three. C set for each.
83:872A  16   8   BEQ $83:8730      ; Only Right alone uses the positive value.
83:872C  16   8   EOR #$FFFF
83:872F  16   8   INC A             ; Negate at word width.
83:8730  16   8   STA $1A           ; Store without changing facing. N and Z reflect CPX for Right, INC for Left.
83:8732  16   8   SEP #$20
83:8734   8   8   RTS               ; M8/X8, D and DBR unchanged.
```

### 83:8735

Shared turn.

```asm
; Source    M   X   Instruction       Interpretation
83:8735   8   8   LDA $37
83:8737   8   8   BIT #$02          ; Test Left first.
83:8739   8   8   BEQ $83:873E
83:873B   8   8   STZ $33           ; STZ keeps Z clear from BIT despite writing zero.
83:873D   8   8   RTS
```

### 83:873E

No Left.

```asm
; Source    M   X   Instruction       Interpretation
83:873E   8   8   BIT #$01
83:8740   8   8   BEQ $83:8746      ; Z set means no turn and no horizontal input.
83:8742   8   8   LDA #$40
83:8744   8   8   STA $33           ; Right sets bit six with Z clear.
83:8746   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-19.md`
- `docs/parity/native-code/x1/x1-shared-83cd41.md`
- `XSharp.Objects.X1/RideArmorControl.cs`
- `XSharp.Objects.X1/RideArmor.cs`
- `XSharp.Tests/RideArmorTests.cs`
- `tools/parity/native_notes/x1-shared-83875b.json`
- `tools/parity/native_notes/x1-shared-838969.json`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression case. Start facing right with $0400 magnitude and both horizontal bits held. The air punch stores minus four without turning, while the ordinary jump turns left. With gravity $40 and incoming downward speed $0580 the fall or nonterminal air punch steps by $05C0. A terminal punch hands off with the old entry marker and no movement.
- RideArmorControl.Step agrees on Left precedence and retains Facing during AirPunch. Its Move applies the $0580 limit after subtracting gravity, and RideArmorTests.JumpReleaseRequestsFallBeforeClearingMotionOnNextUpdate asserts that terminal speed. The isolated native service clamps first. Record whether terrain and the outer update subsequently adjust the value before changing engine physics.
- The movement probes stop before the terrain sweep. Verify subpixel carry, ceiling flags and the final committed velocity across one open shaft and an obstructed jump. The selectors are X1 control metadata. No equivalence to X2 or X3 is assumed.
