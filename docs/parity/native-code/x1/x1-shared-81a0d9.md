# X1 — Two controller commands against the moving RT-55J guard and body

X1 USA v1.0, $81:A0D9 at headerless file offset $00A0D9. The unmodified 64 HP actor draws a jump, then a claw. The jump admits a full-health shot below the moving guard. Delaying that sequence by eight visits still hits the body at the inclusive horizontal boundary. A delay of nine instead reaches the guard on the following visit. A second command while the claw is out removes the remaining 32 HP.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F7E | 1 | Bit seven enables the command. | `81:A0F2` |
| Player direct page | +$7F | 1 | Command state. | `81:A058`, `81:A06F`, `81:A0DD` |
| Player direct page | +$27 | 1 | Current health. | `81:A0EC` |
| Actor direct page | +$27 | 1 | Enemy health and hit bit. | `81:CC87`, `84:9E69`, `84:9E75` |
| Actor direct page | +$39 | 1 | Nonzero bypasses the guard. | `81:CC0C`, `81:CC8D` |
| Actor direct page | +$3A | 1 | Cooldown on the body response. | `81:CC2E`, `81:CC32`, `81:CC5E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:A05D` | `65 A0` | `81` | `81:A065` | `81:A05A` | Down. |
| `81:A05F` | `76 A0` | `81` | `81:A076` | `81:A05A` | Diagonal. |
| `81:A061` | `99 A0` | `81` | `81:A099` | `81:A05A` | Horizontal. |
| `81:A063` | `BC A0` | `81` | `81:A0BC` | `81:A05A` | Shot edge. |
| `81:CC67` | `73 CC` | `81` | `81:CC73` | `81:CC09` | Initialize. |
| `81:CC69` | `A9 CC` | `81` | `81:CCA9` | `81:CC09` | Jump. |
| `81:CC6B` | `01 CD` | `81` | `81:CD01` | `81:CC09` | Fall. |
| `81:CC6D` | `5C CD` | `81` | `81:CD5C` | `81:CC09` | Wait and select. |
| `81:CC6F` | `B4 CD` | `81` | `81:CDB4` | `81:CC09` | Claw. |
| `81:CC71` | `C6 CE` | `81` | `81:CEC6` | `81:CC09` | Defeat. |
| `81:A0D3` | `E0 A0` | `81` | `81:A0E0` | `81:A0D2` | Eligibility. |
| `81:A10B` | `3E 83 82` | encoded | `82:833E` | `81:A10A` | Find a weapon. |
| `81:CDA0` | `86 90 84` | encoded | `84:9086` | `81:CD9F` | Advance RNG. |
| `81:CC20` | `43 9B 84` | encoded | `84:9B43` | `81:CC1F` | Guard versus weapon. |
| `81:CC3D` | `43 9B 84` | encoded | `84:9B43` | `81:CC3C` | Body versus weapon. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:A058

Player command phase in +$7F.

```asm
; Source    M   X   Instruction       Interpretation
81:A058   8   8   LDX $7F
81:A05A   8   8   JMP ($A05D,X)     ; Use the even offset.
```

### 81:A065

Down on the low direction nibble.

```asm
; Source    M   X   Instruction       Interpretation
81:A065   8   8   LDA $37
81:A067   8   8   AND #$0F
81:A069   8   8   CMP #$04          ; Require four.
81:A06B   8   8   BNE $81:A075
81:A06D   8   8   LDA #$02
81:A06F   8   8   STA $7F
81:A071   8   8   LDA #$14
81:A073   8   8   STA $80           ; Start a 20-visit window.
81:A075   8   8   RTS
```

### 81:A0BC

Phase six.

```asm
; Source    M   X   Instruction       Interpretation
81:A0BC   8   8   DEC $80
81:A0BE   8   8   BNE $81:A0C2      ; One visit into the last 20.
```

### 81:A0C2

Check the shot transition and action gate.

```asm
; Source    M   X   Instruction       Interpretation
81:A0C2   8   8   LDA $39
81:A0C4   8   8   EOR $37
81:A0C6   8   8   AND $39
81:A0C8   8   8   BIT #$40          ; Released shot bit.
81:A0CA   8   8   BNE $81:A0D2
81:A0CC   8   8   LDA $3B
81:A0CE   8   8   BIT #$40          ; New shot press on this route.
81:A0D0   8   8   BEQ $81:A0DF
81:A0D2   8   8   JSR $A0E0
81:A0D5   8   8   BNE $81:A0DF      ; Require Z set on return.
81:A0D7   8   8   LDA #$42
81:A0D9   8   8   STA $02           ; Enter action $42.
81:A0DB   8   8   STZ $03
81:A0DD   8   8   STZ $7F           ; Reset the command progress.
81:A0DF   8   8   RTS
```

### 81:A0E0

Allow selected actions with the command enabled.

