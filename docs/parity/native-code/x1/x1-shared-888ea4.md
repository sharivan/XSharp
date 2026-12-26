# X1 — Sting Chameleon ground tongue gate and landing timeout

X1 USA v1.0, $88:8EA4 at headerless file offset $040EA4. The second tongue helper uses one inclusive box and returns carry, unlike the numbered aerial directions at $88:8E4F. A completed landing animation skips the ground test entirely. An earlier overlap enters action ten. When the landing times out, one low-nibble draw chooses rain or volley. The volley path replaces the low velocity byte instead of gravity.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 2 | Action and substep. | `88:870E`, `88:87CB`, `88:88AF`, `88:88B1`, `88:88CB`, `88:88FA` |
| Actor direct page | +$0F | 1 | Pose marker. | `88:88A1`, `88:88F4` |
| Actor direct page | +$11 | 1 | Facing bit six. | `88:8803`, `88:883E`, `88:8872`, `88:8EA4` |
| Actor direct page | +$1A | 2 | Horizontal 8.8 speed. | `88:8830`, `88:8864` |
| Actor direct page | +$1C | 2 | Upward 8.8 speed. | `88:8835`, `88:8869`, `88:886F`, `88:88C5`, `88:88E1` |
| Actor direct page | +$1E | 1 | Gravity. | `88:87F4`, `88:883B` |
| Actor direct page | +$20 | 2 | Active descriptor. | `88:8882`, `88:8EAD` |
| Actor direct page | +$2B | 1 | Ground response. | `88:888A` |
| Actor direct page | +$2F | 1 | Airborne flag. | `88:87DC`, `88:87FF`, `88:8890` |
| Actor direct page | +$38 | 1 | Tongue count. | `88:8C61`, `88:8C64` |
| Low WRAM | $1E4D | 2 | Camera X. | `88:8813`, `88:8827`, `88:8847`, `88:885B` |
| Group $23 at $AF:B44B | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:B485. Initial duration 8, marker $80 and image $03. | `88:87F9`, `88:8894`, `88:8C71`, `88:88EB` |
| Group $23 at $AF:B44B | +$000C | 2 | Selector $06. Add the word to the group base for $AF:B516. Initial duration 4, marker $00 and image $00. | `88:87F9`, `88:8894`, `88:8C71`, `88:88EB` |
| Group $23 at $AF:B44B | +$000E | 2 | Selector $07. Add the word to the group base for $AF:B527. Initial duration 4, marker $00 and image $16. | `88:87F9`, `88:8894`, `88:8C71`, `88:88EB` |
| Group $23 at $AF:B44B | +$0024 | 2 | Selector $12. Add the word to the group base for $AF:B615. Initial duration 4, marker $00 and image $2F. | `88:87F9`, `88:8894`, `88:8C71`, `88:88EB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:87BD` | `CB 87` | `88` | `88:87CB` | `88:8710` | Action zero. |
| `88:87D0` | `DC 87` | `88` | `88:87DC` | `88:87CD` | Offset $00. Choose. |
| `88:87D2` | `79 88` | `88` | `88:8879` | `88:87CD` | Offset $02. Fall. |
| `88:87D4` | `9D 88` | `88` | `88:889D` | `88:87CD` | Offset $04. Land. |
| `88:87D6` | `B4 88` | `88` | `88:88B4` | `88:87CD` | Offset $06. Rain jump. |
| `88:87D8` | `D0 88` | `88` | `88:88D0` | `88:87CD` | Offset $08. Volley jump. |
| `88:87DA` | `F0 88` | `88` | `88:88F0` | `88:87CD` | Offset $0A. Hang. |
| `88:8EAB` | `7B C7` | `86` | `86:C77B` | `88:8EAA` | Ground aim and contact. Left center (-46, -2), radii (33, 4). Mirror X for bit six. |
| `88:8880` | `71 C7` | `86` | `86:C771` | `88:887F` | Terrain descriptor. |
| `88:88BB` | `71 C7` | `86` | `86:C771` | `88:88BA` | Terrain descriptor. |
| `88:88D7` | `71 C7` | `86` | `86:C771` | `88:88D6` | Terrain descriptor. |
| `88:87E7` | `07 8F 84` | encoded | `84:8F07` | `88:87E6` | Select one before falling. |
| `88:887A` | `E8 81 82` | encoded | `82:81E8` | `88:8879` | Apply gravity and motion. |
| `88:8887` | `BE 91 84` | encoded | `84:91BE` | `88:8886` | Resolve terrain. |
| `88:8895` | `07 8F 84` | encoded | `84:8F07` | `88:8894` | Start landing pose. |
| `88:889E` | `EA 8E 84` | encoded | `84:8EEA` | `88:889D` | Advance first. |
| `88:88A6` | `F7 87` | `88` | `88:87F7` | `88:88A5` | On expiry choose a jump immediately. |
| `88:88A9` | `A4 8E` | `88` | `88:8EA4` | `88:88A8` | Face and test. |
| `88:8C6B` | `A4 8E` | `88` | `88:8EA4` | `88:8C6A` | Reuse same test for a repeat. |
| `88:8C72` | `07 8F 84` | encoded | `84:8F07` | `88:8C71` | Restart selector seven on hit. |
| `88:8C78` | `A2 88 80` | encoded | `80:88A2` | `88:8C77` | CPU request $7C. |
| `88:8EA5` | `9B AC 84` | encoded | `84:AC9B` | `88:8EA4` | Face right on player X >= boss X. |
| `88:8EB3` | `0E 9C 84` | encoded | `84:9C0E` | `88:8EB2` | Shared overlap. Carry set includes exact edges. A missing player descriptor fails. |
| `88:87FA` | `07 8F 84` | encoded | `84:8F07` | `88:87F9` | Selector one. |
| `88:8808` | `86 90 84` | encoded | `84:9086` | `88:8807` | Draw once. |
| `88:88B5` | `E8 81 82` | encoded | `82:81E8` | `88:88B4` | Apply gravity before motion. |
| `88:88C2` | `BE 91 84` | encoded | `84:91BE` | `88:88C1` | Resolve terrain. |
| `88:88D1` | `E8 81 82` | encoded | `82:81E8` | `88:88D0` | Apply gravity before motion. |
| `88:88DE` | `BE 91 84` | encoded | `84:91BE` | `88:88DD` | Resolve terrain. |
| `88:88EC` | `07 8F 84` | encoded | `84:8F07` | `88:88EB` | Start selector $12. |
| `88:88F1` | `EA 8E 84` | encoded | `84:8EEA` | `88:88F0` | Advance. |
| `AF:A069` | `4B B4 AF` | encoded | `AF:B44B` | `88:8894` | Group $23. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:870E

