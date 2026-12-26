# X1 — Homing Torpedo $07 admission, lock and signed steering

On X1 USA the first special-weapon offset $02 computes projectile ID $07 except for request 4, which computes $10. NativePauseMenu maps the first special to Homing Torpedo. Selection sets a two-shot limit. $07 searches the 15 main actor slots at birth and moves that same visit. Steering starts on visit eight, turns by at most one of 32 direction bins per visit, and uses separate current and desired directions. An auxiliary effect is attempted every third visit before steering. Speed limits apply after movement.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D=$0BA8 | +$33 | 2 | Equipped offset. Selection changes its low byte by two. Admission reads the word as the meter and cost index. Offset 2 selects the first special. | `81:9A1D`, `81:9A1F`, `81:94D4`, `81:951A` |
| Player D=$0BA8 | +$35 | 1 | Total owned weapon records at $0BDD. Increment before dispatch, decrement at common retirement. | `81:93AB`, `81:93E6`, `81:9476`, `83:9040` |
| Player D=$0BA8 | +$59 | 1 | Request code. Request 4 adds a second debit and nine to the selected projectile ID. Distinct from the equipped offset. | `81:94A5`, `81:94B5`, `81:94F3`, `81:9515` |
| Player D=$0BA8 | +$67 | 1 | Admission limit from DB:$BAB8 plus the equipped index divided by two. Offset 2 gets 2. | `81:9A43`, `81:9A46`, `81:93AD`, `81:943F` |
| Player D=$0BA8 | +$7D | 1 | Charged ownership gate for requests other than 0 and 1. | `81:94A9`, `81:94AD` |
| Absolute WRAM | $1F87 | 2 | First special energy word at $1F85+2. Require at least one high-byte unit in the low 14 bits, then debit $0080 on the ordinary path. | `81:94D6`, `81:94D9`, `81:94E2`, `81:94ED` |
| Weapon record | +$00 | 1 | Activity. Creation increments this byte only after allocation and authorization. Negative activity also runs in the filtered pass. | `81:93E8`, `81:9478`, `80:D3FB`, `80:D41C` |
| Weapon record | +$01 | 1 | Even state offset. Zero initializes, 2 moves, 4 clears, 6 and 8 also request a small effect. | `83:8E9D`, `83:8EAE`, `84:9EEE`, `84:9E9D`, `84:9E7F` |
| Weapon record | +$04 | 3 | X fraction and integer word. Setup writes only the word from player X and the oriented muzzle distance. | `83:8EFC`, `82:820D`, `82:821E` |
| Weapon record | +$07 | 3 | Y fraction and integer word. Add the signed muzzle delta. Integration subtracts positive-up speed. | `83:8EE8`, `83:8F05`, `82:8223`, `82:823A` |
| Weapon record | +$0A | 1 | Computed local dispatch ID. At $81952C this is $07 for ordinary first-special admission. | `81:952C`, `80:D449`, `83:919C` |
| Weapon record | +$0C | 2 | Absolute main actor address. High byte zero alone means unlocked, so the low byte can be stale. No generation or ID check. | `83:8F1F`, `83:9095`, `83:8F78`, `83:90B1`, `83:9110` |
| Weapon record | +$0E | 1 | Visibility result. Zero after movement releases the shot. | `80:D447`, `83:9033`, `83:9037` |
| Weapon record | +$11 | 1 | Player attribute bits 4 through 6 plus 6. Bit 6 controls launch orientation, then is cleared. | `83:8EBE`, `83:8EF0`, `83:8F30`, `83:8F58` |
| Weapon record | +$18 | 1 | Even shared assignment across IDs 7 and $10. Occupancy mask picks the largest free even value from $0E to zero. | `83:91A2`, `83:91A9`, `83:91AD`, `83:91CE` |
| Weapon record | +$1A | 2 | Signed 8.8 VX. Launch at +$0100 or -$0100. Limits apply after moving. | `83:8F26`, `83:8F34`, `83:8F42`, `82:820F`, `83:9009` |
| Weapon record | +$1C | 2 | Signed 8.8 VY, initially zero. Positive is upward. | `83:8F28`, `82:8225`, `83:9012` |
| Weapon record | +$1E | 2 | Separate unsigned step bytes Y then X. High bytes of absolute desired-angle table components shifted left four times. | `83:8F9B`, `83:8FAF`, `82:81D3`, `82:81DC` |
| Weapon record | +$20 | 2 | Collider offset $BED0. Under DB=$86 the record has zero center deltas and 7,7 extent bytes. | `83:8F18` |
| Weapon record | +$31 | 2 | Constant word $ABE5 stored at setup. Consumer not established here. | `83:8F1D` |
| Weapon record | +$33 | 4 | Two interaction coordinate words written by the receiving actor's resolver for the subsequent effect. | `84:9ED3`, `84:9ED9`, `84:A534`, `84:A539` |
| Weapon record | +$37 | 1 | Current heading, modulo 32. Sets velocity signs, speed limits and the selector lookup. | `83:8F38`, `83:8F46`, `83:8FB1`, `83:90F9`, `83:9113` |
| Weapon record | +$38 | 1 | Acquisition or turn delay. Reload 8 before initial movement, then 1 on each expiry. | `83:8F5F`, `83:8F70`, `83:8F76` |
| Weapon record | +$39 | 2 | Best unsigned distance score for a search, initialized to $FFFF. Ties keep the earlier slot. | `83:904C`, `83:908F`, `83:9093` |
| Weapon record | +$3B | 1 | Desired heading, possibly many bins ahead of current. Selects absolute acceleration magnitudes. | `83:90AC`, `83:90E2`, `83:8F84` |
| Weapon record | +$3C | 1 | Gun-offset displacement captured by the player. DB:$BE39+index gives unsigned horizontal and signed vertical bytes. | `81:941E`, `81:9496`, `83:8ED2`, `83:8ED4`, `83:8EE0` |
| Weapon record | +$3D | 1 | Script selector for the current heading, also used times eight for auxiliary offsets. | `83:8F4C`, `83:90FC`, `83:9103`, `83:914B` |
| Weapon record | +$3E | 1 | Three-visit interval including initialization. A missed small allocation does not defer reload. | `83:8EC8`, `83:8F65`, `83:8F6B`, `83:9137` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6B3` | `04 F7` | `80` | `80:F704` | `80:D44D` | Word for selector $07 in bank $80. |
| `80:F705` | `9D 8E 83` | encoded | `83:8E9D` | `80:F704` | JSL operand into bank $83. |
| `83:8EA2` | `AC 8E` | `83` | `83:8EAC` | `83:8E9F` | State offset 0 in bank $83. |
| `83:8EA4` | `65 8F` | `83` | `83:8F65` | `83:8E9F` | State offset 2 in bank $83. |
| `83:8EA6` | `40 90` | `83` | `83:9040` | `83:8E9F` | State offset 4 in bank $83. |
| `83:8EA8` | `3C 90` | `83` | `83:903C` | `83:8E9F` | State offset 6 in bank $83. |
| `83:8EAA` | `3C 90` | `83` | `83:903C` | `83:8E9F` | State offset 8 in bank $83. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Normal dispatch preparation. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Restricted pass enters after the coordinate copy. |
| `83:8EB1` | `7D 91 83` | encoded | `83:917D` | `83:8EB0` | Same-bank JSL with a three-byte operand. |
| `83:8F5B` | `47 90` | `83` | `83:9047` | `83:8F5A` | First acquisition. |
| `83:8F82` | `47 90` | `83` | `83:9047` | `83:8F81` | Later acquisition. |
| `83:8F7D` | `AF 90` | `83` | `83:90AF` | `83:8F7C` | Validate and turn. |
| `83:8F6E` | `33 91` | `83` | `83:9133` | `83:8F6D` | Periodic small allocation. |
| `83:8FBC` | `B2 81 82` | encoded | `82:81B2` | `83:8FBB` | Negative X and positive Y steps. |
| `83:8FD9` | `74 81 82` | encoded | `82:8174` | `83:8FD8` | Negative steps on both components. |
| `83:9017` | `CF 81 82` | encoded | `82:81CF` | `83:9016` | Positive steps on both components. |
| `83:903D` | `1A A5 84` | encoded | `84:A51A` | `83:903C` | Pre-clear service. |
| `83:9044` | `A3 83 82` | encoded | `82:83A3` | `83:9043` | Long tail to clear. |
| `83:8FFA` | `95 81 82` | encoded | `82:8195` | `83:8FF9` | Positive X and negative Y steps. |
| `83:8FC0` | `13 91` | `83` | `83:9113` | `83:8FBF` | Sector $18..$1F limits. |
| `83:8FDD` | `13 91` | `83` | `83:9113` | `83:8FDC` | Sector $10..$17 limits. |
| `83:8FFE` | `13 91` | `83` | `83:9113` | `83:8FFD` | Sector $08..$0F limits. |
| `83:901B` | `13 91` | `83` | `83:9113` | `83:901A` | Sector 0..7 limits. |
| `83:9088` | `B0 CE 80` | encoded | `80:CEB0` | `83:9087` | Target distance score. |
| `83:90DF` | `97 A0 84` | encoded | `84:A097` | `83:90DE` | Desired direction. |
| `83:9106` | `07 8F 84` | encoded | `84:8F07` | `83:9105` | Apply the new selector. |
| `83:9134` | `D3 82 82` | encoded | `82:82D3` | `83:9133` | Small auxiliary allocator. |
| `84:A520` | `D3 82 82` | encoded | `82:82D3` | `84:A51F` | Small retirement effect allocator. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Alternate pass. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Regular pass. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Weapon slot request. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Alternate request. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Shared admission. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Alternate admission. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Conditional auxiliary. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Alternate auxiliary. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | Flag-relative pose firing. |
| `81:8337` | `2B 94` | `81` | `81:942B` | `81:8336` | Direct pose firing. |
| `80:F6C5` | `31 F7` | `80` | `80:F731` | `80:D44D` | First special with request 4. |
| `80:F732` | `5D 99 83` | encoded | `83:995D` | `80:F731` | Separate projectile root. |
| `83:9962` | `6C 99` | `83` | `83:996C` | `83:995F` | Its initial state. |
| `83:9971` | `7D 91 83` | encoded | `83:917D` | `83:9970` | Same-bank JSL with bank byte. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Main actor interaction. |
| `84:9ECA` | `44 A5 84` | encoded | `84:A544` | `84:9EC9` | Contact coordinate service. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Special interaction offset zero. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Special interaction offset two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3F3

Normal pass through the eight player weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228
80:D3F8  16   8   TCD               ; Make each $40-byte slot the direct page and force M8/X8.
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip inactive records.
80:D3FF   8   8   JSR $D439         ; Normal pass snapshots integer coordinates before dispatch.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040
80:D408  16   8   CMP #$1428        ; Start at $1228 and stop before $1428.
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Sign-filtered pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B
80:D41C   8   8   BPL $80:D423      ; Only negative activity reaches the controller.
80:D41E   8   8   JSR $D443         ; Enter the common ID selector after the coordinate snapshots.
80:D421   8   8   BRA $80:D42B
```

