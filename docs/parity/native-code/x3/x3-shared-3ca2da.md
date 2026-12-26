# X3 — Hell Crusher waits on shared drill signals across a seven-step vertical attack

$3C:A2DA (headerless file offset $1E22DA). D addresses the body, DBR=$06 supplies the low WRAM mirror and script tables. M and X are eight at all local call boundaries. Action 8 indexes a second table by +$35. The body, arm, tracks and two projectile slots reuse $7F:CD91. With the ordinary projectile sweep first, the body consumes ceiling signal 2 before its attached tracks overwrite it. Failed projectile allocation and failed link allocation take different paths.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body | +$03 | 1 | Current action. 4 rush, 6 horizontal, 8 vertical, $0A retreat. | `3C:A1FF`, `3C:A7C5`, `3C:A7DE`, `3C:A7F4`, `3C:A3C2` |
| Body | +$35 | 1 | Seven even substep offsets. | `3C:A2DA`, `3C:A305`, `3C:A325`, `3C:A34C`, `3C:A36B`, `3C:A392`, `3C:A3B1`, `3C:A3C4` |
| Body | +$0F | 1 | Launch and folding script markers. | `3C:A2EE`, `3C:A3B4` |
| Body | +$1C | 2 | Signed upward velocity. | `3C:A31F`, `3C:A35F`, `3C:A365` |
| Low WRAM | $1E60 | 2 | Logical top used to clamp Y at 80 and 144 pixels into the room. | `3C:A331`, `3C:A339`, `3C:A377`, `3C:A37F` |
| WRAM | $7F:CD91 | 1 | Signal 2 starts the lift, 3 starts children, 5 releases the hold and 4 starts folding. | `3C:A312`, `3C:A346`, `3C:A355`, `3C:A39B` |
| WRAM | $7F:CDA0 | 2 | The first two vertical link commands. Absolute threshold $0562 is independent of camera top. | `3C:A949`, `3C:A94D`, `3C:A961`, `3C:A965` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:A248` | `DA A2` | `3C` | `3C:A2DA` | `3C:A201` | Action 8. |
| `3C:A24A` | `CB A3` | `3C` | `3C:A3CB` | `3C:A201` | Action $0A. |
| `3C:A2E0` | `EE A2` | `3C` | `3C:A2EE` | `3C:A2DC` | Raise and launch. |
| `3C:A2E2` | `12 A3` | `3C` | `3C:A312` | `3C:A2DC` | Wait for signal 2. |
| `3C:A2E4` | `28 A3` | `3C` | `3C:A328` | `3C:A2DC` | Lift. |
| `3C:A2E6` | `55 A3` | `3C` | `3C:A355` | `3C:A2DC` | Wait for signal 5. |
| `3C:A2E8` | `6E A3` | `3C` | `3C:A36E` | `3C:A2DC` | Lower. |
| `3C:A2EA` | `9B A3` | `3C` | `3C:A39B` | `3C:A2DC` | Wait for signal 4. |
| `3C:A2EC` | `B4 A3` | `3C` | `3C:A3B4` | `3C:A2DC` | Fold. |
| `3C:A78E` | `B8 DA 02` | encoded | `02:DAB8` | `3C:A78D` | Vertical range check. |
| `3C:A796` | `99 DA 02` | encoded | `02:DA99` | `3C:A795` | Horizontal range check. |
| `3C:A2FF` | `E1 A8` | `3C` | `3C:A8E1` | `3C:A2FE` | Projectile allocator and initializer. |
| `3C:A30E` | `4A B9 04` | encoded | `04:B94A` | `3C:A30D` | Script advance. |
| `3C:A329` | `12 D8 02` | encoded | `02:D812` | `3C:A328` | Lift motion. |
| `3C:A352` | `3A A9` | `3C` | `3C:A93A` | `3C:A351` | Rising commands. |
| `3C:A36F` | `12 D8 02` | encoded | `02:D812` | `3C:A36E` | Downward motion. |
| `3C:A398` | `52 A9` | `3C` | `3C:A952` | `3C:A397` | Lowering commands. |
| `3C:A3D0` | `21 A7` | `3C` | `3C:A721` | `3C:A3CF` | Right clamp. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:A1FF

Main action table.

```asm
; Source    M   X   Instruction       Interpretation
3C:A1FF   8   8   LDX $03           ; The owner tests +$03 before the secondary vertical step.
3C:A201   8   8   JSR ($A240,X)
```

### 3C:A780

Attack priority.

```asm
; Source    M   X   Instruction       Interpretation
3C:A780   8   8   REP #$20
3C:A782  16   8   LDA $05
3C:A784  16   8   CMP $09DD
3C:A787  16   8   SEP #$20
3C:A789   8   8   BMI $3C:A7E3      ; Negative body X minus player X selects retreat. This is a sign test without overflow correction.
3C:A78B   8   8   LDY #$36
3C:A78D   8   8   JSL $02DAB8
3C:A791   8   8   BCS $3C:A7CA      ; Carry set for Y outside [-54,54) selects vertical.
3C:A793   8   8   LDY #$60
3C:A795   8   8   JSL $02DA99
3C:A799   8   8   BCC $3C:A79D      ; Inside [-96,96) and on the left or equal selects the side drill.
3C:A79B   8   8   BRA $3C:A7B4
```

### 3C:A7B4

Far left.

```asm
; Source    M   X   Instruction       Interpretation
3C:A7B4   8   8   REP #$20          ; Set speed to -640 subpixels and choose the forward rush.
3C:A7B6  16   8   LDA #$FD80
3C:A7B9  16   8   STA $1A
3C:A7BB  16   8   SEP #$20
3C:A7BD   8   8   LDA #$04
3C:A7BF   8   8   JSL $04B967
3C:A7C3   8   8   LDA #$04
3C:A7C5   8   8   STA $03
3C:A7C7   8   8   STZ $35
3C:A7C9   8   8   RTS
```

### 3C:A7CA

Vertical choice.

```asm
; Source    M   X   Instruction       Interpretation
3C:A7CA   8   8   REP #$20
3C:A7CC  16   8   STZ $1A
3C:A7CE  16   8   SEP #$20
3C:A7D0   8   8   LDA #$01
3C:A7D2   8   8   JSL $04B967       ; Install script 1.
3C:A7D6   8   8   LDA #$30
3C:A7D8   8   8   JSL $01802B
3C:A7DC   8   8   LDA #$08
3C:A7DE   8   8   STA $03           ; Main action 8 waits on +$0F markers.
3C:A7E0   8   8   STZ $35
3C:A7E2   8   8   RTS
```

### 3C:A7E3

Player right of body.

```asm
; Source    M   X   Instruction       Interpretation
3C:A7E3   8   8   REP #$20          ; Set speed to +640 subpixels. Action $0A backs up before raising.
3C:A7E5  16   8   LDA #$0280
3C:A7E8  16   8   STA $1A
3C:A7EA  16   8   SEP #$20
3C:A7EC   8   8   LDA #$04
3C:A7EE   8   8   JSL $04B967
3C:A7F2   8   8   LDA #$0A
3C:A7F4   8   8   STA $03
3C:A7F6   8   8   STZ $35
3C:A7F8   8   8   RTS
```

### 3C:A2DA

Secondary vertical dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:A2DA   8   8   LDX $35           ; Even byte offsets from 0 through $0C.
3C:A2DC   8   8   JSR ($A2E0,X)
3C:A2DF   8   8   RTS
```