Sting Chameleon D, DBR $86, M8/X8, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
88:870E   8   8   LDX $02
88:8710   8   8   JSR ($87BD,X)     ; Action zero.
```

### 88:87CB

Action zero.

```asm
; Source    M   X   Instruction       Interpretation
88:87CB   8   8   LDX $03
88:87CD   8   8   JMP ($87D0,X)     ; Six substeps.
```

### 88:87DC

Choose.

```asm
; Source    M   X   Instruction       Interpretation
88:87DC   8   8   LDA $2F
88:87DE   8   8   BEQ $88:87F7      ; Grounded, jump.
88:87E0   8   8   LDA #$02
88:87E2   8   8   STA $03
88:87E4   8   8   LDA #$01
88:87E6   8   8   JSL $848F07       ; Select one before falling.
88:87EA   8   8   REP #$20
88:87EC  16   8   STZ $1A
88:87EE  16   8   STZ $1C           ; Zero both speeds.
88:87F0  16   8   SEP #$20
88:87F2   8   8   LDA #$40
88:87F4   8   8   STA $1E           ; Gravity $40.
88:87F6   8   8   RTS
```

### 88:8879

Fall.

```asm
; Source    M   X   Instruction       Interpretation
88:8879   8   8   JSL $8281E8       ; Apply gravity and motion.
88:887D   8   8   REP #$20
88:887F  16   8   LDA #$C771
88:8882  16   8   STA $20           ; Terrain rectangle.
88:8884  16   8   SEP #$20
88:8886   8   8   JSL $8491BE       ; Resolve terrain.
88:888A   8   8   LDA $2B
88:888C   8   8   AND #$04
88:888E   8   8   BEQ $88:889C      ; Keep falling until bit two.
88:8890   8   8   STZ $2F           ; Clear airborne flag.
88:8892   8   8   LDA #$06
88:8894   8   8   JSL $848F07       ; Start landing pose.
88:8898   8   8   LDA #$04
88:889A   8   8   STA $03           ; Enter substep four.
88:889C   8   8   RTS
```

### 88:889D

Landing.

```asm
; Source    M   X   Instruction       Interpretation
88:889D   8   8   JSL $848EEA       ; Advance first.
88:88A1   8   8   LDA $0F
88:88A3   8   8   BPL $88:88A8      ; Test ground tongue only while marker is nonnegative.
88:88A5   8   8   JMP $87F7         ; On expiry choose a jump immediately.
```

### 88:88A8

Landing window.

```asm
; Source    M   X   Instruction       Interpretation
88:88A8   8   8   JSR $8EA4         ; Face and test.
88:88AB   8   8   BCC $88:88B3      ; Carry clear leaves the landing running.
88:88AD   8   8   LDA #$0A
88:88AF   8   8   STA $02           ; Select action ten.
88:88B1   8   8   STZ $03           ; Reset substep.
88:88B3   8   8   RTS
```

### 88:8C61

Second caller on a negative ground tongue marker in x1-shared-888e4f.

```asm
; Source    M   X   Instruction       Interpretation
88:8C61   8   8   LDA $38
88:8C63   8   8   INC A
88:8C64   8   8   STA $38
88:8C66   8   8   CMP #$03
88:8C68   8   8   BCS $88:8C7C      ; Skip after the third completion.
88:8C6A   8   8   JSR $8EA4         ; Reuse same test for a repeat.
88:8C6D   8   8   BCC $88:8C7C
88:8C6F   8   8   LDA #$07
88:8C71   8   8   JSL $848F07       ; Restart selector seven on hit.
88:8C75   8   8   LDA #$7C
88:8C77   8   8   JSL $8088A2       ; CPU request $7C.
88:8C7B   8   8   RTS
```

### 88:8EA4

Ground gate.

```asm
; Source    M   X   Instruction       Interpretation
88:8EA4   8   8   JSL $84AC9B       ; Face right on player X >= boss X.
88:8EA8   8   8   REP #$10
88:8EAA   8  16   LDX #$C77B
88:8EAD   8  16   STX $20           ; Keep ground tongue descriptor even on a miss.
88:8EAF   8  16   LDX #$0BA8        ; Test player directly.
88:8EB2   8  16   JSL $849C0E       ; Shared overlap. Carry set includes exact edges. A missing player descriptor fails.
88:8EB6   8  16   SEP #$10          ; Only change index width, preserving C.
88:8EB8   8   8   RTS               ; M8/X8. X = $A8. Y, D and DBR preserved. A and other flags are scratch.
```

### 88:87F7

Jump and rain path.

```asm
; Source    M   X   Instruction       Interpretation
88:87F7   8   8   LDA #$01
88:87F9   8   8   JSL $848F07       ; Selector one.
88:87FD   8   8   LDA #$FF
88:87FF   8   8   STA $2F           ; Airborne.
88:8801   8   8   LDA #$40
88:8803   8   8   TRB $11           ; Clear facing bit.
88:8805   8   8   LDX #$00
88:8807   8   8   JSL $849086       ; Draw once.
88:880B   8   8   AND #$0F
88:880D   8   8   CMP #$04
88:880F   8   8   BCC $88:8845      ; Zero through three select volley.
88:8811   8   8   REP #$20
88:8813  16   8   LDA $1E4D
88:8816  16   8   CLC
88:8817  16   8   ADC #$0080
88:881A  16   8   CMP $05           ; Camera X plus 128 compared to boss X.
88:881C  16   8   LDA #$0040
88:881F  16   8   BCC $88:8826      ; Boss strictly to the right targets camera X plus 64.
88:8821  16   8   LDA #$00C0
88:8824  16   8   LDX #$40          ; Else target plus 192 and face right.
88:8826  16   8   CLC
88:8827  16   8   ADC $1E4D
88:882A  16   8   SEC
88:882B  16   8   SBC $05
88:882D  16   8   ASL A
88:882E  16   8   ASL A
88:882F  16   8   ASL A
88:8830  16   8   STA $1A           ; Horizontal 8.8 speed = (target - X) times eight.
88:8832  16   8   LDA #$0593
88:8835  16   8   STA $1C           ; Upward $0593.
88:8837  16   8   SEP #$20
88:8839   8   8   LDA #$30
88:883B   8   8   STA $1E           ; Gravity $30.
88:883D   8   8   TXA
88:883E   8   8   TSB $11
88:8840   8   8   LDA #$06
88:8842   8   8   STA $03           ; Substep six.
88:8844   8   8   RTS
```

### 88:8845

Volley path.

```asm
; Source    M   X   Instruction       Interpretation
88:8845   8   8   REP #$20
88:8847  16   8   LDA $1E4D
88:884A  16   8   CLC
88:884B  16   8   ADC #$0080
88:884E  16   8   CMP $05
88:8850  16   8   LDA #$0030
88:8853  16   8   BCC $88:885A      ; Right side targets camera X plus 48.
88:8855  16   8   LDX #$40
88:8857  16   8   LDA #$00D0        ; Else target plus 208.
88:885A  16   8   CLC
88:885B  16   8   ADC $1E4D
88:885E  16   8   SEC
88:885F  16   8   SBC $05
88:8861  16   8   ASL A
88:8862  16   8   ASL A
88:8863  16   8   ASL A
88:8864  16   8   STA $1A           ; Same scaling as rain.
88:8866  16   8   LDA #$070D
88:8869  16   8   STA $1C           ; Write $070D.
88:886B  16   8   SEP #$20
88:886D   8   8   LDA #$40
88:886F   8   8   STA $1C           ; Overwrite only the low byte with $40, leaving upward $0740. Gravity at +$1E retains its old value.
88:8871   8   8   TXA
88:8872   8   8   TSB $11
88:8874   8   8   LDA #$08
88:8876   8   8   STA $03           ; Substep eight.
88:8878   8   8   RTS
```

### 88:88B4

Rain jump.

```asm
; Source    M   X   Instruction       Interpretation
88:88B4   8   8   JSL $8281E8       ; Apply gravity before motion.
88:88B8   8   8   REP #$20
88:88BA  16   8   LDA #$C771
88:88BD  16   8   STA $20
88:88BF  16   8   SEP #$20
88:88C1   8   8   JSL $8491BE       ; Resolve terrain.
88:88C5   8   8   LDA $1D
88:88C7   8   8   BPL $88:88CF      ; Wait for strictly negative upward speed.
88:88C9   8   8   LDA #$06
88:88CB   8   8   STA $02           ; Action six.
88:88CD   8   8   STZ $03
88:88CF   8   8   RTS
```

### 88:88D0

Volley jump.

```asm
; Source    M   X   Instruction       Interpretation
88:88D0   8   8   JSL $8281E8       ; Apply gravity before motion.
88:88D4   8   8   REP #$20
88:88D6  16   8   LDA #$C771
88:88D9  16   8   STA $20
88:88DB  16   8   SEP #$20
88:88DD   8   8   JSL $8491BE       ; Resolve terrain.
88:88E1   8   8   LDA $1D
88:88E3   8   8   BPL $88:88EF      ; Negative speed advances to hang.
88:88E5   8   8   LDA #$0A
88:88E7   8   8   STA $03
88:88E9   8   8   LDA #$12
88:88EB   8   8   JSL $848F07       ; Start selector $12.
88:88EF   8   8   RTS
```

### 88:88F0

Hang.

```asm
; Source    M   X   Instruction       Interpretation
88:88F0   8   8   JSL $848EEA       ; Advance.
88:88F4   8   8   LDA $0F
88:88F6   8   8   BPL $88:88FE      ; Hold until a signed marker.
88:88F8   8   8   LDA #$08
88:88FA   8   8   STA $02           ; Action eight.
88:88FC   8   8   STZ $03
88:88FE   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-sting-chameleon.md`
- `docs/parity/native-code/x1/x1-actor-lift-cannon.md`
- `docs/parity/native-code/x1/x1-pool-f793-11.md`
- `XSharp.Bosses.X1/Controllers/StingChameleonControl.cs`
- `XSharp.Bosses.X1/Controllers/ChameleonContact.cs`
- `tools/parity/native_notes/x1-shared-888e4f.json`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. With player descriptor $A552, ground overlap spans horizontal distance 7..85 and relative Y -19..17 inclusive. Approach on landing tick 15 for action ten. Approach on 16 for a jump. Compare volley draws zero and three under prior gravity $40 and $30. First negative speed occurs after 30 and 39 visits respectively, then 12 hang ticks. Rain starts at $0593 with gravity $30 and crosses on visit 30.
- StingChameleonControl.Jump preserves Gravity for volley, writes $740 directly and selects the same targets at camera-center equality. Its Land and GroundTarget logic also prioritize expiry and use the same extents. The native and managed aerial pursuit delay difference belongs to x1-shared-888e4f.
- Tests substitute terrain and omit the later body gate. A synthetic zero gravity would block the negative-speed transition without an external velocity write. Establish the live gravity providers and collision corrections before extrapolating jump length. No other title is covered.