### 80:D423

Other active slots in the filtered pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Only a set visibility high bit earns a visibility check. No controller tick occurs.
80:D427   8   8   JSL $8280B4
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428        ; Same bounds as the regular pass.
80:D434  16   8   BCC $80:D415
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Record preparation and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Snapshot the previous integer X and then Y.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24
80:D443  16   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear +$0E bit 7 before entering the controller.
80:D449   8   8   LDA $0A           ; The local selector doubles as a byte. $07 becomes $0E.
80:D44B   8   8   ASL A
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Read the word at $80:F6A5+$0E using the program bank.
```

### 80:F704

Selector $07 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F704   8   8   JSL $838E9D       ; Call $83:8E9D using a full three-byte operand.
80:F708   8   8   RTS               ; After the controller's long return, unwind the short caller.
```

### 83:8E9D

Outer state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:8E9D   8   8   LDX $01           ; State is already a byte offset into five observed words.
83:8E9F   8   8   JMP ($8EA2,X)     ; Use the current program bank $83 and leave the bridge return in place.
```

### 83:8EAC

State 0 initializes the shot in the player's coordinate system.

```asm
; Source    M   X   Instruction       Interpretation
83:8EAC   8   8   LDA #$02
83:8EAE   8   8   STA $01           ; Set state 2 immediately. This routine will fall through into the active tick.
83:8EB0   8   8   JSL $83917D       ; Choose a shared slot value for IDs $07 and $10. This is a long call even within bank $83.
83:8EB4   8   8   LDX $1F7A         ; Stage index is overwritten by LDX +$3C before the position lookup.
83:8EB7   8   8   LDA $0BB9
83:8EBA   8   8   AND #$70
83:8EBC   8   8   ORA #$06
83:8EBE   8   8   STA $11           ; Set attributes to ($0BB9 AND $70) OR 6.
83:8EC0   8   8   STZ $30
83:8EC2   8   8   LDA #$01
83:8EC4   8   8   STA $38
83:8EC6   8   8   LDA #$03
83:8EC8   8   8   STA $3E           ; Initialize the small-effect timer to three.
83:8ECA   8   8   LDA #$FF
83:8ECC   8   8   STA $10
83:8ECE   8   8   LDA #$10
83:8ED0   8   8   STA $16
83:8ED2   8   8   LDX $3C           ; Use the supplied byte displacement directly for two adjacent table bytes.
83:8ED4   8   8   LDA $BE39,X
83:8ED7   8   8   STA $0000
83:8EDA   8   8   STZ $0001         ; Zero-extend horizontal distance.
83:8EDD   8   8   STZ $0003
83:8EE0   8   8   LDA $BE3A,X
83:8EE3   8   8   STA $0002
83:8EE6   8   8   BPL $83:8EEB      ; Sign-extend the vertical delta in scratch $0002..03.
83:8EE8   8   8   DEC $0003
83:8EEB   8   8   REP #$20
83:8EED  16   8   LDA $0000
83:8EF0  16   8   BIT $10           ; Word BIT uses bit 6 of +$11 as V. If clear negate horizontal distance.
83:8EF2  16   8   BVS $83:8EF8
83:8EF4  16   8   EOR #$FFFF
83:8EF7  16   8   INC A
83:8EF8  16   8   CLC
83:8EF9  16   8   ADC $0BAD
83:8EFC  16   8   STA $05           ; Player integer X plus the signed offset.
83:8EFE  16   8   LDA $0BB0
83:8F01  16   8   CLC
83:8F02  16   8   ADC $0002
83:8F05  16   8   STA $08           ; Player integer Y plus the sign-extended delta.
83:8F07  16   8   LDA #$0400
83:8F0A  16   8   BIT $10
83:8F0C  16   8   BVS $83:8F11
83:8F0E  16   8   LDA #$FC00
83:8F11  16   8   STA $1A           ; Temporary horizontal speed of plus or minus $0400 is overwritten below.
83:8F13  16   8   STZ $1C
83:8F15  16   8   LDA #$BED0
83:8F18  16   8   STA $20           ; Set collider offset $BED0 and a second control offset $ABE5.
83:8F1A  16   8   LDA #$ABE5
83:8F1D  16   8   STA $31
83:8F1F  16   8   STZ $0C           ; Clear the two-byte target link. The next store initializes the best score to $FFFF.
83:8F21  16   8   LDA #$FFFF
83:8F24  16   8   STA $39
83:8F26  16   8   STZ $1A           ; Zero both 8.8 speeds before setting the horizontal high byte.
83:8F28  16   8   STZ $1C
83:8F2A  16   8   SEP #$20
83:8F2C   8   8   LDA $11
83:8F2E   8   8   ASL A
83:8F2F   8   8   ASL A
83:8F30   8   8   BCC $83:8F40      ; Carry is the original attribute bit 6.
83:8F32   8   8   LDA #$01
83:8F34   8   8   STA $1B           ; Set VX=$0100. Both current and desired directions start at 8, selector $0C.
83:8F36   8   8   LDA #$08
83:8F38   8   8   STA $37
83:8F3A   8   8   STA $3B
83:8F3C   8   8   LDA #$0C
83:8F3E   8   8   BRA $83:8F4C
```

### 83:8F40

Opposite direction and common startup.

```asm
; Source    M   X   Instruction       Interpretation
83:8F40   8   8   LDA #$FF
83:8F42   8   8   STA $1B           ; Set VX=$FF00. Directions start at $18, selector 4.
83:8F44   8   8   LDA #$18
83:8F46   8   8   STA $37
83:8F48   8   8   STA $3B
83:8F4A   8   8   LDA #$04
83:8F4C   8   8   STA $3D           ; Remember selector before the script calls.
83:8F4E   8   8   JSL $848F07
83:8F52   8   8   JSL $848FCA
83:8F56   8   8   LDA #$40
83:8F58   8   8   TRB $11           ; Clear attribute bit 6 after setup. Turning now uses direction indices.
83:8F5A   8   8   JSR $9047         ; Initial target search runs before the regular acquisition timer.
83:8F5D   8   8   LDA #$08
83:8F5F   8   8   STA $38           ; Set eight, replacing the initial value one. The very next instructions clear acceleration and run the first active tick.
83:8F61   8   8   STZ $1F
83:8F63   8   8   STZ $1E
```

### 83:8F65

State 2, shared with the first visit. Attempt the auxiliary effect before steering.

```asm
; Source    M   X   Instruction       Interpretation
83:8F65   8   8   DEC $3E           ; Three decrements per effect request, including the initialization visit.
83:8F67   8   8   BNE $83:8F70
83:8F69   8   8   LDA #$03
83:8F6B   8   8   STA $3E           ; Reload before requesting a small record. Failure consumes the attempt.
83:8F6D   8   8   JSR $9133
83:8F70   8   8   DEC $38           ; The steering delay falls to seven on initialization, reaches zero on controller visit eight, then reloads one.
83:8F72   8   8   BNE $83:8F84
83:8F74   8   8   LDA #$01
83:8F76   8   8   STA $38
83:8F78   8   8   LDA $0D
83:8F7A   8   8   BEQ $83:8F81      ; A zero high byte of the target address means search. Otherwise validate and steer.
83:8F7C   8   8   JSR $90AF         ; An invalid link is cleared without a same-visit replacement.
83:8F7F   8   8   BRA $83:8F84
```

### 83:8F81

Scan if due, then derive acceleration magnitudes and apply the $18..$1F direction sector.

```asm
; Source    M   X   Instruction       Interpretation
83:8F81   8   8   JSR $9047         ; Select a target. Steering is deferred until the next due visit.
83:8F84   8   8   LDA $3B           ; Desired angle multiplies by four for two signed word components.
83:8F86   8   8   ASL A
83:8F87   8   8   ASL A
83:8F88   8   8   TAX
83:8F89   8   8   REP #$20
83:8F8B  16   8   LDA $EE37,X       ; Shift the X word left four times, take its 16-bit magnitude and keep the high byte.
83:8F8E  16   8   ASL A
83:8F8F  16   8   ASL A
83:8F90  16   8   ASL A
83:8F91  16   8   ASL A
83:8F92  16   8   BPL $83:8F98
83:8F94  16   8   EOR #$FFFF
83:8F97  16   8   INC A
83:8F98  16   8   SEP #$20
83:8F9A   8   8   XBA
83:8F9B   8   8   STA $1F           ; Set the unsigned horizontal step.
83:8F9D   8   8   REP #$20
83:8F9F  16   8   LDA $EE39,X
83:8FA2  16   8   ASL A
83:8FA3  16   8   ASL A
83:8FA4  16   8   ASL A
83:8FA5  16   8   ASL A
83:8FA6  16   8   BPL $83:8FAC
83:8FA8  16   8   EOR #$FFFF
83:8FAB  16   8   INC A
83:8FAC  16   8   SEP #$20
83:8FAE   8   8   XBA
83:8FAF   8   8   STA $1E           ; Same operation gives the vertical step.
83:8FB1   8   8   LDA $37           ; Direction signs depend on the current angle, independently of the desired angle used above.
83:8FB3   8   8   BIT #$10
83:8FB5   8   8   BEQ $83:8FF5
83:8FB7   8   8   BIT #$08
83:8FB9   8   8   BEQ $83:8FD8
83:8FBB   8   8   JSL $8281B2       ; Sector $18..$1F subtracts from VX and adds to VY, then integrates position.
83:8FBF   8   8   JSR $9113         ; Compute three times the current-angle components for post-movement limits.
83:8FC2   8   8   REP #$20
83:8FC4  16   8   LDA $0000
83:8FC7  16   8   CMP $1A
83:8FC9  16   8   BMI $83:8FCD      ; For the observed velocity range clamp VX from below.
83:8FCB  16   8   STA $1A
83:8FCD  16   8   LDA $0002
83:8FD0  16   8   CMP $1C
83:8FD2  16   8   BPL $83:9031      ; Clamp VY from above.
83:8FD4  16   8   STA $1C
83:8FD6  16   8   BRA $83:9031
```

### 83:8FD8

Sector $10..$17.

```asm
; Source    M   X   Instruction       Interpretation
83:8FD8   8   8   JSL $828174       ; Subtract both step magnitudes and integrate.
83:8FDC   8   8   JSR $9113
83:8FDF   8   8   REP #$20
83:8FE1  16   8   LDA $0000
83:8FE4  16   8   CMP $1A
83:8FE6  16   8   BMI $83:8FEA      ; Both final component limits are lower bounds. The tests use N after subtraction.
83:8FE8  16   8   STA $1A
83:8FEA  16   8   LDA $0002
83:8FED  16   8   CMP $1C
83:8FEF  16   8   BMI $83:9031
83:8FF1  16   8   STA $1C
83:8FF3  16   8   BRA $83:9031
```

### 83:9016

Sector 0..7.

```asm
; Source    M   X   Instruction       Interpretation
83:9016   8   8   JSL $8281CF       ; Add both step magnitudes, integrate, then limit both speeds from above.
83:901A   8   8   JSR $9113
83:901D   8   8   REP #$20
83:901F  16   8   LDA $0000
83:9022  16   8   CMP $1A
83:9024  16   8   BPL $83:9028
83:9026  16   8   STA $1A
83:9028  16   8   LDA $0002
83:902B  16   8   CMP $1C
83:902D  16   8   BPL $83:9031      ; If the vertical limit minus VY is nonnegative, keep VY.
83:902F  16   8   STA $1C
```

### 83:9031

Active exit after the velocity limits.

```asm
; Source    M   X   Instruction       Interpretation
83:9031  16   8   SEP #$20
83:9033   8   8   JSL $8280B4       ; Refresh bounds using the post-movement position.
83:9037   8   8   LDA $0E
83:9039   8   8   BEQ $83:9040      ; Out of bounds goes straight to release, skipping the extra interaction effect.
83:903B   8   8   RTL
```

### 83:903C

State offsets 6 and 8 share the pre-release call.

```asm
; Source    M   X   Instruction       Interpretation
83:903C   8   8   JSL $84A51A       ; Only these two state entries invoke this service before release.
```

### 83:9040

State 4 and common retirement.

```asm
; Source    M   X   Instruction       Interpretation
83:9040   8   8   DEC $0BDD         ; Decrement the global active count once.
83:9043   8   8   JML $8283A3       ; Tail-call the shared slot clear.
```

### 83:8FF5

Sector $08..$0F and branch to sector 0..7.

```asm
; Source    M   X   Instruction       Interpretation
83:8FF5   8   8   BIT #$08          ; Arrive from $838FB5 with M8. Bit 3 set selects positive X and negative Y steps.
83:8FF7   8   8   BEQ $83:9016
83:8FF9   8   8   JSL $828195       ; Update VX and VY then move.
83:8FFD   8   8   JSR $9113
83:9000   8   8   REP #$20
83:9002  16   8   LDA $0000
83:9005  16   8   CMP $1A
83:9007  16   8   BPL $83:900B      ; Keep X up to the upper limit.
83:9009  16   8   STA $1A
83:900B  16   8   LDA $0002
83:900E  16   8   CMP $1C
83:9010  16   8   BMI $83:9031      ; Keep Y down to the lower limit.
83:9012  16   8   STA $1C
83:9014  16   8   BRA $83:9031
```

### 83:9047

Search the main pool in ascending order. The old low pointer byte may survive a miss.

```asm
; Source    M   X   Instruction       Interpretation
83:9047   8   8   REP #$10
83:9049   8  16   LDX #$FFFF
83:904C   8  16   STX $39           ; Reset the best score to $FFFF. This entry does not clear the target pointer itself.
83:904E   8  16   LDX #$0E68        ; Start at $0E68 in the main actor pool.
83:9051   8  16   SEP #$20
83:9053   8  16   LDA $0000,X
83:9056   8  16   BEQ $83:9097      ; Skip inactive candidates.
83:9058   8  16   LDA $000E,X
83:905B   8  16   BEQ $83:9097      ; Require nonzero +$0E.
83:905D   8  16   LDA $0027,X
83:9060   8  16   AND #$7F
83:9062   8  16   BEQ $83:9097      ; The low seven health bits must be nonzero.
83:9064   8  16   LDA $0028,X
83:9067   8  16   BEQ $83:9097      ; Require nonzero receiver row.
83:9069   8  16   LDA $0030,X
83:906C   8  16   BNE $83:9097      ; Reject a nonzero +$30.
83:906E   8  16   REP #$20
83:9070  16  16   LDA $05
83:9072  16  16   STA $0000         ; Set four scratch words to shot X,Y and candidate X,Y.
83:9075  16  16   LDA $08
83:9077  16  16   STA $0002
83:907A  16  16   LDA $0005,X
83:907D  16  16   STA $0004
83:9080  16  16   LDA $0008,X
83:9083  16  16   STA $0006
83:9086  16  16   PHX
83:9087  16  16   JSL $80CEB0       ; Measure the candidate. X is saved explicitly around the call.
83:908B  16  16   PLX
83:908C  16  16   LDA $0000
83:908F  16  16   CMP $39
83:9091  16  16   BCS $83:9097      ; Unsigned greater or equal skips replacement, so the first equal score wins.
83:9093  16  16   STA $39
83:9095  16  16   STX $0C           ; Store the candidate's full slot address.
83:9097  16  16   REP #$20
83:9099  16  16   TXA
83:909A  16  16   CLC
83:909B  16  16   ADC #$0040
83:909E  16  16   TAX
83:909F  16  16   CPX #$1228        ; Stop before $1228. Fifteen $40-byte candidates at most.
83:90A2  16  16   BCC $83:9051
83:90A4  16  16   SEP #$30
83:90A6   8   8   LDA $0D
83:90A8   8   8   BNE $83:90AE      ; Only the target high byte indicates presence.
83:90AA   8   8   LDA $37
83:90AC   8   8   STA $3B           ; With no target, keep desired direction equal to current.
83:90AE   8   8   RTS
```

### 83:90AF

Validate a locked target, measure its direction and turn by up to one bin.

```asm
; Source    M   X   Instruction       Interpretation
83:90AF   8   8   REP #$10
83:90B1   8  16   LDX $0C           ; Use the absolute slot address in the link.
83:90B3   8  16   LDA $0000,X
83:90B6   8  16   BEQ $83:910E      ; A zero activity byte loses the target.
83:90B8   8  16   LDA $0027,X
83:90BB   8  16   AND #$7F
83:90BD   8  16   BEQ $83:910E      ; So does zero low-seven-bit health.
83:90BF   8  16   LDA $0030,X
83:90C2   8  16   BNE $83:910E      ; Reject nonzero +$30. No repeat check of +$0E, +$28 or actor identity.
83:90C4   8  16   REP #$20
83:90C6  16  16   LDA $05
83:90C8  16  16   STA $0000
83:90CB  16  16   LDA $08
83:90CD  16  16   STA $0002
83:90D0  16  16   LDA $0005,X
83:90D3  16  16   STA $0004
83:90D6  16  16   LDA $0008,X
83:90D9  16  16   STA $0006
83:90DC  16  16   SEP #$30          ; Narrow both registers after constructing the source and target coordinate words.
83:90DE   8   8   JSL $84A097       ; Request a direction bin from the shared service.
83:90E2   8   8   STA $3B           ; Preserve desired direction separately from the current heading.
83:90E4   8   8   SEC
83:90E5   8   8   SBC $37
83:90E7   8   8   BEQ $83:910D      ; If equal there is no turn or selector lookup.
83:90E9   8   8   AND #$1F
83:90EB   8   8   CMP #$10          ; Compare the five-bit wrapped difference with $10.
83:90ED   8   8   BCC $83:90F3
83:90EF   8   8   DEC $37           ; For differences $10..$1F decrement twice, then take the common increment. Exact half-turn chooses minus one.
83:90F1   8   8   DEC $37
83:90F3   8   8   INC $37
83:90F5   8   8   LDA $37
83:90F7   8   8   AND #$1F
83:90F9   8   8   STA $37           ; Mask the result modulo 32.
83:90FB   8   8   TAX
83:90FC   8   8   LDA $BEB0,X       ; Lookup the selector for the new current heading.
83:90FF   8   8   CMP $3D
83:9101   8   8   BEQ $83:910D      ; Skip script reload when the selector did not change.
83:9103   8   8   STA $3D
83:9105   8   8   JSL $848F07
83:9109   8   8   JSL $848FCA       ; Apply the updated script attributes.
83:910D   8   8   RTS
```

### 83:910E

Invalid target.

```asm
; Source    M   X   Instruction       Interpretation
83:910E   8  16   SEP #$30
83:9110   8   8   STZ $0D           ; Invalidate the pointer by clearing only +$0D. This visit retains the previous desired heading.
83:9112   8   8   RTS
```

### 83:9113

Post-integration speed limits.

```asm
; Source    M   X   Instruction       Interpretation
83:9113   8   8   LDA $37           ; The current direction chooses a four-byte row.
83:9115   8   8   ASL A
83:9116   8   8   ASL A
83:9117   8   8   TAX
83:9118   8   8   REP #$20
83:911A  16   8   LDA $EE37,X
83:911D  16   8   ASL A
83:911E  16   8   CLC
83:911F  16   8   ADC $EE37,X       ; Store three times the horizontal table word.
83:9122  16   8   STA $0000
83:9125  16   8   LDA $EE39,X
83:9128  16   8   ASL A
83:9129  16   8   CLC
83:912A  16   8   ADC $EE39,X       ; Store three times the vertical table word. The caller limits the stored speeds after moving.
83:912D  16   8   STA $0002
83:9130  16   8   SEP #$20
83:9132   8   8   RTS
```

### 83:9133

Request a small auxiliary record.

```asm
; Source    M   X   Instruction       Interpretation
83:9133   8   8   JSL $8282D3       ; Returns with X16, M8 and Z set on success.
```

### 83:9137

Initialize small $09, parameter 5.

```asm
; Source    M   X   Instruction       Interpretation
83:9137   8  16   BNE $83:917A      ; Failure skips all child writes.
83:9139   8  16   INC $0000,X
83:913C   8  16   LDA #$09
83:913E   8  16   STA $000A,X       ; The small-pool selector is independent of the weapon selector.
83:9141   8  16   LDA #$05
83:9143   8  16   STA $000B,X       ; Parameter 5 and cleared +$11.
83:9146   8  16   STZ $0011,X
83:9149   8  16   REP #$20
83:914B  16  16   LDA $3D
83:914D  16  16   AND #$00FF        ; Zero-extend the current script selector, then multiply by eight. This differs from heading times four.
83:9150  16  16   ASL A
83:9151  16  16   ASL A
83:9152  16  16   ASL A
83:9153  16  16   TAY
83:9154  16  16   LDA $EE37,Y
83:9157  16  16   ASL A
83:9158  16  16   AND #$FF00        ; Double the X table component, keep its high byte and sign extend via OR and XBA.
83:915B  16  16   BPL $83:9160
83:915D  16  16   ORA #$00FF
83:9160  16  16   XBA
83:9161  16  16   CLC
83:9162  16  16   ADC $05
83:9164  16  16   STA $0005,X       ; Add to the shot's integer X before the current tick's steering or movement.
83:9167  16  16   LDA $EE39,Y
83:916A  16  16   ASL A
83:916B  16  16   AND #$FF00
83:916E  16  16   BPL $83:9173
83:9170  16  16   ORA #$00FF
83:9173  16  16   XBA
83:9174  16  16   CLC
83:9175  16  16   ADC $08
83:9177  16  16   STA $0008,X       ; Do the same for integer Y. No parent link is written here.
83:917A  16  16   SEP #$30          ; Restore byte widths even on failure.
83:917C   8   8   RTS
```

### 83:917D

Choose a free even value for +$18 across the eight weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
83:917D   8   8   PHP
83:917E   8   8   PHD
83:917F   8   8   REP #$30
83:9181  16  16   TDC               ; Save current D into scratch $0000 before temporarily moving D to zero.
83:9182  16  16   STA $0000
83:9185  16  16   LDA #$0000
83:9188  16  16   TCD
83:9189  16  16   STZ $02           ; Clear the occupancy mask word.
83:918B  16  16   LDX #$1228
83:918E  16  16   CPX $00
83:9190  16  16   BEQ $83:91B2      ; Exclude self.
83:9192  16  16   SEP #$20
83:9194   8  16   LDA $00,X
83:9196   8  16   BEQ $83:91B2      ; Require another active slot.
83:9198   8  16   LDA $01           ; The unindexed byte is scratch $0001, the saved direct page high byte. It does not read candidate +$01.
83:919A   8  16   BEQ $83:91B2
83:919C   8  16   LDA $0A,X
83:919E   8  16   CMP #$07          ; Only selectors 7 and $10 contribute.
83:91A0   8  16   BEQ $83:91A6
83:91A2   8  16   CMP #$10
83:91A4   8  16   BNE $83:91B2
83:91A6   8  16   LDA #$00
83:91A8   8  16   XBA
83:91A9   8  16   LDA $18,X
83:91AB   8  16   LSR A             ; Divide the candidate's +$18 by two.
83:91AC   8  16   TAY
83:91AD   8  16   LDA $BED4,Y       ; DB:$BED4,Y yields bit masks $80 through $01 over eight entries.
83:91B0   8  16   TSB $02           ; Accumulate used bits.
83:91B2   8  16   REP #$30
83:91B4  16  16   TXA
83:91B5  16  16   CLC
83:91B6  16  16   ADC #$0040
83:91B9  16  16   TAX
83:91BA  16  16   CMP #$1428        ; Stride $40 through the same eight slots as dispatch.
83:91BD  16  16   BCC $83:918E
83:91BF  16  16   SEP #$30
83:91C1   8   8   LDX #$07
83:91C3   8   8   LDA $02
83:91C5   8   8   LSR A             ; Shift from the low end of the mask, starting X at seven.
83:91C6   8   8   BCC $83:91CB
83:91C8   8   8   DEX               ; For each occupied bit count X down. Seven other slots leave at least one bit free.
83:91C9   8   8   BRA $83:91C5
```