### 3C:A2EE

Raise script marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:A2EE   8   8   LDA $0F
3C:A2F0   8   8   BEQ $3C:A30D      ; Zero only advances the animation.
3C:A2F2   8   8   CMP #$01
3C:A2F4   8   8   BNE $3C:A303      ; Exactly 1 triggers the vertical launch. Other nonzero values switch to the wait.
3C:A2F6   8   8   LDA #$34
3C:A2F8   8   8   JSL $01802B
3C:A2FC   8   8   LDY #$01
3C:A2FE   8   8   JSR $A8E1         ; Y=1 selects muzzle (-19,-50). No branch handles a failed allocator here.
3C:A301   8   8   BRA $3C:A30D
```

### 3C:A303

Enter signal wait.

```asm
; Source    M   X   Instruction       Interpretation
3C:A303   8   8   LDA #$02
3C:A305   8   8   STA $35
3C:A307   8   8   LDA #$02
3C:A309   8   8   JSL $04B967       ; Load script 2.
3C:A30D   8   8   JSL $04B94A       ; All three marker paths advance the active script.
3C:A311   8   8   RTS
```

### 3C:A312

Wait for ceiling contact.

```asm
; Source    M   X   Instruction       Interpretation
3C:A312   8   8   LDA $7FCD91
3C:A316   8   8   CMP #$02
3C:A318   8   8   BNE $3C:A327      ; Require exactly 2. Missing projectile allocation does not produce this value.
3C:A31A   8   8   REP #$20
3C:A31C  16   8   LDA #$0130
3C:A31F  16   8   STA $1C           ; Speed +304 moves up by 1.1875 pixels.
3C:A321  16   8   SEP #$20
3C:A323   8   8   LDA #$04
3C:A325   8   8   STA $35
3C:A327   8   8   RTS
```

### 3C:A328

Lift.

```asm
; Source    M   X   Instruction       Interpretation
3C:A328   8   8   JSL $02D812
3C:A32C   8   8   REP #$20
3C:A32E  16   8   LDA $08
3C:A330  16   8   SEC
3C:A331  16   8   SBC $1E60
3C:A334  16   8   CMP #$0050
3C:A337  16   8   BPL $3C:A34F      ; Keep rising while integer Y minus camera top is at least 80.
3C:A339  16   8   LDA $1E60
3C:A33C  16   8   CLC
3C:A33D  16   8   ADC #$0050
3C:A340  16   8   STA $08           ; Clamp the integer Y word without clearing its fraction.
3C:A342  16   8   SEP #$20
3C:A344   8   8   LDA #$03
3C:A346   8   8   STA $7FCD91       ; Signal 3 starts both the arm and detached tracks later this sweep.
3C:A34A   8   8   LDA #$06
3C:A34C   8   8   STA $35
3C:A34E   8   8   RTS
```

### 3C:A34F

Rising before the clamp.

```asm
; Source    M   X   Instruction       Interpretation
3C:A34F  16   8   SEP #$20          ; Update the two lowest link commands.
3C:A351   8   8   JSR $A93A
3C:A354   8   8   RTS
```

### 3C:A355

Hold above the detached tracks.

```asm
; Source    M   X   Instruction       Interpretation
3C:A355   8   8   LDA $7FCD91
3C:A359   8   8   CMP #$05
3C:A35B   8   8   BNE $3C:A36D      ; Wait for the returning tracks to post 5.
3C:A35D   8   8   REP #$20
3C:A35F  16   8   LDA $1C
3C:A361  16   8   EOR #$FFFF        ; Negate the vertical speed to -304.
3C:A364  16   8   INC A
3C:A365  16   8   STA $1C
3C:A367  16   8   SEP #$20
3C:A369   8   8   LDA #$08
3C:A36B   8   8   STA $35
3C:A36D   8   8   RTS
```

### 3C:A36E

Lower.

```asm
; Source    M   X   Instruction       Interpretation
3C:A36E   8   8   JSL $02D812
3C:A372   8   8   REP #$20
3C:A374  16   8   LDA $08
3C:A376  16   8   SEC
3C:A377  16   8   SBC $1E60
3C:A37A  16   8   CMP #$0090
3C:A37D  16   8   BMI $3C:A395      ; Stay in motion for local integer Y below 144.
3C:A37F  16   8   LDA $1E60
3C:A382  16   8   CLC
3C:A383  16   8   ADC #$0090
3C:A386  16   8   STA $08           ; Clamp the integer Y component.
3C:A388  16   8   SEP #$20
3C:A38A   8   8   LDA #$32
3C:A38C   8   8   JSL $01802B
3C:A390   8   8   LDA #$0A
3C:A392   8   8   STA $35           ; Select $0A. The vertical projectile sees this next sweep.
3C:A394   8   8   RTS
```

### 3C:A395

Descending before the clamp.

```asm
; Source    M   X   Instruction       Interpretation
3C:A395  16   8   SEP #$20          ; Reopen the same two link commands near the bottom.
3C:A397   8   8   JSR $A952
3C:A39A   8   8   RTS
```

### 3C:A39B

Wait for vertical return.

```asm
; Source    M   X   Instruction       Interpretation
3C:A39B   8   8   LDA $7FCD91
3C:A39F   8   8   CMP #$04
3C:A3A1   8   8   BNE $3C:A3B3      ; Require signal 4. Link failure routes here without the lift.
3C:A3A3   8   8   LDA #$32
3C:A3A5   8   8   JSL $01802B
3C:A3A9   8   8   LDA #$03
3C:A3AB   8   8   JSL $04B967       ; Install folding script 3.
3C:A3AF   8   8   LDA #$0C
3C:A3B1   8   8   STA $35
3C:A3B3   8   8   RTS
```

### 3C:A3B4

Fold.

```asm
; Source    M   X   Instruction       Interpretation
3C:A3B4   8   8   LDA $0F
3C:A3B6   8   8   BPL $3C:A3C6      ; Wait for a negative marker.
3C:A3B8   8   8   LDA #$00
3C:A3BA   8   8   JSL $04B967
3C:A3BE   8   8   LDA #$01
3C:A3C0   8   8   STA $39           ; Only one idle visit before choosing again.
3C:A3C2   8   8   STZ $03
3C:A3C4   8   8   STZ $35           ; Clear the secondary and primary states together.
3C:A3C6   8   8   JSL $04B94A
3C:A3CA   8   8   RTS
```

### 3C:A3CB

Backup route into the same raise.

```asm
; Source    M   X   Instruction       Interpretation
3C:A3CB   8   8   JSL $02D7F3
3C:A3CF   8   8   JSR $A721         ; Test and clamp absolute X to $10D0.
3C:A3D2   8   8   BNE $3C:A3EC
3C:A3D4   8   8   REP #$20
3C:A3D6  16   8   STZ $1A
3C:A3D8  16   8   SEP #$20
3C:A3DA   8   8   LDA #$01
3C:A3DC   8   8   JSL $04B967
3C:A3E0   8   8   LDA #$30
3C:A3E2   8   8   JSL $01802B
3C:A3E6   8   8   LDA #$08
3C:A3E8   8   8   STA $03           ; Enter action 8 on reaching the bound.
3C:A3EA   8   8   STZ $35
3C:A3EC   8   8   RTS
```

### 3C:A93A

Rising commands.

```asm
; Source    M   X   Instruction       Interpretation
3C:A93A   8   8   REP #$20
3C:A93C  16   8   LDA $08
3C:A93E  16   8   CMP #$0562        ; Below absolute Y=1378, write 2 to both first links.
3C:A941  16   8   SEP #$20
3C:A943   8   8   BPL $3C:A951
3C:A945   8   8   LDX $36           ; The loaded index is unused by the two absolute-long stores.
3C:A947   8   8   LDA #$02
3C:A949   8   8   STA $7FCDA0
3C:A94D   8   8   STA $7FCDA1
3C:A951   8   8   RTS
```

### 3C:A952

Descending commands.

```asm
; Source    M   X   Instruction       Interpretation
3C:A952   8   8   REP #$20
3C:A954  16   8   LDA $08
3C:A956  16   8   CMP #$0562
3C:A959  16   8   SEP #$20          ; At or above the same numeric threshold, restore zero.
3C:A95B   8   8   BMI $3C:A969
3C:A95D   8   8   LDX $36           ; Again the writes are independent of X.
3C:A95F   8   8   LDA #$00
3C:A961   8   8   STA $7FCDA0
3C:A965   8   8   STA $7FCDA1
3C:A969   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-hell-crusher.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/enemies/native/review/X3-HellCrusher.md`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherDrill.cs`

## Open questions

- Regression. test_x3_hell_crusher.py checks half-open boundaries and priority. The loaded-room test positions the player at (4160,1350) and starts counting at the idle expiry. With free slots, +$35 steps 0/2/4/6/8/10/12 begin on visits 1/35/63/117/460/514/583. Idle resumes at 616. The companion arm fires on 136 and its drill returns on 299. At player Y=1415 the ordinary horizontal sequence instead launches on 20 and resumes idle on 202.
- XSharp. HellCrusher.ChooseAttack uses the same normal-coordinate thresholds. AdvanceBody uses ages 33/34 and 29 around the raise and fold. CPU markers and slot scan timing determine the native boundaries. Compare identical spawn and actor priorities before changing the host timers.
- A separate unit case blocks all eight projectile headers. A supplied launch marker and subsequent $80 marker leave the body waiting for 2 across four calls. A supplied 2 then starts the lift. HellCrusher.Launch explicitly signals on failure. The unit case does not prove a permanent gameplay lock. An allocated projectile with no effect vacancy takes the different forced-return path documented at $39:B4D5.
