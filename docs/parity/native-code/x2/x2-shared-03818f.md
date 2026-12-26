# X2 — Rabbit Ride Armor walking, jump priority and ordinary armor strikes

Entry `$03:818F` at file offset `$01818F` in the unheadered image. The ordinary vehicle call at $03:80E0 uses action offsets 2 through $0C into the bank-three word table at $03:810C. The outer dispatch and $19 weapon constructors are covered by x2-pool-f90d-19. D=$0CC8, DBR=$06, decimal clear, A and indices eight bits. These handlers read the previous contacts before $08:CD5E replaces them. Standing can start a walk before checking a simultaneous jump. Walking without a held direction returns to standing before checking that same edge. An airborne punch keeps the old facing even when steering across it and can return to jump or fall without reinitializing either one.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Rabbit at $0CC8 | $02 | 2 | Action and substate. Air strike completion writes just the low byte. | `03:83B0`, `03:818F`, `03:81EB`, `03:8285`, `03:82ED` |
| Rabbit at $0CC8 | $0F | 1 | Script marker with completion sign and walking command codes. | `03:8251`, `03:8277`, `03:832A`, `03:83A4` |
| Rabbit at $0CC8 | $10 | 1 | Bit one suppresses selected movement and completion paths. | `03:81C6`, `03:8222`, `03:82C6`, `03:8333`, `03:8383` |
| Rabbit at $0CC8 | $1A | 6 | Horizontal and upward velocity words, gravity and horizontal acceleration. | `03:828D`, `03:8292`, `03:8297`, `03:82D9`, `03:83A0`, `03:83B8`, `03:8849`, `03:8877` |
| Rabbit at $0CC8 | $2B | 1 | Support and ceiling flags from the preceding terrain pass. | `03:81BB`, `03:8217`, `03:82D3`, `03:831E`, `03:8339`, `03:8378`, `03:8390` |
| Rabbit at $0CC8 | $2F | 1 | Airborne latch incremented on jump and cleared on landing. | `03:82A0`, `03:82F3` |
| Rabbit at $0CC8 | $33 | 1 | Facing read via word BIT at +$32. | `03:8842` |
| Rabbit at $0CC8 | $34 | 2 | Walk or dash speed magnitude. | `03:8197`, `03:819B`, `03:81F3`, `03:81F7`, `03:82F7`, `03:82FB`, `03:886D` |
| Rabbit at $0CC8 | $37 | 1 | Held high byte with B and horizontal directions. | `03:82DD`, `03:839A`, `03:8864` |
| Rabbit at $0CC8 | $3B | 1 | Pressed high byte. | `03:81D6`, `03:8232`, `03:82B1`, `03:8344` |
| Rabbit at $0CC8 | $49 | 1 | Charge selector. Value four diverts standing or walking. | `03:81A6`, `03:8202` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:81A0` | `2D 88` | `03` | `03:882D` | `03:819F` | Set rider pose zero. |
| `03:81A3` | `90 C6 08` | encoded | `08:C690` | `03:81A2` | Start the matching armor script. |
| `03:81AF` | `38 88` | `03` | `03:8838` | `03:81AE` | Select action $1A with substate zero. |
| `03:81B2` | `22 88` | `03` | `03:8822` | `03:81B1` | Check held Up and newly pressed B. |
| `03:81B9` | `38 88` | `03` | `03:8838` | `03:81B8` | Enter action $16. |
| `03:81C4` | `38 88` | `03` | `03:8838` | `03:81C3` | Unsupported armor selects fall. |
| `03:81CD` | `7C 88` | `03` | `03:887C` | `03:81CC` | Refresh facing from the held horizontal directions. |
| `03:81D4` | `38 88` | `03` | `03:8838` | `03:81D3` | Select walk before either button edge. |
| `03:81DF` | `38 88` | `03` | `03:8838` | `03:81DE` | Enter jump. |
| `03:81E8` | `38 88` | `03` | `03:8838` | `03:81E7` | Enter the ground strike. |
| `03:81FC` | `2D 88` | `03` | `03:882D` | `03:81FB` | Request rider pose one. |
| `03:81FF` | `90 C6 08` | encoded | `08:C690` | `03:81FE` | Start script one. |
| `03:820B` | `38 88` | `03` | `03:8838` | `03:820A` | A completed charge selects action $1A before exit. |
| `03:820E` | `22 88` | `03` | `03:8822` | `03:820D` | Test the common chord. |
| `03:8215` | `38 88` | `03` | `03:8838` | `03:8214` | Select exit. |
| `03:8220` | `38 88` | `03` | `03:8838` | `03:821F` | Select fall before checking movement. |
| `03:8229` | `7C 88` | `03` | `03:887C` | `03:8228` | Test directions and refresh facing. |
| `03:8230` | `38 88` | `03` | `03:8838` | `03:822F` | Released direction selects standing immediately. |
| `03:823B` | `38 88` | `03` | `03:8838` | `03:823A` | Change to jump. |
| `03:8244` | `38 88` | `03` | `03:8838` | `03:8243` | Change to ground punch. |
| `03:8247` | `3D 88` | `03` | `03:883D` | `03:8246` | Prepare signed $0178 speed. |
| `03:824A` | `E3 D9 00` | encoded | `00:D9E3` | `03:8249` | Apply horizontal displacement. |
| `03:824E` | `73 C6 08` | encoded | `08:C673` | `03:824D` | Advance the animation even on the hurt bypass. |
| `03:825B` | `49 85 00` | encoded | `00:8549` | `03:825A` | Send the CPU command. |
| `03:827E` | `38 88` | `03` | `03:8838` | `03:827D` | Select standing and clear the substate. |
| `03:8281` | `73 C6 08` | encoded | `08:C673` | `03:8280` | Only the source script advances here. |
| `03:829E` | `D1 8B` | `03` | `03:8BD1` | `03:829D` | Try the shared argument $12 effect. |
| `03:82A5` | `49 85 00` | encoded | `00:8549` | `03:82A4` | Queue command $31. |
| `03:82AB` | `2D 88` | `03` | `03:882D` | `03:82AA` | Request rider pose three. |
| `03:82AE` | `90 C6 08` | encoded | `08:C690` | `03:82AD` | Start the matching source pose. |
| `03:82BA` | `38 88` | `03` | `03:8838` | `03:82B9` | A new attack changes to air punch before the exit chord. |
| `03:82BD` | `22 88` | `03` | `03:8822` | `03:82BC` | Check held Up plus new B. |
| `03:82C4` | `38 88` | `03` | `03:8838` | `03:82C3` | Select exit. |
| `03:82D1` | `4E 88` | `03` | `03:884E` | `03:82D0` | Steer with facing changes and the current speed magnitude. |
| `03:82E6` | `38 88` | `03` | `03:8838` | `03:82E5` | Select fall and reset substate. The next visit initializes its hover budget. |
| `03:82E9` | `19 D9 00` | encoded | `00:D919` | `03:82E8` | Integrate after subtracting gravity. |
| `03:8304` | `B2 DF 08` | encoded | `08:DFB2` | `03:8303` | Camera request with A=10, X=2, Y=1. |
| `03:8308` | `FF 8B` | `03` | `03:8BFF` | `03:8307` | Try the type-one child before the separate dust path. |
| `03:8310` | `49 85 00` | encoded | `00:8549` | `03:830F` | Send command $32. |
| `03:8316` | `2D 88` | `03` | `03:882D` | `03:8315` | Supply rider pose four. |
| `03:8319` | `90 C6 08` | encoded | `08:C690` | `03:8318` | Start the matching landing animation. |
| `03:8321` | `22 88` | `03` | `03:8822` | `03:8320` | Test the common chord even on entry. |
| `03:8328` | `38 88` | `03` | `03:8838` | `03:8327` | Select exit. |
| `03:8331` | `38 88` | `03` | `03:8838` | `03:8330` | Select standing. |
| `03:8342` | `38 88` | `03` | `03:8838` | `03:8341` | Select fall. |
| `03:834D` | `38 88` | `03` | `03:8838` | `03:834C` | Select ground punch. |
| `03:8350` | `7C 88` | `03` | `03:887C` | `03:834F` | Determine current facing from Left or Right. |
| `03:8355` | `3D 88` | `03` | `03:883D` | `03:8354` | Prepare ordinary signed walk velocity. |
| `03:8358` | `E3 D9 00` | encoded | `00:D9E3` | `03:8357` | Integrate X only. |
| `03:835C` | `73 C6 08` | encoded | `08:C673` | `03:835B` | Advance the landing script. |
| `03:8381` | `38 88` | `03` | `03:8838` | `03:8380` | Select landing, clearing the substate. |
| `03:838E` | `64 88` | `03` | `03:8864` | `03:838D` | Steer from held bits without touching facing. |
| `03:83C1` | `19 D9 00` | encoded | `00:D919` | `03:83C0` | Apply the signed motion. |
| `03:83C5` | `73 C6 08` | encoded | `08:C673` | `03:83C4` | Advance the script. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:818F

Standing setup and charge priority.

```asm
; Source    M   X   Instruction       Interpretation
03:818F   8   8   LDX $03
03:8191   8   8   BNE $03:81A6      ; Use the first visit to seed the speed and both animations.
03:8193   8   8   INC $03
03:8195   8   8   LDA #$78
03:8197   8   8   STA $34           ; The low and high stores form $0178.
03:8199   8   8   LDA #$01
03:819B   8   8   STA $35
03:819D   8   8   LDA #$00
03:819F   8   8   JSR $882D         ; Set rider pose zero.
03:81A2   8   8   JSL $08C690       ; Start the matching armor script.
03:81A6   8   8   LDA $49
03:81A8   8   8   CMP #$04
03:81AA   8   8   BNE $03:81B1      ; Charge state four wins over the exit chord.
03:81AC   8   8   LDA #$1A
03:81AE   8   8   JMP $8838         ; Select action $1A with substate zero.
```

### 03:81B1

Standing exit chord.

```asm
; Source    M   X   Instruction       Interpretation
03:81B1   8   8   JSR $8822         ; Check held Up and newly pressed B.
03:81B4   8   8   BEQ $03:81BB
03:81B6   8   8   LDA #$16
03:81B8   8   8   JMP $8838         ; Enter action $16.
```

### 03:81BB

Standing support gate.

```asm
; Source    M   X   Instruction       Interpretation
03:81BB   8   8   LDA $2B
03:81BD   8   8   BIT #$04
03:81BF   8   8   BNE $03:81C6      ; Prior ground bit two permits input.
03:81C1   8   8   LDA #$18
03:81C3   8   8   JMP $8838         ; Unsupported armor selects fall.
```

### 03:81C6

Standing walk priority.

```asm
; Source    M   X   Instruction       Interpretation
03:81C6   8   8   LDA $10
03:81C8   8   8   BIT #$02
03:81CA   8   8   BNE $03:81EA      ; Hurt suppresses input below the support check.
03:81CC   8   8   JSR $887C         ; Refresh facing from the held horizontal directions.
03:81CF   8   8   BEQ $03:81D6
03:81D1   8   8   LDA #$04
03:81D3   8   8   JMP $8838         ; Select walk before either button edge.
```

### 03:81D6

Standing jump edge.

```asm
; Source    M   X   Instruction       Interpretation
03:81D6   8   8   LDA $3B
03:81D8   8   8   BIT #$80
03:81DA   8   8   BEQ $03:81E1      ; The new B edge wins over the attack edge.
03:81DC   8   8   LDA #$08
03:81DE   8   8   JMP $8838         ; Enter jump.
```

### 03:81E1

Standing attack edge.

```asm
; Source    M   X   Instruction       Interpretation
03:81E1   8   8   BIT #$40
03:81E3   8   8   BEQ $03:81EA      ; No attack leaves standing active.
03:81E5   8   8   LDA #$06
03:81E7   8   8   JMP $8838         ; Enter the ground strike.
```

### 03:81EA

Standing return.

```asm
; Source    M   X   Instruction       Interpretation
03:81EA   8   8   RTS               ; Return without script advance.
```

### 03:81EB

Walking setup and charge priority.

```asm
; Source    M   X   Instruction       Interpretation
03:81EB   8   8   LDX $03
03:81ED   8   8   BNE $03:8202      ; Skip setup after the initial visit.
03:81EF   8   8   INC $03
03:81F1   8   8   LDA #$78
03:81F3   8   8   STA $34           ; Restore speed magnitude $0178.
03:81F5   8   8   LDA #$01
03:81F7   8   8   STA $35
03:81F9   8   8   LDA #$01
03:81FB   8   8   JSR $882D         ; Request rider pose one.
03:81FE   8   8   JSL $08C690       ; Start script one.
03:8202   8   8   LDA $49
03:8204   8   8   CMP #$04
03:8206   8   8   BNE $03:820D
03:8208   8   8   LDA #$1A
03:820A   8   8   JMP $8838         ; A completed charge selects action $1A before exit.
```

### 03:820D

Walking exit chord.

```asm
; Source    M   X   Instruction       Interpretation
03:820D   8   8   JSR $8822         ; Test the common chord.
03:8210   8   8   BEQ $03:8217
03:8212   8   8   LDA #$16
03:8214   8   8   JMP $8838         ; Select exit.
```

### 03:8217

Walking support gate.

```asm
; Source    M   X   Instruction       Interpretation
03:8217   8   8   LDA $2B
03:8219   8   8   BIT #$04
03:821B   8   8   BNE $03:8222      ; Prior ground contact allows continuation.
03:821D   8   8   LDA #$18
03:821F   8   8   JMP $8838         ; Select fall before checking movement.
```

### 03:8222

Direction before new walking edges.

```asm
; Source    M   X   Instruction       Interpretation
03:8222   8   8   LDA $10
03:8224   8   8   BIT #$02
03:8226   8   8   BNE $03:824D      ; Hurt permits animation but inhibits motion.
03:8228   8   8   JSR $887C         ; Test directions and refresh facing.
03:822B   8   8   BNE $03:8232
03:822D   8   8   LDA #$02
03:822F   8   8   JMP $8838         ; Released direction selects standing immediately.
```

### 03:8232

Walking jump.

```asm
; Source    M   X   Instruction       Interpretation
03:8232   8   8   LDA $3B
03:8234   8   8   BIT #$80
03:8236   8   8   BEQ $03:823D      ; Test new B first.
03:8238   8   8   LDA #$08
03:823A   8   8   JMP $8838         ; Change to jump.
```

### 03:823D

Walking punch.

```asm
; Source    M   X   Instruction       Interpretation
03:823D   8   8   BIT #$40
03:823F   8   8   BEQ $03:8246      ; Test the new attack edge.
03:8241   8   8   LDA #$06
03:8243   8   8   JMP $8838         ; Change to ground punch.
```

### 03:8246

Horizontal step and script markers.

```asm
; Source    M   X   Instruction       Interpretation
03:8246   8   8   JSR $883D         ; Prepare signed $0178 speed.
03:8249   8   8   JSL $00D9E3       ; Apply horizontal displacement.
03:824D   8   8   JSL $08C673       ; Advance the animation even on the hurt bypass.
03:8251   8   8   LDA $0F
03:8253   8   8   AND #$03          ; Keep the two low marker bits.
03:8255   8   8   BEQ $03:825E
03:8257   8   8   CLC
03:8258   8   8   ADC #$31          ; Add $31 to a nonzero code. The observed walk cycle uses one and two.
03:825A   8   8   JSL $008549       ; Send the CPU command.
03:825E   8   8   RTS
```

### 03:8277

Return from the ground weapon constructor.

```asm
; Source    M   X   Instruction       Interpretation
03:8277   8   8   LDA $0F
03:8279   8   8   BPL $03:8280      ; Negative marker ends the strike.
03:827B   8   8   LDA #$02
03:827D   8   8   JMP $8838         ; Select standing and clear the substate.
```

### 03:8280

Continue ground punch.

```asm
; Source    M   X   Instruction       Interpretation
03:8280   8   8   JSL $08C673       ; Only the source script advances here.
03:8284   8   8   RTS
```

### 03:8285

Jump setup and first priority air attack.

```asm
; Source    M   X   Instruction       Interpretation
03:8285   8   8   LDX $03
03:8287   8   8   BNE $03:82B1      ; Existing jump substate retains prior motion.
03:8289   8   8   INC $03
03:828B   8   8   REP #$20
03:828D  16   8   STZ $1A
03:828F  16   8   LDA #$0553
03:8292  16   8   STA $1C           ; Begin with upward $0553, zero horizontal velocity and gravity $40.
03:8294  16   8   LDA #$0040
03:8297  16   8   STA $1E
03:8299  16   8   SEP #$20
03:829B   8   8   LDA #$12
03:829D   8   8   JSR $8BD1         ; Try the shared argument $12 effect.
03:82A0   8   8   INC $2F           ; Increment the airborne latch.
03:82A2   8   8   LDA #$31
03:82A4   8   8   JSL $008549       ; Queue command $31.
03:82A8   8   8   LDA #$03
03:82AA   8   8   JSR $882D         ; Request rider pose three.
03:82AD   8   8   JSL $08C690       ; Start the matching source pose.
03:82B1   8   8   LDA $3B
03:82B3   8   8   BIT #$40
03:82B5   8   8   BEQ $03:82BC
03:82B7   8   8   LDA #$0C
03:82B9   8   8   JMP $8838         ; A new attack changes to air punch before the exit chord.
```

### 03:82BC

Jump exit chord.

```asm
; Source    M   X   Instruction       Interpretation
03:82BC   8   8   JSR $8822         ; Check held Up plus new B.
03:82BF   8   8   BEQ $03:82C6
03:82C1   8   8   LDA #$16
03:82C3   8   8   JMP $8838         ; Select exit.
```

### 03:82C6

Jump continuation.

```asm
; Source    M   X   Instruction       Interpretation
03:82C6   8   8   LDA $10
03:82C8   8   8   BIT #$02
03:82CA   8   8   BNE $03:82EC      ; A hurt armor defers movement to the knockback callback.
03:82CC   8   8   STZ $1A           ; Clear X velocity before steering.
03:82CE   8   8   STZ $1B
03:82D0   8   8   JSR $884E         ; Steer with facing changes and the current speed magnitude.
03:82D3   8   8   LDA $2B
03:82D5   8   8   BIT #$08
03:82D7   8   8   BNE $03:82E3      ; Ceiling contact forces a fall.
03:82D9   8   8   LDA $1D
03:82DB   8   8   BMI $03:82E3      ; Already descending also selects fall.
03:82DD   8   8   LDA $37
03:82DF   8   8   BIT #$80
03:82E1   8   8   BNE $03:82E8      ; Otherwise B must remain held.
03:82E3   8   8   LDA #$18
03:82E5   8   8   JMP $8838         ; Select fall and reset substate. The next visit initializes its hover budget.
```

### 03:82E8

Jump displacement.

```asm
; Source    M   X   Instruction       Interpretation
03:82E8   8   8   JSL $00D919       ; Integrate after subtracting gravity.
03:82EC   8   8   RTS
```

### 03:82ED

Landing setup before the existing $03:830A dust call.

```asm
; Source    M   X   Instruction       Interpretation
03:82ED   8   8   LDX $03
03:82EF   8   8   BNE $03:8320      ; After initialization go straight to the chord.
03:82F1   8   8   INC $03
03:82F3   8   8   STZ $2F           ; Reset the airborne latch.
03:82F5   8   8   LDA #$78
03:82F7   8   8   STA $34           ; Reset speed to $0178.
03:82F9   8   8   LDA #$01
03:82FB   8   8   STA $35
03:82FD   8   8   LDX #$02
03:82FF   8   8   LDY #$01
03:8301   8   8   LDA #$0A
03:8303   8   8   JSL $08DFB2       ; Camera request with A=10, X=2, Y=1.
03:8307   8   8   JSR $8BFF         ; Try the type-one child before the separate dust path.
```

### 03:830D

Landing setup after dust, then exit chord.

```asm
; Source    M   X   Instruction       Interpretation
03:830D   8   8   LDA #$32
03:830F   8   8   JSL $008549       ; Send command $32.
03:8313   8   8   LDA #$04
03:8315   8   8   JSR $882D         ; Supply rider pose four.
03:8318   8   8   JSL $08C690       ; Start the matching landing animation.
03:831C   8   8   LDA #$04
03:831E   8   8   TSB $2B           ; Force the support bit on the opening visit.
03:8320   8   8   JSR $8822         ; Test the common chord even on entry.
03:8323   8   8   BEQ $03:832A
03:8325   8   8   LDA #$16
03:8327   8   8   JMP $8838         ; Select exit.
```

### 03:832A

Landing script completion.

```asm
; Source    M   X   Instruction       Interpretation
03:832A   8   8   LDA $0F
03:832C   8   8   BPL $03:8333      ; Completion precedes the hurt check.
03:832E   8   8   LDA #$02
03:8330   8   8   JMP $8838         ; Select standing.
```

### 03:8333

Landing support.

```asm
; Source    M   X   Instruction       Interpretation
03:8333   8   8   LDA $10
03:8335   8   8   BIT #$02
03:8337   8   8   BNE $03:835B      ; Hurt skips the input paths but keeps script advance.
03:8339   8   8   LDA $2B
03:833B   8   8   BIT #$04
03:833D   8   8   BNE $03:8344      ; Support allows an attack or horizontal motion.
03:833F   8   8   LDA #$18
03:8341   8   8   JMP $8838         ; Select fall.
```

### 03:8344

Landing attack.

```asm
; Source    M   X   Instruction       Interpretation
03:8344   8   8   LDA $3B
03:8346   8   8   BIT #$40
03:8348   8   8   BEQ $03:834F      ; A new attack wins over horizontal steering.
03:834A   8   8   LDA #$06
03:834C   8   8   JMP $8838         ; Select ground punch.
```

### 03:834F

Landing steering.

```asm
; Source    M   X   Instruction       Interpretation
03:834F   8   8   JSR $887C         ; Determine current facing from Left or Right.
03:8352   8   8   BEQ $03:835B
03:8354   8   8   JSR $883D         ; Prepare ordinary signed walk velocity.
03:8357   8   8   JSL $00D9E3       ; Integrate X only.
03:835B   8   8   JSL $08C673       ; Advance the landing script.
03:835F   8   8   RTS
```

### 03:8378

After the existing $19 request in air.

```asm
; Source    M   X   Instruction       Interpretation
03:8378   8   8   LDA $2B
03:837A   8   8   BIT #$04
03:837C   8   8   BEQ $03:8383      ; Lack of support permits the air callback.
03:837E   8   8   LDA #$0A
03:8380   8   8   JMP $8838         ; Select landing, clearing the substate.
```

### 03:8383

Air punch steering and completion.

```asm
; Source    M   X   Instruction       Interpretation
03:8383   8   8   LDA $10
03:8385   8   8   BIT #$02
03:8387   8   8   BNE $03:83C4      ; Hurt bypasses movement and completion testing.
03:8389   8   8   STZ $1A           ; Clear horizontal velocity.
03:838B   8   8   STZ $1B
03:838D   8   8   JSR $8864         ; Steer from held bits without touching facing.
03:8390   8   8   LDA $2B
03:8392   8   8   BIT #$08
03:8394   8   8   BNE $03:83A0      ; Ceiling contact cancels vertical velocity.
03:8396   8   8   LDA $1D
03:8398   8   8   BMI $03:83A4      ; Existing descent survives B release.
03:839A   8   8   LDA $37
03:839C   8   8   BIT #$80
03:839E   8   8   BNE $03:83A4      ; Holding B preserves upward motion too.
03:83A0   8   8   STZ $1C           ; Otherwise cancel ascent.
03:83A2   8   8   STZ $1D
03:83A4   8   8   LDA $0F
03:83A6   8   8   BPL $03:83B3      ; Nonnegative marker continues the strike.
03:83A8   8   8   LDX #$08
03:83AA   8   8   LDA $1D
03:83AC   8   8   BPL $03:83B0      ; A nonnegative Y speed selects jump, a negative one selects fall.
03:83AE   8   8   LDX #$18
03:83B0   8   8   STX $02           ; Write only the action. Retain the live substate on either path.
03:83B2   8   8   RTS
```

### 03:83B3

Air punch movement and script.

```asm
; Source    M   X   Instruction       Interpretation
03:83B3   8   8   REP #$20
03:83B5  16   8   LDA #$FA80
03:83B8  16   8   CMP $1C
03:83BA  16   8   BMI $03:83BE      ; Use N on $FA80 minus the vertical word.
03:83BC  16   8   STA $1C           ; Limit descent before subtracting gravity.
03:83BE  16   8   SEP #$20
03:83C0   8   8   JSL $00D919       ; Apply the signed motion.
03:83C4   8   8   JSL $08C673       ; Advance the script.
03:83C8   8   8   RTS
```

### 03:883D

Signed ordinary walk speed.

```asm
; Source    M   X   Instruction       Interpretation
03:883D   8   8   REP #$20
03:883F  16   8   LDA #$0178
03:8842  16   8   BIT $32           ; Word BIT exposes facing through V.
03:8844  16   8   BVS $03:8849
03:8846  16   8   LDA #$FE88        ; Facing zero uses −$0178.
03:8849  16   8   STA $1A           ; Install the selected horizontal velocity.
03:884B  16   8   SEP #$20
03:884D   8   8   RTS
```

### 03:8864

Air attack steering without a facing store.

```asm
; Source    M   X   Instruction       Interpretation
03:8864   8   8   LDA $37
03:8866   8   8   AND #$03
03:8868   8   8   BEQ $03:887B      ; No held direction leaves the cleared X word.
03:886A   8   8   TAX
03:886B   8   8   REP #$20
03:886D  16   8   LDA $34           ; Read the live speed, which may still reflect a dash.
03:886F  16   8   CPX #$01
03:8871  16   8   BEQ $03:8877      ; Only Right alone keeps the positive sign.
03:8873  16   8   EOR #$FFFF        ; Left or both directions negate the magnitude.
03:8876  16   8   INC A
03:8877  16   8   STA $1A           ; Store horizontal velocity alone.
03:8879  16   8   SEP #$20
03:887B   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f90d-19.md`
- `docs/parity/native-code/x2/x2-pool-f653-09.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp/Engine/Entities/IPlayerVehicle.cs`
- `XSharp.Objects.X1/RideArmorControl.cs`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x1/x1-shared-83871d.md`
- `tools/parity/test_x2_bank03_rabbit_attacks.py`

## Open questions

- Initialize from the stage 6 Rabbit placement, board and consume player command $AC. With B first pressed at local visit zero and held, a jump begins on visit one with velocity $0513 after gravity. On 23 the sign change has selected fall at Y=814. On 24 the first hover update gives Y=813 and velocity $00C0. The ceiling sets contact bit three at visit 60 and the landing action is selected on 92 at Y=868. This probe advances the singleton with mapped terrain and a stationary camera.
- If an attack edge instead arrives on visit two and B is released on three, the first airborne punch update clears ascent and integrates to $FFC0, queues weapon $19 and reaches Y=863. Landing is selected on ten, initialized on eleven and completed on 25. Pending children are observed before their own pools run. Tests with all nine weapon slots occupied keep the animation and write $1F1E=2 instead of the success value $1A.
- X1 $83:871D also steers its air punch without changing facing. X2 RideroidG describes the opposing pilot and its own fists. Its ArmorOnly mode has no player callback for this action graph. The movement and command traces do not establish attack damage to any specific target.