### 83:91CB

Publish the selected value.

```asm
; Source    M   X   Instruction       Interpretation
83:91CB   8   8   TXA
83:91CC   8   8   ASL A             ; Double the free index. Empty mask selects $0E.
83:91CD   8   8   PLD
83:91CE   8   8   STA $18           ; After PLD, write to the original shot.
83:91D0   8   8   PLP               ; Restore the caller's flags.
```

### 83:91D1

Return to byte-mode initialization.

```asm
; Source    M   X   Instruction       Interpretation
83:91D1   8   8   RTL               ; The same-bank long call returns via RTL.
```

### 84:A51A

Extra effect for states 6 and 8.

```asm
; Source    M   X   Instruction       Interpretation
84:A51A   8   8   PHP
84:A51B   8   8   SEP #$20
84:A51D   8   8   REP #$10
84:A51F   8  16   JSL $8282D3
84:A523   8  16   BNE $84:A542      ; Omit the effect if the small pool is full.
84:A525   8  16   INC $0000,X
84:A528   8  16   LDA #$09
84:A52A   8  16   STA $000A,X       ; Small ID $09 uses argument 1 on this path.
84:A52D   8  16   LDA #$01
84:A52F   8  16   STA $000B,X
84:A532   8  16   REP #$20
84:A534  16  16   LDA $33
84:A536  16  16   STA $0005,X       ; Copy the words at shot +$33 and +$35 instead of current coordinates.
84:A539  16  16   LDA $35
84:A53B  16  16   STA $0008,X
84:A53E  16  16   TDC
84:A53F  16  16   STA $001A,X       ; Store the shot address at effect +$1A before the shot clears.
84:A542  16  16   PLP               ; Restore the original widths.
```