```asm
; Source    M   X   Instruction       Interpretation
81:A0E0   8   8   LDA $8D
81:A0E2   8   8   BNE $81:A109
81:A0E4   8   8   LDA $7D
81:A0E6   8   8   BNE $81:A109
81:A0E8   8   8   LDA $33
81:A0EA   8   8   BNE $81:A109
81:A0EC   8   8   LDA $27
81:A0EE   8   8   CMP #$20          ; Require 32 current HP.
81:A0F0   8   8   BNE $81:A109
81:A0F2   8   8   LDA $1F7E
81:A0F5   8   8   AND #$80          ; Test the supplied unlock.
81:A0F7   8   8   CMP #$80
81:A0F9   8   8   BNE $81:A109
81:A0FB   8   8   LDA $02
81:A0FD   8   8   BEQ $81:A109      ; Action zero returns Z set.
81:A0FF   8   8   CMP #$02
81:A101   8   8   BEQ $81:A109      ; Action two also qualifies.
81:A103   8   8   CMP #$04
81:A105   8   8   BEQ $81:A109      ; So does action four.
```

### 81:A109

Return with the comparison flags.

```asm
; Source    M   X   Instruction       Interpretation
81:A109   8   8   RTS               ; Caller tests Z.
```

### 81:A10A

Request a player weapon.

```asm
; Source    M   X   Instruction       Interpretation
81:A10A   8   8   JSL $82833E       ; Receives an index word.
```

### 81:A10E

The first slot is free both times.

```asm
; Source    M   X   Instruction       Interpretation
81:A10E   8  16   BNE $81:A11A
81:A110   8  16   INC $0000,X
81:A113   8  16   INC $35           ; Advance the player weapon count.
81:A115   8  16   LDA #$04
81:A117   8  16   STA $000A,X       ; Weapon four.
81:A11A   8  16   SEP #$10
81:A11C   8   8   RTS
```

### 81:CD9D

Range-qualified draws in the actor scheduler.

```asm
; Source    M   X   Instruction       Interpretation
81:CD9D  16   8   SEP #$20
81:CD9F   8   8   JSL $849086
81:CDA3   8   8   AND #$1F          ; Low five bits of the next RNG result.
81:CDA5   8   8   CMP #$16
81:CDA7   8   8   BCS $81:CDAF      ; Thirty keeps the jump. Five selects the claw.
81:CDA9   8   8   LDA #$08
81:CDAB   8   8   STA $01           ; Attack phase eight.
81:CDAD   8   8   SEP #$30
81:CDAF   8   8   JSL $848EEA
81:CDB3   8   8   RTS
```

### 81:CCB4

Jump toward the live player.

```asm
; Source    M   X   Instruction       Interpretation
81:CCB4   8   8   LDA #$02
81:CCB6   8   8   STA $02
81:CCB8   8   8   JSL $84AC9B
81:CCBC   8   8   REP #$20
81:CCBE  16   8   LDA #$0618
81:CCC1  16   8   STA $1C           ; Start upward at $0618.
81:CCC3  16   8   LDA $0BAD
81:CCC6  16   8   SEC
81:CCC7  16   8   SBC $05           ; Subtract 1744 from 1666.
81:CCC9  16   8   ASL A
81:CCCA  16   8   ASL A
81:CCCB  16   8   STA $1A           ; Four times the signed distance is −312.
81:CCCD  16   8   SEP #$20
81:CCCF   8   8   LDA #$30
81:CCD1   8   8   STA $1E
81:CCD3   8   8   LDA #$02
81:CCD5   8   8   JSL $848F07
```

### 81:CC07

Resolve the guard first, then the body after phase motion.

```asm
; Source    M   X   Instruction       Interpretation
81:CC07   8   8   LDX $01
81:CC09   8   8   JSR ($CC67,X)     ; A phase can enable or disable the guard before the checks.
81:CC0C   8   8   LDA $39
81:CC0E   8   8   BNE $81:CC2C      ; Skip the first pair while the claw is deployed.
81:CC10   8   8   STZ $28
81:CC12   8   8   REP #$20
81:CC14  16   8   LDA #$C70B
81:CC17  16   8   STA $20           ; Guard box $C70B.
81:CC19  16   8   SEP #$20
81:CC1B   8   8   JSL $849B03
81:CC1F   8   8   JSL $849B43       ; The delayed branch with nine extra visits reflects here on 918.
81:CC23   8   8   REP #$20
81:CC25  16   8   LDA #$C701
81:CC28  16   8   STA $20           ; Restore body box $C701.
81:CC2A  16   8   SEP #$20
81:CC2C   8   8   LDA #$06
81:CC2E   8   8   LDX $3A
81:CC30   8   8   BEQ $81:CC36
81:CC32   8   8   DEC $3A
81:CC34   8   8   LDA #$05          ; Resistance five even on the decrement to zero.
81:CC36   8   8   STA $28
81:CC38   8   8   JSL $849B03
81:CC3C   8   8   JSL $849B43       ; Only the body result can select defeat.
81:CC40   8   8   BEQ $81:CC60
81:CC42   8   8   BPL $81:CC54      ; Nonlethal positive result on 917. Negative result on 1106.
81:CC44   8   8   INC $37           ; Publish defeat to the links.
81:CC46   8   8   LDA #$0A
81:CC48   8   8   STA $01
81:CC4A   8   8   STZ $02
81:CC4C   8   8   LDA $38
81:CC4E   8   8   BEQ $81:CC54      ; No held-player release on the measured lethal hit.
```