### 84:A543

Return to common retirement.

```asm
; Source    M   X   Instruction       Interpretation
84:A543   8   8   RTL               ; Caller proceeds to $83:9040.
```

### 80:D233

Select the player weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; Zero $1F13 chooses the regular scan.
80:D238   8   8   JSR $D410         ; Nonzero filters slots by activity sign.
80:D23B   8   8   BRA $80:D240
```

### 80:D23D

Regular weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Run before the main actor scan.
```

### 81:93A8

First firing entry. A supplies a pose base.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Preserve the pose selector in scratch.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Skip if player +$35 already reaches its +$67 limit.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; A pending $1F0D value also suppresses admission.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; The extra charged-ownership test here is specific to equipped offset 8.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; Request a weapon record. Success returns its address in X16.
```

### 81:93C4

Initialize an admitted record and capture the gun attachment after the player pose changes.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; Z clear indicates pool exhaustion.
81:93C6   8  16   JSR $94A5         ; Compute the actual weapon ID and debit the equipped meter.
81:93C9   8  16   BEQ $81:9426      ; Z set now means rejection. This is the opposite of the allocator test.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; The ID plus one is stored in $1F0D.
81:93CF   8  16   JSR $9FFA         ; Common cue control saves and restores the slot index.
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; A nonzero +$3D suppresses activation after the earlier admission work.
81:93E6   8  16   INC $35           ; Increment global ownership and the selected activity byte.
81:93E8   8  16   INC $0000,X
81:93EB   8  16   STZ $000B,X       ; Clear slot argument. The optional auxiliary service skips nonzero equipped weapon offsets.
81:93EE   8  16   JSR $9D3D
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y       ; Use ID plus one. DB:$BB27 for $07 is nonzero.
81:93FA   8  16   BEQ $81:9426
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07       ; Select the player script while preserving X on the stack.
81:9414   8  16   PLX
81:9415   8  16   LDA $0F           ; Use the resulting low flag nibble plus the saved base, doubled as a byte offset.
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Write +$3C before the weapon controller runs.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13           ; Restore the player's dwell counter.
81:9426   8  16   SEP #$10
81:9428   8   8   STZ $59
81:942A   8   8   RTS
```

### 81:942B

Alternate firing entry.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Save a direct pose selector in scratch.
```

### 81:943D

Alternate path repeats the admission gates.

```asm
; Source    M   X   Instruction       Interpretation
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; Require room under the player limit.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Also require a clear $1F0D.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; Allocate from the same eight-slot pool.
```

### 81:9456

Alternate firing path uses the unmodified pose base.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0
81:9458   8  16   JSR $94A5         ; Reuse the same admission and energy calculation.
81:945B   8  16   BEQ $81:94A0      ; Reject on Z set.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Again publish ID plus one.
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; Nonzero player +$3D skips activation.
81:9476   8  16   INC $35           ; Take ownership and increment the slot activity byte.
81:9478   8  16   INC $0000,X
81:947B   8  16   STZ $000B,X
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y       ; Check the attachment enable byte for the returned ID.
81:948A   8  16   BEQ $81:94A0
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Store twice the saved base without adding the low flag nibble.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07       ; Set the player pose after capturing the attachment.
81:94A0   8  16   SEP #$10
81:94A2   8   8   STZ $59
81:94A4   8   8   RTS
```

### 81:94A5

Request gate, M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Requests zero and one bypass the charged-ownership check.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4
81:94AD   8  16   LDA $7D           ; Other requests reject if +$7D is nonzero.
81:94AF   8  16   BEQ $81:94B4
81:94B1   8  16   LDA #$00          ; Zero return sets Z.
81:94B3   8  16   RTS
```

### 81:94B4

Compute the equipped shot selector and meter debit.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Keep the allocated slot in Y16.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X
81:94BC   8  16   STA $000A,Y       ; Table $BA76 supplies a provisional ID. Equipped special weapons overwrite it below.
81:94BF   8  16   BNE $81:94CE
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Equipped offset zero returns through the base-shot path.
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; Read the equipped word with 16-bit X. The ordinary first special offset is $0002.
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00
81:94DC  16  16   BEQ $81:9533      ; No bits in mask $3F00 means rejection. This branch preserves Z through the final SEP.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; Subtract the cost from the low 14 bits. For offset 2 the word at DB:$BA94 is $0080.
81:94E5  16  16   BPL $81:94EA
81:94E7  16  16   LDA #$0000
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X       ; Clamp an underflow to zero and force both high flags on writeback.
81:94F0  16  16   STZ $0004
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004        ; Request 4 alone takes an extra debit and adds nine to the selector.
81:94FB  16  16   BNE $81:9518
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X
81:9507  16  16   BPL $81:950C
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02          ; For equipped offset 2 clear the selected slot's parameter.
81:951E   8  16   BNE $81:9524
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A             ; Compute 6 + (equipped byte >> 1) + surcharge index.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06
81:9528   8  16   CLC
81:9529   8  16   ADC $0004
81:952C   8  16   STA $000A,Y       ; Offset 2 gives $07 normally and $10 for request 4.
81:952F   8  16   LDA $000A,Y       ; Read back the selected ID.
81:9532   8  16   TYX               ; Restore the slot address to X. TYX sets Z from the nonzero slot address, so even ID zero can be accepted.
81:9533   8  16   SEP #$20
81:9535   8  16   RTS
```