### 81:CC54

Start cooldown when clear.

```asm
; Source    M   X   Instruction       Interpretation
81:CC54   8   8   LDA $3A
81:CC56   8   8   BNE $81:CC60
81:CC58   8   8   LDA #$0E
81:CC5A   8   8   TRB $11
81:CC5C   8   8   LDA #$1E
81:CC5E   8   8   STA $3A           ; Start a 30-visit resistance change.
81:CC60   8   8   JSR $CF9B
81:CC63   8   8   JML $8280B4       ; Common tail.
```

### 81:CC73

Enemy initialization.

```asm
; Source    M   X   Instruction       Interpretation
81:CC73   8   8   JSL $82827D
81:CC77   8   8   LDA $11
81:CC79   8   8   AND #$0E
81:CC7B   8   8   STA $33
81:CC7D   8   8   LDA #$02
81:CC7F   8   8   STA $26           ; Contact damage two.
81:CC81   8   8   LDA #$04
81:CC83   8   8   STA $12
81:CC85   8   8   LDA #$40
81:CC87   8   8   STA $27           ; Start at 64 HP.
81:CC89   8   8   STZ $37
81:CC8B   8   8   STZ $38
81:CC8D   8   8   STZ $39           ; Guard in place.
81:CC8F   8   8   STZ $3A           ; No cooldown.
```

### 84:9E3D

Weapon result with bit seven set.

```asm
; Source    M   X   Instruction       Interpretation
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y
84:9E43   8  16   BPL $84:9E53      ; Guard response is a dispatch.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Indirect handler on the late branch.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E69

Body damage from the positive table value.

```asm
; Source    M   X   Instruction       Interpretation
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F          ; Ignore the high bit when subtracting.
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract 32 both times.
84:9E71   8  16   BMI $84:9E94
84:9E73   8  16   BEQ $84:9E94      ; Exact zero selects defeat.
84:9E75   8  16   STA $27
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Nonlethal shot receives phase eight.
84:9E82   8  16   STZ $0002,X
```

## Sources

- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/parity/native-code/x1/x1-shared-81cc0c.md`
- `docs/parity/native-code/x1/x1-shared-81cd5c.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0d.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-04.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-actor-18.md`
- `docs/parity/native-code/x1/x1-pool-f336-0d.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_rt55j.py`
- `tools/parity/native_x1_cave.py`
- `docs/levels/x1-chameleon-arena.md`
- `tools/parity/test_x1_cave_body.py`

## Open questions

- Use stage 02 checkpoint zero with Body already owned, maximum health 32, the full-health command enabled and one spare. Use the foreground, READY and player windows from test_x1_chameleon_axemax. Execute the reset seed store. Hold right from visit 175 through 250, then align once in the upper corridor with player (1510,431) and camera (1278,256), before marker 23. The route to this alignment and acquisition are open. Visit numbers count scheduler calls. Omit cartridge operations, interrupts, concurrent uploads and presentation.
- Right through 369, idle through 769, right through 828, left through 879, right through 882. Start the four-visit attack commands on 883 and 1085. Jump from 1038 through 1082, adding right through 1060. Otherwise idle until 1858. Use the separate fall suffix at $81:8542 after stopping at $81:8526 on visit 1061, retaining WRAM and the CPU return stack.
- Use down, down-right, right and right with shot. Command offsets become two, four, six and zero. Action and subphase are $0242 at the fourth visit. Shots enter $1228 on 903 and 1105 at (1622,428) and (1655,428). The first hit on 917 at (1674,428) finds the enemy at (1670,390). Resistance five applies from 918 through 947. Resistance six returns on 948.
- Branch from before 883 with idle input before and after each alternate command. Starting on 891 gives projectile X 1642 at 917, exactly 28 left of the actor. Starting on 892 gives X 1637, then a guard response at 1641 on 918 and HP stays 64. Player X on 917 differs by one, 1597 and 1596 respectively. The target matches in both branches. No positions or HP were changed for these controls.
- For all ten links, supply only each quotient requested at $81:F266, with no timing model. For allocated effects stop at $84:A46D and enter $84:A484 independently with the same WRAM and CPU return stack. Do not supply the external read or counter update. The probe rejects any reader of that effect counter. Group requests from $87:FC19 and $83:FE15 are recorded and the loading work omitted. The second hit on 1106 omits the guard, selects phase ten and marks the projectile $0601. On 1107 it is moving again at (1659,428).