### 82:833E

Eight-slot weapon allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Start at $1228.
82:8343  16  16   LDA $0000,X
82:8346  16  16   BEQ $82:833B      ; A zero header word takes the shared success return.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; At $1428 all eight slots have failed. Return A=1 with X16.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01
82:8357   8  16   RTL
```

### 82:833B

Common allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP sets Z and M8 while X remains a 16-bit address.
82:833D   8  16   RTL
```

### 81:9D3D

Post-admission auxiliary request.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; An equipped special skips this entire allocation. The other branch is specific to the base weapon's ID 2.
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02
81:9D46   8  16   BNE $81:9D58
81:9D48   8  16   PHX
81:9D49   8  16   JSL $82833E
81:9D4D   8  16   BNE $81:9D57
81:9D4F   8  16   INC $0000,X
81:9D52   8  16   LDA #$1D
81:9D54   8  16   STA $000A,X
81:9D57   8  16   PLX
81:9D58   8  16   RTS
```

### 82:83A3

Clear the retired weapon record.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear header, secondary states and two flag words. No coordinate or velocity reset here.
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E
82:83AB  16   8   STZ $2C
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 80:801B

Initial data-bank convention.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; DB=$86 for absolute ROM tables. The indexed jumps instead use their program bank.
```

### 81:8429

Example firing caller for the flag-relative pose path.

```asm
; Source    M   X   Instruction       Interpretation
81:8429   8   8   LDA $3B
81:842B   8   8   BIT #$40
81:842D   8   8   BEQ $81:8434      ; The tested path requires bit 6 of player +$3B.
81:842F   8   8   LDA #$09
81:8431   8   8   JSR $93A8         ; Pass pose base 9.
```

### 81:832B

Example firing caller for the direct pose path.

```asm
; Source    M   X   Instruction       Interpretation
81:832B   8   8   LDA $3B
81:832D   8   8   BIT #$40
81:832F   8   8   BEQ $81:8339
81:8331   8   8   LDA #$00
81:8333   8   8   CLC
81:8334   8   8   ADC $73
81:8336   8   8   JSR $942B         ; Pass player +$73 as the pose base.
```

### 81:9A13

Forward weapon selection and shot limit.

```asm
; Source    M   X   Instruction       Interpretation
81:9A13   8   8   BIT #$10
81:9A15   8   8   BEQ $81:9A65
81:9A17   8   8   LDA $33
81:9A19   8   8   CMP #$10
81:9A1B   8   8   BEQ $81:9A0A
81:9A1D   8   8   INC $33           ; Advance in steps of two. First special after zero is $02.
81:9A1F   8   8   INC $33
81:9A21   8   8   LDX $33
81:9A23   8   8   BIT $1F86,X       ; Test availability using bit 6 of $1F86 indexed by the equipped offset.
81:9A26   8   8   BVC $81:9A17
81:9A28   8   8   LDX $1F7A
81:9A2B   8   8   LDA #$02
81:9A2D   8   8   ORA $BAC2,X
81:9A30   8   8   STA $11
81:9A32   8   8   STZ $1F12
81:9A35   8   8   LDA $33
81:9A37   8   8   CLC
81:9A38   8   8   ADC #$3E
81:9A3A   8   8   TAY
81:9A3B   8   8   JSL $808A7B
81:9A3F   8   8   LDA $33
81:9A41   8   8   LSR A
81:9A42   8   8   TAX
81:9A43   8   8   LDA $BAB8,X       ; Read DB:$BAB8 indexed by half the equipped offset. Entry one is 2.
81:9A46   8   8   STA $67           ; Write the player limit used at both firing entries.
```

### 80:F731

Alternate selector $10 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F731   8   8   JSL $83995D       ; A different direct target handles request 4.
80:F735   8   8   RTS
```

### 83:995D

$10 outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:995D   8   8   LDX $01
83:995F   8   8   JMP ($9962,X)     ; Program bank $83 table. Its state zero shares the slot-selection helper.
```

### 83:996C

$10 common setup excerpt.

```asm
; Source    M   X   Instruction       Interpretation
83:996C   8   8   LDA #$02
83:996E   8   8   STA $01
83:9970   8   8   JSL $83917D       ; Another full-width long call to the same helper.
```

### 82:8174

Negative X and Y increments.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Store VY minus the zero-extended Y step.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Store VX minus the X step, then integrate.
82:8193  16   8   BRA $82:820B
```

### 82:8195

Positive X and negative Y increments.

```asm
; Source    M   X   Instruction       Interpretation
82:8195   8   8   PHP
82:8196   8   8   REP #$20
82:8198  16   8   SEC
82:8199  16   8   LDA $1E
82:819B  16   8   AND #$00FF
82:819E  16   8   SBC $1C
82:81A0  16   8   EOR #$FFFF
82:81A3  16   8   INC A
82:81A4  16   8   STA $1C           ; Subtract from VY.
82:81A6  16   8   CLC
82:81A7  16   8   LDA $1F
82:81A9  16   8   AND #$00FF
82:81AC  16   8   ADC $1A
82:81AE  16   8   STA $1A           ; Add to VX.
82:81B0  16   8   BRA $82:820B
```

### 82:81B2

Negative X and positive Y increments.

```asm
; Source    M   X   Instruction       Interpretation
82:81B2   8   8   PHP
82:81B3   8   8   REP #$20
82:81B5  16   8   CLC
82:81B6  16   8   LDA $1E
82:81B8  16   8   AND #$00FF
82:81BB  16   8   ADC $1C
82:81BD  16   8   STA $1C           ; Add to VY.
82:81BF  16   8   SEC
82:81C0  16   8   LDA $1F
82:81C2  16   8   AND #$00FF
82:81C5  16   8   SBC $1A
82:81C7  16   8   EOR #$FFFF
82:81CA  16   8   INC A
82:81CB  16   8   STA $1A           ; Subtract from VX.
82:81CD  16   8   BRA $82:820B
```

### 82:81CF

Positive X and Y increments.

```asm
; Source    M   X   Instruction       Interpretation
82:81CF   8   8   PHP
82:81D0   8   8   REP #$20
82:81D2  16   8   CLC
82:81D3  16   8   LDA $1E
82:81D5  16   8   AND #$00FF
82:81D8  16   8   ADC $1C
82:81DA  16   8   STA $1C           ; Add to VY.
82:81DC  16   8   CLC
82:81DD  16   8   LDA $1F
82:81DF  16   8   AND #$00FF
82:81E2  16   8   ADC $1A
82:81E4  16   8   STA $1A           ; Add to VX.
82:81E6  16   8   BRA $82:820B
```

### 82:820B

Common signed displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add VX to X starting at the fractional byte.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Include carry and sign in the high byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract positive-up VY from Y starting at its fraction.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Extend the borrow to the high byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the caller's widths.
```

### 82:823D

Motion return.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Speed limits still follow in the caller.
```

### 84:9B43

Main actor receives weapon interactions.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79
84:9B55   8  16   LDX #$1228        ; Scan the player weapon pool.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Ignore records with +$30 set.
84:9B64   8  16   JSL $849C0E
84:9B68   8  16   BCC $84:9B6D      ; On overlap, enter the resolver in bank $84.
84:9B6A   8  16   JMP $9E10
```

### 84:9E10

Interaction lookup, main actor in D and weapon in X.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E
84:9E15  16  16   LDA $000A,X       ; Use the weapon ID as the column.
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Fetch the relative row at DB:$EF37+2*receiver.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read the indexed result. Nonnegative values take the direct damage branch.
84:9E43   8  16   BPL $84:9E53
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Bit 7 selects a separate handler.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Ordinary interaction result with positive residual health.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract row damage from low seven health bits.
84:9E71   8  16   BMI $84:9E94      ; Negative or zero selects the state 6 path.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Otherwise set shot state 8.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X       ; $07 also increments the shot's interaction gate.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Zero or negative residual and common effect preparation.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Write shot state 6 on this branch.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Signal the main actor with the health high bit.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X
84:9EAC   8  16   BEQ $84:9EB7
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Zero-speed side test.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; Compare integer X when VX is zero.
84:9EBC   8  16   BCC $84:9EC0
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Save the contact coordinates before the next shot dispatch.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Service returns scratch position words.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Write X and Y into the shot at +$33 and +$35.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X
84:9EDC  16  16   SEP #$30          ; Narrow the registers before returning.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA
84:9EE4   8   8   RTL
```

### 84:9EE9

Interaction entry for high-bit result with offset zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000         ; Reload the saved projectile index.
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Set state 4, skipping the extra effect on retirement.
84:9EF1   8  16   STZ $0002,X
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE
84:9EFB   8  16   INC $0030,X       ; For weapon $07 block further interactions.
84:9EFE   8  16   STZ $0004
84:9F01   8  16   INC $0005
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2
84:9F0A   8  16   RTS
```

### 84:9F0B

High-bit result with offset two.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Instead select state 8.
84:9F13   8  16   RTS
```

## Sources

- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/NativeBoomerangCutter.cs`
- `docs/parity/x1-charge-admission.md`
- `docs/parity/x1-charge-admission-source.json`
- `docs/parity/x1-basic-buster.md`
- `MegaEDXCore/Research/mmx1-basic-buster.json`

## Open questions

- X1 USA SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. $F6A5 has no direct event family. Immediate ID 7 writers at $81:CADB, $81:CDED, $81:CE63 and $81:FD22 allocate other pools. Attribution here follows the computed selector and XSharp's default first menu binding. User-defined bindings can differ.
- The shared score at $80:CEB0 scales large deltas down and uses an integer square comparison. Do not substitute exact Euclidean ranking. The shared angle helper uses DB:$BB5A. No exhaustive numeric or live lock test was run.
- For a straight unopposed horizontal shot DB:$EE37+4*8 gives $0200 for X and zero for Y. The step is $20, so the first move is $0120. After reaching stored $0600 speed later moves can use $0620 before clamping. This is static arithmetic, without a live range or impact test.
- The code does not establish which receivers choose each special interaction result, every refusal path upstream of firing, or full behavior of the separate request-4 projectile and detached small effects. XSharp and HunterBaseStudio's common buster metadata corroborates the shared gun-offset and integration spans only.
